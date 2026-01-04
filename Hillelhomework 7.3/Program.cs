using System.Data;
using System.Text;

int eventNumber = 1;
StringBuilder sb = new StringBuilder("Report for: ");

Console.WriteLine("Write current data:");


sb.AppendLine(Console.ReadLine());
Console.WriteLine(sb);


bool exit = false;
while (!exit)
{


    for (int i = 1; i <= 5; i++)
    {

        Console.WriteLine("Event " + i + ": ");
        sb.Append("Event " + eventNumber++ + ": ");
        sb.AppendLine(Console.ReadLine());
        
    }
    Console.WriteLine("Continue? y/n: ");
    if (Console.ReadLine() == "n")
    {
        exit = true;
    }
}
Console.WriteLine(sb);