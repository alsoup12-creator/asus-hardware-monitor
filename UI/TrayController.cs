using System.Drawing;
using Forms = System.Windows.Forms;

namespace HardwareUi;

/// <summary>Host owns the tray lifetime and implements hide/exit behavior.</summary>
public sealed class TrayController : IDisposable
{
    private readonly Forms.NotifyIcon icon;
    private readonly Icon? ownedIcon;
    public event Action? ShowRequested;
    public event Action? ExitRequested;
    public TrayController()
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("打开监控", null, (_, _) => ShowRequested?.Invoke());
        menu.Items.Add("退出", null, (_, _) => ExitRequested?.Invoke());
        try { if (!string.IsNullOrEmpty(Environment.ProcessPath)) ownedIcon = Icon.ExtractAssociatedIcon(Environment.ProcessPath); } catch { }
        icon = new Forms.NotifyIcon { Text = "硬件监控", Icon = ownedIcon ?? SystemIcons.Application, ContextMenuStrip = menu, Visible = true };
        icon.DoubleClick += (_, _) => ShowRequested?.Invoke();
    }
    public void Dispose() { icon.Visible = false; icon.ContextMenuStrip?.Dispose(); icon.Dispose(); ownedIcon?.Dispose(); }
}
