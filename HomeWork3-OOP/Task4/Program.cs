namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hospital hospital = new Hospital();

            hospital.Rooms.Add(new Room(101, 2));
            hospital.Rooms.Add(new Room(102, 1));

            Doctor doctor = new Doctor("Dr. Ahmadi", 45, "1234567890", 1, "Cardiology");
            hospital.Doctors.Add(doctor);

            Patient p1 = new Patient("Ali", 30, "1111111111", 1001);
            Patient p2 = new Patient("Sara", 25, "2222222222", 1002);

            hospital.AdmitPatient(p1);
            hospital.AdmitPatient(p2);

            doctor.Diagnose(p1, "Heart Disease");

            Console.WriteLine(p1.GetDetails());

            hospital.DischargePatient(p1);

            try
            {
                hospital.AdmitPatient(new Patient("Reza", 40, "3333333333", 1003));
            }
            catch (RoomFullException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
