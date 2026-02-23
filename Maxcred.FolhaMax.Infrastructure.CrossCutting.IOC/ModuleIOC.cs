using Autofac;

namespace Maxcred.FolhaMax.Infrastructure.CrossCutting.IOC;

public class ModuleIOC : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        #region Carrega IOC

        ConfigurationIOC.Load(builder);

        #endregion
    }
}