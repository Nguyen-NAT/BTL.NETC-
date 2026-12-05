using Microsoft.Data.SqlClient;

namespace BTL.NETC_;

public partial class Form1 : Form
{
    // Replace this with your SQL Server connection string.
    private const string ConnectionString =
        "Server=DESKTOP-PNS337E\\SQLEXPRESS;Database=TEST;Trusted_Connection=true;TrustServerCertificate=True;";

    private SqlConnection? _connection;

    public Form1()
    {
        InitializeComponent();
        connectButton.Click += async (_, _) => await ConnectAsync();
        disconnectButton.Click += (_, _) => Disconnect();
    }

    private async Task ConnectAsync()
    {
        connectButton.Enabled = false;

        SqlConnection? connection = null;
        try
        {
            connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            _connection = connection;
            connection = null;

            disconnectButton.Enabled = true;
            Text = "Đã kết nối SQL Server";
        }
        catch (Exception exception) when (
            exception is SqlException or ArgumentException or InvalidOperationException)
        {
            connectButton.Enabled = true;
            MessageBox.Show(
                exception.Message,
                "Không thể kết nối SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            connection?.Dispose();
        }
    }

    private void Disconnect()
    {
        _connection?.Dispose();
        _connection = null;
        disconnectButton.Enabled = false;
        connectButton.Enabled = true;
        Text = "Kết nối SQL Server";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _connection?.Dispose();
        base.OnFormClosed(e);
    }
}
