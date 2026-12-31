"""Verify the actual published CLI output and failure behavior."""
import subprocess
import sys

assembly = sys.argv[1]
def run(*args):
    return subprocess.run(["dotnet", assembly, *args], capture_output=True, text=True, check=False, timeout=15)

demo = run("--demo")
expected = [
    "2 + 3 * 4 = 14",
    "(2 + 3) * 4 = 20",
    "!false = True",
    "1 != 2 = True",
    "false && (1 / 0 == 0) = False",
]
assert demo.returncode == 0 and demo.stdout.splitlines() == expected and not demo.stderr, (demo.returncode, demo.stdout, demo.stderr)
tree = run("--eval", "2 + 3 * 4", "--tree")
assert tree.returncode == 0 and "BinaryExpression" in tree.stdout and "StarToken" in tree.stdout and "Result: 14" in tree.stdout, tree
for source, diagnostic in [("x=1", "not supported"), ("1/0", "Division by zero")]:
    bad = run("--eval", source)
    assert bad.returncode == 1 and diagnostic in bad.stderr and "Result:" not in bad.stdout, bad
print("PASS: exact demo, syntax tree and expected diagnostic exit paths.")
