using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class AutoClickerForm : Form
{
    [DllImport("user32.dll")]
    static extern void mouse_event(uint flags, int dx, int dy, uint data, UIntPtr extra);
    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    const int HotkeyId = 1;
    const int WM_HOTKEY = 0x0312;
    const uint MOD_NOREPEAT = 0x4000;
    const int StartDelaySeconds = 3;

    readonly NumericUpDown interval = new NumericUpDown();
    readonly NumericUpDown repeat = new NumericUpDown();
    readonly ComboBox button = new ComboBox();
    readonly ComboBox clickType = new ComboBox();
    readonly Button toggle = new Button();
    readonly Label status = new Label();
    readonly Timer clickTimer = new Timer();
    readonly Timer countdownTimer = new Timer();

    int countdown;
    int clicksDone;
    bool running;

    public AutoClickerForm()
    {
        Text = "Auto Clicker";
        Font = new Font("Segoe UI", 9F);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(280, 230);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;

        AddRow("Interval (ms)", interval, 15);
        AddRow("Mouse button", button, 50);
        AddRow("Click type", clickType, 85);
        AddRow("Repeat (0 = forever)", repeat, 120);

        interval.Minimum = 20;
        interval.Maximum = 3600000;
        interval.Value = 100;
        repeat.Maximum = 1000000;

        button.DropDownStyle = ComboBoxStyle.DropDownList;
        button.Items.AddRange(new object[] { "Left", "Right", "Middle" });
        button.SelectedIndex = 0;
        clickType.DropDownStyle = ComboBoxStyle.DropDownList;
        clickType.Items.AddRange(new object[] { "Single", "Double" });
        clickType.SelectedIndex = 0;

        toggle.SetBounds(15, 160, 250, 32);
        toggle.Text = "Start (F6)";
        toggle.Click += delegate { if (running) Stop(); else Start(true); };
        Controls.Add(toggle);

        status.SetBounds(15, 200, 250, 20);
        status.TextAlign = ContentAlignment.MiddleCenter;
        status.Text = "Stopped";
        Controls.Add(status);

        clickTimer.Tick += delegate { DoClick(); };
        countdownTimer.Interval = 1000;
        countdownTimer.Tick += delegate
        {
            countdown--;
            if (countdown > 0) { ShowCountdown(); return; }
            countdownTimer.Stop();
            BeginClicking();
        };
    }

    void AddRow(string text, Control input, int top)
    {
        Label label = new Label();
        label.Text = text;
        label.SetBounds(15, top + 3, 130, 20);
        input.SetBounds(150, top, 115, 24);
        Controls.Add(label);
        Controls.Add(input);
    }

    // Starting from the button waits a few seconds so you can move the mouse
    // to the target; the hotkey starts immediately.
    void Start(bool delayed)
    {
        running = true;
        clicksDone = 0;
        toggle.Text = "Stop (F6)";
        SetInputsEnabled(false);
        if (delayed)
        {
            countdown = StartDelaySeconds;
            ShowCountdown();
            countdownTimer.Start();
        }
        else BeginClicking();
    }

    void ShowCountdown()
    {
        status.Text = "Starting in " + countdown + "... move to your target";
    }

    void BeginClicking()
    {
        status.Text = "Clicking - press F6 to stop";
        clickTimer.Interval = (int)interval.Value;
        clickTimer.Start();
    }

    void Stop()
    {
        running = false;
        countdownTimer.Stop();
        clickTimer.Stop();
        toggle.Text = "Start (F6)";
        SetInputsEnabled(true);
        status.Text = "Stopped after " + clicksDone + " clicks";
    }

    void SetInputsEnabled(bool enabled)
    {
        interval.Enabled = button.Enabled = clickType.Enabled = repeat.Enabled = enabled;
    }

    void DoClick()
    {
        uint down, up;
        switch (button.SelectedIndex)
        {
            case 1: down = 0x0008; up = 0x0010; break;  // right
            case 2: down = 0x0020; up = 0x0040; break;  // middle
            default: down = 0x0002; up = 0x0004; break; // left
        }

        int times = clickType.SelectedIndex == 1 ? 2 : 1;
        for (int i = 0; i < times; i++)
        {
            mouse_event(down, 0, 0, 0, UIntPtr.Zero);
            mouse_event(up, 0, 0, 0, UIntPtr.Zero);
        }

        // A double click counts as one repetition.
        clicksDone++;
        if (repeat.Value > 0 && clicksDone >= repeat.Value) Stop();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (!RegisterHotKey(Handle, HotkeyId, MOD_NOREPEAT, (uint)Keys.F6))
            status.Text = "F6 is in use by another app";
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterHotKey(Handle, HotkeyId);
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
        {
            if (running) Stop(); else Start(false);
        }
        base.WndProc(ref m);
    }

    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();

    [STAThread]
    static void Main()
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        Application.Run(new AutoClickerForm());
    }
}
