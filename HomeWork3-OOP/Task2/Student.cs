using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Task2
{
    public class Student : Person
    {
        public Student(string name, int age, long studentId, string major) : base(name, age)
        {
            StudentID = studentId;
            Major = major;
        }

        public long StudentID { get; set; }
        public string Major { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $"  => StudentID: {StudentID} & Major: {Major}";
        }   

    }
}
