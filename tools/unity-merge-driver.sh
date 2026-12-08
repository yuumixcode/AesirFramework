#!/usr/bin/env bash
# 团结引擎 SmartMerge 合并驱动（macOS / Linux 版）
#
# 解决两件事：
#
# 1) git 调用自定义 merge driver 时，base / ours / theirs 是**没有扩展名**的临时文件
#    （形如 .merge_file_XXXX），而 TuanjieYAMLMerge 靠扩展名判断资产类型，
#    直接调用会报 "Couldn't locate merge tool to handle extension merge_file_XXXX"。
#    这里先用 git 的对象哈希反查冲突文件的真实路径与扩展名，
#    再把三份临时文件复制成带正确扩展名的副本交给它。
#
# 2) TuanjieYAMLMerge 只能自动合并「不同对象 / 不同属性」的改动；
#    同一个属性被改成不同值时它会尝试外部 fallback 工具（本机没有）并返回非零。
#    这时退回 git 的文本合并，产出带冲突标记的文件交给开发者处理。
#
# 由 git 以 `merge -p %O %A %B %A` 调用；也可手工调试：
#   tools/unity-merge-driver.sh merge -p base.unity ours.unity theirs.unity out.unity
#
# 注意：本脚本只清理自己创建的临时目录（mktemp -d），不会碰仓库里的任何文件。

set -uo pipefail

log()  { printf '[unity-merge-driver] %s\n' "$*" >&2; }
fail() { log "错误：$*"; exit 1; }

if [ "$#" -lt 4 ]; then
  fail "参数不足，期望：merge -p <base> <ours> <theirs> [output]"
fi
[ "$1" = "merge" ] || fail "只支持 merge 子命令，收到：$1"

BASE="$3"; OURS="$4"; THEIRS="$5"; OUTPUT="${6:-$OURS}"

for f in "$BASE" "$OURS" "$THEIRS"; do
  [ -f "$f" ] || fail "待合并文件不存在：$f"
done

REPO_ROOT="$(git rev-parse --show-toplevel 2>/dev/null || pwd)"

# ---------------------------------------------------------------------------
# 1. 定位 TuanjieYAMLMerge（优先匹配 ProjectVersion.txt 里的引擎版本）
# ---------------------------------------------------------------------------
preferred_version() {
  local vfile="$1"
  [ -f "$vfile" ] || return 1
  sed -n 's/^m_EditorVersion:[[:space:]]*//p' "$vfile" | head -1
}

find_yamlmerge() {
  local exe
  if [ -n "${TUANJIE_YAMLMERGE:-}" ] && [ -x "${TUANJIE_YAMLMERGE}" ]; then
    printf '%s\n' "${TUANJIE_YAMLMERGE}"
    return 0
  fi

  local base d v preferred
  preferred="$(preferred_version "$REPO_ROOT/ProjectSettings/ProjectVersion.txt" || true)"

  # 先按偏好版本精确匹配
  if [ -n "$preferred" ]; then
    for base in "/Applications/Tuanjie/Hub/Editor" "$HOME/Applications/Tuanjie/Hub/Editor" "/Applications/Unity/Hub/Editor"; do
      [ -d "$base" ] || continue
      d="$base/$preferred/"
      for exe in "${d}Tuanjie.app/Contents/Tools/TuanjieYAMLMerge" "${d}Unity.app/Contents/Tools/UnityYAMLMerge"; do
        [ -x "$exe" ] && { printf '%s\n' "$exe"; return 0; }
      done
    done
  fi

  # 回退：取已安装版本号最大的一个
  for base in "/Applications/Tuanjie/Hub/Editor" "$HOME/Applications/Tuanjie/Hub/Editor" "/Applications/Unity/Hub/Editor"; do
    [ -d "$base" ] || continue
    for d in "$base"/*/; do
      [ -d "$d" ] || continue
      v="$(basename "$d")"
      for exe in "${d}Tuanjie.app/Contents/Tools/TuanjieYAMLMerge" "${d}Unity.app/Contents/Tools/UnityYAMLMerge"; do
        [ -x "$exe" ] && printf '%s\t%s\n' "$v" "$exe"
      done
    done
  done | sort -V | tail -1 | cut -f2
}

YAMLMERGE="$(find_yamlmerge)"
[ -n "$YAMLMERGE" ] || fail "未找到 TuanjieYAMLMerge，请确认团结引擎已安装（或设置 TUANJIE_YAMLMERGE 环境变量指向可执行文件）"

# ---------------------------------------------------------------------------
# 2. 反查冲突文件的真实路径（拿扩展名）
#    优先：ours 文件的 git blob 哈希 -> index 中的路径
#    回退：仓库里只有一个未合并路径时直接用它
# ---------------------------------------------------------------------------
resolve_conflicted_path() {
  local sha entry meta obj p
  sha="$(git hash-object -- "$OURS" 2>/dev/null || true)"
  if [ -n "$sha" ]; then
    while IFS= read -r -d '' entry; do
      meta="${entry%%$'\t'*}"
      obj="$(printf '%s' "$meta" | awk '{print $2}')"
      if [ "$obj" = "$sha" ]; then
        p="${entry#*$'\t'}"
        printf '%s\n' "$p"
        return 0
      fi
    done < <(git ls-files -s -z 2>/dev/null)
  fi

  local unmerged count
  unmerged="$(git ls-files -u 2>/dev/null | awk '{print $4}')"
  count="$(printf '%s\n' "$unmerged" | grep -c . || true)"
  if [ "$count" = "1" ]; then
    printf '%s\n' "$unmerged" | head -1
    return 0
  fi
  return 1
}

CONFLICT_PATH="$(resolve_conflicted_path || true)"
if [ -z "$CONFLICT_PATH" ]; then
  fail "无法反查冲突文件路径（未合并文件不唯一且哈希未命中 index）"
fi

EXT="${CONFLICT_PATH##*.}"
[ -n "$EXT" ] && [ "$EXT" != "$CONFLICT_PATH" ] || fail "无法从路径推断扩展名：$CONFLICT_PATH"

# ---------------------------------------------------------------------------
# 3. 复制成带扩展名的副本，跑 TuanjieYAMLMerge
# ---------------------------------------------------------------------------
TMP_WORK="$(mktemp -d "${TMPDIR:-/tmp}/ttw-merge-XXXXXX")" || fail "创建临时目录失败"
trap 'rm -rf -- "$TMP_WORK"' EXIT

cp -- "$BASE"   "$TMP_WORK/base.$EXT"
cp -- "$OURS"   "$TMP_WORK/ours.$EXT"
cp -- "$THEIRS" "$TMP_WORK/theirs.$EXT"

log "合并 ${CONFLICT_PATH}（扩展名 .${EXT}）"

if [ -n "${TTW_MERGE_DEBUG:-}" ]; then
  wc -c "$TMP_WORK/base.$EXT" "$TMP_WORK/ours.$EXT" "$TMP_WORK/theirs.$EXT" >&2
  head -2 "$TMP_WORK/base.$EXT" >&2
fi

MERGED_OK=0
if [ "$EXT" = "meta" ]; then
  # .meta 是普通键值文本，不是 Unity 序列化资产，直接走 git 文本合并
  log ".meta 文件改用 git 文本合并"
else
  # 注意：必须用 4 参数形式让 YAMLMerge 把结果写进 dest 文件。
  # 3 参数形式会把 "Conflicts:/Conflict handling:" 报告头一起打到 stdout，
  # 直接当合并结果写回会把场景文件写坏。
  if "$YAMLMERGE" merge -p "$TMP_WORK/base.$EXT" "$TMP_WORK/ours.$EXT" "$TMP_WORK/theirs.$EXT" "$TMP_WORK/merged.$EXT" > "$TMP_WORK/ym.log" 2>&1; then
    if [ -s "$TMP_WORK/merged.$EXT" ] && grep -q -- '^--- !u!' "$TMP_WORK/merged.$EXT"; then
      MERGED_OK=1
    else
      log "SmartMerge 输出不是合法的 Unity YAML，改用文本合并"
    fi
  else
    log "SmartMerge 无法自动解决该冲突，改用文本合并（冲突点如下）"
  fi
  if [ "$MERGED_OK" -eq 0 ]; then
    sed -n '1,30p' "$TMP_WORK/ym.log" >&2
  fi
fi

if [ "$MERGED_OK" -eq 1 ]; then
  log "SmartMerge 自动合并成功"
  # git 的 merge.<driver>.driver 契约：把合并结果写进 %A（stdout 不会被读取）
  cat -- "$TMP_WORK/merged.$EXT" > "$OUTPUT"
  exit 0
fi

# ---------------------------------------------------------------------------
# 4. 回退：git 文本合并（带冲突标记），交给开发者手工处理
# ---------------------------------------------------------------------------
git merge-file --diff3 -p "$TMP_WORK/ours.$EXT" "$TMP_WORK/base.$EXT" "$TMP_WORK/theirs.$EXT" > "$TMP_WORK/text.$EXT" 2>/dev/null
if [ ! -s "$TMP_WORK/text.$EXT" ]; then
  fail "文本合并也失败了（${CONFLICT_PATH}）"
fi

cat -- "$TMP_WORK/text.$EXT" > "$OUTPUT"
log "已写入带冲突标记的文本合并结果，请在编辑器里处理后 git add"

# 以非零退出，git 会把该文件继续标记为未解决（UU），不会误当成已合并
exit 1
