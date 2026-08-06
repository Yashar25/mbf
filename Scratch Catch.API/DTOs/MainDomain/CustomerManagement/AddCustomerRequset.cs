namespace Scratch_Catch.API.DTOs.MainDomain.CustomerManagement;
public sealed record AddCustomerRequset (
    string FullName,
    string PhoneNumber,
    string Email,
    string? Address,
    string? Notes

);
