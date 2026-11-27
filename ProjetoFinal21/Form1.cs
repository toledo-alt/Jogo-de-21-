using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ProjetoFinal21
{
    public partial class Form1 : Form
    {
        
        private const int LarguraBase = 100;
        private const int AlturaBase = 140;

  
        private int larguraCarta = LarguraBase;
        private int alturaCarta = AlturaBase;

      
        private readonly string pastaCartas = Path.Combine(Application.StartupPath, "Cartas");

      
        private readonly Dictionary<string, Image> imagens = new Dictionary<string, Image>();


        private Jogo jogo;

        public Form1()
        {
            InitializeComponent();
            jogo = new Jogo();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

           
            alturaCarta = flpCartasJogador.ClientSize.Height - flpCartasJogador.Padding.Vertical - SystemInformation.HorizontalScrollBarHeight;
            larguraCarta = alturaCarta * LarguraBase / AlturaBase;

            AtualizarTela();
        }

   
        private Bitmap? fundo;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            fundo?.Dispose();
            fundo = null;
            Invalidate(true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (fundo == null || fundo.Size != ClientSize)
            {
                fundo?.Dispose();
                fundo = DesenharFundo();
            }
            e.Graphics.DrawImageUnscaled(fundo, 0, 0);
        }

     
        private Bitmap DesenharFundo()
        {
            int largura = Math.Max(1, ClientSize.Width);
            int altura = Math.Max(1, ClientSize.Height);
            Bitmap bmp = new Bitmap(largura, altura);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(6, 34, 24));

          
                Rectangle luz = new Rectangle(-largura / 4, -altura / 3, largura * 3 / 2, altura * 5 / 3);
                using (GraphicsPath elipse = new GraphicsPath())
                {
                    elipse.AddEllipse(luz);
                    using (PathGradientBrush brilho = new PathGradientBrush(elipse))
                    {
                        brilho.CenterColor = Color.FromArgb(22, 112, 76);
                        brilho.SurroundColors = new[] { Color.FromArgb(6, 34, 24) };
                        g.FillPath(brilho, elipse);
                    }
                }

                DesenharAreaDasCartas(g, flpCartasBanca.Bounds);
                DesenharAreaDasCartas(g, flpCartasJogador.Bounds);
            }

            return bmp;
        }

        private static void DesenharAreaDasCartas(Graphics g, Rectangle area)
        {
            using (GraphicsPath caminho = RetanguloArredondado(area, 18))
            using (SolidBrush escuro = new SolidBrush(Color.FromArgb(55, 0, 0, 0)))
            using (Pen borda = new Pen(Color.FromArgb(40, 255, 255, 255), 1.5f))
            {
                g.FillPath(escuro, caminho);
                g.DrawPath(borda, caminho);
            }
        }

  
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DesenharPilula(g, lblPontosBanca.Bounds, Color.FromArgb(70, 0, 0, 0));
            DesenharPilula(g, lblPontosJogador.Bounds, Color.FromArgb(70, 0, 0, 0));

        
            Size texto = TextRenderer.MeasureText(lblMensagem.Text, lblMensagem.Font);
            int larguraPilula = Math.Min(lblMensagem.Width, texto.Width + 48);
            int alturaPilula = texto.Height + 14;
            Rectangle pilula = new Rectangle(
                lblMensagem.Left + (lblMensagem.Width - larguraPilula) / 2,
                lblMensagem.Top + (lblMensagem.Height - alturaPilula) / 2,
                larguraPilula, alturaPilula);
            DesenharPilula(g, pilula, Color.FromArgb(90, 0, 0, 0));
        }

        private static void DesenharPilula(Graphics g, Rectangle r, Color cor)
        {
            using (GraphicsPath caminho = BotaoArredondado.Pilula(r))
            using (SolidBrush pincel = new SolidBrush(cor))
            {
                g.FillPath(pincel, caminho);
            }
        }

       
        private static Image ComSombra(Image carta)
        {
            int margem = Math.Max(4, carta.Width / 14);
            Bitmap bmp = new Bitmap(carta.Width + margem * 2, carta.Height + margem * 2);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                
                int raio = carta.Width / 12;
                for (int i = margem; i > 0; i--)
                {
                    Rectangle camada = new Rectangle(margem - i, margem - i + margem / 2,
                        carta.Width + i * 2, carta.Height + i * 2 - margem / 2);
                    using (GraphicsPath caminho = RetanguloArredondado(camada, raio + i))
                    using (SolidBrush sombra = new SolidBrush(Color.FromArgb(10, 0, 0, 0)))
                    {
                        g.FillPath(sombra, caminho);
                    }
                }

                g.DrawImage(carta, margem, margem / 2, carta.Width, carta.Height);
            }

            return bmp;
        }

        private void btnPedirCarta_Click(object? sender, EventArgs e)
        {
            jogo.JogadorPedeCarta();
            AtualizarTela();
        }

        private void btnParar_Click(object? sender, EventArgs e)
        {
            jogo.JogadorPara();
            AtualizarTela();
         
            timerBanca.Start();
        }

        private void btnReiniciar_Click(object? sender, EventArgs e)
        {
            timerBanca.Stop();
            jogo = new Jogo();
            AtualizarTela();
        }

        private void timerBanca_Tick(object? sender, EventArgs e)
        {
            bool bancaContinua = jogo.BancaJoga();
            if (!bancaContinua)
            {
                timerBanca.Stop();
            }
            AtualizarTela();
        }


        private void AtualizarTela()
        {
       
            bool esconderCartaBanca = jogo.Estado == EstadoJogo.VezDoJogador;

            MostrarCartas(flpCartasJogador, jogo.Jogador.Mao, false);
            MostrarCartas(flpCartasBanca, jogo.Banca.Mao, esconderCartaBanca);

            lblPontosJogador.Text = "Pontos: " + jogo.Jogador.Pontos;
            if (esconderCartaBanca)
            {
                lblPontosBanca.Text = "Pontos: ?";
            }
            else
            {
                lblPontosBanca.Text = "Pontos: " + jogo.Banca.Pontos;
            }

            lblMensagem.Text = jogo.Mensagem;
            if (jogo.Estado == EstadoJogo.JogadorVenceu)
            {
                lblMensagem.ForeColor = Color.FromArgb(250, 214, 120);
            }
            else if (jogo.Estado == EstadoJogo.BancaVenceu)
            {
                lblMensagem.ForeColor = Color.FromArgb(255, 138, 128);
            }
            else
            {
                lblMensagem.ForeColor = Color.White;
            }

            bool vezDoJogador = jogo.Estado == EstadoJogo.VezDoJogador;
            btnPedirCarta.Enabled = vezDoJogador;
            btnParar.Enabled = vezDoJogador;

           
            Invalidate(true);
        }

        private void MostrarCartas(FlowLayoutPanel painel, IReadOnlyList<Carta> cartas, bool esconderSegunda)
        {
            painel.SuspendLayout();

    
            while (painel.Controls.Count > 0)
            {
                Control antigo = painel.Controls[0];
                painel.Controls.RemoveAt(0);
                antigo.Dispose();
            }

            for (int i = 0; i < cartas.Count; i++)
            {
                PictureBox pb = new PictureBox();
                pb.Size = new Size(larguraCarta, alturaCarta);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.BackColor = Color.Transparent;
               
                pb.Margin = new Padding(0, 0, larguraCarta / 20, 0);

                if (esconderSegunda && i == 1)
                {
                    pb.Image = ObterImagem("verso");
                }
                else
                {
                    
                    pb.Image = ObterImagem(cartas[i].Naipe + "_" + cartas[i].Tipo);
                }

                painel.Controls.Add(pb);
            }

            painel.ResumeLayout();
        }


        private Image ObterImagem(string nome)
        {
            if (imagens.ContainsKey(nome))
            {
                return imagens[nome];
            }

            Image imagem;
            string arquivo = Path.Combine(pastaCartas, nome + ".png");

            if (File.Exists(arquivo))
            {
                
                using (Image temp = Image.FromFile(arquivo))
                {
                    imagem = new Bitmap(temp);
                }
            }
            else if (nome == "verso")
            {
                imagem = DesenharVerso();
            }
            else
            {
                
                string tipo = nome.Substring(nome.IndexOf('_') + 1);
                imagem = DesenharCarta(tipo);
            }

            Image comSombra = ComSombra(imagem);
            imagem.Dispose();

            imagens[nome] = comSombra;
            return comSombra;
        }

        private Image DesenharCarta(string tipo)
        {
            Bitmap bmp = new Bitmap(larguraCarta, alturaCarta);

            using (Graphics g = Graphics.FromImage(bmp))
            using (GraphicsPath borda = RetanguloArredondado(new Rectangle(0, 0, LarguraBase - 1, AlturaBase - 1), 10))
            using (Font fonteCanto = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Font fonteCentro = new Font("Segoe UI", 32, FontStyle.Bold))
            using (StringFormat centralizado = new StringFormat())
            {
          
                g.ScaleTransform((float)larguraCarta / LarguraBase, (float)alturaCarta / AlturaBase);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;

                g.FillPath(Brushes.White, borda);
                g.DrawPath(Pens.DimGray, borda);

                centralizado.Alignment = StringAlignment.Center;
                centralizado.LineAlignment = StringAlignment.Center;

  
                g.DrawString(tipo, fonteCanto, Brushes.Black, 5, 3);
                g.DrawString(tipo, fonteCentro, Brushes.Black, new RectangleF(0, 0, LarguraBase, AlturaBase), centralizado);

             
                g.TranslateTransform(LarguraBase, AlturaBase);
                g.RotateTransform(180);
                g.DrawString(tipo, fonteCanto, Brushes.Black, 5, 3);
            }

            return bmp;
        }

        private Image DesenharVerso()
        {
            Bitmap bmp = new Bitmap(larguraCarta, alturaCarta);

            using (Graphics g = Graphics.FromImage(bmp))
            using (GraphicsPath borda = RetanguloArredondado(new Rectangle(0, 0, LarguraBase - 1, AlturaBase - 1), 10))
            using (GraphicsPath miolo = RetanguloArredondado(new Rectangle(7, 7, LarguraBase - 15, AlturaBase - 15), 6))
            using (HatchBrush padrao = new HatchBrush(HatchStyle.DiagonalCross, Color.FromArgb(220, 80, 80), Color.FromArgb(160, 25, 35)))
            {
                g.ScaleTransform((float)larguraCarta / LarguraBase, (float)alturaCarta / AlturaBase);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(Brushes.White, borda);
                g.DrawPath(Pens.DimGray, borda);
                g.FillPath(padrao, miolo);
            }

            return bmp;
        }

        private static GraphicsPath RetanguloArredondado(Rectangle r, int raio)
        {
            int d = raio * 2;
            GraphicsPath caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            return caminho;
        }
    }
}
