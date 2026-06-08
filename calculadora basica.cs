using System;

Console.Write("Ingrese el primer número: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Ingrese el segundo número: ");
double num2 = double.Parse(Console.ReadLine());

Console.Write("Ingrese la operación (+, -, *, /): ");
char op = char.Parse(Console.ReadLine());

switch (op)
{
    case '+':
        Console.WriteLine("Resultado: " + (num1 + num2));
        break;

    case '-':
        Console.WriteLine("Resultado: " + (num1 - num2));
        break;

    case '*':
        Console.WriteLine("Resultado: " + (num1 * num2));
        break;

    case '/':
        if (num2 != 0)
            Console.WriteLine("Resultado: " + (num1 / num2));
        else
            Console.WriteLine("No se puede dividir entre cero.");
        break;

    default:
        Console.WriteLine("Operación inválida.");
        break;
}