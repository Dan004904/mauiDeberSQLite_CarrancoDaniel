using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.Sqlite;
using mauiDeberSQLite.Models;

namespace mauiDeberSQLite.Data
{
    public class PizzaRepository
    {
        // CRUD PIZZAS
        public void Create(int id, string nombre, string tamano, double precio)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);

            connection.Execute(
                "INSERT INTO Pizzas (Id, Nombre, Tamano, Precio) VALUES (@Id, @Nombre, @Tamano, @Precio)",
                new { Id = id, Nombre = nombre, Tamano = tamano, Precio = precio });
        }

        public Pizza Read(int id)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);

            return connection.QueryFirstOrDefault<Pizza>("SELECT * FROM Pizzas WHERE Id = @Id", new { Id = id });
        }

        public List<Pizza> ReadAll()
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);

            return connection.Query<Pizza>("SELECT * FROM Pizzas").ToList();
        }

        public void Update(int id, string nombre, string tamano, double precio)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);

            connection.Execute(
                "UPDATE Pizzas SET Nombre = @Nombre, Tamano = @Tamano, Precio = @Precio WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Tamano = tamano, Precio = precio });
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);

            var recordAffected = connection.Execute(
                "DELETE FROM Pizzas WHERE Id = @Id", 
                new { Id = id });

            if(recordAffected == 0)
            {
                throw new Exception("No se encontró la pizza con el Id especificado para eliminar.");
            }
        }
    }
}
