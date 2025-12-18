using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic;
using Ninject;

namespace ConsoleApp
{
    internal class Program
    {
        private static Logic logic;
        static void Main(string[] args)
        {

            IKernel ninjectKernel = new StandardKernel(new EntityRepositoryModule()); 

            logic = ninjectKernel.Get<Logic>();

            string menu = "\nВыберете пункт меню:\n" +
                "1. Добавить нового студента\n" +
                "2. Вывести список студентов\n" +
                "3. Изменить информацию о студенте\n" +
                "4. Удалить студента из списка\n" +
                "5. Вывести гистограмму\n" +
                "0. Выйти\n";
            string input = "";
            var specialities = logic.SpecialitiesReadAll().Select(s => new
            {
                Id = s[0],
                Name = s[1]
            }).ToList();

            StringBuilder sb = new StringBuilder();
            foreach (var item in specialities)
                sb.AppendLine($"{ item.Id}-{item.Name} "); 
            string specialitiesString = sb.ToString();
            while (input != "0")
            {
                Console.WriteLine(menu);
                input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        {
                            try
                            {                        
                                Console.WriteLine("Введите ФИО студента");
                                string name = Console.ReadLine();
                                Console.WriteLine("Введите ID специальности из предложенного списка\n");
                                Console.WriteLine(specialitiesString);

                                int idSpeciality = int.Parse(Console.ReadLine());
                                Console.WriteLine("Введите группу");
                                string group = Console.ReadLine();
                            
                                logic.AddStudent(name, idSpeciality, group);
                                ShowStudents(logic.StudentsView());
                                Console.WriteLine("Студент добавлен в список");

                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex);
                            }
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
                            ShowStudents(logic.StudentsView());
                            try
                            {
                                Console.WriteLine("Введите ID студента, о котором хотите изменить информацию");
                                int studentId = int.Parse(Console.ReadLine());
                                Console.WriteLine("Введите ФИО студента");
                                string name = Console.ReadLine();
                                Console.WriteLine("Введите ID специальности из предложенного списка\n");
                                Console.WriteLine(specialitiesString);
                                int idSpeciality = int.Parse(Console.ReadLine());
                                Console.WriteLine("Введите группу");
                                string group = Console.ReadLine();
                                logic.UpdateStudent(studentId,name, idSpeciality, group);
                                ShowStudents(logic.StudentsView());
                                Console.WriteLine("--- Информация успешно обновлена ---");
                            }
                            catch(Exception ex)
                            {
                                Console.WriteLine(ex);
                            }
                            break;
                        }
                    case "4":
                        {
                            Console.WriteLine("Введите ID студента");
                            string id = Console.ReadLine();

                            try
                            {
                                logic.DeleteStudent(int.Parse(id));
                                ShowStudents(logic.StudentsView());
                            }
                            catch(Exception ex)
                            { Console.WriteLine(ex); }
                            break;
                        }
                    case "5":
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
                            Console.WriteLine("Ошибка ввода, попробуйте еще раз. Нужно ввести цифру от 0 до 5");
                            break;

                        }
                }
            }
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
