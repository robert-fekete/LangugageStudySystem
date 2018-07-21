using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Translation.V2;
using Newtonsoft.Json;
using StudySystem;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Lookup("qwdafea");
            Lookup("læse");
            Lookup("skriver");
        }

        async static void Lookup(string text)
        {
            var host = "https://api.cognitive.microsofttranslator.com";
            var path = "/dictionary/lookup?api-version=3.0";
            // Translate from English to French.
            var params_ = "&from=da&to=en";

            var uri = host + path + params_;

            // NOTE: Replace this example key with a valid subscription key.
            var key = "c0d8f1a0a1bd4323b86142778541d325";
            
            System.Object[] body = new System.Object[] { new { Text = text } };
            var requestBody = JsonConvert.SerializeObject(body);

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage())
            {
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(uri);
                request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                request.Headers.Add("Ocp-Apim-Subscription-Key", key);

                var response = client.SendAsync(request).Result;
                var responseBody = response.Content.ReadAsStringAsync().Result;
                var result = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(responseBody), Formatting.Indented);

                Console.OutputEncoding = Encoding.UTF8;
                Console.WriteLine(result);
            }
        }

        //static void CheckWords()
        //{
        //    var csvPath = @"E:\Danish\PhoneticLearner\Dansk.txt";
        //    var words = File.ReadAllLines(csvPath).Select(l => { var parts = l.Split('\t'); return (parts[0], parts[1]); });
        //    var dClient = new OrdnetClient();
        //    var eClient = new OxfordClient();
            
        //    foreach (var word in words)
        //    {
        //        (var danish, var english) = word;
        //        try
        //        {
        //            var types1 = dClient.GetWordTypesAsync(danish).Result;
        //            var danishSet = new HashSet<WordType>(types1);
        //            var types2 = eClient.GetWordTypesAsync(english).Result;

        //            var intersect = danishSet.Intersect(types2).ToList();
        //            if (intersect.Count != 1)
        //            {
        //                System.Console.WriteLine($"{word}: D: {string.Join(',', types1)} E: {string.Join(',', types2)}");
        //            }
        //        }
        //        catch (Exception)
        //        {
        //            System.Console.WriteLine($"%%%%% {word}");
        //        }
        //    }
        //}
    }
}
