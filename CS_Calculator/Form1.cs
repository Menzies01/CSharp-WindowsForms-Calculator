namespace CS_Calculator
{
    public partial class Form1 : Form
    {
        double Value1, Value2, results;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Value1 = Convert.ToDouble(firstValue.Text);
            Value2 = Convert.ToDouble(secondValue.Text);
            results = Value1 + Value2;
            txtresult.Text = results.ToString();
        }

        private void btnSubstract_Click(object sender, EventArgs e)
        {
            Value1 = Convert.ToDouble(firstValue.Text);
            Value2 = Convert.ToDouble(secondValue.Text);
            results = Value1 - Value2;
            txtresult.Text = results.ToString();
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            Value1 = Convert.ToDouble(firstValue.Text);
            Value2 = Convert.ToDouble(secondValue.Text);
            results = Value1 * Value2;
            txtresult.Text = Convert.ToString(results);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if(Convert.ToDouble(secondValue.Text) != 0 )
            {
                Value1 = Convert.ToDouble(firstValue.Text);
                Value2 = Convert.ToDouble(secondValue.Text);
                results = Value1 / Value2;
                txtresult.Text = results.ToString();

            }
            else
            {
                 
            }

        }

        private void firstValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) == false && char.IsControl(e.KeyChar) == false && (e.KeyChar == '.' ? firstValue.Text.Contains('.') == true : true))
            {
                e.Handled = true;
            }


        }

        private void secondValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void secondValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) == false && char.IsControl(e.KeyChar) == false && (e.KeyChar == '.' ? firstValue.Text.Contains('.') == true : true))
            {
                e.Handled = true;
            }
        }
    }
}
