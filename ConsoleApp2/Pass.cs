using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Pass
    {
        private int longitud;
        private string valor;

        public int Longitud
        { get { return longitud; } set { longitud = value; } }

        public string Valor
        {
            get { return valor; } set { valor = value; }
        }


        //Hago cosntrutor!!!!!!!!!!!!!! DONDE INICIALIZO LAS PROPERTIES
        public Pass()
        {
            Longitud = 8;
            Valor = "";
            //Aca no impoorta si inicializo el metodo antes de que este hecho o no!!!
            getPass(); 
        } 
        //LLAMO A LA CLASE RANDOM CON STATIC PARA QUE NO TENER ERRORES. como los que tuve de contras iguales
        private static readonly Random rnd = new Random();


        //      Metodo para conseguir contraseña!!!!!!1
        public void getPass()
        { //hago un arrey de todos los caracteres que necesito en mi contraseña 
            string[] caracteres = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R",
                "S", "T", "U", "V", "W", "X", "Y", "Z", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r",
                "s", "t", "u", "v", "w", "x", "y", "z", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            //string [] caracteres = string []

            //hago un for que diga que vaya por cada indice, que empiece en 0 y mientras sea menor a longitud se incremente en uno!!

            for (int i = 0; i < Longitud; i++)
            {

                //y la forma en la que yo quiero que se cumpla la condicion.
                //creo una variable nueva que sea int para almacenar el puesto del array donde estab el caracter.
                int var2 = rnd.Next(0, caracteres.Length); //la instancia de la clase random que cree tiene de por si un metodo next que recorre el array y me recopila las letras 
                //donde me dice que empiece de 0 hasta el largo de caracteres que tenga el array. 
                Valor += caracteres[var2];//aca incremento valor ordenando que entre por caracteres y vea en el parametro que le doy que es var2 que me de el puesto del caracter 
                //que tengo que incrementarle a valor para saber que caracter es.
            }

        }
        //hago metodo esfeurte con contadores!!!!!!!!!!!!!!!!!!CONTADORES!!!NO OLVIDAR!!!!!!!!
           public bool esFuerte()
           {
            //Para hacer un contador primero creo la variable y la inicializo en 0!!!!
            int esMayu = 0;
            int esMinu = 0;
            int esNum = 0;


            //luego genero un for, que diga que el inndice sera igual a 0, y que recorra todos los indices de valor desde 0 hasta el final. cuando hace eso
            ////le incremento el indice en 1
            for (int i = 0; i < Valor.Length; i++)
            {

                //luego genero el contador!! se hace asi, utilizo un if para la condicion, char es una clase que tiene comoemtodo isUpper para saber cual es
                //maysculas, dentro de sus parametros entra los valores ya sean en variables o valores aislados sobre los que yo quiero trabajar en los METODOS!!
                //SIEMPRE EN METODOS HAY PARAMETROS Y el corchete del paraetro de valor donde esta el indice es porque cuando yo pongo valor solo, me lo interpreta como string
                //pero si yo le pongo valor con el indice entre corchetes es porque estoy pidiendo un caracter, que es lo que justamenter tengo que hacer, analizar caracter por caracter
                if (Char.IsUpper(Valor[i]))
                {
                    esMayu++;//aca incremento en 1 la cantidad de mayusculas 
                }
                //Aca hago exactamnete lo mismo que arriba pero con es minuscula. 
                if (Char.IsLower(Valor[i]))
                {
                    esMinu++;

                }

                //Aca tambien, llamo a la clase int32, que tiene como metodo tryparse que lo que hace es agarrar un string y transformarlo en numero
                //le pongo de parametro, los caracteres de la variable valor y la transofrmo en to string, Por que hago esto??? 
                //lo hago porque a partir de cada caracter analizado, el programa no lo interpreta como string, sino como caracter, el problema esta en que es
                //incompatible tryparse con los caracteres y por eso debo primero hacerlo string para luego convertirlo en numero 
                //el out in var es propio del metodo tryparse, lo que hace es agarrar el dato de entrada y almacenarlo en la variable que yo quiera para tenerlo de salida.
                //luego se almacena en esnum para invcrementarse 
                if (Int32.TryParse(Valor[i].ToString(), out int var))
                {
                    esNum++;
                }
            }
            //aca hago de condicion para saber si es fuerte o si no, dice, si es mayus es igual o mayor a 3, es minu es mayor o igual a 2 y es num es mayor o igual a 2, esta bien
            //sino, esta mal
            if (esMayu >= 3 && esMinu >= 2 && esNum >= 2)
            {
                return  true;
            }
            return false; 
           }

        //ACA LO QUE HAGO ES QUE ME LLEGUE UN MENSAJE EN LA VALIDACION!! el metodo en vez de bool devuelve string, hago todo lo mismo... hasta la validacion
        public string esFuerte2()
        {
            int esMayu = 0;
            int esMinu = 0;
            int esNum = 0;


     
            for (int i = 0; i < Valor.Length; i++)
            {

                if (Char.IsUpper(Valor[i]))
                {
                    esMayu++;
                }
                if (Char.IsLower(Valor[i]))
                {
                    esMinu++;

                }
                if (Int32.TryParse(Valor[i].ToString(), out int var))
                {
                    esNum++;
                }
            }
            //aca valido uno por uno, donde pongo un if identado, o sea, un if dentro de otro, para que si no pasa la primera validacion, directamente se rompe en la segunda
            // o si pasa todas y se rompe al ultimo, es justamente para saber donde esta lo que a mi me falta. luego a cada if le pongo un return, el mismo sera con un string
            //y a su vez si yo quiero que me diga la cantidad de caracteres que me hace falta, le añado los caracteres necesarios menos la variable del if donde estoy.
            if (esMayu >= 3)
            {
               if (esMinu >= 2)
                {
                    if (esNum >= 2)
                    {
                        return "Contraseña bien";
                    }
                    else { return "te falta num"+ (2-esNum); }
                } 
               else { return "te falta minu" + (2- esMinu); }
            }
            else { return "falta mayus faltan:" + (3 - esMayu); }
          
            
            //return "mal"; aca me sale una sugerencia, "codigo inaccesible" eso es porque nunca se ejecuta ese codigo, ya que tnego un return para cada caso lo qu hace que 
            //nunca tenga que llegar hasta esa instancia, por lo cual borrarlo o dejarlo es indiferente. 
        }

    }
}
