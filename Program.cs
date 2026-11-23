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

            Console.Write("Введите имя: ");
            name1 = Console.ReadLine();
            Console.Write("Введите здоровье: ");
            buf = Console.ReadLine();
            health1 = Convert.ToDouble(buf);
            Console.Write("Введите процент защиты: ");
            buf = Console.ReadLine();
            armor1 = Convert.ToDouble(buf);


            Console.Write("Введите второе имя: ");
            name2 = Console.ReadLine();
            Console.Write("Введите здоровье: ");
            buf = Console.ReadLine();
            health2 = Convert.ToDouble(buf);
            Console.Write("Введите процент защиты: ");
            buf = Console.ReadLine();
            armor2 = Convert.ToDouble(buf);

            Console.WriteLine("Ваши данные приняты.");

            while (health1 > 0 || health2 > 0)
            {
                Random random = new Random();
                hit = 1 + random.Next() % 100;

                health1 -= hit / 100 * armor1;
                Console.Write("\nЗдоровье первого гладиатора: " + health1);

                Random random1 = new Random();
                hit = 1 + random1.Next() % 100;

                health2 -= hit / 100 * armor2;
                Console.Write("\nЗдоровье второго гладиатора: " + health2);
                countHits += 1;
                if (health1 <= 0 && health2 <= 0)
                {
                    Console.Write("\nОба гладиатора погибли");
                    Console.Write("Количество ударов: " + countHits);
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
