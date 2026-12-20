using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleBank
{
    internal class Program
    {

        static void Main(string[] args)
        {
            double health1, health2, armor1, armor2, hit;
            int countHits = 0;
            string name1, name2, buf;

            //Название окна
            Console.Title = "Гладиаторские бои";
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            Console.Write("Введите имя: ");
            name1 = Console.ReadLine();
            Console.Write("Введите здоровье: ");
            buf = Console.ReadLine();
            try
            {
                health1 = Convert.ToDouble(buf);
            }
            catch (FormatException)
            {
                Console.Write("Вы ввели некоректные данные");
                Console.ReadKey();
                return;
            }
            Console.Write("Введите процент защиты: ");
            buf = Console.ReadLine();
            try
            {
                armor1 = Convert.ToDouble(buf);
            }
            catch
            {
                Console.Write("Вы ввели некоректные данные");
                return;
            }



            Console.Write("Введите второе имя: ");
            name2 = Console.ReadLine();
            Console.Write("Введите здоровье: ");
            buf = Console.ReadLine();
            try
            {
                health2 = Convert.ToDouble(buf);
            }
            catch
            {
                Console.Write("Вы ввели некоректные данные");
                return;
            }
            Console.Write("Введите процент защиты: ");
            buf = Console.ReadLine();
            try
            {
                armor2 = Convert.ToDouble(buf);
            }
            catch
            {
                Console.Write("Вы ввели некоректные данные");
                return;
            }

            Console.WriteLine("Ваши данные приняты.");

            while (health1 > 0 || health2 > 0)
            {
                Random random = new Random();
                hit = 1 + random.Next() % 100;
                Console.WriteLine("\nУрон равен: " + hit);

                health1 -= hit / 100 * armor1;
                Console.Write("\nЗдоровье первого гладиатора: " + health1);

                Random random1 = new Random();
                hit = 1 + random1.Next() % 100;
                Console.WriteLine("\nУрон равен: " + hit);

                health2 -= hit / 100 * armor2;
                Console.Write("\nЗдоровье второго гладиатора: " + health2);
                countHits += 1;
                if (health1 <= 0 && health2 <= 0)
                {
                    Console.Write("\nОба гладиатора погибли");
                    Console.Write("\nКоличество ударов: " + countHits);
                }
                if (health1 <= 0)
                {
                    Console.Write("\nВыиграл " + name2);
                    Console.Write("\nКоличество ударов: " + countHits);
                    return;
                }
                if (health2 <= 0)
                {
                    Console.Write("\nВыиграл " + name1);
                    Console.Write("\nКоличество ударов: " + countHits);
                    return;
                }
            }


            Console.ReadKey();
        }
    }
}
