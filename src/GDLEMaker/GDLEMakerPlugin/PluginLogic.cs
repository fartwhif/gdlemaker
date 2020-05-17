using Decal.Adapter;
using Decal.Adapter.Wrappers;

using GDLEMakerPlugin.Modules;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;

using VirindiViewService;
using VirindiViewService.XMLParsers;

namespace GDLEMakerPlugin
{
    [XmlInclude(typeof(LoadWeenie))]
    [XmlInclude(typeof(PhysicsState))]
    [XmlInclude(typeof(Misc))]
    [Serializable]
    public class PluginLogic
    {
        public List<Module> Modules = new List<Module>();
        public string PluginAssemblyDirectory;
        public string PluginDatafile { get; private set; }
        public string AccountName { get; private set; }
        public string CharacterName { get; private set; }
        public string ServerName { get; private set; }

        [XmlIgnore]
        public HudView View;
        [XmlIgnore]
        private ViewProperties properties;
        [XmlIgnore]
        private ControlGroup controls;
        [XmlIgnore]
        public NetServiceHost Host { get; private set; }
        [XmlIgnore]
        public CoreManager Core { get; private set; }

        public void SaveStateFile()
        {
            Util.SavePluginLogic(this, PluginDatafile);
        }

        #region Startup / Shutdown
        public void Startup(NetServiceHost host, CoreManager core, string pluginAssemblyDirectory, string accountName, string characterName, string serverName, string pluginDatafile)
        {
            //Util.LaunchDebugger();
            PluginDatafile = pluginDatafile;
            ServerName = serverName;
            CharacterName = characterName;
            AccountName = accountName;
            Core = core;
            Host = host;
            log($"Plugin.Startup");
            PluginAssemblyDirectory = pluginAssemblyDirectory;
            if (!ModulePresent("LoadWeenie"))
            {
                Modules.Add(new LoadWeenie());
            }

            if (!ModulePresent("PhysicsState"))
            {
                Modules.Add(new Modules.PhysicsState());
            }

            if (!ModulePresent("Misc"))
            {
                Modules.Add(new Misc());
            }

            Modules.ForEach(k => k.SetMain(this));
            CreateView();

            Modules.ForEach(k => k.Startup());
        }
        private bool ModulePresent(string modName)
        {
            return Modules.Any(t => t.GetModuleName() == modName);
        }
        public void Shutdown()
        {
            SaveState();
            Modules.ForEach(k => k.ShutDown());
            //Modules.Clear();
            View.Visible = false;
            View.Dispose();
        }
        public void SaveState()
        {
            Modules.ForEach(k => k.SaveState());
        }
        #endregion
        #region VVS Views
        /// <summary>
        /// Create our VVS view from an xml template.  We also assign references to the ui elements, as well
        /// as register event handlers.
        /// </summary>
        private void CreateView()
        {
            new Decal3XMLParser().ParseFromResource("GDLEMakerPlugin.Views.MainView.xml", out properties, out controls);
            View = new HudView(properties, controls);
            Modules.ForEach(k => k.CreateView());
            log($"GDLEMaker v{Assembly.GetExecutingAssembly().GetName().Version}");
        }
        private void log(string what, int color = 7)
        {
            Util.ChatLog(what, color);
        }
        [BaseEvent("Logoff", "CharacterFilter")]
        private void CharacterFilter_Logoff(object sender, LogoffEventArgs e)
        {
            try
            {
                SaveState();
            }
            catch (Exception ex) { log(ex.ToString()); }
        }
        // Note that there are several ways to latch on to decals events.
        // You can use the BaseEvent attribute, or you can latch on to the same event as shown in CharacterFilter_LoginComplete, above.
        // The BaseEvent method will only work in this class as it is derived from PluginBase. You will need to use the += and -= method in your other objects.
        [BaseEvent("ChangeObject", "WorldFilter")]
        public void WorldFilter_ChangeObject(object sender, ChangeObjectEventArgs e)
        {
            try
            {
                // This can get very spammy so I filted it to just print on ident received

                // log("WorldFilter_ChangeObject: " + e.Changed.Name + " " + e.Change);
            }
            catch (Exception ex) { log(ex.ToString()); }
        }

        #endregion
        #region Logging

        #endregion
    }
}