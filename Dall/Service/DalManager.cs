using Dal.Api;
using Dal.Model;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Dal.Service
{
    public class DalManager : IDal
    {
        public IMeasurment Measure { get; }

        public IStation Station { get; }

        public ISummery Summery { get; }
        public DalManager()
        {
            ServiceCollection Service = new ServiceCollection();
            Service.AddSingleton<mycontext>();
            Service.AddScoped<IMeasurment, MeasurmentService>();
            Service.AddScoped<IStation, StationService>();
            Service.AddScoped<ISummery, SummeryService>();
            Service.AddDbContext<mycontext>(options => options.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=M:\\the_project\\my_data_base.mdf;Integrated Security=True;Connect Timeout=30"));
            ServiceProvider ServiceDal = Service.BuildServiceProvider();
            Measure = ServiceDal.GetRequiredService<IMeasurment>();
            Station = ServiceDal.GetRequiredService<IStation>();
            Summery = ServiceDal.GetRequiredService<ISummery>();
        }
    }
}
