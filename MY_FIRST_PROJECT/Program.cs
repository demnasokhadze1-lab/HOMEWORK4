namespace MY_FIRST_PROJECT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region #1
            Console.WriteLine("input: ");
            var number = Convert.ToDecimal(Console.ReadLine());

            if (number % 5 == 0)
            {
                Console.WriteLine("output:  yes");
            }
            else
            {
                Console.WriteLine("output: no");

            }
            #endregion


            #region #2
            Console.WriteLine("a =  ");
            var a = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("b =  ");
            var b = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("a + b " + " = " + (a + b));
            if (a > b)
            {
                Console.WriteLine("a - b " + " = " + (a - b));
            }
            else if (b > a)
            {
                Console.WriteLine("b - a " + " = " + (b - a));
            }
            else if (a == b)
            {
                Console.WriteLine("a - b " + " = " + (a - b));
            }
            else
            {
                Console.WriteLine("wrong input");
            }

            Console.WriteLine("a * b" + " = " + (a * b));

            if (a > b)
            {
                if (!(b == 0))
                {
                    Console.WriteLine("a / b" + " = " + (a / b));
                }
                else
                {
                    Console.WriteLine("0-ze gayofa ar sheidzleba");
                }
            }
            else if (b < a)
            {
                if (!(a == 0))
                {
                    Console.WriteLine("0-ze gayofa ar sheidzleba");
                }
                else
                {
                    Console.WriteLine("0-ze gayofa ar sheidzleba");
                }
            }
            else if (a == b)
            {
                Console.WriteLine("a / b" + " = " + (a / b));
            }
            else
            {
                Console.WriteLine("wrong input");
            }
            #endregion

            #region #3
            Console.WriteLine("x =  ");
            var x = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("y =  ");
            var y = Convert.ToDecimal(Console.ReadLine());

            if (!(x == y))
            {
                Console.WriteLine("x = ");
                var newX = y;
                Console.WriteLine(newX);
                Console.WriteLine("y =  ");
                var newY = x;
                Console.WriteLine(newY);

            }

            #endregion

            #region #4
            Console.WriteLine("input: ");
            var n = Convert.ToDecimal(Console.ReadLine());
            for (int i = 0; i <= 9; i++)
            {
                decimal namravli = n * i;
                Console.WriteLine("n * " + i + "=" + namravli);
            }

            #endregion

            #region #5
            Console.WriteLine("input: ");
            var number1 = Convert.ToDecimal(Console.ReadLine());
            var number2 = 2;
            Console.WriteLine("output: ");
            while (number2 <= number1)
            {
                if (number2 % 2 == 0)
                {
                    Console.WriteLine(number2 * number2);
                }
                number2++;
            }

            #endregion


        }
    }
}
