using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal21
{
    internal class Baralho
    {

        private List<Carta> cartas;
        private Random rd = new Random();
        private string[] tipos = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
        private string[] naipes = { "copas", "ouros", "paus", "espadas" };

        public Baralho()
        {
            cartas = new List<Carta>();

          
            foreach (string n in naipes)
            {
                foreach (string t in tipos)
                {
                    Carta c = new Carta(t, n);
                    cartas.Add(c);
                }
            }
            Embaralhar();



        }

        public void Embaralhar()
        {
            int n = cartas.Count;
            for(int i = 0; i < n; i++)
            {
                int sorteio = rd.Next(0,n);
                Carta copia = cartas[i];
                cartas[i] = cartas[sorteio];
                cartas[sorteio] = copia;
            }
        }

        public Carta RetiraCarta(Carta c)
        {
    
            Carta removida = cartas[0];
            cartas.RemoveAt(0);
            return removida;
        }


        public int QuantidadeCartas
        {
            get
            {
                return cartas.Count;
            }
        }


        public Carta RetiraCarta()
        {
            if (cartas.Count == 0)
            {
                throw new InvalidOperationException("Não há mais cartas no baralho.");
            }
            return RetiraCarta(cartas[0]);
        }









    }
}
