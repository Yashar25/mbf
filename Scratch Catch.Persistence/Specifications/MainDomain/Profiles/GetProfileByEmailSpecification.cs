namespace Scratch_Catch.Persistence.Specifications.MainDomain.Profiles;
internal class GetProfileByEmailSpecification : Specification<Profile> {
    public GetProfileByEmailSpecification (string Email) {
        Query.Where(m => m.Email == Email);
    }
}
