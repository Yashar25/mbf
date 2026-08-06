using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scratch_Catch.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class profile_sub_all : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EndSubDate",
                table: "Profile",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartSubDate",
                table: "Profile",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a1450d11-4a4e-402a-a94e-59d29bba6f81"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "5b563908-1db6-40cb-afc1-8e479608e4d7", new DateTime(2025, 11, 25, 0, 27, 54, 747, DateTimeKind.Local).AddTicks(9373), "AQAAAAIAAYagAAAAEKs8RDwm+j2dDKcb+pAjlq/05KIhPjApDKNS8buKifDXFkDa2SxdUAYLAISI7vS6tw==", "d2f5b6f2-4387-402f-b011-84dbc31de016", new DateTime(2025, 11, 25, 0, 27, 54, 747, DateTimeKind.Local).AddTicks(9374) });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("fd98f5ef-1c0a-4c71-94c6-fcefa42fa0c0"),
                columns: new[] { "ConcurrencyStamp", "CreatedAt", "PasswordHash", "SecurityStamp", "UpdatedAt" },
                values: new object[] { "090e06ed-b00c-44cd-8ee3-d6d75bffa925", new DateTime(2025, 11, 25, 0, 27, 54, 812, DateTimeKind.Local).AddTicks(7940), "AQAAAAIAAYagAAAAEKokCrjO91TUqkv3vr4VUbfhM1Ky9DppszXthW7ECAwElVGNueYnwvJ7XbD2GmDkUA==", "c2f3507f-fbbf-46e1-9dba-a7eb3e881eb2", new DateTime(2025, 11, 25, 0, 27, 54, 812, DateTimeKind.Local).AddTicks(7949) });

            migrationBuilder.UpdateData(
                table: "SystemFile",
                keyColumn: "Id",
                keyValue: new Guid("d6814787-0f1e-4389-b48e-dff0f2b36ca7"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 25, 0, 27, 54, 832, DateTimeKind.Local).AddTicks(7254), new DateTime(2025, 11, 25, 0, 27, 54, 832, DateTimeKind.Local).AddTicks(7262) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndSubDate",
                table: "Profile");

            migrationBuilder.DropColumn(
                name: "StartSubDate",
                table: "Profile");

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
    }
}
