using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace OBSST_Lab3_Server
{
    class Program
    {
        static int port = 8005;
        static void Main(string[] args)
        {
            IPEndPoint ipPoint = new IPEndPoint(IPAddress.Loopback, port);
            Socket listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                listenSocket.Bind(ipPoint);
                listenSocket.Listen(10);
                Console.WriteLine("Сервер запущен. Ожидание подключений...");

                while(true)
                {
                    Socket clientSocket = listenSocket.Accept();
                    Console.WriteLine("=== Клиент подключился ===");
                    string welcome = "Добро пожаловать! Можете отправлять сообщения. Для выхода введите 'exit'";
                    byte[] welcomeData = Encoding.Unicode.GetBytes(welcome);
                    clientSocket.Send(welcomeData);
                    bool clientActive = true;
                    while (clientActive)
                    {
                        byte[] data = new byte[1024];
                        int bytesRead = clientSocket.Receive(data);
                        if (bytesRead == 0) break;

                        string message = Encoding.Unicode.GetString(data, 0, bytesRead);
                        Console.WriteLine("Получено: " + message);

                        if(message == "exit")
                        {
                            byte[] goodbyeData = Encoding.Unicode.GetBytes("До свидания!");
                            clientSocket.Send(goodbyeData);
                            break;
                        }

                        string response = "Эхо: " + message;
                        byte[] responseData = Encoding.Unicode.GetBytes(response);
                        clientSocket.Send(responseData);
                    }
                    clientSocket.Shutdown(SocketShutdown.Both);
                    clientSocket.Close();
                    Console.WriteLine("Клиент отключен. Ожидание следующего.");

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
