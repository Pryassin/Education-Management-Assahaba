using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using QuranSchool.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using Xunit;

namespace QuranSchool.IntegrationTests.Persistence;

/// <summary>Checks that submissions sent before the change keep their file.</summary>
public class HomeworkMigrationTests : IAsyncLifetime
{
    private const string Before = "20260101171605_UpdateEntitiesToInheritFromEntity";

    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:17-alpine")
        .Build();

    public Task InitializeAsync() => _dbContainer.StartAsync();

    public Task DisposeAsync() => _dbContainer.DisposeAsync().AsTask();

    [Fact]
    public async Task Migration_ShouldMoveOldFiles_AndBeReversible()
    {
        await using var context = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql(_dbContainer.GetConnectionString()).Options);
        var migrator = context.GetService<IMigrator>();
        await migrator.MigrateAsync(Before);

        var ids = Enumerable.Range(0, 7).Select(_ => Guid.NewGuid()).ToArray();
        var url = $"/files/{Guid.NewGuid()}_My_homework.PDF";
        await context.Database.ExecuteSqlAsync($"""
            INSERT INTO "Users" ("Id","Username","PasswordHash","FullName","Role","CreatedAt","IsDeleted")
                VALUES ({ids[0]},'t','x','T',1,now(),false), ({ids[1]},'s','x','S',2,now(),false);
            INSERT INTO "Classes" ("Id","Name","CreatedAt","IsDeleted") VALUES ({ids[2]},'C',now(),false);
            INSERT INTO "Subjects" ("Id","Name","CreatedAt","IsDeleted") VALUES ({ids[3]},'S',now(),false);
            INSERT INTO "Allocations" ("Id","TeacherId","ClassId","SubjectId","CreatedAt","IsDeleted")
                VALUES ({ids[4]},{ids[0]},{ids[2]},{ids[3]},now(),false);
            INSERT INTO "Assignments" ("Id","AllocationId","Title","DueDate","CreatedAt","IsDeleted")
                VALUES ({ids[5]},{ids[4]},'A','2026-01-01',now(),false);
            INSERT INTO "Submissions" ("Id","AssignmentId","StudentId","FileUrl","Grade","CreatedAt","IsDeleted")
                VALUES ({ids[6]},{ids[5]},{ids[1]},{url},90,now(),false);
            """);

        await migrator.MigrateAsync();

        var submission = await context.Submissions.Include(s => s.Files).SingleAsync();
        submission.Grade.Should().Be(90);
        var file = submission.Files.Should().ContainSingle().Subject;
        file.FileName.Should().Be("My_homework.PDF");
        file.StorageName.Should().Be(url["/files/".Length..]);
        file.ContentType.Should().Be("application/pdf");
        file.OwnerId.Should().Be(ids[1]);

        // A deleted and sent again submission must not block going back.
        await context.Database.ExecuteSqlAsync($"""
            INSERT INTO "Submissions" ("Id","AssignmentId","StudentId","AnswerText","CreatedAt","IsDeleted")
                VALUES ({Guid.NewGuid()},{ids[5]},{ids[1]},'Old',now(),true);
            """);
        await migrator.MigrateAsync(Before);

        var urls = await context.Database.SqlQuery<string>($"""SELECT "FileUrl" AS "Value" FROM "Submissions" """).ToListAsync();
        urls.Should().Equal(url);
    }
}
