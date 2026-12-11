using System;
using Spectre.Console;

namespace BuyNaBai
{
    public partial class Program
    {
        static void RunCreatorDashboard(Product[] catalog, int catalogCount, CustomerAccount currentUser, CustomerAccount[] accounts, int accountnums, AppFeedback[] feedbacks, ref int feedbackCount)
        {
            CreatorProfile creator = currentUser.AffiliateProfile;
            Cart affiliateCart = currentUser.ActiveCart;

            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                RenderHeader(
                    "CREATOR DASHBOARD",
                    $"Affiliate: [bold white]{Markup.Escape(currentUser.Username)}[/] | Niche: [bold #FFA07A]{creator.Niche}[/] | Region: [bold #E056FD]{creator.Region}[/]\n" +
                    $"[grey70]Realized Commission Earned:[/] [bold #FFA07A]PHP {creator.TotalCommissionEarned:N2}[/] | [grey70]Published Videos:[/] [bold white]{creator.VideoCount}[/] | [grey70]Staged in Cart:[/] [bold white]{affiliateCart.ItemCount}[/]",
                    "#FF758C");

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .WrapAround(true) 
                        .HighlightStyle(HighlightAccent)
                        .PageSize(10)
                        .AddChoices(new[] {
                            $"1. Browse Products in My Niche ({creator.Niche})",
                            "2. Add Sample Product to Interest Cart (Draft Video)",
                            "3. Remove Product from Interest Cart",
                            "4. View Interest Cart Summary & Earnings Projection",
                            "5. Export Cart Summary & Publish Affiliate Videos",
                            "6. View My Published Affiliate Videos & Stock",
                            "7. Change My Niche",
                            "8. Leave App Feedback & Rating",
                            "9. Return to Main Menu"
                        }));

                if (choice.StartsWith("1"))
                {
                    Product[] nicheProducts = new Product[catalogCount];
                    int count = 0;
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && compareStrings(catalog[i].Category, creator.Niche))
                            nicheProducts[count++] = catalog[i];
                    }

                    if (count == 0)
                    {
                        AnsiConsole.MarkupLine("[bold #FFA07A]No products found matching your niche.[/]");
                    }
                    else
                    {
                        var sortChoice = AnsiConsole.Prompt(
                            new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                                .Title("Sort Options:")
                                .AddChoices(new[] {
                                    "1. Default (Unsorted)",
                                    "2. Sort by Price (Lowest to Highest)",
                                    "3. Sort by Commission Rate (Highest to Lowest)"
                                }));

                        if (sortChoice.StartsWith("2")) sortByPrice(nicheProducts, count); //Sorts by price
                        else if (sortChoice.StartsWith("3")) sortByCommRate(nicheProducts, count); //Sorts by commission rate

                        displayProductList(nicheProducts, count); //Displays the list of products after choosing from sorting style
                    }
                }

                //==========================================
                //  ADDING A SAMPLE INTEREST TO CART
                //==========================================

                else if (choice.StartsWith("2"))
                {
                    Product[] nicheList = new Product[catalogCount];
                    int mCount = 0;
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && compareStrings(catalog[i].Category, creator.Niche))
                            nicheList[mCount++] = catalog[i];
                    }

                    if (mCount == 0)
                    {
                        AnsiConsole.MarkupLine("[bold #FFA07A]No products available in this niche.[/]");
                    }
                    else
                    {
                        bool adding = true;
                        while (adding)
                        {
                            AnsiConsole.Clear();
                            RenderHeader("ADD SAMPLE TO INTEREST CART", "Select a qualified sample product and content format (Export cart to publish)", "#E056FD");
                            displayProductList(nicheList, mCount); //DISPLAYS THE LIST OF PRODUCTS UNDER THE CHOSEN NICHE

                            int pNum = AnsiConsole.Prompt(
                                new TextPrompt<int>("[bold #FFA07A]Enter Product ID (or 0 to cancel):[/]")
                                    .Validate(n => n >= 0 && n <= mCount ? ValidationResult.Success() : ValidationResult.Error("[bold #FF758C]Invalid Product ID[/]")));

                            if (pNum == 0) break;

                            Product selected = nicheList[pNum - 1];

                            if (selected is PhysProduct phys && !phys.SampleAvailability)
                            {
                                AnsiConsole.MarkupLine("[bold #FF758C][[ACCESS DENIED]] Sample currently unavailable for this physical item![/]"); //Sample is not available
                                adding = AnsiConsole.Confirm("Choose another product instead?", true);
                                continue;
                            }

                            int qty = AnsiConsole.Prompt(
                                new TextPrompt<int>("Enter sample stock units to allocate:")
                                    .Validate(q => q > 0 ? ValidationResult.Success() : ValidationResult.Error("[bold #FF758C]Stock must be at least 1[/]"))); //ENSURES THAT THE USER ENTERS A VALID VALUE FOR STOCKS

                            string videoType = AnsiConsole.Prompt(
                                new SelectionPrompt<string>()
                                    .WrapAround(true)
                                    .HighlightStyle(HighlightAccent)
                                    .Title("Select Content Format:")
                                    .AddChoices(new[] { "Unboxing", "Video" }));

                            affiliateCart.addItem(new CartItem(selected, qty, null, null, videoType)); //ADDS THE CHOSEN ITEM TO THE CART

                            AnsiConsole.MarkupLine($"[bold #FFA07A]-> Staged in Interest Cart: [white]{Markup.Escape(selected.ProdName)} - {videoType}[/] (Stock: {qty} pcs)[/]");
                            AnsiConsole.MarkupLine("[grey70]Tip: Use Option 5 (Export Cart Summary) to publish your staged videos to your shop.[/]");
                            adding = AnsiConsole.Confirm("Add another product to Interest Cart?", true);
                        }
                    }
                }
                else if (choice.StartsWith("3"))
                {
                    RunRemoveFromCart(affiliateCart); //Triggers the removefromcart method in Program.cs which uses removeItem from CartSubsystems.cs
                }
                else if (choice.StartsWith("4"))
                {
                    affiliateCart.displayCart(); //Shows all the items inside the cart currently
                }
                else if (choice.StartsWith("5")) //Exporting cart summary
                {
                    if (affiliateCart.ItemCount == 0)
                    {
                        AnsiConsole.MarkupLine("[bold #FFA07A][[Warning]] Your Interest Cart is empty. Add sample products first![/]");
                    }
                    else
                    { //IF THE CART IS NOT EMPTY, IT PROMPTS THE USER TO ENTER A FILE NAME TO EXPORT THE SUMMARY OF THEIR ORDERS/SAMPLES
                        string fname = AnsiConsole.Ask<string>("Enter export filename (e.g., [bold #FFA07A]CartSummary.txt[/]):");
                        affiliateCart.exportCartToFile(fname, currentUser, accounts, accountnums);
                    }
                }
                else if (choice.StartsWith("6")) //VIEW VIDEOS
                 {
                    if (creator.VideoCount == 0)
                    {
                        AnsiConsole.MarkupLine("[bold #FFA07A]You have no published videos yet. Add items to your Interest Cart and Export Summary to publish them![/]");
                    }
                    else
                    { //THE FORMAT FOR DISPLAYING PUBLISHED VIDEOS
                        var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                        table.Title($"[bold #FF758C]@{Markup.Escape(currentUser.Username)}'S PUBLISHED VIDEO SHOWCASE[/]");
                        table.AddColumn(new TableColumn("[bold #E056FD]#[/]").Centered());
                        table.AddColumn(new TableColumn("[bold #E056FD]Video Title[/]"));
                        table.AddColumn(new TableColumn("[bold #E056FD]Unit Price[/]").RightAligned());
                        table.AddColumn(new TableColumn("[bold #E056FD]Comm %[/]").Centered());
                        table.AddColumn(new TableColumn("[bold #E056FD]Remaining Stock[/]").Centered());

                        for (int i = 0; i < creator.VideoCount; i++)
                        {
                            AffiliateVideo vid = creator.Videos[i];
                            table.AddRow(
                                (i + 1).ToString(),
                                $"[white]{Markup.Escape(vid.VideoTitle)}[/]",
                                $"PHP {vid.Product.ProdPrice:N2}",
                                $"[bold #FF758C]{vid.Product.CommRate * 100}%[/]",
                                $"[bold #FFA07A]{vid.Stock} pcs[/]"
                            );
                        }
                        AnsiConsole.Write(table);
                    }
                }

                //=======================================
                //  CHANGING NICHES
                //=======================================

                else if (choice.StartsWith("7")) 
                {
                    string newNiche = AnsiConsole.Prompt( //PROMPTS THE USER TO PICK FROM THE CHOICES TO SET AS THEIR NEW NICHE
                        new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                            .Title("Select new Niche:")
                            .AddChoices(new[] { "Tech", "Beauty", "Education", "Fitness", "Fashion", "Fun", "Pets", "Cancel" }));

                    if (newNiche == "Cancel") //NICHE STAYS AS IS IF THE USER CHOOSES CANCEL OPTION
                    {
                        AnsiConsole.MarkupLine("[grey70]Niche change cancelled.[/]");
                    }
                    else
                    {
                        creator.setNiche(newNiche); //IF THE USER CHANGES NICHES, DATAPERSISTENCE UPDATES THEIR ACCOUNT INFO (NICHE PART)

                        if (!currentUser.IsGuest)
                        {
                            DataPersistence.SaveCustomerAccs(accounts, accountnums);
                        }

                        AnsiConsole.MarkupLine($"[bold #FFA07A]-> Niche updated to: [underline white]{creator.Niche}[/][/]");
                    }
                }
                else if (choice.StartsWith("8")) //WHEN THE USER WANTS TO SUBMIT A FEEDBACK
                {
                    RunSubmitAppFeedback(currentUser, feedbacks, ref feedbackCount);
                }
                else
                {
                    running = false;
                    break;
                }

                AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");
                Console.ReadKey(true);
            }
        }
    }
}