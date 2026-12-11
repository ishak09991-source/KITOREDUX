using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KITOREDUX;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OverlayForm());
    }
}

public sealed class OverlayForm : Form
{
    [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
    [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    private const int HOTKEY_ID = 1;
    private const int WM_HOTKEY = 0x0312;
    private const uint VK_F1 = 0x70;

    private readonly Color bg = Color.FromArgb(17, 14, 27);
    private readonly Color panel = Color.FromArgb(29, 23, 45);
    private readonly Color purple = Color.FromArgb(158, 95, 255);
    private readonly Panel content = new();
    private readonly Label pageTitle = new();
    private string currentTab = "Визуал";
    private bool hotkeyRegistered;

    public OverlayForm()
    {
        Text = "KITOREDUX";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(780, 520);
        MinimumSize = new Size(650, 430);
        FormBorderStyle = FormBorderStyle.None;
        TopMost = true;
        BackColor = bg;
        BackgroundImage = LoadCatBackground();
        BackgroundImageLayout = ImageLayout.Zoom;
        Opacity = 0.96;
        ShowInTaskbar = true;
        KeyPreview = true;

        var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(22, 17, 34) };
        header.MouseDown += DragWindow;
        var brand = new Label { Text = "KITOREDUX", ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold), AutoSize = true, Location = new Point(20, 14) };
        brand.MouseDown += DragWindow;
        var subtitle = new Label { Text = "OVERLAY  •  v1.0", ForeColor = Color.FromArgb(170, 155, 195), Font = new Font("Segoe UI", 8), AutoSize = true, Location = new Point(155, 23) };
        subtitle.MouseDown += DragWindow;
        var close = new Button { Text = "×", ForeColor = Color.White, BackColor = Color.FromArgb(65, 36, 82), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 15), Size = new Size(42, 34), Location = new Point(Width - 58, 12), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        close.FlatAppearance.BorderSize = 0;
        close.Click += (_, _) => Close();
        header.Controls.AddRange(new Control[] { brand, subtitle, close });

        var sidebar = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 172, FlowDirection = FlowDirection.TopDown, Padding = new Padding(12, 18, 8, 8), BackColor = Color.FromArgb(22, 17, 34), WrapContents = false };
        foreach (var tab in new[] { "Звуки", "Мир", "Визуал", "Интерфейс", "О проекте" })
        {
            var b = new Button { Text = tab, Width = 145, Height = 42, Margin = new Padding(0, 0, 0, 9), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = panel, Font = new Font("Segoe UI", 10) };
            b.FlatAppearance.BorderColor = Color.FromArgb(62, 47, 86);
            b.Click += (_, _) => ShowTab(tab);
            sidebar.Controls.Add(b);
        }

        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(24);
        content.BackColor = Color.Transparent;
        pageTitle.Text = currentTab;
        pageTitle.ForeColor = Color.White;
        pageTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        pageTitle.AutoSize = true;
        pageTitle.Location = new Point(24, 22);
        content.Controls.Add(pageTitle);

        Controls.Add(content);
        Controls.Add(sidebar);
        Controls.Add(header);
        ShowTab(currentTab);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        hotkeyRegistered = RegisterHotKey(Handle, HOTKEY_ID, 0, VK_F1);
        if (!hotkeyRegistered)
            MessageBox.Show("Не удалось зарегистрировать F1. Возможно, клавиша уже занята другой программой.", "KITOREDUX", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
        {
            Visible = !Visible;
            if (Visible) { TopMost = true; Activate(); }
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (hotkeyRegistered) UnregisterHotKey(Handle, HOTKEY_ID);
        base.OnFormClosed(e);
    }

    private void ShowTab(string tab)
    {
        currentTab = tab;
        content.Controls.Clear();
        pageTitle.Text = tab;
        content.Controls.Add(pageTitle);

        if (tab == "О проекте")
        {
            AddInfo("KITOREDUX Overlay", "Версия 1.0\nОтдельное окно поверх других приложений.\nГорячая клавиша: F1 — показать / скрыть.\n\nМеню не подключается к игровому процессу и не меняет его.");
            return;
        }

        string[] lines = tab switch
        {
            "Звуки" => new[] { "Звуковые уведомления", "Звук интерфейса", "Тихий режим" },
            "Мир" => new[] { "Оформление раздела мира", "Показывать подсказки", "Компактный вид" },
            "Визуал" => new[] { "Анимация интерфейса", "Подсветка активной вкладки", "Полупрозрачное окно" },
            _ => new[] { "Запуск вместе с Windows", "Запоминать положение окна", "Показывать подсказку F1" }
        };

        int y = 95;
        foreach (var line in lines)
        {
            var row = new Panel { Location = new Point(24, y), Size = new Size(Math.Max(360, content.ClientSize.Width - 65), 58), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = panel };
            var label = new Label { Text = line, ForeColor = Color.White, Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(16, 18) };
            var toggle = new CheckBox { Text = "Вкл.", ForeColor = Color.FromArgb(205, 190, 230), AutoSize = true, Checked = true, Location = new Point(row.Width - 78, 18), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            row.Controls.Add(label);
            row.Controls.Add(toggle);
            content.Controls.Add(row);
            y += 70;
        }
        var note = new Label { Text = "Это настройки внешнего интерфейса KITOREDUX.", ForeColor = Color.FromArgb(160, 145, 185), Font = new Font("Segoe UI", 9), AutoSize = true, Location = new Point(24, y + 6) };
        content.Controls.Add(note);
    }

    private void AddInfo(string title, string body)
    {
        var card = new Panel { Location = new Point(24, 95), Size = new Size(Math.Max(360, content.ClientSize.Width - 65), 230), BackColor = panel, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var h = new Label { Text = title, ForeColor = Color.FromArgb(190, 150, 255), Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Location = new Point(18, 18) };
        var t = new Label { Text = body, ForeColor = Color.White, Font = new Font("Segoe UI", 10), AutoSize = true, Location = new Point(18, 58) };
        card.Controls.Add(h); card.Controls.Add(t); content.Controls.Add(card);
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
    }
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
