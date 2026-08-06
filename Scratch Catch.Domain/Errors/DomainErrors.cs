namespace Scratch_Catch.Domain.Errors;
public static class DomainErrors {
    public static class DatabaseBackup {
        public static readonly Error DatabaseBackupNotFound = new("Database backup not found");
    }
    public static class ImageRequest {
        public static Error NotFound => new("Request not found");
    }

    public static class SystemFile {
        public static readonly Error FileIsEmpty = new("The file is empty");

        public static readonly Error FileIsNotImage = new("The file is not an image");

        public static readonly Error FileIsLarge = new("The file size is large");

        public static readonly Error FileNotFound = new("File not found");
    }
    public static class Vehicle {
        public static readonly Error VehicleNotFound = new("Vehicle Not Found");
    }
    public static class Profile {
        public static readonly Error ProfileNotFound = new("Profile Not Found");
    }
    public static class VehicleImage {
        public static readonly Error VehicleImageNotFound = new("VehicleImage Not Found");
    }
    public static class CustomerEr {
        public static readonly Error CustomerNotFound = new("Customer Not Found");
    }

    public static class Report {
        public static readonly Error ReportNotFound = new("Report Not Found");
        public static readonly Error VehicleNotAvailable = new("Vehicle Not Available");
    }
    public static class VehicleImageErrors {
        public static Error NotFound => new("Vehicle image not found");
        public static Error InvalidOperation => new("Invalid vehicle image operation");
        public static Error FileNotFound => new("Associated file not found");
    }

    public static class FirstName {
        public static readonly Func<int, Error> FirstNameTooLong = maxLength => new Error(nameof(FirstNameTooLong));
    }

    public static class LastName {
        public static readonly Error LastNameEmpty = new(nameof(LastNameEmpty));

        public static readonly Func<int, Error> LastNameTooLong = maxLength => new Error(nameof(LastNameTooLong));
    }

    public static class Mobile {
        public static readonly Error MobileEmpty = new(nameof(MobileEmpty));

        public static readonly Func<int, Error> MobileLength = length => new Error(nameof(MobileLength));
    }

    public static class NationalCode {
        public static readonly Error NationalCodeEmpty = new(nameof(NationalCodeEmpty));

        public static readonly Func<int, Error> NationalCodeLength = length => new Error(nameof(NationalCodeLength));
    }
}
