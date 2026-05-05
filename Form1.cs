namespace LAB8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "червоний") ;
            {
                BackColor = Color.Red;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "зелений") ;
            {
                BackColor = Color.Green;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (button3.Text == "синій") ;
            {
                BackColor = Color.Blue;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (button4.Text == "жовтий") ;
            {
                BackColor = Color.Yellow;
            }
        }
    }
}
