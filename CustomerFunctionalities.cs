using System;
using Spectre.Console;

namespace BuyNaBai
{
    public partial class Program
    {
        static void RunCustomerDashboard(
            Product[] catalog, int catalogCount,
            CustomerAccount[] accounts, ref int accountnums,
            OrderLog[] globalLogs, ref int globalLogCount, string globalLogFile,
            AppFeedback[] feedbacks, ref int feedbackCount,
            ProductReview[] productReviews, ref int productReviewCount)
        {
            AnsiConsole.Clear();
            RenderHeader("CUSTOMER ACCOUNT PORTAL", "Sign in or register an account to shop or apply as a TikTok Affiliate", "#E056FD");

            var authChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .WrapAround(true)
                    .HighlightStyle(HighlightAccent)
                    .AddChoices(new[] {
                        "1. Login to Existing Account",
                        "2. Register New Account",
                        "3. Return to Main Menu"
                    }));

            CustomerAccount currentUser = null;

            if (authChoice.StartsWith("1"))
            {
                string user = AnsiConsole.Ask<string>("Enter Username:");
                string pass = AnsiConsole.Prompt(new TextPrompt<string>("Enter Password:").Secret('*'));

                for (int i = 0; i < accountnums; i++)
                {
                    if (accounts[i] != null &&
                        accounts[i].Username.Equals(user, StringComparison.OrdinalIgnoreCase) &&
                        accounts[i].Password == pass)
                    {
                        currentUser = accounts[i];
                        break;
                    }
                }

                if (currentUser == null)
                {
                    AnsiConsole.MarkupLine("[bold #FF758C][[ACCESS DENIED]] Invalid username or password.[/]");
                    AnsiConsole.MarkupLine("[grey]Press any key to return...[/]");
                    Console.ReadKey(true);
                    return;
                }
            }
            else if (authChoice.StartsWith("2"))
            {
                if (accountnums >= accounts.Length)
                {
                    AnsiConsole.MarkupLine("[bold #FF758C][[Error]] Maximum account capacity reached.[/]");
                    Console.ReadKey(true);
                    return;
                }

                string newUser = AnsiConsole.Ask<string>("Choose a Username:");
                for (int i = 0; i < accountnums; i++)
                {
                    if (accounts[i] != null && accounts[i].Username.Equals(newUser, StringComparison.OrdinalIgnoreCase))
                    {
                        AnsiConsole.MarkupLine("[bold #FF758C][[Error]] Username already exists.[/]");
                        Console.ReadKey(true);
                        return;
                    }
                }

                string newPass = AnsiConsole.Prompt(new TextPrompt<string>("Create a Password:").Secret('*'));
                currentUser = new CustomerAccount(newUser, newPass);
                accounts[accountnums++] = currentUser;
                DataPersistence.SaveCustomerAccs(accounts, accountnums);

                AnsiConsole.MarkupLine($"[bold #FFA07A][[REGISTERED]] Welcome, {Markup.Escape(newUser)}![/]");
                Console.ReadKey(true);
            }
            else
            {
                return;
            }

            if (currentUser.IsAffiliate)
            {
                RunCreatorDashboard(catalog, catalogCount, currentUser, accounts, accountnums, feedbacks, ref feedbackCount);
                return;
            }

            DataPersistence.LoadCustomerCart(currentUser.Username, currentUser.ActiveCart, catalog, catalogCount);

            if (currentUser.ActiveCart.ItemCount > 0)
                AnsiConsole.MarkupLine($"[bold #FFA07A]-> Loaded [white]{currentUser.ActiveCart.ItemCount}[/] active items saved from your previous session.[/]");

            bool running = true;
            while (running)
            {
                AnsiConsole.Clear();
                RenderHeader("CUSTOMER SHOPPING DASHBOARD", $"Active User: [bold #FFA07A]{Markup.Escape(currentUser.Username)}[/]\n[grey70]Browse affiliate creator videos, shop products, or apply for TikTok Affiliate[/]", "#FF758C");

                var custOption = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .WrapAround(true)
                        .HighlightStyle(HighlightAccent)
                        .PageSize(10)
                        .AddChoices(new[] {
                            "1. View Affiliate Products & Videos (Creator Shops)",
                            "2. View Shopping Cart",
                            "3. Remove Product from Shopping Cart",
                            "4. Checkout & Generate Official Receipt",
                            "5. Apply for TikTok Affiliate Program",
                            "6. View Product Ratings & Customer Reviews",
                            "7. Rate & Review Purchased Products",
                            "8. Leave App Feedback & Rating",
                            "9. Return to Main Menu"
                        }));

                if (custOption.StartsWith("1"))
                {
                    RunBrowseAffiliateShops(currentUser, accounts, accountnums);
                }
                else if (custOption.StartsWith("2"))
                {
                    currentUser.ActiveCart.displayCustomerCart();
                }
                else if (custOption.StartsWith("3")) 
                {
                    RunRemoveFromCart(currentUser.ActiveCart, currentUser.Username);
                }
                else if (custOption.StartsWith("4"))
                {
                    if (currentUser.ActiveCart.ItemCount == 0)
                    {
                        AnsiConsole.MarkupLine("[bold #FFA07A]Your cart is empty. Nothing to checkout.[/]");
                    }
                    else
                    {
                        string receiptName = $"Receipt_{currentUser.Username}.txt";
                        currentUser.ActiveCart.generateReceipt(currentUser.Username, receiptName, globalLogs, ref globalLogCount, globalLogFile, catalog, catalogCount, accounts, accountnums);
                    }
                }
                else if (custOption.StartsWith("5"))
                {
                    AnsiConsole.Clear();
                    RenderHeader("AFFILIATE ONBOARDING", "CreatorProfile qualification and niche matching validation", "#E056FD");

                    string regionInput = AnsiConsole.Prompt(
                        new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                            .Title("Select your Region:")
                            .AddChoices(new[] { "PH", "US", "Other", "Cancel" }));

                    if (regionInput == "Cancel")
                    {
                        AnsiConsole.MarkupLine("[grey70]Affiliate application cancelled.[/]");
                    }
                    else
                    {
                        string nicheInput = AnsiConsole.Prompt(
                            new SelectionPrompt<string>().WrapAround(true).HighlightStyle(HighlightAccent)
                                .Title("Select your Niche:")
                                .AddChoices(new[] { "Tech", "Beauty", "Education", "Fitness", "Fashion", "Fun", "Pets", "Cancel" }));

                        if (nicheInput == "Cancel")
                        {
                            AnsiConsole.MarkupLine("[grey70]Affiliate application cancelled.[/]");
                        }
                        else
                        {
                            double followerInput = AnsiConsole.Ask<double>("Enter your Follower Count (or -1 to cancel):");

                            if (followerInput < 0)
                            {
                                AnsiConsole.MarkupLine("[grey70]Affiliate application cancelled.[/]");
                            }
                            else if (currentUser.ApplyForAffiliate(regionInput, nicheInput, followerInput))
                            {
                                currentUser.ActiveCart.clearCart();
                                DataPersistence.SaveCustomerAccs(accounts, accountnums);

                                AnsiConsole.MarkupLine("[bold #FFA07A][[APPROVED]] You are now a TikTok Affiliate![/]");
                                AnsiConsole.MarkupLine("[grey]Press any key to enter your Creator Dashboard...[/]");
                                Console.ReadKey(true);

                                RunCreatorDashboard(catalog, catalogCount, currentUser, accounts, accountnums, feedbacks, ref feedbackCount);
                                return;
                            }
                            else
                            {
                                AnsiConsole.MarkupLine("[bold #FF758C][[ACCESS DENIED]] You do not meet the minimum follower requirement for your region.[/]");
                                AnsiConsole.MarkupLine("[grey70]You will remain on your Customer account.[/]");
                            }
                        }
                    }
                }
                else if (custOption.StartsWith("6"))
                {
                    RunViewProductRatings(catalog, catalogCount, productReviews, productReviewCount);
                }
                else if (custOption.StartsWith("7"))
                {
                    RunLeaveProductReview(currentUser, catalog, catalogCount, globalLogs, globalLogCount, productReviews, ref productReviewCount);
                }
                else if (custOption.StartsWith("8"))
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

        static void RunViewProductRatings(Product[] catalog, int catalogCount, ProductReview[] productReviews, int productReviewCount)
        {
            AnsiConsole.Clear();
            RenderHeader("PRODUCT RATINGS & BUYER REVIEWS", "View overall star ratings and verified customer feedback across all catalog items", "#E056FD");

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
            table.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
            table.AddColumn(new TableColumn("[bold #E056FD]Niche[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Price[/]").RightAligned());
            table.AddColumn(new TableColumn("[bold #E056FD]Current Rating[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Buyer Reviews[/]").Centered());

            for (int i = 0; i < catalogCount; i++)
            {
                Product p = catalog[i];
                if (p == null) continue;

                int writtenReviews = 0;
                for (int r = 0; r < productReviewCount; r++)
                {
                    if (productReviews[r] != null && productReviews[r].ProductName.Equals(p.ProdName, StringComparison.OrdinalIgnoreCase))
                        writtenReviews++;
                }

                string formattedRating = (p.Rating % 1 == 0) ? ((int)p.Rating).ToString() : p.Rating.ToString("0.####");

                table.AddRow(
                    (i + 1).ToString(),
                    $"[white]{Markup.Escape(p.ProdName)}[/]",
                    $"[grey70]{p.Category}[/]",
                    $"PHP {p.ProdPrice:N2}",
                    $"[bold #FFA07A]★ {formattedRating} / 5[/]",
                    $"[white]{writtenReviews} review(s)[/]"
                );
            }
            AnsiConsole.Write(table);

            if (productReviewCount == 0)
            {
                AnsiConsole.MarkupLine("\n[grey70][[No written buyer reviews submitted yet]][/]");
                return;
            }

            if (AnsiConsole.Confirm("\nView written customer comments?", true))
            {
                var revTable = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                revTable.Title("[bold #FF758C]VERIFIED BUYER PRODUCT REVIEWS[/]");
                revTable.AddColumn(new TableColumn("[bold #E056FD]#[/]").Centered());
                revTable.AddColumn(new TableColumn("[bold #E056FD]Date & Time[/]").Centered());
                revTable.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                revTable.AddColumn(new TableColumn("[bold #E056FD]Buyer[/]"));
                revTable.AddColumn(new TableColumn("[bold #E056FD]Rating[/]").Centered());
                revTable.AddColumn(new TableColumn("[bold #E056FD]Comment[/]"));

                for (int i = 0; i < productReviewCount; i++)
                {
                    ProductReview rev = productReviews[i];
                    revTable.AddRow(
                        (i + 1).ToString(),
                        rev.Timestamp.ToString("dd MMM yyyy hh:mm tt"),
                        $"[white]{Markup.Escape(rev.ProductName)}[/]",
                        $"[grey70]{Markup.Escape(rev.Username)}[/]",
                        $"[bold #FFA07A]★ {rev.Rating}/5[/]",
                        $"[white]{Markup.Escape(rev.Comment)}[/]"
                    );
                }
                AnsiConsole.Write(revTable);
            }
        }

        //==========================================
        // LEAVING PRODUCT REVIEWS
        //==========================================

        static void RunLeaveProductReview( 
            CustomerAccount currentUser,
            Product[] catalog, int catalogCount,
            OrderLog[] globalLogs, int globalLogCount,
            ProductReview[] productReviews, ref int productReviewCount)
        {
            AnsiConsole.Clear();
            RenderHeader("RATE & REVIEW PURCHASED PRODUCTS", "Verified Purchase Check: Leave a rating and feedback on products you have ordered", "#E056FD");

            if (productReviewCount >= productReviews.Length)
            {
                AnsiConsole.MarkupLine("[bold #FF758C][[Notice]] Product review storage is currently full.[/]"); //C# 1D ARRAYS HAS A STANDARD LIMIT OF 200 INDICES ( 200 REVIEWS )
                return;
            }

            // Collect unique products this customer has actually purchased from GlobalOrderLogs
            Product[] purchasedProducts = new Product[catalogCount];
            int purchasedCount = 0;

            for (int c = 0; c < catalogCount; c++)
            {
                Product prod = catalog[c];
                if (prod == null) continue;

                bool boughtByUser = false;
                for (int l = 0; l < globalLogCount; l++)
                {
                    OrderLog log = globalLogs[l];
                    if (log != null &&
                        log.CustomerName.Equals(currentUser.Username, StringComparison.OrdinalIgnoreCase) &&
                        log.ProductSummary.IndexOf(prod.ProdName, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        boughtByUser = true;
                        break;
                    }
                }

                if (boughtByUser) //THIS PART CHECKS IF THE USER HAS PURCHASED THE PRODUCT BY GOING THROUGH THE GLOBAL LOGS
                {
                    purchasedProducts[purchasedCount++] = prod;
                }
            }

            if (purchasedCount == 0) //CAN'T REVIEW IF HAVEN'T PURCHASED A PRODUCT
            {
                AnsiConsole.MarkupLine("[bold #FFA07A][[ACCESS RESTRICTED]] You haven't purchased any products yet![/]");
                AnsiConsole.MarkupLine("[grey70]Only verified buyers who have checked out an order can leave a product rating and review.[/]");
                return;
            }

            var prodPrompt = new SelectionPrompt<string>() //LETS THE USER PICK A PRODUCT TO LEAVE A REVIEW ON
                .WrapAround(true)
                .HighlightStyle(HighlightAccent)
                .Title("Select a purchased product to rate & review:");

            for (int i = 0; i < purchasedCount; i++)
            {
                Product p = purchasedProducts[i];
                string formattedRating = (p.Rating % 1 == 0) ? ((int)p.Rating).ToString() : p.Rating.ToString("0.####");
                prodPrompt.AddChoice($"#{i + 1}: {p.ProdName} [grey70](Current Rating: ★ {formattedRating}/5)[/]");
            }
            prodPrompt.AddChoice("Cancel");

            string picked = AnsiConsole.Prompt(prodPrompt);
            if (picked == "Cancel")
            {
                AnsiConsole.MarkupLine("[grey70]Product review cancelled.[/]");
                return;
            }

            //=============================================
            //THIS PART STARTS THE REVIEW FOR THE PRODUCT
            //=============================================

            int idx = int.Parse(picked.Substring(1, picked.IndexOf(':') - 1)) - 1;
            Product selectedProduct = purchasedProducts[idx];

            int rating = AnsiConsole.Prompt(
                new TextPrompt<int>($"[bold #FFA07A]Rate '{Markup.Escape(selectedProduct.ProdName)}' from 1 to 5 (or 0 to cancel):[/]")
                    .Validate(r => r >= 0 && r <= 5 ? ValidationResult.Success() : ValidationResult.Error("[bold #FF758C]Please enter a rating between 1 and 5 (or 0 to cancel)[/]")));

            if (rating == 0)
            {
                AnsiConsole.MarkupLine("[grey70]Product review cancelled.[/]");
                return;
            }

            string comment = AnsiConsole.Ask<string>("Enter your product review comment:");

            // Update product's average rating & persist both MasterCatalog.txt and ProductReviews.txt
            selectedProduct.AddReview(rating);
            productReviews[productReviewCount++] = new ProductReview(selectedProduct.ProdName, currentUser.Username, rating, comment, DateTime.Now);

            DataPersistence.SaveCatalog(catalog, catalogCount);
            DataPersistence.SaveProductReviews(productReviews, productReviewCount);

            string updatedAvg = (selectedProduct.Rating % 1 == 0) ? ((int)selectedProduct.Rating).ToString() : selectedProduct.Rating.ToString("0.####");
            AnsiConsole.MarkupLine($"[bold #FFA07A]-> Review submitted! [white]{Markup.Escape(selectedProduct.ProdName)}[/] is now rated [bold white]★ {updatedAvg} / 5[/].[/]");
        }

        //=============================================================
        //  METHOD USED WHEN USER BROWSES EVERY EXISTING AFFILIATE SHOP
        //=============================================================

        static void RunBrowseAffiliateShops(CustomerAccount currentUser, CustomerAccount[] accounts, int accountnums)
        {
            CustomerAccount[] affiliates = new CustomerAccount[accountnums];
            int affCount = 0;

            for (int i = 0; i < accountnums; i++)
            {
                if (accounts[i] != null && accounts[i].IsAffiliate)
                {
                    affiliates[affCount++] = accounts[i];
                }
            }

            if (affCount == 0)
            {
                AnsiConsole.MarkupLine("[bold #FFA07A]No registered TikTok Affiliates are available right now.[/]");
                return;
            }

            var shopPrompt = new SelectionPrompt<string>() //SELECTION OF AFFILIATE SHOP
                .WrapAround(true)
                .HighlightStyle(HighlightAccent)
                .Title("Select a TikTok Affiliate Creator to visit their shop:");

            for (int i = 0; i < affCount; i++) //PROVIDES A LIST OF ALL EXISTING AFFILIATE ACCOUNTS AND THEIR SHOPS
            {
                CreatorProfile prof = affiliates[i].AffiliateProfile;
                shopPrompt.AddChoice($"#{i + 1}: @{affiliates[i].Username} | Active Videos: {prof.VideoCount}");
            }
            shopPrompt.AddChoice("Cancel");

            string pickedShop = AnsiConsole.Prompt(shopPrompt);
            if (pickedShop == "Cancel") return;

            int affIdx = int.Parse(pickedShop.Substring(1, pickedShop.IndexOf(':') - 1)) - 1;
            CustomerAccount selectedAffiliate = affiliates[affIdx];
            CreatorProfile creator = selectedAffiliate.AffiliateProfile;

            if (creator.VideoCount == 0)
            {
                AnsiConsole.MarkupLine($"[bold #FFA07A]@{Markup.Escape(selectedAffiliate.Username)} currently has no products in stock.[/]");
                return;
            }


            //======================================
            //BROWSING THROUGH AN AFFILIATE'S SHOP
            //======================================


            bool shoppingAffiliate = true;
            while (shoppingAffiliate)
            {
                AnsiConsole.Clear();
                RenderHeader($"@{selectedAffiliate.Username.ToUpper()}'S AFFILIATE SHOP", $"Niche: [bold #FFA07A]{creator.Niche}[/] | Region: [bold #E056FD]{creator.Region}[/]", "#FF758C");

                var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                table.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Video Showcase[/]"));
                table.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                table.AddColumn(new TableColumn("[bold #E056FD]Niche[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Price[/]").RightAligned());
                table.AddColumn(new TableColumn("[bold #E056FD]Rating[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Stock[/]").Centered());

                for (int i = 0; i < creator.VideoCount; i++)
                {
                    AffiliateVideo vid = creator.Videos[i];
                    table.AddRow(
                        (i + 1).ToString(),
                        $"[bold #FFA07A]{Markup.Escape(vid.VideoTitle)}[/]",
                        $"[white]{Markup.Escape(vid.Product.ProdName)}[/]",
                        $"[grey70]{vid.Product.Category}[/]",
                        $"PHP {vid.Product.ProdPrice:N2}",
                        $"★ {vid.Product.Rating:F1}",
                        $"{vid.Stock} pcs"
                    );
                }
                AnsiConsole.Write(table);

                int vNum = AnsiConsole.Prompt(
                    new TextPrompt<int>("[bold #FFA07A]Enter Video ID to add to cart (or 0 to go back):[/]")
                        .Validate(n => n >= 0 && n <= creator.VideoCount ? ValidationResult.Success() : ValidationResult.Error("[bold #FF758C]Invalid ID[/]")));

                if (vNum == 0) break;

                AffiliateVideo chosenVid = creator.Videos[vNum - 1];

                //THIS PART ENSURES THE CUSTOMER ENTERS A VALID AMOUNT TO PURCHASE
                int qty = AnsiConsole.Prompt(
                    new TextPrompt<int>($"Enter quantity (Max {chosenVid.Stock}):")
                        .Validate(q => q > 0 && q <= chosenVid.Stock ? ValidationResult.Success() : ValidationResult.Error($"[bold #FF758C]Must be between 1 and {chosenVid.Stock}[/]")));

                currentUser.ActiveCart.addItem(new CartItem(chosenVid.Product, qty, selectedAffiliate, chosenVid));
                currentUser.ActiveCart.saveActiveCartToFile(currentUser.Username);

                AnsiConsole.MarkupLine($"[bold #FFA07A]-> Added [white]{Markup.Escape(chosenVid.Product.ProdName)}[/] from @{Markup.Escape(selectedAffiliate.Username)}'s video to your cart![/]");
                shoppingAffiliate = AnsiConsole.Confirm("Add another item from this affiliate's shop?", false);
            }
        }
    }
}