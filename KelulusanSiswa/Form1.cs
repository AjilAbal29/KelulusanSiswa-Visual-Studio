namespace KelulusanSiswa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void buttonCek_Click(object sender, EventArgs e)
        {
            int nilai = int.Parse(textBoxNilai.Text);

            if (nilai >= 75)
            {
                labelHasil.Text = "Lulus";
            }
            else
            {
                labelHasil.Text = "Tidak Lulus";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
