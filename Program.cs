using MathNet.Numerics;

namespace console_koeficent
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Моля въведете коефицентите на половина от 2 степен: ");
            var input1 = Console.ReadLine().Split(' ').Select(x => double.Parse(x)).ToList();
            ;
            var deciminanat = (input1[1] * input1[1]) - 4 * input1[0] * input1[2];
            if(deciminanat > 0 )
            {
                Console.WriteLine("Полинома няма реални крорени");
            }
            else if (deciminanat == 0)
            {
                var x = -input1[1] / (2 * input1[0]);
                Console.WriteLine($"Полинома има един реален корен: {x}");
            }
            else
            {
                var x1 = (-input1[1] + Math.Sqrt(deciminanat)) / (2 * input1[0]);
                var x2 = (-input1[1] - Math.Sqrt(deciminanat)) / (2 * input1[0]);
                Console.WriteLine($"Полинома има два реални корена: {x1} и {x2}");
            }

            var pol = new Polynomial(-5, 3, 2);
            var ans = pol.Roots();

            foreach (var a in ans)
            {
                Console.WriteLine(a);
            }
        }
    }
}
