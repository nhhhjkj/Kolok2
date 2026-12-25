using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolok
{
    internal class Car
    {
        public string Number {  get; set; }
        public TimeSpan EntryTime { get; set; }
        public TimeSpan? BackTime { get; set; }

        public int Cost {  get; set; }

        public bool IsParked
        {
            get { return BackTime == null; }
        }
        public Car(string number, TimeSpan entryTime)
        {
            Number = number;
            EntryTime = entryTime;
            BackTime = null;
            Cost = 0;
        }
    }
}
