using System;

Console.Write("Ingrese su edad: ");
int edad = int.Parse(Console.ReadLine());

if (edad >= 18)
{
    Console.WriteLine("Acceso permitido. Bienvenido.");
}
else
{
    Console.WriteLine("Acceso denegado. Debe ser mayor de edad.");
}