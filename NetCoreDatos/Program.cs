using NetCoreDatos;
using NetCoreDatos.Repositories;

Console.WriteLine("Acceso a datos");
RepositorySalas repo = new RepositorySalas();
List<string> salas = await repo.ReadSalasAsync();

foreach (string s in salas)
{
    Console.WriteLine($"Sala: {s}");
}

Console.WriteLine("Introduce el nombre de la sala a cambiar:");
string nombre = Console.ReadLine();
Console.WriteLine("Introduce el nuevo nombre de la sala:");
string nuevoNombre = Console.ReadLine();
int numeroFilas = await repo.CambiarNombreSala(nombre, nuevoNombre);
Console.WriteLine($"Número de filas afectadas: {numeroFilas}");
salas.Clear();
salas = await repo.ReadSalasAsync();
foreach (string s in salas)
{
    Console.WriteLine($"Sala: {s}");
}



Console.WriteLine("Fin del programa");