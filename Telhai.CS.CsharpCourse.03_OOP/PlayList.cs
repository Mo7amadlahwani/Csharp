using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using Telhai.CS.CsharpCourse.Services.Logging;
using Telhai.CS.CsharpCourse._03_OOP;


namespace Telhai.CS.CsharpCourse._03_OOP
{
    public class PlayList
    {
        private List<String> songs;
        private string name;


        //Empty constructor
        public PlayList():this("NO NANE")
        {
          Logger.Log("In Empty Ctor",LogLevel.Debug);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public PlayList(string name)
        {
            // --No Property with setter , go to field
            // --this.name = name;
            Name = name; //set property
            songs = new List<string>();
        }

        public string Name 
        { 
            get { return name.ToUpper(); } 
            set 
            { 
                if (string.IsNullOrEmpty(value))
                {
                    name = "<NO PLAYLIST NAME>";
                }
                name= value;    
            }
        }
        public int Id { get; set; }
        /// <summary>
        /// Gets the total number of songs in the collection.
        /// </summary>
        public int Count 
        { 
            get => songs.Count; 
        }
        //public int Count => songs.Count;
    }
}
