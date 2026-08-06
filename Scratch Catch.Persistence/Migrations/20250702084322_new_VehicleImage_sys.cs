using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scratch_Catch.Persistence.Migrations {
    /// <inheritdoc />
    public partial class new_VehicleImage_sys : Migration {
        /// <inheritdoc />
        protected override void Up (MigrationBuilder migrationBuilder) {
            migrationBuilder.AlterColumn<Guid>(
                name: "RearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "OffsideRearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "OffsideFrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "NearSideRearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "NearSideFrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "FrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AddColumn<bool>(
                name: "FrontDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FrontDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "NearSideFrontDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NearSideFrontDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "NearSideRearDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NearSideRearDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "OffsideFrontDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OffsideFrontDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "OffsideRearDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OffsideRearDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "RearDamage",
                table: "VehicleImage",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RearDescription",
                table: "VehicleImage",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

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

        /// <inheritdoc />
        protected override void Down (MigrationBuilder migrationBuilder) {
            migrationBuilder.DropColumn(
                name: "FrontDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "FrontDescription",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "NearSideFrontDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "NearSideFrontDescription",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "NearSideRearDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "NearSideRearDescription",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "OffsideFrontDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "OffsideFrontDescription",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "OffsideRearDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "OffsideRearDescription",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "RearDamage",
                table: "VehicleImage");

            migrationBuilder.DropColumn(
                name: "RearDescription",
                table: "VehicleImage");

            migrationBuilder.AlterColumn<Guid>(
                name: "RearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "OffsideRearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "OffsideFrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "NearSideRearFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "NearSideFrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<Guid>(
                name: "FrontFileId",
                table: "VehicleImage",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a1450d11-4a4e-402a-a94e-59d29bba6f81"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "36ed7090-f0fb-4d5b-8f0f-0ff6f5843884", new DateTime(2025, 6, 24, 13, 0, 34, 907, DateTimeKind.Local).AddTicks(1048), "AQAAAAIAAYagAAAAECO4kAgmX/Fl9AhfoMUhcza5F+DC915uc7sWVKpn+rmzvE1LNlS5aU4DGytEnxKFEw==", "60ccd8e5-d54d-4771-9f7c-86fdf226cf4a", new DateTime(2025, 6, 24, 13, 0, 34, 907, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("fd98f5ef-1c0a-4c71-94c6-fcefa42fa0c0"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "f82eb5c0-a2ae-4956-9220-0ce9574a91ba", new DateTime(2025, 6, 24, 13, 0, 34, 976, DateTimeKind.Local).AddTicks(381), "AQAAAAIAAYagAAAAEGCpcCxdveQR6WkYFL+KuGziMg3aAobDIUbCbYaMj8BGtbYwsgBq7/3dZc5+9apV2g==", "a683671d-fb00-4bd1-b619-fc4a570ebc02", new DateTime(2025, 6, 24, 13, 0, 34, 976, DateTimeKind.Local).AddTicks(397) });

            migrationBuilder.UpdateData(
                table: "SystemFile",
                keyColumn: "Id",
                keyValue: new Guid("d6814787-0f1e-4389-b48e-dff0f2b36ca7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 6, 24, 13, 0, 34, 990, DateTimeKind.Local).AddTicks(3842), new DateTime(2025, 6, 24, 13, 0, 34, 990, DateTimeKind.Local).AddTicks(3847) });
        }
    }
}
