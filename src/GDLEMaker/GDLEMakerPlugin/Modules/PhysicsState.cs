using Decal.Adapter.Wrappers;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using VirindiViewService.Controls;

namespace GDLEMakerPlugin.Modules
{
    [Serializable]
    public class PhysicsState : Module
    {
        public string txPSValueB10 = "";
        public string txPSValueB16 = "";
        private HudTextBox _txPSValueB10;
        private HudTextBox _txPSValueB16;
        private HudButton btnPSSet;
        private HudButton btnPSZero;
        private HudButton btnPSAppraise;

        private readonly Dictionary<string, HudCheckBox> psCbs = new Dictionary<string, HudCheckBox>();
        private static readonly string[] psNames = Enum.GetNames(typeof(PhysicsStateFlags));
        private static readonly PhysicsStateFlags[] psValues = Enum.GetValues(typeof(PhysicsStateFlags)).Cast<PhysicsStateFlags>().ToArray();

        public override void Startup()
        {
            base.Startup();
        }
        public override string GetModuleName()
        {
            return "PhysicsState";
        }
        public override void ShutDown()
        {
            base.ShutDown();

            btnPSSet.Hit -= BtnPSSet_Hit;
            btnPSZero.Hit -= BtnPSZero_Hit;
            _txPSValueB10.Change -= TxPSValueB10_Change;
            _txPSValueB16.Change -= TxPSValueB16_Change;
            btnPSAppraise.Hit -= BtnPSAppraise_Hit;
            for (int i = 0; i < psNames.Length; i++)
            {
                string key = psNames[i];
                string btnNam = "btnPS" + key;
                if (Main.View.Controls.Contains(btnNam))
                {
                    try
                    {
                        psCbs[psNames[i]].Change -= FlagChanged;
                    }
                    catch (Exception ex)
                    {
                        Log(ex.Message, 3);
                    }
                }
            }
        }
        private void RestoreState()
        {
            _txPSValueB10.Text = txPSValueB10;
            _txPSValueB16.Text = txPSValueB16;
            TxPSValueB10_Change(this, null);
            if (int.TryParse(_txPSValueB10.Text, out int mode))
            {
                SetFlagChecks(mode);
            }
        }
        public override void SaveState()
        {
            txPSValueB10 = _txPSValueB10.Text;
            txPSValueB16 = _txPSValueB16.Text;
        }
        public override void CreateView()
        {
            for (int i = 0; i < psNames.Length; i++)
            {
                string key = psNames[i];
                string btnNam = "btnPS" + key;
                if (Main.View.Controls.Contains(btnNam))
                {
                    try
                    {
                        string psNam = psNames[i];
                        psCbs[psNam] = (HudCheckBox)Main.View[btnNam];
                        psCbs[psNames[i]].Change += FlagChanged;
                    }
                    catch (Exception ex)
                    {
                        Log(ex.Message, 3);
                    }
                }
            }
            btnPSAppraise = (HudButton)Main.View["btnPSAppraise"];
            btnPSSet = (HudButton)Main.View["btnPSSet"];
            btnPSZero = (HudButton)Main.View["btnPSZero"];
            _txPSValueB10 = (HudTextBox)Main.View["txPSValueB10"];
            _txPSValueB16 = (HudTextBox)Main.View["txPSValueB16"];
            btnPSSet.Hit += BtnPSSet_Hit;
            btnPSZero.Hit += BtnPSZero_Hit;
            _txPSValueB10.Change += TxPSValueB10_Change;
            _txPSValueB16.Change += TxPSValueB16_Change;
            btnPSAppraise.Hit += BtnPSAppraise_Hit;
            RestoreState();
        }

        private void BtnPSAppraise_Hit(object sender, EventArgs e)
        {
            AppraiseSelected(new Action<WorldObject>((wo) =>
            {
                _txPSValueB10.Text = wo.PhysicsDataFlags.ToString();
                TxPSValueB10_Change(this, null);
                SetFlagChecks(wo.PhysicsDataFlags);
            }));
        }
        private void FlagChanged(object sender, EventArgs e)
        {
            DisplayPSValue(Calculate());
        }
        private void TxPSValueB10_Change(object sender, EventArgs e)
        {
            string inpOld = _txPSValueB10.Text;
            string inp = _txPSValueB10.Text;
            if (inp.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                _txPSValueB16.Text = inp;
                return;
            }
            inp = Util.SanitizeNumberB10(inp);
            if (inp.Length > 10)
            {
                inp = inp.Substring(0, 10);
            }
            if (inp != inpOld)
            {
                _txPSValueB10.Text = inp;
            }
            if (inp.Length > 0 && int.TryParse(inp, out int mode))
            {
                _txPSValueB16.Text = $"{mode:X8}";
            }
            else
            {
                Log("unable to parse the integer in base 10 textbox", 6);
                return;
            }
        }
        private void TxPSValueB16_Change(object sender, EventArgs e)
        {
            string inpOld = _txPSValueB16.Text;
            string inp = _txPSValueB16.Text;
            if (inp.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                inp = inp.Substring(2);
            }
            inp = Util.SanitizeNumberB16(inp);
            if (inp.Length > 8)
            {
                inp = inp.Substring(0, 8);
            }
            if (inp != inpOld)
            {
                _txPSValueB16.Text = inp;
            }
            if (inp.Length > 0 && int.TryParse(inp, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int mode))
            {
                _txPSValueB10.Text = mode.ToString();
            }
            else
            {
                Log("unable to parse the integer in base 16 textbox", 6);
                return;
            }
        }
        private void BtnPSZero_Hit(object sender, EventArgs e)
        {
            string cmd = $"/vismodeo 0";
            Command(cmd, true);
        }
        private void SetFlagChecks(int flags)
        {
            for (int i = 0; i < psNames.Length; i++)
            {
                HudCheckBox cb = psCbs[psNames[i]];
                bool flagActive = ((PhysicsStateFlags)flags & psValues[i]) != 0;
                if (cb.Checked != flagActive)
                {
                    cb.Checked = flagActive;
                }
            }
        }
        private PhysicsStateFlags Calculate()
        {
            PhysicsStateFlags mode = 0;
            Array values = Enum.GetValues(typeof(PhysicsStateFlags));
            for (int i = 0; i < psNames.Length; i++)
            {
                string psNam = psNames[i];
                if (psCbs.ContainsKey(psNam))
                {
                    HudCheckBox cb = psCbs[psNames[i]];
                    if (cb.Checked)
                    {
                        PhysicsStateFlags ps = (PhysicsStateFlags)values.GetValue(i);
                        mode |= ps;
                    }
                }
            }
            return mode;
        }
        private void DisplayPSValue(PhysicsStateFlags ps)
        {
            _txPSValueB10.Text = ((int)ps).ToString();
            _txPSValueB16.Text = $"{(int)ps:X8}";
        }
        private void BtnPSSet_Hit(object sender, EventArgs e)
        {
            if (!int.TryParse(_txPSValueB10.Text, out int mode))
            {
                Log("unable to parse the integer in base 10 textbox", 6);
                return;
            }
            DisplayPSValue((PhysicsStateFlags)mode);
            string cmd = $"/vismodeo {mode}";
            Command(cmd, true);
        }
    }
}