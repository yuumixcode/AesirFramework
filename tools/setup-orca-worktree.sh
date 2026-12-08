#!/usr/bin/env bash
# Orca 工作树（worktree）设置脚本
#
# ── 它是什么 ──────────────────────────────────────────────────────────────
# 仓库根 orca.yaml 通过 scripts.setup 指向本文件：
#
#     scripts:
#       setup: bash tools/setup-orca-worktree.sh
#
# Orca 在**新建工作树的根目录**里、**用 /bin/bash** 执行它
# （cwd = 新工作树根目录，shell = /bin/bash，环境变量带 ORCA_WORKTREE_PATH 等）。
# 也可以手工执行，效果完全一致：
#
#     bash tools/setup-orca-worktree.sh
#
# ── 它做什么（三件事，全部幂等）────────────────────────────────────────────
#   1. 检查 Git LFS 是否可用、LFS 资源是否已实体化
#   2. 注册 Unity / 团结引擎 SmartMerge 合并驱动（.unity/.prefab 等文本资产的冲突处理）
#   3. 打印 Unity Library 的磁盘成本与使用边界提示
#
# ── 它刻意不做的事 ────────────────────────────────────────────────────────
#   · 不安装任何依赖——Unity 工程没有 npm / pnpm 一类可装的依赖
#   · 不下载 LFS 对象——worktree 与主仓库共享 .git/lfs/objects，检出时已实体化
#   · 不碰 Assets/ 下的任何资产，不生成 Library/，不启动引擎
#   · 不修改 .gitattributes——那里早就声明了 merge=unityyamlmerge，
#     缺的只是「在本机把驱动注册上」这一步
#
# ── 退出码约定 ────────────────────────────────────────────────────────────
#   始终返回 0。三项检查即使出问题也只打印警告，不中断脚本：
#   因为 setup 失败不该阻断工作树创建——工作树本身是好的，只是需要人知道有瑕疵。
#   想严格自查驱动是否注册成功：
#
#     git config --local --get merge.unityyamlmerge.driver
#
# ── 幂等性 ────────────────────────────────────────────────────────────────
#   重复执行安全：第 2 步只是把同样的三个 git config 键重写一遍，
#   第 1、3 步是只读检查与输出。
#
# 相关说明：SETUP-SCRIPT-EVIDENCE.md（仓库根，记录本套脚本的来源、适配与验证证据）
# 相关脚本：tools/setup-git-merge-driver.sh（注册驱动）
#           tools/unity-merge-driver.sh（驱动本体，被 git 调用）

# -u：引用未定义变量即报错，避免把空值当成"没配"；-o pipefail：管道中任一环失败即失败
# 注意：这里刻意不用 -e，各项检查需要自行决定「警告还是继续」
set -uo pipefail

# 本脚本所在目录。用来定位同目录的兄弟脚本 setup-git-merge-driver.sh，
# 用脚本目录而不是工作树根，是为了让脚本在任何位置被调用都能找到同目录文件。
SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"

# git 仓库根目录（Orca 调用时就是新工作树根）。只用于标题展示；
# 不是仓库时退化为当前目录，保证脚本在仓库外也能安全执行。
REPO_ROOT="$(git rev-parse --show-toplevel 2>/dev/null || pwd)"

echo "=============================================="
echo " Orca 工作树设置 · ${REPO_ROOT}"
echo "=============================================="

# ---------------------------------------------------------------------------
# 1. Git LFS 检查（只读，不修改任何文件）
#
# 注意：AesirFramework 目前没有使用 Git LFS（.gitattributes 里没有 filter=lfs，
# 仓库里也没有 LFS 对象），所以这一步在本仓库是预防性检查，通常没有实际输出。
#
# 为什么查：LFS 没装，或文件仍是指针文本时，Unity 打开看到的是 130 字节的
# 文本而不是真正的图 / 音频 / 字体。这事要等到开引擎才暴露，排查成本高，
# 在建树那一刻提早报警最省事。
# ---------------------------------------------------------------------------
if ! command -v git-lfs >/dev/null 2>&1 && ! git lfs version >/dev/null 2>&1; then
  echo "[警告] 未检测到 git-lfs，美术 / 音频资源会是 130 字节的指针文本。"
  echo "       macOS 安装：brew install git-lfs && git lfs install"
else
  echo "[1/3] git-lfs：已就绪"
fi

# 统计仍是指针文本的 LFS 文件数量。
# git lfs ls-files -l 每行形如 "<sha> * <path>"（实体）或 "<sha> - <path>"（指针），
# 数出中间是 " - " 的行数即可。不在 git 仓库里时命令会失败，此时跳过检查。
POINTERS=0
if git lfs ls-files -l >/dev/null 2>&1; then
  POINTERS="$(git lfs ls-files -l 2>/dev/null | grep -c ' - ' || true)"
fi
if [ "${POINTERS:-0}" -gt 0 ]; then
  echo "[警告] 有 ${POINTERS} 个 LFS 文件仍是指针文本，执行：git lfs checkout"
else
  echo "      LFS 资源已全部实体化（worktree 与主仓库共享 .git/lfs/objects，不会重复下载）"
fi

# ---------------------------------------------------------------------------
# 2. 注册 Unity / 团结引擎 SmartMerge 合并驱动
#
# 仓库的 .gitattributes 已经声明 *.unity / *.scene / *.prefab / *.asset / *.meta
# 使用 merge=unityyamlmerge，但驱动本身要在本机注册。没注册时 git 会退化成
# 文本行合并，把 <<<<<<< 冲突标记塞进场景文件 → Unity 打不开。
#
# 注册写的是仓库级配置（git config --local，落在共享的 .git/config），
# 因此本仓库所有工作树与主工作树一起生效，不污染全局 git 配置。
# 具体写入逻辑见 tools/setup-git-merge-driver.sh。
# ---------------------------------------------------------------------------
if [ -f "$SCRIPT_DIR/setup-git-merge-driver.sh" ]; then
  if bash "$SCRIPT_DIR/setup-git-merge-driver.sh"; then
    echo "[2/3] SmartMerge 合并驱动：已注册"
  else
    echo "[警告] SmartMerge 合并驱动注册失败，.unity/.prefab 冲突将退化为文本合并"
  fi
else
  echo "[警告] 找不到 setup-git-merge-driver.sh，跳过合并驱动注册"
fi

# ---------------------------------------------------------------------------
# 3. Unity Library 磁盘提示（纯输出，不改任何东西）
#
# 数字来自 2026-12-08 本机实测：
#   工作树 git 侧增量约 20 MB（2346 个受控文件；磁盘上的 .codely-cli 约 973 MB，
#   但其中只有约 1 MB 受控，其余被 .gitignore 排除，不会随工作树检出）
#   Unity Library/ 约 2.3 GB、28729 个文件，被 .gitignore 排除，引擎按需重新生成
# 提醒的重点是：别在两个地方同时打开同一个工程。
# ---------------------------------------------------------------------------
echo "[3/3] Unity 工程提示"
echo "      · git 侧增量：工作树约 20 MB（Assets 为主，本仓库未使用 LFS）"
echo "      · 引擎侧增量：Unity 的 Library/ 约 2.3 GB，gitignore，不随工作树复制"
echo "        → 只改代码 / 文档时别开编辑器即可；要在工作树里打开编辑器，"
echo "          就得接受一次完整的 Library 重新导入（数分钟到十几分钟）"
echo "      · 产物目录 Library/ 与主工作树互不共享，别把同一个工程同时在两处打开"

echo "=============================================="
echo " 设置完成"
echo "=============================================="
