class Program
{
    public static void Question1()
    {
        int age = 31;
        const string WellcomeMessage = "Wellcome to C#";

        Console.WriteLine($"Hello {WellcomeMessage} and I'm {age} years old!");
    }
    public static void Question2()
    {
        Console.Write("Please input your Name: ");

        string Name = Console.ReadLine();

        Console.Write("Please input your Age: ");

        string InputAge = Console.ReadLine();

        int Age;

        if (int.TryParse(InputAge, out int Age1))
        {
            Age = Age1;
            //Console.WriteLine(Age);
        }
        else
        {
            Console.WriteLine("Invalid your Age!");
            Age = -1;
        }

        Console.WriteLine($"Hello,{Name}. You are {Age} years old!");
    }

    public static void Question3()
    {
        Random random = new Random();
        int NumberRandom;
        //int NumberRandom = 10;
        int CastingNumberGuess = -1;
        string NumberGuess;
        int remainingChances = 5;
        int play = 0;

        do
        {
            NumberRandom = random.Next(0, 11);

            for (int i = 1; i <= remainingChances; i++)
            {

                Console.WriteLine("Please enter your guess (a number between 1 and 10):");
                NumberGuess = Console.ReadLine();
                if (int.TryParse(NumberGuess, out int Number))
                {
                    CastingNumberGuess = Number;
                }
                else
                {
                    Console.WriteLine("Invalid your number!");
                }

                if (CastingNumberGuess != NumberRandom)
                {
                    Console.WriteLine("Your guess is incorrect.");
                    Console.WriteLine($"You have {remainingChances - i} chances left!");
                    Console.WriteLine($"-------------------------------------------------");

                }
                else
                {
                    Console.WriteLine("Congratulations! Your guess is correct! You won!");
                    Console.WriteLine($"-------------------------------------------------");
                    break;
                }

            }
            if(CastingNumberGuess != NumberRandom)
            {
                Console.WriteLine($"The correct number is {NumberRandom}.");
                Console.WriteLine($"*******************############*******************");

            }
            Console.WriteLine("Do you want to play? Enter 1 for Yes or 0 for No:");
            bool _ = int.TryParse(Console.ReadLine() , out play);

        } while (play!= 0);
    }

    public static void Question4()
    {
        int GuessCount = 0;
        string GuessUser = null;
        Random random = new Random();
        string HideWord = "Csharp";

        // These lines generate a random string with a fixed length.
        // For testing purposes, you can comment out these lines and manually assign a value to the HideWord variable.

        //const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";   
        //int HideWordLength = 5;
        //for (int i = 0; i < HideWordLength; i++)
        //{
        //    int index = random.Next(chars.Length);
        //    HideWord += chars[index];
        //}

        // These lines generate a random string with a fixed length.
        // For testing purposes, you can comment out these lines and manually assign a value to the HideWord variable.


        do
        {

            Console.Write("Guess the correct word: ");
            GuessUser = Console.ReadLine();
            

            if (HideWord == GuessUser)
            {
                Console.WriteLine("Congratulations! You guessed the word correctly!");
                GuessCount++;
                Console.WriteLine($"You made {GuessCount} attempts.");
                Console.WriteLine("****************************************");
                
            }
            else
            {
                Console.WriteLine("Your guess is incorrect. Please try again!");
                Console.WriteLine("****************************************");
                GuessCount++;
            }

        } while(HideWord != GuessUser);
    }

    public static void Question5()
    {
        int n , sum = 0;
        bool check;
        do
        {
            Console.Write("Please enter a positive integer: ");
            check = int.TryParse(Console.ReadLine(), out n);

            if (n < 0 || (check == false))
            {
                Console.WriteLine("The number you entered is invalid. Please enter a valid number.");
            }
            else
            {
                for (int i = 0; i<=n; i++)
                {
                    switch (i % 2)
                    {
                        case 0: break;
                        case 1: sum += i; break;

                    }
                }
            }
            Console.WriteLine("Sum is: " +  sum);

        } while (n < 0 || (check == false));
  
    }
    public static void Main(string[] args)
    {

        int Q = 0;

        Console.Write("Please enter the question number for Exercise 1: ");
        
        bool _ = int.TryParse(Console.ReadLine() , out Q);
        switch (Q) { 
        
            case 1: Question1(); break;
            case 2: Question2(); break;
            case 3: Question3(); break;
            case 4: Question4(); break;
            case 5: Question5(); break;
            default: Console.WriteLine("Console.WriteLine(\"The entered value is invalid.\");"); break;

        }

        //Question 1 from Initial first App - 1

        //Question1();

        //Question 1 from Initial first App - 1


        //Question 2 from Initial first App - 1

        //Question2();

        //Question 2 from Initial first App - 1

        //Question 3 from Initial first App - 1

        //Question3();

        //Question 3 from Initial first App - 1

        //Question 4 from Initial first App - 1

        //Question4();

        //Question 4 from Initial first App - 1

        //Question 4 from Initial first App - 1

        //Question5();

        //Question 4 from Initial first App - 1
        Console.ReadKey();


    }
}