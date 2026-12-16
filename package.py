"""Package the verified build and the two optional CS2 client configs."""
from pathlib import Path
from xml.etree import ElementTree
from zipfile import ZipFile, ZipInfo, ZIP_DEFLATED

root = Path(__file__).resolve().parent
version = ElementTree.parse(root / "src/MatchZyRadio.csproj").findtext(".//Version")
plugin = Path("addons/counterstrikesharp/plugins/MatchZyRadio")
(root / plugin).mkdir(parents=True, exist_ok=True)
(root / "dist").mkdir(exist_ok=True)


def package(kind, files):
    output = root / "dist" / f"MatchZyRadio-{version}-{kind}.zip"
    with ZipFile(output, "w") as archive:
        for path, data in files.items():
            info = ZipInfo(path.as_posix())
            info.create_system = 3
            info.external_attr = 0o100644 << 16
            archive.writestr(info, data, compress_type=ZIP_DEFLATED)
    with ZipFile(output) as archive:
        for path, data in files.items():
            if archive.read(path.as_posix()) != data:
                raise ValueError(f"Bad archive entry {path}")
    print(output.name)


server = {}
for name in ("MatchZyRadio.dll", "MatchZyRadio.deps.json", "menu.json"):
    data = (root / "artifacts" / plugin / name).read_bytes()
    (root / plugin / name).write_bytes(data)
    server[plugin / name] = data
for name in ("LICENSE", "INSTALACE.md"):
    server[plugin / name] = (root / name).read_bytes()
package("server", server)
package("binds", {Path(name): (root / "client" / name).read_bytes()
                  for name in ("mzradio.cfg", "mzdefaults.cfg")})

# Keep the optional, manually loaded build outside the plugin discovery tree.
manual = Path("addons/counterstrikesharp/manual/MatchZyRadio")
manual_files = {manual / path.name: data for path, data in server.items()
                if path.name != "INSTALACE.md"}
manual_files[Path("RUCNI-START.md")] = (root / "RUCNI-START.md").read_bytes()
package("manual", manual_files)

package("toggle", {Path(name): (root / "client" / name).read_bytes()
                   for name in ("mztoggle.cfg", "mzdefaults.cfg")})
