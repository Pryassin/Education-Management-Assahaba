using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuranSchool.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHomeworkAnswersAndFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Submissions_AssignmentId_StudentId",
                table: "Submissions");

            migrationBuilder.AddColumn<string>(
                name: "AnswerFormat",
                table: "Submissions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnswerText",
                table: "Submissions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AnswerTitle",
                table: "Submissions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StoredFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmissionId = table.Column<Guid>(type: "uuid", nullable: true),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    StorageName = table.Column<string>(type: "text", nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    LastModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastModifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoredFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoredFiles_Submissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "Submissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StoredFiles_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_AssignmentId_StudentId",
                table: "Submissions",
                columns: new[] { "AssignmentId", "StudentId" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_StoredFiles_OwnerId",
                table: "StoredFiles",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_StoredFiles_SubmissionId",
                table: "StoredFiles",
                column: "SubmissionId");

            // Keep the file of every existing submission. "/files/{guid}_{name}" is the old format.
            migrationBuilder.Sql("""
                INSERT INTO "StoredFiles" ("Id", "OwnerId", "SubmissionId", "FileName", "StorageName",
                    "ContentType", "SizeInBytes", "CreatedAt", "CreatedBy", "IsDeleted")
                SELECT gen_random_uuid(), "StudentId", "Id",
                    COALESCE(NULLIF(LEFT(regexp_replace("FileUrl", '^(/files/[0-9a-fA-F-]{36}_|.*/)', ''), 255), ''), 'file'),
                    regexp_replace("FileUrl", '^/files/', ''),
                    CASE
                        WHEN "FileUrl" ILIKE '%.pdf' THEN 'application/pdf'
                        WHEN "FileUrl" ILIKE '%.png' THEN 'image/png'
                        WHEN "FileUrl" ILIKE '%.jpg' OR "FileUrl" ILIKE '%.jpeg' THEN 'image/jpeg'
                        ELSE 'application/octet-stream'
                    END,
                    0, "CreatedAt", "CreatedBy", "IsDeleted"
                FROM "Submissions"
                WHERE "FileUrl" <> '';
                """);

            migrationBuilder.DropColumn(
                name: "FileUrl",
                table: "Submissions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                table: "Submissions",
                type: "text",
                nullable: false,
                defaultValue: "");

            // The old format holds one file, so only the first one is kept.
            migrationBuilder.Sql("""
                UPDATE "Submissions" s
                SET "FileUrl" = COALESCE((
                    SELECT '/files/' || f."StorageName" FROM "StoredFiles" f
                    WHERE f."SubmissionId" = s."Id" ORDER BY f."CreatedAt" LIMIT 1), '');
                """);

            migrationBuilder.DropTable(
                name: "StoredFiles");

            migrationBuilder.DropIndex(
                name: "IX_Submissions_AssignmentId_StudentId",
                table: "Submissions");

            migrationBuilder.DropColumn(
                name: "AnswerFormat",
                table: "Submissions");

            migrationBuilder.DropColumn(
                name: "AnswerText",
                table: "Submissions");

            migrationBuilder.DropColumn(
                name: "AnswerTitle",
                table: "Submissions");

            // The old index also counts deleted rows, so keep one row per student: the active one,
            // or else the newest.
            migrationBuilder.Sql("""
                DELETE FROM "Submissions" WHERE "Id" IN (
                    SELECT "Id" FROM (
                        SELECT "Id", ROW_NUMBER() OVER (
                            PARTITION BY "AssignmentId", "StudentId"
                            ORDER BY "IsDeleted", "CreatedAt" DESC) AS position
                        FROM "Submissions") ranked
                    WHERE position > 1);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Submissions_AssignmentId_StudentId",
                table: "Submissions",
                columns: new[] { "AssignmentId", "StudentId" },
                unique: true);
        }
    }
}
