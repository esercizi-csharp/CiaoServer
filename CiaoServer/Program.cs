using System;
using System.Net;
using System.Net.Sockets;

const int port = 1234;

// Crea un endpoint per il server
IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Any, port);

// Crea un socket TCP
TcpListener listener = new TcpListener(localEndPoint);

// Avvia il listener
listener.Start();
Console.WriteLine($"Echo server in ascolto sulla porta {port}...");

while (true)
{
    // Accetta una connessione in arrivo in un nuovo thread
    Thread clientThread = new Thread(() =>
    {
        using TcpClient client = listener.AcceptTcpClient();
        Console.WriteLine("Connessione accettata.");

        // Ottiene il flusso di rete
        using NetworkStream networkStream = client.GetStream();
        using StreamReader reader = new StreamReader(networkStream);
        using StreamWriter writer = new StreamWriter(networkStream)
        {
            AutoFlush = true
        };

        writer.WriteLine("Come ti chiami?");

        // Legge i dati dal client
        string? nome = reader.ReadLine();
        Console.WriteLine($"Ricevuto: {nome ?? "(null)"}");

        if (nome == null)
            nome = "Sconosciuto";

        // Invia il saluto al client
        writer.WriteLine("Ciao " + nome);
        Console.WriteLine($"Inviato: Ciao {nome}");

        // Chiude la connessione con il client
        client.Close();
        Console.WriteLine("Connessione chiusa.");
    });

    clientThread.Start();
}