namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student("ali mohammadi", 32, 4012170132, "magistracy");
            Student student2 = new Student("alireza jahanbakhsh", 25, 4012180012, "law");

            Console.WriteLine("show students info :");
            Console.WriteLine(student1.GetDetails());
            Console.WriteLine(student2.GetDetails());
            Console.WriteLine("#############################");


            Console.WriteLine("show professor info : ");
            Professor professor1 = new Professor("Dr.abbasi", 35, 4015170152, "electronic");
            Professor professor2 = new Professor("Dr.ahmadi", 47, 4012180075, "DSP");
            Console.WriteLine(professor1.GetDetails());
            Console.WriteLine(professor1.GetDetails());




        }
    }
}
