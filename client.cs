using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HW1console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int attempts = 10;
            while (attempts > 0)
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 5000))
                using (NetworkStream stream = client.GetStream())
                {
                    Console.Write("Вгадай число: ");
                    string request = Console.ReadLine();

                    byte[] data = Encoding.UTF8.GetBytes(request);
                    stream.Write(data, 0, data.Length);

                    byte[] buffer = new byte[1024];
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    Console.WriteLine("Сервер: " + response);

                    if (response == "Вiрно!")
                        break;
                }

                attempts--;
            }
        }
    }
}
