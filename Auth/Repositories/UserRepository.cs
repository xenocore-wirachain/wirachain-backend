using wirachain_backend.Auth.Domain.Models;
using wirachain_backend.Auth.Domain.Repositories;
using wirachain_backend.Shared.Persistence.Context;
using wirachain_backend.Shared.Persistence.Repositories;

namespace wirachain_backend.Auth.Repositories;

public class UserRepository(AppDbContext context) : BaseRepository<User, Guid>(context), IUserRepository
{
   
}