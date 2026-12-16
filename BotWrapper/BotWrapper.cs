using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Linq;

namespace BotWrapper
{
    class BotWrapper
    {
        [DllImport("User32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string lpText, string lpCaption, int uType);

        const int MB_ICONERROR = 0x00000010;

        static int Main(string[] args)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.UseShellExecute = false;
                startInfo.WorkingDirectory = Path.GetFullPath("WindBot");
                startInfo.FileName = Path.Combine(startInfo.WorkingDirectory, "WindBot.exe");
                if (args.Length != 0)
                {
                    startInfo.CreateNoWindow = true;
                    startInfo.Arguments = BuildArguments(args);
                }
                Process.Start(startInfo);
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox(IntPtr.Zero, "WindBot can't be started!\n\n" + ex.Message, "WindBot", MB_ICONERROR);
                return 1;
            }
        }

        static string BuildArguments(string[] args)
        {
            uint botFlags;
            ushort port;
            if (args.Length != 3 || !uint.TryParse(args[1], out botFlags) || !ushort.TryParse(args[2], out port) || port == 0)
                throw new ArgumentException("Expected bot options, a decimal bitmask and a port (1-65535).");

            var options = ParseOptions(args[0]);
            string flag;
            if (options.TryGetValue("Random", out flag))
            {
                options.Remove("Random");
                string command = GetRandomBot(flag);
                if (command == null)
                    MessageBox(IntPtr.Zero, "Can't find random bot with this flag!\n\nA totally random bot will appear instead.", "WindBot", MB_ICONERROR);
                else
                {
                    foreach (var pair in ParseOptions(command))
                        if (!options.ContainsKey(pair.Key))
                            options.Add(pair.Key, pair.Value);
                }
            }

            string deckFile;
            if (options.TryGetValue("DeckFile", out deckFile) && deckFile.Length > 0)
                options["DeckFile"] = Path.GetFullPath(deckFile);
            if ((botFlags & 0x1) != 0)
                options["Hand"] = "1";
            options["Port"] = port.ToString();

            // Windows requires trailing backslashes to be doubled before a closing quote.
            return string.Join(" ", options.Select(p => p.Key + "=\"" + Regex.Replace(p.Value, @"\\+$", "$&$&") + "\""));
        }

        static Dictionary<string, string> ParseOptions(string command)
        {
            var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // YGOPro appends DeckFile last without escaping apostrophes in the file name.
            const string deckFile = @"(?<key>(?i:DeckFile))='(?<value>[^""]*(?i:\.ydk))'$";
            const string option = @"(?<key>\w+)=(?:'(?<value>[^""]*?)'|""(?<value>[^""]*)""|(?<value>(?!')[^\s""]*))";
            const string pattern = @"\G\s*(?:" + deckFile + "|" + option + @")(?=\s|$)";
            command = command.Trim();
            int offset = 0;
            foreach (Match match in Regex.Matches(command, pattern))
            {
                options[match.Groups["key"].Value] = match.Groups["value"].Value;
                offset += match.Length;
            }
            if (offset != command.Length)
                throw new ArgumentException("Invalid bot options: " + command.Substring(offset));
            return options;
        }

        static string GetRandomBot(string flag)
        {
            var commands = new List<string>();
            using (StreamReader reader = new StreamReader("bot.conf"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.StartsWith("!", StringComparison.Ordinal))
                        continue;
                    string command = reader.ReadLine();
                    reader.ReadLine(); // description
                    string flags = reader.ReadLine();
                    if (flags == null)
                        break;
                    if (!string.IsNullOrWhiteSpace(command) && flags.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).Contains(flag))
                        commands.Add(command.Trim());
                }
            }
            if (commands.Count == 0)
                return null;
            var random = new Random(Guid.NewGuid().GetHashCode());
            return commands[random.Next(commands.Count)];
        }
    }
}
