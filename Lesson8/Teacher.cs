using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class Teacher : Person
    {
        private decimal _salary;

        public decimal Salary
        {
            get { return _salary; }
            set
            {
                if (value < 0)
                    throw new Exception("Salary must be positive!");

                _salary = value;
            }
        }


        public Teacher()
            : base()
        {
            Salary = 0.0m;
        }
        public Teacher(string name, string surname, decimal salary, string GroupId)
            : base(name, surname, GroupId)
        {
            Salary = salary;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nSalary: {Salary}";
        }
    }
}
