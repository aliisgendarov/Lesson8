using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Lesson8
{
    internal class Entity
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
                    throw new Exception("Value can't be empty!");

                _name = value;
            }
        }

        public Entity()
        {
            ID = Guid.NewGuid().ToString();
            Name = "aaa";
        }
        public Entity(string name)
        {
            ID = Guid.NewGuid().ToString();
            Name = name;
        }

        public override string ToString()
        {
            return $"ID: {ID}\nName: {Name}";
        }

    }
}
