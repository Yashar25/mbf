using static Scratch_Catch.Infrastructure.VehicleService.back;

namespace Scratch_Catch.Infrastructure.VehicleService;
public class VehicleService (HttpClient httpClient) : IVehicleService {

    public async Task<Result<Vehicle>> GetVehicleDataByVINAsync (string vin) {
        string url = $"https://vpic.nhtsa.dot.gov/api/vehicles/DecodeVinValues/{vin}?format=json";

        HttpResponseMessage response = await httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) {
            return (Result.Failure<Vehicle>(new Error("can not connect to nhtsa")));
        }

        var json = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonConvert.DeserializeObject<NhtsaApiResponse>(json);

        if (apiResponse != null && apiResponse.Results != null && apiResponse.Results.Count > 0) {
            var result = apiResponse.Results[0];

            Vehicle vehicle = Vehicle.Create(
                Guid.NewGuid(),
                vin,
                result.ManufacturerName,
                result.Make,
                result.Model,
                result.ModelYear,
                result.VehicleType,
                result.BodyClass,
                result.EngineCylinders,
                result.PlantCountry,
                result.PlantState,
                result.VehicleProductionDate,
                result.VehicleWeight,
                null,
                null,
                null,
                null,
                0,
                null
            );

            return Result.Success(vehicle);
        } else {
            return (Result.Failure<Vehicle>(new Error("canThe requested vehicle information was not found.")));
        }
    }

    public Task<Result<SystemFile>> GenerateReportPdfAsync (Report report, string fillepath) {
        var reportsPath = Path.Combine(SystemFilesSettings.UploadPath, report.SellerId.ToString(), SystemFilesSettings.ReportsPath);
        if (!(Directory.Exists(fillepath)))
            Directory.CreateDirectory(fillepath);

        try {
            string filename = $"Report___{report.Id}.pdf";

            string PdfPath = Path.Combine(fillepath, filename);
            string logoPath = Path.Combine(SystemFilesSettings.UploadPath, "SCRATCH.png");

            var systemFileResult = SystemFile.Create(Guid.NewGuid(), PdfPath);
            if (systemFileResult.IsFailure)
                return Task.FromResult(Result.Failure<SystemFile>(systemFileResult.Error));

            var systemFile = systemFileResult.Value;


            using (var fs = new FileStream(PdfPath, FileMode.Create)) {
                Document doc = new(PageSize.A4, 25, 25, 25, 25);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
                Font normal = new(baseFont, 10);
                Font bold = new(baseFont, 10, Font.BOLD);
                Font whiteBold = new(baseFont, 10, Font.BOLD, BaseColor.WHITE);
                Font italicSmall = new(baseFont, 8, Font.ITALIC, new BaseColor(120, 120, 120));
                Font smallBold = new(baseFont, 9, Font.BOLD);

                PdfPTable logoTable = new(1) { WidthPercentage = 100 };
                Image logo = Image.GetInstance(logoPath);
                logo.ScaleAbsolute(160f, 75f);
                PdfPCell logoCell = new(logo) {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                logoTable.AddCell(logoCell);

                PdfPCell titleCell = new(new Phrase("Vehicle Condition Report", new Font(baseFont, 14, Font.BOLD, new BaseColor(59, 165, 229)))) {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };
                logoTable.AddCell(titleCell);
                doc.Add(logoTable);

                Paragraph generated = new($"Report Generated: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}", normal) {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(generated);
                doc.Add(Chunk.NEWLINE);

                PdfPTable rentalTable = new(2) { WidthPercentage = 100, SpacingBefore = 10f };
                PdfPCell rentalHeader = new(new Phrase("Rental Information", whiteBold)) {
                    Colspan = 2,
                    BackgroundColor = new BaseColor(59, 165, 229),
                    Padding = 5,
                    Border = Rectangle.NO_BORDER
                };
                rentalTable.AddCell(rentalHeader);

                string[,] rentalData = {
                {"Customer Name:", report.Customer?.FullName ?? "N/A"},
                {"Customer Email:", report.Customer?.Email ?? "N/A"},
                {"Car Plate Number:", report.Vehicle?.PlateNumber ?? "N/A"},
                {"Car Model:", report.Vehicle?.Model ?? "N/A"},
                {"Rent Date:", report.CreatedAt.ToString("yyyy-MM-dd")},
                {"Car VIN Number:", report.Vehicle?.VIN ?? "N/A"},
                {"Rental Status:", report.Rented ? "Ongoing" : "Returned"},
                {"Return Date:", report.ReturnDate?.ToString("yyyy-MM-dd") ?? "N/A"},
                {"Damaged before rental:", report.VehicleImageBefore != null ? "Yes" : "No"},
                {"New damages after return:", report.VehicleImageAfter != null ? "Yes" : "No"}
            };

                for (int i = 0; i < rentalData.GetLength(0); i++) {
                    PdfPCell c1 = new(new Phrase(rentalData[i, 0], normal)) { Border = Rectangle.NO_BORDER };
                    PdfPCell c2 = new(new Phrase(rentalData[i, 1], normal)) { Border = Rectangle.NO_BORDER };
                    rentalTable.AddCell(c1);
                    rentalTable.AddCell(c2);
                }

                doc.Add(rentalTable);


                generated = new("", normal) {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(generated);

                AddDamageSection(doc, "Before Rental", new BaseColor(241, 102, 34), whiteBold);
                AddDamageTable(doc, whiteBold, normal, report.BeforeImage);


                generated = new("", normal) {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(generated);

                AddDamageSection(doc, "After Return", new BaseColor(241, 102, 34), whiteBold);
                AddDamageTable(doc, whiteBold, normal, report.AfterImage);


                generated = new("", normal) {
                    Alignment = Element.ALIGN_CENTER
                };
                doc.Add(generated);

                AddDamageSection(doc, "Signatures", new BaseColor(241, 102, 34), whiteBold);

                PdfPTable signTable = new(2) { WidthPercentage = 100, SpacingBefore = 10f };
                PdfPCell sig1 = new(new Phrase("Inspector Signature:", bold)) {
                    Border = Rectangle.BOX,
                    BorderColor = BaseColor.BLACK,
                    BorderWidth = 1.2f,
                    Padding = 8f
                };
                PdfPCell sig2 = new(new Phrase("Customer Signature:", bold)) {
                    Border = Rectangle.BOX,
                    BorderColor = BaseColor.BLACK,
                    BorderWidth = 1.2f,
                    Padding = 8f
                };
                signTable.AddCell(sig1);
                signTable.AddCell(sig2);
                doc.Add(signTable);

                Paragraph date = new("Inspection Date: " + DateTime.Now.ToString("yyyy-MM-dd"), smallBold) {
                    Alignment = Element.ALIGN_RIGHT
                };
                doc.Add(date);

                Paragraph footer1 = new("Scratch Catch Team | Email: mbf.group.2022@gmail.com", italicSmall) { Alignment = Element.ALIGN_CENTER };
                Paragraph footer2 = new("This report is generated for internal vehicle condition tracking purposes only.", italicSmall) { Alignment = Element.ALIGN_CENTER };
                doc.Add(footer1);
                doc.Add(footer2);

                doc.Close();
            }

            return Task.FromResult(Result.Success(systemFile));
        }
        catch (Exception ex) {
            return Task.FromResult(Result.Failure<SystemFile>(new Error(ex.Message)));
        }
    }
}
