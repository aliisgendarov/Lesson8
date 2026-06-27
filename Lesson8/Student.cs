using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class Student : Person
    {
        private double _score;

        public double Score
        {
            get { return _score; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("Score must be 0-100!");

                _score = value;
            }
        }


        public Student()
            : base()
        {
            Score = 0.0;
        }
        public Student(string name, string surname, double score, string GroupId)
            : base(name, surname, GroupId)
        {
            Score = score;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nScore: {Score}";
        }

    }
}
