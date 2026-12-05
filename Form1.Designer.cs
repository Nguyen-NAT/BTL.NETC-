namespace BTL.NETC_;

partial class Form1
{
    private Button connectButton;
    private Button disconnectButton;

    private void InitializeComponent()
    {
        connectButton = new Button();
        disconnectButton = new Button();
        var buttonPanel = new FlowLayoutPanel();

        SuspendLayout();

        connectButton.AutoSize = true;
        connectButton.Text = "Kết nối";

        disconnectButton.AutoSize = true;
        disconnectButton.Enabled = false;
        disconnectButton.Text = "Ngắt kết nối";

        buttonPanel.AutoSize = true;
        buttonPanel.Controls.Add(connectButton);
        buttonPanel.Controls.Add(disconnectButton);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.FlowDirection = FlowDirection.LeftToRight;
        buttonPanel.Padding = new Padding(24);
        buttonPanel.WrapContents = false;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(280, 100);
        Controls.Add(buttonPanel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kết nối SQL Server";

        ResumeLayout(false);
    }
}
