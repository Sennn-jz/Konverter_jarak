namespace Konverter_jarak
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKonvert_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (!string.IsNullOrEmpty(txtMetricInput.Text))
                {
                    double inputMetric = double.Parse(txtMetricInput.Text);
                    double hasil = 0;
                    string satuan = "";

                    if (chkCm.Checked)         
                    {
                        hasil = inputMetric * 0.393701;
                        satuan = " inch";
                    }
                    else if (chkM.Checked)      
                    {
                        hasil = inputMetric * 1.09361;
                        satuan = " yard";
                    }
                    else if (chkKm.Checked)     
                    {
                        hasil = inputMetric * 0.621371;
                        satuan = " mile";
                    }

                    txtImperialOutput.Text = hasil.ToString("F3") + satuan;
                }

                if (!string.IsNullOrEmpty(txtImperialInput.Text))
                {
                    double inputImperial = double.Parse(txtImperialInput.Text);
                    double hasil = 0;
                    string satuan = "";

                    if (chkInch.Checked)        
                    {
                        hasil = inputImperial * 2.54;
                        satuan = " cm";
                    }
                    else if (chkYard.Checked)   
                    {
                        hasil = inputImperial * 0.9144;
                        satuan = " m";
                    }
                    else if (chkMile.Checked)   
                    {
                        hasil = inputImperial * 1.60934;
                        satuan = " km";
                    }

                    txtMetricOutput.Text = hasil.ToString("F3") + satuan;
                }

                if (string.IsNullOrEmpty(txtMetricInput.Text) && string.IsNullOrEmpty(txtImperialInput.Text))
                {
                    MessageBox.Show("Masukkan nilai pada kotak input!");
                }
            }
            catch
            {
                MessageBox.Show("Masukkan angka yang valid!");
            }
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
