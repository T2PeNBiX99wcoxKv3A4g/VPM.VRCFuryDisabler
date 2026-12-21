using HarmonyLib;
using io.github.ykysnk.utils.Editor.Patches;
using io.github.ykysnk.VRCFuryDisabler.Editor.Patches;

[assembly: ExportsPatchLoader(typeof(Loader))]

namespace io.github.ykysnk.VRCFuryDisabler.Editor.Patches
{
    internal class Loader : PatchLoader<Loader>
    {
        public override string QualifiedName => "io.github.ykysnk.vrcfury-disabler.patches";
        public override string DisplayName => "VRCFury Disabler Patches";

        public override void Load(Harmony harmony)
        {
            VRCFuryBuilderPatch.Initialize(harmony);
        }

        public override void Unload(Harmony harmony)
        {
            VRCFuryBuilderPatch.Shutdown();
        }
    }
}
