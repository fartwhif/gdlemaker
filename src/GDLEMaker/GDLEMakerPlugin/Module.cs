using Decal.Adapter;
using Decal.Adapter.Wrappers;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace GDLEMakerPlugin
{
    public class Module
    {
        [XmlIgnore]
        public PluginLogic Main;
        private readonly List<KeyValuePair<WorldObject, Action<WorldObject, ChangeObjectEventArgs>>> PendingAppraisals = new List<KeyValuePair<WorldObject, Action<WorldObject, ChangeObjectEventArgs>>>();

        public Module() { }
        public void SetMain(PluginLogic logic)
        {
            Main = logic;
        }
        public Module(PluginLogic logic)
        {
            Main = logic;
        }
        public virtual string GetModuleName()
        {
            return "";
        }

        public void WriteLog(string message)
        {
            WriteLog(message, Main.PluginAssemblyDirectory);
        }

        public virtual void Startup()
        {
            CoreManager.Current.WorldFilter.ChangeObject += ObjectChanged;
        }

        public virtual void SaveState()
        {

        }

        public virtual void ShutDown()
        {
            CoreManager.Current.WorldFilter.ChangeObject -= ObjectChanged;
        }

        public virtual void CreateView()
        {

        }
        internal static void Log(Exception what, int color = 7)
        {
            Util.ChatLog(what.ToString(), color);
        }
        internal static void Log(string what, int color = 7)
        {
            Util.ChatLog(what, color);
        }
        public static void Command(string cmd, bool log = false)
        {
            if (log)
            {
                Log(cmd);
            }
            Util.DispatchChatToBoxWithPluginIntercept(cmd);
        }
        public static void WriteLog(string message, string DataDir)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(Path.Combine(DataDir, "exceptions.txt"), true))
                {
                    writer.WriteLine($"GDLEMakerPlugin: {message}");
                    writer.Close();
                }
            }
            catch { }
        }


        internal void AppraiseSelected(Action<WorldObject> callback)
        {
            PendingAppraisals.Add(new KeyValuePair<WorldObject, Action<WorldObject, ChangeObjectEventArgs>>(
                CoreManager.Current.WorldFilter[CoreManager.Current.Actions.CurrentSelection],
                new Action<WorldObject, ChangeObjectEventArgs>((WorldObject wo, ChangeObjectEventArgs e) =>
                {
                    callback(wo);
                })));
            Main.Host.Actions.RequestId(Main.Host.Actions.CurrentSelection);
        }
        private void ObjectChanged(object sender, ChangeObjectEventArgs e)
        {
            try
            {
                List<int> removals = new List<int>();
                for (int i = 0; i < PendingAppraisals.Count; i++)
                {
                    WorldObject currObj = PendingAppraisals[i].Key;
                    if (e.Changed.Id == (currObj?.Id ?? int.MaxValue))
                    {
                        PendingAppraisals[i].Value(e.Changed, e);//call the action
                        removals.Add(i);
                    }
                }
                removals = removals.OrderByDescending(k => k).ToList();
                for (int i = 0; i < removals.Count; i++)
                {
                    PendingAppraisals.RemoveAt(removals[i]);
                }
            }
            catch (Exception ex) { Log(ex); }
        }

    }
}
