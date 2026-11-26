using MySqlConnector;

namespace ProductManagement
{
    public class ProductRepository
    {
        public void AddProduct(string name, decimal price)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "INSERT INTO products (name, price) VALUES (@name, @price)";

            using var cmd = new MySqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);

            cmd.ExecuteNonQuery();

            Console.WriteLine("Produit ajouté !");
        }

        public void GetProducts()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT * FROM products";

            using var cmd = new MySqlCommand(sql, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["id"]} - {reader["name"]} - {reader["price"]} DT");
            }
        }

        public void UpdateProduct(int id, string name, decimal price)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "UPDATE products SET name=@name, price=@price WHERE id=@id";

            using var cmd = new MySqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);

            int rows = cmd.ExecuteNonQuery();

            Console.WriteLine(rows > 0
                ? "Produit modifié !"
                : "Aucun produit modifié.");
        }

        public void DeleteProduct(int id)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "DELETE FROM products WHERE id=@id";

            using var cmd = new MySqlCommand(sql, connection);

            cmd.Parameters.AddWithValue("@id", id);

            int rows = cmd.ExecuteNonQuery();

            Console.WriteLine(rows > 0
                ? "Produit supprimé !"
                : "Produit introuvable.");
        }
    }
}