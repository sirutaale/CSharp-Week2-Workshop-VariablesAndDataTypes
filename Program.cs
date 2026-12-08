namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----

            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.
            string userName = "Siruta";
            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.
            int luckyNumber = 7;

            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
            Circle circle = new Circle();
            Console.WriteLine(Circle.PI);
        

            byte tiny = 200;
            short small = 30000;
            int sis = 12;
            long bee = 12345;
            float abc = 7;
            double def =5.1;
            decimal ghi = 5000;
            char jkl = 'A';
            bool mno = false;

            
            Console.WriteLine($"byte   = {tiny}      (type: byte)");
            Console.WriteLine($"short  = {small}     (type: short)");
            Console.WriteLine($"int  = {sis}     (type: int)");
            Console.WriteLine($"long  = {bee}     (type: long)");
            Console.WriteLine($"float  = {abc}     (type: float)");
            Console.WriteLine($"double  = {def}     (type: double)");
            Console.WriteLine($"decimal  = {ghi}     (type: decimal)");
            Console.WriteLine($"char  = {jkl}     (type: char)");
            Console.WriteLine($"bool  = {mno}     (type: bool)");

            int[] numbers = { 42, 7, 19, 3, 88};
            Console.WriteLine(string.Join(",",numbers));

            Array.Sort(numbers);
            Console.WriteLine(string.Join(",",numbers));

            Array.Reverse(numbers);
            Console.WriteLine($"Reverse : {string.Join(", ",numbers)}");

            for (int i=0; i<numbers.Length; i++)
            {
                Console.WriteLine ($"Index {i}:{numbers[i]}");
            }
            int index19 = Array.IndexOf(numbers, 19);
            Console.WriteLine ($"Index of 19 {index19}");

            int index100 = Array.IndexOf(numbers, 100);
            Console.WriteLine ($"Index of 100 {index100}");


            DateTime birthDate = new DateTime(2004, 3, 15);
            DateTime today = DateTime.Now;
            
            TimeSpan ageSpan =today - birthDate;

            int years = (int)(ageSpan .TotalDays / 365.25);
             
            Console.WriteLine ($"Birth date {birthDate}");
            Console.WriteLine ($"Today {today}");
            Console.WriteLine ($"Age {years}");
            Console.WriteLine ($"Birth + 10 days {birthDate.AddDays(10)}");

        List<string> fruits = new() {"Apple", "Mango", "Orange"};
            fruits.Add("Orange");
            fruits.Remove("Mango");

            foreach (string fruit  in fruits)
            {
                Console.WriteLine(fruit);
            }

            Dictionary<int, string> byID = new()
            {
                {1, "Apple"},
                {2, "Banana"},
                {3, "Orange"}
            };

            byID[4] = "Grape";
            foreach (var kvp in byID)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }


        }
    }
}

