#!/usr/bin/env bash
# 注册 Unity / 团结引擎 SmartMerge 合并驱动（macOS / Linux 版；Windows 用同目录的 .ps1 版本）
#
# 作用：让 git 在合并 .unity / .scene / .prefab / .asset / .meta 冲突时，
#       调用 UnityYAMLMerge（团结引擎为 TuanjieYAMLMerge）按对象智能合并，而不是按文本行合并
#       （后者对场景 / Prefab 几乎无法人工解决）。
#
# 注册范围：只写当前仓库的本地配置（git config --local），
#       落在共享的 .git/config，因此该仓库的所有 worktree 都生效，
#       不污染你的全局 git 配置。
#
# 用法：bash tools/setup-git-merge-driver.sh

set -uo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
DRIVER="$SCRIPT_DIR/unity-merge-driver.sh"

if [ ! -f "$DRIVER" ]; then
  echo "错误：找不到合并驱动脚本 $DRIVER" >&2
  exit 1
fi

if ! git rev-parse --show-toplevel >/dev/null 2>&1; then
  echo "错误：当前目录不在 git 仓库里" >&2
  exit 1
fi

# 驱动脚本必须存在于一个稳定位置：worktree 会被删除，指向它的配置就失效了。
# 优先指向主工作树（git worktree list 的第一条）里的那份副本。
MAIN_WORKTREE="$(git worktree list --porcelain 2>/dev/null | awk '/^worktree /{print substr($0,10); exit}')"
DRIVER_TARGET="$DRIVER"
if [ -n "$MAIN_WORKTREE" ] && [ -f "$MAIN_WORKTREE/tools/unity-merge-driver.sh" ]; then
  DRIVER_TARGET="$MAIN_WORKTREE/tools/unity-merge-driver.sh"
fi

git config --local merge.unityyamlmerge.name 'Unity SmartMerge'
git config --local merge.unityyamlmerge.driver "\"$DRIVER_TARGET\" merge -p %O %A %B %A"
git config --local merge.unityyamlmerge.recursive binary

echo "已注册 SmartMerge 驱动（仓库级）："
git config --local --get merge.unityyamlmerge.driver
