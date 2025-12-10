// See https://aka.ms/new-console-template for more information
using System;
using Telhai.CS.CSharpCourse.Polymorphism;

public class Program
{
    static void Main(string[] args)
    {

        string userName = Environment.UserName;
        string machineName = Environment.MachineName;
        string osVersion = Environment.OSVersion.ToString();

        Console.WriteLine($"Hello, Eliran Elisha!");
        Console.WriteLine($"You are running this program on machine: {machineName}");
        Console.WriteLine($"Operating System: {osVersion}");
        Console.WriteLine("------------------");



        Drawing drawing1 = new Rectangle(5.3, 3.4);
        Drawing drawing2 = new Square(6);
        Drawing drawing3 = new Square(7);
        Drawing drawing4 = new Rectangle(2.5, 4.1);
        Console.WriteLine($"Area of Rectangle: {drawing1.Area()}");
        Console.WriteLine($"Area of Square: {drawing2.Area()}");
        List<Drawing> drawings = new List<Drawing> { drawing1, drawing2,drawing3,drawing4 };
        Dictionary<int, Drawing> areas = new Dictionary<int, Drawing>();
        int i = 0;
        foreach (var drawing in drawings)
        {
            
            areas.Add(i++, drawing);
            Console.WriteLine(drawing);
        }
    }
}
