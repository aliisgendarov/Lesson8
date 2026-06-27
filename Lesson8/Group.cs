using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class Group : Entity
    {
        public string TeacherID { get; set; }

        public Group(string teacherId)
            : base()
        {
            TeacherID = teacherId;
        }
        public Group(string name, string teacherID)
            : base(name)
        {
            TeacherID = teacherID;
        }

        public override string ToString()
        {
            return base.ToString() + $"\nTeacher ID: {TeacherID}";
        }
    }
}
