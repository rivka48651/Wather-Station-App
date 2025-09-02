using Bl.Api;
using Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Dal.Api;
using Dal.Service;



namespace Bl.Serves
{
    public class BlManager : IBl
    {
        public Bl.Api.IMeasurment measure { get; }
        public Bl.Api.IStation state { get; }
        public Bl.Api.ISummery summery { get; }

        public BlManager()
        {
            ServiceCollection src = new ServiceCollection();
            src.AddSingleton<IDal, DalManager>();
            src.AddScoped<Bl.Api.IMeasurment, MeasurmentService>();
            src.AddScoped<Bl.Api.IStation, StationService>();
            src.AddScoped<Bl.Api.ISummery, SummeryService>();
            ServiceProvider serviceProvider = src.BuildServiceProvider();
            measure = serviceProvider.GetRequiredService<Bl.Api.IMeasurment>();
            state = serviceProvider.GetRequiredService<Bl.Api.IStation>();
            summery = serviceProvider.GetRequiredService<Bl.Api.ISummery>();
        }
    }
}
