using System;
using System.Collections.Generic;
using System.Linq;

List<Product> products = new()
{
    new Product("Innemöbler", "Bord-222",   366m),
    new Product("Utemöbler",  "Träbord-340",1456m),
    new Product("Innemöbler", "Fåtölj-320", 2400m),
    new Product("Utemöbler",  "Fågelbord-230", 1798m),
    new Product("Belysning",  "Ljusslinga-460", 399m),
    new Product("Belysning",  "Utelampa-410",   658m),
};

bool running = true;
while (running)
{
    Console.WriteLine("\nMeny");
    Console.WriteLine("1 - Produktlista");
    Console.WriteLine("2 - Lägg till produkt");
    Console.WriteLine("3 - Sök produkt");
    Console.WriteLine("0 - Stäng");
    Console.Write("Ange menyval med siffra: ");

    string inputSelection = Console.ReadLine() ?? string.Empty;

    if (int.TryParse(inputSelection, out int choice))
    {
        if (choice >= 0 && choice <= 3)
        {
            switch (choice)
            {
                case 1:
                    // Produktlista
                    if (products.Count == 0)
                    {
                        Console.WriteLine("Listan är tom.");
                        break;
                    }

                    var sorted = products
                        .OrderBy(p => p.Price.Amount)
                        .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
                        .ToList();

                    Console.WriteLine("\nKategori".PadRight(15) + "Produkt".PadRight(20) + "Pris");
                    Console.WriteLine(new string('-', 52));

                    foreach (var p in sorted)
                    {
                        Console.WriteLine(p.Category.PadRight(15) + p.Name.PadRight(20) + p.Price.ToString());
                    }

                    Console.WriteLine(new string('-', 52));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Summa: " + sorted.Sum(p => p.Price.Amount).ToString("0.##") + " kr");
                    Console.ResetColor();
                    break;

                case 2:
                    // Lägg till kategori, namn, pris
                    {
                        while (true)
                        {
                            bool cancel = false;

                            // Kategori — 'q' avbryter till meny
                            string category = "";
                            while (true)
                            {
                                Console.Write("Skriv in kategori (eller 'q' för meny): ");
                                category = (Console.ReadLine() ?? string.Empty).Trim();

                                if (string.Equals(category, "q", StringComparison.OrdinalIgnoreCase))
                                {
                                    cancel = true;
                                    break;
                                }

                                if (!string.IsNullOrWhiteSpace(category)) break;
                                WriteError("Kategori får inte vara tom.");
                            }
                            if (cancel) break; // tillbaka till menyn utan att spara

                            // Produktnamn (Text-Siffror, 200–500) — 'q' avbryter till meny
                            string name = "";
                            while (true)
                            {
                                Console.Write("Skriv in produktnamn i formatet Text-Siffror (t.ex. Stol-410) eller 'q' för meny: ");
                                name = (Console.ReadLine() ?? string.Empty).Trim();

                                if (string.Equals(name, "q", StringComparison.OrdinalIgnoreCase))
                                {
                                    cancel = true;
                                    break;
                                }
                            
                                string[] parts = name.Split('-');
                                if (parts.Length != 2)
                                {
                                    WriteError("Formatfel: måste vara Text-Siffror. Ex: Kökslampa-200 eller Pall-430.");
                                    continue;
                                }

                                string letters = parts[0];
                                string digits = parts[1];
                              
                                bool validLetters = !string.IsNullOrWhiteSpace(letters);
                                if (validLetters)
                                {
                                    foreach (char c in letters)
                                    {
                                        if (!char.IsLetter(c))
                                        {
                                            validLetters = false;
                                            break;
                                        }
                                    }
                                }
                                if (!validLetters)
                                {
                                    WriteError("Fel i bokstavsdelen: endast bokstäver (A–Ö) är tillåtna före bindestrecket.");
                                    continue;
                                }

                                if (!int.TryParse(digits, out int number))
                                {
                                    WriteError("Fel i sifferdelen: måste vara ett heltal.");
                                    continue;
                                }
                                if (number < 200 || number > 500)
                                {
                                    WriteError("Fel i sifferdelen: talet måste vara mellan 200 och 500.");
                                    continue;
                                }

                                break;
                            }
                            if (cancel) break; // tillbaka till menyn utan att spara

                            // Pris — 'q' avbryter till meny
                            decimal price = 0m; // för att undvika "Use of unassigned variable 'price'"
                            while (true)
                            {
                                Console.Write("Skriv in pris (eller 'q' för meny): ");
                                string inputPrice = (Console.ReadLine() ?? string.Empty).Trim();

                                if (string.Equals(inputPrice, "q", StringComparison.OrdinalIgnoreCase))
                                {
                                    cancel = true;
                                    break;
                                }

                                if (decimal.TryParse(inputPrice, out price) && price >= 0) break;
                                WriteError("Ogiltigt pris. Skriv ett tal ≥ 0.");
                            }
                            if (cancel) break; 

                            // 
                            if (!cancel)
                            {
                                products.Add(new Product(category, name, price));
                                WriteSuccess("Produkt tillagd!");
                            }

                            Console.Write("Tryck 'q' för att gå till menyn, eller Enter för att lägga till en till: ");
                            string back = (Console.ReadLine() ?? string.Empty).Trim();
                            if (string.Equals(back, "q", StringComparison.OrdinalIgnoreCase))
                                break;
                        }
                        break;
                    }

                case 3:
                    // Sök och highlight
                    Console.Write("Sök kategori eller produkt: ");
                    string query = (Console.ReadLine() ?? string.Empty).Trim();

                    var listForSearch = products
                        .OrderBy(p => p.Price.Amount)                                  
                        .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase) 
                        .ToList();

                    Console.WriteLine("\nKategori".PadRight(15) + "Produkt".PadRight(20) + "Pris");
                    Console.WriteLine(new string('-', 52));

                    foreach (var p in listForSearch)
                    {
                        bool hit = !string.IsNullOrEmpty(query) &&
                                   (p.Category.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                    p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);

                        if (hit)
                        {
                            var oldFg = Console.ForegroundColor;
                            var oldBg = Console.BackgroundColor;
                            Console.ForegroundColor = ConsoleColor.Black;
                            Console.BackgroundColor = ConsoleColor.Yellow;
                            Console.WriteLine(p.Category.PadRight(15) + p.Name.PadRight(20) + p.Price.ToString());
                            Console.ForegroundColor = oldFg;
                            Console.BackgroundColor = oldBg;
                        }
                        else
                        {
                            Console.WriteLine(p.Category.PadRight(15) + p.Name.PadRight(20) + p.Price.ToString());
                        }
                    }
                    break;

                case 0:
                    running = false;
                    break;
            }
        }
        else
        {
            WriteError("Siffran måste vara mellan 0-3");
        }
    }
    else
    {
        WriteError("Ange siffran för ditt menyval");
    }
}

// Metoder
void WriteError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(message);
    Console.ResetColor();
}
void WriteSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(message);
    Console.ResetColor();
}

// Klasser
public class Product
{
    public string Category { get; set; }
    public string Name { get; set; }
    public PriceInfo Price { get; set; }

    public Product(string category, string name, decimal price)
    {
        Category = category;
        Name = name;
        Price = new PriceInfo(price);
    }

    public Product(string category, string name, PriceInfo price)
    {
        Category = category;
        Name = name;
        Price = price;
    }
}

public class PriceInfo
{
    public decimal Amount { get; set; }
    public string Currency { get; set; }

    public PriceInfo(decimal amount, string currency = "kr")
    {
        Amount = amount;
        Currency = currency;
    }

    public override string ToString()
    {
        return string.IsNullOrWhiteSpace(Currency)
            ? Amount.ToString("0.##")
            : $"{Amount:0.##} {Currency}";
    }
}
