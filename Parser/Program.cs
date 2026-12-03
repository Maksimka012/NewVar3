using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Timers;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://npet.permarea.ru/Novosti/2026/";

        public static List<News > News = new List<News>();
        public static System.Timers.Timer Timer;
        public static Stream file = File.Create("debug.txt");
        public static TextWriterTraceListener listner = new TextWriterTraceListener(file);

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту обновления: ");
            string timeUpdate = Console.ReadLine();
            if (timeUpdate != "")
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите период: ");
            string period = Console.ReadLine();
            if (period != "")
                Month = Convert.ToInt32(period);
            
            Timer = new System.Timers.Timer(TimeUpdate*1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            AsyncGetContent();

            Console.Read();
        }

        public static void TimerTick(object sender, ElapsedEventArgs e)
        {
            AsyncGetContent();
        }

        public static async void AsyncGetContent()
        {
            string content = await GetContent();
            ParseContent(content);
        }
        public static async Task<string> GetContent()
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse) await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получение контента");
                        return content;
                    }
                }
            } catch (Exception ex)
            {
                Trace.WriteLine($"Ошибка получения контента {ex.Message}");
                return null;
            }
        }
        public static void ParseContent(string content)
        {
            HtmlDocument htmlDocument = new HtmlDocument();
            htmlDocument.LoadHtml(content);
            var doc = htmlDocument.DocumentNode;

            var ListNews = doc.SelectNodes("//div[contains(@class, 'section')]");

            try
            {
                News.Clear();
                foreach (var item in ListNews)
                {
                    string name = item.SelectSingleNode(".//a[@class='titlenews']").InnerText;
                    string desc = item.SelectSingleNode(".//p[not(@class)]").InnerText.Trim();
                    string date = item.SelectSingleNode(".//span[@class='date']").InnerText;
                    string src = "https://npet.permarea.ru" + item.SelectSingleNode(".//a[@class='titlenews']").GetAttributeValue("href", "");
                    string srcimg = item.SelectSingleNode(".//img[@class='nobrdr']")?.GetAttributeValue("src", "") ?? "";
                    if (srcimg == "")
                        srcimg = "Изображения нету";
                    else
                        srcimg = "https://npet.permarea.ru" + srcimg;
                    DateTime ndate = DateTime.Parse(date);
                    if (ndate.Month != Month) continue;

                    News nNew = new News(name, desc, ndate, src, srcimg);
                    Console.WriteLine($"Название: {name}\n Описание: {desc}\n Дата: {ndate}\n Ссылка: {src}\n Ссылка на изображение: {srcimg}\n");
                }

            } catch (Exception ex)
            {
                Trace.WriteLine("Ошибка парсинга");
            }
        }
    }
}