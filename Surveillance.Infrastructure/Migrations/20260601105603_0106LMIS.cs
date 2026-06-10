using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UPHC.SurveillanceDashboard.Migrations
{
    /// <inheritdoc />
    public partial class _0106LMIS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "CaseRecords",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DiseaseId",
                table: "CaseRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseRecords_DiseaseId",
                table: "CaseRecords",
                column: "DiseaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_CaseRecords_Diseases_DiseaseId",
                table: "CaseRecords",
                column: "DiseaseId",
                principalTable: "Diseases",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CaseRecords_Diseases_DiseaseId",
                table: "CaseRecords");

            migrationBuilder.DropIndex(
                name: "IX_CaseRecords_DiseaseId",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "CaseRecords");

            migrationBuilder.DropColumn(
                name: "DiseaseId",
                table: "CaseRecords");
        }
    }
}
