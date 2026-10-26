using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class AiSchemaTests
{
    private static ApplicationDbContext Postgres() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseNpgsql("Host=127.0.0.1;Port=1;Database=scaffold;Username=unused", o => o.UseVector()).Options);

    [Fact]
    public void AiTablesHaveCompositeGenerationRelationshipAndVectorDimension()
    {
        using var db = Postgres();
        var index = db.Model.FindEntityType(typeof(AiCourseIndex))!;
        Assert.Equal("ai", index.GetSchema());
        Assert.Equal("course_indexes", index.GetTableName());
        Assert.Equal(new[] { "CourseId", "GenerationId" }, index.FindPrimaryKey()!.Properties.Select(x => x.Name));
        var chunk = db.Model.FindEntityType(typeof(AiChunk))!;
        Assert.Equal("vector(768)", chunk.FindProperty("Embedding")!.GetColumnType());
        Assert.False(chunk.FindProperty("Embedding")!.IsNullable);
        var fk = Assert.Single(chunk.GetForeignKeys());
        Assert.Equal(new[] { "CourseId", "GenerationId" }, fk.Properties.Select(x => x.Name));
        Assert.Equal(typeof(AiCourseIndex), fk.PrincipalEntityType.ClrType);
        Assert.Contains(index.GetIndexes(), x => x.IsUnique && x.GetFilter() == "is_active");
        Assert.DoesNotContain(db.Model.GetEntityTypes().Where(x => x.GetSchema() == "ai"),
            x => x.GetProperties().Any(p => p.Name is "CreatedBy"));
    }

    [Fact]
    public void AiSchemaDoesNotEnterNonPostgresBusinessTestModels()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        Assert.Null(db.Model.FindEntityType(typeof(AiChunk)));
        Assert.Null(db.Model.FindEntityType(typeof(AiCourseIndex)));
        Assert.Null(db.Model.FindEntityType(typeof(AiReindexJob)));
        Assert.Null(db.Model.FindEntityType(typeof(AiChatSession)));
        Assert.Null(db.Model.FindEntityType(typeof(AiChatHistory)));
        Assert.NotNull(db.Model.FindEntityType(typeof(Course)));
    }

    [Fact]
    public void AiChatSchemaUsesOneSessionPerUserCourseAndStoresJsonSources()
    {
        using var db = Postgres();
        var session = db.Model.FindEntityType(typeof(AiChatSession))!;
        Assert.Equal("ai", session.GetSchema());
        Assert.Equal("chat_sessions", session.GetTableName());
        Assert.Contains(session.GetIndexes(), x => x.IsUnique && x.GetDatabaseName() == "ux_chat_sessions_user_course");

        var history = db.Model.FindEntityType(typeof(AiChatHistory))!;
        Assert.Equal("chat_history", history.GetTableName());
        Assert.Equal("jsonb", history.FindProperty(nameof(AiChatHistory.Sources))!.GetColumnType());
        var foreignKey = Assert.Single(history.GetForeignKeys());
        Assert.Equal(typeof(AiChatSession), foreignKey.PrincipalEntityType.ClrType);
        Assert.Equal(DeleteBehavior.Cascade, foreignKey.DeleteBehavior);
    }

    [Fact]
    public void AiMigrationContainsOnlyAiTablesAndPreservesExtensionOnRollback()
    {
        using var db = Postgres();
        var scripts = db.GetService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>();
        var sql = scripts.GenerateScript("20261010092709_AddApplicationUserDescription", "AddAiRagSchema");
        Assert.Contains("ai.course_indexes", sql);
        Assert.Contains("vector(768)", sql);
        Assert.DoesNotContain("ALTER TABLE public.", sql);
        var down = scripts.GenerateScript("AddAiRagSchema", "20261010092709_AddApplicationUserDescription");
        Assert.DoesNotContain("DROP EXTENSION", down, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DROP SCHEMA", down, StringComparison.OrdinalIgnoreCase);

        var chatSql = scripts.GenerateScript("AddVoucherGrantSchema", "AddAiChatHistory");
        Assert.Contains("ai.chat_sessions", chatSql);
        Assert.Contains("ai.chat_history", chatSql);
        Assert.DoesNotContain("UserVouchers", chatSql);
    }
}
