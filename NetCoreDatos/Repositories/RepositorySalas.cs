using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos.Repositories
{
    public class RepositorySalas
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositorySalas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task<List<string>> ReadSalasAsync()
        {
            string sql = "SELECT DISTINCT NOMBRE FROM SALA";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            List<string> salas = new List<string>();
            while (await this.reader.ReadAsync())
            {
                string sala = this.reader["NOMBRE"].ToString();
                salas.Add(sala);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return salas;
        }

        public async Task<int> CambiarNombreSala(string nombre, string nuevoNombre)
        {
            string sql = "UPDATE SALA SET NOMBRE=@NUEVO_NOMBRE WHERE NOMBRE=@NOMBRE";
            this.com.Parameters.AddWithValue("@NOMBRE", nombre);
            this.com.Parameters.AddWithValue("@NUEVO_NOMBRE", nuevoNombre);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int filasAfectadas = await this.com.ExecuteNonQueryAsync();
            Console.WriteLine($"Filas afectadas: {filasAfectadas}");
            this.com.Parameters.Clear();
            await this.cn.CloseAsync();
            return filasAfectadas;
        }
    }
}
