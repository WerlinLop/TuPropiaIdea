using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;



namespace TuPropiaIdea
{
    public partial class Form1 : Form
    {

        private Vehiculos miCarro = new Vehiculos();

        public Form1()
        {
            InitializeComponent();
            miCarro = new Vehiculos();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        bool presiona = false;
        private void button2_Click(object sender, EventArgs e)
        {
            presiona = true;
            miCarro.encender();
            MessageBox.Show("El auto se ha encendido");

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (presiona == true)
            {
                timer1.Tick += timer1_Tick;
                pictureBox1.Left += 10;

                if (pictureBox1.Left > this.ClientSize.Width)
                {
                    pictureBox1.Left = -pictureBox1.Width;
                }

            }
            else
            {
                MessageBox.Show("El auto se ha apagado,");
            }

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Left += 10;

            if (pictureBox1.Left > this.ClientSize.Width)
            {
                pictureBox1.Left = -pictureBox1.Width;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Vehiculos miCarro = new Vehiculos();


            if (presiona == true)
            {
                timer1.Tick -= timer1_Tick;
                pictureBox1.Left -= 10;

                if (pictureBox1.Left > this.ClientSize.Width)
                {
                    pictureBox1.Left = -pictureBox1.Width;
                }

            }
            if (presiona == false)
            {
                MessageBox.Show("El auto esta apagado");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            presiona = false;
            miCarro.apagar();
            MessageBox.Show("El auto se ha apagado");
        }
    }
}
