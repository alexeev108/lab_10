using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Program
    {

        static void Main(string[] args)
        {
            Angle angle;
            do
            {
                Console.WriteLine("Введите градусы, минуты, секунды");
                int gradus_ = Convert.ToInt32(Console.ReadLine());
                int min_ = Convert.ToInt32(Console.ReadLine());
                int sec_ = Convert.ToInt32(Console.ReadLine());

                angle = new Angle(gradus_, min_, sec_);
            }
            while (angle.isCorrect == false);
            double to_radians = angle.ToRadians();
            Console.WriteLine("Введенный угол в радианах: {0}", to_radians);
            Console.ReadKey();
        }
    }
}
