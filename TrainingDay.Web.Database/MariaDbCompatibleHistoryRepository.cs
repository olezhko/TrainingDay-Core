using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace TrainingDay.Web.Database;

/// <summary>
/// MySql.EntityFrameworkCore takes the migrations lock with <c>GET_LOCK('__EFMigrationsLock', -1)</c>.
/// MySQL treats -1 as "wait forever", but MariaDB (production) returns NULL for a negative timeout,
/// and the provider then fails with "Unable to cast object of type 'System.DBNull' to type 'System.Int64'".
/// This wraps the provider's (internal) history repository and takes the same lock with a finite timeout,
/// which both servers accept. Everything else is delegated unchanged.
/// Registered in Program.cs with <c>ReplaceService&lt;IHistoryRepository, MariaDbCompatibleHistoryRepository&gt;()</c>.
/// </summary>
public sealed class MariaDbCompatibleHistoryRepository : IHistoryRepository
{
    private const string LockName = "__EFMigrationsLock";
    private const int LockTimeoutSeconds = 600;

    private static readonly Type ProviderRepositoryType =
        Type.GetType("MySql.EntityFrameworkCore.Migrations.Internal.MySQLHistoryRepository, MySql.EntityFrameworkCore", throwOnError: true)!;

    private readonly IHistoryRepository inner;
    private readonly IRelationalConnection connection;

    public MariaDbCompatibleHistoryRepository(HistoryRepositoryDependencies dependencies)
    {
        inner = (IHistoryRepository)Activator.CreateInstance(ProviderRepositoryType, dependencies)!;
        connection = dependencies.Connection;
    }

    public LockReleaseBehavior LockReleaseBehavior => inner.LockReleaseBehavior;

    public bool Exists() => inner.Exists();
    public Task<bool> ExistsAsync(CancellationToken cancellationToken = default) => inner.ExistsAsync(cancellationToken);
    public void Create() => inner.Create();
    public Task CreateAsync(CancellationToken cancellationToken = default) => inner.CreateAsync(cancellationToken);
    public bool CreateIfNotExists() => inner.CreateIfNotExists();
    public Task<bool> CreateIfNotExistsAsync(CancellationToken cancellationToken = default) => inner.CreateIfNotExistsAsync(cancellationToken);
    public IReadOnlyList<HistoryRow> GetAppliedMigrations() => inner.GetAppliedMigrations();
    public Task<IReadOnlyList<HistoryRow>> GetAppliedMigrationsAsync(CancellationToken cancellationToken = default) => inner.GetAppliedMigrationsAsync(cancellationToken);
    public string GetCreateScript() => inner.GetCreateScript();
    public string GetCreateIfNotExistsScript() => inner.GetCreateIfNotExistsScript();
    public string GetInsertScript(HistoryRow row) => inner.GetInsertScript(row);
    public string GetDeleteScript(string migrationId) => inner.GetDeleteScript(migrationId);
    public string GetBeginIfNotExistsScript(string migrationId) => inner.GetBeginIfNotExistsScript(migrationId);
    public string GetBeginIfExistsScript(string migrationId) => inner.GetBeginIfExistsScript(migrationId);
    public string GetEndIfScript() => inner.GetEndIfScript();

    public IMigrationsDatabaseLock AcquireDatabaseLock()
    {
        using var command = CreateCommand($"SELECT GET_LOCK('{LockName}', {LockTimeoutSeconds});");
        EnsureAcquired(command.ExecuteScalar());
        return new MigrationsLock(this);
    }

    public async Task<IMigrationsDatabaseLock> AcquireDatabaseLockAsync(CancellationToken cancellationToken = default)
    {
        await using var command = CreateCommand($"SELECT GET_LOCK('{LockName}', {LockTimeoutSeconds});");
        EnsureAcquired(await command.ExecuteScalarAsync(cancellationToken));
        return new MigrationsLock(this);
    }

    private DbCommand CreateCommand(string sql)
    {
        if (connection.DbConnection.State != ConnectionState.Open)
        {
            connection.Open();
        }

        var command = connection.DbConnection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = connection.CurrentTransaction?.GetDbTransaction();
        return command;
    }

    private static void EnsureAcquired(object? result)
    {
        if (result is null or DBNull || Convert.ToInt64(result) != 1)
        {
            throw new TimeoutException($"Could not acquire the '{LockName}' migrations lock within {LockTimeoutSeconds} seconds.");
        }
    }

    private sealed class MigrationsLock(MariaDbCompatibleHistoryRepository repository) : IMigrationsDatabaseLock
    {
        public IHistoryRepository HistoryRepository => repository;

        public void Dispose()
        {
            using var command = repository.CreateCommand($"SELECT RELEASE_LOCK('{LockName}');");
            command.ExecuteScalar();
        }

        public async ValueTask DisposeAsync()
        {
            await using var command = repository.CreateCommand($"SELECT RELEASE_LOCK('{LockName}');");
            await command.ExecuteScalarAsync();
        }
    }
}
