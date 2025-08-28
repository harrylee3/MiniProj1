/* */
using MiniProj1;

static void CreateCharacter ()
{
    int arrayLength;
    bool continueProgram = true;
    CharacterInfo character = new CharacterInfo();

    do
    {

        Console.WriteLine("""
            Please enter an option:
            -----------------------
            1 - Create Character
            2 - Display Character Info
            3 - Generate Story
            4 - Exit
            """);
        string? menuSelection = Console.ReadLine();

        switch (menuSelection)
        {
            case "1":
                Console.WriteLine("\nEnter characters name:");
                character.Name = Console.ReadLine();
                Console.WriteLine("\nEnter character job:");
                character.Job = Console.ReadLine();
                Console.WriteLine("\nEnter character years of experience:");
                character.YearsExp = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("\nEnter character salary:");
                character.Salary = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("\nPlease enter number of your characters location preferences:");

                if (int.TryParse(Console.ReadLine(), out arrayLength) && arrayLength > 0)
                {
                    character.Locations = new string[arrayLength];
                    Console.WriteLine($"\nPlease enter characters location preferences:");
                    for (int i = 0; i < arrayLength; i++)
                    {
                        Console.Write($"Enter location {i + 1}: ");
                        character.Locations[i] = Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("INVALID INPUT! MUST BE A NUMBER GREATER THAN ZERO!");
                }
                break;
            case "2":
                Console.WriteLine($"\nYour characters name is {character.Name}");
                Console.WriteLine($"Your characters job is {character.Job}:");
                Console.WriteLine($"Your characters years of experience is {character.YearsExp}:");
                Console.WriteLine($"Your characters salary is {character.Salary}:");
                Console.WriteLine($"Your characters location preferences are {string.Join(", ", character.Locations)}:");
                break;
            case "3":
                GenerateStory(character);
                break;
            case "4":
                continueProgram = false;
                break;
            default:
                Console.WriteLine("Invalid selection!");
                break;
        }

    } while (continueProgram);
}

static void GenerateStory(CharacterInfo character)
{
    Console.WriteLine($"""
        There once was a person named {character.Name}.
        They worked as a {character.Job} for {character.YearsExp} years.
        They made {character.Salary} per year.
        They had many location preferences, including: {string.Join(", ", character.Locations)}.
        """);
}

CreateCharacter();