using System.CodeDom;

namespace Assignment_3._4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gridBeverage.DataSource = Data.Coffees;

            comboCoffeeRoast.DataSource = Enum.GetValues(typeof(Strength));
            comboCream.DataSource = Enum.GetValues(typeof(Cream));
            comboSweetner.DataSource = Enum.GetValues(typeof(Sweetner));
            comboSizes.DataSource = Enum.GetValues(typeof(Sizes));
            comboTemp.DataSource = Enum.GetValues(typeof(Tempurature));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to delete? ", "Warning", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Data.Coffees.RemoveAt(gridBeverage.CurrentRow.Index);
                gridBeverage.DataSource = null;
                gridBeverage.DataSource = Data.Coffees;
            }
        }

        private void btnAddCoffee_Click(object sender, EventArgs e)
        {
            var newCoffee = new Coffee();
            newCoffee.Roast = (Strength)(comboCoffeeRoast.SelectedIndex);
            newCoffee.Milk = (Cream)(comboCream.SelectedIndex);
            newCoffee.Sweetness = (Sweetner)(comboSweetner.SelectedIndex);
            newCoffee.BevSize = (Sizes)(comboSizes.SelectedIndex);
            newCoffee.Temp = (Tempurature)(comboTemp.SelectedIndex);
            Data.Coffees.Add(newCoffee);
            gridBeverage.DataSource = null;
            gridBeverage.DataSource = Data.Coffees;
        }
    }
}
