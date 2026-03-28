// See https://aka.ms/new-console-template for more information
using TP_MODUL5_103022400040;

class Program
{
    static void Main(string[] args)
    {

        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Abiyyu Yusak Ilyasa");


        DataGeneric<string> data = new DataGeneric<string>("103022400040");
        data.PrintData();

        Console.ReadLine();
    }
}
