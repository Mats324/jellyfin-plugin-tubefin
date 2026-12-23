"""Build the plugin zip and the repository manifest. Standard library only.

python tools/package.py --url https://github.com/OWNER/REPO/releases/download/v1.0.0.0
"""

import argparse
import hashlib
import json
import re
import subprocess
import zipfile
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "src" / "Jellyfin.Plugin.TubeFin"
TARGET_ABI = "12.4.0.0"
INFO = {
    "guid": "6f0b1c52-3d0e-4d5a-9a57-2f6c1f1e7b94",
    "name": "TubeFin",
    "description": "Sorts YouTube videos into categories by editable rules, cleans titles and descriptions, keeps useful "
                   "tags and builds collections with covers. Edits made by hand in Jellyfin are kept.",
    "overview": "Organizes YouTube videos into categories and collections",
    "category": "Metadata",
}


def check_private(dll: Path) -> None:
    """Refuse a DLL that names the folders, and so often the person, it was built by."""
    data = dll.read_bytes()
    for folder in {str(ROOT), str(Path.home())}:
        if any(folder.encode(e) in data for e in ("utf-8", "utf-16-le")):
            raise SystemExit(f"{dll.name} contains a private path")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--url", required=True, help="folder the zip will be downloaded from")
    parser.add_argument("--owner", default="tubefin", help="name shown as the author")
    parser.add_argument("--changelog", default="See the release notes.")
    parser.add_argument("--manifest", type=Path, help="existing manifest whose older versions are kept")
    args = parser.parse_args()

    version = re.search(r"<Version>(.+?)</Version>", (PROJECT / "Jellyfin.Plugin.TubeFin.csproj").read_text("utf-8"))[1]
    subprocess.run(["dotnet", "build", str(PROJECT), "-c", "Release", "-v", "q", "--nologo", "--no-incremental"], check=True)

    dist = ROOT / "dist"
    dist.mkdir(exist_ok=True)
    package = dist / f"tubefin_{version}.zip"
    with zipfile.ZipFile(package, "w", zipfile.ZIP_DEFLATED) as archive:
        name = "Jellyfin.Plugin.TubeFin.dll"
        dll = PROJECT / "bin" / "Release" / "net10.0" / name
        check_private(dll)
        archive.write(dll, name)

    versions = []
    if args.manifest and args.manifest.exists():
        versions = [v for v in json.loads(args.manifest.read_text("utf-8"))[0]["versions"] if v["version"] != version]
    versions.insert(0, {
        "version": version,
        "changelog": args.changelog,
        "targetAbi": TARGET_ABI,
        "sourceUrl": f"{args.url.rstrip('/')}/{package.name}",
        # Jellyfin checks an MD5 sum: it detects damage, not tampering.
        "checksum": hashlib.md5(package.read_bytes()).hexdigest(),
        "timestamp": datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
    })
    manifest = [INFO | {"owner": args.owner, "versions": versions}]
    (dist / "manifest.json").write_text(json.dumps(manifest, indent=2, ensure_ascii=False) + "\n", "utf-8")
    print(package, dist / "manifest.json", sep="\n")


if __name__ == "__main__":
    main()
