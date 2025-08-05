class Program
{
    static void Main(string[] args)
    {
        int year;
        bool isLeapYear = false;
        Console.Write("Nhap vao nam: ");
        year = Convert.ToInt32(Console.ReadLine());
        bool Year4 = (year % 4 == 0);
        if (Year4)
        {
            bool Year100 = (year % 100 == 0);
            if (Year100)
            {
                bool Year400 = (year % 400 == 0);
                if (Year400)
                {
                    isLeapYear = true;
                }
            }
            else
            {
                isLeapYear = true;
            }
        }
        if (isLeapYear)
        {
            Console.WriteLine($"Nam {year} la nam nhuan");
        }
        else
        {
            Console.WriteLine($"Nam {year} khong phai la nam nhuan");
        }
    }
}
