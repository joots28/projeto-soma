using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto_soma

{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            //1 passo - Declarar as wariaveis
            float numero1, numero2, total;
            string nome; 
            Console.WriteLine("Projeto Soma");

            Console.WriteLine("Digite seu nome:");

            nome = Console.ReadLine();
            
            Console.WriteLine("digite seu primeiro numero:");
            numero1 =float.Parse(Console.ReadLine () );

            Console.WriteLine("digite seu segundo numero:");
            numero2 = float.Parse(Console.ReadLine());

           
            //2º Etapa - Processamento
            // + -> soma; - -> / -> Subtração
            // * -> Multiplicação; / -> Divisão
            total = numero1 + numero2;

            //3º etapa - saída
            Console.WriteLine("olá " + nome + ", o resultado é:" + total);
            

            Console.WriteLine("Pressione <ENTER> para continuar");




            Console.ReadKey();
        }
    }
}

