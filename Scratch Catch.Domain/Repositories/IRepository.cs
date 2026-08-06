namespace Scratch_Catch.Domain.Repositories;
public interface IRepository<T, TKey> : IRepositoryBase<T> where T : Entity<TKey> {
}