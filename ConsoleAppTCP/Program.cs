// See https://aka.ms/new-console-template for more information
using ConsoleAppTCP.Server;
using System.Net.Sockets;

Console.WriteLine("Hello, World!");

MyServer server = new MyServer();
server.Start();