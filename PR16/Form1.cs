using System;
using System.Windows.Forms;

namespace PR16
{
    public partial class Form1 : Form
    {
        private CoffeeMachine machine;

        public Form1()
        {
            InitializeComponent();
            machine = new CoffeeMachine();
            UpdateScreen();
        }

        private void UpdateScreen()
        {
            lblState.Text = "Стан: " + machine.GetStateName();
            lblAction.Text = "Дія: " + machine.LastAction;
        }

        private void btnInsertCoin_Click(object sender, EventArgs e)
        {
            machine.InsertCoin();
            UpdateScreen();
        }

        private void btnSelectDrink_Click(object sender, EventArgs e)
        {
            if (comboDrinks.SelectedItem != null)
                machine.SelectedDrink = comboDrinks.SelectedItem.ToString();

            machine.SelectDrink();
            UpdateScreen();
        }

        private void btnPrepare_Click(object sender, EventArgs e)
        {
            if (machine.GetStateName() == "Приготування напою")
            {
                machine.DispenseDrink();
                UpdateScreen();
            }
            else
            {
                machine.SetAction("Спочатку потрібно внести монету та обрати напій.");
                UpdateScreen();
            }
        }

        private void btnTakeDrink_Click(object sender, EventArgs e)
        {
            if (machine.GetStateName() == "Видача напою")
            {
                machine.DispenseDrink();
                UpdateScreen();
            }
            else
            {
                machine.SetAction("Напій ще не видається.");
                UpdateScreen();
            }
        }
    }
}