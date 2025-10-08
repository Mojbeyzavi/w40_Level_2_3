using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public string Category { get; set; }  // product category
    public string Name { get; set; }      // product name
    public double Price { get; set; }     // product price

    public Product(string category, string name, double price)
    {
        Category = category;
        Name = name;
        Price = price;
    }

    public string GetProductDetails() // print product info
    {
        return $"{Category.PadRight(10)} {Name.PadRight(15)} {Price:F2}";
    }
}

class Program
{
    static void Main()
    {
        try
        {
            List<Product> products = new List<Product>(); // list of products

            while (true) // whole app loop (lets you add more after showing list)
            {
                // --- input loop (until 'q') ---
                while (true)
                {
                    Console.Write("Category (or q to quit adding): ");
                    string category = Console.ReadLine() ?? "";
                    if (category.Trim().ToLower() == "q") break;
                    if (string.IsNullOrWhiteSpace(category))
                    {
                        Console.WriteLine("Category can't be empty.");
                        continue;
                    }

                    Console.Write("Name: ");
                    string name = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Name can't be empty.");
                        continue;
                    }

                    Console.Write("Price: ");
                    string priceText = Console.ReadLine() ?? "";
                    if (!double.TryParse(priceText, out double price))
                    {
                        Console.WriteLine("Price must be a number.");
                        continue;
                    }
                    if (price < 0)
                    {
                        Console.WriteLine("Price must be zero or more.");
                        continue;
                    }

                    products.Add(new Product(category, name, price)); // add to list
                }

                // --- show results ---
                if (products.Count == 0)
                {
                    Console.WriteLine("No products entered.");
                }
                else
                {
                    var sorted = products.OrderBy(p => p.Price).ToList(); // sort by price

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nProducts (low to high):");
                    Console.ResetColor();

                    Console.WriteLine("Category".PadRight(10) + "Name".PadRight(15) + "Price");
                    foreach (var p in sorted)
                        Console.WriteLine(p.GetProductDetails());

                    double total = products.Sum(p => p.Price);           // sum
                    double min   = products.Min(p => p.Price);           // min
                    double max   = products.Max(p => p.Price);           // max
                    double avg   = products.Average(p => p.Price);       // average

                    Console.WriteLine("\nTotal: " + total.ToString("F2"));
                    Console.WriteLine("Min: " + min.ToString("F2"));
                    Console.WriteLine("Max: " + max.ToString("F2"));
                    Console.WriteLine("Average: " + avg.ToString("F2"));

                    var mostExpensive = products.OrderByDescending(p => p.Price).First(); // top item
                    Console.WriteLine("\nMost expensive:");
                    Console.WriteLine(mostExpensive.GetProductDetails());
                }

                // --- allow adding more after showing list ---
                Console.Write("\nAdd more products? (y/n): ");
                string again = (Console.ReadLine() ?? "").Trim().ToLower();
                if (again == "y" || again == "yes")
                {
                    Console.WriteLine();
                    continue; // go back and add more to the same list



                    
                }
                break; // exit app
            }

            Console.WriteLine("\nBye!");
            Console.ReadLine(); // keep console open
        }
        catch (Exception ex) // general safety net
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
            Console.ReadLine();
        }
    }
}

