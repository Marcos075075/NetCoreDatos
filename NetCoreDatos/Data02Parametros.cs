using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NetCoreDatos
{
    public class Data02Parametros
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Data02Parametros()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public void BuscarEmpleadosDepartamentos(string dato)
        {
            string sql = "SELECT * FROM EMP WHERE DEPT_NO=" + dato;
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.reader = this.com.ExecuteReader();
            while (this.reader.Read())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido}, Oficio: {oficio}");
            }
            this.reader.Close();
            this.cn.Close();
        }

        public void BuscarEmpleadosDepartamentoParametro(string dato)
        {
            string sql = "SELECT * FROM EMP WHERE DEPT_NO=@DATO";
            this.com.Parameters.AddWithValue("@DATO", dato); 
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.reader = this.com.ExecuteReader();
            while (this.reader.Read())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido}, Oficio: {oficio}");
            }
            this.com.Parameters.Clear();
            this.reader.Close();
            this.cn.Close();
        }

        public async Task BuscarEmpleadosAsync(int dato)
        {
            string sql = "SELECT * FROM EMP WHERE DEPT_NO=@DATO";
            this.com.Parameters.AddWithValue("@DATO", dato);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido}, Oficio: {oficio}");
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }




    }
}
