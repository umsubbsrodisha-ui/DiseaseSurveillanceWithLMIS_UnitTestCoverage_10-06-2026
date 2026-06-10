using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UPHC.SurveillanceDashboard.Migrations
{
    /// <inheritdoc />
    public partial class _0206LMIS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "CaseRecords",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HouseNoOrStreet",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "CaseRecords",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locality",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "CaseRecords",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pincode",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "CaseRecords",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ward",
                table: "CaseRecords",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "District",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "HouseNoOrStreet",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Locality",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Pincode",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "State",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "Ward",
                table: "CaseRecords");
        }
    }
}
