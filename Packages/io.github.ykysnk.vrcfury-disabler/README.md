# VRCFury Disabler

Disables hidden features you didn't ask for.

Open `Tools/VRCFury Disabler` or `Edit > Preferences > VRCFury Disabler` to configure the
switches. Every option is disabled by default, and the state is shared across projects through
EditorPrefs.

Currently available:

- **Rewrite VRCFury progress window**: suppresses VRCFury's custom editor progress window during
  avatar and world builds.
- Fine-grained switches for VRCFury's automatic avatar upload fixes, controller/menu rewrites,
  auto-upgrades, and startup hooks. Each switch is implemented as a Harmony patch and restores
  VRCFury's native behavior when turned off.
