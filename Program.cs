using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatClient
{
    public class ClientProgram
    {
        static void Main()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("               VELKOMMEN TIL CHAT-KLIENTEN        ");
            Console.WriteLine("==================================================");

            // 1. Bed om IP-adresse
            Console.Write("Indtast serverens IP-adresse (f.eks. 192.168.1.50): ");
            string ipInput = Console.ReadLine();

            // 2. Bed om Port med validering
            int portInput = 31377; // Standardport som fallback
            Console.Write("Indtast serverens port (Standard er 31377 - tryk Enter for standard): ");
            string portStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(portStr))
            {
                int.TryParse(portStr, out portInput);
            }

            try
            {
                Console.WriteLine($"\nForsøger at forbinde til {ipInput}:{portInput}...");
                TcpClient client = new TcpClient(ipInput, portInput);
                NetworkStream stream = client.GetStream();
                Console.WriteLine("FORBUNDET! Du er nu med i chatten.\n");

                // Start en baggrundstråd til konstant at lytte efter beskeder fra serveren/de andre elever
                Thread receiveThread = new Thread(() => ReceiveMessagesFromServer(stream));
                receiveThread.Start();

                Console.WriteLine("Skriv en besked og tryk Enter for at sende (Luk vinduet for at afslutte):");
                Console.WriteLine("------------------------------------------------------------------\n");

                // Hovedtråden tager sig af elevens egne input
                while (true)
                {
                    string message = Console.ReadLine();
                    if (!string.IsNullOrEmpty(message))
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(message);
                        stream.Write(bytes, 0, bytes.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nFejl: Kunne ikke forbinde til serveren.");
                Console.WriteLine($"Meddelelse: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nTryk på en vilkårlig tast for at lukke...");
                Console.ReadKey();
            }
        }

        // Metoden der kører i baggrunden og modtager chatten fra de andre
        private static void ReceiveMessagesFromServer(NetworkStream stream)
        {
            byte[] buffer = new byte[1024];
            try
            {
                while (true)
                {
                    int read = stream.Read(buffer, 0, buffer.Length);
                    if (read == 0)
                    {
                        Console.WriteLine("\n[SYSTEM]: Forbindelsen til serveren blev afbrudt.");
                        break;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, read);
                    // Udskriver de andre elevers beskeder i konsollen
                    Console.WriteLine(message);
                }
            }
            catch
            {
                // Fanges hvis strømmen lukkes
            }
        }
    }
}
