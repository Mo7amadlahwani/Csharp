using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Student Name: Mohamad Lahwani
// ID: 212773998
namespace Telhai.CS.CsharpCourse._05_WpfLinq.Models
{
    public class Song
    {
            public Guid Id { get; set; } = Guid.NewGuid();   
            public string Artist { get; set; }              
            public string Title { get; set; }               
            public double Duration { get; set; }

        public override string ToString()
        {
            return $"{Artist} - {Title} ({Duration} min)";
        }


    }
}
