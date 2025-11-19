namespace leetcode231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool IsPowerOfTwo(int n)
            {
                if (n <= 0)
                {
                    return false;
                }

                while (n % 2 == 0)
                {
                    n = n / 2;
                }

                if (n == 1)
                {
                    return true;
                }

                else
                {
                    return false;
                }
            }
        }
    }
}
