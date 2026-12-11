using System.IO.Pipelines;
using System.Linq.Expressions;
using System.Net.Security;
using System.Reflection.Metadata;

// Uppg.1
// if (6 > 3)
// {
//     Console.WriteLine("Hello world!");
// }
// Console.ReadLine();

// Uppg.2,3
// Console.WriteLine("Vad är ditt användarnamn?");
// string user = Console.ReadLine()!;
// Console.WriteLine("What is your password?");
// string password = Console.ReadLine()!;
// if (user == "kalleanka" && password == "12345")
// {
//     Console.WriteLine("Welcome back, Kalleanka!");
// }
// else if (user != "kalleanka" || password != "12345")
// {
//     Console.WriteLine("Incorrect User or Password");
// }
// Console.ReadLine();

// int count = 0;

// Uppg.4
// while (count < 32)
// {
//     Console.WriteLine("Hello, world");
//     count++;
// }
// Console.ReadLine();

// Uppg.5
// Console.WriteLine("Vad är lösenordet?");
// while(true)
// {
//     string password = Console.ReadLine();
//     if (password != "12345")
//     {
//         Console.WriteLine("Fel lösenord");
//     }
//     else if(password == "12345")
//     {
//         Console.WriteLine("Välkommen!");
//         break;
//     }
//     Console.ReadLine();
// }

// Uppg.6,7
// while(true)
// {
// System.Console.WriteLine("Skriv en siffra: ");
// string text = System.Console.ReadLine()!;

// try
// {
//     int value = int.Parse(text);
//     Console.WriteLine(value * 2);
//     Console.ReadLine();
//     break;
// }
// catch
// {
//     Console.WriteLine("Det är inte en siffra!");    
// }
// }

// Uppg.8
// int loop = 0;
// int total;
// while(loop < 5)
// {
//     System.Console.WriteLine("Skriv ett tal");
//     string num = Console.ReadLine()!;

//     int.TryParse(num, out total);
//     {
//         if(total >= 6)
//         {
//             Console.WriteLine("Högre än 5!!");
//             loop++;
//         }
//         else if (total <= 5)
//         {
//             Console.WriteLine("Lägre än 5..");
//             loop++;
//         }
//     }
// }

// uppg. 9
// while (true)
// {
//     Console.WriteLine("Skriv in en integer.");
//     string loop = Console.ReadLine()!;
//     int value;
//     if (int.TryParse(loop, out value))
//     {
//         Console.WriteLine("Välkommen in");
//         Console.ReadLine();
//         break;
//     }
//     else
//     {
//         Console.WriteLine("Detta var inte en integer eller kunde inte koverteras!!");
//     }
// }

// Uppg. 10
// Console.WriteLine("Välkommen till den strålhetta gissa siffran spelet!");
// Console.WriteLine("Skriv gärna in en siffra! :o  (1-10)");

// int secret = new Random(). Next(0,11);
// int guess = 5;
// while (guess != secret)
// {
//     int.TryParse(Console.ReadLine(), out guess);
//     if (guess == secret)
//     {
//         Console.WriteLine("Korrekt!");
//         Console.WriteLine("Klicka ENTR att avsluta.");
//         Console.ReadLine();
//         break;
//     }
//     else if (secret < guess)
//     {
//         Console.WriteLine("Mindre");
//     }
//     else if (secret > guess)
//     {
//         Console.WriteLine("Större");
//     }
// }