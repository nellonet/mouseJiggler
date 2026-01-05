using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Timers;

class MouseClickSimulator
{
    // -------------------- API WINDOWS --------------------
    [DllImport("user32.dll")]
    static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

    [DllImport("user32.dll")]
    private static extern IntPtr SetWindowsHookEx(int idHook, Delegate lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll")]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetModuleHandle(string lpModuleName);

    // -------------------- COSTANTI --------------------
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;

    const int WH_KEYBOARD_LL = 13;
    const int WH_MOUSE_LL = 14;

    const int WM_MOUSEWHEEL = 0x020A;
    const int WM_MOUSEMOVE = 0x0200;

    // -------------------- STRUTTURE --------------------
    struct POINT { public int X; public int Y; }

    // -------------------- VARIABILI GLOBALI --------------------
    static DateTime lastMovementTime = DateTime.Now;

    private static IntPtr _keyboardHookID = IntPtr.Zero;
    private static IntPtr _mouseHookID = IntPtr.Zero;

    private static LowLevelKeyboardProc _keyboardProc = KeyboardHookCallback;
    private static LowLevelMouseProc _mouseProc = MouseHookCallback;

    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
    private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

    private static System.Timers.Timer timer;

    // -------------------- MAIN --------------------
    static void Main1()
    {
        Console.WriteLine("Mouse Click Simulator avviato. Ctrl+C per uscire.");

        // Attiva hook tastiera
        _keyboardHookID = SetHook(WH_KEYBOARD_LL, _keyboardProc);

        // Attiva hook mouse (inclusa rotellina)
        _mouseHookID = SetHook(WH_MOUSE_LL, _mouseProc);

        // Timer leggerissimo
        timer = new System.Timers.Timer(1000); // ogni 1 secondo
        timer.Elapsed += ControllaInattivita;
        timer.Start();

        // Message loop necessario per gli hook
      //  System.Windows.Forms.Application.Run();

        // Cleanup
        UnhookWindowsHookEx(_keyboardHookID);
        UnhookWindowsHookEx(_mouseHookID);
    }

    // -------------------- CONTROLLO INATTIVITÀ --------------------
    private static void ControllaInattivita(object sender, ElapsedEventArgs e)
    {
        TimeSpan oraCorrente = DateTime.Now.TimeOfDay;
        TimeSpan oraInizio = new TimeSpan(9, 0, 0);
        TimeSpan oraFine = new TimeSpan(20, 0, 0);

        if (oraCorrente < oraInizio || oraCorrente > oraFine)
            return;

        TimeSpan inactivity = DateTime.Now - lastMovementTime;

        if (inactivity.TotalSeconds >= 180)
        {
            Console.WriteLine("Sposto il mouse.");
            SetCursorPos(0, 0);

            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);

            Console.WriteLine($"Clic simulato alle {DateTime.Now:T} dopo {inactivity.TotalSeconds:F0} secondi di inattività.");
            lastMovementTime = DateTime.Now;
        }
    }

    // -------------------- HOOK TASTIERA --------------------
    private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
            lastMovementTime = DateTime.Now;

        return CallNextHookEx(_keyboardHookID, nCode, wParam, lParam);
    }

    // -------------------- HOOK MOUSE (INCLUSA ROTELLINA) --------------------
    private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            int msg = wParam.ToInt32();

            if (msg == WM_MOUSEWHEEL || msg == WM_MOUSEMOVE)
                lastMovementTime = DateTime.Now;
        }

        return CallNextHookEx(_mouseHookID, nCode, wParam, lParam);
    }

    // -------------------- FUNZIONE GENERICA PER ATTIVARE HOOK --------------------
    private static IntPtr SetHook(int idHook, Delegate proc)
    {
        using (Process curProcess = Process.GetCurrentProcess())
        using (ProcessModule curModule = curProcess.MainModule)
        {
            return SetWindowsHookEx(idHook, proc,
                GetModuleHandle(curModule.ModuleName), 0);
        }
    }
}
