namespace Scratch_Catch.Application.MainDomain.Reports.Queries.Handlers;
internal class GetReportByIdQueryHandler (IReportRepository repository) : IQueryHandler<GetReportByIdQuery, GetReportResponse> {

    public async Task<Result<GetReportResponse>> Handle (GetReportByIdQuery request, CancellationToken cancellationToken) {
        var report = await repository.GetByIdAsync(Guid.Parse(request.id), request.sellerid, cancellationToken);
        if (report == null)
            return Result.Failure<GetReportResponse>(DomainErrors.Report.ReportNotFound);

        //#pragma warning disable CS8601 // Possible null reference assignment.
        //            var GetReportResponse = new GetReportResponse {
        //                VehicleId = report.VehicleId.ToString(),
        //                Vehicle = new VehicleDto {
        //                    Vin = report.Vehicle.VIN,
        //                    Manufacturer = report.Vehicle.Manufacturer,
        //                    Make = report.Vehicle.Make,
        //                    Model = report.Vehicle.Model,
        //                    ModelYear = report.Vehicle.ModelYear,
        //                    VehicleType = report.Vehicle.VehicleType,
        //                    BodyClass = report.Vehicle.BodyClass,
        //                    EngineCylinders = report.Vehicle.EngineCylinders,
        //                    PlantCountry = report.Vehicle.PlantCountry,
        //                    PlantState = report.Vehicle.PlantState,
        //                    VehicleProductionDate = report.Vehicle.VehicleProductionDate,
        //                    VehicleWeight = report.Vehicle.VehicleWeight,
        //                    PlateNumber = report.Vehicle.PlateNumber,
        //                    BodyColer = report.Vehicle.BodyColer,
        //                    Description = report.Vehicle.Description,
        //                    PicUrl = report.Vehicle.PicUrl,
        //                    Available = report.Vehicle.Available,
        //                    SellerId = report.Vehicle.SellerId.ToString(),
        //                    Id = report.Vehicle.Id.ToString()
        //                },

        //                CustomerId = report.CustomerId.ToString(),
        //                Customer = new CustomerDto {
        //                    FullName = report.Customer.FullName,
        //                    PhoneNumber = report.Customer.PhoneNumber,
        //                    Email = report.Customer.Email,
        //                    Address = report.Customer.Address,
        //                    Notes = report.Customer.Notes,
        //                    SellerId = report.Customer.SellerId.ToString(),
        //                    Id = report.Customer.Id.ToString()
        //                },
        //                ReturnDate = report.ReturnDate ?? DateTime.Now,
        //                VehicleImageBefore = report.VehicleImageBefore.ToString(),
        //                BeforeImage = new VehicleImageDto {
        //                    FrontDamage = report.BeforeImage.FrontDamage ?? false,
        //                    FrontFileId = report.BeforeImage.FrontFileId.ToString(),
        //                    FrontFile = new FileDto {
        //                        FilePath = report.BeforeImage.FrontFile.FilePath,
        //                        Url = report.BeforeImage.FrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),

        //                    },
        //                    FrontDescription = report.BeforeImage.FrontDescription,

        //                    RearDamage = report.BeforeImage.RearDamage ?? false,
        //                    RearFileId = report.BeforeImage.RearFileId.ToString(),
        //                    RearFile = new FileDto {
        //                        FilePath = report.BeforeImage.RearFile.FilePath,
        //                        Url = report.BeforeImage.RearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    RearDescription = report.BeforeImage.RearDescription,
        //                    NearSideFrontDamage = report.BeforeImage.NearSideFrontDamage ?? false,
        //                    NearSideFrontFileId = report.BeforeImage.NearSideFrontFileId.ToString(),
        //                    NearSideFrontFile = new FileDto {
        //                        FilePath = report.BeforeImage.NearSideFrontFile.FilePath,
        //                        Url = report.BeforeImage.NearSideFrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    NearSideFrontDescription = report.BeforeImage.NearSideFrontDescription,
        //                    NearSideRearDamage = report.BeforeImage.NearSideRearDamage ?? false,
        //                    NearSideRearFileId = report.BeforeImage.NearSideRearFileId.ToString(),
        //                    NearSideRearFile = new FileDto {
        //                        FilePath = report.BeforeImage.NearSideRearFile.FilePath,
        //                        Url = report.BeforeImage.NearSideRearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    NearSideRearDescription = report.BeforeImage.NearSideRearDescription,
        //                    OffsideFrontDamage = report.BeforeImage.OffsideFrontDamage ?? false,
        //                    OffsideFrontFileId = report.BeforeImage.OffsideFrontFileId.ToString(),
        //                    OffsideFrontFile = new FileDto {
        //                        FilePath = report.BeforeImage.OffsideFrontFile.FilePath,
        //                        Url = report.BeforeImage.OffsideFrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    OffsideFrontDescription = report.BeforeImage.OffsideFrontDescription,
        //                    OffsideRearDamage = report.BeforeImage.OffsideRearDamage ?? false,
        //                    OffsideRearFileId = report.BeforeImage.OffsideRearFileId.ToString(),
        //                    OffsideRearFile = new FileDto {
        //                        FilePath = report.BeforeImage.OffsideRearFile.FilePath,
        //                        Url = report.BeforeImage.OffsideRearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    OffsideRearDescription = report.BeforeImage.OffsideRearDescription,
        //                    Before = report.BeforeImage.Before,
        //                    Id = report.BeforeImage.Id.ToString()
        //                },
        //                VehicleImageAfter = report.VehicleImageAfter.ToString(),
        //                AfterImage = new VehicleImageDto {
        //                    FrontDamage = report.AfterImage.FrontDamage ?? false,
        //                    FrontFileId = report.AfterImage.FrontFileId.ToString(),
        //                    FrontFile = new FileDto {
        //                        FilePath = report.AfterImage.FrontFile.FilePath,
        //                        Url = report.AfterImage.FrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    FrontDescription = report.AfterImage.FrontDescription,

        //                    RearDamage = report.AfterImage.RearDamage ?? false,
        //                    RearFileId = report.AfterImage.RearFileId.ToString(),
        //                    RearFile = new FileDto {
        //                        FilePath = report.AfterImage.RearFile.FilePath,
        //                        Url = report.AfterImage.RearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    RearDescription = report.AfterImage.RearDescription,
        //                    NearSideFrontDamage = report.AfterImage.NearSideFrontDamage ?? false,
        //                    NearSideFrontFileId = report.AfterImage.NearSideFrontFileId.ToString(),
        //                    NearSideFrontFile = new FileDto {
        //                        FilePath = report.AfterImage.NearSideFrontFile.FilePath,
        //                        Url = report.AfterImage.NearSideFrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    NearSideFrontDescription = report.AfterImage.NearSideFrontDescription,
        //                    NearSideRearDamage = report.AfterImage.NearSideRearDamage ?? false,
        //                    NearSideRearFileId = report.AfterImage.NearSideRearFileId.ToString(),
        //                    NearSideRearFile = new FileDto {
        //                        FilePath = report.AfterImage.NearSideRearFile.FilePath,
        //                        Url = report.AfterImage.NearSideRearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    NearSideRearDescription = report.AfterImage.NearSideRearDescription,
        //                    OffsideFrontDamage = report.AfterImage.OffsideFrontDamage ?? false,
        //                    OffsideFrontFileId = report.AfterImage.OffsideFrontFileId.ToString(),
        //                    OffsideFrontFile = new FileDto {
        //                        FilePath = report.AfterImage.OffsideFrontFile.FilePath,
        //                        Url = report.AfterImage.OffsideFrontFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    OffsideFrontDescription = report.AfterImage.OffsideFrontDescription,
        //                    OffsideRearDamage = report.AfterImage.OffsideRearDamage ?? false,
        //                    OffsideRearFileId = report.AfterImage.OffsideRearFileId.ToString(),
        //                    OffsideRearFile = new FileDto {
        //                        FilePath = report.AfterImage.OffsideRearFile.FilePath,
        //                        Url = report.AfterImage.OffsideRearFile.Url,
        //                        AiUrl = ModifyPath(report.BeforeImage.RearFile.Url),
        //                    },
        //                    OffsideRearDescription = report.AfterImage.OffsideRearDescription,
        //                    Before = report.AfterImage.Before,
        //                    Id = report.AfterImage.Id.ToString()
        //                },
        //                Rented = report.Rented,
        //                Id = report.Id.ToString(),
        //                CreatedAt = report.CreatedAt,
        //            };
        //#pragma warning restore CS8601 // Possible null reference assignment.

#pragma warning disable CS8604 // Possible null reference argument.
        var GetReportResponse = new GetReportResponse {
            VehicleId = report?.VehicleId.ToString() ?? string.Empty,
            Vehicle = report?.Vehicle != null ? new VehicleDto {
                Vin = report.Vehicle.VIN ?? string.Empty,
                Manufacturer = report.Vehicle.Manufacturer ?? string.Empty,
                Make = report.Vehicle.Make ?? string.Empty,
                Model = report.Vehicle.Model ?? string.Empty,
                ModelYear = report.Vehicle.ModelYear ?? string.Empty,
                VehicleType = report.Vehicle.VehicleType ?? string.Empty,
                BodyClass = report.Vehicle.BodyClass ?? string.Empty,
                EngineCylinders = report.Vehicle.EngineCylinders ?? string.Empty,
                PlantCountry = report.Vehicle.PlantCountry ?? string.Empty,
                PlantState = report.Vehicle.PlantState ?? string.Empty,
                VehicleProductionDate = report.Vehicle.VehicleProductionDate ?? string.Empty,
                VehicleWeight = report.Vehicle.VehicleWeight ?? string.Empty,
                PlateNumber = report.Vehicle.PlateNumber ?? string.Empty,
                BodyColer = report.Vehicle.BodyColer ?? string.Empty,
                Description = report.Vehicle.Description ?? string.Empty,
                PicUrl = report.Vehicle.PicUrl ?? string.Empty,
                Available = report.Vehicle.Available,
                SellerId = report.Vehicle.SellerId.ToString() ?? string.Empty,
                Id = report.Vehicle.Id.ToString() ?? string.Empty
            } : new VehicleDto(),

            CustomerId = report?.CustomerId.ToString() ?? string.Empty,
            Customer = report?.Customer != null ? new CustomerDto {
                FullName = report.Customer.FullName ?? string.Empty,
                PhoneNumber = report.Customer.PhoneNumber ?? string.Empty,
                Email = report.Customer.Email ?? string.Empty,
                Address = report.Customer.Address ?? string.Empty,
                Notes = report.Customer.Notes ?? string.Empty,
                SellerId = report.Customer.SellerId.ToString() ?? string.Empty,
                Id = report.Customer.Id.ToString() ?? string.Empty
            } : new CustomerDto(),

            ReturnDate = report?.ReturnDate ?? DateTime.Now,
            VehicleImageBefore = report?.VehicleImageBefore.ToString() ?? string.Empty,
            BeforeImage = report?.BeforeImage != null ? new VehicleImageDto {
                FrontDamage = report.BeforeImage.FrontDamage ?? false,
                FrontFileId = report.BeforeImage.FrontFileId.ToString() ?? string.Empty,
                FrontFile = report.BeforeImage.FrontFile != null ? new FileDto {
                    FilePath = report.BeforeImage.FrontFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.FrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.FrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                FrontDescription = report.BeforeImage.FrontDescription ?? string.Empty,

                RearDamage = report.BeforeImage.RearDamage ?? false,
                RearFileId = report.BeforeImage.RearFileId.ToString() ?? string.Empty,
                RearFile = report.BeforeImage.RearFile != null ? new FileDto {
                    FilePath = report.BeforeImage.RearFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.RearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.RearFile?.Url) ?? string.Empty
                } : new FileDto(),
                RearDescription = report.BeforeImage.RearDescription ?? string.Empty,

                NearSideFrontDamage = report.BeforeImage.NearSideFrontDamage ?? false,
                NearSideFrontFileId = report.BeforeImage.NearSideFrontFileId.ToString() ?? string.Empty,
                NearSideFrontFile = report.BeforeImage.NearSideFrontFile != null ? new FileDto {
                    FilePath = report.BeforeImage.NearSideFrontFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.NearSideFrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.NearSideFrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                NearSideFrontDescription = report.BeforeImage.NearSideFrontDescription ?? string.Empty,

                NearSideRearDamage = report.BeforeImage.NearSideRearDamage ?? false,
                NearSideRearFileId = report.BeforeImage.NearSideRearFileId.ToString() ?? string.Empty,
                NearSideRearFile = report.BeforeImage.NearSideRearFile != null ? new FileDto {
                    FilePath = report.BeforeImage.NearSideRearFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.NearSideRearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.NearSideRearFile?.Url) ?? string.Empty
                } : new FileDto(),
                NearSideRearDescription = report.BeforeImage.NearSideRearDescription ?? string.Empty,

                OffsideFrontDamage = report.BeforeImage.OffsideFrontDamage ?? false,
                OffsideFrontFileId = report.BeforeImage.OffsideFrontFileId.ToString() ?? string.Empty,
                OffsideFrontFile = report.BeforeImage.OffsideFrontFile != null ? new FileDto {
                    FilePath = report.BeforeImage.OffsideFrontFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.OffsideFrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.OffsideFrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                OffsideFrontDescription = report.BeforeImage.OffsideFrontDescription ?? string.Empty,

                OffsideRearDamage = report.BeforeImage.OffsideRearDamage ?? false,
                OffsideRearFileId = report.BeforeImage.OffsideRearFileId.ToString() ?? string.Empty,
                OffsideRearFile = report.BeforeImage.OffsideRearFile != null ? new FileDto {
                    FilePath = report.BeforeImage.OffsideRearFile.FilePath ?? string.Empty,
                    Url = report.BeforeImage.OffsideRearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.BeforeImage.OffsideRearFile?.Url) ?? string.Empty
                } : new FileDto(),
                OffsideRearDescription = report.BeforeImage.OffsideRearDescription ?? string.Empty,

                Before = report.BeforeImage.Before,
                Id = report.BeforeImage.Id.ToString() ?? string.Empty
            } : new VehicleImageDto(),

            VehicleImageAfter = report?.VehicleImageAfter.ToString() ?? string.Empty,
            AfterImage = report?.AfterImage != null ? new VehicleImageDto {
                FrontDamage = report.AfterImage.FrontDamage ?? false,
                FrontFileId = report.AfterImage.FrontFileId.ToString() ?? string.Empty,
                FrontFile = report.AfterImage.FrontFile != null ? new FileDto {
                    FilePath = report.AfterImage.FrontFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.FrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.FrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                FrontDescription = report.AfterImage.FrontDescription ?? string.Empty,

                RearDamage = report.AfterImage.RearDamage ?? false,
                RearFileId = report.AfterImage.RearFileId.ToString() ?? string.Empty,
                RearFile = report.AfterImage.RearFile != null ? new FileDto {
                    FilePath = report.AfterImage.RearFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.RearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.RearFile?.Url) ?? string.Empty
                } : new FileDto(),
                RearDescription = report.AfterImage.RearDescription ?? string.Empty,

                NearSideFrontDamage = report.AfterImage.NearSideFrontDamage ?? false,
                NearSideFrontFileId = report.AfterImage.NearSideFrontFileId.ToString() ?? string.Empty,
                NearSideFrontFile = report.AfterImage.NearSideFrontFile != null ? new FileDto {
                    FilePath = report.AfterImage.NearSideFrontFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.NearSideFrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.NearSideFrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                NearSideFrontDescription = report.AfterImage.NearSideFrontDescription ?? string.Empty,

                NearSideRearDamage = report.AfterImage.NearSideRearDamage ?? false,
                NearSideRearFileId = report.AfterImage.NearSideRearFileId.ToString() ?? string.Empty,
                NearSideRearFile = report.AfterImage.NearSideRearFile != null ? new FileDto {
                    FilePath = report.AfterImage.NearSideRearFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.NearSideRearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.NearSideRearFile?.Url) ?? string.Empty
                } : new FileDto(),
                NearSideRearDescription = report.AfterImage.NearSideRearDescription ?? string.Empty,

                OffsideFrontDamage = report.AfterImage.OffsideFrontDamage ?? false,
                OffsideFrontFileId = report.AfterImage.OffsideFrontFileId.ToString() ?? string.Empty,
                OffsideFrontFile = report.AfterImage.OffsideFrontFile != null ? new FileDto {
                    FilePath = report.AfterImage.OffsideFrontFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.OffsideFrontFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.OffsideFrontFile?.Url) ?? string.Empty
                } : new FileDto(),
                OffsideFrontDescription = report.AfterImage.OffsideFrontDescription ?? string.Empty,

                OffsideRearDamage = report.AfterImage.OffsideRearDamage ?? false,
                OffsideRearFileId = report.AfterImage.OffsideRearFileId.ToString() ?? string.Empty,
                OffsideRearFile = report.AfterImage.OffsideRearFile != null ? new FileDto {
                    FilePath = report.AfterImage.OffsideRearFile.FilePath ?? string.Empty,
                    Url = report.AfterImage.OffsideRearFile.Url ?? string.Empty,
                    AiUrl = ModifyPath(report.AfterImage.OffsideRearFile?.Url) ?? string.Empty
                } : new FileDto(),
                OffsideRearDescription = report.AfterImage.OffsideRearDescription ?? string.Empty,

                Before = report.AfterImage.Before,
                Id = report.AfterImage.Id.ToString() ?? string.Empty
            } : new VehicleImageDto(),
#pragma warning restore CS8604 // Possible null reference assignment.

            Rented = report?.Rented ?? false,
            Id = report?.Id.ToString() ?? string.Empty,
            CreatedAt = report?.CreatedAt ?? DateTime.Now
        };
#pragma warning restore CS8604 // Possible null reference argument.

        return Result.Success(GetReportResponse);
    }

    private static string ModifyPath (string originalPath) {
        return originalPath.Replace("Car Pic", "Ai Result Pic");
    }
}