namespace discount
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calc(object sender, EventArgs e)
        {
            // Проверяем ввод
            if (!double.TryParse(txtSum.Text, out double sum))
            {
                MessageBox.Show("Введите число!");
                return;
            }

            // Рассчитываем скидку
            double discount = 0;
            string discountText = "";

            if (sum < 1000)
            {
                discount = 0;
                discountText = "0%";
            }
            else if (sum <= 5000)
            {
                discount = 5;
                discountText = "5%";
            }
            else
            {
                discount = 10;
                discountText = "10%";
            }

            // Считаем итог
            double discountSum = sum * discount / 100;
            double total = sum - discountSum;

            // Выводим результат
            txtResult.Text = $"Сумма: {sum} руб.\r\n";
            txtResult.Text += $"Скидка: {discountText} ({discountSum} руб.)\r\n";
            txtResult.Text += $"Итого: {total} руб.";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSum.Clear();
            txtResult.Clear();
        }
    }
}