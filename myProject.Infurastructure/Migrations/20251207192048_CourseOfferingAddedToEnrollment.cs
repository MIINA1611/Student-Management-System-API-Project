using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myProject.Infurastructure.Migrations
{
    /// <inheritdoc />
    public partial class CourseOfferingAddedToEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CourseOffering_Id",
                table: "Enrollments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseOffering_Id",
                table: "Enrollments",
                column: "CourseOffering_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Course_Offerings_CourseOffering_Id",
                table: "Enrollments",
                column: "CourseOffering_Id",
                principalTable: "Course_Offerings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Course_Offerings_CourseOffering_Id",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_CourseOffering_Id",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CourseOffering_Id",
                table: "Enrollments");
        }
    }
}
