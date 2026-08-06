namespace Scratch_Catch.Domain.Repositories;
public interface IReadRepository<T, TKey> : IReadRepositoryBase<T> where T : Entity<TKey> {
}