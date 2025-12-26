using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class RoomFullException : Exception
    {
        public RoomFullException() : base("Room capacity is full!")
        {

        }
        public RoomFullException(string message) : base(message)
        {
        }
    }
}
