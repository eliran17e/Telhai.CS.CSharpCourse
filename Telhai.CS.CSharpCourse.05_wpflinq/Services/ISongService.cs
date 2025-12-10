using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telhai.CS.CSharpCourse._05_wpflinq.Models;

namespace Telhai.CS.CSharpCourse._05_wpflinq.Services
{
    public interface ISongService
    {
        public List<Song> GenerateSongs(int count);
    }
}
