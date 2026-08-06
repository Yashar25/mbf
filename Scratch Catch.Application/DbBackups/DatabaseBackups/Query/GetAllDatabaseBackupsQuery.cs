namespace Scratch_Catch.Application.DbBackups.DatabaseBackups.Query;
public sealed record GetAllDatabaseBackupsQuery (int? Page, int? PageSize)
    : IQuery<PagedResponse<IEnumerable<DatabaseBackupResponse>>>;
