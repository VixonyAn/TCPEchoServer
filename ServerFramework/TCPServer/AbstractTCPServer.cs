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

		protected AbstractTCPServer(int port, int endport, string server)
		{
			PORT = port;
			ENDPORT = endport;
			SERVER = server;
		}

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
		protected abstract void DoOneClient(TcpClient sock);

		public void StopServer()
		{
			TcpListener listener = new TcpListener(IPAddress.Any, ENDPORT);
			listener.Start();

			TcpClient client = listener.AcceptTcpClient();
			Console.WriteLine("Stop command received");
			Console.WriteLine($"remote (ip,port) = ({client.Client.RemoteEndPoint})");
			SetRunFalse();
				
		}
		protected void SetRunFalse() { RUNNING = false; }
	}
}

/*To support soft shutdown in the AbstractTCPServer do following steps.
• you could make some check for validity – then call the method to change state of the
running variable. (username password)*/