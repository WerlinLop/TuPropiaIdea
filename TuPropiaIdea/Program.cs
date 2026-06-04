using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace TuPropiaIdea
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Automovil automovil = new Automovil(null);
            automovil.acelerar(100, 2);

            Console.WriteLine(automovil.getKilometroRecorridos());

            
            Application.Run(new Form1());
        }
    }
}