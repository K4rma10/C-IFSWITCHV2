using System;

double saldo = 1000;

Console.Write("Ingrese el monto a retirar: ");
double retiro = double.Parse(Console.ReadLine());

if (saldo >= retiro)
{
    saldo -= retiro;
    Console.WriteLine("Retiro realizado correctamente.");
    Console.WriteLine("Saldo restante: " + saldo);
}
else
{
    Console.WriteLine("Fondos insuficientes.");
}