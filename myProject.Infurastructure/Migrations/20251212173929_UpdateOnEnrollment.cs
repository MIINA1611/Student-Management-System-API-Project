using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myProject.Infurastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOnEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Courses_Course_Id",
                table: "Enrollments");

            migrationBuilder.AlterColumn<Guid>(
                name: "Course_Id",
                table: "Enrollments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Courses_Course_Id",
                table: "Enrollments",
                column: "Course_Id",
                principalTable: "Courses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Courses_Course_Id",
                table: "Enrollments");

            migrationBuilder.AlterColumn<Guid>(
                name: "Course_Id",
                table: "Enrollments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Courses_Course_Id",
                table: "Enrollments",
                column: "Course_Id",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
