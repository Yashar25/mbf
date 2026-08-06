namespace Scratch_Catch.Application.MainDomain.Reports.Commands;
public sealed record ChangeVehicleImageCommand (
    Guid ReportId,
    Guid? vehicleImageBefore,
    Guid? vehicleImageAfter,
    Guid SellerId
) : ICommand;