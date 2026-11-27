using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ProjetoFinal21
{
    // Herança: um botão comum (Button) com visual moderno,
    // cantos arredondados e efeito ao passar o mouse e ao clicar.
    internal class BotaoArredondado : Button
    {
        private bool mouseEmCima;
        private bool pressionado;

        // Cor principal do botão (a cor de fundo fica transparente para os cantos arredondados)
        [Category("Aparência")]
        [DefaultValue(typeof(Color), "SteelBlue")]
        public Color CorBotao { get; set; } = Color.SteelBlue;

        public BotaoArredondado()
        {
            SetStyle(ControlStyles.UserPaint
                   | ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw
                   | ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            mouseEmCima = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            mouseEmCima = false;
            pressionado = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            pressionado = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            pressionado = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Pinta o fundo do formulário atrás do botão (para os cantos ficarem transparentes)
            base.OnPaintBackground(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Cor conforme o estado: desabilitado, pressionado, mouse em cima ou normal
            Color cor = CorBotao;
            if (!Enabled)
            {
                cor = Color.FromArgb(70, CorBotao);
            }
            else if (pressionado)
            {
                cor = ControlPaint.Dark(CorBotao, 0.1f);
            }
            else if (mouseEmCima)
            {
                cor = ControlPaint.Light(CorBotao, 0.25f);
            }

            // Botão em formato de "pílula": o raio é metade da altura
            Rectangle area = new Rectangle(0, 0, Width - 1, Height - 1);
            if (pressionado)
            {
                area.Inflate(-2, -2);
            }

            using (GraphicsPath caminho = Pilula(area))
            using (SolidBrush pincel = new SolidBrush(cor))
            {
                g.FillPath(pincel, caminho);
            }

            Color corTexto = Enabled ? ForeColor : Color.FromArgb(140, ForeColor);
            TextRenderer.DrawText(g, Text, Font, area, corTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Retângulo com as pontas totalmente arredondadas
        public static GraphicsPath Pilula(Rectangle r)
        {
            int d = Math.Min(r.Height, r.Width);
            GraphicsPath caminho = new GraphicsPath();
            caminho.AddArc(r.X, r.Y, d, d, 90, 180);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            caminho.CloseFigure();
            return caminho;
        }
    }
}
