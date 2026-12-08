using System.Diagnostics.CodeAnalysis;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creo instancias de la clase pass
                Pass pass = new Pass();
                Pass pass1 = new Pass();
                Pass pass2 = new Pass();
            ///aca uso una instancia que cree previamente para hacer mi propia contra
                pass2.Valor = "HoakkaLKKLKSAL56565656";
            //aca pongo que se muestre en pantalla la contraseña señalando la instancai de la clase que cree y su valor, donde ahi se almacena lo que genere
                Console.WriteLine("1:" + pass.Valor);
                Console.WriteLine("2; " + pass1.Valor);
                Console.WriteLine("3; " + pass2.Valor);
                Console.WriteLine("eS FUERTE;" + pass.esFuerte2());
                Console.WriteLine("eS FUERTE;" + pass1.esFuerte2());
                Console.WriteLine("eS FUERTE;" + pass2.esFuerte());
                Console.ReadKey();

            }
        }
    }

