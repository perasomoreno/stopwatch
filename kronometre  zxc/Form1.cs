namespace kronometre__zxc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();

        }
        int sayac = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            sayac++;
            label1.Text = sayac.ToString();
            if(sayac==100)
            {
                timer1.Stop(); 
            }
            if (sayac % 2 == 0)

            {

                this.BackColor = Color.White;
            }
            else
            {
                this.BackColor = Color.Red;
                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sayac = 0;
            label1.Text=sayac.ToString();
            timer1.Stop();
        }
    }
}
