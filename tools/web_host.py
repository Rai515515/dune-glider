# Lays out a built WebGL zip for hosting from a git branch: big files are read from
# raw.githubusercontent.com (split under GitHub's size limit), the page itself via raw.githack.com.
import os, re, subprocess, sys, zipfile

REPO, BRANCH, PART = "Rai515515/dune-glider", "p4-web-files", 10 * 1024 * 1024
zip_path, site = sys.argv[1], sys.argv[2]
zipfile.ZipFile(zip_path).extractall(site)


def git(*a):
    return subprocess.run(["git", "-C", site, *a], check=True, capture_output=True, text=True).stdout.strip()


index = open(f"{site}/index.html", encoding="utf-8").read()
os.rename(f"{site}/index.html", f"{site}/../index.html.built")
parts = {}
for key in ("dataUrl", "codeUrl"):
    name = re.search(key + r': buildUrl \+ "/([^"]+)"', index).group(1)
    path = f"{site}/Build/{name}"
    blob = open(path, "rb").read()
    os.remove(path)
    parts[key] = []
    for i in range(0, len(blob), PART):
        parts[key].append(f"Build/{name}.{i // PART:02d}")
        open(f"{site}/{parts[key][-1]}", "wb").write(blob[i:i + PART])
    print(name, len(blob), len(parts[key]), "parts")
    index = re.sub(key + r': buildUrl \+ "/[^"]+",', key + ": null,", index)

git("init", "-q", "-b", BRANCH)
git("config", "user.name", "github-actions")
git("config", "user.email", "41898282+github-actions[bot]@users.noreply.github.com")
git("add", "-A")
git("commit", "-qm", "Test web build files [skip ci]")
files_sha = git("rev-parse", "HEAD")

# The page fetches the parts, joins them and hands Unity one local address each.
loader = """
var rawBase = "";    // same site as the page; files of %s at %s
var parts = %r;
var got = 0, total = parts.dataUrl.length + parts.codeUrl.length;
async function join(list) {
  var pieces = [];
  for (var p of list) {
    var blob = null, why = "";
    for (var t = 0; t < 4 && !blob; t++) {
      try {
        var r = await fetch(rawBase + p);
        if (r.ok) blob = await r.blob(); else why = "status " + r.status;
      } catch (e) { why = e.message; }
      if (!blob) await new Promise(function (ok) { setTimeout(ok, 1500 * (t + 1)); });
    }
    if (!blob) throw new Error("Download failed: " + p + " (" + why + ")");
    pieces.push(blob);
    how.textContent = "Downloading " + (++got) + " of " + total + " (about 130 MB)";
  }
  return URL.createObjectURL(new Blob(pieces));
}
config.cacheControl = function () { return "no-store"; };
""" % (REPO, files_sha, parts)

a = "script.onload = () => {\n  createUnityInstance("
b = 'script.onload = async () => {\n  try { config.dataUrl = await join(parts.dataUrl); config.codeUrl = await join(parts.codeUrl); }\n' \
    '  catch (e) { warn.textContent = e.message + " - please reload"; warn.style.display = "block"; return; }\n  createUnityInstance('
assert a in index
index = index.replace(a, b).replace('var script = document.createElement("script");',
                                    loader + 'var script = document.createElement("script");')
open(f"{site}/index.html", "w", encoding="utf-8").write(index)

links = "".join(f'<li><a href="index.html?chapter={n}">{t}</a></li>' for n, t in enumerate(
    ["Chapter 2: earn trust", "Chapter 3: the truth", "Chapter 4: the war for the roads",
     "Chapter 5: the last shipment", "Chapter 6: free roam", "Ending film"], 2))
open(f"{site}/chapters.html", "w", encoding="utf-8").write(
    '<!DOCTYPE html><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">'
    '<title>Dune Glider P4 test</title><body style="background:#121428;color:#f6ead0;font:18px/1.8 Georgia;padding:24px">'
    '<style>a{color:#e2a842}</style><h1>Dune Glider: P4 test build</h1><p>Game code from commit b83149a plus chapter links. '
    'Desktop Chrome or Edge. First load about 130 MB.</p><p><a href="index.html">Play from the start</a></p>'
    f'<p>Each chapter link starts fresh in its own save slot.</p><ul>{links}</ul>')

git("add", "-A")
git("commit", "-qm", "Test web page [skip ci]")
page_sha = git("rev-parse", "HEAD")
token = os.environ["GH_TOKEN"]
subprocess.run(["git", "-C", site, "push", "-q", "-f",
                f"https://x-access-token:{token}@github.com/{REPO}.git", BRANCH], check=True)
print(f"::notice::PAGE https://rawcdn.githack.com/{REPO}/{page_sha}/index.html")
