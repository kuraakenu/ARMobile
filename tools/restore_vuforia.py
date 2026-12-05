"""Restore the official SDK from the developer's local Vuforia installer."""
import argparse
import hashlib
from pathlib import Path
import shutil
import tarfile
import tempfile


def main():
    filename = "com.ptc.vuforia.engine-11.4.4.tgz"
    checksum = "47a1a1d41a5268e30910ba4ca9f8650cbe6c1cb3abdcb87163355d02359d7bab"
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("installer", type=Path)
    args = parser.parse_args()
    destination = Path(__file__).resolve().parents[1] / "Packages" / filename
    with tarfile.open(args.installer) as archive:
        for entry in archive:
            if not entry.name.endswith("/pathname"):
                continue
            path = archive.extractfile(entry).read().decode().strip()
            if path.split("/")[-1] != filename:
                continue
            member = entry.name.rsplit("/", 1)[0] + "/asset"
            with tempfile.TemporaryDirectory(dir=destination.parent) as scratch:
                candidate = Path(scratch) / filename
                with candidate.open("wb") as output:
                    shutil.copyfileobj(archive.extractfile(member), output)
                with candidate.open("rb") as data:
                    digest = hashlib.sha256()
                    for block in iter(lambda: data.read(1024 * 1024), b""):
                        digest.update(block)
                if digest.hexdigest() != checksum:
                    raise SystemExit("Isi SDK berbeda dari paket 11.4.4 yang digunakan proyek.")
                candidate.replace(destination)
            print(destination)
            return
    raise SystemExit(f"{filename} tidak ditemukan di dalam installer.")


if __name__ == "__main__":
    main()
