using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scratch_Catch.Persistence.Migrations {
    /// <inheritdoc />
    public partial class add_SellerId : Migration {
        /// <inheritdoc />
        protected override void Up (MigrationBuilder migrationBuilder) {
            migrationBuilder.AddColumn<Guid>(
                name: "SellerId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<Guid>(
                name: "SellerId",
                table: "Report",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a1450d11-4a4e-402a-a94e-59d29bba6f81"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "5e49c600-4067-4965-92e6-09e85d735b9d", new DateTime(2025, 8, 24, 11, 44, 22, 361, DateTimeKind.Local).AddTicks(7934), "AQAAAAIAAYagAAAAEOEfaJ1ijZQDpkWeVms33w5rwGyq2dHKs3FPr1AtUqV0Y7zodcvGIJc7ze5fltJQQA==", "ae826d0f-7f26-4ee7-b830-2b9104175c02", new DateTime(2025, 8, 24, 11, 44, 22, 361, DateTimeKind.Local).AddTicks(7935) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("fd98f5ef-1c0a-4c71-94c6-fcefa42fa0c0"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "a088ec61-d198-45c8-8dab-13b4716fdb7b", new DateTime(2025, 8, 24, 11, 44, 22, 439, DateTimeKind.Local).AddTicks(7603), "AQAAAAIAAYagAAAAECNTTYDSfMpQQxfHju5U4nlhVirKD8/M0SSo//EfytubRjPe5rqD4TTKLJiKAGnUEQ==", "1571f3f9-ecb0-4790-9172-c58b1da3d7fe", new DateTime(2025, 8, 24, 11, 44, 22, 439, DateTimeKind.Local).AddTicks(7614) });

            migrationBuilder.UpdateData(
                table: "SystemFile",
                keyColumn: "Id",
                keyValue: new Guid("d6814787-0f1e-4389-b48e-dff0f2b36ca7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 8, 24, 11, 44, 22, 479, DateTimeKind.Local).AddTicks(1738), new DateTime(2025, 8, 24, 11, 44, 22, 479, DateTimeKind.Local).AddTicks(1758) });
        }

        /// <inheritdoc />
        protected override void Down (MigrationBuilder migrationBuilder) {
            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "Report");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a1450d11-4a4e-402a-a94e-59d29bba6f81"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "ee0d22ae-4bb7-4a71-a3d7-ead3299b1f8b", new DateTime(2025, 7, 2, 12, 13, 21, 597, DateTimeKind.Local).AddTicks(6062), "AQAAAAIAAYagAAAAEDb1nOT5eaWHcawGRXgpYfRXsW20ym19YHHpIWTk/p/Ed7Nejzbk8dWm76+uTAu5CA==", "7991a350-f42a-48e6-89a2-6ced2771ef8f", new DateTime(2025, 7, 2, 12, 13, 21, 597, DateTimeKind.Local).AddTicks(6062) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("fd98f5ef-1c0a-4c71-94c6-fcefa42fa0c0"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "ec326b62-bf81-4866-9a03-b665694afea7", new DateTime(2025, 7, 2, 12, 13, 21, 687, DateTimeKind.Local).AddTicks(6494), "AQAAAAIAAYagAAAAEJ70sTuUN3rscSVopVwkA1jvecc4bR6D/v/eV/G3IvJRAjtW/aodKy8nQ2OUKjeY5A==", "ce2c0173-f1a1-4da8-8cc1-a2034ac1832e", new DateTime(2025, 7, 2, 12, 13, 21, 687, DateTimeKind.Local).AddTicks(6503) });

            migrationBuilder.UpdateData(
                table: "SystemFile",
                keyColumn: "Id",
                keyValue: new Guid("d6814787-0f1e-4389-b48e-dff0f2b36ca7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 7, 2, 12, 13, 21, 715, DateTimeKind.Local).AddTicks(4397), new DateTime(2025, 7, 2, 12, 13, 21, 715, DateTimeKind.Local).AddTicks(4405) });
        }
    }
}
