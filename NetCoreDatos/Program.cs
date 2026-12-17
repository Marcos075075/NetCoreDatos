using NetCoreDatos;

Console.WriteLine("Acceso a datos");
Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.Desconectar();
Console.WriteLine("Fin del programa");