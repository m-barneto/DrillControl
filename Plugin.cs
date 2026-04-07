using System.IO;
using System.Reflection;
using System.Windows.Controls;
using NLog;
using Sandbox.Game.Entities;
using Sandbox.Game.Weapons;
using SpaceEngineers.Game.Entities.Blocks;
using SpaceEngineers.Game.EntityComponents.GameLogic;
using Torch;
using Torch.API;
using Torch.API.Managers;
using Torch.API.Plugins;
using Torch.Managers.PatchManager;
using Torch.Views;
using VRage.Game.Entity;
using VRage.Game.ModAPI;

namespace DrillControl {
    public class Plugin : TorchPluginBase, IWpfPlugin {
        Persistent<Config> config = null!;
        public UserControl GetControl() => new PropertyGrid {
            Margin = new(3),
            DataContext = config.Data
        };

        public override void Init(ITorchBase torch) {
            base.Init(torch);
            config = Persistent<Config>.Load(Path.Combine(StoragePath, "DrillControl.cfg"));
        }
    }

    [PatchShim]
    public static class MyShipDrillPatch {
        public static readonly Logger Log = LogManager.GetCurrentClassLogger();

        internal static readonly MethodInfo update10 =
            typeof(MyShipDrill).GetMethod(nameof(MyShipDrill.UpdateBeforeSimulation10), BindingFlags.Instance | BindingFlags.Public) ??
            throw new Exception("Failed to find patch method");

        internal static readonly MethodInfo myUpdate10 =
            typeof(MyShipDrillPatch).GetMethod(nameof(PrefixUpdateBeforeSimulation10), BindingFlags.Static | BindingFlags.Public) ??
            throw new Exception("Failed to find patch method");

        public static void Patch(PatchContext ctx) {
            ctx.GetPattern(update10).Prefixes.Add(myUpdate10);
            Log.Info("Patching Successful MyShipDrill!");
        }

        public static void PrefixUpdateBeforeSimulation10(MyShipDrill __instance, ref int __field_m_drillFrameCountdown) {
            __field_m_drillFrameCountdown = 10;
        }
    }
}