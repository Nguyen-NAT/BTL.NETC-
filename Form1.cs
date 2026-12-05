using MongoDB.Bson;
using MongoDB.Driver;

namespace BTL.NETC_;

public partial class Form1 : Form
{
    private readonly TextBox _connectionStringTextBox = new()
    {
        Dock = DockStyle.Fill,
        Text = "mongodb://localhost:27017"
    };

    private readonly Button _connectButton = new()
    {
        AutoSize = true,
        Text = "Kết nối"
    };

    private readonly Button _disconnectButton = new()
    {
        AutoSize = true,
        Enabled = false,
        Text = "Ngắt kết nối"
    };

    private readonly Label _statusLabel = new()
    {
        AutoSize = true,
        Text = "Chưa kết nối",
        ForeColor = Color.DimGray
    };

    private MongoClient? _mongoClient;

    public Form1()
    {
        InitializeComponent();
        Text = "Kết nối MongoDB";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(620, 320);
        BuildConnectionInterface();
    }

    private void BuildConnectionInterface()
    {
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(32),
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var heading = new Label
        {
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Text = "MongoDB",
            Margin = new Padding(0, 0, 0, 8)
        };

        var connectionStringLabel = new Label
        {
            AutoSize = true,
            Text = "Connection string",
            Margin = new Padding(0, 12, 0, 6)
        };

        _connectionStringTextBox.Margin = new Padding(0, 0, 0, 10);
        _connectButton.Click += async (_, _) => await ConnectAsync();
        _disconnectButton.Click += (_, _) => Disconnect();

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };
        buttons.Controls.Add(_connectButton);
        buttons.Controls.Add(_disconnectButton);

        _statusLabel.Margin = new Padding(0, 12, 0, 0);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(connectionStringLabel, 0, 1);
        layout.Controls.Add(_connectionStringTextBox, 0, 2);
        layout.Controls.Add(buttons, 0, 3);
        layout.Controls.Add(_statusLabel, 0, 4);
        Controls.Add(layout);
    }

    private async Task ConnectAsync()
    {
        var connectionString = _connectionStringTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            _statusLabel.Text = "Nhập connection string trước khi kết nối.";
            _statusLabel.ForeColor = Color.Firebrick;
            return;
        }

        _connectButton.Enabled = false;
        _disconnectButton.Enabled = false;
        _connectionStringTextBox.Enabled = false;
        _statusLabel.Text = "Đang kiểm tra kết nối...";
        _statusLabel.ForeColor = Color.DarkGoldenrod;

        MongoClient? client = null;
        try
        {
            client = new MongoClient(connectionString);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1),
                cancellationToken: timeout.Token);

            _mongoClient = client;
            client = null;
            _statusLabel.Text = "Đã kết nối MongoDB thành công.";
            _statusLabel.ForeColor = Color.ForestGreen;
            _disconnectButton.Enabled = true;
        }
        catch (Exception exception)
        {
            _statusLabel.Text = $"Kết nối thất bại: {exception.Message}";
            _statusLabel.ForeColor = Color.Firebrick;
        }
        finally
        {
            client?.Dispose();
            _connectButton.Enabled = _mongoClient is null;
            _connectionStringTextBox.Enabled = _mongoClient is null;
        }
    }

    private void Disconnect()
    {
        _mongoClient?.Dispose();
        _mongoClient = null;
        _disconnectButton.Enabled = false;
        _connectButton.Enabled = true;
        _connectionStringTextBox.Enabled = true;
        _statusLabel.Text = "Đã ngắt kết nối.";
        _statusLabel.ForeColor = Color.DimGray;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _mongoClient?.Dispose();
        base.OnFormClosed(e);
    }
}
