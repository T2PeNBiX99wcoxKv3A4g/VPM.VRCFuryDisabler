# VRCFury Disabler

Disables hidden features you didn't ask for.

Open `Tools/VRCFury Disabler` or `Edit > Preferences > VRCFury Disabler` to configure the
switches. Every option is disabled by default, and the state is shared across projects through
EditorPrefs. The top of the UI warns that if any VRCFury Disabler feature is enabled, issues
should not be reported to the official VRCFury maintainers unless all features are disabled
first.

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
