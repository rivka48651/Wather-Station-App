using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bl.Api;

namespace Bl.Api
{
    public interface IBl
    {
        public IMeasurment measure { get; }
        public IStation state { get; }
        public ISummery summery { get; }
    }
}
