namespace l5._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Car c1 = new Car { brand = "Toyota", model = "Camry", year = 2020 };
            Car c2 = new Car { brand = "BMW", model = "X5", year = 2022 };
            Car c3 = new Car { brand = "Lada", model = "Vesta" };

            label1.Text = $"{c1.PrintInfo()}\n{c2.PrintInfo()}\n{c3.PrintInfo()}";
        }
    }
}
