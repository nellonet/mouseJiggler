using System;
using System.Runtime.InteropServices;
using System.Threading;

class MouseClickSimulator1
{
    [DllImport("user32.dll")]
    static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;

    struct POINT
    {
        public int X;
        public int Y;
    }

    static void Main()
    {
        Console.WriteLine("Mouse Click Simulator avviato. Ctrl+C per uscire.");

        GetCursorPos(out POINT lastPos);
        DateTime lastMovementTime = DateTime.Now;


        // Ottieni l'ora corrente
        TimeSpan oraCorrente = DateTime.Now.TimeOfDay;

        // Definisci l'intervallo di tempo consentito
        TimeSpan oraInizio = new TimeSpan(9, 0, 0);  // 09:00
        TimeSpan oraFine = new TimeSpan(20, 0, 0);   // 20:00

        // Verifica se l'orario è nell'intervallo
        if (oraCorrente >= oraInizio && oraCorrente <= oraFine)
        {
            while (true)
            {
                GetCursorPos(out POINT currentPos);

                if (currentPos.X != lastPos.X || currentPos.Y != lastPos.Y)
                {
                    lastPos = currentPos;
                    lastMovementTime = DateTime.Now;
                }
                else
                {
                    TimeSpan inactivity = DateTime.Now - lastMovementTime;
                    if (inactivity.TotalSeconds >= 180)
                    {
                        // Sposta il cursore nell'angolo in alto a sinistra
                        Console.WriteLine($"Sposto il mouse.");
                        SetCursorPos(0, 0);

                        // Simula clic sinistro
                        mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)currentPos.X, (uint)currentPos.Y, 0, UIntPtr.Zero);
                        Thread.Sleep(50);
                        mouse_event(MOUSEEVENTF_LEFTUP, (uint)currentPos.X, (uint)currentPos.Y, 0, UIntPtr.Zero);

                        Console.WriteLine($"Clic simulato alle {DateTime.Now:T} dopo {inactivity.TotalSeconds:F0} secondi di inattività.");
                        lastMovementTime = DateTime.Now;
                    }
                }

                Thread.Sleep(1000); // Controlla ogni secondo
            }
        }
        else
        {
            Console.WriteLine($"Clic simulato alle {DateTime.Now:T};" +
            $" fuori dall'intervallo di tempo consentito (09:00-20:00).");
        }
    }
}
