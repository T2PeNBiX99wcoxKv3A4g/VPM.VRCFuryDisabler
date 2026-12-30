# VRCFury Disabler

Disables hidden features you didn't ask for.

[Documentation](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Overview.html)

Open `Tools/VRCFury Disabler` or `Edit > Preferences > VRCFury Disabler` to configure the
switches. Every option is disabled by default, and the state is shared across projects through
EditorPrefs.

> **Disclaimer:** If you use and enable any feature of VRCFury Disabler, do not report issues
> to the official VRCFury maintainers. Disable all features before reporting. Every feature can
> be turned off.

Currently available:

- **Rewrite VRCFury progress window**: suppresses VRCFury's custom editor progress window during
  avatar and world builds.
- Fine-grained switches for VRCFury's automatic avatar upload fixes, controller/menu rewrites,
  auto-upgrades, startup hooks, and SPS menu movement. Each switch is implemented as a Harmony
  patch and restores VRCFury's native behavior when turned off.
- 80 individual switches for VRCFury's self-installed hooks (all default off): Av3Emulator and
  Gesture Manager compatibility, other package hooks (AudioLink, Thry, Wholesome SPS Configurator,
  CommonTXL, plugin upload guards), VRChat SDK UI/avatar/world fixes, Unity editor UI/general
  fixes, and VRCFury build helper hooks. Each switch targets one hook; hook switches apply after
  a script reload, which the UI shows as a separate red hint line.
- Every category header has two buttons at the top right: Select all and Deselect all. When a
  reload-required switch differs from its value at script load, a banner appears with a Reload
  Scripts button that requests Unity to reload scripts.
- Logic fixes for duplicate avatar debug hashes, literal `.dup.` menu folder names, Gesture
  layers that depend on parameters declared in the Gesture controller, and moving SPS menus
  only on avatars that actually use SPS.
- Independent optimization switches (enabled separately, default off): faster controller name
  deduplication, disabling animation binding debug reports, throttled progress updates, direct
  type component lookups, shader property cache invalidation limited to shader changes, skipping
  temporary VRCFury build outputs during pre-save verification, faster menu path splitting,
  single-buffer generated asset filename sanitization, cached gizmo selection updates, and
  direct blendshape name collection.

## Documentation

The documentation site covers installation, the interface and every switch:

- [Overview](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Overview.html) - what the package contains and the full switch list
- [Installation](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Installation.html) - the VPM listing, requirements and settings storage
- [Interface](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Interface.html) - the window, Preferences page, cards and toggle rows
- [Reloading](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Reloading.html) - the reload banner and which switches need a script reload
- [Progress Window Rewrite](https://t2penbix99wcoxkv3a4g.github.io/VPM-Docs/en-US/vrcfury-disabler/Progress-Window-Rewrite.html) - replaces VRCFury's custom build progress window

The site is available in English, Japanese, Simplified Chinese and Traditional Chinese; the links above open the English text and the language picker in the corner switches the rest.

## License

- The package code in this repository is MIT licensed; see `LICENSE`.
- VRCFury is a separate project by Senky and is not included in or redistributed with this
  package. It is used through a VPM dependency and installed by the user from its official
  channels.
- This package is an unofficial modification of VRCFury and is intended for personal,
  non-commercial use only. VRCFury's Commercial License does not permit modifying or patching
  VRCFury, or distributing or directing users to patches intended to modify it; commercial use
  requires permission from Senky under that license.
- The complete VRCFury copyright and license notice is reproduced in
  [`THIRD-PARTY-NOTICES.md`](THIRD-PARTY-NOTICES.md).
