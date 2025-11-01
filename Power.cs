        public static int Power(int number, int power)
        {
            int x = 1;
            for (int i = 1; i <= power; i++)
            {
                x *= number;
                if (i == power)
                return x;
            }
        }