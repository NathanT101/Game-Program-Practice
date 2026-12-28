Console.WriteLine("Leave the map!");
int attempts = 0;
while (true)
{
    string phrase = Console.ReadLine();
    if (phrase.ToUpper() == "QUIT")
    {
        attempts++;
        break;
        }
        else
        {
            Console.WriteLine("Not quite! Try again.");
            attempts++;
            }
   
    }
if (attempts == 1)
{
    Console.WriteLine("Incredible! It took you only " + attempts + " try!");
    }
    else if (attempts <= 3)
    {
        Console.WriteLine("Nice job! It took you " + attempts + " tries!");
        }
        else if (attempts > 7)
        {
            Console.WriteLine("Finally!!!! It took you " + attempts + " tries LMAOO!");
            }
            else 
            {
                Console.WriteLine("Successfully Exited Game! It took you " + attempts + " tries!");
                }