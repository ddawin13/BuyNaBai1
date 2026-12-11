using Spectre.Console;
using System;

namespace BuyNaBai
{
    public partial class Program
    {
        static void RunAdminDashboard(Product[] catalog, int catalogCount, OrderLog[] globalLogs, int globalLogCount, CustomerAccount[] accounts, int accountnums, AppFeedback[] feedbacks, int feedbackCount)
        {
            AnsiConsole.Clear();
            RenderHeader("ADMIN SECURITY GATEWAY", "Restricted Area: Developer / System Administrator Authentication Required", "#E056FD");

            const string AdminUser = "DDAWIN";
            const string AdminPass = "dawindaadmin13"; //Set Admin info 

            string enteredUser = AnsiConsole.Ask<string>("Enter Admin Username:"); //Asks for input
            string enteredPass = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter Admin Password:")
                    .PromptStyle("white")
                    .Secret('*')); //Asks for password input that is masked behind an asterisk to hide

            if (enteredUser != AdminUser || enteredPass != AdminPass) //Checks if the entered password and username matches the set User and password (const)
            {
                AnsiConsole.MarkupLine("\n[bold #FF758C][[ACCESS DENIED]] Invalid administrative credentials.[/]");
                AnsiConsole.MarkupLine("[grey]Press any key to return to Main Menu...[/]");
                Console.ReadKey(true);
                return;
            }

            AnsiConsole.MarkupLine("\n[bold #FFA07A][[AUTHENTICATED]] Access granted to Admin Dashboard.[/]");
            AnsiConsole.MarkupLine("[grey]Press any key to continue...[/]");
            Console.ReadKey(true);

            bool running = true; //Variable for looping that is always active until the user inputs 5 as the action
            while (running)
            {
                AnsiConsole.Clear();
                RenderHeader("ADMIN DASHBOARD", "Manage system health, product master catalog, global order logs, and user feedback", "#E056FD");

                var option = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .WrapAround(true)
                        .HighlightStyle(HighlightAccent)
                        .PageSize(6)
                        .AddChoices(new[] {
                            "1. View Master Product Catalog (All Categories)",
                            "2. System Health & Storage Statistics",
                            "3. View Global Order Audit Logs (All Customer Transactions)",
                            "4. View App Feedbacks & Average Rating",
                            "5. Return to Main Menu"
                        }));

                if (option.StartsWith("1")) //Allows admin to view all existing products across all categories/niches
                {
                    AnsiConsole.MarkupLine($"\n[bold #FF758C]Master Catalog ({catalogCount} items)[/]");
                    displayProductList(catalog, catalogCount);
                }
                else if (option.StartsWith("2")) //Shows the a simplified list of information regarding all data
                {
                    int activeAffiliates = 0;
                    for (int i = 0; i < accountnums; i++)
                    {
                        if (accounts[i] != null && accounts[i].IsAffiliate) activeAffiliates++;
                    }

                    var statsPanel = new Panel(
                        $"[grey70]Database Mode         :[/] [white]In-Memory Fixed Array + Persistent Storage[/]\n" +
                        $"[grey70]Array Capacity        :[/] [white]{catalog.Length}[/]\n" +
                        $"[grey70]Active Products       :[/] [white]{catalogCount}[/]\n" +
                        $"[grey70]Lifetime Orders Log   :[/] [bold #FFA07A]{globalLogCount}[/]\n" +
                        $"[grey70]Registered Customers  :[/] [white]{accountnums}[/]\n" +
                        $"[grey70]Approved Affiliates   :[/] [bold #FFA07A]{activeAffiliates}[/]\n" +
                        $"[grey70]App Feedback Entries  :[/] [white]{feedbackCount}[/]")
                    {
                        Header = new PanelHeader("[bold #E056FD] SYSTEM DIAGNOSTIC TELEMETRY [/]"),
                        Border = BoxBorder.Rounded,
                        BorderStyle = new Style(Color.Grey37)
                    };
                    AnsiConsole.Write(statsPanel);
                }
                else if (option.StartsWith("3")) //Shows the list of global audit logs including past transactions
                {
                    displayGlobalOrderLogs(globalLogs, globalLogCount);
                }
                else if (option.StartsWith("4")) //Displays the list of feedbacks regarding the app, 
                {
                    displayAppFeedbacks(feedbacks, feedbackCount);
                }
                else
                {
                    running = false; //The User gets out of admin mode
                    break;
                }

                AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");
                Console.ReadKey(true);
            }
        }
    }
}