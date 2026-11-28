using FuelAccounting.Data;
using FuelAccounting.Repositories;
using FuelAccounting.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace FuelAccounting
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormFuelAccounting>());
        }

        private static IUnityContainer CreateContainer()
        {
            var logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            var container = new UnityContainer();

            container.RegisterInstance<ILogger>(logger);
            container.RegisterType<DataContext>(new TransientLifetimeManager());

            container.RegisterType<ICarRepository, CarRepository>(new TransientLifetimeManager());
            container.RegisterType<IDriverRepository, DriverRepository>(new TransientLifetimeManager());
            container.RegisterType<IFuelRepository, FuelRepository>(new TransientLifetimeManager());
            container.RegisterType<IFuelReplenishmentRepository, FuelReplenishmentRepository>(new TransientLifetimeManager());
            container.RegisterType<IFuelingCarRepository, FuelingCarRepository>(new TransientLifetimeManager());

            return container;
        }
    }
}