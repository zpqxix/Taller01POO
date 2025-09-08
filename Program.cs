using System;

namespace TallerPOO1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Creamos 5 horas (t1 a t5)
                Time t1 = new Time();                          // 00:00:00.000
                Time t2 = new Time(10);                        // 10:00:00.000
                Time t3 = new Time(2, 30);                     // 02:30:00.000
                Time t4 = new Time(23, 59, 59, 999);           // 23:59:59.999
                Time t5 = new Time(23, 58, 34, 666);           // 23:58:34.666

                Console.WriteLine("=== Horas creadas (t1..t5) ===");
                Console.WriteLine($"t1 = {t1}");
                Console.WriteLine($"t2 = {t2}");
                Console.WriteLine($"t3 = {t3}");
                Console.WriteLine($"t4 = {t4}");
                Console.WriteLine($"t5 = {t5}");

                Console.WriteLine();
                Console.WriteLine("=== Sumar t3 a cada hora (t1..t5) ===");
                Console.WriteLine($"t1 + t3 = {t1.Add(t3)}   (¿Otro día? {t1.IsOtherDay(t3)})");
                Console.WriteLine($"t2 + t3 = {t2.Add(t3)}   (¿Otro día? {t2.IsOtherDay(t3)})");
                Console.WriteLine($"t3 + t3 = {t3.Add(t3)}   (¿Otro día? {t3.IsOtherDay(t3)})");
                Console.WriteLine($"t4 + t3 = {t4.Add(t3)}   (¿Otro día? {t4.IsOtherDay(t3)})");
                Console.WriteLine($"t5 + t3 = {t5.Add(t3)}   (¿Otro día? {t5.IsOtherDay(t3)})");

                Console.WriteLine();
                Console.WriteLine("=== Verificar si cada hora (t1..t5) con t4 pasa al otro día ===");
                Console.WriteLine($"t1 + t4 -> {t1.IsOtherDay(t4)}");
                Console.WriteLine($"t2 + t4 -> {t2.IsOtherDay(t4)}");
                Console.WriteLine($"t3 + t4 -> {t3.IsOtherDay(t4)}");
                Console.WriteLine($"t4 + t4 -> {t4.IsOtherDay(t4)}");
                Console.WriteLine($"t5 + t4 -> {t5.IsOtherDay(t4)}");

                Console.WriteLine();
                Console.WriteLine("=== Conversiones de t5 ===");
                Console.WriteLine($"t5 (ms)      = {t5.ToMilliseconds()}");
                Console.WriteLine($"t5 (seg)     = {t5.ToSeconds()}");
                Console.WriteLine($"t5 (min)     = {t5.ToMinutes()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
