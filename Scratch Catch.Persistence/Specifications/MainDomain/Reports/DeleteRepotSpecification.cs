namespace Scratch_Catch.Persistence.Specifications.MainDomain.Reports;
internal class DeleteRepotSpecification : Specification<Domain.Entities.MainDomain.Report> {
    public DeleteRepotSpecification (Guid id) {
        Query
            .Where(m => m.Id == id);
    }
}
