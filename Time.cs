using System;

namespace TallerPOO1
{
    public class Time
    {
        private int horas;
        private int minutos;
        private int segundos;
        private int milisegundos;

        // Constructor sin parámetros
        public Time() : this(0, 0, 0, 0) { }

        // Constructor con horas
        public Time(int h) : this(h, 0, 0, 0) { }

        // Constructor con horas y minutos
        public Time(int h, int m) : this(h, m, 0, 0) { }

        // Constructor con horas, minutos y segundos
        public Time(int h, int m, int s) : this(h, m, s, 0) { }

        // Constructor con horas, minutos, segundos y milisegundos
        public Time(int h, int m, int s, int ms)
        {
            ValidarRangos(h, m, s, ms);

            horas = h;
            minutos = m;
            segundos = s;
            milisegundos = ms;
        }

        private static void ValidarRangos(int h, int m, int s, int ms)
        {
            if (h < 0 || h > 23) throw new ArgumentOutOfRangeException(nameof(h), "Horas válidas: 0..23");
            if (m < 0 || m > 59) throw new ArgumentOutOfRangeException(nameof(m), "Minutos válidos: 0..59");
            if (s < 0 || s > 59) throw new ArgumentOutOfRangeException(nameof(s), "Segundos válidos: 0..59");
            if (ms < 0 || ms > 999) throw new ArgumentOutOfRangeException(nameof(ms), "Milisegundos válidos: 0..999");
        }

        // Mostrar en formato hh:mm:ss.fff AM/PM
        public override string ToString()
        {
            var dt = new DateTime(1, 1, 1, horas, minutos, segundos, milisegundos);
            return dt.ToString("hh:mm:ss.fff tt");
        }

        public long ToMilliseconds()
        {
            return (long)horas * 3600000 + (long)minutos * 60000 + (long)segundos * 1000 + milisegundos;
        }

        public long ToSeconds()
        {
            return (long)horas * 3600 + (long)minutos * 60 + segundos;
        }

        public long ToMinutes()
        {
            return (long)horas * 60 + minutos;
        }

        // Verifica si la suma de dos tiempos se pasa al siguiente día
        public bool IsOtherDay(Time t)
        {
            const long MsPorDia = 24L * 3600 * 1000;
            long totalMs = this.ToMilliseconds() + t.ToMilliseconds();
            return totalMs >= MsPorDia;
        }

        // Suma dos tiempos y devuelve un nuevo objeto (mod 24h)
        public Time Add(Time t)
        {
            const long MsPorDia = 24L * 3600 * 1000;
            long totalMs = (this.ToMilliseconds() + t.ToMilliseconds()) % MsPorDia;

            int h = (int)(totalMs / 3600000);
            totalMs %= 3600000;

            int m = (int)(totalMs / 60000);
            totalMs %= 60000;

            int s = (int)(totalMs / 1000);
            int ms = (int)(totalMs % 1000);

            return new Time(h, m, s, ms);
        }
    }
}
