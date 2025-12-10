using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CSharpCourse._05_wpflinq.Models
{
    public class Song
    {
        public Guid Id { get; private set; } = Guid.NewGuid();  

        public string Artist { get; set; }       

        public string Title { get; set; }        

        public double Duration { get; set; }     // Duration as double (minutes)

        public override string ToString()
        {
            return $"{Artist} - {Title} ({Duration} min)";
        }
    }
}
