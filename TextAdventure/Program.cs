Console.WriteLine("Make it to the House Door!");
Console.WriteLine("Type r, l, d, or u to move or q to quit.");
int totalMoves = 0;
string[,] map = new string[7, 7];
map[0,0] = "In Bedroom";
map[5,5] = "You're in the Kitchen";
map[3,4] = "You're in the Bathroom";
map[6,6] = "You've Reached the House Door";
map[4,1] = "Closet";
int x = 0;
int y = 0;
bool won = false;
while (true)
{
    Console.WriteLine(map[x,y]);
    Console.WriteLine("You are at (" + x + ", " + y + ")");
    string command = Console.ReadLine();
    if (command.ToUpper() == "Q")
    {
        break;
        }
        else if (command.ToUpper() == "R" && x < 6)
        {
            x++;
            totalMoves++;
            }
            else if (command.ToUpper() == "L" && x > 0)
            {
                x--;
                totalMoves++;
                }
                else if (command.ToUpper() == "D" && y < 6)
                {
                    y++;
                totalMoves++;
                }
                else if (command.ToUpper() == "U" && y > 0)
            {
                y--;
                totalMoves++;
                }
                else
                {
                    Console.WriteLine("Can't Move There. Try Another Move!");
                    }
                if (x == 6 && y == 6)
                {
                    won = true;
                    break;
                    }
    }
    if (totalMoves == 12 && won)
    {
        Console.WriteLine("Incredible! It took you only " + totalMoves + " moves!");
        }
        else if (totalMoves >= 13 && totalMoves <= 19 && won)
        {
            Console.WriteLine("Nice job! It took you " + totalMoves + " moves!");
            }
            else if (totalMoves >=20 && won)
            {
                Console.WriteLine("Finally!!!! It took you " + totalMoves + " moves LMAOO!");
                }

else 
    {
        Console.WriteLine("You have quit the game successfully... BOOOOO!!!");
}