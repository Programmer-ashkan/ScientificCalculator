using System.Drawing;
using System.Windows.Forms;

namespace ScientificCalculator;

public class CalculatorForm : Form
{
    private readonly Color background = Color.FromArgb(238, 239, 242);
    private readonly Color buttonColor = Color.FromArgb(246, 246, 247);

    public CalculatorForm()
    {
        Text = "Scientific Calculator";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(570, 720);
        MinimumSize = new Size(570, 720);
        MaximumSize = new Size(570, 720);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = background;
        Font = new Font("Segoe UI", 12);

        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = background,
            Padding = new Padding(14),
            ColumnCount = 5,
            RowCount = 9
        };

        for (int i = 0; i < 5; i++)
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        for (int i = 0; i < 7; i++)
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 7F));

        var display = new TextBox
        {
            Text = "0",
            ReadOnly = true,
            Dock = DockStyle.Fill,
            TextAlign = HorizontalAlignment.Right,
            Font = new Font("Segoe UI",  30, FontStyle.Regular),
            BackColor = Color.White,
            ForeColor = Color.Black,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(4, 8, 4, 10)
        };
        main.Controls.Add(display, 0, 0);
        main.SetColumnSpan(display, 5);

        string[,] labels =
        {
            { "2nd", "π", "e", "C", "←" },
            { "sin", "cos", "tan", "log", "ln" },
            { "√", "x²", "xʸ", "(", ")" },
            { "7", "8", "9", "÷", "%" },
            { "4", "5", "6", "×", "−" },
            { "1", "2", "3", "+", "=" },
            { "±", "0", ".", "EXP", "" }
        };

        for (int row = 0; row < 7; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                if (labels[row, col] == "")
                    continue;

                var button = new Button
                {
                    Text = labels[row, col],
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = labels[row, col] == "="
                        ? Color.FromArgb(210, 225, 250)
                        : buttonColor,
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 17, FontStyle.Regular),
                    UseVisualStyleBackColor = false,
                    TabStop = false
                };
                button.FlatAppearance.BorderColor = Color.DarkGray;
                button.FlatAppearance.BorderSize = 1;

                // Intentionally no Click event: this is a visual-only calculator.
                main.Controls.Add(button, col, row + 2);
            }
        }

        // Make the equals key tall, like the reference design.
        var equals = main.Controls
            .OfType<Button>()
            .FirstOrDefault(b => b.Text == "=");

        if (equals != null)
        {
            main.SetRow(equals, 7);
            main.SetRowSpan(equals, 2);
        }

        Controls.Add(main);
    }
}
