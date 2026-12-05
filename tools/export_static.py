"""
Crawl the running site and save it as static files for GitHub Pages.

Usage:  python tools/export_static.py http://localhost:5000 /PhysicsRevision out_dir

- Starts at <base>/ and follows every same-site href/src (query strings and #hashes are dropped;
  the site keeps filters in the hash, so nothing is lost).
- HTML pages are saved as "<path>.html" (GitHub Pages serves /foo from foo.html) and the home page
  as "index.html". Everything else (CSS, JS, SVG, icons) is saved at its exact path.
- Exits with an error if any linked URL does not return 200, so broken links fail the build.
"""
import os
import re
import sys
import urllib.error
import urllib.parse
import urllib.request
from collections import deque

origin, base, out = sys.argv[1].rstrip("/"), sys.argv[2].rstrip("/"), sys.argv[3]
LINK = re.compile(r'(?:href|src)\s*=\s*"([^"]+)"', re.I)

queue, seen, failed = deque([base + "/"]), {base + "/"}, []
pages = assets = 0


def local_path(url_path: str, is_html: bool) -> str:
    rel = url_path[len(base):].lstrip("/")
    if is_html:
        rel = "index.html" if rel in ("", "index") else rel.rstrip("/") + ".html"
    return os.path.join(out, *rel.split("/"))


while queue:
    path = queue.popleft()
    try:
        with urllib.request.urlopen(origin + urllib.parse.quote(path, safe="/%-._~"), timeout=30) as resp:
            body, ctype = resp.read(), resp.headers.get("Content-Type", "")
    except urllib.error.HTTPError as e:
        failed.append(f"{e.code} {path}")
        continue

    is_html = ctype.startswith("text/html")
    target = local_path(path, is_html)
    os.makedirs(os.path.dirname(target), exist_ok=True)
    with open(target, "wb") as f:
        f.write(body)

    if is_html:
        pages += 1
        for link in LINK.findall(body.decode("utf-8", "replace")):
            link = link.replace("&amp;", "&").split("#")[0].split("?")[0]
            if not link or link.startswith(("http:", "https:", "mailto:", "data:", "//")):
                continue
            if not link.startswith("/"):
                link = urllib.parse.urljoin(path, link)
            link = urllib.parse.unquote(link)
            if link.startswith(base + "/") and link not in seen:
                seen.add(link)
                queue.append(link)
    else:
        assets += 1

# GitHub Pages: no Jekyll processing, and a friendly 404 page.
open(os.path.join(out, ".nojekyll"), "w").close()
with open(os.path.join(out, "404.html"), "w", encoding="utf-8") as f:
    f.write(f'<!DOCTYPE html><meta charset="utf-8"><title>Page not found</title>'
            f'<meta http-equiv="refresh" content="3; url={base}/">'
            f'<p style="font-family:system-ui;padding:2rem">Page not found – taking you to the '
            f'<a href="{base}/">dashboard</a>…</p>')

print(f"Exported {pages} pages and {assets} assets to {out}")
if failed:
    print("Broken links:\n  " + "\n  ".join(failed))
    sys.exit(1)
