using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dal.Model;

namespace Dal.Api
{
    public interface IDal
    {
        public IMeasurment Measure { get; }
        public IStation Station { get; }
        public ISummery Summery { get; }
    }
}
