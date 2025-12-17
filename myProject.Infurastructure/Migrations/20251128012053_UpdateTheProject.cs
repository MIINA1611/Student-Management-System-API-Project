using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myProject.Infurastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTheProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OverallCreditsHours",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditsOfSemster",
                table: "Enrollments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StatusCoure",
                table: "Course_Offerings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OverallCreditsHours",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CreditsOfSemster",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StatusCoure",
                table: "Course_Offerings");
        }
    }
}
