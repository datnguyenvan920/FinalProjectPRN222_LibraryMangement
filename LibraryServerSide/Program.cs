using LibraryServerSide.Models;
using LibraryServerSide.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SharedDTO.Server_ClientDTO;
using SharedDTO.TransferDTO;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace LibraryServerSide
{
    public class Program
    {
        static int numberOfClient = 0;
        static async Task Main(string[] args)
        {
            // Build configuration (reads appsettings.json)
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Get the connection string
            var connectionString = config.GetConnectionString("MyCnn");

            // Setup DI
            var services = new ServiceCollection();
            services.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer(connectionString));


            var serviceProvider = services.BuildServiceProvider();


            string host = "127.0.0.1";
            int port = 1500;
            Console.WriteLine("Server Library");
            IPAddress localAddr = IPAddress.Parse(host);
            TcpListener server = new TcpListener(localAddr, port);
            server.Start();

            Console.WriteLine("************************");
            Console.WriteLine("waiting....");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Console.WriteLine("*************************");
                Console.WriteLine($"Number of client connected: {++numberOfClient}");
                Thread thread = new Thread(new ParameterizedThreadStart(ProcessClient));
                thread.Start(client);

            }
        }

        static void ProcessClient(object parameter)
        {
            TcpClient client = (TcpClient)parameter;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];
            int count;

            try
            {
                using var db = new LibraryDbContext();
                while ((count = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    string received = System.Text.Encoding.UTF8.GetString(buffer, 0, count);
                    Console.WriteLine($"Received: {received}");

                    RequestDTO? requestObj = null;

                    try
                    {
                        requestObj = System.Text.Json.JsonSerializer.Deserialize<RequestDTO>(received);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Invalid request format: {ex.Message}");
                        continue;
                    }

                    if (requestObj != null)
                    {
                        string response = HandleRequestDTA(requestObj, db);
                        byte[] data = System.Text.Encoding.UTF8.GetBytes(response);
                        stream.Write(data, 0, data.Length);
                    }
                    else
                    {
                        string response = "UNKNOWN_COMMAND";
                        byte[] data = System.Text.Encoding.UTF8.GetBytes(response);
                        stream.Write(data, 0, data.Length);
                        Console.WriteLine($"Sent: {response}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                client.Close();
                Console.WriteLine($"Client disconnected. Current clients: {--numberOfClient}");
            }
        }

        static string HandleRequestDTA(RequestDTO request, LibraryDbContext db)
        {
            var stopwatch = Stopwatch.StartNew();
            UserServices userServices = new UserServices(db);
            if (request != null && request.Action.Split("_")[0].ToString() == "DTA")
            {

                string requestAction = request.Action.Split("_")[1].ToString();
                switch (requestAction)
                {
                    case "Login":
                        UserDTO? lgnfilter = null;
                        if (!string.IsNullOrEmpty(request.Payload))
                        {
                            lgnfilter = System.Text.Json.JsonSerializer.Deserialize<UserDTO>(request.Payload);
                        }
                        if (lgnfilter != null)
                        {
                            var user = userServices.Login(lgnfilter.Username, lgnfilter.PasswordHash);
                            stopwatch.Stop(); // Stop timing
                            Console.WriteLine($"Login execution time: {stopwatch.ElapsedMilliseconds} ms");
                            return System.Text.Json.JsonSerializer.Serialize(user);
                        }
                        else
                        {
                            return "INVALID_PAYLOAD";
                        }
                        break;
                    case "Register":
                        UserDTO? regfilter = null;
                        if (!string.IsNullOrEmpty(request.Payload))
                        {
                            regfilter = System.Text.Json.JsonSerializer.Deserialize<UserDTO>(request.Payload);
                        }
                        if (regfilter != null)
                        {
                            var user = userServices.Register(regfilter);
                            stopwatch.Stop(); // Stop timing
                            Console.WriteLine($"Register execution time: {stopwatch.ElapsedMilliseconds} ms");
                            return System.Text.Json.JsonSerializer.Serialize(user);
                        }
                        else
                        {
                            return "INVALID_PAYLOAD";
                        }
                        break;
                    default:
                        return "UNKNOWN_COMMAND";
                        break;
                }
                
                
            }
            //else if (request != null && request.Action.Split("_")[0].ToString() == "WBA")
            //{
            //    CategoryService categoryService = new CategoryService(new CategoryRepository(db));
            //    var categories = categoryService.GetAllCategories();
            //    stopwatch.Stop(); // Stop timing
            //    Console.WriteLine($"GetCategory execution time: {stopwatch.ElapsedMilliseconds} ms");
            //    return System.Text.Json.JsonSerializer.Serialize(categories);
            //}
            else
            {
                return "UNKNOWN_COMMAND";
            }
        }
    }
}
