using GestorBoletos.Domain.Entities;

namespace GestorBoletos.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);

    Task AddAsync(User user);
}
