using BaseWinformsDI.Interfaces;
using BaseWinformsDI.Repositorios;
using BaseWinformsDI.Servicios;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows.Forms;

namespace BaseWinformsDI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var services = new ServiceCollection();

            services.AddSingleton<IConfiguration>(configuration);
            services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
            services.AddScoped<CategoriaServicio>();

            //  FALTABA ESTO
            services.AddScoped<Form1>();

            var serviceProvider = services.BuildServiceProvider();

            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }
    }
}
