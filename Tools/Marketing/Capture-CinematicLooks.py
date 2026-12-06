"""Render one new D3D11 take from the repository root with the pinned Windows Editor."""
import argparse
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]


def capture(take):
    version = (ROOT / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1]
    unity = Path(os.environ.get("TWIN_EDGE_UNITY") or
                 Path(os.environ["ProgramFiles"]) / "Unity/Hub/Editor" / version / "Editor/Unity.exe")
    take = take.resolve()
    if take.exists():
        raise FileExistsError(take)
    take.parent.mkdir(parents=True, exist_ok=True)
    # The pinned Shader Graph importer sometimes normalizes only this YAML file's newlines.
    settings = ROOT / "ProjectSettings/ShaderGraphSettings.asset"
    before = settings.read_bytes()
    try:
        subprocess.run([str(unity), "-batchmode", "-force-d3d11", "-quit", "-projectPath", str(ROOT),
                        "-executeMethod", "TwinEdge.Marketing.Editor.CinematicLookDevelopment.Capture",
                        "-logFile", str(take) + ".log"], cwd=ROOT, check=True,
                       env={**os.environ, "TWIN_EDGE_LOOK_TAKE": str(take)})
    finally:
        after = settings.read_bytes()
        if after != before:
            if after.replace(b"\r\n", b"\n") != before.replace(b"\r\n", b"\n"):
                raise RuntimeError(f"Inspect unexpected content change in {settings}")
            settings.write_bytes(before)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("take", type=Path)
    capture(parser.parse_args().take)
