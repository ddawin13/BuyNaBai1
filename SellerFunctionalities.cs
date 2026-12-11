using System;
using Spectre.Console;

namespace BuyNaBai
{
    public partial class Program
    {
        static void RunSellerDashboard(Product[] catalog, ref int catalogCount) //DASHBOARD FOR SELLERS
        {
            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                RenderHeader("PRODUCT SELLER DASHBOARD", "Manage products, toggle creator samples, and view sales bar graphs", "#FF758C");

                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .WrapAround(true)
                        .HighlightStyle(HighlightAccent)
                        .PageSize(7)
                        .AddChoices(new[] {
                            "1. View My Inventory & Ratings",
                            "2. Add New Product to Catalog",
                            "3. Toggle Physical Sample Availability",
                            "4. View Sales Performance Reports (Daily, Monthly, Yearly)",
                            "5. View Sales Volume Bar Graph (Visualization)",
                            "6. Return to Main Menu"
                        }));

                if (option.StartsWith("1"))
                {
                    displayProductList(catalog, catalogCount); //DISPLAYS THE LIST OF ITEMS 
                }

                // =========================================
                // ADDING NEW PRODUCT TO THE CATALOG
                // =========================================
                else if (option.StartsWith("2")) 
                {
                    if (catalogCount < catalog.Length)
                    {
                        string name = AnsiConsole.Ask<string>("Enter Product Name:"); //ENTERING PRODUCT NAME
                        string cat = AnsiConsole.Prompt(
                            new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                                .Title("Choose Category:")
                                .AddChoices(new[] { "Tech", "Beauty", "Education", "Fitness", "Fashion", "Fun", "Pets" })); //CHOOSING A CATEGORY FOR THE PRODUCT

                        double price = AnsiConsole.Ask<double>("Enter Price (PHP):"); //PRODUCT PRICE
                        double rate = AnsiConsole.Ask<double>("Enter Commission Rate (e.g., 0.15 for 15%):"); //PRODUCT COMMISSION RATE
                        string prodLink = AnsiConsole.Ask<string>("Enter product link (URL/Shop link):"); //LINK FOR THE PRODUCT
                        string typeChoice = AnsiConsole.Prompt(
                            new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                                .Title("Product Type:")
                                .AddChoices(new[] { "Physical Product", "Digital Product" })); //CHOOSING BETWEEN PHYSICAL AND DIGITAL PRODUCT

                        if (typeChoice.StartsWith("Physical"))
                        {
                            bool hasSample = AnsiConsole.Confirm("Is a free sample available for affiliates?", true); //SELLER CHOOSES IF THE PRODUCT SHOULD BE SAMPLE-AVAILABLE
                            catalog[catalogCount++] = new PhysProduct(name, cat, price, rate, 5.0, hasSample, prodLink); 
                        }
                        else //PRODUCT US THEN ADDED TO THE OFFICIAL LIST
                        {
                            catalog[catalogCount++] = new DigitalProduct(name, cat, price, rate, 5.0, prodLink);
                        }

                        DataPersistence.SaveCatalog(catalog, catalogCount); //USES DATAPERSISTENCE TO SAVE THE DATA TO THE LIST USING SAVECATALOG METHOD
                        AnsiConsole.MarkupLine("[bold #FFA07A]-> Product added and saved to catalog![/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[bold #FF758C][[Error]] Catalog storage is full![/]");
                    }
                }

                // =============================================
                // TOGGLE SAMPLE AVAILABILITY
                // =============================================

                else if (option.StartsWith("3")) 
                {
                    var physList = new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent).Title("Select Physical Product to toggle sample status:");
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] is PhysProduct p)
                            physList.AddChoice($"#{i + 1}: {p.ProdName} [grey70]({(p.SampleAvailability ? "Available" : "Unavailable")})[/]"); //SAMPLE AVAILABILITY TOGGLE BETWEEN UNAVAILABLE/AVAILABLE
                    }
                    physList.AddChoice("Cancel");

                    string picked = AnsiConsole.Prompt(physList);
                    if (picked != "Cancel")
                    {
                        int idx = int.Parse(picked.Substring(1, picked.IndexOf(':') - 1)) - 1;
                        PhysProduct target = (PhysProduct)catalog[idx];
                        target.setSampleAvailability(!target.SampleAvailability); //CHANGES THE AVAILABILITY OF THE CHOSEN PRODUCT

                        DataPersistence.SaveCatalog(catalog, catalogCount);
                        AnsiConsole.MarkupLine($"[bold #FFA07A]-> Sample status for [white]{Markup.Escape(target.ProdName)}[/] toggled to: [underline white]{(target.SampleAvailability ? "Available" : "Unavailable")}[/][/]");
                    }
                }
                else if (option.StartsWith("4")) //VIEW SALES PERFORMANCE (DAILY, MONTHLY, YEARLY)
                {
                    displaySellerSalesReports(catalog, catalogCount);
                }
                else if (option.StartsWith("5")) //DISPLAYS A VISUAL OF THE PRODUCT SALES
                {
                    displaySalesBarGraph(catalog, catalogCount);
                }
                else
                {
                    running = false; //IF USER CHOOSES OPTION 6 (RETURNS TO MAIN MENU)
                    break;
                }

                AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");
                Console.ReadKey(true);
            }
        }
    }
}