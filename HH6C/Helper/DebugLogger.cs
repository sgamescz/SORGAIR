using System;
using System.Collections.Generic;

namespace WpfApp6.Helper
{
    /// <summary>
    /// Kategorie pro podmíněné logování
    /// </summary>
    public enum DebugCategory
    {
        SQL,
        LED_CLOCK,
        VARIABLES,
        GENERAL,
        TIMER,
        AUDIO,
        SERIAL_PORT,
        HARDWARE,
        PLAYER,
        ROUND,
        SCORE,
        CONTEST,
        TEAM
    }

    /// <summary>
    /// Statická třída pro podmíněné logování podle kategorií
    /// </summary>
    public static class DebugLogger
    {
        // Slovník pro povolení/zakázání jednotlivých kategorií (1 = povoleno, 0 = zakázáno)
        private static Dictionary<DebugCategory, bool> _debugFlags = new Dictionary<DebugCategory, bool>
        {
            { DebugCategory.SQL, false },
            { DebugCategory.LED_CLOCK, true },  // Aktuálně povoleno pouze LED_CLOCK
            { DebugCategory.VARIABLES, false },
            { DebugCategory.GENERAL, false },
            { DebugCategory.TIMER, false },
            { DebugCategory.AUDIO, false },
            { DebugCategory.SERIAL_PORT, false },
            { DebugCategory.HARDWARE, false },
            { DebugCategory.PLAYER, false },
            { DebugCategory.ROUND, false },
            { DebugCategory.SCORE, false },
            { DebugCategory.CONTEST, false },
            { DebugCategory.TEAM, false }
        };

        /// <summary>
        /// Zapne debug pro danou kategorii
        /// </summary>
        public static void Enable(DebugCategory category)
        {
            _debugFlags[category] = true;
        }

        /// <summary>
        /// Vypne debug pro danou kategorii
        /// </summary>
        public static void Disable(DebugCategory category)
        {
            _debugFlags[category] = false;
        }

        /// <summary>
        /// Zapne debug pro více kategorií najednou
        /// </summary>
        public static void EnableMultiple(params DebugCategory[] categories)
        {
            foreach (var category in categories)
            {
                _debugFlags[category] = true;
            }
        }

        /// <summary>
        /// Vypne debug pro více kategorií najednou
        /// </summary>
        public static void DisableMultiple(params DebugCategory[] categories)
        {
            foreach (var category in categories)
            {
                _debugFlags[category] = false;
            }
        }

        /// <summary>
        /// Vypne všechny debug kategorie
        /// </summary>
        public static void DisableAll()
        {
            var keys = new List<DebugCategory>(_debugFlags.Keys);
            foreach (var key in keys)
            {
                _debugFlags[key] = false;
            }
        }

        /// <summary>
        /// Zapne všechny debug kategorie
        /// </summary>
        public static void EnableAll()
        {
            var keys = new List<DebugCategory>(_debugFlags.Keys);
            foreach (var key in keys)
            {
                _debugFlags[key] = true;
            }
        }

        /// <summary>
        /// Zkontroluje, zda je daná kategorie povolená
        /// </summary>
        public static bool IsEnabled(DebugCategory category)
        {
            return _debugFlags.ContainsKey(category) && _debugFlags[category];
        }

        /// <summary>
        /// Vypíše zprávu, pokud je daná kategorie povolená
        /// </summary>
        public static void Log(DebugCategory category, string message)
        {
            if (IsEnabled(category))
            {
                Console.WriteLine($"[{category}] {message}");
            }
        }

        /// <summary>
        /// Vypíše zprávu s formatováním, pokud je daná kategorie povolená
        /// </summary>
        public static void Log(DebugCategory category, string format, params object[] args)
        {
            if (IsEnabled(category))
            {
                Console.WriteLine($"[{category}] {string.Format(format, args)}");
            }
        }

        /// <summary>
        /// Vypíše zprávu bez prefixu kategorie, pokud je daná kategorie povolená
        /// </summary>
        public static void LogRaw(DebugCategory category, string message)
        {
            if (IsEnabled(category))
            {
                Console.WriteLine(message);
            }
        }
    }
}
