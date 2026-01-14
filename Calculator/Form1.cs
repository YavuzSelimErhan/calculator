using System.Data;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string calcText = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            calcText = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                double sayi = Convert.ToDouble(textBox1.Text.Replace(",", "."));

                sayi = sayi / 100.0;

                textBox1.Text = sayi.ToString();
            }
            catch
            {
                textBox1.Text = "";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox1.Text[textBox1.Text.Length - 1] >= '0' && textBox1.Text[textBox1.Text.Length - 1] <= '9')
            {
                textBox1.Text += "/";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox1.Text[textBox1.Text.Length - 1] >= '0' && textBox1.Text[textBox1.Text.Length - 1] <= '9')
            {
                textBox1.Text += "*";
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox1.Text[textBox1.Text.Length - 1] >= '0' && textBox1.Text[textBox1.Text.Length - 1] <= '9')
            {
                textBox1.Text += "-";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox1.Text[textBox1.Text.Length - 1] >= '0' && textBox1.Text[textBox1.Text.Length - 1] <= '9')
            {
                textBox1.Text += "+";
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && !(textBox1.Text[textBox1.Text.Length - 1] >= '0' && textBox1.Text[textBox1.Text.Length - 1] <= '9'))
            {
                textBox1.Text += "2,718";
            }
            else if (textBox1.Text.Length == 0)
            {
                textBox1.Text += "2,718";
            }

        }

        private void button22_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text += "0";
            }
        }

        private void button23_Click(object sender, EventArgs e)
        {
            var nums = textBox1.Text.Split('+', '-', '*', '/');
            var lastPart = nums[nums.Length - 1];

                if (!(lastPart.Contains(',')))
                {
                    if (textBox1.Text.Length == 0)
                    {
                        textBox1.Text += "0,";
                    }
                    else if (textBox1.Text.Length > 0 && textBox1.Text[textBox1.Text.Length - 1] <= '9' && textBox1.Text[textBox1.Text.Length - 1] >= '0')
                    {
                        textBox1.Text += ',';
                    }
                }
            
        }

        private void button24_Click(object sender, EventArgs e)
        {
            try
            {
                var ifade = textBox1.Text.Replace(",", ".");
                var sonuc = new DataTable().Compute(ifade, null);
                textBox1.Text = sonuc.ToString();
            }
            catch
            {
                textBox1.Text = "";
            }
        }
    }
}
