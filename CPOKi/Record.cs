using Android.App;
using Android.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace CPOKi
{
    internal class Record
    {
        public Record(string name, DateTime time) {
            this.Name = name; this.Time = time;
        }
        public Record() { }
        public string Name { get; set; }
        public DateTime Time { get; set; }
        public Button Delete;
        
    }
}
