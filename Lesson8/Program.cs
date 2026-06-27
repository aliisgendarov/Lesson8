namespace Lesson8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Academy academy = new Academy();

            Console.Write("Enter academy name: ");
            academy.Name = Console.ReadLine();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("========== ACADEMY MENU ==========");
                Console.WriteLine("1. Create New Group");
                Console.WriteLine("2. Show All Groups");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":

                            Console.Write("Enter group name: ");
                            string groupName = Console.ReadLine();

                            Console.WriteLine("\n------ Teacher Information ------");

                            Console.Write("Teacher Name: ");
                            string teacherName = Console.ReadLine();

                            Console.Write("Teacher Surname: ");
                            string teacherSurname = Console.ReadLine();

                            decimal salary;

                            Console.Write("Teacher Salary: ");

                            while (!decimal.TryParse(Console.ReadLine(), out salary))
                            {
                                Console.Write("Wrong salary! Enter again: ");
                            }

                            Teacher teacher = new Teacher(teacherName, teacherSurname, salary, null);

                            academy.AddTeacher(teacher, null);

                            Group group = academy.CreateNewGroup(groupName, teacher.ID);

                            while (true)
                            {
                                Console.WriteLine();
                                Console.WriteLine("1. Add Student");
                                Console.WriteLine("2. Finish");
                                Console.Write("Choice: ");

                                string studentChoice = Console.ReadLine();

                                if (studentChoice == "2")
                                    break;

                                if (studentChoice != "1")
                                {
                                    Console.WriteLine("Wrong choice!");
                                    continue;
                                }

                                Console.Write("Student Name: ");
                                string studentName = Console.ReadLine();

                                Console.Write("Student Surname: ");
                                string studentSurname = Console.ReadLine();

                                double score;

                                Console.Write("Student Score: ");

                                while (!double.TryParse(Console.ReadLine(), out score))
                                {
                                    Console.Write("Wrong score! Enter again: ");
                                }

                                Student student = new Student(studentName, studentSurname, score, group.ID);

                                academy.AddStudent(student, group.ID);

                                Console.WriteLine("Student added successfully.");
                            }

                            Console.WriteLine("\nGroup created successfully.");
                            break;

                        case "2":

                            Console.Clear();

                            academy.ShowAllGroups();

                            break;

                        case "0":

                            return;

                        default:

                            Console.WriteLine("Wrong choice!");

                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }
}