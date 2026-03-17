using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12_x_secondServer
{
    public class GPUs
    {
        //A név a backendben a JSON bal oldalán található
        //A típus a jobb oldali rész típusa
        //res.status(200).json({data:GPUs}).end()
        //                      bal : jobb
        public List<string> data { get; set; }
    }
}
