using System;
using System.IO;

class DebugFolderSync
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        string baseSource = @"\\10.40.7.58\SharedData";
        string targetBase = @"C:\Abak";

        Console.WriteLine("DebugFolderSync started...");

        try
        {
            for (int i = 1; i <= 10; i++)
            {
                string kassa = "Kassa" + i.ToString("00");

                string kassaPath = Path.Combine(baseSource, kassa);
                string sourceDebug = Path.Combine(kassaPath, "debug");
                string doneFile = Path.Combine(kassaPath, "done.ok");

                string targetDebug = Path.Combine(targetBase, "debug");

                // Debug yoxdursa keç
                if (!Directory.Exists(sourceDebug))
                    continue;

                // Əgər artıq done.ok varsa → keç
                if (File.Exists(doneFile))
                {
                    Console.WriteLine($"⏭ {kassa} artıq emal olunub (done.ok var)");
                    continue;
                }

                Console.WriteLine($"📂 Debug tapıldı: {sourceDebug}");

                // Target debug varsa sil
                if (Directory.Exists(targetDebug))
                {
                    Directory.Delete(targetDebug, true);
                }

                CopyDirectory(sourceDebug, targetDebug);

                // done.ok yarat
                File.WriteAllText(doneFile, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                Console.WriteLine($"✅ Debug kopyalandı və done.ok yaradıldı ({kassa})");
                return;
            }

            Console.WriteLine("⚠️ Emal ediləcək debug tapılmadı");
        }
        catch (Exception ex)
        {
            Console.WriteLine("❌ ERROR:");
            Console.WriteLine(ex.ToString());
        }

        Console.WriteLine("Finished.");
    }

    static void CopyDirectory(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(file));
            File.Copy(file, dest, true);
        }

        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(dir));
            CopyDirectory(dir, dest);
        }
    }
}
