using io.github.ykysnk.Localization.Editor;
using io.github.ykysnk.VRCFuryDisabler.Editor.Patches;
using io.github.ykysnk.utils.Editor.Patches;

[assembly: LocalizationPackage("io.github.ykysnk.vrcfury-disabler")]
[assembly: ExportsPatchLoader(typeof(Loader))]
