using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace FileDeleterGUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 1)
        {
            this.DragMove();
        }
    }

    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void BtnMinimize_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        if (dialog.ShowDialog() == true)
        {
            txtFilePath.Text = dialog.FileName;
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        string filePath = txtFilePath.Text.Trim();

        if (string.IsNullOrWhiteSpace(filePath))
        {
            txtStatus.Text = "✗ 请输入文件路径";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(255, 85, 85));
            return;
        }

        string fullPath = filePath;
        if (!fullPath.StartsWith("\\\\?\\"))
        {
            fullPath = "\\\\?\\" + fullPath;
        }

        if (!System.IO.File.Exists(filePath))
        {
            txtStatus.Text = "✗ 文件不存在";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(255, 85, 85));
            return;
        }

        txtStatus.Text = "正在删除...";
        txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(0, 217, 255));

        try
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/C del /F /Q \"{fullPath}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using Process? process = Process.Start(psi);
            if (process == null)
            {
                txtStatus.Text = "启动进程失败！";
                txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(255, 85, 85));
                return;
            }

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            string result = (output + error).Trim();

            if (process.ExitCode == 0 && string.IsNullOrEmpty(result))
            {
                txtStatus.Text = "✓ 文件删除成功";
                txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(0, 255, 136));
            }
            else if (!string.IsNullOrEmpty(result))
            {
                txtStatus.Text = "✗ " + result;
                txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(255, 85, 85));
            }
            else
            {
                txtStatus.Text = "删除成功（但无法确认）";
                txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(255, 170, 0));
            }
        }
        catch (Exception ex)
        {
            txtStatus.Text = "✗ " + ex.Message;
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(255, 85, 85));
        }
    }
}
