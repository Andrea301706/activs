// See https://aka.ms/new-console-template for more information
class Program
    {
        static void Main(string[] args)
        {
            char choice = ' ';
            bool exit = false;

            // Loop for the main menu
            while (!exit)
            {
                // Display the main menu
                Console.WriteLine("Welcome to the Software Development Process Menu!");
                Console.WriteLine("Please choose a Category:");
                Console.WriteLine("a. Traditional Software Development");
                Console.WriteLine("b. Agile Software Development");
                Console.WriteLine("c. Back to main menu");
                

                // Get user input
                choice = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Move to the next line

                // Process the main menu selection
                if (choice == 'a')
                {
                    // Traditional Software Development Submenu
                    Console.WriteLine("Traditional Options:");
                    Console.WriteLine("a. Waterfall");
                    Console.WriteLine("b. V-Model");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = Console.ReadKey().KeyChar;
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine("You chose Waterfall.");
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine("You chose V-Model.");
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection, please try again.");
                    }
                }
                else if (choice == 'b')
                {
                    // Agile Submenu
                    Console.WriteLine("Agile Options:");
                    Console.WriteLine("a.Scrum");
                    Console.WriteLine("b. Kanban");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = Console.ReadKey().KeyChar;
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine("You chose Scrum.");
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine("You chose Kanban.");
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection, please try again.");
                    }
                }
                else if (choice == 'c')
                {
                    // Back to main menu
                    Console.WriteLine("Back to main menu");
                    continue;
                }

                Console.WriteLine("Programming Paradigm menu");

                Console.WriteLine("a. Imperative");
                Console.WriteLine("b. Declarative");
                Console.WriteLine("c. Back to main menu");

                // Get user input
                choice = Console.ReadKey().KeyChar;
                Console.WriteLine(); // Move to the next line

                if (choice == 'a')
                {
                    Console.WriteLine("You chose Imperative programming.");
                    // Imperative Submenu
                    Console.WriteLine("Imperative Options:");
                    Console.WriteLine("a. Procedural");
                    Console.WriteLine("b. Object-Oriented");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = Console.ReadKey().KeyChar;
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine("You chose Procedural programming.");
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine("You chose Object-Oriented programming.");
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection, please try again.");
                    }
                }
                else if (choice == 'b')
                {
                    Console.WriteLine("You chose Declarative programming.");
                    // Submenu
                    Console.WriteLine("Declarative Options:");
                    Console.WriteLine("a. Functional");
                    Console.WriteLine("b. Logic");
                    Console.WriteLine("c. Back to main menu");

                    // Get user input
                    choice = Console.ReadKey().KeyChar;
                    Console.WriteLine(); // Move to the next line

                    if (choice == 'a')
                    {
                        Console.WriteLine("You chose Functional programming.");
                    }
                    else if (choice == 'b')
                    {
                        Console.WriteLine("You chose Logic programming.");
                    }
                    else if (choice == 'c')
                    {
                        // Return to the main menu
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection, please try again.");
                    }
                }
                else if (choice == 'c')
                {
                    // Return to the main menu
                    continue;
                }
                else
                {
                    Console.WriteLine("Invalid selection, please try again.");
                }
                }
            }
        }
    
