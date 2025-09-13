using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

public class NightFilter : Form
{
    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    static extern int SetLayeredWindowAttributes(IntPtr hwnd, int crKey, byte bAlpha, int dwFlags);

    const int WS_EX_TRANSPARENT = 0x20;
    const int GWL_EXSTYLE = -20;
    const int LWA_ALPHA = 1;

    public NightFilter()
    {
        this.WindowState = FormWindowState.Maximized;
        this.FormBorderStyle = FormBorderStyle.None;
        this.ShowInTaskbar = false;
        this.TopMost = true;

        this.BackColor = Color.Orange;
        this.Opacity = 0.15;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        int extendedStyle = GetWindowLong(this.Handle, GWL_EXSTYLE);
        SetWindowLong(this.Handle, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT);

    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new NightFilter());
    }
}