// -----------------------------------------------------------------------------
// File: AppDbContextBootstrapper.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Persistence/AppDbContextBootstrapper.cs
// Summary:
//   Implements the AppDbContextBootstrapper component.
//
// Responsibilities:
//   - Provide the implementation for AppDbContextBootstrapper
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace SparkFlow.Server.Infrastructure.Persistence;

public static class AppDbContextBootstrapper
{
    public static async Task EnsureCreatedAndUpgradedAsync(
        AppDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (!dbContext.Database.IsSqlite())
        {
            return;
        }

        var connection = dbContext.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await EnsureAgentColumnsAsync(connection, cancellationToken);
            await EnsureFarmColumnsAsync(connection, cancellationToken);
            await EnsureFarmGoalColumnsAsync(connection, cancellationToken);
            await EnsureFarmSnapshotColumnsAsync(connection, cancellationToken);
            await EnsureJobColumnsAsync(connection, cancellationToken);
            await EnsureIndexesAsync(connection, cancellationToken);
        }
        finally
        {
            await connection.CloseAsync();
        }
    }

    private static async Task EnsureAgentColumnsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, "Agents", cancellationToken);

        if (existingColumns.Count == 0)
        {
            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText =
                """
                CREATE TABLE IF NOT EXISTS Agents (
                    AgentId TEXT PRIMARY KEY,
                    InstallationId TEXT NOT NULL,
                    MachineFingerprint TEXT NOT NULL,
                    ProtocolVersion TEXT NOT NULL,
                    AgentAuthTokenHash TEXT NULL,
                    DisplayName TEXT NOT NULL,
                    HostName TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    LastSeen TEXT NOT NULL,
                    IsOnline INTEGER NOT NULL,
                    AdminState TEXT NOT NULL,
                    TrustState TEXT NOT NULL,
                    RuntimeState TEXT NOT NULL
                );
                """;

            await createTableCommand.ExecuteNonQueryAsync(cancellationToken);
            return;
        }

        var requiredColumns = new[]
        {
            ("InstallationId", "TEXT NOT NULL DEFAULT ''"),
            ("MachineFingerprint", "TEXT NOT NULL DEFAULT ''"),
            ("ProtocolVersion", "TEXT NOT NULL DEFAULT ''"),
            ("AgentAuthTokenHash", "TEXT NULL"),
            ("DisplayName", "TEXT NOT NULL DEFAULT ''"),
            ("HostName", "TEXT NOT NULL DEFAULT ''"),
            ("CreatedAt", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("LastSeen", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("IsOnline", "INTEGER NOT NULL DEFAULT 0"),
            ("AdminState", "TEXT NOT NULL DEFAULT 'PendingApproval'"),
            ("TrustState", "TEXT NOT NULL DEFAULT 'Trusted'"),
            ("RuntimeState", "TEXT NOT NULL DEFAULT 'Offline'")
        };

        foreach (var (columnName, definition) in requiredColumns)
        {
            if (existingColumns.Contains(columnName))
            {
                continue;
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER TABLE Agents ADD COLUMN {columnName} {definition};";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<HashSet<string>> GetExistingColumnsAsync(
        DbConnection connection,
        string tableName,
        CancellationToken cancellationToken)
    {
        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        await using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info('{tableName}');";

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            columns.Add(reader.GetString(1));
        }

        return columns;
    }

    private static async Task EnsureFarmColumnsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, "Farms", cancellationToken);

        if (existingColumns.Count == 0)
        {
            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText =
                """
                CREATE TABLE IF NOT EXISTS Farms (
                    FarmId TEXT PRIMARY KEY,
                    AgentId TEXT NOT NULL,
                    ProfileId TEXT NOT NULL,
                    GameId TEXT NOT NULL,
                    DisplayName TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    CreatedAtUtc TEXT NOT NULL,
                    UpdatedAtUtc TEXT NOT NULL,
                    LastStartedAtUtc TEXT NULL,
                    LastStoppedAtUtc TEXT NULL,
                    LastProgressAtUtc TEXT NULL,
                    LastError TEXT NULL
                );
                """;

            await createTableCommand.ExecuteNonQueryAsync(cancellationToken);
            return;
        }

        var requiredColumns = new[]
        {
            ("AgentId", "TEXT NOT NULL DEFAULT ''"),
            ("ProfileId", "TEXT NOT NULL DEFAULT ''"),
            ("GameId", "TEXT NOT NULL DEFAULT ''"),
            ("DisplayName", "TEXT NOT NULL DEFAULT ''"),
            ("Status", "TEXT NOT NULL DEFAULT 'Stopped'"),
            ("CreatedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("UpdatedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("LastStartedAtUtc", "TEXT NULL"),
            ("LastStoppedAtUtc", "TEXT NULL"),
            ("LastProgressAtUtc", "TEXT NULL"),
            ("LastError", "TEXT NULL")
        };

        foreach (var (columnName, definition) in requiredColumns)
        {
            if (existingColumns.Contains(columnName))
            {
                continue;
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER TABLE Farms ADD COLUMN {columnName} {definition};";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task EnsureFarmGoalColumnsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, "FarmGoals", cancellationToken);

        if (existingColumns.Count == 0)
        {
            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText =
                """
                CREATE TABLE IF NOT EXISTS FarmGoals (
                    FarmGoalId TEXT PRIMARY KEY,
                    FarmId TEXT NOT NULL,
                    Kind TEXT NOT NULL,
                    ParametersJson TEXT NOT NULL,
                    Priority INTEGER NOT NULL DEFAULT 0,
                    Status TEXT NOT NULL,
                    CreatedAtUtc TEXT NOT NULL,
                    UpdatedAtUtc TEXT NOT NULL
                );
                """;

            await createTableCommand.ExecuteNonQueryAsync(cancellationToken);
            return;
        }

        var requiredColumns = new[]
        {
            ("FarmId", "TEXT NOT NULL DEFAULT ''"),
            ("Kind", "TEXT NOT NULL DEFAULT 'ReachCastleLevel'"),
            ("ParametersJson", "TEXT NOT NULL DEFAULT '{}'"),
            ("Priority", "INTEGER NOT NULL DEFAULT 0"),
            ("Status", "TEXT NOT NULL DEFAULT 'Active'"),
            ("CreatedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("UpdatedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'")
        };

        foreach (var (columnName, definition) in requiredColumns)
        {
            if (existingColumns.Contains(columnName))
            {
                continue;
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER TABLE FarmGoals ADD COLUMN {columnName} {definition};";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task EnsureFarmSnapshotColumnsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, "FarmSnapshots", cancellationToken);

        if (existingColumns.Count == 0)
        {
            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText =
                """
                CREATE TABLE IF NOT EXISTS FarmSnapshots (
                    FarmSnapshotId TEXT PRIMARY KEY,
                    FarmId TEXT NOT NULL,
                    CastleLevel INTEGER NULL,
                    Food INTEGER NULL,
                    Wood INTEGER NULL,
                    Stone INTEGER NULL,
                    Gold INTEGER NULL,
                    TroopCount INTEGER NULL,
                    ScreenState TEXT NULL,
                    TutorialActive INTEGER NOT NULL DEFAULT 0,
                    RawStateJson TEXT NOT NULL,
                    CapturedAtUtc TEXT NOT NULL
                );
                """;

            await createTableCommand.ExecuteNonQueryAsync(cancellationToken);
            return;
        }

        var requiredColumns = new[]
        {
            ("FarmId", "TEXT NOT NULL DEFAULT ''"),
            ("CastleLevel", "INTEGER NULL"),
            ("Food", "INTEGER NULL"),
            ("Wood", "INTEGER NULL"),
            ("Stone", "INTEGER NULL"),
            ("Gold", "INTEGER NULL"),
            ("TroopCount", "INTEGER NULL"),
            ("ScreenState", "TEXT NULL"),
            ("TutorialActive", "INTEGER NOT NULL DEFAULT 0"),
            ("RawStateJson", "TEXT NOT NULL DEFAULT '{}'"),
            ("CapturedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'")
        };

        foreach (var (columnName, definition) in requiredColumns)
        {
            if (existingColumns.Contains(columnName))
            {
                continue;
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER TABLE FarmSnapshots ADD COLUMN {columnName} {definition};";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task EnsureJobColumnsAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        var existingColumns = await GetExistingColumnsAsync(connection, "Jobs", cancellationToken);

        if (existingColumns.Count == 0)
        {
            await using var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText =
                """
                CREATE TABLE IF NOT EXISTS Jobs (
                    JobId TEXT PRIMARY KEY,
                    TargetAgentId TEXT NULL,
                    AssignedAgentId TEXT NULL,
                    ModuleName TEXT NOT NULL,
                    TaskName TEXT NOT NULL,
                    PayloadJson TEXT NOT NULL,
                    Status TEXT NOT NULL,
                    AttemptCount INTEGER NOT NULL DEFAULT 0,
                    CreatedAtUtc TEXT NOT NULL,
                    AssignedAtUtc TEXT NULL,
                    LeaseExpiresAtUtc TEXT NULL,
                    StartedAtUtc TEXT NULL,
                    CompletedAtUtc TEXT NULL,
                    ErrorMessage TEXT NULL,
                    OutputJson TEXT NULL
                );
                """;

            await createTableCommand.ExecuteNonQueryAsync(cancellationToken);
            return;
        }

        var requiredColumns = new[]
        {
            ("TargetAgentId", "TEXT NULL"),
            ("AssignedAgentId", "TEXT NULL"),
            ("ModuleName", "TEXT NOT NULL DEFAULT ''"),
            ("TaskName", "TEXT NOT NULL DEFAULT ''"),
            ("PayloadJson", "TEXT NOT NULL DEFAULT '{}'"),
            ("Status", "TEXT NOT NULL DEFAULT 'Pending'"),
            ("AttemptCount", "INTEGER NOT NULL DEFAULT 0"),
            ("CreatedAtUtc", "TEXT NOT NULL DEFAULT '1970-01-01T00:00:00+00:00'"),
            ("AssignedAtUtc", "TEXT NULL"),
            ("LeaseExpiresAtUtc", "TEXT NULL"),
            ("StartedAtUtc", "TEXT NULL"),
            ("CompletedAtUtc", "TEXT NULL"),
            ("ErrorMessage", "TEXT NULL"),
            ("OutputJson", "TEXT NULL")
        };

        foreach (var (columnName, definition) in requiredColumns)
        {
            if (existingColumns.Contains(columnName))
            {
                continue;
            }

            await using var command = connection.CreateCommand();
            command.CommandText = $"ALTER TABLE Jobs ADD COLUMN {columnName} {definition};";
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task EnsureIndexesAsync(
        DbConnection connection,
        CancellationToken cancellationToken)
    {
        await EnsureIndexAsync(
            connection,
            """
            CREATE UNIQUE INDEX IF NOT EXISTS IX_Farms_AgentId_ProfileId
            ON Farms(AgentId, ProfileId);
            """,
            "IX_Farms_AgentId_ProfileId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Farms_AgentId
            ON Farms(AgentId);
            """,
            "IX_Farms_AgentId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Farms_Status
            ON Farms(Status);
            """,
            "IX_Farms_Status",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_FarmGoals_FarmId
            ON FarmGoals(FarmId);
            """,
            "IX_FarmGoals_FarmId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_FarmGoals_FarmId_Status
            ON FarmGoals(FarmId, Status);
            """,
            "IX_FarmGoals_FarmId_Status",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_FarmSnapshots_FarmId
            ON FarmSnapshots(FarmId);
            """,
            "IX_FarmSnapshots_FarmId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_FarmSnapshots_FarmId_CapturedAtUtc
            ON FarmSnapshots(FarmId, CapturedAtUtc);
            """,
            "IX_FarmSnapshots_FarmId_CapturedAtUtc",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE UNIQUE INDEX IF NOT EXISTS IX_Agents_AgentAuthTokenHash
            ON Agents(AgentAuthTokenHash)
            WHERE AgentAuthTokenHash IS NOT NULL;
            """,
            "IX_Agents_AgentAuthTokenHash",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE UNIQUE INDEX IF NOT EXISTS IX_Agents_InstallationId_MachineFingerprint
            ON Agents(InstallationId, MachineFingerprint);
            """,
            "IX_Agents_InstallationId_MachineFingerprint",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Jobs_Status
            ON Jobs(Status);
            """,
            "IX_Jobs_Status",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Jobs_TargetAgentId
            ON Jobs(TargetAgentId);
            """,
            "IX_Jobs_TargetAgentId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Jobs_AssignedAgentId
            ON Jobs(AssignedAgentId);
            """,
            "IX_Jobs_AssignedAgentId",
            cancellationToken);

        await EnsureIndexAsync(
            connection,
            """
            CREATE INDEX IF NOT EXISTS IX_Jobs_LeaseExpiresAtUtc
            ON Jobs(LeaseExpiresAtUtc);
            """,
            "IX_Jobs_LeaseExpiresAtUtc",
            cancellationToken);
    }

    private static async Task EnsureIndexAsync(
        DbConnection connection,
        string sql,
        string indexName,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;

        try
        {
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Failed to ensure SQLite index '{indexName}'. Existing data may not satisfy the current schema.",
                exception);
        }
    }
}
