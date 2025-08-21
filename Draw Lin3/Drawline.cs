using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Draw_Lin3
{
    public partial class Drawline : Form
    {
        private bool pintar = false; //controlar quando pintar
        private Graphics painelPintura;
        private float espessuraPincel;
        public Drawline()
        {
            InitializeComponent();
// ABAIXO CONSEGUIMOS BOTAR QUANTIDADES TOTAIS, NUMERO QUE VAI APARECER =1, QUANTIDADE DE ITENS = 5
            for (int i = 1; i <= 50 ; i+=2)
            {
                botaoEspessura.Items.Add(i);
            }
            botaoEspessura.Text = "1";
            botaoEspessura.MaxDropDownItems = 5;
            botaoEspessura.IntegralHeight = false;

            painelPintura = panel1.CreateGraphics(); //Permite desenhar (Controlar)
            espessuraPincel = float.Parse(botaoEspessura.Text); //Define a espessura inicial do pincel

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

//ABAIXO CONSEGUIMOS SELECIONAR AS CORES DO PINCEL
        private void botaoCor_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
           var corEscolhida = colorDialog.ShowDialog();
            if (corEscolhida  == DialogResult.OK)
            {
                botaoCor.BackColor = colorDialog.Color;
            }

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            pintar = true; //Quando clicar no painel, começa a pintar
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            pintar = false; //Quando soltar o botão do mouse, para de pintar
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if(pintar) //Se estiver pintando
            {
               painelPintura.DrawEllipse(new Pen(botaoCor.BackColor, espessuraPincel), new RectangleF(e.X, e.Y, espessuraPincel, espessuraPincel));
            }
        }

        private void botaoLimpar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Você deseja apagar tudo?", "Atenção", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
            {
painelPintura.Clear(Color.White); //Limpa o painel de pintura
            }
;
        }
    }
}
