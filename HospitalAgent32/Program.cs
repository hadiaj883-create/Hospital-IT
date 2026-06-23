using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Text;

namespace HospitalAgent32
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hospital IT Agent 32 Started...");

            try
            {
                string computerName = Environment.MachineName;
                string operatingSystem = Environment.OSVersion.ToString();

                string ipAddress = "";

                foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        ipAddress = ip.ToString();
                        break;
                    }
                }

                var computer = new
                {
                    ComputerName = computerName,
                    IPAddress = ipAddress,
                    OperatingSystem = operatingSystem
                };

                string json = JsonConvert.SerializeObject(computer);

                HttpWebRequest request =
                    (HttpWebRequest)WebRequest.Create(
                    "http://172.30.30.12:5270/api/ComputerApi");

                request.Method = "POST";
                request.ContentType = "application/json";

                using (var streamWriter =
                    new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(json);
                }

                using (HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse())
                {
                    Console.WriteLine("Status: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR:");
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("Press Enter to Exit...");
            Console.ReadLine();
        }
    }
}