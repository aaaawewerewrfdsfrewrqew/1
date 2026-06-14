using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main()
    {
        int port = 5000;

        TcpListener listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        Console.WriteLine("Сервер запущено. Очікування підключення...");

        TcpClient client = listener.AcceptTcpClient();
        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);

        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;

        Console.WriteLine(
            $"О {DateTime.Now:HH:mm} від {clientEndPoint.Address} отримано рядок: {message}");

        string response = "Привіт, клієнт!";
        byte[] responseBytes = Encoding.UTF8.GetBytes(response);

        stream.Write(responseBytes, 0, responseBytes.Length);

        stream.Close();
        client.Close();
        listener.Stop();
    }
}