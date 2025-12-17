using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Student Name: Mohamad Lahwani
// ID: 212773998
namespace Telhai.CS.CsharpCourse._05_WpfLinq.Models
{
    public interface ISongService
    {
       public List<Song> GenerateSongs(int count);

    }
}
