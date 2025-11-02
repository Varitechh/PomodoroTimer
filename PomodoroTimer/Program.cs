// ==========================================================
// =================  POMODORO TIMER v1.0  ==================
// ==========================================================
// Yapımcı : Emir Var
// Açıklama: Basit bir konsol tabanlı Pomodoro zamanlayıcısı.
// ==========================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PomodoroTimer
{
    internal class Program
    {
        static int calismaSaniye, molaSaniye, pomodoroSayisi, tamamlananPomodoro;
        static string calismaSaniyeK ,pomodoroSayisiK ,molaSaniyeK;
        static void Main(string[] args)
        {
            VeriAl();
            Console.Clear();
            Pomodorolar();
        }

        static void VeriAl()
        {
            Console.WriteLine("Pomodoro Timer'a Hoşgeldiniz!");
            do
            {
                Console.WriteLine("Lütfen çalışma süresini (dakika) giriniz:");
                calismaSaniyeK = Console.ReadLine();
            } while (!int.TryParse(calismaSaniyeK, out calismaSaniye) || calismaSaniye <= 0);
            calismaSaniye *= 60;

            do
            {
                Console.WriteLine("Lütfen mola süresini (dakika) giriniz:");
                molaSaniyeK = Console.ReadLine();
            } while (!int.TryParse(molaSaniyeK, out molaSaniye) || molaSaniye < 0);
            molaSaniye *= 60;

            do
            {
                Console.WriteLine("Lütfen kaç pomodoro yapmak istediğinizi giriniz:");
                pomodoroSayisiK = Console.ReadLine();
            } while (!int.TryParse(pomodoroSayisiK, out pomodoroSayisi) || pomodoroSayisi <= 0);
        }


        static void Pomodorolar()
        {
            while (tamamlananPomodoro < pomodoroSayisi)
            {
                GeriSayim(calismaSaniye, "Kalan çalışma süresi");
                tamamlananPomodoro++;
                Console.Beep(1000, 700);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nPomodoro {tamamlananPomodoro}/{pomodoroSayisi} tamamlandı! . Mola Başladı!");
                Console.ResetColor();

                GeriSayim(molaSaniye, "Kalan mola süresi");
                Console.Beep(600, 400);

                if (tamamlananPomodoro == pomodoroSayisi)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Tüm pomodorolar tamamlandı! Harika bir iş çıkardınız!");
                    Console.ResetColor();
                    Console.Beep(400, 1200);
                    Console.WriteLine("Kapatmak için bir tuşa basın...");
                    Console.ReadKey();
                    break;
                }
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nMola bitti! Yeni pomodoro birazdan başlayacak"); 
                GeriSayim(5, "Başlıyor!");
                Console.ResetColor();
                Console.Clear();
            }
        }


        private static void GeriSayim(int kalan, string mesaj)
        {
            while (kalan > 0)
            {
                int dakika = kalan / 60;
                int saniye = kalan % 60;
                Console.Write($"\r{mesaj}: {dakika:D2}:{saniye:D2}        ");
                Thread.Sleep(1000);
                kalan--;
            }
            Console.Write($"\r{mesaj} BİTTİ!     \n");
        }
    }
}
