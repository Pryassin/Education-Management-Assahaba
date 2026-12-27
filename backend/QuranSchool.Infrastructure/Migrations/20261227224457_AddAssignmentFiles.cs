using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuranSchool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignmentFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignmentId",
                table: "StoredFiles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionFormat",
                table: "Assignments",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StoredFiles_AssignmentId",
                table: "StoredFiles",
                column: "AssignmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_StoredFiles_Assignments_AssignmentId",
                table: "StoredFiles",
                column: "AssignmentId",
                principalTable: "Assignments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StoredFiles_Assignments_AssignmentId",
                table: "StoredFiles");

            migrationBuilder.DropIndex(
                name: "IX_StoredFiles_AssignmentId",
                table: "StoredFiles");

            migrationBuilder.DropColumn(
                name: "AssignmentId",
                table: "StoredFiles");

            migrationBuilder.DropColumn(
                name: "DescriptionFormat",
                table: "Assignments");
        }
    }
}
