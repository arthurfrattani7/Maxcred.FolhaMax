using Autofac;
using Maxcred.FolhaMax.Application.Interfaces;
using Maxcred.FolhaMax.Application.Services;
using Maxcred.FolhaMax.Domain.Core.Interfaces.Repositories;
using Maxcred.FolhaMax.Domain.Core.Interfaces.Services;
using Maxcred.FolhaMax.Domain.Services.Services;
using Maxcred.FolhaMax.Infrastructure.Repository.Repositories;
using Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Interfaces;
using Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Map;

namespace Maxcred.FolhaMax.Infrastructure.CrossCutting.IOC;

public class ConfigurationIOC
{
    public static void Load(ContainerBuilder builder)
    {
        #region Registra IOC

        #region IOC Application
        builder.RegisterType<ApplicationServiceUser>().As<IApplicationServiceUser>();
        #endregion

        #region IOC Services
        builder.RegisterType<ServiceUser>().As<IServiceUser>();
        #endregion

        #region IOC Repositorys SQL
        builder.RegisterType<RepositoryUser>().As<IRepositoryUser>();
        #endregion

        #region IOC Mapper
        builder.RegisterType<MapperUser>().As<IMapperUser>();
        #endregion

        #endregion

    }
}