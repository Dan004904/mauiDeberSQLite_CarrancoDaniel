using Microsoft.Data.Sqlite;
using Dapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace mauiDeberSQLite.Data
{
    public static class DatabaseConfig
    {
        public static string CadenaConexion
        {
            get
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "sistema_pizzeria.db");
                return $"Data Source={dbPath};";
            }
        }


        public static void InicializarBaseDeDatos()
        {
            using var connection = new SqliteConnection(CadenaConexion);
            connection.Open();

            connection.Execute("PRAGMA foreign_keys = ON;");

            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Pizzas (
                    Id INTEGER PRIMARY KEY,
                    Nombre TEXT NOT NULL,
                    Tamano TEXT NOT NULL,
                    Precio REAL NOT NULL )"
            );

            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Ordenes (
                    Id INTEGER PRIMARY KEY,
                    Cliente TEXT NOT NULL,
                    Direccion TEXT NOT NULL,
                    Fecha TEXT NOT NULL )"
            );

            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS OrdenDetalles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrdenId INTEGER NOT NULL,
                    PizzaId INTEGER NOT NULL,
                    Cantidad INTEGER NOT NULL,
                    FOREIGN KEY(OrdenId) REFERENCES Ordenes(Id) ON DELETE CASCADE,
                    FOREIGN KEY(PizzaId) REFERENCES Pizzas(Id) ON DELETE CASCADE )"
            );
        }
    }
}
