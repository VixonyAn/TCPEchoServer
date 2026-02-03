using System.Net;
using System.Net.Sockets;

namespace ServerFramework.TCPServer
{
	public abstract class AbstractTCPServer
	{
		private int PORT = 7;
		private int ENDPORT = 8;
		private string SERVER = "EchoServer";
		private bool RUNNING = true;

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="port">Port Number</param>
		/// <param name="endport">Endport Number</param>
		/// <param name="server">Server Name</param>
		protected AbstractTCPServer(int port, int endport, string server)
		{
			PORT = port;
			ENDPORT = endport;
			SERVER = server;
		}

		/// <summary>
		/// Listens for incoming client connections and handles them.
		/// Listens for a stop command on a separate port to gracefully shut down the server.
		/// </summary>
		public void Start()
		{
			TcpListener listener = new TcpListener(IPAddress.Any, PORT);
			listener.Start();
			Console.WriteLine($"Server started at PORT {PORT}");

			Task.Run(() => StopServer());

			while (RUNNING)
			{
				if (listener.Pending())
				{
					TcpClient client = listener.AcceptTcpClient();
					Console.WriteLine("Client incoming");
					Console.WriteLine($"remote (ip,port) = ({client.Client.RemoteEndPoint})");

					Task.Run(() =>
					{
						TcpClient tmpClient = client;
						DoOneClient(client);
					});
				}
				else
				{
					Thread.Sleep(2 * 1000); //2 sekunder
				}
			}
		}

		/// <summary>
		/// Handles one client connection.
		/// </summary>
		/// <param name="sock">Connection socket</param>
		protected abstract void DoOneClient(TcpClient sock);

		/// <summary>
		/// Listens for a stop command on the ENDPORT to gracefully shut down the server.
		/// </summary>
		public void StopServer()
		{
			TcpListener listener = new TcpListener(IPAddress.Any, ENDPORT);
			listener.Start();

			TcpClient client = listener.AcceptTcpClient();
			Console.WriteLine("Stop command received");
			Console.WriteLine($"remote (ip,port) = ({client.Client.RemoteEndPoint})");
			Validate(client);
		}

		/// <summary>
		/// Sets the RUNNING flag to false to stop the server.
		/// </summary>
		protected void SetRunFalse() { RUNNING = false; }

		/// <summary>
		///	Validates the admin credentials (password) to shut down the server.
		/// </summary>
		/// <param name="sock">Connection socket</param>
		protected void Validate(TcpClient sock)
		{
			Console.WriteLine("Please validate admin credentials to shut down server");
			using (StreamReader sr = new StreamReader(sock.GetStream()))
			{
				String? s = sr.ReadLine();
				Console.WriteLine($"Received command {s}");
				if (s == Secret.Password) { SetRunFalse(); }
			}
		}
	}
}