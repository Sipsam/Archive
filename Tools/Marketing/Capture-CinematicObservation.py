"""Run one internal sequence take using the Development Relay driver and HWND WGC recorder."""

import contextlib
import json
import os
import re
import subprocess
import sys
import time
import winreg
from pathlib import Path

root = Path(__file__).resolve().parents[2]
GRAPHICS = "TwinEdge.GraphicsSettings_h3456722908"
REGISTRY = r"Software\DefaultCompany\MyGame"


def prefs(key):
    return {
        name: (value, kind)
        for name, value, kind in (
            winreg.EnumValue(key, i) for i in range(winreg.QueryInfoKey(key)[1])
        )
        if name.startswith(("TwinEdge.", "Screenmanager", "unity."))
    }


@contextlib.contextmanager
def preserve():
    with winreg.CreateKeyEx(
        winreg.HKEY_CURRENT_USER,
        REGISTRY,
        access=winreg.KEY_READ | winreg.KEY_SET_VALUE,
    ) as key:
        before = prefs(key)
        try:
            yield key
        finally:
            after = prefs(key)
            for name in after.keys() - before.keys():
                winreg.DeleteValue(key, name)
            for name, (value, kind) in before.items():
                if after.get(name) != (value, kind):
                    winreg.SetValueEx(key, name, 0, kind, value)
            if prefs(key) != before:
                raise RuntimeError("Inspect Player preferences")


specs = {
    "grips": ("mountain", "trailer-first-pole", "SH03", "host", 20),
    "ascent": ("mountain", "trailer-pole-rotate", "SH04", "client", 19),
    "pivot": ("mountain", "trailer-pole-rotate", "SH04", "host", 20),
    "timber": ("summit", "trailer-first-timber", "SH07", "host", 22),
    "steps": ("mountainEntry", "normal-spawns", "SH03", "host", 25),
    "hook-launch": ("trailerLaunch", "trailer-mountain-launch", "SH38", "client", 8),
    "launch": ("trailerLaunch", "trailer-mountain-launch", "SH38", "client", 22),
    "strike": ("trailerContest", "trailer-pvp-strike", "SH32", "client", 15),
    "collapse": ("finish", "trailer-bridge-collapse", "SH37", "client", 22),
    "jump": ("trailerCavern", "trailer-underground-first", "SH18", "client", 24),
    "raft": ("riverDownstream", "lower-boarding", "SH11", "host", 25),
    "corridor": ("trailerCorridor", "trailer-corridor", "SH23", "host", 25),
    "sewer": ("trailerCorridor", "trailer-sewer-movement", "SH31", "client", 25),
}
mode, take = sys.argv[1:]
if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_-]{0,63}", take):
    raise ValueError("Use a single alphanumeric take name")
case, marker, legacy, primary, sec = specs[mode]
out = root / "Docs/Development/Trailer/V9" / take
out.mkdir(parents=True)
build = (
    root
    / os.getenv("TWIN_EDGE_V3_BUILD", "Builds/V3CinematicProduction")
    / "V3Gameplay.exe"
)
plans = root / "Docs/Development/Gameplay/V1"
peers = {}


def wait_for(condition, seconds):
    end = time.monotonic() + seconds
    while time.monotonic() < end and all(p.poll() is None for p in peers.values()):
        if condition():
            return
        if list(out.glob("*full-match-failure.txt")):
            break
        time.sleep(0.1)
    raise RuntimeError(
        f"Missing capture prerequisite for {mode}; inspect peer logs in {out}"
    )


with preserve() as key:
    try:
        for role in ("host", "client"):
            active = role == primary
            settings = dict(
                version=2,
                preset=3,
                scale=100 if active else 50,
                shadows=2 if active else 0,
                distance=50 if active else 25,
                ssaoQuality=0,
                limit=30,
                vsync=False,
                showFps=False,
            )
            winreg.SetValueEx(
                key,
                GRAPHICS,
                0,
                winreg.REG_BINARY,
                json.dumps(settings).encode() + b"\0",
            )
            for name, suffix, value in [
                ("Music", 3196120718, 0),
                ("Master", 2795163251, 100),
                ("GameplaySfx", 3642123976, 100),
                ("Ambience", 551012453, 100),
                ("UI", 909351059, 81),
                ("CharacterVoice", 481501344, 64),
            ]:
                winreg.SetValueEx(
                    key,
                    f"TwinEdge.Audio.{name}Percent_h{suffix}",
                    0,
                    winreg.REG_DWORD,
                    value,
                )
            flags = (
                ["-cinematicShot", "steps" if mode in ("grips", "pivot") else mode]
                if active
                else ["-noaudio"]
            )
            peers[role] = subprocess.Popen(
                [
                    str(build),
                    "-force-d3d11",
                    *flags,
                    "-screen-fullscreen",
                    "0",
                    "-popupwindow",
                    "-screen-width",
                    "1280" if active else "640",
                    "-screen-height",
                    "720" if active else "360",
                    "-runInBackground",
                    "-trailerCapePreview",
                    "-twinAudioTrace",
                    "-trailerCuts",
                    marker,
                    "-fullMatchRelay",
                    role,
                    "-fullMatchEvidence",
                    str(out),
                    "-fullMatchLink",
                    case,
                    "-trailerProbeFps",
                    "30",
                    "-trailerProbeAlias",
                    "A" if role == "host" else "B",
                    "-mountainPolePlan",
                    str(plans / "MountainPole/ContinuousPlan.json"),
                    "-returnPlan",
                    str(plans / "MountainReturn/Route.json"),
                    "-logFile",
                    str(out / (role + ".log")),
                ],
                cwd=out,
            )
            wait_for(lambda: (out / (role + "-environment.txt")).is_file(), 50)
        for prelude in {
            "pivot": ["trailer-first-pole"],
            "ascent": ["trailer-first-pole"],
            "collapse": ["trailer-first-timber"],
            "sewer": ["trailer-corridor"],
        }.get(mode, []):
            wait_for(lambda: (out / ("host-" + prelude + "-ready.txt")).exists(), 150)
            (out / (prelude + "-recording.txt")).touch()
        wait_for(
            lambda: (
                (out / "observer.tsv").exists()
                and any(out.glob("*-" + marker + "-ready.txt"))
            ),
            340,
        )
        cmd = [
            "powershell",
            "-NoProfile",
            "-File",
            str(root / "Tools/Marketing/Capture-TrailerGameplay.ps1"),
            "-Mode",
            "Short",
            "-Shot",
            legacy,
            "-TakeId",
            take,
            "-PlayerId",
            str(peers[primary].pid),
            "-Seconds",
            str(sec),
            "-WarmupSeconds",
            "0",
            "-NativeTools",
            str(root / "Docs/Development/Trailer/V3"),
            "-RecordingSignal",
            str(out / (marker + "-recording.txt")),
        ]
        with (out / "recorder.log").open("wb") as log:
            work = root / "Marketing/Working/Gameplay" / legacy / take
            proc = subprocess.Popen(
                cmd, stdout=log, stderr=log, creationflags=subprocess.CREATE_NO_WINDOW
            )
            try:
                wait_for(
                    lambda: (
                        (work / "frames.bgra").exists()
                        and (work / "frames.bgra").stat().st_size > 1280 * 720 * 4 * 4
                    ),
                    25,
                )
                (out / (marker + "-recording.txt")).touch()
                if proc.wait(sec + 25):
                    raise RuntimeError("WGC recorder failed")
            finally:
                if proc.poll() is None:
                    proc.wait(sec + 25)
            (out / "observer-stop").touch()
            time.sleep(0.65)
            subprocess.run(
                [
                    "powershell",
                    "-NoProfile",
                    "-File",
                    str(root / "Tools/Marketing/Capture-TrailerGameplay.ps1"),
                    "-Mode",
                    "Encode",
                    "-Take",
                    str(work),
                ],
                stdout=log,
                stderr=log,
                check=True,
                creationflags=subprocess.CREATE_NO_WINDOW,
            )
    finally:
        (out / "observer-stop").touch()
        time.sleep(0.7)
        for p in peers.values():
            if p.poll() is None:
                subprocess.run(
                    [
                        "powershell",
                        "-NoProfile",
                        "-Command",
                        f"(Get-Process -Id {p.pid} -ErrorAction SilentlyContinue).CloseMainWindow()",
                    ],
                    stdout=subprocess.DEVNULL,
                    stderr=subprocess.DEVNULL,
                    creationflags=subprocess.CREATE_NO_WINDOW,
                )
                try:
                    p.wait(timeout=6)
                except subprocess.TimeoutExpired:
                    p.terminate()
                    p.wait(5)
