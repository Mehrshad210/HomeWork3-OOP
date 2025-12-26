using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Hospital
    {
        public List<Doctor> Doctors { get; set; }
        public List<Room> Rooms { get; set; }

        public Hospital()
        {
            Doctors = new List<Doctor>();
            Rooms = new List<Room>();
        }

        public void AdmitPatient(Patient patient)
        {
            foreach (var room in Rooms)
            {
                if (room.Patients.Count < room.Capacity)
                {
                    room.AssignPatient(patient);
                    Console.WriteLine($"Patient admitted to room {room.RoomNumber}");
                    return;
                }
            }

            Console.WriteLine("No empty room available!");
        }

        public void DischargePatient(Patient patient)
        {
            foreach (var room in Rooms)
            {
                if (room.Patients.Contains(patient))
                {
                    room.Patients.Remove(patient);
                    Console.WriteLine("Patient discharged successfully");
                    return;
                }
            }

            Console.WriteLine("Patient not found!");
        }
    }
}
