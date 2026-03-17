using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_x_secondServer
{
    public class GPU
    {
        public string Gpu { get; set; }
        public override string ToString()
        {
            return $"GPU neve: {Gpu}";
        }
    }
}
