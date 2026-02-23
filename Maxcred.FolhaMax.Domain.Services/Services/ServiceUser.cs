using Maxcred.FolhaMax.Domain.Core.Interfaces.Services;
using Maxcred.FolhaMax.Domain.Core.Interfaces.Repositories;
using Maxcred.FolhaMax.Domain.Models;

namespace Maxcred.FolhaMax.Domain.Services.Services;

public class ServiceUser : ServiceBase<User>, IServiceUser
{
    public readonly IRepositoryUser _repositoryCliente;

    public ServiceUser(IRepositoryUser RepositoryCliente)
        : base(RepositoryCliente)
    {
        _repositoryCliente = RepositoryCliente;
    }
}