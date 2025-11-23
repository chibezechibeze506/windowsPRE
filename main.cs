using System.Runtime.InteropServices;
using System.Windows.Forms;
using System;
class MinimizeALL{
[DllImport("user32.dll")]
public static extern IntPtr FindWindow(string lpClassName,string lpWindowName);
[DllImport("user32.dll")]
public static extern IntPtr SendMessage(IntPtr hWnd,Int32 Msg,IntPtr wParam,IntPtr lParam);
public const int WM_COMMAND = 0x111;
public const int MIN_ALL = 419;
public const int MIN_ALL_UNDO = 416;
public static void Main(){
//Form f = new Form();
//f.Text="marccc";
//Application.Run(f);
IntPtr lHwnd = FindWindow("Shell_TrayWnd",null);
SendMessage(lHwnd,WM_COMMAND,(IntPtr)MIN_ALL,IntPtr.Zero);
System.Threading.Thread.Sleep(2000);
//SendMessage(lHwnd,WM_COMMAND,(IntPtr)MIN_ALL_UNDO,IntPtr.Zero);
ShellExecute("wikipedia.org");
}

}