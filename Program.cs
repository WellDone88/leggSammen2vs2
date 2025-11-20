namespace leggSammen2vs2
{
    internal class Program
    {
        int TallEn = 5;
        int TallTo = 25;
        public int AddMynumbers (int first, int second)
        {
            return first + second;

        }

        public void DenneFunksjonenReturnererIngenting()
        {
            Console.WriteLine("Denne stringen returnerer ingenting");
        }
        static void Main(string[] args)
        {
            int a = 55;
            int b = 45;
            int sum = a + b;
            Program MyNumbers = new Program();
            Program Ingenting = new Program();

            Console.WriteLine($"TallEn og TallTo blir: {MyNumbers.AddMynumbers(MyNumbers.TallEn, MyNumbers.TallTo)}");
            Ingenting.DenneFunksjonenReturnererIngenting();
            Console.WriteLine(sum);
            Console.ReadLine();
        }
    }
}
