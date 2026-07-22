using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Payments;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class PaymentService
{
    private readonly PaymentRepository _repository;


    public PaymentService(PaymentRepository repository)
    {
        _repository = repository;
    }


    public async Task<PaymentResponseDto> Create(PaymentCreateDto dto)
    {
        EnsurePositiveAmount(dto.Amount);

        var salesOrder = await GetSalesOrderOrThrow(dto.SalesOrderId);
        var totalAmount = CalculateTotalAmount(salesOrder);
        var totalPaid = salesOrder.Payments.Sum(x => x.Amount);

        EnsurePaymentDoesNotExceedTotal(
            dto.Amount,
            totalPaid,
            totalAmount);

        var paymentStatus = GetPaymentStatus(
            totalPaid + dto.Amount,
            totalAmount);

        salesOrder.PaymentStatus = paymentStatus;

        var payment = new Payment
        {
            SalesOrderId = dto.SalesOrderId,
            Amount = dto.Amount,
            PaymentMethod = dto.PaymentMethod,
            PaymentDate = DateTime.UtcNow,
            Note = dto.Note
        };

        var createdPayment = await _repository.Create(payment);

        return Map(
            createdPayment,
            paymentStatus);
    }


    public async Task<List<PaymentResponseDto>> GetBySalesOrderId(int salesOrderId)
    {
        var salesOrder = await GetSalesOrderOrThrow(salesOrderId);
        var totalAmount = CalculateTotalAmount(salesOrder);
        var payments = await _repository.GetBySalesOrderId(salesOrderId);
        var paymentStatus = GetPaymentStatus(
            payments.Sum(x => x.Amount),
            totalAmount);

        return payments
            .Select(payment => Map(
                payment,
                paymentStatus))
            .ToList();
    }


    public async Task<decimal> GetTotalPaidBySalesOrderId(int salesOrderId)
    {
        await GetSalesOrderOrThrow(salesOrderId);

        return await _repository.GetTotalPaidBySalesOrderId(salesOrderId);
    }


    private async Task<SalesOrder> GetSalesOrderOrThrow(int salesOrderId)
    {
        var salesOrder = await _repository.GetSalesOrder(salesOrderId);

        if (salesOrder == null)
            throw new NotFoundException("Sales order not found");

        return salesOrder;
    }


    private void EnsurePositiveAmount(decimal amount)
    {
        if (amount <= 0)
            throw new BadRequestException("Payment amount must be greater than 0");
    }


    private void EnsurePaymentDoesNotExceedTotal(
        decimal amount,
        decimal totalPaid,
        decimal totalAmount)
    {
        if (totalPaid + amount > totalAmount)
            throw new BadRequestException("Total paid amount cannot exceed sales order total amount");
    }


    private decimal CalculateTotalAmount(SalesOrder salesOrder)
    {
        return salesOrder.SalesOrderItems
            .Sum(item => item.Quantity * item.Price);
    }


    private string GetPaymentStatus(
        decimal totalPaid,
        decimal totalAmount)
    {
        if (totalPaid <= 0)
            return PaymentStatuses.Unpaid;

        if (totalPaid < totalAmount)
            return PaymentStatuses.Partial;

        return PaymentStatuses.Paid;
    }


    private PaymentResponseDto Map(
        Payment payment,
        string paymentStatus)
    {
        return new PaymentResponseDto
        {
            Id = payment.Id,
            SalesOrderId = payment.SalesOrderId,
            Amount = payment.Amount,
            PaymentMethod = payment.PaymentMethod,
            PaymentDate = payment.PaymentDate,
            Note = payment.Note,
            PaymentStatus = paymentStatus
        };
    }
}
