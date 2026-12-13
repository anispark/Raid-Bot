using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Data;
using System.Net.Http.Headers;
using System.Linq;
using System.Globalization;

namespace multitool
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
          
            Console.SetWindowSize(121, 29);
            Console.SetBufferSize(121, 9001);
            Console.SetCursorPosition(0, 0);

            while (true)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Title = "Raid Bot: Made by @an1spark";
                Banner();
                Menu();
                ConsoleKeyInfo input = Console.ReadKey();
                char option = input.KeyChar;
                
                switch (option)
                {
                    case '1':
                        await webhookMessage();
                        break;

                    case '2':
                        await webhookSpam();
                        break;

                    case '3':
                        await DiscordBotMessage();
                        break;

                    case '4':
                        await DiscordBotSpam();
                        break;

                    case '5':
                        await SendNtfy();
                        break;


                    case '6':
                        await NtfySpam();
                        break;



                    case '7':
                        Goodbye();
                        await Task.Delay(1500);
                        return;


                    case 'c':

                        secret();
                        break;

                    

                    

                    

                  






                }


            }

        }
        static void Banner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                    ________  ________  ___  ________          ________  ________  _________    ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("                   |\\   __  \\|\\   __  \\|\\  \\|\\   ___ \\        |\\   __  \\|\\   __  \\|\\___   ___\\ ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("                   \\ \\  \\|\\  \\ \\  \\|\\  \\ \\  \\ \\  \\_|\\ \\       \\ \\  \\|\\ /\\ \\  \\|\\  \\|___ \\  \\_|   ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("                    \\ \\   _  _\\ \\   __  \\ \\  \\ \\  \\ \\\\ \\       \\ \\   __  \\ \\  \\\\\\  \\   \\ \\  \\  ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("                     \\ \\  \\\\  \\\\ \\  \\ \\  \\ \\  \\ \\  \\_\\\\ \\       \\ \\  \\|\\  \\ \\  \\\\\\  \\   \\ \\  \\  ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("                      \\ \\__\\\\ _\\\\ \\__\\ \\__\\ \\__\\ \\_______\\       \\ \\_______\\ \\_______\\   \\ \\__\\");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("                       \\|__|\\|__|\\|__|\\|__|\\|__|\\|_______|        \\|_______|\\|_______|    \\|__|");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("                                                                                 -Made By @an1spark");

        }
        static void Menu()
        {
            Console.WriteLine("\n-----------------------------------------------------> Discord <--------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(" \n-------------------------------------------> 1.) Send A Webhook Message <-----------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("-------------------------------------------> 2.) Spam A Webhook Message <-----------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("-------------------------------------------> 3.) Send A Bot Message <---------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("-------------------------------------------> 4.) Spam A Bot Message <---------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" \n----------------------------------------------------> ntfy.sh <---------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n-------------------------------------------> 5.) Send A POST message <--------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("-------------------------------------------> 6.) Spam A POST message <--------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n---------------------------------------------------> Miscellaneous <----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n----------------------------------------------------> 7.) Exit <--------------------------------------------------------");


        }
      
       

        static void Goodbye()
        {
            Console.Clear();
            Banner();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n------------------------------------------------------->Goodbye<--------------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("------------------------------------------------->Closing in 5 Seconds<-------------------------------------------------");

            Console.ResetColor();

        }
        
        static async Task webhookMessage()
        {

            Console.Clear();
            Banner();


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("                                           You Are Currently In Messaging Mode!");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Webhook URL: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string webhook = Console.ReadLine();


            if (!Uri.TryCreate(webhook, UriKind.Absolute, out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                Console.Clear();
                Banner();

                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n->Error!");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("->Invalid webhook URL :( ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("->Press Any Key To Return To The Menu!");
                Console.ReadKey();

                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();

            string json = $"{{\"content\":\"{message}\"}}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpContent content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );

                    HttpResponseMessage response =
                        await client.PostAsync(webhook, content);


                    if (!response.IsSuccessStatusCode)
                    {
                        Console.Clear();
                        Banner();

                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nError sending webhook! :( ");
                        Console.WriteLine(
                            $"HTTP Error: {(int)response.StatusCode} {response.StatusCode}"
                        );

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Press Any Key To Return To Main Menu");
                        Console.ReadKey();

                        return;
                    }
                }


                Console.Clear();
                Banner();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n->Message sent successfully!");
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("->Press Any Key To Return To The Main Menu");

                Console.ReadKey();
            }
            catch (Exception ex)
            {

                Console.Clear();
                Banner();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError sending webhook!");
                Console.WriteLine(ex.Message);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPress Any Key To Return To Main Menu");
                Console.ReadKey();
                Console.Clear();

                return;
            }
        }


        static async Task webhookSpam()
        {
            Console.Clear();
            Banner();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("                                             You Are Currently In Spammer Mode");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                               Press Q to exit spammer mode");
            Console.WriteLine("\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Webhook URL: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string webhook = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Number of messages: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            if (!int.TryParse(Console.ReadLine(), out int count) ||
                count < 1 || count > 1000)
            {
                Console.Clear();
                Banner();
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("\n->Invalid amount!");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("->Press Any Key To Return To Main Menu");
                Console.ReadKey();
                return;
            }

            string json = $"{{\"content\":\"{message}\"}}";
            Console.Clear();
            Banner();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("                                             You Are Currently In Spammer Mode");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                               Press Q to exit spammer mode");
            Console.WriteLine("\n");

            using (HttpClient client = new HttpClient())
            {
                for (int i = 0; i < count; i++)
                {

                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;

                        if (key == ConsoleKey.Q)
                        {
                            
                            break;
                        }
                    }

                    HttpContent content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );

                    try
                    {
                        await client.PostAsync(webhook, content);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Sent {i + 1}/{count}");
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\nError: {ex.Message}");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Press Any Key To Return To The Menu............");
                        Console.ReadKey();
                        break;
                    }
                }
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n->Messages Sent Successfully!");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("->Press Any Key To Return To Main Menu");
            Console.ReadKey();
            Console.Clear();
        }

        static async Task SendNtfy()
        {
            Console.Clear();
            Banner();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("                                           You Are Currently In Messaging Mode!");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("ntfy.sh Topic URL: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string url = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();
            //PLEASEE ignore my unoptimized bullshit

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PostAsync(
                        url,
                        new StringContent(message, Encoding.UTF8, "text/plain")
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        Console.Clear();
                        Banner();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("                                           You Are Currently In Messaging Mode!");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("\nMessage sent successfully!");
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("Press Any Key To Return To Main Menu :3");
                    }
                    else
                    {
                        Console.Clear();
                        Banner();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("                                           You Are Currently In Messaging Mode!");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n->Error: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.Clear();
                    Banner();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("                                           You Are Currently In Messaging Mode!");
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine($"\n->Error:\n{ex.Message}");
                }
            }

            Console.ReadKey();
        }
        static async Task NtfySpam()
        {
            Console.Clear();
            Banner();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("                                             You Are Currently In Spammer Mode");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                               Press Q to exit spammer mode");
            Console.WriteLine("\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("ntfy.sh Topic URL: ");

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string url = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Number of messages: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            if (!int.TryParse(Console.ReadLine(), out int count) ||
                count < 1 || count > 1000)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Invalid amount!");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Banner();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("                                             You Are Currently In Spammer Mode");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                               Press Q to exit spammer mode");
            Console.WriteLine("\n");

            using (HttpClient client = new HttpClient())
            {
                for (int i = 0; i < count; i++)
                {
                    if (Console.KeyAvailable &&
                        Console.ReadKey(true).Key == ConsoleKey.Q)
                        break;

                    try
                    {
                        using (var content = new StringContent(
                            message, Encoding.UTF8, "text/plain"))
                        using (var response = await client.PostAsync(url, content))
                        {
                            if (!response.IsSuccessStatusCode)
                            {

                                Console.WriteLine($"Error: {response.StatusCode}");
                                break;
                            }
                        }

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Sent {i + 1}/{count}");
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine($"Error: {ex.Message}");
                        break;
                    }
                }
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nFinished!");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Press Any Key To Return To Main Menu");
            Console.ReadKey();

            Console.Clear();
            Banner();
        }


        static async Task DiscordBotMessage()
        {
            Console.Clear();
            Banner();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("                                           You Are Currently In Messaging Mode!");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nBot Token: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string token = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Channel ID: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string channelId = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();

            string escapedMessage = message
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");

            string json = "{\"content\":\"" + escapedMessage + "\"}";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bot", token);

                    using (HttpContent content = new StringContent(
                        json, Encoding.UTF8, "application/json"))
                    {
                        HttpResponseMessage response = await client.PostAsync(
                            $"https://discord.com/api/v10/channels/{channelId}/messages",
                            content
                        );

                        Console.Clear();
                        Banner();

                        if (response.IsSuccessStatusCode)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("\nMessage sent successfully!");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nError sending message!");
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine($"HTTP: {(int)response.StatusCode}");
                            Console.WriteLine(await response.Content.ReadAsStringAsync());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nError: " + ex.Message);
            }

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Press Any Key To Return To Main Menu");
            Console.ReadKey();
        }


        static async Task DiscordBotSpam()
        {
            Console.Clear();
            Banner();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("                                             You Are Currently In Spammer Mode");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                               Press Q to stop Spamming mode");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("\nBot Token: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string token = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Channel ID: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string channelId = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Message: ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string message = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Number of messages (1-1000): ");
            Console.ForegroundColor = ConsoleColor.DarkCyan;

            if (!int.TryParse(Console.ReadLine(), out int count) ||
                count < 1 || count > 1000)
            {
                Console.Clear();
                Banner();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("                                             You Are Currently In Spammer Mode");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("                                               Press Q to stop Spamming mode");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n->Invalid amount! (Must be a number less than 1000).");
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("->Press Any Key To Return To The Main Menu!");
                Console.ReadKey();
                return;
            }

            string escapedMessage = message
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");

            string json = "{\"content\":\"" + escapedMessage + "\"}";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bot", token);

                for (int i = 0; i < count; i++)
                {
                    if (Console.KeyAvailable &&
                        Console.ReadKey(true).Key == ConsoleKey.Q)
                        break;

                    try
                    {
                        using (HttpContent content = new StringContent(
                            json, Encoding.UTF8, "application/json"))
                        using (HttpResponseMessage response = await client.PostAsync(
                            $"https://discord.com/api/v10/channels/{channelId}/messages",
                            content))
                        {
                            if (response.IsSuccessStatusCode)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"Sent {i + 1}/{count}");
                            }
                            else if ((int)response.StatusCode == 429)
                            {

                                double waitSeconds = 5;

                                if (response.Headers.TryGetValues("Retry-After", out var values))
                                {
                                    double.TryParse(
                                        values.FirstOrDefault(),
                                        System.Globalization.NumberStyles.Any,
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        out waitSeconds
                                    );
                                }

                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"Rate limited! Waiting {waitSeconds} seconds...");

                                await Task.Delay(TimeSpan.FromSeconds(waitSeconds));

                                i--;
                                continue;
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"Error: {(int)response.StatusCode}");
                                Console.WriteLine(await response.Content.ReadAsStringAsync());
                                break;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error: {ex.Message}");
                        break;
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n->Finished!");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("->Press Any Key To Return To Main Menu");
            Console.ReadKey();
        }




        static void secret()
        {
            Console.Clear();
            Banner();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n                                    ouuuuuuuuu shi you found my secret message :p ");
            Console.WriteLine("                               dm me on instagram with a screenshot of this page XD");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("                                                @femboyslovekhalid");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                                     Press Any Key To Return Back To Main Menu");
            Console.ReadKey();
        }
    }


}

