using ProductManagement;

ProductRepository repository = new ProductRepository();

while (true)
{
    Console.WriteLine("\n===== Gestion des produits =====");
    Console.WriteLine("1. Ajouter un produit");
    Console.WriteLine("2. Afficher les produits");
    Console.WriteLine("3. Modifier un produit");
    Console.WriteLine("4. Supprimer un produit");
    Console.WriteLine("5. Quitter");
    Console.Write("Votre choix : ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.Write("Nom : ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Prix : ");
                decimal price = decimal.Parse(Console.ReadLine() ?? "");

                repository.AddProduct(name, price);
                break;

            case "2":
                repository.GetProducts();
                break;

            case "3":
                Console.Write("ID du produit : ");
                int id = int.Parse(Console.ReadLine() ?? "");

                Console.Write("Nouveau nom : ");
                string newName = Console.ReadLine() ?? "";

                Console.Write("Nouveau prix : ");
                decimal newPrice = decimal.Parse(Console.ReadLine() ?? "");

                repository.UpdateProduct(id, newName, newPrice);
                break;

            case "4":
                Console.Write("ID du produit : ");
                int deleteId = int.Parse(Console.ReadLine() ?? "");

                repository.DeleteProduct(deleteId);
                break;

            case "5":
            case null:
                return;

            default:
                Console.WriteLine("Choix invalide.");
                break;
        }
        string? mode =
    Environment.GetEnvironmentVariable("APP_MODE");

        if (mode == "service")
        {
            WorkerService.Run();
            return;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur : " + ex.Message);
    }
}