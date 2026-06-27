using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace Lesson8
{
    internal class Person
    {
        private string _id;

        public string ID
        {
            get { return _id; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("ID can't be empty!");

                _id = value;
            }
        }

        private string _name;

        public string Name
        {
            get { return _name; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("Name can't be empty!");

                _name = value;
            }
        }

        private string _surname;

        public string Surname
        {
            get { return _surname; }
            set
            {
                if (String.IsNullOrEmpty(value))
                    throw new Exception("Surname can't be empty!");

                _surname = value;
            }
        }
        public string? GroupID { get; set; }

        public Person()
        {
            ID = Guid.NewGuid().ToString();
            Name = "aaa";
            Surname = "aaaa";
            GroupID = null;
        }
        public Person(string name, string surname, string groupId)
        {
            ID = Guid.NewGuid().ToString();
            Name = name;
            Surname = surname;
            GroupID = groupId;
        }

        public override string ToString()
        {
            return $"ID: {ID}\nName: {Name}\nSurname: {Surname}\nGroup ID: {GroupID}";
        }
    }
}
