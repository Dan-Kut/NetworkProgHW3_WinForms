using System.Drawing;
using System.Windows.Forms;

namespace Client;

partial class Form1
{
    private Label addressLabel = null!;
    private TextBox addressTextBox = null!;
    private Label portLabel = null!;
    private NumericUpDown portNumericUpDown = null!;
    private Button connectButton = null!;
    private Button disconnectButton = null!;
    private Button clearButton = null!;
    private Label statusLabel = null!;
    private Label countLabel = null!;
    private ListBox numbersListBox = null!;

    private void InitializeComponent()
    {
        addressLabel = new Label();
        addressTextBox = new TextBox();
        portLabel = new Label();
        portNumericUpDown = new NumericUpDown();
        connectButton = new Button();
        disconnectButton = new Button();
        clearButton = new Button();
        statusLabel = new Label();
        countLabel = new Label();
        numbersListBox = new ListBox();

        ((System.ComponentModel.ISupportInitialize)portNumericUpDown).BeginInit();
        SuspendLayout();

        addressLabel.AutoSize = true;
        addressLabel.Location = new Point(20, 24);
        addressLabel.Name = "addressLabel";
        addressLabel.Text = "Server address:";

        addressTextBox.Location = new Point(130, 20);
        addressTextBox.Name = "addressTextBox";
        addressTextBox.Size = new Size(155, 23);
        addressTextBox.TabIndex = 0;
        addressTextBox.Text = "127.0.0.1";

        portLabel.AutoSize = true;
        portLabel.Location = new Point(305, 24);
        portLabel.Name = "portLabel";
        portLabel.Text = "Port:";

        portNumericUpDown.Location = new Point(350, 20);
        portNumericUpDown.Name = "portNumericUpDown";
        portNumericUpDown.Minimum = 1;
        portNumericUpDown.Maximum = 65535;
        portNumericUpDown.Value = 11000;
        portNumericUpDown.Size = new Size(95, 23);
        portNumericUpDown.TabIndex = 1;

        connectButton.Location = new Point(20, 60);
        connectButton.Name = "connectButton";
        connectButton.Size = new Size(100, 34);
        connectButton.TabIndex = 2;
        connectButton.Text = "Connect";
        connectButton.UseVisualStyleBackColor = true;
        connectButton.Click += ConnectButton_Click;

        disconnectButton.Enabled = false;
        disconnectButton.Location = new Point(130, 60);
        disconnectButton.Name = "disconnectButton";
        disconnectButton.Size = new Size(100, 34);
        disconnectButton.TabIndex = 3;
        disconnectButton.Text = "Disconnect";
        disconnectButton.UseVisualStyleBackColor = true;
        disconnectButton.Click += DisconnectButton_Click;

        clearButton.Location = new Point(240, 60);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(100, 34);
        clearButton.TabIndex = 4;
        clearButton.Text = "Clear";
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Click += ClearButton_Click;

        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                             AnchorStyles.Right;
        statusLabel.AutoEllipsis = true;
        statusLabel.ForeColor = Color.DarkRed;
        statusLabel.Location = new Point(20, 110);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(540, 23);
        statusLabel.Text = "Disconnected";

        countLabel.AutoSize = true;
        countLabel.Location = new Point(20, 136);
        countLabel.Name = "countLabel";
        countLabel.Text = "Received numbers: 0";

        numbersListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                AnchorStyles.Left | AnchorStyles.Right;
        numbersListBox.Font = new Font("Consolas", 12F);
        numbersListBox.IntegralHeight = false;
        numbersListBox.Location = new Point(20, 165);
        numbersListBox.Name = "numbersListBox";
        numbersListBox.Size = new Size(540, 295);
        numbersListBox.TabIndex = 5;

        AcceptButton = connectButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(580, 480);
        Controls.Add(addressLabel);
        Controls.Add(addressTextBox);
        Controls.Add(portLabel);
        Controls.Add(portNumericUpDown);
        Controls.Add(connectButton);
        Controls.Add(disconnectButton);
        Controls.Add(clearButton);
        Controls.Add(statusLabel);
        Controls.Add(countLabel);
        Controls.Add(numbersListBox);
        MinimumSize = new Size(500, 350);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "UDP Number Stream Client";

        ((System.ComponentModel.ISupportInitialize)portNumericUpDown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}