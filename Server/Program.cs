using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

class UdpNumberServer
{
    static async Task Main()
    {
        int port = 11000;
        using UdpClient udpServer = new UdpClient(port);
        Console.WriteLine($"UDP сервер запущено на порту {port}...");

        var clients = new List<IPEndPoint>();
        int number = 1;

        while (true)
        {
            // Асинхронно перевіряємо нові повідомлення від клієнтів
            while (udpServer.Available > 0)
            {
                try
                {
                    IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    byte[] firstMsg = udpServer.Receive(ref remoteEP);

                    // Додаємо нового клієнта, якщо його ще немає
                    if (!clients.Exists(c => c.Address.Equals(remoteEP.Address) && c.Port == remoteEP.Port))
                    {
                        clients.Add(remoteEP);
                        Console.WriteLine($"Новий клієнт {remoteEP.Address}:{remoteEP.Port}");
                    }
                }
                catch (ObjectDisposedException)
                {
                    // Сокет закритий — ігноруємо
                    break;
                }
                catch (SocketException)
                {
                    // Помилка прийому — ігноруємо
                    continue;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка при прийомі: {ex.Message}");
                }
            }

            // Формуємо число
            byte[] data = Encoding.UTF8.GetBytes(number.ToString());

            // Відправляємо усім клієнтам безпечно
            foreach (var client in clients.ToArray())
            {
                try
                {
                    await udpServer.SendAsync(data, data.Length, client);
                }
                catch (ObjectDisposedException)
                {
                    // Сокет закритий — видаляємо клієнта
                    clients.Remove(client);
                }
                catch (SocketException)
                {
                    Console.WriteLine($"Клієнт {client.Address}:{client.Port} недоступний, видаляємо зі списку.");
                    clients.Remove(client);
                }
                catch (Exception)
                {
                    clients.Remove(client);
                }
            }

            Console.WriteLine($"Відправлено: {number}");
            number++;

            await Task.Delay(500); // асинхронна пауза
        }
    }
}