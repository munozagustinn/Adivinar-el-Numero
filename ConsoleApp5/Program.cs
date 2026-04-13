Random numero = new Random();
int aleatorio = numero.Next(1, 101);

int minumero = -1;
int intentos = 0;

Console.WriteLine("Introduce un num del 1 al 100");

while (minumero != aleatorio)
{
    intentos++;

    minumero = int.Parse(Console.ReadLine());

    if (minumero < aleatorio) Console.WriteLine("es mayor");
    else if (minumero > aleatorio) Console.WriteLine("es menor");

}
Console.WriteLine($"acertaste! tardaste {intentos} intentos");
