namespace MyApp.Domain.Repositories;

public interface IUnitOfWork
{
    Task CommitAsync();
    void Rollback();
}