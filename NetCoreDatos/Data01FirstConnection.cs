using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace NetCoreDatos
{
    public class Data01FirstConnection
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public Data01FirstConnection()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection();
            this.com = new SqlCommand();
        }

        public void Conectar()
        {
            this.cn.ConnectionString = this.connectionString;
            this.cn.Open();
            Console.WriteLine("Conectado a BBDD");
        }

        public void Desconectar()
        {
            this.cn.Close();
            Console.WriteLine("Desconectado de BBDD");
        }

    }
}
