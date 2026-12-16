# RAHUL_SETUP.md (v2) — steps only you can do

**The plan in one line:** your laptop never runs Unity. The cloud signs in to Unity with your account's email + password (stored as hidden GitHub secrets), creates the project, compiles, tests and builds the game for free, and you download the finished game to play.

```
 AI writes code ──commit──► push ──► GitHub cloud (16 GB RAM, free on public repos)
                                        ├─ compile + run tests
                                        └─ build Linux game (and Android APK when asked)
 You ◄── tools/ai.sh fetch-linux + play ◄──┘
```

Do the steps in order. Run every command in a **normal terminal**, never inside OpenCode/Freebuff.
**Never type a password into an AI chat.**

---

## Step 1 — Get your Unity account ready for the cloud
The cloud logs in to Unity with your email + password, with nobody there to type a code. So the account needs:
- **A password.** If you sign in to Unity with Google or Apple, go to https://id.unity.com and set a password for your Unity ID.
- **Two-step verification OFF.** The cloud can't type the code from your phone or email. If yours is on, either turn it off at https://id.unity.com, or (safer) make a second free Unity account just for the cloud, with no 2-step and a long unique password, sign in to Hub with it once and add the free Personal licence, then sign out.
- **The free Personal licence accepted once.** You already did this in Hub today (it shows "Personal").

## Step 2 — Install GitHub CLI (`gh`) and log in
```bash
sudo pacman -S github-cli
gh auth login          # choose: GitHub.com → HTTPS → Login with a web browser
gh auth setup-git      # lets git push use your gh login
```

## Step 3 — Unity Hub: nothing more to do
You don't need the licence file anymore. Unity's new Hub no longer makes one (it only writes `UnityEntitlementLicense.xml`), and the cloud now signs in with email + password instead. Your "Personal" licence in Hub is enough.

## Step 4 — Make the PUBLIC GitHub repo and add the 2 secrets
Secrets are stored inside GitHub, hidden. Nobody, including the AIs, can read them back.
```bash
gh repo create dune-glider --public --description "Open-world desert sand-glider game (Unity)"
REPO="$(gh api user -q .login)/dune-glider"
gh secret set UNITY_EMAIL    --repo "$REPO"     # it asks: type your Unity email, Enter
gh secret set UNITY_PASSWORD --repo "$REPO"     # it asks: type your Unity password, Enter
gh secret list --repo "$REPO"                   # should list the 2 names (values stay hidden)
```
**Public means:** anyone on the internet can see the code and art. They can't change it, and the `LICENSE` file ("All rights reserved") says they may not legally reuse it. Secrets stay hidden. If you later want it private, cloud minutes stop being unlimited (2,000 free minutes/month on a free account, roughly 50–100 cloud checks).

## Step 5 — Sign out of Hub
Hub → account icon → **Sign out**, then close Hub. This frees your free licence "seat" so the cloud can use it.
You don't need Hub again. To free disk space you can delete it: `rm ~/Applications/UnityHub-x86_64.AppImage ~/Applications/unityhub.sh ~/.local/share/applications/unityhub.desktop`

## Step 6 — Put the starter pack in place
```bash
mkdir -p ~/games && cd ~/games
unzip ~/Downloads/starter_v2.zip
ls ~/games/dune-glider-starter-v2
```

## Step 7 — Hand over to the AI
```bash
mkdir -p ~/games/dune-glider && cd ~/games/dune-glider
opencode        # or: freebuff
```
Paste the prompt from `PROMPT_00_setup.md`. The AI pushes the starter files; the cloud then creates the Unity project (5–15 min) and does the first full check (20–40 min).

---

## Play-testing (whenever a task says "Rahul play-tests")
```bash
cd ~/games/dune-glider
tools/ai.sh fetch-linux    # downloads the newest working build from the cloud
tools/ai.sh play           # opens the game in a 1280×720 window
```
A built game needs far less RAM than the Unity editor. Close the browser first anyway.

## Get the Android APK (later, from task T19)
```bash
cd ~/games/dune-glider
gh workflow run android.yml          # starts the cloud Android build (20–40 min)
gh run list --workflow android.yml   # wait until it shows "completed success"
ID=$(gh run list --workflow android.yml --status success -L 1 --json databaseId -q '.[0].databaseId')
gh run download "$ID" -n Build-Android -D ~/Downloads/dune-apk
```
Copy the `.apk` to any Android 8+ phone and install it (allow "install unknown apps"). Play Store release needs a proper signing key later; that's a separate step.

---

## Cloud problems (what the AI may tell you)
| AI says | What to do |
|---|---|
| "licence / license error" or "2FA" | Run Step 4's `UNITY_EMAIL`, `UNITY_PASSWORD` lines again (typo?). Check two-step verification is off (Step 1). Make sure you're signed out of Hub everywhere. |
| "CANCELLED" | Not an error: the free licence lets only one cloud job run at a time, so a newer run replaced a waiting one. The AI re-runs it. |
| "manifest unknown" / "No such image" | The project's Unity version has no cloud image. The project is pinned to 6000.7.0f1; don't change it. Tell me. |
| "bootstrap failed" | The cloud couldn't create the project from Unity's template. Tell me; the fallback is creating it once in the Unity editor. |
| "gh is not logged in" | `gh auth login` |
| "no GitHub repo connected" | Step 4 wasn't done, or PROMPT_00 didn't finish. Tell the AI to re-run PROMPT_00. |
| Cloud keeps failing for a reason nobody understands | Tell me in the dune channel. Fallbacks: GameCI's Discord help, or local checks with big swap (`FORCE_LOCAL=1 tools/ai.sh check`, very slow). |

## Known Arch / Hyprland problems (only if you ever open the Unity editor)
| Problem | Fix |
|---|---|
| Menus/dropdowns open in the wrong place or vanish | Unity runs through XWayland. Make windows of class `Unity` float in your `hyprland.lua` (your config is Lua; old `hyprland.conf` examples won't work). |
| "Pipe error !" | Handled by `ulimit -n 4096` in the launcher. |
| Error mentions `libxml2.so.2` | `sudo pacman -S libxml2-legacy` (only for that exact error). |
| Laptop freezes | Out of RAM. Close everything, check swap. |
