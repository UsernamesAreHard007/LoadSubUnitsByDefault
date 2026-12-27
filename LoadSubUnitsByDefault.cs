using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using HarmonyLib;

namespace LoadSubUnitsByDefault
{
    public class LoadSubUnitsByDefault : AuroraPatch.Patch
    {
        private readonly ConditionalWeakTable<Form, object> handled = new ConditionalWeakTable<Form, object>();

        public override string Description => "Load All Sub-Units defaults to ticked with this mod active.";

        // Deliberately no Harmony patches: Aurora 3.3 detects patched methods and
        // silently disables standing orders and other features.
        protected override void Loaded(Harmony harmony)
        {
            Application.Idle += OnIdle;
        }

        private void OnIdle(object sender, EventArgs e)
        {
            foreach (var form in Application.OpenForms.Cast<Form>().ToArray())
            {
                if (!form.Visible || handled.TryGetValue(form, out _)) continue;

                var box = form.Controls.Find("chkLoadSubUnits", true).OfType<CheckBox>().FirstOrDefault();
                if (box == null) continue;

                // Once per window, so you can still untick it.
                handled.Add(form, null);
                try
                {
                    box.Checked = true;
                    LogInfo("Ticked Load All Sub-Units.");
                }
                catch (Exception ex)
                {
                    LogError("Could not tick Load All Sub-Units: " + ex);
                }
            }
        }
    }
}
