using Decal.Adapter;

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace GDLEMakerPlugin
{
    internal class Util
    {
        public static void LaunchDebugger()
        {
            Debugger.Launch();
        }
        public static string SanitizeNumberB10(string noDirty)
        {
            string g = OnlyTheseChars(noDirty, "-0987654321");
            if (g.Length > 1)
            {
                if (g.StartsWith("-"))
                {
                    g = "-" + g.Replace("-", "");
                }
                else
                {
                    g = g.Replace("-", "");
                }
            }
            return g;
        }
        public static string SanitizeNumberB16(string noDirty)
        {
            return OnlyTheseChars(noDirty, "0987654321abcdefABCDEF").ToUpper();
        }
        public static string OnlyTheseChars(string inp, string allowed)
        {
            string t = "";
            System.Collections.Generic.List<char> b = allowed.ToCharArray().ToList();
            foreach (char c in inp)
            {
                if (b.Contains(c))
                {
                    t += c;
                }
            }
            return t;
        }

        [DllImport("Decal.dll")]
        private static extern int DispatchOnChatCommand(ref IntPtr str, [MarshalAs(UnmanagedType.U4)] int target);
        private static bool Decal_DispatchOnChatCommand(string cmd)
        {
            IntPtr bstr = Marshal.StringToBSTR(cmd);
            try
            {
                bool eaten = (DispatchOnChatCommand(ref bstr, 1) & 0x1) > 0;
                return eaten;
            }
            finally
            {
                Marshal.FreeBSTR(bstr);
            }
        }

        /// <summary>
        /// This will first attempt to send the messages to all plugins. If no plugins set e.Eat to true on the message, it will then simply call InvokeChatParser.
        /// </summary>
        /// <param name="cmd"></param>
        /// <remarks>Copied from UtilityBelt source - THANK YOU Trevis!!!</remarks>
        public static void DispatchChatToBoxWithPluginIntercept(string cmd)
        {
            if (!Decal_DispatchOnChatCommand(cmd))
            {
                CoreManager.Current.Actions.InvokeChatParser(cmd);
            }
        }
        public static void Command(string cmd)
        {
            DispatchChatToBoxWithPluginIntercept(cmd);
        }
        public static void ChatLog(string what, int color = 7)
        {
            CoreManager.Current.Actions.AddChatText(what, color);
        }
        public static void SavePluginLogic(PluginLogic _pluginLogic, string PluginDatafile)
        {
            if (_pluginLogic == null)
            {
                return;
            }

            XmlSerializer serializer = new XmlSerializer(typeof(PluginLogic));
            using (TextWriter writer = new StreamWriter(PluginDatafile))
            {
                serializer.Serialize(writer, _pluginLogic);
                writer.Close();
            }
        }
    }
}
