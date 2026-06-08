using System;

Console.Write("Ingrese la calificación: ");
double nota = double.Parse(Console.ReadLine());

if (nota >= 60)
{
    Console.WriteLine("Aprobado");
}
else
{
    Console.WriteLine("Reprobado");
}