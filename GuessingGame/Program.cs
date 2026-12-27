int Answer = Random.Shared.Next(1, 101);
Console.WriteLine("Guess a number between 1 and 100:");
int Guess = int.Parse(Console.ReadLine());
while (Guess != Answer)
{
    if (Guess < 1 || Guess > 100)
    {
        Console.WriteLine("Dude, LMAO! you need to guess a number between 1 and 100...");
        Guess = int.Parse(Console.ReadLine());
        }
        else if (Guess < Answer)
        {
            Console.WriteLine("WRONGO! The number is higher than your guess.");
            Guess = int.Parse(Console.ReadLine());
            }
            else if (Guess > Answer)
            {
                
                Console.WriteLine("EHHH WRONGO! The number is lower than your guess.");
                Guess = int.Parse(Console.ReadLine());
            }
            else
            {
                break;
            }
}

Console.WriteLine("BAZINGA! You guessed the number! GOOD JOB!");
