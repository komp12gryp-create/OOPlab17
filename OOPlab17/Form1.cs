using System;
using System.Windows.Forms;

namespace OOPlab17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbCurrency.SelectedIndex = 0;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Будь ласка, введіть коректну суму.", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (amount < 0)
            {
                MessageBox.Show("Сума не може бути від'ємною.", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Currency currency;

            if (cmbCurrency.SelectedIndex == 0)
            {
                currency = new Dollar(amount);
            }
            else
            {
                currency = new Euro(amount);
            }

            decimal rubles = currency.ToRubles();

            lblResult.Text = $"Валюта: {currency.Display()}\r\n" +
                             $"В рублях: {rubles:F2} RUB";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAmount.Text = "";
            cmbCurrency.SelectedIndex = 0;
            lblResult.Text = "";
        }
    }
   
    public abstract class Currency
    {
        public decimal Amount { get; protected set; }

        public Currency(decimal amount)
        {
            this.Amount = amount;
        }

        public abstract decimal ToRubles();

        public abstract string Display();

        public override string ToString()
        {
            return Display();
        }
    }

    public class Dollar : Currency
    {
        private const decimal RubleRate = 92.50m;

        public Dollar(decimal amount) : base(amount) { }

        public override decimal ToRubles()
        {
            return Amount * RubleRate;
        }

        public override string Display()
        {
            return $"{Amount:F2} USD";
        }
    }

    public class Euro : Currency
    {
        private const decimal RubleRate = 100.25m;

        public Euro(decimal amount) : base(amount) { }

        public override decimal ToRubles()
        {
            return Amount * RubleRate;
        }

        public override string Display()
        {
            return $"{Amount:F2} EUR";
        }
    }

    
}
