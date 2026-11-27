namespace ProjetoFinal21
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            lblBanca = new Label();
            lblPontosBanca = new Label();
            flpCartasBanca = new FlowLayoutPanel();
            lblMensagem = new Label();
            lblJogador = new Label();
            lblPontosJogador = new Label();
            flpCartasJogador = new FlowLayoutPanel();
            btnPedirCarta = new BotaoArredondado();
            btnParar = new BotaoArredondado();
            btnReiniciar = new BotaoArredondado();
            timerBanca = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(250, 214, 120);
            lblTitulo.Location = new Point(0, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(900, 48);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "JOGO DE 21";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblBanca
            //
            lblBanca.AutoSize = true;
            lblBanca.BackColor = Color.Transparent;
            lblBanca.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblBanca.ForeColor = Color.FromArgb(170, 215, 195);
            lblBanca.Location = new Point(40, 72);
            lblBanca.Name = "lblBanca";
            lblBanca.Size = new Size(74, 25);
            lblBanca.TabIndex = 1;
            lblBanca.Text = "BANCA";
            //
            // lblPontosBanca
            //
            lblPontosBanca.AutoSize = true;
            lblPontosBanca.BackColor = Color.Transparent;
            lblPontosBanca.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPontosBanca.ForeColor = Color.White;
            lblPontosBanca.Location = new Point(140, 68);
            lblPontosBanca.Padding = new Padding(10, 3, 10, 3);
            lblPontosBanca.Name = "lblPontosBanca";
            lblPontosBanca.Size = new Size(83, 25);
            lblPontosBanca.TabIndex = 2;
            lblPontosBanca.Text = "Pontos: ?";
            //
            // flpCartasBanca
            //
            flpCartasBanca.AutoScroll = true;
            flpCartasBanca.BackColor = Color.Transparent;
            flpCartasBanca.Location = new Point(30, 100);
            flpCartasBanca.Name = "flpCartasBanca";
            flpCartasBanca.Padding = new Padding(18, 10, 18, 10);
            flpCartasBanca.Size = new Size(840, 180);
            flpCartasBanca.TabIndex = 3;
            flpCartasBanca.WrapContents = false;
            //
            // lblMensagem
            //
            lblMensagem.BackColor = Color.Transparent;
            lblMensagem.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblMensagem.ForeColor = Color.White;
            lblMensagem.Location = new Point(30, 292);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(840, 50);
            lblMensagem.TabIndex = 4;
            lblMensagem.Text = "Sua vez! Peça uma carta ou pare.";
            lblMensagem.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblJogador
            //
            lblJogador.AutoSize = true;
            lblJogador.BackColor = Color.Transparent;
            lblJogador.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblJogador.ForeColor = Color.FromArgb(170, 215, 195);
            lblJogador.Location = new Point(40, 362);
            lblJogador.Name = "lblJogador";
            lblJogador.Size = new Size(98, 25);
            lblJogador.TabIndex = 5;
            lblJogador.Text = "JOGADOR";
            //
            // lblPontosJogador
            //
            lblPontosJogador.AutoSize = true;
            lblPontosJogador.BackColor = Color.Transparent;
            lblPontosJogador.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblPontosJogador.ForeColor = Color.White;
            lblPontosJogador.Location = new Point(140, 358);
            lblPontosJogador.Padding = new Padding(10, 3, 10, 3);
            lblPontosJogador.Name = "lblPontosJogador";
            lblPontosJogador.Size = new Size(83, 25);
            lblPontosJogador.TabIndex = 6;
            lblPontosJogador.Text = "Pontos: 0";
            //
            // flpCartasJogador
            //
            flpCartasJogador.AutoScroll = true;
            flpCartasJogador.BackColor = Color.Transparent;
            flpCartasJogador.Location = new Point(30, 390);
            flpCartasJogador.Name = "flpCartasJogador";
            flpCartasJogador.Padding = new Padding(18, 10, 18, 10);
            flpCartasJogador.Size = new Size(840, 180);
            flpCartasJogador.TabIndex = 7;
            flpCartasJogador.WrapContents = false;
            //
            // btnPedirCarta
            //
            btnPedirCarta.CorBotao = Color.FromArgb(245, 197, 66);
            btnPedirCarta.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnPedirCarta.ForeColor = Color.FromArgb(30, 30, 30);
            btnPedirCarta.Location = new Point(125, 594);
            btnPedirCarta.Name = "btnPedirCarta";
            btnPedirCarta.Size = new Size(200, 46);
            btnPedirCarta.TabIndex = 8;
            btnPedirCarta.Text = "Pedir Carta";
                        btnPedirCarta.Click += btnPedirCarta_Click;
            //
            // btnParar
            //
            btnParar.CorBotao = Color.FromArgb(235, 87, 87);
            btnParar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnParar.ForeColor = Color.White;
            btnParar.Location = new Point(350, 594);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(200, 46);
            btnParar.TabIndex = 9;
            btnParar.Text = "Parar";
                        btnParar.Click += btnParar_Click;
            //
            // btnReiniciar
            //
            btnReiniciar.CorBotao = Color.FromArgb(52, 73, 94);
            btnReiniciar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            btnReiniciar.ForeColor = Color.White;
            btnReiniciar.Location = new Point(575, 594);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(200, 46);
            btnReiniciar.TabIndex = 10;
            btnReiniciar.Text = "Reiniciar Jogo";
                        btnReiniciar.Click += btnReiniciar_Click;
            //
            // timerBanca
            //
            timerBanca.Interval = 900;
            timerBanca.Tick += timerBanca_Tick;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 60, 40);
            ClientSize = new Size(900, 660);
            Controls.Add(btnReiniciar);
            Controls.Add(btnParar);
            Controls.Add(btnPedirCarta);
            Controls.Add(flpCartasJogador);
            Controls.Add(lblPontosJogador);
            Controls.Add(lblJogador);
            Controls.Add(lblMensagem);
            Controls.Add(flpCartasBanca);
            Controls.Add(lblPontosBanca);
            Controls.Add(lblBanca);
            Controls.Add(lblTitulo);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jogo de 21 - Blackjack";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBanca;
        private Label lblPontosBanca;
        private FlowLayoutPanel flpCartasBanca;
        private Label lblMensagem;
        private Label lblJogador;
        private Label lblPontosJogador;
        private FlowLayoutPanel flpCartasJogador;
        private BotaoArredondado btnPedirCarta;
        private BotaoArredondado btnParar;
        private BotaoArredondado btnReiniciar;
        private System.Windows.Forms.Timer timerBanca;
    }
}
