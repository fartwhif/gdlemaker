using Decal.Adapter.Wrappers;
using System;
using System.Linq;

using VirindiViewService.Controls;

namespace GDLEMakerPlugin.Modules
{
    [Serializable]
    public class LoadWeenie : Module
    {
        private HudButton btnLWSEL;
        private HudButton btnLWENV;
        private HudButton btnLWINV;
        private HudTextBox txLWName;
        private HudTextBox txLWPtid;
        private HudTextBox txLWShade;
        private HudTextBox txLWCount;
        private HudCheckBox cbLWFresh;

        public int WeenieCount1 = 0;
        public string WeenieName1 = "";
        public string WeeniePtid1 = "";
        public string WeenieShade1 = "";

        public override string GetModuleName()
        {
            return "LoadWeenie";
        }
        public override void SaveState()
        {
            //copy data to state objects
            if (int.TryParse(txLWCount.Text, out int t))
            {
                WeenieCount1 = t;
            }
            WeeniePtid1 = txLWPtid.Text;
            WeenieShade1 = txLWShade.Text;
        }

        public override void ShutDown()
        {
            btnLWENV.Hit -= btnLoadEnv;
            btnLWINV.Hit -= btnLoadEnv;
        }
        public override void CreateView()
        {
            btnLWSEL = (HudButton)Main.View["btnLWSEL"];
            btnLWENV = (HudButton)Main.View["btnLWENV"];
            btnLWINV = (HudButton)Main.View["btnLWINV"];
            txLWName = (HudTextBox)Main.View["txLWName"];
            txLWPtid = (HudTextBox)Main.View["txLWPtid"];
            txLWShade = (HudTextBox)Main.View["txLWShade"];
            txLWCount = (HudTextBox)Main.View["txLWCount"];
            cbLWFresh = (HudCheckBox)Main.View["cbLWFresh"];

            btnLWSEL.Hit += BtnLWSEL_Hit;
            btnLWENV.Hit += btnLoadEnv;
            btnLWINV.Hit += btnLoadInv;
            txLWName.Text = WeenieName1;
            txLWPtid.Text = WeeniePtid1;
            txLWShade.Text = WeenieShade1;
            txLWCount.Text = WeenieCount1.ToString();
        }

        private void BtnLWSEL_Hit(object sender, EventArgs e)
        {
            AppraiseSelected(new Action<WorldObject>((wo) =>
            {
                txLWName.Text = wo.Name;
            }));
        }

        private void btnLoadInv(object sender, EventArgs e)
        {
            string cmd = (cbLWFresh.Checked) ? "spawnwcidinvfresh" : "spawnwcidinv";
            string[] arr = new string[] { txLWName.Text, txLWCount.Text, txLWPtid.Text, txLWShade.Text };
            string args = arr.Select(k => k.Trim()).Where(k => !string.IsNullOrEmpty(k)).Select(k => k.Contains(" ") ? $@"""{k}""" : k).DefaultIfEmpty("").Aggregate((a, b) => a + " " + b);
            Command($"/{cmd} {args}", true);
        }
        private void btnLoadEnv(object sender, EventArgs e)
        {
            string cmd = (cbLWFresh.Checked) ? "spawnwcidfresh" : "spawnwcid";
            string[] arr = new string[] { txLWName.Text, txLWPtid.Text, txLWShade.Text };
            string args = arr.Select(k => k.Trim()).Where(k => !string.IsNullOrEmpty(k)).Select(k => k.Contains(" ") ? $@"""{k}""" : k).DefaultIfEmpty("").Aggregate((a, b) => a + " " + b);
            Command($"/{cmd} {args}", true);
        }
    }

}
