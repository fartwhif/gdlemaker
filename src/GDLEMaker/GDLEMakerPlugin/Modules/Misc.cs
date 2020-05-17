using System;

using VirindiViewService.Controls;

namespace GDLEMakerPlugin.Modules
{
    [Serializable]
    public class Misc : Module
    {
        private HudButton btnDebuggerAttach;
        private HudButton btnSaveState;
        public override string GetModuleName()
        {
            return "Misc";
        }
        public override void CreateView()
        {
            btnSaveState = (HudButton)Main.View["btnSaveState"];
            btnDebuggerAttach = (HudButton)Main.View["btnDebuggerAttach"];
            btnDebuggerAttach.Hit += BtnDebuggerAttach_Hit;
            btnSaveState.Hit += BtnSaveState_Hit;
        }

        private void BtnSaveState_Hit(object sender, EventArgs e)
        {
            Main.SaveState();
            Main.SaveStateFile();
        }

        public override void ShutDown()
        {
            btnDebuggerAttach.Hit -= BtnDebuggerAttach_Hit;
			btnSaveState.Hit -= BtnSaveState_Hit;
        }

        private void BtnDebuggerAttach_Hit(object sender, EventArgs e)
        {
            Util.LaunchDebugger();
        }
    }
}
