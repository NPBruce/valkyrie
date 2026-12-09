"""Unit tests for visual_diff.py."""

from __future__ import annotations

import sys
import tempfile
import unittest
from pathlib import Path
from unittest import mock

from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))
import visual_diff  # noqa: E402


def _make_png(path: Path, size: tuple[int, int], color: tuple[int, int, int], patch: bool = False) -> None:
    img = Image.new("RGB", size, color)
    if patch:
        for y in range(min(20, size[1])):
            for x in range(min(20, size[0])):
                img.putpixel((x, y), (255, 0, 0))
    img.save(path)


class VisualDiffTests(unittest.TestCase):
    def test_identical_images_pass(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            b = root / "base.png"
            a = root / "act.png"
            _make_png(b, (40, 40), (10, 20, 30))
            _make_png(a, (40, 40), (12, 22, 32))
            res = visual_diff.compare_images(b, a, diff_path=root / "diff.png")
            self.assertTrue(res.passed)
            self.assertEqual(res.mismatch_ratio, 0.0)
            self.assertIsNone(res.diff_path)

    def test_changed_region_fails_and_writes_diff(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            b = root / "base.png"
            a = root / "act.png"
            d = root / "diff.png"
            _make_png(b, (40, 40), (10, 20, 30))
            _make_png(a, (40, 40), (10, 20, 30), patch=True)
            res = visual_diff.compare_images(b, a, diff_path=d)
            self.assertFalse(res.passed)
            self.assertAlmostEqual(res.mismatch_ratio, 0.25)
            self.assertTrue(d.exists())
            with Image.open(d) as diff_img:
                self.assertEqual(diff_img.getpixel((0, 0)), (255, 45, 45))

    def test_missing_and_size_mismatch(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            b = root / "base.png"
            a = root / "act.png"
            self.assertFalse(visual_diff.compare_images(b, a).passed)
            _make_png(b, (40, 40), (0, 0, 0))
            self.assertFalse(visual_diff.compare_images(b, a).passed)
            _make_png(a, (20, 20), (0, 0, 0))
            res = visual_diff.compare_images(b, a)
            self.assertFalse(res.passed)
            self.assertTrue(res.size_mismatch)

    def test_directory_compare_and_update_baselines(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            actual = root / "actual"
            base = root / "baselines"
            diffs = root / "diffs"
            actual.mkdir()
            _make_png(actual / "01.png", (20, 20), (5, 5, 5))
            _make_png(actual / "04_quest_selection.png", (20, 20), (5, 5, 5))
            copied = visual_diff.update_baselines(actual, base)
            self.assertEqual(len(copied), 2)
            results = visual_diff.compare_directories(base, actual, diff_dir=diffs, per_file_thresholds={"01.png": 0.01})
            self.assertTrue(all(r.passed for r in results))

    def test_capture_and_cli_flows(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            exe = root / "valkyrie.exe"
            with self.assertRaises(FileNotFoundError):
                visual_diff.capture_screenshots(exe, root / "out")

            exe.write_bytes(b"stub")
            with mock.patch("visual_diff.subprocess.run") as run_mock:
                run_mock.return_value = mock.Mock(returncode=1)
                with self.assertRaises(RuntimeError):
                    visual_diff.capture_screenshots(exe, root / "out")

                run_mock.return_value = mock.Mock(returncode=0)
                visual_diff.capture_screenshots(exe, root / "out")
                self.assertEqual(run_mock.call_count, 2)

            actual = root / "actual"
            base = root / "base"
            actual.mkdir()
            base.mkdir()
            self.assertEqual(visual_diff.main(["--actual", str(actual), "--baselines", str(base)]), 1)

            _make_png(actual / "screen.png", (20, 20), (1, 2, 3))
            self.assertEqual(
                visual_diff.main(["--actual", str(actual), "--baselines", str(base), "--update-baselines"]),
                0,
            )
            self.assertEqual(
                visual_diff.main(["--actual", str(actual), "--baselines", str(base), "--diffs", str(root / "diffs")]),
                0,
            )
            _make_png(actual / "screen.png", (20, 20), (200, 200, 200))
            self.assertEqual(
                visual_diff.main(["--actual", str(actual), "--baselines", str(base), "--diffs", str(root / "diffs")]),
                1,
            )

            with mock.patch("visual_diff.capture_screenshots") as cap_mock:
                def _populate(_exe: Path, out_dir: Path) -> None:
                    _make_png(out_dir / "screen.png", (20, 20), (1, 2, 3))
                cap_mock.side_effect = _populate
                self.assertEqual(
                    visual_diff.main(["--exe", str(exe), "--baselines", str(base), "--update-baselines"]),
                    0,
                )


if __name__ == "__main__":
    unittest.main()
