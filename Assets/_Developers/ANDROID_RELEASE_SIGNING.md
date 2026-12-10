# Android release signing (Mouse 'n Chase)

Package: `com.codeitgamestudio.mousenchase`  
Alias: `mousenchase`  
Keystore (outside git): `D:\Eduardo\Documents\MouseNChase-AndroidSigning\mousenchase-release.keystore`

**Passwords and the env file live only outside the repo** — see:

- `D:\Eduardo\Documents\MouseNChase-AndroidSigning\SECRETS.local.md`
- `D:\Eduardo\Documents\MouseNChase-AndroidSigning\signing.env`
- `D:\Eduardo\Documents\MouseNChase-AndroidSigning\load-signing-env.ps1`

Do **not** commit those files, any `*.keystore` / `*.jks`, or paste passwords into git-tracked docs.

## Backup (required)

Losing the release keystore means you **cannot** update the same Play listing with a new signing key (unless you enroll in Play App Signing and Google holds the upload/app signing keys — still keep your upload keystore).

1. Copy `mousenchase-release.keystore` + `signing.env` (or `SECRETS.local.md`) to an encrypted backup (password manager attachment, BitLocker drive, or offline encrypted USB).
2. Store the passwords in a password manager vault (separate entry from the file copy).
3. Verify restore once: `keytool -list -keystore <path>` with the stored password.

## Load env (PowerShell)

```powershell
. "D:\Eduardo\Documents\MouseNChase-AndroidSigning\load-signing-env.ps1"
```

## Unity Editor (Publishing Settings)

1. Edit → Project Settings → Player → Android → Publishing Settings.
2. Enable **Custom Keystore**.
3. Select `mousenchase-release.keystore` from the path above.
4. Alias: `mousenchase`. Enter passwords from `SECRETS.local.md` / `signing.env` (session/local only — not committed).

## CLI release AAB

From the project root (after loading env):

```powershell
. "D:\Eduardo\Documents\MouseNChase-AndroidSigning\load-signing-env.ps1"
$b64 = [Convert]::ToBase64String([IO.File]::ReadAllBytes($env:ANDROID_KEYSTORE_PATH))
New-Item -ItemType Directory -Force -Path "Builds\Android" | Out-Null
unity build `
  --target Android `
  --android-export-type aab `
  --output "Builds/Android/MouseNChase-release.aab" `
  --allow-dirty-build `
  --android-keystore-base64 $b64 `
  --android-keystore-password $env:ANDROID_KEYSTORE_PASS `
  --android-key-alias $env:ANDROID_KEY_ALIAS `
  --android-key-alias-password $env:ANDROID_KEY_PASS `
  --android-version-code 1
```

Bump `--android-version-code` (and `AndroidBundleVersionCode` in Player Settings) for every Play upload after the first.

## Device smoke (AAB)

AAB cannot be installed with a plain `adb install`. Options:

1. Upload to Play **Internal testing** and install from the store link, or
2. Use [bundletool](https://developer.android.com/tools/bundletool): `build-apks` → `install-apks`.

### Smoke checklist

- [ ] Landscape Left **and** Right rotate; no portrait
- [ ] Full screen (no half-black) — Vulkan pre-transform must stay off
- [ ] MainMenu → PoliceStation → mission → biomes → GameOver
- [ ] On-screen Left/Right steer
- [ ] Hub / menus / HUD taps
- [ ] Pause + Android Back flow
- [ ] Audio pauses on app background
- [ ] Safe area / notch (if device has one)

## Residual notes (release AAB)

- First release AAB is ~698 MB (over Play's 150 MB compressed download soft warning). Play still accepts large AABs with asset packs / on-demand delivery; for a jam game you can ship via Play and optimize textures/audio later.
- Unity may show **App Bundle size warning** after build — Cancel is fine if you do not need APK size breakdown.
- Local device install needs `bundletool` (not on PATH here) or Play Internal testing. No adb device was connected during this release pass.
