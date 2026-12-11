using Spectre.Console;
using System;
using System.IO;

namespace BuyNaBai
{
    public partial class Program
    {
        const string ProductSalesFile = "ProductSalesData.txt";
        public static readonly Style HighlightAccent = new Style(new Color(255, 160, 122), decoration: Decoration.Bold);

        // --- Helper: Reusable Dashboard Header ---
        public static void RenderHeader(string title, string subtitle, string titleColor = "#FF758C")
        {
            var panel = new Panel(new Markup($"[grey70]{subtitle}[/]\n"))
            {
                Header = new PanelHeader($"[bold {titleColor}] ► {title} [/]", Justify.Left),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey37),
                Padding = new Padding(1, 0, 1, 0)
            };
            AnsiConsole.Write(panel);
            Console.WriteLine();
        }

        // --- Shared Helper: Submit App Feedback & Rating ---

        //==================================================
        // SUBMIT APP FEEDBACK ( AFFILIATE / GUEST )
        //==================================================

        static void RunSubmitAppFeedback(CustomerAccount currentUser, AppFeedback[] feedbacks, ref int feedbackCount)
        {
            AnsiConsole.Clear();
            RenderHeader("APP FEEDBACK & RATING", "Share your experience using BuyNaBai (Rating 1-5)", "#E056FD");

            if (feedbackCount >= feedbacks.Length)
            {
                AnsiConsole.MarkupLine("[bold #FF758C][[Notice]] Feedback storage is currently full.[/]");
                return;
            }

            int rating = AnsiConsole.Prompt(
                new TextPrompt<int>("[bold #FFA07A]Rate the app from 1 to 5 (or 0 to cancel):[/]")
                    .Validate(r => r >= 0 && r <= 5 ? ValidationResult.Success() : ValidationResult.Error("[bold #FF758C]Please enter a rating between 1 and 5 (or 0 to cancel)[/]"))); //Checks if the 
            //rating is between 1 to 5

            if (rating == 0) //Rating is cancelled
            {
                AnsiConsole.MarkupLine("[grey70]Feedback submission cancelled.[/]");
                return;
            }

            string comment = AnsiConsole.Ask<string>("Enter your feedback comment:");
            string roleLabel = currentUser.IsAffiliate ? "Affiliate" : "Customer";

            feedbacks[feedbackCount++] = new AppFeedback(currentUser.Username, roleLabel, rating, comment, DateTime.Now);
            DataPersistence.SaveAppFeedback(feedbacks, feedbackCount); //Saves the feedback using DataPersistence.cs 

            AnsiConsole.MarkupLine($"[bold #FFA07A]-> Thank you for your {rating}/5 rating and feedback![/]");
        }


        // --- Admin Helper: Display All App Feedbacks & Average Rating ---

        //====================================================
        // DISPLAYS ALL FEEDBACKS ON THE APP ( ADMIN ACCESS )
        //====================================================

        static void displayAppFeedbacks(AppFeedback[] feedbacks, int feedbackCount)
        {
            if (feedbackCount == 0)
            {
                AnsiConsole.MarkupLine("[bold #FFA07A][[No app feedback submitted yet]][/]");
                return;
            }

            double totalRating = 0;
            for (int i = 0; i < feedbackCount; i++)
            {
                totalRating += feedbacks[i].Rating; //loops through every existing feedback and gets the total of every rating
            }

            double avgRating = Math.Round(totalRating / feedbackCount, 4);
            string formattedAvg = (avgRating % 1 == 0) ? ((int)avgRating).ToString() : avgRating.ToString("0.####"); //Gets the average rating

            var summaryPanel = new Panel(
                $"[grey70]Total Reviews Submitted :[/] [bold white]{feedbackCount}[/]\n" +
                $"[grey70]Average App Rating      :[/] [bold #FFA07A]★ {formattedAvg} / 5[/]")
            {
                Header = new PanelHeader("[bold #FF758C] BUYNABAI APP RATING SUMMARY [/]"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey37)
            };
            AnsiConsole.Write(summaryPanel);

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
            table.AddColumn(new TableColumn("[bold #E056FD]#[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Date & Time[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]User[/]"));
            table.AddColumn(new TableColumn("[bold #E056FD]Role[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Rating[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Feedback Comment[/]"));

            for (int i = 0; i < feedbackCount; i++)
            {
                AppFeedback fb = feedbacks[i]; //gets the details of the feedback under feedbacks[i] array and displays the details
                table.AddRow(
                    (i + 1).ToString(),
                    fb.Timestamp.ToString("dd MMM yyyy hh:mm tt"),
                    $"[white]{Markup.Escape(fb.Username)}[/]",
                    $"[grey70]{fb.Role}[/]",
                    $"[bold #FFA07A]★ {fb.Rating}/5[/]",
                    $"[white]{Markup.Escape(fb.Comment)}[/]"
                );
            }
            AnsiConsole.Write(table);
        }

        //=======================================================
        // REMOVING AN ITEM FROM THE CART ( AFFILIATE AND GUEST )
        //=======================================================


        static void RunRemoveFromCart(Cart cart, string customerName = null)
        {
            if (cart.ItemCount == 0)
            {
                AnsiConsole.MarkupLine("[bold #FFA07A]Cart is already empty.[/]");
                return;
            }

            var removePrompt = new SelectionPrompt<string>()
                .WrapAround(true)
                .HighlightStyle(HighlightAccent)
                .Title("Select item to remove:");

            for (int i = 0; i < cart.ItemCount; i++)
            {
                removePrompt.AddChoice($"#{i + 1}: {cart.Items[i].Product.ProdName} (Qty: {cart.Items[i].EstSalesUnits})"); //Loops through an array of items inside your cart and
                //adds them as a selectable option for the remove prompt
            }
            removePrompt.AddChoice("Cancel"); //"Cancel Choice

            string removePick = AnsiConsole.Prompt(removePrompt); //Asks for the input number of item to be removed
            if (removePick != "Cancel")
            {
                int rIdx = int.Parse(removePick.Substring(1, removePick.IndexOf(':') - 1)) - 1;
                cart.removeItem(rIdx); //removes the item from the cart (Located in CartSubsystems.cs)
                if (customerName != null) cart.saveActiveCartToFile(customerName);
                AnsiConsole.MarkupLine("[bold #FFA07A]-> Item removed successfully![/]");
            }
        }

       //======================================
       // DISPLAYS THE LIST OF ITEMS/PRODUCTS
       //======================================
        static void displayProductList(Product[] list, int count)
        {
            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
            table.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Type[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
            table.AddColumn(new TableColumn("[bold #E056FD]Category[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Price[/]").RightAligned());
            table.AddColumn(new TableColumn("[bold #E056FD]Comm %[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Rating[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Sample / Link[/]").Centered());

            for (int i = 0; i < count; i++)
            {
                if (list[i] != null) table.AddRow(list[i].getTableRow(i + 1));
            }
            AnsiConsole.Write(table);
        }


        //================================================
        // DISPLAY THE GLOBAL ORDER LOGS ( ADMIN ACCESS )
        //================================================


        static void displayGlobalOrderLogs(OrderLog[] logs, int logCount)
        {
            if (logCount == 0)
            {
                AnsiConsole.MarkupLine("[bold #FFA07A][[No customer orders recorded yet]][/]");
                return;
            }

            var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37); //Sets the format for the order display
            table.Title("[bold #FF758C]GLOBAL TRANSACTION AUDIT LOGS (ALL SESSIONS)[/]");
            table.Caption($"[grey70]Total Lifetime Orders Recorded: {logCount}[/]");

            table.AddColumn(new TableColumn("[bold #E056FD]Order #[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Date & Time[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Customer[/]"));
            table.AddColumn(new TableColumn("[bold #E056FD]Items Purchased[/]"));
            table.AddColumn(new TableColumn("[bold #E056FD]Units[/]").Centered());
            table.AddColumn(new TableColumn("[bold #E056FD]Total Paid[/]").RightAligned());

            for (int i = 0; i < logCount; i++) //Loops through every order log in the file and displays them
            {
                OrderLog log = logs[i];
                table.AddRow((i + 1).ToString(), log.Timestamp.ToString("dd MMM yyyy hh:mm tt"), $"[white]{Markup.Escape(log.CustomerName)}[/]", $"[grey70]{Markup.Escape(log.ProductSummary)}[/]", log.TotalUnits.ToString(), $"[bold #FFA07A]PHP {log.TotalAmount:N2}[/]");
            }
            AnsiConsole.Write(table);
        }

        //====================================================
        // SORTS THE LIST OF ITEMS BY PRICE ( AFFILIATE )
        //====================================================

        static void sortByPrice(Product[] list, int count) 
        {
            for (int i = 0; i < count - 1; i++)
                for (int j = 0; j < count - i - 1; j++)
                    if (list[j] != null && list[j + 1] != null && list[j].ProdPrice > list[j + 1].ProdPrice)
                    {
                        Product temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
        }

        //========================================
        // SORTS BY COMMISSION RATES ( AFFILIATE )
        //========================================
        static void sortByCommRate(Product[] list, int count) 
        {
            for (int i = 0; i < count - 1; i++)
                for (int j = 0; j < count - i - 1; j++)
                    if (list[j] != null && list[j + 1] != null && list[j].CommRate < list[j + 1].CommRate)
                    {
                        Product temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
        }

        static bool compareStrings(string a, string b) =>
            a != null && b != null && string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);


        // ===============================================================
        // DISPLAYS THE DATA OF ORDERED ITEMS VIA BAR GRAPH ( AFFILIATE )
        //================================================================
        static void displaySalesBarGraph(Product[] catalog, int catalogCount)
        {
            var chart = new BarChart().Width(60).Label("[bold #FF758C]Product Sales Volume (Units Sold)[/]").CenterLabel();
            bool anySold = false;
            Color[] palette = {
                new Color(255, 117, 140), new Color(255, 160, 122),
                new Color(224, 86, 253), new Color(255, 107, 129), new Color(190, 46, 221)
            };
            int colorIdx = 0;

            for (int i = 0; i < catalogCount; i++)
            {
                if (catalog[i] != null && catalog[i].TotalSalesUnits > 0)
                {
                    anySold = true;
                    chart.AddItem(catalog[i].ProdName, catalog[i].TotalSalesUnits, palette[colorIdx++ % palette.Length]);
                }
            }

            if (!anySold)
            {
                AnsiConsole.MarkupLine("[bold #FFA07A][[No sales recorded yet. Checkout items as Customer to populate the graph!]][/]");
                return;
            }
            AnsiConsole.Write(chart);
        }

        //===================================================
        //Displays the details about the total sold items etc.
        //===================================================
        static void displaySellerSalesReports(Product[] catalog, int catalogCount)
        {
            double dailyGross = 0;
            int dailyUnits = 0, distinctSold = 0;

            for (int i = 0; i < catalogCount; i++)
            {
                if (catalog[i] != null && catalog[i].TotalSalesUnits > 0)
                {
                    dailyUnits += catalog[i].TotalSalesUnits;
                    dailyGross += (catalog[i].TotalSalesUnits * catalog[i].ProdPrice);
                    distinctSold++;
                }
            }

            var panel = new Panel(
                $"[grey70]Report Date:[/] {DateTime.Now}\n" +
                $"[grey70]Active Catalog Items:[/] {catalogCount}\n" +
                $"[grey70]Total Lifetime Units Sold:[/] [bold white]{dailyUnits}[/]\n\n" +
                $"[bold #FFA07A]1. Realized Lifetime Sales :[/] [bold white]PHP {dailyGross:N2}[/]\n" +
                $"[bold #FF758C]2. Projected 30-Day Sales   :[/] [bold white]PHP {dailyGross * 30:N2}[/]\n" +
                $"[bold #E056FD]3. Projected Annual Sales   :[/] [bold white]PHP {dailyGross * 365:N2}[/]")
            {
                Header = new PanelHeader("[bold #FF758C] SELLER SALES PERFORMANCE REPORT [/]"),
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Grey37)
            };
            AnsiConsole.Write(panel);

            AnsiConsole.MarkupLine("\n[bold #FF758C]--- PRODUCTS THAT GENERATED REVENUE ---[/]");
            if (distinctSold == 0)
            {
                AnsiConsole.MarkupLine("[grey70][[No products have generated sales yet]][/]");
            }
            else
            {
                var table = new Table().Border(TableBorder.Simple).BorderColor(Color.Grey37);
                table.AddColumn("[bold #E056FD]Product Name[/]");
                table.AddColumn(new TableColumn("[bold #E056FD]Units Sold[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Unit Price[/]").RightAligned());
                table.AddColumn(new TableColumn("[bold #E056FD]Gross Sales[/]").RightAligned());

                for (int i = 0; i < catalogCount; i++)
                {
                    if (catalog[i] != null && catalog[i].TotalSalesUnits > 0)
                    {
                        table.AddRow($"[white]{Markup.Escape(catalog[i].ProdName)}[/]", $"{catalog[i].TotalSalesUnits} pcs", $"PHP {catalog[i].ProdPrice:N2}", $"[bold #FFA07A]PHP {catalog[i].TotalSalesUnits * catalog[i].ProdPrice:N2}[/]");
                    }
                }
                AnsiConsole.Write(table);
            }

            if (AnsiConsole.Confirm("\nExport sales report to text file?", false))
            {
                string rptFile = AnsiConsole.Ask<string>("Enter export filename (e.g., [bold #FFA07A]SellerReport.txt[/]):");
                using (StreamWriter sw = new StreamWriter(rptFile))
                {
                    sw.WriteLine("=======================================================");
                    sw.WriteLine("          SELLER SALES PERFORMANCE REPORT              ");
                    sw.WriteLine("=======================================================");
                    sw.WriteLine("Date & Time         : " + DateTime.Now);
                    sw.WriteLine("Total Units Sold    : " + dailyUnits);
                    sw.WriteLine("Daily Sales Total   : PHP " + dailyGross);
                    sw.WriteLine("Monthly Projection  : PHP " + (dailyGross * 30));
                    sw.WriteLine("Yearly Projection   : PHP " + (dailyGross * 365));
                    sw.WriteLine("-------------------------------------------------------");
                    sw.WriteLine("PRODUCTS THAT GENERATED SALES:");
                    int fileNum = 1;
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && catalog[i].TotalSalesUnits > 0)
                        {
                            sw.WriteLine($"{fileNum++}. {catalog[i].ProdName} ({catalog[i].Category}) - {catalog[i].TotalSalesUnits} pcs @ PHP {catalog[i].ProdPrice} = PHP {catalog[i].TotalSalesUnits * catalog[i].ProdPrice}");
                        }
                    }
                    sw.WriteLine("=======================================================");
                }
                AnsiConsole.MarkupLine($"[bold #FFA07A]-> Report exported successfully as [underline white]{Markup.Escape(rptFile)}[/][/]");
            }
        }

        //=============================================
        //List of fixed Items
        //=============================================
        static void SeedMasterInventory(Product[] catalog)
        {
            catalog[0] = new PhysProduct("JAMAY F25 Smiley Face Desktop Fan", "Tech", 799, 0.15, 4.8, true, "https://vt.tiktok.com/ZS9fTBw9sVpXu-t8jzZ/");
            catalog[1] = new PhysProduct("Wired noise-cancelling headphones", "Tech", 299, 0.08, 4.2, false, "https://vt.tiktok.com/ZS9fTBws3pJoo-tJyI2/");
            catalog[2] = new PhysProduct("High Speed Handheld Fan", "Tech", 1250, 0.12, 4.6, true, "https://vt.tiktok.com/ZS9fTAF9QkjMX-b2fIx/");
            catalog[3] = new DigitalProduct("CapCut Video Editing Presets", "Tech", 199, 0.35, 4.9, "drive.google.com/tech1");
            catalog[4] = new DigitalProduct("Mechanical Keyboard Soundpack", "Tech", 120, 0.25, 4.5, "drive.google.com/tech2");
            catalog[5] = new PhysProduct("Angel Eyeshadow Long-lasting Crease-Proof Liquid Eyeshadow", "Beauty", 450, 0.12, 4.7, true, "https://vt.tiktok.com/ZS9fTSLyXyNLP-Y7ESc/");
            catalog[6] = new PhysProduct("Sanibeaute Hypochlorous Acid Spray 30ml", "Beauty", 350, 0.20, 4.9, true, "https://vt.tiktok.com/ZS9fTD1RhjEEf-Feodn/");
            catalog[7] = new PhysProduct("AZTK Blush Water-Serum Liquid Blush", "Beauty", 220, 0.10, 4.3, false, "https://vt.tiktok.com/ZS9fTbDyQt9KD-ulmv7/");
            catalog[8] = new DigitalProduct("Skincare Routine Notion Tracker", "Beauty", 150, 0.30, 4.4, "gumroad.com/skincare-track");
            catalog[9] = new DigitalProduct("Daily Makeup Filter Preset Pack", "Beauty", 180, 0.40, 4.6, "gumroad.com/makeup-filter");
            catalog[10] = new PhysProduct("A5 PU Journal Notebook Vintage Lockz", "Education", 280, 0.10, 4.8, false, "https://vt.tiktok.com/ZS9fTD8Ds6RYb-P6Fe2/");
            catalog[11] = new PhysProduct("4Pcs Creative Bowknot 0.5mm Gel Pen Set", "Education", 99, 0.08, 4.5, true, "https://vt.tiktok.com/ZS9fTD2SYX7nG-WfgGF/");
            catalog[12] = new PhysProduct("A5 Morandi Color chipped Loose-leaf notebook", "Education", 399, 0.15, 4.7, true, "https://vt.tiktok.com/ZS9fTDkVEJBPo-PCZyz/");
            catalog[13] = new DigitalProduct("Affiliate Marketing Guidebook", "Education", 250, 0.40, 4.9, "notion.site/affiliate-guide");
            catalog[14] = new DigitalProduct("College Study & Review Flashcards", "Education", 180, 0.30, 4.3, "ankiweb.net/decks/college-study");
            catalog[15] = new PhysProduct("SWISS PROLI LeanQuick Apple Cider Vinegar gummies", "Fitness", 260, 0.15, 4.6, true, "https://vt.tiktok.com/ZS9fTAybRrLSD-VnYo1/");
            catalog[16] = new PhysProduct("ZUWE Vitamin C + Probiotics + Whitening Capsules", "Fitness", 185, 0.12, 4.4, false, "https://vt.tiktok.com/ZS9fTDmFdgF8E-4Vfe0/");
            catalog[17] = new PhysProduct("Fitted Tshirt Knitted Plain Unisex Stretchable Gym Attire", "Fitness", 550, 0.18, 4.8, true, "https://vt.tiktok.com/ZS9fTDqpmSHMu-YAb5L/");
            catalog[18] = new DigitalProduct("30-Day Home Workout Plan PDF", "Fitness", 199, 0.35, 4.7, "gumroad.com/fitness-30day");
            catalog[19] = new DigitalProduct("Calorie & Macro Tracking Spreadsheet", "Fitness", 149, 0.25, 4.5, "drive.google.com/macro-sheet");
            catalog[20] = new PhysProduct("90's Length Midi Flowy Skirt in Soft Cotton Rib", "Fashion", 160, 0.20, 4.6, true, "https://vt.tiktok.com/ZS9fTBws3pJoo-tJyI2/");
            catalog[21] = new PhysProduct("Plaid Peter Pan Blouse", "Fashion", 240, 0.15, 4.7, true, "https://vt.tiktok.com/ZS9fTSNWE1xGs-85sfa/");
            catalog[22] = new PhysProduct("High Waist Jeans Fashion Women's Mopping Denim Pants", "Fashion", 199, 0.10, 4.1, false, "https://vt.tiktok.com/ZS9fTbSQ1QYCm-v4aTw/");
            catalog[23] = new DigitalProduct("Capsule Wardrobe Styling Lookbook", "Fashion", 220, 0.30, 4.8, "drive.google.com/lookbook-pdf");
            catalog[24] = new DigitalProduct("OOTD Lightroom Mobile Presets", "Fashion", 175, 0.40, 4.9, "gumroad.com/ootd-presets");
        }

        // =====================================================================
        // MAIN EXECUTION ENTRY POINT
        // =====================================================================
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Product[] catalog = new Product[35];
            int catalogCount = 25;
            const string globalLogFile = "GlobalOrderLogs.txt";
            OrderLog[] globalLogs = new OrderLog[100];
            int globalLogCount = 0;

            // ==========================
            // LIMITS TO ACCOUNTS, App Feedbacks, Product Reviews
            //===========================

            CustomerAccount[] accounts = new CustomerAccount[50];
            int accountnums = 0;

            AppFeedback[] feedbacks = new AppFeedback[100]; 
            int feedbackCount = 0;

            ProductReview[] productReviews = new ProductReview[200];
            int productReviewCount = 0;

            if (!DataPersistence.LoadCatalog(catalog, ref catalogCount))
            {
                SeedMasterInventory(catalog);
                catalogCount = 25;
                DataPersistence.SaveCatalog(catalog, catalogCount);
            }

            DataPersistence.LoadOrderLogs(globalLogFile, globalLogs, ref globalLogCount);
            DataPersistence.LoadProductSalesData(catalog, catalogCount);
            DataPersistence.LoadCustomerAccounts(accounts, ref accountnums);
            DataPersistence.LoadAffiliateVideos(accounts, accountnums, catalog, catalogCount);
            DataPersistence.LoadAppFeedback(feedbacks, ref feedbackCount);
            DataPersistence.LoadProductReviews(productReviews, ref productReviewCount);

            bool appRunning = true;

            // ============================================================
            // MAIN MENU ( ACTIVE UNTIL USER PROMPTS TO EXIT APPLICATION )
            // ============================================================

            while (appRunning)
            {
                AnsiConsole.Clear();

                var mainHeader = new Panel(
                    new Markup("[bold #FF758C]► BUYNABAI[/]  [grey50]|[/]  [bold #FFA07A]TikTok Affiliate Program Role-based Simulator[/]\n[grey70]Select an identity role to access system modules[/]"))
                {
                    Header = new PanelHeader("[bold #E056FD] SYSTEM ACCESS GATEWAY [/]", Justify.Left),
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Grey37),
                    Padding = new Padding(2, 0, 2, 0)
                };

                AnsiConsole.Write(mainHeader);
                Console.WriteLine();

                var roleChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .WrapAround(true)
                        .HighlightStyle(HighlightAccent)
                        .PageSize(5)
                        .AddChoices(new[] {
                            "1. Admin (Program Developer)",
                            "2. Product Seller / Merchant",
                            "3. Customer Account Portal",
                            "4. Exit Application"
                        }));

                if (roleChoice.StartsWith("1")) // USER CHOOSES TO LOG IN AS ADMIN ( SET ACCOUNT INFO BY DEVELOPER )
                {
                    RunAdminDashboard(catalog, catalogCount, globalLogs, globalLogCount, accounts, accountnums, feedbacks, feedbackCount);
                }
                else if (roleChoice.StartsWith("2")) // USER CHOOSES TO LOG IN AS SELLER ( NO PASSWORD REQUIRED ) 
                {
                    RunSellerDashboard(catalog, ref catalogCount);
                }
                else if (roleChoice.StartsWith("3")) // USER CHOOSES TO LOG IN AS CUSTOMER / AFFILIATE
                {
                    RunCustomerDashboard(catalog, catalogCount, accounts, ref accountnums, globalLogs, ref globalLogCount, globalLogFile, feedbacks, ref feedbackCount, productReviews, ref productReviewCount);
                }
                else
                {
                    AnsiConsole.MarkupLine("[bold #FF758C]Thank you for using BuyNaBai![/]");
                    appRunning = false;
                }
            }
        }
    }
}