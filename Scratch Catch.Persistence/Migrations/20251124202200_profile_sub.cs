using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scratch_Catch.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class profile_sub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Subscription",
                table: "Profile",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a1450d11-4a4e-402a-a94e-59d29bba6f81"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "11fad9e3-d543-474d-a551-ecd7a3ee9aa5", new DateTime(2025, 11, 24, 23, 52, 0, 261, DateTimeKind.Local).AddTicks(5742), "AQAAAAIAAYagAAAAENb41BWY8ee3Safk8NNXWzVKaripaGwukCfKWDRK2Dx/JKzj5FFx841wzsXaDyQH9Q==", "28f41259-0ff3-4f9b-8a31-08113982048f", new DateTime(2025, 11, 24, 23, 52, 0, 261, DateTimeKind.Local).AddTicks(5742) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("fd98f5ef-1c0a-4c71-94c6-fcefa42fa0c0"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "8b0076f2-b0e9-4a5f-91d3-bb18d2842ccd", new DateTime(2025, 11, 24, 23, 52, 0, 326, DateTimeKind.Local).AddTicks(6566), "AQAAAAIAAYagAAAAEKXeSwop1a6FWgqRbNnEIdqpXBWI7S+5O/ZNFS92PWRF57bVhHLs56sp7tyEu5FERw==", "81a26200-d52a-4f62-aa0b-2449c2cb847f", new DateTime(2025, 11, 24, 23, 52, 0, 326, DateTimeKind.Local).AddTicks(6585) });

            migrationBuilder.UpdateData(
                table: "SystemFile",
                keyColumn: "Id",
                keyValue: new Guid("d6814787-0f1e-4389-b48e-dff0f2b36ca7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 24, 23, 52, 0, 347, DateTimeKind.Local).AddTicks(3617), new DateTime(2025, 11, 24, 23, 52, 0, 347, DateTimeKind.Local).AddTicks(3624) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Subscription",
                table: "Profile");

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
    }
}
