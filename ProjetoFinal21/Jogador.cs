using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal21
{
    internal class Jogador
    {

        private List<Carta> mao;
        private int pontos { get; set; }

        public Jogador()
        {
            mao = new List<Carta>();
            pontos = 0;
        }


        public bool VerificaSeEstourou()
        {
            if (pontos > 21)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void AtualizaPontos()
        {
            
            pontos = 0;
            foreach (Carta c in mao)
            {
                if (c.Tipo == "A")
                {
                    c.Valor = 11;
                }
                pontos += c.Valor;
            }

            foreach (Carta c in mao)
            {
                if (pontos <= 21)
                {
                    break;
                }
                if (c.Tipo == "A")
                {
                    c.Valor = 1;
                    pontos -= 10;
                }
            }
        }



        public void pedirCarta(Carta carta)
        {
            mao.Add(carta);
            AtualizaPontos();
        }

        
        public int Pontos
        {
            get
            {
                return pontos;
            }
        }

 
        public IReadOnlyList<Carta> Mao
        {
            get
            {
                return mao.AsReadOnly();
            }
        }

        





    }
}
