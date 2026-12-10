using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using ELibrary.App;

namespace Capturi;

/// <summary>
/// Deschide o fereastra a aplicatiei, asteapta sa se incarce si o salveaza ca PNG.
/// </summary>
static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Utilizare: Capturi <fereastra> <fisier.png>");
            return 1;
        }
        ApplicationConfiguration.Initialize();
        AppCulture.Apply();
        var (form, actiune) = Ferestre.Creeaza(args[0]);
        Salveaza(form, actiune, args[1]);
        return 0;
    }

    // fereastra se afiseaza normal, se asteapta incarcarea datelor, apoi se copiaza
    // cu PrintWindow (inclusiv bara de titlu desenata de Windows)
    static void Salveaza(Form form, Action<Form>? actiune, string fisier)
    {
        form.StartPosition = FormStartPosition.CenterScreen;
        form.ShowInTaskbar = false;
        form.Show();
        var start = DateTime.Now;
        while (DateTime.Now - start < TimeSpan.FromSeconds(20) && !Ferestre.EsteGata(form, DateTime.Now - start))
        {
            Application.DoEvents();
            Thread.Sleep(50);
        }
        actiune?.Invoke(form);
        for (int i = 0; i < 20; i++) { Application.DoEvents(); Thread.Sleep(25); }

        using var bmp = new Bitmap(form.Width, form.Height);
        using (var g = Graphics.FromImage(bmp))
        {
            IntPtr hdc = g.GetHdc();
            bool ok = PrintWindow(form.Handle, hdc, 2);   // PW_RENDERFULLCONTENT
            g.ReleaseHdc(hdc);
            if (!ok) form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
        }
        // in Windows 10/11 fereastra are margini invizibile (pentru redimensionare):
        // pastram doar cadrul vizibil, dat de DWM
        Rectangle vizibil = new(0, 0, bmp.Width, bmp.Height);
        if (GetWindowRect(form.Handle, out RECT w) &&
            DwmGetWindowAttribute(form.Handle, 9, out RECT f, Marshal.SizeOf<RECT>()) == 0)   // DWMWA_EXTENDED_FRAME_BOUNDS
        {
            vizibil = new Rectangle(f.Left - w.Left, f.Top - w.Top, f.Right - f.Left, f.Bottom - f.Top);
        }
        using var final = bmp.Clone(vizibil, bmp.PixelFormat);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(fisier))!);
        final.Save(fisier, ImageFormat.Png);
        Console.WriteLine($"{fisier}: {final.Width}x{final.Height}");
        form.Hide();
        form.Dispose();
    }

    [DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr hwnd, IntPtr hdc, uint flags);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

    [DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out RECT value, int size);

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int Left, Top, Right, Bottom; }
}
