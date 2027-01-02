# 常见问题 (FAQ)

## 安装与更新 {#install}

### Git URL 和安装包怎么选? {#git-vs-unitypackage}

- 平时由 Package Manager 管理依赖,用 [Git URL](start/installation.md#upm)。要固定版本,指定[已发布的 tag](start/installation.md#pin)。
- 需要离线导入或直接修改包源码,下载 [Release 安装包](start/installation.md#assets)。不要再用 UPM 安装同一个包。
- 只有开发框架、运行仓库测试或查看完整游戏案例时才需要[克隆仓库](start/installation.md#clone)。宿主工程引用了本地 TJGenerators 扩展,首次打开前需要还原。

### 为什么没有 Check for Updates? {#updater}

[包内更新器](architecture/updater.md)只管理安装在 `Assets` 下的副本。纯 UPM 安装看不到这个菜单是正常的。`latest` 分支有新提交时,已有项目仍锁定原提交,请[在 Package Manager 更新](start/installation.md#maintenance)。克隆的开发仓库用 Git 更新,不要让包内更新器覆盖本地源码。

### 安装 Modules 后找不到 Architecture? {#why-both-urls}

Modules 依赖 Architecture,但 UPM 不支持包清单中的 Git URL 依赖。请先安装同版 Architecture。使用 Git 分支的项目也可通过 **Tools → Aesir → Modules → Install Dependencies** 补装 Architecture 的 `latest` 分支。只用事件或计时器时,装 Architecture 就够了。

## 示例与依赖 {#usage}

### 没装 Odin Inspector 能用吗? {#without-odin}

可以。计数器、事件和基础面板都不需要 Odin。Binder、脚本文档生成和[部分示例](product/samples.md#tools)需要 Odin。还有哪些可选集成,见[兼容性](start/compatibility.md)。

### 示例怎么导入? 会进入玩家构建吗? {#import-samples}

UPM 用户在包的 **Samples** 页导入。通过 `.unitypackage` 安装时,Getting Started 的「获取案例链接」打开最新 Release,请按已装版本另取案例包。克隆仓库后,直接看 `Assets/Samples/`。找场景时可按[示例总览](product/samples.md)中的文件名搜索。

示例脚本仅在编辑器中编译。用窗口构建时框架会过滤示例场景,直接调用 `BuildPipeline.BuildPlayer` 时需[自行过滤](start/compatibility.md#runtime)。

### 场景提示 Missing Script 或按钮没反应? {#missing-scripts}

1. **脚本缺失**:先看 Console 的第一条编译错误,确认示例与框架同版。`ObservableValue` 检视器示例和 `RuntimeInitializeLoadType` 示例需要 Odin。
2. **按钮无响应**:检查场景中是否有且只有一个启用的 EventSystem,再检查[输入系统](start/compatibility.md#integrations)。
3. **自己做的面板没显示**:检查预制体引用,确认没有用空的 `OnShow` 覆盖基类的激活逻辑。见[面板排错](modules/getting-started.md#troubleshooting)。

## 框架测试 {#tests}

### 为什么 Test Runner 没有框架测试? {#run-tests-in-my-project}

发布包不包含框架测试程序集,添加 `testables` 也无法导入它们。要运行框架测试,请按[贡献指南](https://github.com/yuumixcode/AesirFramework/blob/main/CONTRIBUTING.md)准备开发仓库,测试在 `Assets/Tests/<包>/`。

### 怎么检查自己的项目是否装好? {#what-tests-cover}

不需要为此安装 Unity Test Framework。确认 Console 没有编译错误,然后[运行计数器](architecture/getting-started.md#sample)或[运行 UI 示例](modules/getting-started.md#sample)。

## 开发排错 {#pitfalls}

### `GetModel<T>()` 提示未注册 {#getmodel-not-registered}

注册和获取使用的类型必须一致。若用 `RegisterModel(new CounterModel())` 注册,就用 `this.GetModel<CounterModel>()` 获取。需要按接口获取时,也要显式按相同接口注册。

### 初始化时出现递归调用 {#second-context}

不要在 `Configure()` 或模块的 `OnInitialize()` 中访问正在初始化的 `Context.Instance`。初始化成功前单例还没有赋值。注册放在 `Configure()`,模块间取用依赖放在 `OnInitialize()`,通过 `this.GetModel<T>()` 等访问已绑定的上下文。

### 依赖的数据还没准备好 {#model-not-initialized}

Context 先初始化 Model,再初始化 Service,同类按注册顺序执行。需要读取另一个模块的初始化结果时,把被依赖的模块先注册,并检查是否存在循环依赖。

### 一个回调抛异常后,其他监听者没有执行 {#listener-exception}

`MiniEvent` 与 `EventModule` 都会把异常传给调用方,中止当次分发。先定位第一个抛错的回调,不要把后续未执行误判为订阅失败。

### 销毁面板后仍收到通知 {#destroyed-listener}

保存 `AddListener` 或 `AddListenerAndInvoke` 返回的句柄,在 Presenter 的 `Dispose()` 中释放,并在 View 销毁时调用它。继承 `AesirBasePanel` 时覆写 `OnDestroy` 要调用 `base.OnDestroy()`。只在 `OnClose` 解绑无法覆盖外部销毁。[计数器示例](architecture/getting-started.md#presenter)展示了订阅与退订。

### 如何防止外部代码覆盖整个回调列表? {#event-replaced}

View 用 `public event Action IncreaseClicked;` 声明点击事件,外部只能用 `+=` 和 `-=` 订阅、退订,不能把整个事件赋成 `null`。

### EventModule 和 MiniEvent 怎么选? {#eventmodule-vs-minievent}

两者都属于 Architecture。持有事件对象、只需要本地回调时用 `MiniEvent`;跨模块发布、需要优先级或投递过滤时用 [EventModule](architecture/events.md)。如果只是关心分数等数据有没有变化,优先考虑 [ObservableValue](architecture/observable.md)。

## 未找到答案? {#more}

请附上引擎版本、包版本、安装方式与最小复现步骤,见[获取帮助与贡献](support.md)。
