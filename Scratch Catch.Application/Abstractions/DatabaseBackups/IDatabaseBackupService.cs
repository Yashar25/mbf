namespace Scratch_Catch.Application.Abstractions.DatabaseBackups;
public interface IDatabaseBackupService {
    void MakeBackup (string outputFolderPath);
}
