using Maxcred.FolhaMax.Domain.Core.Interfaces.Repositories;
using Maxcred.FolhaMax.Domain.Models;
using Maxcred.FolhaMax.Infrastructure.Data;

namespace Maxcred.FolhaMax.Infrastructure.Repository.Repositories;

public class RepositoryUser : RepositoryBase<User>, IRepositoryUser
{
    private readonly SqlContext _context;
    public RepositoryUser(SqlContext Context)
        : base(Context)
    {
        _context = Context;
    }
}