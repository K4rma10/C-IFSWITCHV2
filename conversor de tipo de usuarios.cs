using System;

Console.Write("Ingrese el rol (A, E, U, L): ");
char rol = char.ToUpper(char.Parse(Console.ReadLine()));

switch (rol)
{
    case 'A':
        Console.WriteLine("Administrador: acceso total.");
        break;

    case 'E':
        Console.WriteLine("Editor: puede editar contenido.");
        break;

    case 'U':
        Console.WriteLine("Autor: puede crear contenido.");
        break;

    case 'L':
        Console.WriteLine("Lector: solo lectura.");
        break;

    default:
        Console.WriteLine("Invitado.");
        break;
}