"""Screenshot diff runner and pixel-comparison utility for Valkyrie UI screens."""

from __future__ import annotations

import argparse
import os
import shutil
import subprocess
import tempfile
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, List, Optional, Sequence

from PIL import Image, ImageChops

DEFAULT_CHANNEL_TOLERANCE = 12
DEFAULT_MAX_MISMATCH_RATIO = 0.015
DEFAULT_PER_FILE_THRESHOLDS: Dict[str, float] = {
    "02_main_menu.png": 0.06,
    "04_quest_selection.png": 0.25,
    "10_quest_editor_token.png": 0.03,
    "30_descent_main_menu.png": 0.06,
}


@dataclass(frozen=True)
class DiffResult:
    """Comparison outcome for a single screenshot against its baseline."""

    name: str
    passed: bool
    mismatch_ratio: float
    mean_abs_diff: float
    size_mismatch: bool = False
    diff_path: Optional[Path] = None
    message: str = ""


def compare_images(
    baseline_path: Path,
    actual_path: Path,
    diff_path: Optional[Path] = None,
    channel_tolerance: int = DEFAULT_CHANNEL_TOLERANCE,
    max_mismatch_ratio: float = DEFAULT_MAX_MISMATCH_RATIO,
) -> DiffResult:
    """Compare two RGB screenshots and optionally emit a red-highlighted diff PNG."""
    if not baseline_path.exists():
        return DiffResult(
            name=baseline_path.name,
            passed=False,
            mismatch_ratio=1.0,
            mean_abs_diff=255.0,
            message=f"Missing baseline: {baseline_path}",
        )
    if not actual_path.exists():
        return DiffResult(
            name=baseline_path.name,
            passed=False,
            mismatch_ratio=1.0,
            mean_abs_diff=255.0,
            message=f"Missing actual screenshot: {actual_path}",
        )

    with Image.open(baseline_path) as base_raw, Image.open(actual_path) as act_raw:
        base = base_raw.convert("RGB")
        actual = act_raw.convert("RGB")
        if base.size != actual.size:
            return DiffResult(
                name=baseline_path.name,
                passed=False,
                mismatch_ratio=1.0,
                mean_abs_diff=255.0,
                size_mismatch=True,
                message=f"Size mismatch: baseline {base.size} vs actual {actual.size}",
            )

        diff = ImageChops.difference(base, actual)
        get_pixels = getattr(diff, "get_flattened_data", diff.getdata)
        diff_data = get_pixels()
        total_pixels = base.width * base.height
        changed_indices: List[bool] = []
        channel_sum = 0
        mismatched = 0

        for r, g, b in diff_data:
            channel_sum += r + g + b
            is_diff = max(r, g, b) > channel_tolerance
            changed_indices.append(is_diff)
            if is_diff:
                mismatched += 1

        mismatch_ratio = mismatched / total_pixels if total_pixels else 0.0
        mean_abs_diff = channel_sum / (total_pixels * 3) if total_pixels else 0.0
        passed = mismatch_ratio <= max_mismatch_ratio

        written_diff: Optional[Path] = None
        if not passed and diff_path is not None:
            diff_path.parent.mkdir(parents=True, exist_ok=True)
            highlighted = Image.new("RGB", actual.size)
            act_get_pixels = getattr(actual, "get_flattened_data", actual.getdata)
            act_pixels = list(act_get_pixels())
            out_pixels = [
                (255, 45, 45) if changed else (px[0] // 3, px[1] // 3, px[2] // 3)
                for px, changed in zip(act_pixels, changed_indices)
            ]
            highlighted.putdata(out_pixels)
            highlighted.save(diff_path)
            written_diff = diff_path

        return DiffResult(
            name=baseline_path.name,
            passed=passed,
            mismatch_ratio=mismatch_ratio,
            mean_abs_diff=mean_abs_diff,
            diff_path=written_diff,
            message=(
                f"{mismatch_ratio * 100:.2f}% pixels differ (limit {max_mismatch_ratio * 100:.2f}%)"
                if not passed
                else "OK"
            ),
        )


def compare_directories(
    baseline_dir: Path,
    actual_dir: Path,
    diff_dir: Optional[Path] = None,
    channel_tolerance: int = DEFAULT_CHANNEL_TOLERANCE,
    default_max_mismatch_ratio: float = DEFAULT_MAX_MISMATCH_RATIO,
    per_file_thresholds: Optional[Dict[str, float]] = None,
) -> List[DiffResult]:
    """Compare all baseline PNGs against corresponding screenshots in actual_dir."""
    thresholds = dict(DEFAULT_PER_FILE_THRESHOLDS)
    if per_file_thresholds:
        thresholds.update(per_file_thresholds)

    baselines = sorted(baseline_dir.glob("*.png"))
    results: List[DiffResult] = []
    for base_path in baselines:
        limit = thresholds.get(base_path.name, default_max_mismatch_ratio)
        actual_path = actual_dir / base_path.name
        out_diff = (diff_dir / f"diff_{base_path.name}") if diff_dir else None
        results.append(
            compare_images(
                base_path,
                actual_path,
                diff_path=out_diff,
                channel_tolerance=channel_tolerance,
                max_mismatch_ratio=limit,
            )
        )
    return results


def update_baselines(actual_dir: Path, baseline_dir: Path) -> List[Path]:
    """Copy captured PNG screenshots from actual_dir into baseline_dir."""
    baseline_dir.mkdir(parents=True, exist_ok=True)
    copied: List[Path] = []
    for src in sorted(actual_dir.glob("*.png")):
        dst = baseline_dir / src.name
        shutil.copy2(src, dst)
        copied.append(dst)
    return copied


def capture_screenshots(
    exe_path: Path,
    out_dir: Path,
    width: int = 1280,
    height: int = 720,
    timeout_sec: int = 120,
) -> None:
    """Launch Valkyrie in automated screenshot audit mode and wait for exit."""
    if not exe_path.exists():
        raise FileNotFoundError(f"Executable not found: {exe_path}")
    out_dir.mkdir(parents=True, exist_ok=True)
    env = dict(os.environ)
    env["VALKYRIE_AUDIT_DIR"] = str(out_dir)
    proc = subprocess.run(
        [
            str(exe_path),
            "-screen-fullscreen",
            "0",
            "-screen-width",
            str(width),
            "-screen-height",
            str(height),
        ],
        env=env,
        timeout=timeout_sec,
        check=False,
    )
    if proc.returncode != 0:
        raise RuntimeError(f"Valkyrie exited with code {proc.returncode}")


def main(argv: Optional[Sequence[str]] = None) -> int:
    """CLI entrypoint for capturing and diffing Valkyrie UI screenshots."""
    repo_root = Path(__file__).resolve().parents[2]
    parser = argparse.ArgumentParser(description="Valkyrie UI screenshot diff runner")
    parser.add_argument(
        "--exe",
        type=Path,
        default=repo_root / "build" / "win" / "valkyrie.exe",
        help="Path to valkyrie.exe",
    )
    parser.add_argument(
        "--baselines",
        type=Path,
        default=Path(__file__).resolve().parent / "baselines",
        help="Directory containing golden baseline PNGs",
    )
    parser.add_argument(
        "--actual",
        type=Path,
        default=None,
        help="Use existing screenshot directory instead of launching valkyrie.exe",
    )
    parser.add_argument(
        "--diffs",
        type=Path,
        default=Path(__file__).resolve().parent / "diffs",
        help="Directory to write red-highlighted diff PNGs on failure",
    )
    parser.add_argument(
        "--update-baselines",
        action="store_true",
        help="Copy captured screenshots into --baselines instead of diffing",
    )
    args = parser.parse_args(argv)

    tmp_ctx = None
    try:
        if args.actual is not None:
            actual_dir = args.actual
        else:
            tmp_ctx = tempfile.TemporaryDirectory(prefix="valkyrie_shots_")
            actual_dir = Path(tmp_ctx.name)
            capture_screenshots(args.exe, actual_dir)

        if args.update_baselines:
            copied = update_baselines(actual_dir, args.baselines)
            print(f"Updated {len(copied)} baseline screenshots in {args.baselines}")
            return 0

        results = compare_directories(args.baselines, actual_dir, diff_dir=args.diffs)
        if not results:
            print(f"No baseline PNGs found in {args.baselines}")
            return 1

        failed = 0
        for r in results:
            status = "PASS" if r.passed else "FAIL"
            print(
                f"[{status}] {r.name}: mismatch={r.mismatch_ratio * 100:.2f}% "
                f"mean_diff={r.mean_abs_diff:.2f} {r.message}"
            )
            if not r.passed:
                failed += 1
        return 1 if failed else 0
    finally:
        if tmp_ctx is not None:
            tmp_ctx.cleanup()


if __name__ == "__main__":
    raise SystemExit(main())
