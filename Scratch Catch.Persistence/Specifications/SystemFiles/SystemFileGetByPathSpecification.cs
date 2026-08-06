namespace Scratch_Catch.Persistence.Specifications.SystemFiles;

public class SystemFileGetByPathSpecification : SingleResultSpecification<SystemFile> {
    public SystemFileGetByPathSpecification (string path) {
        Query.Where(f => f.FilePath == path);
    }
}