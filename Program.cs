using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ControllerForm());
    }
}

public class ControllerForm : Form
{
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    const uint KEYUP = 0x0002;
    const byte W = 0x57, A = 0x41, S = 0x53, D = 0x44;
    bool autoWalk = false;
    System.Windows.Forms.Timer? walkTimer;
    Label status = new() { AutoSize = true, ForeColor = Color.DarkSlateBlue, Text = "الحالة: متوقف" };

    public ControllerForm()
    {
        Text = "Kareem El Sayed — MSI Walk Controller";
        ClientSize = new Size(480, 390);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(13, 21, 35);
        ForeColor = Color.White;

        var title = new Label { Text = "KAREEM EL SAYED AI", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.Aqua, AutoSize = true, Location = new Point(24, 18) };
        var info = new Label { Text = "1) افتحي MSI App Player وشغّلي اللعبة.\n2) اضغطي داخل نافذة المحاكي لتصبح هي النشطة.\n3) استخدمي أزرار الحركة هنا.", AutoSize = true, Location = new Point(26, 65), ForeColor = Color.Gainsboro };
        Controls.Add(title); Controls.Add(info);

        AddButton("W  ↑", 185, 145, () => Tap(W));
        AddButton("A  ←", 95, 205, () => Tap(A));
        AddButton("S  ↓", 185, 205, () => Tap(S));
        AddButton("D  →", 275, 205, () => Tap(D));

        var start = new Button { Text = "بدء المشي المستمر (W)", Location = new Point(25, 275), Size = new Size(205, 42), BackColor = Color.Teal, ForeColor = Color.White };
        start.Click += (_, _) => ToggleWalk();
        Controls.Add(start);

        var stop = new Button { Text = "إيقاف / طوارئ", Location = new Point(245, 275), Size = new Size(205, 42), BackColor = Color.Firebrick, ForeColor = Color.White };
        stop.Click += (_, _) => StopWalk();
        Controls.Add(stop);

        status.Location = new Point(27, 340);
        status.ForeColor = Color.LightSkyBlue;
        Controls.Add(status);

        walkTimer = new System.Windows.Forms.Timer { Interval = 80 };
        walkTimer.Tick += (_, _) => { if (autoWalk) keybd_event(W, 0, 0, UIntPtr.Zero); };

        FormClosing += (_, _) => StopWalk();
        Deactivate += (_, _) => { /* Keep movement state explicit; use Stop for safety. */ };
    }

    void AddButton(string text, int x, int y, Action action)
    {
        var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(75, 48), BackColor = Color.FromArgb(35, 55, 80), ForeColor = Color.White };
        b.Click += (_, _) => { StopWalk(); action(); status.Text = "الحالة: تم إرسال ضغطة " + text; };
        Controls.Add(b);
    }

    static void Tap(byte key)
    {
        keybd_event(key, 0, 0, UIntPtr.Zero);
        System.Threading.Thread.Sleep(120);
        keybd_event(key, 0, KEYUP, UIntPtr.Zero);
    }

    void ToggleWalk()
    {
        if (autoWalk) { StopWalk(); return; }
        autoWalk = true;
        keybd_event(W, 0, 0, UIntPtr.Zero);
        walkTimer!.Start();
        status.Text = "الحالة: مشي مستمر — اضغطي إيقاف للتوقف";
    }

    void StopWalk()
    {
        autoWalk = false;
        walkTimer?.Stop();
        keybd_event(W, 0, KEYUP, UIntPtr.Zero);
        keybd_event(A, 0, KEYUP, UIntPtr.Zero);
        keybd_event(S, 0, KEYUP, UIntPtr.Zero);
        keybd_event(D, 0, KEYUP, UIntPtr.Zero);
        if (!IsDisposed) status.Text = "الحالة: متوقف";
    }
}
