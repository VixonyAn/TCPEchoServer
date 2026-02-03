using ServerFramework.TCPServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppTCP.Server
{
	public class MyServer : AbstractTCPServer
	{
		public MyServer() : base(7, 8, "MyServer")
		{
			
		}

		protected override void DoOneClient(TcpClient sock)
		{
			using (StreamReader sr = new StreamReader(sock.GetStream()))
			using (StreamWriter sw = new StreamWriter(sock.GetStream()))
			{
				sw.AutoFlush = true;
				Console.WriteLine("Handle one client");

				// simple echo
				String? s = sr.ReadLine();
				sw.WriteLine(s.ToUpper());
			}
		}
	}
}
