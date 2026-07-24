using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Common;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.Payments;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class PaymentService
{
    private readonly MiniErpDbContext _context;
    private readonly PaymentRepository _repository;


    public PaymentService(
        MiniErpDbContext context,
        PaymentRepository repository)
    {
        _context = context;
        _repository = repository;
    }


    public async Task<PaymentResponseDto> Create(PaymentCreateDto dto)
    {
        EnsurePositiveAmount(dto.Amount);

        var paymentMethod = NormalizePaymentMethod(dto.PaymentMethod);
        var note = NormalizeOptional(dto.Note);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var salesOrder = await GetSalesOrderForUpdateOrThrow(dto.SalesOrderId);

            EnsureSalesOrderCanBePaid(salesOrder);

            var totalAmount = CalculateTotalAmount(salesOrder);
            var totalPaid = salesOrder.Payments.Sum(x => x.Amount);

            EnsurePaymentDoesNotExceedTotal(
                dto.Amount,
                totalPaid,
                totalAmount);

            var paidAfterPayment = totalPaid + dto.Amount;
            var paymentStatus = GetPaymentStatus(
                paidAfterPayment,
                totalAmount);
            var paidAt = DateTime.UtcNow;

            salesOrder.PaymentStatus = paymentStatus;
            salesOrder.UpdatedAt = paidAt;

            var payment = new Payment
            {
                SalesOrderId = dto.SalesOrderId,
                Amount = dto.Amount,
                PaymentMethod = paymentMethod,
                PaymentDate = paidAt,
                Note = note,
                CreatedAt = paidAt
            };

            _repository.AddForSave(payment);

            await _repository.SaveChanges();
            await transaction.CommitAsync();

            return Map(
                payment,
                paymentStatus);
        }
        catch
        {
            await transaction.RollbackAsync();
            _context.ChangeTracker.Clear();

            throw;
        }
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


    private async Task<SalesOrder> GetSalesOrderForUpdateOrThrow(int salesOrderId)
    {
        var salesOrder = await _repository.GetSalesOrderForUpdate(salesOrderId);

        if (salesOrder == null)
            throw new NotFoundException("Sales order not found");

        return salesOrder;
    }


    private static void EnsurePositiveAmount(decimal amount)
    {
        if (amount <= 0)
            throw new BadRequestException("Payment amount must be greater than 0");
    }


    private static void EnsureSalesOrderCanBePaid(SalesOrder salesOrder)
    {
        if (salesOrder.Status == OrderStatuses.Confirmed
            || salesOrder.Status == OrderStatuses.Completed)
        {
            return;
        }

        throw new ConflictException("Only confirmed or completed sales orders can be paid");
    }


    private static void EnsurePaymentDoesNotExceedTotal(
        decimal amount,
        decimal totalPaid,
        decimal totalAmount)
    {
        if (totalPaid + amount > totalAmount)
            throw new BadRequestException("Total paid amount cannot exceed sales order total amount");
    }


    private static decimal CalculateTotalAmount(SalesOrder salesOrder)
    {
        return salesOrder.SalesOrderItems
            .Sum(item => item.Quantity * item.Price);
    }


    private static string GetPaymentStatus(
        decimal totalPaid,
        decimal totalAmount)
    {
        if (totalPaid <= 0)
            return PaymentStatuses.Unpaid;

        if (totalPaid < totalAmount)
            return PaymentStatuses.Partial;

        return PaymentStatuses.Paid;
    }


    private static string NormalizePaymentMethod(string? paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
            throw new BadRequestException("Payment method is required");

        var normalized = paymentMethod.Trim();

        if (string.Equals(
            normalized,
            PaymentMethods.Cash,
            StringComparison.OrdinalIgnoreCase))
        {
            return PaymentMethods.Cash;
        }

        if (string.Equals(
            normalized,
            PaymentMethods.BankTransfer,
            StringComparison.OrdinalIgnoreCase))
        {
            return PaymentMethods.BankTransfer;
        }

        throw new BadRequestException("Payment method must be Cash or Bank Transfer");
    }


    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }


    private static PaymentResponseDto Map(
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
