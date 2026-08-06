namespace Scratch_Catch.Application.MainDomain.Reports.Commands;

public sealed record UpdateReportCommand (
    string reportId,
    Guid VehicleId,
    Guid CustomerId,
    DateTime? ReturnDate,
    bool Rented,
    Guid? VehicleImageBefore,
    Guid? VehicleImageAfter,
    Guid SellerId
) : ICommand;
