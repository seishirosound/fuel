using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace FuelCardTerminal
{
    /// <summary>
    /// Поиск каталога ассетов MYAU. Путь можно задать параметром командной
    /// строки --myau, переменной окружения FUELCARD_MYAU или файлом
    /// myau_path.txt. Если пользовательский каталог не найден, используется
    /// локальная копия MYAU рядом с программой (безопасный fallback).
    /// </summary>
    public static class AssetPaths
    {
        private static string myauRoot;

        public static string OverrideRoot { get; set; }

        public static string MyauRoot
        {
            get
            {
                if (string.IsNullOrEmpty(myauRoot))
                {
                    Resolve();
                }

                return myauRoot;
            }
        }

        public static string MediaDirectory
        {
            get { return Path.Combine(MyauRoot, "media"); }
        }

        public static string HelpDirectory
        {
            get { return Path.Combine(MyauRoot, "help"); }
        }

        public static string ResolutionSource { get; private set; }

        private static void Resolve()
        {
            List<string> candidates = new List<string>();
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string currentDirectory = Environment.CurrentDirectory;
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string myDocuments = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            AddCandidate(candidates, OverrideRoot);

            string envPath = Environment.GetEnvironmentVariable("FUELCARD_MYAU");
            AddCandidate(candidates, envPath);

            string configPath = FindConfigFile(baseDirectory, currentDirectory);
            if (!string.IsNullOrEmpty(configPath))
            {
                try
                {
                    string configured = File.ReadAllLines(configPath)[0];
                    if (!string.IsNullOrWhiteSpace(configured))
                    {
                        configured = configured.Trim().Trim('"');
                        if (!Path.IsPathRooted(configured))
                        {
                            configured = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(configPath), configured));
                        }

                        AddCandidate(candidates, configured);
                    }
                }
                catch
                {
                    // Некорректный файл настройки игнорируется.
                }
            }

            // Основное расположение: папка пользователя MYAU в документах или профиле.
            if (!string.IsNullOrEmpty(myDocuments))
            {
                AddCandidate(candidates, Path.Combine(myDocuments, "MYAU"));
            }

            if (!string.IsNullOrEmpty(userProfile))
            {
                AddCandidate(candidates, Path.Combine(userProfile, "MYAU"));
            }

            AddCandidate(candidates, Path.Combine("C:\\Users", "MYAU"));
            AddCandidate(candidates, Path.Combine("C:\\Users", "MYAU", "MYAU"));
            AddCandidate(candidates, Path.Combine("C:\\Users", "MYAU", "Documents", "MYAU"));

            // Безопасный fallback: локальная папка MYAU рядом с приложением или проектом.
            AddCandidate(candidates, Path.Combine(currentDirectory, "MYAU"));
            AddCandidate(candidates, Path.Combine(baseDirectory, "MYAU"));
            string directory = baseDirectory;
            for (int depth = 0; depth < 7 && !string.IsNullOrEmpty(directory); depth++)
            {
                AddCandidate(candidates, Path.Combine(directory, "MYAU"));
                AddCandidate(candidates, Path.Combine(directory, "src", "MYAU"));
                DirectoryInfo parent = Directory.GetParent(directory);
                directory = parent == null ? null : parent.FullName;
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                string candidate = candidates[i];
                if (!string.IsNullOrEmpty(candidate) &&
                    Directory.Exists(Path.Combine(candidate, "media")) &&
                    Directory.Exists(Path.Combine(candidate, "help")))
                {
                    myauRoot = Path.GetFullPath(candidate);
                    ResolutionSource = myauRoot;
                    return;
                }
            }

            // Ничего не найдено: возвращаем ожидаемый путь, чтобы приложение
            // запустилось и показало понятные сообщения о недостающих файлах.
            myauRoot = Path.GetFullPath(Path.Combine(baseDirectory, "MYAU"));
            ResolutionSource = myauRoot + " (не найден, используется fallback)";
        }

        private static void AddCandidate(List<string> candidates, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                string fullPath = Path.GetFullPath(path.Trim().Trim('"'));
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (string.Equals(candidates[i], fullPath, StringComparison.OrdinalIgnoreCase))
                    {
                        return;
                    }
                }

                candidates.Add(fullPath);
            }
            catch
            {
                // Некорректный путь-кандидат пропускается.
            }
        }

        private static string FindConfigFile(string baseDirectory, string currentDirectory)
        {
            string[] roots = new string[] { baseDirectory, currentDirectory };
            for (int r = 0; r < roots.Length; r++)
            {
                string directory = roots[r];
                for (int depth = 0; depth < 6 && !string.IsNullOrEmpty(directory); depth++)
                {
                    string candidate = Path.Combine(directory, "myau_path.txt");
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }

                    DirectoryInfo parent = Directory.GetParent(directory);
                    directory = parent == null ? null : parent.FullName;
                }
            }

            return null;
        }
    }

    internal static class Program
    {
        /// <summary>Точка входа приложения Windows Forms.</summary>
        [STAThread]
        private static void Main(string[] args)
        {
            string myauArgument = ParseMyauArgument(args);
            if (!string.IsNullOrEmpty(myauArgument))
            {
                AssetPaths.OverrideRoot = myauArgument;
            }

            try
            {
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось запустить терминал.\r\n\r\n" + exception.Message,
                    "АЗС «Нефтяная» • ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string ParseMyauArgument(string[] args)
        {
            if (args == null)
            {
                return null;
            }

            for (int i = 0; i < args.Length; i++)
            {
                string argument = args[i] ?? string.Empty;
                if (argument.StartsWith("--myau=", StringComparison.OrdinalIgnoreCase))
                {
                    return argument.Substring("--myau=".Length).Trim('"');
                }

                if (string.Equals(argument, "--myau", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    return (args[i + 1] ?? string.Empty).Trim('"');
                }
            }

            return null;
        }
    }
}
