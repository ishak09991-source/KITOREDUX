using System.Drawing.Drawing2D;
using System.Reflection;

namespace KITOREDUX;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly Panel contentPanel = new();
    private readonly Label pageTitle = new();
    private readonly Dictionary<string, Button> navButtons = new();
    private bool menuVisible = true;

    public MainForm()
    {
        Text = "KITOREDUX";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(900, 590);
        MinimumSize = new Size(760, 500);
        FormBorderStyle = FormBorderStyle.None;
        TopMost = true;
        KeyPreview = true;
        BackColor = Color.FromArgb(17, 14, 25);
        DoubleBuffered = true;

        var root = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 16, 30) };
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Color.FromArgb(27, 21, 41) };
        root.Controls.Add(header);
        var logo = new Label
        {
            Text = "KITOREDUX", AutoSize = true, Location = new Point(22, 18),
            ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold)
        };
        header.Controls.Add(logo);
        var subtitle = new Label
        {
            Text = "VISUAL OVERLAY  •  F1 — показать / скрыть", AutoSize = true,
            Location = new Point(190, 25), ForeColor = Color.FromArgb(164, 146, 190),
            Font = new Font("Segoe UI", 9)
        };
        header.Controls.Add(subtitle);
        var close = new Button
        {
            Text = "✕", Dock = DockStyle.Right, Width = 54, FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White, BackColor = Color.FromArgb(52, 31, 69), Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Close();
        header.Controls.Add(close);

        var side = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Color.FromArgb(24, 19, 36), Padding = new Padding(12, 18, 12, 12) };
        root.Controls.Add(side);
        string[] tabs = { "Главная", "Звуки", "Мир", "Визуал", "Интерфейс", "О проекте" };
        int y = 8;
        foreach (var tab in tabs)
        {
            var button = new Button
            {
                Text = tab, Tag = tab, Location = new Point(8, y), Size = new Size(162, 42),
                FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0), BackColor = tab == "Главная" ? Color.FromArgb(105, 61, 150) : Color.FromArgb(35, 28, 50),
                ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => SelectTab(tab);
            side.Controls.Add(button);
            navButtons[tab] = button;
            y += 50;
        }

        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Padding = new Padding(28);
        contentPanel.BackgroundImage = LoadCatBackground();
        contentPanel.BackgroundImageLayout = ImageLayout.Stretch;
        contentPanel.BackColor = Color.FromArgb(29, 23, 42);
        root.Controls.Add(contentPanel);

        pageTitle.AutoSize = true;
        pageTitle.Location = new Point(28, 28);
        pageTitle.ForeColor = Color.White;
        pageTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
        contentPanel.Controls.Add(pageTitle);
        SelectTab("Главная");

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Close();
        };
        NativeMethods.RegisterHotKey(Handle, 1, 0, (uint)Keys.F1);

        header.MouseDown += DragWindow;
        logo.MouseDown += DragWindow;
        subtitle.MouseDown += DragWindow;
    }

    // This method is intentionally present: it fixes the previous build error.
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312 && m.WParam == (IntPtr)1)
        {
            menuVisible = !menuVisible;
            if (menuVisible) { Show(); WindowState = FormWindowState.Normal; Activate(); }
            else Hide();
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        NativeMethods.UnregisterHotKey(Handle, 1);
        base.OnFormClosed(e);
    }

    private static Image? LoadCatBackground()
    {
        const string resourceName = "KITOREDUX.Assets.cat-background.png";
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream is null) return null;
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        memory.Position = 0;
        using var image = Image.FromStream(memory);
        return new Bitmap(image);
    }

    private void SelectTab(string tab)
    {
        pageTitle.Text = tab;
        foreach (var pair in navButtons)
            pair.Value.BackColor = pair.Key == tab ? Color.FromArgb(105, 61, 150) : Color.FromArgb(35, 28, 50);

        foreach (Control control in contentPanel.Controls.Cast<Control>().ToArray())
            if (!ReferenceEquals(control, pageTitle)) control.Dispose();

        var description = tab switch
        {
            "Главная" => "Добро пожаловать в KITOREDUX.\nЭто отдельное визуальное окно настроек.",
            "Звуки" => "Раздел звуковых настроек интерфейса.\nПараметры пока демонстрационные.",
            "Мир" => "Раздел настроек отображения мира.\nПараметры пока демонстрационные.",
            "Визуал" => "Настройки внешнего вида самого интерфейса.",
            "Интерфейс" => "Горячая клавиша: F1 — скрыть или показать окно.\nEsc — закрыть приложение.",
            _ => "KITOREDUX — отдельный визуальный overlay.\nНе внедряется в игру, не читает её память и не меняет игровой процесс."
        };
        var text = new Label
        {
            Text = description, AutoSize = true, MaximumSize = new Size(590, 0),
            Location = new Point(32, 92), ForeColor = Color.FromArgb(225, 216, 238),
            Font = new Font("Segoe UI", 12), BackColor = Color.Transparent
        };
        contentPanel.Controls.Add(text);
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        NativeMethods.ReleaseCapture();
        NativeMethods.SendMessage(Handle, 0xA1, (IntPtr)0x2, IntPtr.Zero);
    }
}

internal static class NativeMethods
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    internal static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
