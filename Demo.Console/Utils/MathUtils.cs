using Demo.Console.CustomExceptions;

namespace Demo.Console.Utils
{
    public static class MathUtils
    {
        public static int Addition(int a, int b)
        {
            try
            {
                return checked(a + b);
            }
            catch {
                throw new MathUtilsException();
            }
         }

        public static int Addition(int a, float b)
        {
            return (int)(a + b);
        }

        public static float Addition(float a, float b)
        {
            return a + b;
        }

        public static int Addition(int[] array)
        {
            if(array.Length == 0)
            {
                throw new MathUtilsException();
            }

            int total = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                total += array[i];
            }
            return total;
        }

        public static double Addition(double nb1, double nb2)
        {
            return nb1 + nb2;
        }
    }
}
