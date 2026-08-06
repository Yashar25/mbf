namespace Scratch_Catch.Application.MainDomain.Reports.Commands;
public sealed record AddReportCommand (
    Guid VehicleId,
    Guid CustomerId,
    DateTime? ReturnDate,
    bool Rented,
    Guid? vehicleImageBefore,
    Guid? vehicleImageAfter,
    Guid sellerId
) : ICommand;