
Console.WriteLine("ingrese el numero de notas que desea ingresar");
int nuneroDeNotas = int.Parse(Console.ReadLine());
for (int i = 0; i < nuneroDeNotas; i++)
{
    Console.WriteLine("ingrese nota del estudiante " + (i + 1));
    double nota = double.Parse(Console.ReadLine());
    if (nota > 70 && nota <= 100)
    {
        Console.WriteLine("La nota es aprobada.");
    }
    else
    {
        Console.WriteLine("Alumno reprobado");
    }
}