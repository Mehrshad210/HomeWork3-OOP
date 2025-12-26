using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class Professor : Person
    {
        public Professor(string name, int age, long professorId, string subject) : base(name, age)
        {
            ProfessorId = professorId;
            Subject = subject;
        }

        public long ProfessorId { get; set; }
        public string Subject { get; set; }

        public override string GetDetails()
        {
            return base.GetDetails() + $"  ===> ProfessorId: {ProfessorId}  & Subject: {Subject} ";
        }
    }
}
