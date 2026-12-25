using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Client;

public partial class Form1 : Form
{
    private CancellationTokenSource? session;
    private long receivedCount;

    public Form1()
    {
        InitializeComponent();
    }

    private async void ConnectButton_Click(object? sender, EventArgs e)
    {
        if (session != null)
        {
            return;
        }

        if (!IPAddress.TryParse(addressTextBox.Text.Trim(), out IPAddress? address) ||
            address.AddressFamily != AddressFamily.InterNetwork)
        {
            MessageBox.Show(
                this,
                "Enter a valid IPv4 address.",
                "Invalid server address",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        int port = (int)portNumericUpDown.Value;

        using var cancellation = new CancellationTokenSource();
        session = cancellation;
        SetListening(true);

        statusLabel.Text = "Waiting for numbers...";
        statusLabel.ForeColor = Color.DarkOrange;

        try
        {
            using var client = new UdpClient();
            client.Connect(address, port);

            byte[] message = Encoding.UTF8.GetBytes("Hello");
            await client.SendAsync(message, cancellation.Token);

            while (!cancellation.IsCancellationRequested)
            {
                UdpReceiveResult result =
                    await client.ReceiveAsync(cancellation.Token);

                if (cancellation.IsCancellationRequested)
                {
                    break;
                }

                string text = Encoding.UTF8.GetString(result.Buffer);

                if (!int.TryParse(text, out int number))
                {
                    continue;
                }

                if (receivedCount == 0 || statusLabel.ForeColor != Color.DarkGreen)
                {
                    statusLabel.Text = $"Receiving from {address}:{port}";
                    statusLabel.ForeColor = Color.DarkGreen;
                }

                receivedCount++;
                countLabel.Text = $"Received numbers: {receivedCount}";

                if (numbersListBox.Items.Count >= 1000)
                {
                    numbersListBox.Items.RemoveAt(0);
                }

                numbersListBox.Items.Add(number);
                numbersListBox.TopIndex = numbersListBox.Items.Count - 1;
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        catch (SocketException ex)
        {
            if (!cancellation.IsCancellationRequested)
            {
                statusLabel.Text = $"Network error: {ex.Message}";
                statusLabel.ForeColor = Color.DarkRed;
            }
        }
        finally
        {
            session = null;

            if (!IsDisposed && !Disposing)
            {
                SetListening(false);

                if (cancellation.IsCancellationRequested)
                {
                    statusLabel.Text = "Disconnected";
                    statusLabel.ForeColor = Color.DarkRed;
                }
            }
        }
    }

    private void DisconnectButton_Click(object? sender, EventArgs e)
    {
        disconnectButton.Enabled = false;
        session?.Cancel();
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        numbersListBox.Items.Clear();
        receivedCount = 0;
        countLabel.Text = "Received numbers: 0";
    }

    private void SetListening(bool listening)
    {
        connectButton.Enabled = !listening;
        disconnectButton.Enabled = listening;
        addressTextBox.Enabled = !listening;
        portNumericUpDown.Enabled = !listening;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);

        if (!e.Cancel)
        {
            session?.Cancel();
        }
    }
}