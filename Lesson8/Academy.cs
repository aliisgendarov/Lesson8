using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson8
{
    internal class Academy : Entity
    {
        public List<Student> Students { get; set; }
        public List<Teacher> Teachers { get; set; }
        public List<Group> Groups { get; set; }

        public void ShowStudentsWithGroupId(string GroupId)
        {
            if (!GroupExist(GroupId))
                throw new Exception("This group is not Exist!");

            foreach (var student in Students)
            {
                if (student.GroupID == GroupId)
                {
                    Console.WriteLine("=======================");
                    Console.WriteLine(student);
                    Console.WriteLine("=======================");
                }
            }
        }

        public void ShowAllTeachers()
        {
            foreach (var teacher in Teachers)
            {
                Console.WriteLine("=======================");
                Console.WriteLine(teacher);
                Console.WriteLine("=======================");
            }
        }

        public void ShowAllStudents()
        {
            foreach (var student in Students)
            {
                Console.WriteLine("======================");
                Console.WriteLine(student);
                Console.WriteLine("======================");
            }
        }

        public void ShowAllGroups()
        {
            foreach (var group in Groups)
            {
                Console.WriteLine("=======================");
                Console.WriteLine(group);
                Console.WriteLine(GetTeacherById(group.TeacherID));
                ShowStudentsWithGroupId(group.ID);
                Console.WriteLine("=======================");
            }
        }

        public Teacher GetTeacherById(string id)
        {
            if (!TeacherExist(id))
                throw new Exception("This Teacher is not exist!");

            foreach (var teacher in Teachers)
            {
                if (teacher.ID == id)
                    return teacher;
            }

            throw new Exception("Teacher is not founded!");
        }

        public Student GetStudentById(string id)
        {
            foreach (var student in Students)
            {
                if (student.ID == id)
                    return student;
            }

            throw new Exception("Student is not found!");
        }

        public Group GetGroupById(string id)
        {
            foreach (var group in Groups)
            {
                if (group.ID == id)
                    return group;
            }

            throw new Exception("Group is not found!");
        }

        public bool GroupExist(string id)
        {
            foreach (var group in Groups)
            {
                if (group.ID == id)
                    return true;
            }

            return false;
        }

        public bool TeacherExist(string id)
        {
            foreach (var teacher in Teachers)
            {
                if (teacher.ID == id)
                    return true;
            }

            return false;
        }

        public Academy()
            : base()
        {
            Students = new List<Student>();
            Teachers = new List<Teacher>();
            Groups = new List<Group>();
        }
        public Academy(string name, List<Student> students, List<Teacher> teachers, List<Group> groups)
            : base(name)
        {
            Students = students;
            Teachers = teachers;
            Groups = groups;
        }

        public Group CreateNewGroup(string groupName, string teacherId)
        {
            if (!TeacherExist(teacherId))
                throw new Exception("This teacher does not exist!");

            Group group = new Group(groupName, teacherId);

            Groups.Add(group);

            AddTeacherToGroup(teacherId, group.ID);

            return group;
        }

        public void AddTeacher(Teacher teacher, string groupId)
        {
            teacher.GroupID = groupId;
            Teachers.Add(teacher);
        }

        public void AddTeacherToGroup(string teacherId, string groupId)
        {
            Teacher teacher = GetTeacherById(teacherId);

            teacher.GroupID = groupId;
        }

        public void AddStudent(Student student, string groupId)
        {
            student.GroupID = groupId;
            Students.Add(student);
        }

        public void AddStudentToGroup(string studentId, string groupId)
        {
            Student student = GetStudentById(studentId);

            student.GroupID = groupId;
        }
    }
}
