public class Program
{
    public static void Main(string[] args)
    {
        int year;
        Console.WriteLine("Nhập vào 1 năm: ");
        year = Convert.ToInt32(Console.ReadLine());
        // Nếu chia hết cho 4 và không chia hết cho 100 thì là năm nhuận
        // Nếu chia hết cho 100 và 400 thì là năm nhuận
        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
        {
            Console.WriteLine(year + " là năm nhuận");
        }
        else
        {
            Console.WriteLine(year + " không phải là năm nhuận");
        }
    }
}