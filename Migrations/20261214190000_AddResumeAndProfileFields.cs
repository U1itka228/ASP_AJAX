using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace aspnetWebApp.Migrations;

public partial class AddResumeAndProfileFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "AboutMe", table: "AspNetUsers", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "City", table: "AspNetUsers", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "Education", table: "AspNetUsers", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "City", table: "Students", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "DesiredPosition", table: "Students", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "EmploymentType", table: "Students", type: "TEXT", nullable: true);
        migrationBuilder.AddColumn<string>(name: "Experience", table: "Students", type: "TEXT", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "AboutMe", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "City", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "Education", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "City", table: "Students");
        migrationBuilder.DropColumn(name: "DesiredPosition", table: "Students");
        migrationBuilder.DropColumn(name: "EmploymentType", table: "Students");
        migrationBuilder.DropColumn(name: "Experience", table: "Students");
    }
}
