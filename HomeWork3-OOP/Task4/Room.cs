using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Room
    {
        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public List<Patient> Patients { get; set; }

        public Room(int roomNumber, int capacity)
        {
            RoomNumber = roomNumber;
            Capacity = capacity;
            Patients = new List<Patient>();
        }

        public void AssignPatient(Patient patient)
        {
            if (Patients.Count >= Capacity)
            {
                throw new RoomFullException
                (
                    $"Room {RoomNumber} is full. Capacity: {Capacity}"
                    );
            }

            Patients.Add(patient);
        }

    }
}
