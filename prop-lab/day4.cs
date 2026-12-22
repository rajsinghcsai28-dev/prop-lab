// // // // int attandence =78;
// // // // // if(attandence>=75)
// // // // // {
// // // // //     Console.WriteLine("eligible for exam");
// // // // // }
// // // // // else
// // // // // {
// // // // //     Console.WriteLine("Attandence shortage");
// // // // // }

// // // // // string status = (attandence>=75)? "pass": "detained";
// // // // // Console.WriteLine("you are" + status);

// // // // var name = "<raj singh>";
// // // // Console.WriteLine($"Hello{name}" );
// // // for(int i =1; i<=3; i++)
// // // {
// // //     Console.WriteLine($"attempt{i}");
// // // }

// // var battery = 10;
// // while (battery > 0)
// // {
// //     Console.WriteLine($"Your battery percentage is {battery}");
// //     battery--;
// // }

// string[] squads = {"Stark spark"};
// foreach(var squad in squads)
// {
//     Console.WriteLine(squad);
// }

// var attempt = 3;

// start:
// Console.WriteLine("Enter your name: ");
// string? name = Console.ReadLine();

// if (string.IsNullOrEmpty(name))
// {
//     attempt--;

//     if (attempt == 0)
//     {
//         goto attemptCompleted;
//     }
//     else
//     {
//         Console.WriteLine($"YOU HAVE {attempt} attempts remaining");
//         goto start;
//     }
// }

// Console.Write("Enter your birth year: ");
// int.TryParse(Console.ReadLine(), out int birthyear);

// Console.WriteLine($"Hi {name}, you are roughly {2026 - birthyear} years old.");

// return;

// attemptCompleted:
// Console.WriteLine("Your attempts are completed!");
