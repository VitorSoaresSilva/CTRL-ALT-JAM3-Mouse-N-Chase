# Google Play Console — Mouse 'n Chase (Fase 7)

**Human-executable checklist.** This repo cannot access Play Console; fill and upload in [Google Play Console](https://play.google.com/console) yourself.

| Field | Value (locked) |
|--------|----------------|
| Developer / company | Code IT Game Studio |
| Product name | Mouse 'n Chase |
| Package name | `com.CodeITGameStudio.MouseNChase` |
| Version name | `0.4.0` |
| Version code | `8` (`AndroidBundleVersionCode`) — bump again on every later AAB upload |
| Unity | 6000.7 + URP |
| Min SDK | 26 |
| Target SDK (project) | **36** (`AndroidTargetSdkVersion`) |
| Orientation | Landscape Left |
| Monetization in build | Ads via Unity LevelPlay / Unity Ads; no IAP; no analytics SDKs |
| Target audience | Ages **6–8**, **9–12**, and **13–15** (Families Policy) |

**Out of scope for this listing:** IAP, multiplayer, Google Sign-In — do not add only to “complete” Console questionnaires. Ads **are** in the current Android build and must be declared.

---

## 0. Preflight (before creating the app)

- [ ] Developer account active (one-time registration fee paid, identity verified if prompted).
- [ ] Release keystore backed up offline (outside git). Same keystore must sign all future updates.
- [ ] Signed **AAB** smoke-tested (device or `bundletool`) for: MainMenu → PoliceStation → mission → biomes → GameOver; steer touch; pause/Back; landscape; audio pause.
- [ ] Confirm AAB package is exactly `com.CodeITGameStudio.MouseNChase` (see Player Settings / APK Analyzer).
- [ ] Confirm `versionName` = `0.4.0` and `versionCode` = `8` for this Families resubmit; increase `versionCode` for each later upload.

---

## 1. Create the app — package name is irreversible

1. Play Console → **Create app**.
2. App name: **Mouse 'n Chase** (can edit later in listing; keep brand consistent).
3. Default language: choose **Portuguese (Brazil)** or **English (United States)** as primary (you will add the other locale).
4. App or game: **Game**.
5. Free / paid: **Free** (unless you deliberately choose paid — no IAP in this build).
6. Declarations: accept Developer Program Policies / US export rules as applicable.

### Package name warning (critical)

- The **application ID / package name** is set by the first uploaded AAB artifact: `com.CodeITGameStudio.MouseNChase`.
- **You cannot change the package name** on that Play listing after the first upload. A wrong ID means a new app listing (new users, new reviews, new package).
- Before the **first** upload to any track:
  - [ ] Double-check Unity Android package = `com.CodeITGameStudio.MouseNChase`
  - [ ] Open the AAB with APK Analyzer / `bundletool dump manifest` and verify `package=`
  - [ ] Do **not** upload a debug/template package (historical template was `com.UnityTechnologies...`)

---

## 2. Release path: Internal → Closed → Production

Recommended path for a first publish:

| Step | Track | Who | Goal |
|------|--------|-----|------|
| A | **Internal testing** | Up to 100 testers (email list or Google Group) | Validate install, signing, crash-free smoke; fastest review |
| B | **Closed testing** | Larger invite list / closed group | Broader devices; still limited audience |
| C | **Production** | Public | Full store publish (or staged rollout %) |

### Checklist per track

**Internal**

- [ ] Create release → upload AAB → release notes (short).
- [ ] Add testers → share opt-in link.
- [ ] Install from Play on ≥1 mid-range + ≥1 low-end phone; run smoke checklist.
- [ ] Note: apps **only** on internal testing are exempt from showing Data safety on the store page — still prepare privacy + Data safety **before** closed/production.

**Closed**

- [ ] New release with same or newer `versionCode`.
- [ ] Complete **App content** items required for broader tracks (see §§5–8).
- [ ] Collect feedback; fix blockers; bump `versionCode` for each upload.

**Production**

- [ ] All store listing assets + countries/regions selected.
- [ ] Content rating, target audience, Data safety, privacy policy URL completed.
- [ ] Prefer **staged rollout** (e.g. 20% → 50% → 100%) for first public build.
- [ ] Monitor crashes / ANRs in Play Console after go-live.

Release notes draft (reuse / translate):

- EN: `Initial Android release of Mouse 'n Chase (0.4.0): on-screen steering, tap-friendly menus, landscape play.`
- PT-BR: `Primeira versão Android de Mouse 'n Chase (0.4.0): direção na tela, menus por toque, jogabilidade em paisagem.`

---

## 3. Store listing — draft copy (PT-BR + EN)

Primary category suggestion: **Racing**. Secondary: **Casual**.  
(Confirm in Console under *Store settings* / *App category* — Game → Racing, then Casual as second if offered.)

### Title (max 30 characters)

| Locale | Title |
|--------|--------|
| EN | `Mouse 'n Chase` |
| PT-BR | `Mouse 'n Chase` |

(Keep identical; brand is English. Alternate PT if needed later: `Mouse n Chase` — still within 30.)

### Short description (max 80 characters)

| Locale | Short description |
|--------|-------------------|
| EN | `Arcade chase: steer the mouse, dodge traffic, outrun the cops.` |
| PT-BR | `Perseguição arcade: dirija o rato, desvie do trânsito, fuja da polícia.` |

Character counts are under 80; trim further in Console if a locale counter differs.

### Full description — English

```text
Mouse 'n Chase is a light arcade chase from Code IT Game Studio.

Take the wheel in landscape, steer left and right on-screen, weave through traffic, and keep ahead of the police across colorful biomes. Between runs, upgrade and pick your next mission from the hub.

Built for touch: big on-screen steer controls, tap-friendly menus, and a pause flow that respects the Android Back button.

Features
• Fast arcade driving with simple left/right steering
• On-screen controls designed for phones
• Hub, missions, and progression between chases
• Cartoon-style worlds and vehicles
• Ads are shown; no in-app purchases in this version

Code IT Game Studio — Mouse 'n Chase version 0.4.0
```

### Full description — Portuguese (Brazil)

```text
Mouse 'n Chase é uma perseguição arcade leve da Code IT Game Studio.

Assuma o volante na horizontal, direcione para a esquerda e para a direita na tela, desvie do trânsito e mantenha a polícia para trás em biomas coloridos. Entre as corridas, melhore o veículo e escolha a próxima missão no hub.

Feito para toque: controles grandes na tela, menus clicáveis e pausa que respeita o botão Voltar do Android.

Recursos
• Direção arcade simples (esquerda/direita)
• Controles na tela pensados para celular
• Hub, missões e progressão entre perseguições
• Mundos e veículos em estilo cartoon
• O jogo mostra anúncios; sem compras no app nesta versão

Code IT Game Studio — Mouse 'n Chase versão 0.4.0
```

### Optional listing fields

- [ ] **App tags** (if offered): racing, casual, arcade, chase — pick only what Console allows.
- [ ] **Contact email** (required for store): use a monitored Code IT address.
- [ ] **Website** (optional): studio site if available.
- [ ] **Privacy policy URL** (required for production / Data safety — see §7).

---

## 4. Graphic assets — specs only (do not invent image files here)

Produce real art/captures outside this doc. Upload in *Main store listing* (and localized listings if graphics differ by language).

### Phone screenshots (required)

| Spec | Requirement |
|------|-------------|
| Count | **2–8** phone screenshots |
| Format | JPEG or 24-bit PNG (**no alpha**) |
| Size | Each side **320–3840** px; file ≤ **8 MB** |
| Aspect | Longer side ≤ 2× shorter (use **16:9** landscape for this game) |
| Recommended | ≥ **4** shots at **1920×1080** (or 2560×1440) for promo eligibility |
| Orientation | **Landscape** (game is Landscape Left) |

Suggested shot list (capture from device/build — do not fabricate placeholders in-repo):

1. Mid-chase gameplay (mouse car + traffic)
2. Police pursuit / tension moment
3. Distinct biome / visual variety
4. Hub / Police Station / upgrades UI
5. Main menu or title moment (optional 5th+)

**Caveat:** Raw tall-phone captures (~20:9) often fail the 2× rule — crop or letterbox onto a **16:9** canvas before upload.

### Feature graphic (required)

| Spec | Requirement |
|------|-------------|
| Size | **Exactly 1024 × 500** px |
| Format | JPEG or 24-bit PNG (**no alpha**) |
| Content | Key art / chase mood; keep focal elements toward center (Play may crop edges) |
| Avoid | Misleading badges (“#1”, “Sale”), pure white/dark gray full-bleed that blends into Play UI |

### High-res icon (required for listing)

| Spec | Requirement |
|------|-------------|
| Size | **512 × 512** px |
| Format | **32-bit PNG with alpha** |
| Max size | **1024 KB** |
| Note | Store icon ≠ only launcher mipmaps; export a crisp Play icon that matches Adaptive Icon branding |

### Also prepare in Unity (not store upload, but related)

- [ ] Adaptive icon foreground/background + legacy Android icons in Player Settings.
- [ ] Optional: short promo **YouTube** URL later (not required for first publish).

### Tablet / foldable / Chromebook screenshots

Optional for v0.4.0; add later if targeting those form factors.

---

## 5. Content rating, target audience, category

### Category

- [ ] **Game** → primary **Racing**
- [ ] Secondary **Casual** (if Console allows a second category)

### Target audience / age

- [ ] Complete **Target audience and content** questionnaire honestly.
- [ ] Declared audience for this resubmission: **6–8**, **9–12**, and **13–15**. Do **not** select 5 and under, 16–17, or 18+.
- [ ] Because children under 13 are included, the app must comply with **Google Play Families Policy**.
- [ ] Confirm COPPA / GDPR only after the build actually treats every user as child-directed (LevelPlay COPPA flags, no AAID, certified ad networks).
- [ ] Store listing and in-game newspaper text must stay appropriate for ages 6–15 (arcade chase, no kidnapping/hostage wording).

### Content rating (IARC questionnaire)

Answer from actual game content (cartoon violence / chase / police theme — no realistic gore expected):

- [ ] Start questionnaire in Play Console → Content ratings.
- [ ] Typical topics to expect: violence (cartoon/fantasy), fear, drugs/alcohol, sexual content, language, controlled user interaction, location sharing, etc.
- [ ] Ads — **Yes**. Users interact with ads.
- [ ] Be consistent across locales; submit and wait for rating certificates before production if Console blocks publish.

### Other App content declarations (tick when done)

- [ ] News apps / COVID / COVID claims — **No** (unless somehow applicable — they are not).
- [ ] Data safety — §8.
- [ ] Ads — **Yes** (Unity LevelPlay / Unity Ads).
- [ ] Advertising ID — **No**. Child-directed apps on API 33+ must not request `AD_ID`; the Android build strips that permission.
- [ ] Government apps — No.
- [ ] Financial features — No.
- [ ] Health — No.
- [ ] **Photos and videos** / **Permissions** declarations if Console asks — align with the merged AAB manifest. Ads SDKs add network access; `AD_ID` must stay absent.

---

## 6. Privacy policy — child-directed ads + when a URL is required

### Project facts (as of this checklist)

- Ads **are** wired: Unity LevelPlay mediation + Unity Ads adapter. No IAP and no analytics SDK for developer collection.
- Every user is treated as child-directed: COPPA on, AAID opted out, Families self-certified networks only.
- `ForceInternetPermission` may still be 0; ads SDKs add network access themselves. Re-check the merged manifest on each AAB.
- Local progress stays on device. Ad SDKs can still transmit limited technical / ad-interaction data.
- In-app privacy text: Main Menu → Opções → Privacidade. Host [PRIVACY_POLICY.md](PRIVACY_POLICY.md) / [privacy-policy.html](privacy-policy.html) at HTTPS and paste that URL into `PrivacyPolicyContent.HostedUrl` plus Play Console.

### Does Play still require a privacy policy URL?

**Yes for production / closed tracks that show a store listing and for completing Data safety.**  
Google’s User Data policy: apps must provide a privacy policy URL in Play Console **even if the app does not collect personal or sensitive user data**. Internal-only testing is more lenient for *displaying* Data safety, but you still need the URL before going wider.

Requirements for the URL:

- Public `https://` page (valid certificate)
- Not a PDF / not behind login / not geofenced
- Clearly titled as a privacy policy
- Names **Code IT Game Studio** and/or **Mouse 'n Chase**
- States what is collected, including child-directed ad processing by LevelPlay / Unity Ads
- Contact method for privacy questions
- Retention/deletion stance (e.g. “no server-side data; uninstall removes local data”)

### Draft policy outline (host this yourself — do not paste as only Console text)

Host a short page, e.g. on the studio site or GitHub Pages:

1. Who we are (Code IT Game Studio; product Mouse 'n Chase).
2. Audience: Mouse 'n Chase is intended for players ages 6 to 15.
3. Data collection: no name, email, phone, precise location, or account. Progress/settings stay on device.
4. Ads: Unity LevelPlay / Unity Ads with child-directed treatment, no personalized ads, no Android advertising ID.
5. Third parties: ad providers above; Google Play services may process install/update/license as part of distributing the app via Google Play.
6. Changes: policy may update; date the page.
7. Contact: email@your-domain

**Decision for you:** pick hosting + final legal wording (this outline is not legal advice).

### In-app privacy link

Play also expects a privacy policy link **or text inside the app**. The Main Menu Options dialog now includes **Privacidade**, which shows the in-app policy text. After hosting, set `PrivacyPolicyContent.HostedUrl` so the same HTTPS page can be opened from that panel.

---

## 7. Data safety form — guidance for this project

Complete under **App content → Data safety**. You are responsible for accuracy.

### Recommended answers with child-directed ads

1. **Does your app collect or share any of the required user data types?** → **Yes** (ad SDK technical / ad interaction data). Do **not** reuse the old “No collection” answer while LevelPlay is in the build.
2. Declare Device or other IDs only if the merged AAB still transmits them. This Families build opts out of AAID and strips `AD_ID`.
3. Ads / analytics purposes: Advertising or marketing. Data shared with ad partners: Yes.
4. Encrypted in transit: Yes, if the ad SDKs use HTTPS (verify current LevelPlay / Unity Ads docs).
5. Privacy policy URL → paste the public URL from §6.

### LevelPlay / Unity Cloud dashboard (required before resubmit)

These flags cannot be confirmed from the repository. Check them in the live dashboards:

- [ ] **LevelPlay** (Unity Grow / ironSource): app flagged **Primarily Directed to Children**. This applies to all users. Mixed Audience is the wrong choice here, because the Play audience is 6–15 and every user is treated as a child.
- [ ] **Unity Ads / Monetization** on Unity Cloud: Monetization → Apps → this app → Monetization → **Child-directed ad network settings** → **This app is primarily targeting children**. Mixed audience = **No**. Only the Organization Owner can edit this.
- [ ] Keep only Families Self-Certified ad networks for this app. Unity Ads 4.0.1+ is on Google’s list. Disable any other network that is not on that list.
- [ ] In-app code already sets `SetCOPPA(true)`, `is_child_directed`, `is_deviceid_optout`, and `UnityAds_coppa` before LevelPlay init. The extra `Google_Family_Self_Certified_SDKS` flag is the mixed-audience restriction; it can stay on as a safety net.
- [ ] Block mature, dating, gambling, and violent creatives.

### Honesty notes (Unity / engine defaults)

- Disabled Unity Analytics/Ads/Purchasing/Crash Reporting in project settings is **necessary but not sufficient forever** — re-check before each major release:
  - [ ] `Packages/manifest.json` still includes `com.unity.services.levelplay`; keep Data safety aligned with ads.
  - [ ] Final AAB manifest has network access for ads and **no** `com.google.android.gms.permission.AD_ID`.
  - [ ] If you later add Crashlytics, extra ad networks, or remote config, **revisit Data safety and the privacy policy before upload**.
- Play defines **collection** as data transmitted **off the device**. Purely local saves are generally not “collected.”
- SDKs you did not author still count if they transmit — always audit third-party plugins.

### When “No” would become wrong

Flip the form (and policy) if you add: analytics, crash reporters that upload logs, ads, cloud saves, account login, leaderboards with PII, etc.

Internal testing only: Data safety display exemption exists for **exclusive** internal-track apps; do not rely on that for closed/production.

---

## 8. Target API / AAB upload notes

| Item | Project / Play expectation |
|------|----------------------------|
| Artifact | **Android App Bundle (.aab)** — not a dual-APK Play upload |
| Signing | Play App Signing recommended; upload key = your release keystore |
| Package | `com.CodeITGameStudio.MouseNChase` |
| `versionName` | `0.4.0` (string users see) |
| `versionCode` | **8** for this Families resubmit; must **strictly increase** every later upload |
| Min SDK | 26 |
| Target SDK | Project set to **API 36**. Confirm Play’s current requirement on upload day ([Target API requirements](https://support.google.com/googleplay/android-developer/answer/11926878)) — as of late 2025/2026 guidance, new apps/updates move toward **API 35+** then **API 36** on the published schedule. |
| ABI | **ARM64** (IL2CPP) required by Play |
| Orientation | Landscape — store screenshots should match |

Upload checklist:

- [ ] Build AAB with release keystore + IL2CPP + ARM64 + App Bundle.
- [ ] Verify package / versionCode / targetSdk in the artifact.
- [ ] Upload to Internal → smoke → promote or re-upload with bumped versionCode.
- [ ] If Play rejects targetSdk, bump `AndroidTargetSdkVersion` in Unity, rebuild, increment versionCode.

---

## 9. End-to-end Console checklist (execute in order)

1. [ ] Create app (Game, free, policies accepted).
2. [ ] Set package via **first correct AAB** only (`com.CodeITGameStudio.MouseNChase`).
3. [ ] Fill store listing EN + PT-BR (title, short, full) — copy from §3.
4. [ ] Upload phone landscape screenshots, feature graphic 1024×500, 512 icon — §4.
5. [ ] Category Racing (+ Casual).
6. [ ] Content rating + target audience ages 6–15 — §5.
7. [ ] Host privacy policy URL; paste in Console (+ in-app link) — §6.
8. [ ] Data safety → declare child-directed ad data — §7.
9. [ ] Internal testing release → tester installs.
10. [ ] Closed testing (optional but recommended).
11. [ ] Production / staged rollout.
12. [ ] Post-launch: crash dashboard, respond to policy emails, bump versionCode for hotfixes.

---

## 10. Decisions the human must make

| Decision | Why |
|----------|-----|
| **Privacy policy URL + hosting** | Required for Data safety / production; draft outline in §6 is not a hosted page. |
| **Store graphics** | Real screenshots, 1024×500 feature graphic, 512 icon — not generated in this repo. |
| **Primary store language** | PT-BR vs EN as default listing language. |
| **Age / Families** | Declare 6–8, 9–12, and 13–15 and keep the Families / child-directed ads setup. |
| **Countries** | All countries vs launch markets subset. |
| **Staged rollout %** | Risk tolerance on first production. |
| **In-app privacy link** | Main Menu → Opções → Privacidade already shows the policy text; after hosting, set `PrivacyPolicyContent.HostedUrl`. |
| **Contact email / website** | Public developer contact on listing. |

---

## References (official)

- [Target API level requirements](https://support.google.com/googleplay/android-developer/answer/11926878)
- [Data safety](https://support.google.com/googleplay/android-developer/answer/10787469)
- [User data / privacy policy](https://support.google.com/googleplay/android-developer/answer/10144311)
- [Preview assets (icon, feature graphic, screenshots)](https://support.google.com/googleplay/android-developer/answer/9866151)
- [Prepare app for review](https://support.google.com/googleplay/android-developer/answer/9859455)

*Last updated for Families Policy resubmit — package `com.CodeITGameStudio.MouseNChase`, versionCode 8, audience ages 6–15. Re-audit SDKs and Play policy links before each store submission.*
