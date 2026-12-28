using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SubiektIntegrator.Dto;

namespace SubiektIntegrator
{
    internal class ServerMock
    {
        public static async Task StartAsync()
        {
            var listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();

            Console.WriteLine("SERVERMOCK: Serwer testowy ruszył na http://localhost:8080/");
            Console.WriteLine("SERVERMOCK: Oczekiwanie na żądania z integratora.");

            while (true)
            {
                var context = await listener.GetContextAsync();
                var request = context.Request;
                var response = context.Response;

                Console.WriteLine($"\nSERVERMOCK: Otrzymano żądanie: {request.HttpMethod} {request.Url.AbsolutePath}");

                if (request.HttpMethod == "POST" && request.Url.AbsolutePath == "/api/sync/products/check-deltas")
                {
                    string jsonBody;
                    using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
                    {
                        jsonBody = await reader.ReadToEndAsync();
                    }

                    Console.WriteLine($"SERVERMOCK: Otrzymano hasze z Subiekta. Długość żądania: {jsonBody.Length} znaków.");
                    //Console.WriteLine(jsonBody);

                    var changedIds = new List<int> { 1, 3 };
                    var responseDto = new DeltaCheckResponseDto
                    {
                        OutdatedIds = changedIds
                    };
                    string responseJson = JsonSerializer.Serialize(responseDto);

                    byte[] buffer = Encoding.UTF8.GetBytes(responseJson);
                    response.ContentType = "application/json";
                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    response.OutputStream.Close();

                    Console.WriteLine("SERVERMOCK: Odesłano listę zmienionych ID: [1, 3]");
                }
                else if (request.HttpMethod == "POST" && request.Url.AbsolutePath == "/api/sync/products/sync-batch")
                {
                    string jsonBody;
                    using (var reader = new StreamReader(request.InputStream, request.ContentEncoding))
                    {
                        jsonBody = await reader.ReadToEndAsync();
                    }

                    Console.WriteLine($"SERVERMOCK: Otrzymano paczkę produktów do zapisu! Rozmiar: {jsonBody.Length} znaków.");
                    //Console.WriteLine(jsonBody);
                    string responseJson = "{\"status\": \"success\"}";
                    byte[] buffer = Encoding.UTF8.GetBytes(responseJson);
                    response.ContentType = "application/json";
                    response.ContentLength64 = buffer.Length;
                    await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    response.OutputStream.Close();

                    Console.WriteLine("SERVERMOCK: Paczka pomyślnie 'zapisana' w MongoDB!");
                }
                else
                {
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    response.OutputStream.Close();
                }
            }
        }
    }
}
