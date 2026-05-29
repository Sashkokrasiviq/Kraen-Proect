namespace proekt.Magazin
{
    using System.Collections;
    using System.Linq;


    internal class Program
    {
        static List<Dary_Products> dairy = new List<Dary_Products>();
        static List<Snacks> snacks = new List<Snacks>();
        static List<Drinks> drinks = new List<Drinks>();
        static List<Vegetables> vegs = new List<Vegetables>();
        static List<Fruits> fruits = new List<Fruits>();

        static IEnumerable<IProduct> AllProducts()
        {
            foreach (var p in dairy)
            {
                yield return p;
            }
            foreach (var p in snacks)
            {
                yield return p;
            }
            foreach (var p in drinks)
            {
                yield return p;
            }
            foreach (var p in vegs)
            {
                yield return p;
            }
            foreach (var p in fruits)
            {
                yield return p;
            }
        }
        static void RemoveFromList(IProduct target)
        {
            if (target is Dary_Products dap)
            {
                dairy.Remove(dap);
            }
            else if (target is Snacks sp)
            {
                snacks.Remove(sp);
            }
            else if (target is Drinks drp)
            {
                drinks.Remove(drp);
            }
            else if (target is Vegetables vp)
            {
                vegs.Remove(vp);
            }
            else if (target is Fruits fp)
            {
                fruits.Remove(fp);
            }
        }
        static IProduct Find(string name) => AllProducts().FirstOrDefault(p => p.Name.ToLower() == name.ToLower());
        static void PrintList(IEnumerable<IProduct> list)
        {
            var items = list.ToList();
            if (!items.Any())
            {
                Console.WriteLine("  (no products)"); return;
            }
            foreach (var p in items)
                Console.WriteLine($"  {p.Name,-20} |  {p.Price} | {p.Quantity}");
        }
        static void AddProduct()
        {
            Console.WriteLine("\n  [1] Milk  [2] Meat  [3]Salty Snacks [4]Sweet Snack");
            Console.WriteLine("  [5] Drinks      [6] Vegetables  [7] Fruits  [0] Back");
            Console.Write("  Choice: ");
            int c = int.Parse(Console.ReadLine());
            if (c == 0)
            {
                return;
            }
            if (c == 1)
            {
                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Dary_Products A = new Milk_Products(name, price, qty);
                dairy.Add(A);
            }
            if (c == 2)
            {
                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Dary_Products A = new Meat_Products(name, price, qty);
                dairy.Add(A);
            }
            if (c == 3)
            {
                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Snacks A = new Salty(name, price, qty);
                snacks.Add(A);
            }
            if (c == 4)
            {
                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Snacks A = new Sweets(name, price, qty);
                snacks.Add(A);
            }
            if (c == 5)
            {

                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Drinks A = new Drinks(name, price, qty);
                drinks.Add(A);
            }
            if (c == 6)
            {

                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Vegetables A = new Vegetables(name, price, qty);
                vegs.Add(A);
            }
            if (c == 7)
            {

                Console.Write("  Name: "); string name = Console.ReadLine().Trim();
                Console.Write("  Price: "); decimal price = decimal.Parse(Console.ReadLine());
                Console.Write("  Quantity: "); int qty = int.Parse(Console.ReadLine());
                Fruits A = new Fruits(name, price, qty);
                fruits.Add(A);
            }
            else
            {
                Console.WriteLine("  Invalid category.");
                return;
            }
        }

        static void DisplayProducts()
        {
            Console.WriteLine("\n  [1] All  [2] By category  [0] Back");
            Console.Write("  Choice: ");
            int c = int.Parse(Console.ReadLine());
            if (c == 0) return;

            if (c == 1)
            {
                PrintList(AllProducts());
            }
            else if (c == 2)
            {
                Console.WriteLine("  [1] Dairy-Milk  [2] Dairy-Meat  [3] Snacks");
                Console.WriteLine("  [4] Drinks      [5] Vegetables  [6] Fruits");
                Console.Write("  Category: ");
                int cat = int.Parse(Console.ReadLine());

                if (cat == 1)
                {
                    foreach (Meat_Products a in AllProducts())
                    {
                        Console.WriteLine($"{a.Name} | {a.Price} | {a.Quantity}");
                    }
                }
            }

            static void DeleteProduct()
            {
                Console.Write("\n  Product name to delete: ");
                var p = Find(Console.ReadLine().Trim());
                if (p == null)
                {
                    Console.WriteLine("  Not found.");
                    return;
                }
                Console.WriteLine($"  Found: {p}");
                Console.Write("  Confirm delete? (y/n): ");
                if (Console.ReadLine().Trim().ToLower() != "y")
                {

                    Console.WriteLine("  Cancelled.");
                    return;
                }
                RemoveFromList(p);


            }
            static void EditProduct()
            {
                Console.WriteLine("\n Product Name:");
                var p = Find(Console.ReadLine().Trim());
                if (p == null)
                {
                    Console.WriteLine("Product not found");
                }
                Console.WriteLine($"Found:{p}");
                Console.WriteLine("What do you want to change:");
                Console.WriteLine("[1] Name [2] Price [3] Quantity [0] Exit");
                int a = int.Parse(Console.ReadLine());
                if (a == 1)
                {
                    string name = Console.ReadLine();
                    p.Name = name;
                }
                else if (a == 2)
                {
                    decimal price = decimal.Parse(Console.ReadLine());
                    p.Price = price;
                }
                else if (a == 3)
                {
                    int quantity = int.Parse(Console.ReadLine());

                }
                else if (a == 0)
                {
                    return;
                }

            }
            static void SortProduct()
            {
                Console.WriteLine("\n  How do you want to sort:");
                Console.WriteLine("  [1] A-Z  [2] Z-A  [3] Quantity Descending  [4] Quantity Ascending");
                Console.WriteLine("  [5] Price Ascending  [6] Price Descending  [0] Exit");
                Console.Write("  Choice: ");

                int a = int.Parse(Console.ReadLine());
                if (a == 0) return;

                IEnumerable<IProduct> sorted;

                if (a == 1)
                {

                    sorted = AllProducts().OrderBy(x => x.Name);
                }
                else if (a == 2)

                {

                    sorted = AllProducts().OrderByDescending(x => x.Name);
                }
                else if (a == 3)
                {

                    sorted = AllProducts().OrderByDescending(x => x.Quantity);
                }
                else if (a == 4)
                {
                    sorted = AllProducts().OrderBy(x => x.Quantity);
                }
                else if (a == 5)
                {

                    sorted = AllProducts().OrderBy(x => x.Price);
                }
                else if (a == 6)
                {
                    sorted = AllProducts().OrderByDescending(x => x.Price);
                }
                else
                {
                    Console.WriteLine("  Invalid option.");
                    return;
                }

                PrintList(sorted);
            }
            static void SaveToFile(string filename = "products.txt")
            {
                StreamWriter sw = null;
                try
                {
                    sw = new StreamWriter(filename);

                    foreach (var p in AllProducts())
                    {
                        string line = p switch
                        {
                            Milk_Products m => $"Dairy|Milk|{m.Name}|{m.Price}|{m.Quantity}",
                            Meat_Products m => $"Dairy|Meat|{m.Name}|{m.Price}|{m.Quantity}",
                            Salty s => $"Snacks|Salty|{s.Name}|{s.Price}|{s.Quantity}",
                            Sweets s => $"Snacks|Sweets|{s.Name}|{s.Price}|{s.Quantity}",
                            Drinks d => $"Drinks||{d.Name}|{d.Price}|{d.Quantity}",
                            Vegetables v => $"Vegetables||{v.Name}|{v.Price}|{v.Quantity}",
                            Fruits f => $"Fruits||{f.Name}|{f.Price}|{f.Quantity}",
                            _ => $"Unknown||{p.Name}|{p.Price}|{p.Quantity}"
                        };

                        sw.WriteLine(line);
                    }

                    Console.WriteLine($"\n Data saved to '{filename}' successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Error saving file: {ex.Message}");
                }
                finally
                {
                    if (sw != null)
                    {

                        sw.Close();
                    }
                }
            }

            static void LoadFromFile(string filename = "products.txt")
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine($"\n File '{filename}' not found.");
                    return;
                }

                StreamReader sr = null;
                try
                {
                  

                    sr = new StreamReader(filename);

                    int count = 0;
                    string line;

                    while ((line = sr.ReadLine()) != null)  
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length != 5) continue;  

                        string category = parts[0];
                        string subcategory = parts[1];
                        string name = parts[2];
                        decimal price = decimal.Parse(parts[3]);
                        int qty = int.Parse(parts[4]);

                        switch (category)
                        {
                            case "Dairy":
                                if (subcategory == "Milk")
                                {

                                    dairy.Add(new Milk_Products(name, price, qty));
                                }
                                else if (subcategory == "Meat")
                                {

                                    dairy.Add(new Meat_Products(name, price, qty));
                                }
                                break;
                            case "Snacks":
                                if (subcategory == "Salty")
                                {


                                    snacks.Add(new Salty(name, price, qty));
                                }
                                else if (subcategory == "Sweets")
                                {

                                    snacks.Add(new Sweets(name, price, qty));
                                }
                                break;
                            case "Drinks": drinks.Add(new Drinks(name, price, qty)); break;
                            case "Vegetables": vegs.Add(new Vegetables(name, price, qty)); break;
                            case "Fruits": fruits.Add(new Fruits(name, price, qty)); break;
                        }
                        count++;
                    }

                    Console.WriteLine($"\n Loaded {count} products from '{filename}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Error loading file: {ex.Message}");
                }
                finally
                {
                    if (sr != null)
                        sr.Close();  
                }
            }




            static void Main(string[] args)
            {
                while (true)
                {
                    Console.WriteLine("-----Welcome-----");
                    Console.WriteLine("[1] Add Product");
                    Console.WriteLine("[2] Add Product ");
                    Console.WriteLine("[3] Delete Product");
                    Console.WriteLine("[4] Edit Product");
                    Console.WriteLine("[5] Sort Products");
                    Console.WriteLine("[6] Save to File ");
                    Console.WriteLine("[7] Load from File");
                    Console.WriteLine("[0] Exit");
                   int a = int.Parse(Console.ReadLine());
                    switch (a) 
                    { 
                        case 0: SaveToFile(); break;
                        case 1: DisplayProducts(); continue;
                        case 2: AddProduct(); continue;
                        case 3: DeleteProduct(); continue;
                        case 4: EditProduct(); continue;
                        case 5: SortProduct(); continue;
                        case 6: SaveToFile(); continue;
                        case 7: LoadFromFile(); continue;
                        default:
                            Console.WriteLine("\n Invalid choice. Please try again.");
                            break;
                    }
                    

        }
            }

        }
    }
}
