using System;
using System.Collections.Generic;
using System.Text;
using Dapper;
using Microsoft.Data.Sqlite;
using mauiDeberSQLite.Models;

namespace mauiDeberSQLite.Data
{
    public class OrdenRepository
    {
        private void HabilitarClavesForaneas(SqliteConnection connection)
        {
            connection.Execute("PRAGMA foreign_keys = ON;");
        }

        public Orden Create(int id, string cliente, string direccion, string fecha, List<OrdenDetalle> detalles)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);
            connection.Open();
            HabilitarClavesForaneas(connection);

            using var transaction = connection.BeginTransaction();
            try
            {
                var nuevaOrden = new Orden { Id = id, Cliente = cliente, Direccion = direccion, Fecha = fecha };

                connection.Execute(
                    "INSERT INTO Ordenes (Id, Cliente, Direccion, Fecha) VALUES (@Id, @Cliente, @Direccion, @Fecha)",
                    nuevaOrden, transaction);

                foreach (var det in detalles)
                {
                    det.OrdenId = id;
                    connection.Execute(
                        "INSERT INTO OrdenDetalles (OrdenId, PizzaId, Cantidad) VALUES (@OrdenId, @PizzaId, @Cantidad)",
                        det, transaction);
                }

                transaction.Commit();
                nuevaOrden.Detalles = detalles;
                return nuevaOrden;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw new Exception("Error al insertar la orden.");
            }
        }

        public Orden Read(int id)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);
            var orden = connection.QueryFirstOrDefault<Orden>(
                "SELECT * FROM Ordenes WHERE Id = @Id", new { Id = id });

            if (orden != null)
            {
                var detalles = connection.Query<OrdenDetalle>(
                    @"SELECT d.*, p.Nombre as NombrePizza 
                      FROM OrdenDetalles d 
                      INNER JOIN Pizzas p ON d.PizzaId = p.Id 
                      WHERE d.OrdenId = @OrdenId",
                    new { OrdenId = id }).ToList();

                orden.Detalles = detalles;
            }
            return orden;
        }

        public void Update(int id, string cliente, string direccion, string fecha, List<OrdenDetalle> nuevosDetalles)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);
            connection.Open();
            HabilitarClavesForaneas(connection);

            using var transaction = connection.BeginTransaction();
            try
            {
                connection.Execute(
                    "UPDATE Ordenes SET Cliente = @Cliente, Direccion = @Direccion, Fecha = @Fecha WHERE Id = @Id",
                    new { Id = id, Cliente = cliente, Direccion = direccion, Fecha = fecha },
                    transaction);

                connection.Execute(
                    "DELETE FROM OrdenDetalles WHERE OrdenId = @Id",
                    new { Id = id },
                    transaction);

                foreach (var det in nuevosDetalles)
                {
                    det.OrdenId = id;
                    connection.Execute(
                        "INSERT INTO OrdenDetalles (OrdenId, PizzaId, Cantidad) VALUES (@OrdenId, @PizzaId, @Cantidad)",
                        det,
                        transaction);
                }

                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw new Exception("Error al actualizar la orden y sus detalles.");
            }
        }

        public void Delete(int id)
        {
            using var connection = new SqliteConnection(DatabaseConfig.CadenaConexion);
            connection.Open();
            HabilitarClavesForaneas(connection);

            var recordsAffected = connection.Execute(
                "DELETE FROM Ordenes WHERE Id = @Id",
                new { Id = id });

            if(recordsAffected == 0)
                throw new Exception("No se encontró ninguna orden con ese ID para eliminar.");
        }
    }
}
