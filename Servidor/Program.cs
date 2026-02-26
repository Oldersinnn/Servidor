using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Servidor
{
    class Program
    {
        static void Main(string[] args)
        {
            int puerto = 5000;
            IPAddress direccionIP = IPAddress.Any; // Escucha en todas las interfaces de red
            TcpListener servidor = new TcpListener(direccionIP, puerto);

            try
            {
                servidor.Start();
                Console.WriteLine($"Servidor iniciado en el puerto {puerto}...");
                Console.WriteLine("Esperando a un cliente...");

                // Acepta la conexión de un cliente (Bloqueante)
                using (TcpClient cliente = servidor.AcceptTcpClient())
                {
                    Console.WriteLine("¡Cliente conectado!");
                    NetworkStream flujo = cliente.GetStream();
                    byte[] buffer = new byte[1024];

                    bool continuar = true;
                    while (continuar)
                    {
                        // Leer datos del cliente
                        int bytesLeidos = flujo.Read(buffer, 0, buffer.Length);
                        if (bytesLeidos == 0) break; // El cliente cerró la conexión

                        string mensajeRecibido = Encoding.UTF8.GetString(buffer, 0, bytesLeidos).Trim();
                        Console.WriteLine($"[Cliente dice]: {mensajeRecibido}");

                        string respuesta = ProcesarComando(mensajeRecibido, ref continuar);

                        // Enviar respuesta
                        byte[] bufferRespuesta = Encoding.UTF8.GetBytes(respuesta);
                        flujo.Write(bufferRespuesta, 0, bufferRespuesta.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                servidor.Stop();
                Console.WriteLine("Servidor detenido.");
            }
        }

        static string ProcesarComando(string entrada, ref bool continuar)
        {
            string comando = entrada.Split(' ')[0].ToUpper();

            switch (comando)
            {
                case "HOLA":
                    return "¡Hola desde el servidor C#!";

                case "HORA":
                    return $"La hora actual es: {DateTime.Now:HH:mm:ss}";

                case "MAYUS":
                    // Toma todo lo que sigue después de la palabra "MAYUS "
                    if (entrada.Length > 6)
                        return entrada.Substring(6).ToUpper();
                    return "Uso: MAYUS <texto>";

                case "SALIR":
                    continuar = false;
                    return "Adiós. Cerrando conexión...";

                default:
                    return $"Comando '{comando}' no reconocido.";
            }
        }
    }
}