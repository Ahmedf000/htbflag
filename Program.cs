using System;
using System.Threading.Tasks;
using System.Net.Http;
using Assessment;

class Program
{
    static readonly HttpClient client = new HttpClient()
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    static async Task Main()
    {
        string baseUrl = "http://10.129.90.151"; // You can replace it based on the spawn target 

        // First test if server is reachable at all
        Console.WriteLine("Testing server connection...");
        try
        {
            HttpResponseMessage test = await client.GetAsync(baseUrl);
            Console.WriteLine($"Server reachable! Status: {(int)test.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Server NOT reachable: {ex.Message}");
            Console.WriteLine("Check your VPN and target IP before continuing.");
            return;
        }

        Words wordlister = new Words();
        var wordlist = wordlister.GetWordList();
        Console.WriteLine($"Wordlist loaded: {wordlist.Count()} words\n");

        int count = 0;
        foreach (var w in wordlist)
        {
            count++;
            if (count % 50 == 0) Console.WriteLine($"Progress: {count}/{ wordlist.Count()}");

            // try both formats
            string[] urls = {
                $"{baseUrl}/{w}/flag.txt",
                $"{baseUrl}/{w}flag.txt",
                $"{baseUrl}/{w}"
            };

            foreach (var url in urls)
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Console.WriteLine($"\n>>> FOUND! {url}");
                        Console.WriteLine($">>> Content: {content}\n");
                    }
                }
                catch { }
            }
        }

        Console.WriteLine($"\nDone. {count} paths scanned.");
    }
}