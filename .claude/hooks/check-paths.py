"""
PreToolUse hook: block Bash commands that reference absolute paths
outside D:\dev\ai-dev-research\research\specs\spec-kit\
"""
import json
import re
import sys

data = json.load(sys.stdin)
command = data.get("tool_input", {}).get("command", "")

PROJECT = r"specs[/\\]spec-kit"
RESEARCH = r"[Dd]:[/\\]dev[/\\]ai-dev-research[/\\]research[/\\]"
RESEARCH_UNIX = r"/d/dev/ai-dev-research/research/"

# A hit = references research dir but NOT inside spec-kit
win_hit  = re.search(RESEARCH, command) and not re.search(RESEARCH + PROJECT, command)
unix_hit = re.search(RESEARCH_UNIX, command) and not re.search(RESEARCH_UNIX.rstrip("/") + "/specs/spec-kit", command)

if win_hit or unix_hit:
    print("BLOCKED: command references a path outside the project directory.")
    print("All file operations must stay within spec-kit/")
    sys.exit(2)
