using System;
using System.Threading;

namespace ProductManagement
{
    public class WorkerService
    {
        public static void Run()
        {
            Console.WriteLine("Service .NET démarré");
            Console.WriteLine(
                "Machine : " + Environment.MachineName
            );

            while (true)
            {
                try
                {
                    using var connection =
                        Database.GetConnection();

                    connection.Open();

                    using var command =
                        connection.CreateCommand();

                    command.CommandText =
                        "SELECT COUNT(*) FROM products";

                    var count = command.ExecuteScalar();

                    Console.WriteLine(
                        $"[{DateTime.Now}] " +
                        $"Connexion MySQL réussie. " +
                        $"Nombre de produits : {count}"
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "Erreur : " + ex.Message
                    );
                }

                Thread.Sleep(30000);
            }
        }
    }
}