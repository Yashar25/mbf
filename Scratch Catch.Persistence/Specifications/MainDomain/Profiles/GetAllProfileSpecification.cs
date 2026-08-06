namespace Scratch_Catch.Persistence.Specifications.MainDomain.Profiles;
internal class GetAllProfileSpecification : Specification<Profile> {
    public GetAllProfileSpecification () {
        Query.Where(r => r.Id == r.Id);
    }
}
