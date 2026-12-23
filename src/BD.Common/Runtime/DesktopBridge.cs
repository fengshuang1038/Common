namespace System.Runtime;

public abstract class DesktopBridge
{
    protected DesktopBridge() => throw new NotSupportedException();

    /// <summary>
    /// 指示当前应用程序是否正在通过 Desktop Bridge 运行在 UWP 上。
    /// <para></para>
    /// 本工具为纯 Win32 桌面应用，不使用 MSIX/UWP 打包，也不存在 UWP 激活路径，因此恒为 <see langword="false"/>。
    /// </summary>
    public static bool IsRunningAsUwp => false;
}