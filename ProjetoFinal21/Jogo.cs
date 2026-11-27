using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal21
{
    internal class Jogo
    {

        private Jogador jogador;
        private Banca banca;

   

        private Baralho baralho;
        private EstadoJogo estado;
        private string mensagem;

     
        public Jogo()
        {
            baralho = new Baralho();
            jogador = new Jogador();
            banca = new Banca();

            jogador.pedirCarta(baralho.RetiraCarta());
            banca.pedirCarta(baralho.RetiraCarta());
            jogador.pedirCarta(baralho.RetiraCarta());
            banca.pedirCarta(baralho.RetiraCarta());

            estado = EstadoJogo.VezDoJogador;
            mensagem = "Sua vez! Peça uma carta ou pare.";
        }

        public Jogador Jogador
        {
            get
            {
                return jogador;
            }
        }

        public Banca Banca
        {
            get
            {
                return banca;
            }
        }

        public EstadoJogo Estado
        {
            get
            {
                return estado;
            }
        }

    
        public string Mensagem
        {
            get
            {
                return mensagem;
            }
        }

        public bool PartidaEncerrada
        {
            get
            {
                return estado == EstadoJogo.JogadorVenceu || estado == EstadoJogo.BancaVenceu;
            }
        }


        public void JogadorPedeCarta()
        {
            if (estado != EstadoJogo.VezDoJogador)
            {
                return;
            }

            jogador.pedirCarta(baralho.RetiraCarta());

            if (jogador.VerificaSeEstourou())
            {
                estado = EstadoJogo.BancaVenceu;
                mensagem = "Você estourou com " + jogador.Pontos + " pontos! A banca venceu.";
            }
            else if (jogador.Pontos == 21)
            {
                mensagem = "21 pontos! Clique em Parar para a banca jogar.";
            }
        }

        public void JogadorPara()
        {
            if (estado != EstadoJogo.VezDoJogador)
            {
                return;
            }

            estado = EstadoJogo.VezDaBanca;
            mensagem = "Vez da banca...";
        }

       
        public bool BancaJoga()
        {
            if (estado != EstadoJogo.VezDaBanca)
            {
                return false;
            }

            if (banca.DevePedirCarta(jogador.Pontos))
            {
                banca.pedirCarta(baralho.RetiraCarta());
                mensagem = "A banca pediu uma carta...";
                return true;
            }

            DefinirVencedor();
            return false;
        }

   
        private void DefinirVencedor()
        {
            if (banca.VerificaSeEstourou())
            {
                estado = EstadoJogo.JogadorVenceu;
                mensagem = "A banca estourou com " + banca.Pontos + " pontos! Você venceu!";
            }
            else if (jogador.Pontos > banca.Pontos)
            {
                estado = EstadoJogo.JogadorVenceu;
                mensagem = "Você venceu! " + jogador.Pontos + " x " + banca.Pontos;
            }
            else if (jogador.Pontos == banca.Pontos)
            {
           
                estado = EstadoJogo.BancaVenceu;
                mensagem = "Empate com " + banca.Pontos + " pontos. Empate é vitória da banca!";
            }
            else
            {
                estado = EstadoJogo.BancaVenceu;
                mensagem = "A banca venceu! " + banca.Pontos + " x " + jogador.Pontos;
            }
        }







    }
}
