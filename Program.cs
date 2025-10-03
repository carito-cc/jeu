using System;

class Program
{
    static void Main(string[] args)
    {
        string[] panier = new string[5];
        int count = 0; 
        bool quitter = false;

        while (!quitter)
        {
            Console.WriteLine("\n=== Gestion du panier de fruits ===");
            Console.WriteLine("1. Ajouter un fruit");
            Console.WriteLine("2. Retirer un fruit");
            Console.WriteLine("3. Afficher le panier");
            Console.WriteLine("4. Rechercher un fruit");
            Console.WriteLine("5. Quitter");
            Console.Write("Votre choix : ");
            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    if (count >= panier.Length)
                    {
                        Console.WriteLine("Le panier est plein (max 5 fruits).");
                        break;
                    }
                    Console.Write("Entrez le nom du fruit à ajouter : ");
                    string fruit = Console.ReadLine();
                    bool existe = false;
                    for (int i = 0; i < count; i++)
                    {
                        if (panier[i].Equals(fruit, StringComparison.OrdinalIgnoreCase))
                        {
                            existe = true;
                            break;
                        }
                    }

                    if (existe)
                    {
                        Console.WriteLine($"Le fruit \"{fruit}\" est déjà dans le panier !");
                    }
                    else
                    {
                        panier[count] = fruit;
                        count++;
                        Console.WriteLine($"{fruit} a été ajouté au panier.");
                    }
                    break;

                case "2":
                    Console.Write("Entrez le nom du fruit à retirer : ");
                    string fruitARetirer = Console.ReadLine();
                    int index = -1;

                    for (int i = 0; i < count; i++)
                    {
                        if (panier[i].Equals(fruitARetirer, StringComparison.OrdinalIgnoreCase))
                        {
                            index = i;
                            break;
                        }
                    }

                    if (index == -1)
                    {
                        Console.WriteLine($"{fruitARetirer} n'est pas dans le panier.");
                    }
                    else
                    {
                        // Décalage des éléments
                        for (int i = index; i < count - 1; i++)
                        {
                            panier[i] = panier[i + 1];
                        }
                        panier[count - 1] = null;
                        count--;
                        Console.WriteLine($"{fruitARetirer} a été retiré du panier.");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- Contenu du panier ---");
                    if (count == 0)
                    {
                        Console.WriteLine("Le panier est vide.");
                    }
                    else
                    {
                        for (int i = 0; i < count; i++)
                        {
                            Console.WriteLine($"- {panier[i]}");
                        }
                    }
                    break;

                case "4":
                    Console.Write("Entrez le fruit à rechercher : ");
                    string fruitRecherche = Console.ReadLine();
                    bool trouve = false;
                    for (int i = 0; i < count; i++)
                    {
                        if (panier[i].Equals(fruitRecherche, StringComparison.OrdinalIgnoreCase))
                        {
                            trouve = true;
                            break;
                        }
                    }
                    Console.WriteLine(trouve
                        ? $"{fruitRecherche} est dans le panier."
                        : $"{fruitRecherche} n'est pas dans le panier.");
                    break;

                case "5":
                    quitter = true;
                    Console.WriteLine("Merci d'avoir joué. À bientôt !");
                    break;

                default:
                    Console.WriteLine("Choix invalide, réessayez.");
                    break;
            }
        }
    }
}
