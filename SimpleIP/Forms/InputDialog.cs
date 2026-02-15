namespace SimpleIP.Forms
{
    partial class InputDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Label
            lblPrompt = new Label { AutoSize = true, Margin = new Padding(5) };
            mainLayout.Controls.Add(lblPrompt, 0, 0);

            // TextBox
            txtInput = new TextBox { Dock = DockStyle.Fill, Height = 30, Margin = new Padding(5) };
            mainLayout.Controls.Add(txtInput, 0, 1);

            // Buttons
            var btnLayout = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom };
            btnOK = new Button { Text = "OK", Width = 80, Margin = new Padding(5), DialogResult = DialogResult.OK };
            btnCancel = new Button { Text = "Annulla", Width = 80, Margin = new Padding(5), DialogResult = DialogResult.Cancel };
            btnLayout.Controls.AddRange(new Control[] { btnCancel, btnOK });
            mainLayout.Controls.Add(btnLayout, 0, 2);

            this.Controls.Add(mainLayout);
            this.Text = "Input";
            this.Size = new Size(400, 150);
            this.StartPosition = FormStartPosition.CenterParent;
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private Label lblPrompt = null!;
        private TextBox txtInput = null!;
        private Button btnOK = null!;
        private Button btnCancel = null!;
    }

    public partial class InputDialog : Form
    {
        private string _inputValue = string.Empty;

        public string InputValue
        {
            get { return _inputValue; }
            set { _inputValue = value; }
        }

        public InputDialog(string title, string prompt)
        {
            InitializeComponent();
            this.Text = title;
            lblPrompt.Text = prompt;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (this.DialogResult == DialogResult.OK)
            {
                _inputValue = txtInput.Text;
            }
        }
    }
}
