using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HW1server
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random random = new Random();
            int number = random.Next(1, 51);
            int attemptsLeft = 10;
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Сервер запущено.");

            while (attemptsLeft > 0)
            {
                TcpClient client = listener.AcceptTcpClient();
                NetworkStream stream = client.GetStream();

                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string requestString = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                int request = Convert.ToInt32(requestString);
                Console.WriteLine(request);
                string response = "";
                if (request > number)
                {
                    response = "Менше";
                }
                else if (request < number)
                {
                    response = "Бiльше";
                }
                else
                {
                    response = "Вiрно!";
                    attemptsLeft = 0;
                }

                attemptsLeft--;
                if (attemptsLeft == 0 && response != "Вiрно!")
                    response = $"Гру закiнчено. Загадане число: {number}";

                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(responseBytes, 0, responseBytes.Length);

                stream.Close();
                client.Close();
            }

            

        }

    }
}
    

