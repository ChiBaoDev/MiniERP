namespace MiniERP.Api.DTOs.Customers;

public class CustomerCreateDto
{
    public string Name {get;set;} = string.Empty;

    public string? Email {get;set;}

    public string? Phone {get;set;}

    public string? Address {get;set;}
}