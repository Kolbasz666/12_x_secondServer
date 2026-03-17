using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _12_x_secondServer
{
    public class ServerConnection
    {
        HttpClient client = new HttpClient();
        public ServerConnection(string url)
        {
            //http://127.1.1.1:3000
            client.BaseAddress = new System.Uri(url);
        }
        async public Task<GPU> GetGpu()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/GPU");
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                response.EnsureSuccessStatusCode();
                GPU oneGPU = JsonSerializer.Deserialize<GPU>(result);
                return oneGPU;
            }
            catch (Exception kolbasz)
            {
                Console.WriteLine(kolbasz.Message);
                return null;
            }
        }
        async public Task<GPUs> GetGPUs()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/GPUs");
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                response.EnsureSuccessStatusCode();
                GPUs list = JsonSerializer.Deserialize<GPUs>(result);
                return list;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return null;
            }
        }
    }
}
