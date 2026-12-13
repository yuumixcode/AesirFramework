#!/usr/bin/env node
// 符文石游戏工作室 · 分级技能门禁 hook —— SessionStart 判定工程是否装了 AesirFramework，
// 把"哪些技能可用、哪些禁用"作为事实注入上下文。
//
// 2.0.0 起扩展是通用扩展，任意 Unity 工程可装；技能按前缀分级：
//   - 非 Unity 工程（无 Assets/ 与 Packages/）零注入，不污染无关会话。
//   - Unity 工程未检测到 AesirFramework → 13 个 aesir-* 技能全部禁用（它们调用框架 API，
//     在普通工程里无效），只放行通用技能 odin-inspector；不主动劝装，只在用户确实需要时给路径。
//   - 检测到 RAA/RAM → 按实际安装形态注入可用范围；odin-inspector 始终可用。
//
// 边界（刻意不做）：
//   - 不替代门禁②③：读工程记忆、询问用户是否安装，仍由 AI 在会话中执行。装包会改用户工程的
//     Packages/manifest.json 并联网下载，属需用户授权的动作，hook 绝不代劳。
//   - 不写任何文件（无状态缓存、无心跳日志）、不 spawn 子进程、不联网、不碰 Unity 编辑器。
//   - 只在 SessionStart 注入一次；会话中途装包由执行安装的 AI 自己知道，故文案声明快照时效。
//
// 契约：stdin 收 {hook_event_name, cwd, ...}；stdout 只出 JSON
// （{"hookSpecificOutput":{"hookEventName","additionalContext"}} 或空对象表示放行）；
// 诊断走 stderr；任何异常一律静默放行——本 hook 绝不影响会话启动。
import fs from 'node:fs';
import path from 'node:path';

const PACKAGES = [
  {
    key: 'RAA',
    id: 'cn.runestone.aesir.architecture',
    inline: 'AesirArchitecture',
    branch: 'AesirArchitecture-latest',
    cnb: 'https://cnb.cool/runestone-game/AesirFramework.git#AesirArchitecture-latest',
    github: 'https://github.com/yuumixcode/AesirFramework.git#AesirArchitecture-latest',
  },
  {
    key: 'RAM',
    id: 'cn.runestone.aesir.modules',
    inline: 'AesirModules',
    branch: 'AesirModules-latest',
    cnb: 'https://cnb.cool/runestone-game/AesirFramework.git#AesirModules-latest',
    github: 'https://github.com/yuumixcode/AesirFramework.git#AesirModules-latest',
  },
];

const AESIR_SKILLS = '13 个 aesir-* 技能';
const GENERIC_SKILL = 'odin-inspector';
// 事件模块自 0.39.0 起归 RAA，故 aesir-events 只需 RAA；这里只列仍依赖 RAM 的四个模块技能。
const MODULE_SKILLS = 'aesir-ui / aesir-audio / aesir-scene / aesir-save';
const SNAPSHOT_NOTE = '本结论为会话启动快照；会话中途装过包后按 aesir-router 的探测方法复验。';

function emit(obj) {
  process.stdout.write(JSON.stringify(obj));
  process.exit(0);
}
function pass() {
  emit({});
}

// 三形态判定，命中即止：内联（unitypackage 装进 Assets）→ UPM 落地 → 仅声明。
// 声明用文本包含而非 JSON 解析：manifest 损坏时仍能认出安装意图，且天然免除解析异常。
function detect(root, pkg) {
  if (fs.existsSync(path.join(root, 'Assets', 'Runestone', pkg.inline))) return '已装(内联)';
  if (fs.existsSync(path.join(root, 'Packages', pkg.id, 'package.json'))) return '已装(UPM)';
  try {
    const cache = path.join(root, 'Library', 'PackageCache');
    if (fs.readdirSync(cache).some((n) => n.startsWith(pkg.id + '@'))) return '已装(UPM)';
  } catch {}
  for (const file of ['manifest.json', 'packages-lock.json']) {
    try {
      const text = fs.readFileSync(path.join(root, 'Packages', file), 'utf8');
      if (text.includes(pkg.id) || text.includes(pkg.branch)) return '已装(声明)';
    } catch {}
  }
  return null;
}

function scopeText(raa, ram) {
  const generic = `通用技能 ${GENERIC_SKILL} 始终可用。`;
  if (!raa && !ram) {
    return (
      `未检测到 AesirFramework——${AESIR_SKILLS}全部不可用，禁止加载与执行其操作` +
      `（它们调用框架 API，在普通 Unity 工程里无效）；${generic} 确实需要 Aesir 技能时按下方路径安装后再用。`
    );
  }
  if (raa && ram) return `${AESIR_SKILLS}全部可用；${generic}`;
  if (raa) {
    return (
      `架构、工程初始化与 aesir-events 可用（事件自 0.39.0 起归 RAA）；` +
      `${MODULE_SKILLS} 四个模块技能失效——缺 RAM，一个都编不过。${generic}`
    );
  }
  return (
    `RAM 缺 RAA 连编译都过不了——${AESIR_SKILLS}全部不可用；${generic} ` +
    '只缺 RAA 时不要手写 manifest 依赖（RAM 的 package.json 不声明它），走菜单 Tools/Aesir/Modules/Install Dependencies。'
  );
}

function installLines(missing) {
  return missing.map((p) => `${p.key}：GitHub ${p.github} ｜ CNB 兜底 ${p.cnb}`).join(' ');
}

function installText(missing) {
  return (
    '缺包处置（顺序不可颠倒）：先 read_memory（scope=all）看有无"不要安装"类明确禁止——有则不装，只用已装的那一面；' +
    '没有则必须 ask_user 询问，问句说清装哪个包、从哪装、装完会写 Packages/manifest.json 并从网络下载。' +
    '不得静默安装，也不得改用原生 SceneManager / 自建 Canvas 栈 / PlayOneShot / static event 总线顶替。' +
    '线路 GitHub 优先、CNB 兜底（GitHub 连不上或获取不到再走 CNB）；两个都缺且用户同意时先 RAA 后 RAM。' +
    installLines(missing)
  );
}

function run(cwd) {
  const root = path.resolve(cwd || '.');
  // 守卫：不是 Unity 工程就零注入
  if (!fs.existsSync(path.join(root, 'Assets')) || !fs.existsSync(path.join(root, 'Packages'))) return pass();

  const states = PACKAGES.map((p) => detect(root, p));
  const [raa, ram] = states;
  const missing = PACKAGES.filter((_, i) => !states[i]);
  const facts = PACKAGES.map((p, i) => `${p.key}=${states[i] || '未装'}`).join(' ');

  let ctx = `[Aesir 依赖门禁] ${facts} → ${scopeText(raa, ram)}`;
  if (missing.length) {
    ctx += raa || ram
      ? ' ' + installText(missing)
      : ` ${AESIR_SKILLS}的安装路径：${installLines(missing)}——先 read_memory 看有无禁止，再 ask_user 询问；hook 不代装。`;
  }
  ctx += ' ' + SNAPSHOT_NOTE;

  emit({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: ctx } });
}

let raw = '';
process.stdin.setEncoding('utf8');
process.stdin.on('data', (chunk) => {
  raw += chunk;
});
process.stdin.on('end', () => {
  try {
    const input = JSON.parse(raw.replace(/^\uFEFF/, ''));
    if (input.hook_event_name !== 'SessionStart') return pass();
    run(input.cwd);
  } catch (e) {
    console.error('aesir-package-gate error:', e && e.stack ? e.stack : String(e));
    pass();
  }
});
