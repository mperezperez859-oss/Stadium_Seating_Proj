namespace Stadium_Proj
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calcButton_Click(object sender, EventArgs e)
        {
           const int price_a = 15;
           const int price_b = 12;
           const int price_c = 9;
           


            // Create variable to hold data
            decimal a_class;
            decimal b_class;
            decimal c_class;
            decimal total_rev;

            // Capture the data entered from the text boxes
            a_class = decimal.Parse(textBoxA.Text);
            b_class = decimal.Parse(textBoxB.Text);
            c_class = decimal.Parse(textBoxC.Text);


            // Calculate the revenue 

            a_class = (decimal)price_a * a_class;
            b_class = (decimal)price_b * b_class;
            c_class = (decimal)price_c * c_class;

            total_rev = a_class + b_class + c_class;



            //Display Revenue
            labelA.Text = a_class.ToString("c");
            labelB.Text = b_class.ToString("c");
            labelC.Text = c_class.ToString("c");
            labelT.Text = total_rev.ToString("c");

        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            labelA.Text = " ";
            labelB.Text = " ";
            labelC.Text = " ";
            labelT.Text = " ";
            textBoxA.Text = " ";
            textBoxB.Text = " ";
            labelC.Text = " ";

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Closes the window
            this.Close();
        }
    }
}
