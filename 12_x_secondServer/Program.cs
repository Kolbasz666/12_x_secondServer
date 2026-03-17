namespace _12_x_secondServer
{
    internal class Program
    {
        //Azért async a main, hogy lehessen awaitelni. A main ha async, kötelező hogy void helyett Task legyen
        async static Task Main(string[] args)
        {
            ServerConnection connection = new ServerConnection("http://127.1.1.1:3000");
            GPU oneGPU = await connection.GetGpu();
            Console.WriteLine(oneGPU);
            GPUs listOfGPUs = await connection.GetGPUs();
            Console.WriteLine(String.Join(' ',listOfGPUs.data));
            //1. feladat: Írd ki hány gpu van a listában

            Console.ReadKey();
        }
    }
}
