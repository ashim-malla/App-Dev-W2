namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----
          String userName = "Puran";
            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.

            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.
          int luckyNumber = 99;
            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.
            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}");

            // ---- Task 2: constants ----

            // TODO 2: create a Circle object and print Circle.PI.
            //         PI is a constant, so you read it through the class
            //         name rather than through an object.
            Circle circle1 = new Circle();
            
            // TODO 3: now write this on a line of its own:
            //             Circle.PI = 3.15;
            //         then build and read the error.
            //         When you have read it, delete the line again so the
            //         remaining tasks still run.
            Console.WriteLine(Circle.PI);

                        // ---- Task 3: data types and type conversion ----

            byte tiny = 200;
            short small = 30000;

            // TODO 4: declare one variable for each of these types and give
            //         it a sensible value:
            //             int, long, float, double, decimal, char, bool
            int intNumber = 42;
            long longNumber = 999929292922222222;
            float floatNumber = 20.2f;
            double doubleNumber = 20.22;
            decimal deciNumb = 222.22M;
            char chara = 'A';
            bool bolValue = true;
            // TODO 5: convert the number 42 into a string, storing the
            //         result in a new variable.

          String newIntNumber = Convert.ToString(intNumber);
          Console.WriteLine(newIntNumber.GetType());
            // TODO 6: convert the string "3.14" into a double, storing the
            //         result in a new variable.
            double newPi = Convert.ToDouble(3.14);
          Console.WriteLine(newPi);



            // These two lines are done for you as a model.
            Console.WriteLine($"byte   = {tiny}      (type: byte)");
            Console.WriteLine($"short  = {small}     (type: short)");

            // TODO 7: print one labelled line for each of the remaining
            //         variables, including the two you converted.
            //         Keep the spacing so the columns line up.
            Console.WriteLine($"int  = {intNumber}     (type: int)");
            Console.WriteLine($"long  = {longNumber}     (type: long)");
            Console.WriteLine($"float  = {floatNumber}     (type: float)");
            Console.WriteLine($"double  = {doubleNumber}     (type: double)");
            Console.WriteLine($"decimal  = {deciNumb}     (type: decimal)");
            Console.WriteLine($"char  = {chara}     (type: char)");
            Console.WriteLine($"bool  = {bolValue}     (type: bool)");


        }
    }
}