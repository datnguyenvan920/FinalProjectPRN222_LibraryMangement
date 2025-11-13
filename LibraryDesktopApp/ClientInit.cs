using SharedDTO.TransferDTO;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace LibraryDesktopApp
{
    class ClientInit
    {
        private readonly string server = "127.0.0.1";
        private readonly int port = 1500;
        private TcpClient? client;
        private NetworkStream? stream;

        public bool IsConnected => client?.Connected ?? false;

        public string InitializeConnection()
        {
            try
            {
                var stopwatch = Stopwatch.StartNew();
                client = new TcpClient();
                client.ConnectAsync(server, port);
                stream = client.GetStream();

                stopwatch.Stop();
                return stopwatch.ElapsedMilliseconds.ToString();
            }
            catch (Exception ex)
            {
                Task.Delay(2000);
                return InitializeConnection();
            }
        }

        public async Task<string?> SendRequestAsync(RequestDTO message)
        {
            if (stream == null) return null;

            try
            {
                string json = JsonSerializer.Serialize(message);
                byte[] data = Encoding.UTF8.GetBytes(json);

                await stream.WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[4096];
                int count = await stream.ReadAsync(buffer, 0, buffer.Length);
                string response = Encoding.UTF8.GetString(buffer, 0, count);
                return response;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
