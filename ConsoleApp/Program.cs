using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;


namespace ConsoleApp
{
    internal class Program
    {
        private static Logic logic;
        static async Task Main(string[] args)
        {


            logic = new Logic();
            logic.FileChanged += OnStudentChanged;

            await logic.LoadStudentsFromFile();
            string menu = "\nВыберете пункт меню:\n" +
                "1. Добавить нового студента\n" +
                "2. Вывести список студентов\n" +
                "3. Удалить студента из списка\n" +
                "4. Вывести гистограмму\n" +
                "0. Выйти\n";
            string input = "";
            while (input != "0")
            {
                Console.WriteLine(menu);
                input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        {
                            Console.WriteLine("Введите ФИО студента");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите специальность");
                            string speciality = Console.ReadLine();
                            Console.WriteLine("Введите группу");
                            string group = Console.ReadLine();
                            logic.AddStudent(name, speciality, group);
                            ShowStudents(logic.StudentsView());
                            break;
                        }
                    case "2":
                        {
                            Console.WriteLine("");
                            var students = logic.StudentsView();
                            ShowStudents(logic.StudentsView());
                            break;
                        }
                    case "3":
                        {
                            Console.WriteLine("Введите ID студента");
                            string id = Console.ReadLine();


                            logic.DeleteStudent(int.Parse(id));
                            ShowStudents(logic.StudentsView());
                            break;
                        }
                    case "4":
                        {
                            var dict = logic.UpdateHistogram();
                            foreach (var student in dict)
                            {

                                for (int i = 0; i < student.Value; i++)
                                {
                                    Console.Write("█");
                                }
                                Console.Write(student.Key + ": ");
                                Console.WriteLine($" ({student.Value})");
                            }
                            break;
                        }
                    case "0":
                        {
                            Console.WriteLine("Выполнен выход");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Ошибка ввода, попробуйте еще раз. Нужно ввести цифру от 0 до 3");
                            break;

                        }
                }
            }
        }

        private static void OnStudentChanged(object sender, EventArgs e)
        {
            logic.LoadStudentsFromFile();
        }
        public static void ShowStudents(List<string[]> students)
        {
            foreach (var student in students)
            {
                Console.WriteLine($"{student[0]} {student[1]} {student[2]} {student[3]}");
            }
        }
    }
}
