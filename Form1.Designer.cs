namespace discount
{
    partial class Form1
    {
        private TextBox txtSum;
        private TextBox txtResult;
        private Button btnCalc;
        private Button btnClear;
        private Label lblSum;
        private Label lblResult;

        private void InitializeComponent()
        {
            this.Text = "Калькулятор скидок";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblSum = new Label();
            lblSum.Text = "Сумма покупки:";
            lblSum.Location = new Point(30, 30);
            lblSum.Size = new Size(100, 20);

            txtSum = new TextBox();
            txtSum.Location = new Point(140, 27);
            txtSum.Size = new Size(150, 20);

            btnCalc = new Button();
            btnCalc.Text = "Рассчитать";
            btnCalc.Location = new Point(30, 70);
            btnCalc.Size = new Size(120, 30);
            btnCalc.Click += calc;

            btnClear = new Button();
            btnClear.Text = "Очистить";
            btnClear.Location = new Point(170, 70);
            btnClear.Size = new Size(120, 30);
            btnClear.Click += btnClear_Click;

            lblResult = new Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new Point(30, 120);
            lblResult.Size = new Size(100, 20);

            txtResult = new TextBox();
            txtResult.Location = new Point(30, 145);
            txtResult.Size = new Size(260, 20);
            txtResult.Multiline = true;
            txtResult.Height = 80;
            txtResult.ReadOnly = true;

            this.Controls.Add(lblSum);
            this.Controls.Add(txtSum);
            this.Controls.Add(btnCalc);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblResult);
            this.Controls.Add(txtResult);
        }
    }
}