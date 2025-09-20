namespace es_19._13
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int>();
            int number;
            do
            {
                Console.WriteLine("inserisci un numero");

                while (!int.TryParse(Console.ReadLine(), out number))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                if (number != 0)
                {
                    numbers.Add(number);
                }
            } while (number != 0);
            Console.WriteLine("inserisci un numero da contare quante volte c'è");
            int conta;
            while (!int.TryParse(Console.ReadLine(), out conta))
            {
                Console.WriteLine("input non valido, riprova");
            }
            int count = 0;
            foreach (int n in numbers)
            {
                if(n == conta)
                {
                    count++;
                }
            }
            Console.WriteLine($"il numero {conta} è stato inserito {count} volte");
        }
    }

}
 
