using Spectre.Console;
using System;
using System.IO;

namespace BuyNaBai
{
    public partial class Program
    {
        public class CartItem
        {
            private Product product;
            private int estSalesUnits;
            private CustomerAccount? affiliateSeller;
            private AffiliateVideo? sourceVideo;
            private string videoFormat;

            public CartItem(Product product, int estSalesUnits, CustomerAccount? affiliateSeller = null, AffiliateVideo? sourceVideo = null, string videoFormat = "Video")
            {
                this.product = product;
                this.estSalesUnits = estSalesUnits;
                this.affiliateSeller = affiliateSeller;
                this.sourceVideo = sourceVideo;
                this.videoFormat = videoFormat;
            }

            public Product Product => product;
            public int EstSalesUnits => estSalesUnits;
            public CustomerAccount? AffiliateSeller => affiliateSeller;
            public AffiliateVideo? SourceVideo => sourceVideo;
            public string VideoFormat => videoFormat;

            public double calcSubTotal() => product.ProdPrice * estSalesUnits;
            public double calcEarnings() => product.commCalculate() * estSalesUnits;
        }

        public class Cart
        {
            private string status;
            private CartItem[] items;
            private int itemCount;

            public Cart()
            {
                this.status = "Active";
                this.items = new CartItem[20];
                this.itemCount = 0;
            }

            public string Status => status;
            public int ItemCount => itemCount;
            public CartItem[] Items => items;

            public void addItem(CartItem item) //Adds an item and checks if the total amount of items in the array exceeds the maximum of 20
            {
                if (itemCount < items.Length)
                {
                    items[itemCount++] = item;
                }
                else
                {
                    AnsiConsole.MarkupLine("[bold #FF758C][[Notice]] Cart is full![/]");
                }
            }

            public bool removeItem(int index) //Removes an item and shifts the list of items to the left
            {
                if (index < 0 || index >= itemCount) return false;

                for (int i = index; i < itemCount - 1; i++)
                {
                    items[i] = items[i + 1];
                }

                items[--itemCount] = null;
                return true;
            }

            public void clearCart() //Clears all the items inside the cart
            {
                for (int i = 0; i < itemCount; i++) items[i] = null; //Loops through every single item inside the cart and removes them using null
                itemCount = 0;
            }

            public double calcTotalRevenue()
            {
                double total = 0;
                for (int i = 0; i < itemCount; i++) total += items[i].calcSubTotal();
                return total;
            }

            public double calcEstCommission()
            {
                double totalComm = 0;
                for (int i = 0; i < itemCount; i++) totalComm += items[i].calcEarnings();
                return totalComm;
            }

            public void displayCustomerCart() //A method for displaying cart items
            {
                if (itemCount == 0) //Empty Cart
                {
                    AnsiConsole.MarkupLine("[bold #FFA07A]Your shopping cart is currently empty.[/]");
                    return;
                }

                var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37); //Format for displaying the list of items
                table.Title("[bold #FF758C]CUSTOMER SHOPPING CART SUMMARY[/]");
                table.Caption($"[grey70]Cart Status: {status} | Line Items: {itemCount}[/]");

                table.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                table.AddColumn(new TableColumn("[bold #E056FD]Category[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Unit Price[/]").RightAligned());
                table.AddColumn(new TableColumn("[bold #E056FD]Qty[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Subtotal[/]").RightAligned());

                for (int i = 0; i < itemCount; i++) //loops through every item inside the cart and prints the information of the item in index i
                {
                    CartItem item = items[i];
                    string displayTitle = item.AffiliateSeller != null
                        ? $"{Markup.Escape(item.Product.ProdName)} [grey70](via @{Markup.Escape(item.AffiliateSeller.Username)})[/]"
                        : Markup.Escape(item.Product.ProdName);

                    table.AddRow(
                        (i + 1).ToString(),
                        $"[white]{displayTitle}[/]",
                        $"[grey70]{item.Product.Category}[/]",
                        $"PHP {item.Product.ProdPrice:N2}",
                        item.EstSalesUnits.ToString(),
                        $"[bold #FFA07A]PHP {item.calcSubTotal():N2}[/]"
                    );
                }

                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine($"[bold #FF758C]TOTAL AMOUNT PAYABLE: [/][bold white]PHP {calcTotalRevenue():N2}[/]\n");
            }

            public void displayCart() //Works much like displayCustomerCart, however this method is intended for the affiliates
            {
                if (itemCount == 0)
                {
                    AnsiConsole.MarkupLine("[bold #FFA07A]Your interest cart is currently empty.[/]");
                    return;
                }

                var table = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                table.Title("[bold #FF758C]AFFILIATE CREATOR INTEREST CART (STAGED VIDEOS)[/]");
                table.Caption($"[grey70]Cart Status: {status} | Staged Videos: {itemCount}[/]");

                table.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                table.AddColumn(new TableColumn("[bold #E056FD]Format[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Price[/]").RightAligned());
                table.AddColumn(new TableColumn("[bold #E056FD]Comm %[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Stock Units[/]").Centered());
                table.AddColumn(new TableColumn("[bold #E056FD]Gross Projected[/]").RightAligned());
                table.AddColumn(new TableColumn("[bold #E056FD]Est. Commission[/]").RightAligned());

                for (int i = 0; i < itemCount; i++)
                {
                    CartItem item = items[i];
                    table.AddRow(
                        (i + 1).ToString(),
                        $"[white]{Markup.Escape(item.Product.ProdName)}[/]",
                        $"[grey70]{item.VideoFormat}[/]",
                        $"PHP {item.Product.ProdPrice:N2}",
                        $"{item.Product.CommRate * 100}%",
                        item.EstSalesUnits.ToString(),
                        $"PHP {item.calcSubTotal():N2}",
                        $"[bold #FFA07A]PHP {item.calcEarnings():N2}[/]"
                    );
                }

                AnsiConsole.Write(table);

                var panel = new Panel(
                    $"[grey70]Gross Projected Value:[/] [bold white]PHP {calcTotalRevenue():N2}[/]\n" +
                    $"[grey70]Total Potential Commission:[/] [bold #FFA07A]PHP {calcEstCommission():N2}[/]")
                {
                    Border = BoxBorder.Rounded,
                    BorderStyle = new Style(Color.Grey37),
                    Header = new PanelHeader("[bold #FF758C] FINANCIAL PROJECTIONS [/]")
                };
                AnsiConsole.Write(panel);
            }


            //===============================================
            //  GENERATING RECEIPTS/EXPORTING ( AFFILIATE )
            //===============================================


            public void exportCartToFile(string filename, CustomerAccount currentUser, CustomerAccount[] accounts, int accountnums) 
            {
                if (itemCount == 0)
                {
                    AnsiConsole.MarkupLine("[bold #FFA07A][[Warning]] Cannot export an empty cart.[/]");
                    return;
                }

                var previewTable = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                previewTable.Title("[bold #FF758C]EXPORTED & PUBLISHED AFFILIATE ORDERS[/]");
                previewTable.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
                previewTable.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                previewTable.AddColumn(new TableColumn("[bold #E056FD]Format[/]").Centered());
                previewTable.AddColumn(new TableColumn("[bold #E056FD]Stock[/]").Centered());
                previewTable.AddColumn(new TableColumn("[bold #E056FD]Est. Comm[/]").RightAligned());
                previewTable.AddColumn(new TableColumn("[bold #E056FD]Product Link[/]"));

                using (StreamWriter writer = new StreamWriter(filename))
                {
                    writer.WriteLine("==================================================================================================================================");
                    writer.WriteLine("                                   BUYNABAI CREATOR INTEREST CART & PUBLISHED VIDEOS                                              ");
                    writer.WriteLine("==================================================================================================================================");
                    writer.WriteLine("Generated on : " + DateTime.Now);
                    writer.WriteLine("Creator      : @" + currentUser.Username);
                    writer.WriteLine("Cart Status  : PUBLISHED TO SHOWCASE");
                    writer.WriteLine("Total Items  : " + itemCount);
                    writer.WriteLine("----------------------------------------------------------------------------------------------------------------------------------");
                    writer.WriteLine("| {0,-2} | {1,-30} | {2,-8} | {3,10} | {4,6} | {5,5} | {6,12} | {7,-28} |", "ID", "Product Name", "Format", "Price(PHP)", "Comm %", "Stock", "Est.Comm(PHP)", "Product Link");
                    writer.WriteLine("----------------------------------------------------------------------------------------------------------------------------------");

                    for (int i = 0; i < itemCount; i++)
                    {
                        CartItem item = items[i];
                        string name = item.Product.ProdName.Length > 30 ? item.Product.ProdName.Substring(0, 27) + "..." : item.Product.ProdName;
                        writer.WriteLine("| {0,-2} | {1,-30} | {2,-8} | {3,10} | {4,5}% | {5,5} | {6,12} | {7,-28} |",
                            (i + 1), name, item.VideoFormat, item.Product.ProdPrice, item.Product.CommRate * 100, item.EstSalesUnits, item.calcEarnings(), item.Product.ProductLink);

                        previewTable.AddRow(
                            (i + 1).ToString(),
                            $"[white]{Markup.Escape(item.Product.ProdName)}[/]",
                            $"[grey70]{item.VideoFormat}[/]",
                            $"{item.EstSalesUnits} pcs",
                            $"[bold #FFA07A]PHP {item.calcEarnings():N2}[/]",
                            $"[underline #E056FD]{Markup.Escape(item.Product.ProductLink)}[/]"
                        );

                        if (currentUser.IsAffiliate)
                        {
                            currentUser.AffiliateProfile.AddOrUpdateVideo(item.Product, item.VideoFormat, item.EstSalesUnits);
                        }
                    }

                    writer.WriteLine("----------------------------------------------------------------------------------------------------------------------------------");
                    writer.WriteLine("Gross Projected Revenue : PHP " + calcTotalRevenue());
                    writer.WriteLine("Total Commission Est.   : PHP " + calcEstCommission());
                    writer.WriteLine("==================================================================================================================================");
                }

                if (!currentUser.IsGuest && currentUser.IsAffiliate)
                {
                    DataPersistence.SaveAffiliateVideos(accounts, accountnums); //Adds the video to the affiliate's list of videos
                }

                AnsiConsole.Write(previewTable);
                clearCart();
                AnsiConsole.MarkupLine($"[bold #FFA07A]-> Exported summary to [underline white]{Markup.Escape(filename)}[/] and published all items to your Affiliate Video Showcase![/]");
            }

            public void saveActiveCartToFile(string customerName)
            {
                string cartFile = $"CartState_{customerName}.txt";
                if (itemCount == 0)
                {
                    if (File.Exists(cartFile)) File.Delete(cartFile);
                    return;
                }

                using (StreamWriter writer = new StreamWriter(cartFile, false))
                {
                    for (int i = 0; i < itemCount; i++)
                    {
                        writer.WriteLine($"{items[i].Product.ProdName}|{items[i].EstSalesUnits}");
                    }
                }
            }

            //===================================================
            //  METHOD FOR GENERATING RECEIPTS ( CUSTOMER/GUEST ) 
            //===================================================

            public void generateReceipt(string customerName, string filename, OrderLog[] logs, ref int logCount, string globalLogFile, Product[] catalog, int catalogCount, CustomerAccount[] accounts, int accountnums)
            {
                
                if (itemCount == 0)
                {
                    AnsiConsole.MarkupLine("[bold #FFA07A][[Warning]] No items to checkout.[/]");
                    return;
                }

                var checkoutTable = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey37);
                checkoutTable.Title("[bold #FF758C]CHECKOUT ORDER SUMMARY & PRODUCT LINKS[/]");
                checkoutTable.AddColumn(new TableColumn("[bold #E056FD]ID[/]").Centered());
                checkoutTable.AddColumn(new TableColumn("[bold #E056FD]Product Name[/]"));
                checkoutTable.AddColumn(new TableColumn("[bold #E056FD]Qty[/]").Centered());
                checkoutTable.AddColumn(new TableColumn("[bold #E056FD]Subtotal[/]").RightAligned());
                checkoutTable.AddColumn(new TableColumn("[bold #E056FD]Product Link[/]"));

                string summary = "";
                int totalUnits = 0;
                bool affiliateUpdated = false;

                for (int i = 0; i < itemCount; i++)
                {
                    CartItem item = items[i];

                    item.Product.recordSale(item.EstSalesUnits); //Records a product sale for bar graph purposes
                    totalUnits += item.EstSalesUnits; 

                    string tag = item.AffiliateSeller != null ? $" [via @{item.AffiliateSeller.Username}]" : ""; //What the admin sees in the global log
                    summary += $"{item.Product.ProdName}{tag} (x{item.EstSalesUnits})";
                    if (i < itemCount - 1) summary += ", ";

                    string displayTitle = item.AffiliateSeller != null
                        ? $"{Markup.Escape(item.Product.ProdName)} [grey70](via @{Markup.Escape(item.AffiliateSeller.Username)})[/]"
                        : Markup.Escape(item.Product.ProdName);

                    checkoutTable.AddRow( //display layout for customer's receipt
                        (i + 1).ToString(),
                        $"[white]{displayTitle}[/]",
                        $"{item.EstSalesUnits} pcs",
                        $"[bold #FFA07A]PHP {item.calcSubTotal():N2}[/]",
                        $"[underline #E056FD]{Markup.Escape(item.Product.ProductLink)}[/]"
                    );

                    if (item.AffiliateSeller != null && item.AffiliateSeller.IsAffiliate)
                    {
                        double commEarned = item.calcEarnings(); //calculates the commission earnings
                        item.AffiliateSeller.AffiliateProfile.AddCommission(commEarned);

                        if (item.SourceVideo != null) //deducts from the stock
                        {
                            item.SourceVideo.DeductStock(item.EstSalesUnits);
                            item.AffiliateSeller.AffiliateProfile.CleanOutOfStockVideos();
                        }
                        affiliateUpdated = true;
                    }
                }

                DateTime transactionTime = DateTime.Now;
                double orderRevenue = calcTotalRevenue();

                if (logCount < logs.Length)
                {
                    logs[logCount++] = new OrderLog(customerName, transactionTime, summary, totalUnits, orderRevenue);
                }

                using (StreamWriter logWriter = new StreamWriter(globalLogFile, true))
                {
                    logWriter.WriteLine($"{customerName}|{transactionTime:yyyy-MM-dd HH:mm:ss}|{summary}|{totalUnits}|{orderRevenue}");
                }

                DataPersistence.SaveProductSalesData(catalog, catalogCount); //Saving sales data for bar graph purposes

                if (affiliateUpdated)
                {
                    DataPersistence.SaveCustomerAccs(accounts, accountnums); //Rewrites the file and applies changes such as new total earnings
                    DataPersistence.SaveAffiliateVideos(accounts, accountnums); //Updates videos (affiliate)
                }

                using (StreamWriter writer = new StreamWriter(filename, true))
                    //THIS IS WHAT IS SEEN INSIDE THE .TXT FILE
                {
                    writer.WriteLine();
                    writer.WriteLine();
                    writer.WriteLine("=======================================================");
                    writer.WriteLine("                 OFFICIAL SALES RECEIPT                ");
                    writer.WriteLine("                     BUYNABAI SHOP                     ");
                    writer.WriteLine("=======================================================");
                    writer.WriteLine("Transaction Date : " + transactionTime.ToString("dd MMM yyyy hh:mm:ss tt"));
                    writer.WriteLine("Customer Name    : " + customerName);
                    writer.WriteLine("-------------------------------------------------------");

                    for (int i = 0; i < itemCount; i++)
                    {
                        CartItem item = items[i];
                        writer.WriteLine((i + 1) + ". " + item.Product.ProdName);
                        if (item.AffiliateSeller != null)
                            writer.WriteLine($"   Affiliate Creator: @{item.AffiliateSeller.Username}"); //THE NAME OF WHICH AFFILIATE THE PRODUCT WAS ORDERED FROM
                        writer.WriteLine("   " + item.EstSalesUnits + " pcs @ PHP " + item.Product.ProdPrice + " = PHP " + item.calcSubTotal());
                        writer.WriteLine("   Link: " + item.Product.ProductLink);
                    }

                    writer.WriteLine("-------------------------------------------------------");
                    writer.WriteLine("TOTAL AMOUNT PAID: PHP " + orderRevenue);
                    writer.WriteLine("Payment Method   : Cash On Delivery / E-Wallet");
                    writer.WriteLine("Status           : COMPLETED");
                    writer.WriteLine("=======================================================");
                    writer.WriteLine("           Thank you for shopping with BuyNaBai!       ");
                }

                AnsiConsole.Write(checkoutTable);
                AnsiConsole.MarkupLine($"[bold #FF758C]TOTAL AMOUNT PAID: [/][bold white]PHP {orderRevenue:N2}[/]");
                AnsiConsole.MarkupLine($"\n[bold #FFA07A][[RECEIPT RECORDED]][/] Official receipt appended to: [underline white]{Markup.Escape(filename)}[/]");
                clearCart();
                saveActiveCartToFile(customerName);
            }
        }
    }
}