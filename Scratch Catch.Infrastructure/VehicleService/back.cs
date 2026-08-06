namespace Scratch_Catch.Infrastructure.VehicleService;
public class back {
    public class NhtsaApiResponse {
        [JsonProperty(nameof(Results))]
        public List<NhtsaApiResult> Results { get; set; }
    }

    public class NhtsaApiResult {
        [JsonProperty(nameof(Make))]
        public string Make { get; set; }

        [JsonProperty(nameof(Model))]
        public string Model { get; set; }

        [JsonProperty("ModelYear")]
        public string ModelYear { get; set; }

        [JsonProperty("VehicleType")]
        public string VehicleType { get; set; }

        [JsonProperty("BodyClass")]
        public string BodyClass { get; set; }

        [JsonProperty("EngineCylinders")]
        public string EngineCylinders { get; set; }

        [JsonProperty("FuelTypePrimary")]
        public string FuelTypePrimary { get; set; }

        [JsonProperty("ManufacturerName")]
        public string ManufacturerName { get; set; }
        [JsonProperty("Manufacturer")]
        public string Manufacturer { get; set; }

        [JsonProperty("PlantCountry")]
        public string PlantCountry { get; set; }

        [JsonProperty("EngineModel")]
        public string EngineModel { get; set; }

        [JsonProperty("PlantState")]
        public string PlantState { get; set; }

        [JsonProperty("PlantCity")]
        public string PlantCity { get; set; }

        [JsonProperty("VehicleProductionDate")]
        public string VehicleProductionDate { get; set; }

        [JsonProperty("VehicleWeight")]
        public string VehicleWeight { get; set; }

        [JsonProperty("NumberOfDoors")]
        public string NumberOfDoors { get; set; }

        [JsonProperty("VehicleUseType")]
        public string VehicleUseType { get; set; }
    }

    public static string GetImagePath (Guid? imageId) {
        if (imageId == null)
            return "./no-image.jpg"; // fallback
        return $"./images/{imageId}.jpg"; // adjust pathing as per your actual image storage
    }

    public static void AddDamageSection (Document doc, string title, BaseColor background, Font font) {
        PdfPTable sectionHeader = new(1) { WidthPercentage = 100, SpacingBefore = 18f };
        PdfPCell cell = new(new Phrase(title, font)) {
            BackgroundColor = background,
            Padding = 7,
            Border = Rectangle.NO_BORDER
        };
        sectionHeader.AddCell(cell);
        doc.Add(sectionHeader);
    }

    public static void AddDamageTable (Document doc, Font headerFont, Font cellFont, VehicleImage report) {
        PdfPTable table = new([1.2f, 1.2f, 1f, 2.5f]) {
            WidthPercentage = 94,
            HorizontalAlignment = Element.ALIGN_CENTER,
            SpacingBefore = 6f
        };

        string[] headers = { "Side", "Image", "Damaged", "Damage Description" };
        foreach (var header in headers) {
            PdfPCell cell = new(new Phrase(header, headerFont)) {
                BackgroundColor = BaseColor.BLACK,
                HorizontalAlignment = Element.ALIGN_LEFT,
                PaddingTop = 5,
                PaddingBottom = 5
            };
            table.AddCell(cell);
        }

        //            string[,] data = {
        //    {
        //        "Front",
        //        report.FrontFile?.FilePath ?? "N/A",
        //        report.FrontDamage.HasValue ? (report.FrontDamage.Value ? "Yes" : "No") : "N/A",
        //        report.FrontDescription ?? "N/A"
        //    },
        //    {
        //        "Rear",
        //        report.RearFile?.FilePath ?? "N/A",
        //        report.RearDamage.HasValue ? (report.RearDamage.Value ? "Yes" : "No") : "N/A",
        //        report.RearDescription ?? "N/A"
        //    },
        //    {
        //        "Near Side Front",
        //        report.NearSideFrontFile?.FilePath ?? "N/A",
        //        report.NearSideFrontDamage.HasValue ? (report.NearSideFrontDamage.Value ? "Yes" : "No") : "N/A",
        //        report.NearSideFrontDescription ?? "N/A"
        //    },
        //    {
        //        "Near Side Rear",
        //        report.NearSideRearFile?.FilePath ?? "N/A",
        //        report.NearSideRearDamage.HasValue ? (report.NearSideRearDamage.Value ? "Yes" : "No") : "N/A",
        //        report.NearSideRearDescription ?? "N/A"
        //    },
        //    {
        //        "Offside Front",
        //        report.OffsideFrontFile?.FilePath ?? "N/A",
        //        report.OffsideFrontDamage.HasValue ? (report.OffsideFrontDamage.Value ? "Yes" : "No") : "N/A",
        //        report.OffsideFrontDescription ?? "N/A"
        //    },
        //    {
        //        "Offside Rear",
        //        report.OffsideRearFile?.FilePath ?? "N/A",
        //        report.OffsideRearDamage.HasValue ? (report.OffsideRearDamage.Value ? "Yes" : "No") : "N/A",
        //        report.OffsideRearDescription ?? "N/A"
        //    }
        //};


        string[,] data = {
{
    "Front",
    report?.FrontFile?.FilePath ?? "N/A",
    report?.FrontDamage.HasValue == true ? (report.FrontDamage.Value ? "Yes" : "No") : "N/A",
    report?.FrontDescription ?? "N/A"
},
{
    "Rear",
    report?.RearFile?.FilePath ?? "N/A",
    report?.RearDamage.HasValue == true ? (report.RearDamage.Value ? "Yes" : "No") : "N/A",
    report?.RearDescription ?? "N/A"
},
{
    "Near Side Front",
    report?.NearSideFrontFile?.FilePath ?? "N/A",
    report?.NearSideFrontDamage.HasValue == true ? (report.NearSideFrontDamage.Value ? "Yes" : "No") : "N/A",
    report?.NearSideFrontDescription ?? "N/A"
},
{
    "Near Side Rear",
    report?.NearSideRearFile?.FilePath ?? "N/A",
    report?.NearSideRearDamage.HasValue == true ? (report.NearSideRearDamage.Value ? "Yes" : "No") : "N/A",
    report?.NearSideRearDescription ?? "N/A"
},
{
    "Offside Front",
    report?.OffsideFrontFile?.FilePath ?? "N/A",
    report?.OffsideFrontDamage.HasValue == true ? (report.OffsideFrontDamage.Value ? "Yes" : "No") : "N/A",
    report?.OffsideFrontDescription ?? "N/A"
},
{
    "Offside Rear",
    report?.OffsideRearFile?.FilePath ?? "N/A",
    report?.OffsideRearDamage.HasValue == true ? (report.OffsideRearDamage.Value ? "Yes" : "No") : "N/A",
    report?.OffsideRearDescription ?? "N/A"
}
};


        for (int i = 0; i < data.GetLength(0); i++) {
            BaseColor rowColor = (i % 2 == 0) ? new BaseColor(230, 245, 255) : BaseColor.WHITE;

            for (int j = 0; j < data.GetLength(1); j++) {
                PdfPCell cell;

                if (j == 1 && !string.IsNullOrEmpty(data[i, j])) {
                    try {
                        Image img = Image.GetInstance(new Uri(data[i, j]));
                        img.ScaleAbsolute(90f, 75f);
                        cell = new PdfPCell(img) {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            VerticalAlignment = Element.ALIGN_MIDDLE,
                            Padding = 4f
                        };
                    }
                    catch {
                        cell = new PdfPCell(new Phrase("Image not found", cellFont)) {
                            VerticalAlignment = Element.ALIGN_MIDDLE,
                            HorizontalAlignment = Element.ALIGN_CENTER
                        };
                    }
                } else {
                    cell = new PdfPCell(new Phrase(data[i, j], cellFont)) {
                        VerticalAlignment = Element.ALIGN_MIDDLE
                    };
                }

                cell.BackgroundColor = rowColor;
                table.AddCell(cell);
            }
        }
        doc.Add(table);
    }
}