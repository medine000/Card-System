namespace WinFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label3.Text = textBox1.Text;

            if (textBox1.Text.Length != 16)
            {
                textBox1.BackColor = Color.Red;
            }
            else
            {
                textBox1.BackColor = Color.Green;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            label1.Text = textBox2.Text;

            if (textBox2.Text.Trim() == "")
            {
                textBox2.BackColor = Color.Red;
            }
            else
            {
                textBox2.BackColor = Color.Green;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            label4.Text = textBox3.Text;
            if (textBox3.Text.Length != 3)
            {
                textBox3.BackColor = Color.Red;
            }
            else
            {
                textBox3.BackColor = Color.Green;
            }
        }
    }
}
