using System.Drawing.Drawing2D;
using System.Reflection;
using System.Text.Json;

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

internal sealed class UserConfig
{
    public string Theme { get; set; } = "BlackPurple";
    public string Accent { get; set; } = "Purple";
    public bool ShowCatBackground { get; set; } = true;
    public int WindowOpacity { get; set; } = 100;
    public bool StartVisible { get; set; } = true;
    public bool InterfaceSounds { get; set; } = false;
}

internal sealed class MainForm : Form
{
    private readonly Dictionary<string, Button> navButtons = new();
    private readonly Panel content = new();
    private readonly Label title = new();
    private readonly UserConfig config;
    private bool menuVisible = true;
    private const int HotkeyId = 1;
    private static readonly Color Purple = Color.FromArgb(139, 92, 246);
    private static readonly Color Panel = Color.FromArgb(25, 20, 38);
    private static readonly Color Panel2 = Color.FromArgb(38, 29, 55);

    public MainForm()
    {
        config = LoadConfig();
        Text = "KITOREDUX";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1000, 650);
        MinimumSize = new Size(850, 560);
        FormBorderStyle = FormBorderStyle.None;
        TopMost = true;
        KeyPreview = true;
        BackColor = Panel;
        DoubleBuffered = true;
        Opacity = Math.Clamp(config.WindowOpacity, 60, 100) / 100.0;

        var header = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.FromArgb(22, 17, 34) };
        Controls.Add(header);
        var logo = new Label { Text = "KITOREDUX", AutoSize = true, Location = new Point(24, 15), ForeColor = Color.White, Font = new Font("Segoe UI", 19, FontStyle.Bold) };
        header.Controls.Add(logo);
        var sub = new Label { Text = "BLACK & PURPLE EDITION   •   F1 — SHOW / HIDE", AutoSize = true, Location = new Point(205, 27), ForeColor = Color.FromArgb(177, 157, 205), Font = new Font("Segoe UI", 9) };
        header.Controls.Add(sub);
        var close = MakeHeaderButton("×", 54);
        close.Dock = DockStyle.Right;
        close.Click += (_, _) => Close();
        header.Controls.Add(close);
        var minimize = MakeHeaderButton("—", 48);
        minimize.Dock = DockStyle.Right;
        minimize.Click += (_, _) => Hide();
        header.Controls.Add(minimize);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 205, BackColor = Color.FromArgb(19, 15, 29), Padding = new Padding(13, 20, 13, 12) };
        Controls.Add(sidebar);
        string[] tabs = { "Главная", "Звуки", "Мир", "Визуал", "Интерфейс", "Настройки", "О проекте" };
        int y = 10;
        foreach (var tab in tabs)
        {
            var b = new Button { Text = "   " + tab, Tag = tab, Location = new Point(8, y), Size = new Size(178, 43), FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleLeft, BackColor = tab == "Главная" ? Purple : Panel2, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(87, 58, 128);
            b.Click += (_, _) => SelectTab(tab);
            sidebar.Controls.Add(b);
            navButtons[tab] = b;
            y += 51;
        }
        var footer = new Label { Text = "VERSION 1.0.0\nLOCAL CONFIG", AutoSize = true, Location = new Point(18, 535), ForeColor = Color.FromArgb(130, 113, 154), Font = new Font("Segoe UI", 8) };
        sidebar.Controls.Add(footer);

        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(30);
        content.BackgroundImage = config.ShowCatBackground ? LoadCatBackground() : null;
        content.BackgroundImageLayout = ImageLayout.Stretch;
        content.BackColor = Color.FromArgb(28, 22, 42);
        Controls.Add(content);
        content.BringToFront();
        sidebar.BringToFront();
        header.BringToFront();
        title.AutoSize = true;
        title.Location = new Point(30, 25);
        title.ForeColor = Color.White;
        title.Font = new Font("Segoe UI", 25, FontStyle.Bold);
        content.Controls.Add(title);
        SelectTab("Главная");

        header.MouseDown += DragWindow;
        logo.MouseDown += DragWindow;
        sub.MouseDown += DragWindow;
        Shown += (_, _) => NativeMethods.RegisterHotKey(Handle, HotkeyId, 0, (uint)Keys.F1);
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private static Button MakeHeaderButton(string text, int width)
    {
        var b = new Button { Text = text, Width = width, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Panel2, Font = new Font("Segoe UI", 13, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x0312 && m.WParam == (IntPtr)HotkeyId)
        {
            menuVisible = !menuVisible;
            if (menuVisible) { Show(); WindowState = FormWindowState.Normal; Activate(); }
            else Hide();
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        base.OnFormClosed(e);
    }

    private void SelectTab(string tab)
    {
        title.Text = tab;
        foreach (var pair in navButtons) pair.Value.BackColor = pair.Key == tab ? Purple : Panel2;
        foreach (Control c in content.Controls.Cast<Control>().ToArray()) if (!ReferenceEquals(c, title)) { content.Controls.Remove(c); c.Dispose(); }
        switch (tab)
        {
            case "Главная":
                AddText("Добро пожаловать в KITOREDUX", 88, 14, true);
                AddText("Тёмный интерфейс • фиолетовые акценты • твой кот на фоне", 132, 11);
                AddInfoCard("БЫСТРЫЙ ДОСТУП", "F1  —  показать / скрыть меню\nESC  —  закрыть приложение", 190);
                AddInfoCard("КОНФИГУРАЦИЯ", "Настройки интерфейса сохраняются локально в Config\\config.json", 310);
                break;
            case "Звуки":
                AddText("Звуковые эффекты интерфейса", 92, 13);
                AddToggle("Звуки интерфейса", config.InterfaceSounds, v => { config.InterfaceSounds = v; SaveConfig(); });
                AddText("Пока это настройка интерфейса; игровые звуки приложение не изменяет.", 180, 10);
                break;
            case "Мир":
                AddText("Визуальные параметры окна", 92, 13);
                AddText("Этот раздел управляет только оформлением KITOREDUX.", 137, 10);
                AddToggle("Показывать фон с котом", config.ShowCatBackground, v => { config.ShowCatBackground = v; content.BackgroundImage = v ? LoadCatBackground() : null; SaveConfig(); });
                break;
            case "Визуал":
                AddText("Оформление KITOREDUX", 92, 13);
                AddText("Тема: Black & Purple Edition", 140, 11);
                AddInfoCard("ЦВЕТОВАЯ ПАЛИТРА", "Чёрный фон\nТёмно-фиолетовые панели\nНеоновые фиолетовые акценты", 190);
                break;
            case "Интерфейс":
                AddText("Управление окном", 92, 13);
                AddInfoCard("ГОРЯЧИЕ КЛАВИШИ", "F1  —  показать / скрыть\nESC  —  закрыть приложение", 145);
                AddText("Окно можно перемещать за верхнюю панель.", 270, 10);
                break;
            case "Настройки":
                AddText("Локальные настройки", 92, 13);
                AddText("Файл: Config\\config.json", 140, 11);
                var reset = new Button { Text = "Сбросить настройки", Location = new Point(34, 190), Size = new Size(210, 42), FlatStyle = FlatStyle.Flat, BackColor = Purple, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
                reset.FlatAppearance.BorderSize = 0;
                reset.Click += (_, _) { config.InterfaceSounds = false; config.ShowCatBackground = true; config.WindowOpacity = 100; SaveConfig(); Opacity = 1; content.BackgroundImage = LoadCatBackground(); SelectTab("Настройки"); };
                content.Controls.Add(reset);
                break;
            default:
                AddText("KITOREDUX  •  VERSION 1.0.0", 92, 13);
                AddText("Отдельное визуальное приложение Windows. Не внедряется в игру, не читает память игры и не меняет игровой процесс.", 145, 11);
                break;
        }
    }

    private void AddText(string text, int y, int size, bool bold = false)
    {
        content.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(680, 0), Location = new Point(34, y), ForeColor = Color.FromArgb(235, 226, 246), Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), BackColor = Color.Transparent });
    }

    private void AddInfoCard(string heading, string body, int y)
    {
        var card = new Panel { Location = new Point(32, y), Size = new Size(570, 96), BackColor = Panel };
        var h = new Label { Text = heading, AutoSize = true, Location = new Point(16, 12), ForeColor = Color.FromArgb(194, 160, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        var b = new Label { Text = body, AutoSize = true, Location = new Point(16, 36), ForeColor = Color.White, Font = new Font("Segoe UI", 10) };
        card.Controls.Add(h); card.Controls.Add(b); content.Controls.Add(card);
    }

    private void AddToggle(string label, bool initial, Action<bool> changed)
    {
        var check = new CheckBox { Text = label, Checked = initial, AutoSize = true, Location = new Point(36, 145), ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11) };
        check.CheckedChanged += (_, _) => changed(check.Checked);
        content.Controls.Add(check);
    }

    private static UserConfig LoadConfig()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Config", "config.json");
            if (File.Exists(path)) return JsonSerializer.Deserialize<UserConfig>(File.ReadAllText(path)) ?? new UserConfig();
        }
        catch { }
        return new UserConfig();
    }

    private void SaveConfig()
    {
        try
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "Config");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "config.json"), JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { MessageBox.Show("Не удалось сохранить Config\\config.json", "KITOREDUX", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private static Image? LoadCatBackground()
    {
        const string resourceName = "KITOREDUX.Assets.cat-background.png";
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        if (stream is null) return null;
        using var memory = new MemoryStream(); stream.CopyTo(memory); memory.Position = 0;
        using var image = Image.FromStream(memory); return new Bitmap(image);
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
    [System.Runtime.InteropServices.DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [System.Runtime.InteropServices.DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    [System.Runtime.InteropServices.DllImport("user32.dll")] internal static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32.dll")] internal static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
