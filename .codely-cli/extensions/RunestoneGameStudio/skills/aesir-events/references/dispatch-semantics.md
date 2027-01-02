# 分发可靠性与性能语义（展开参考）

> `../SKILL.md` 的展开参考：要判断回调内退订/重入是否安全、排查死引用累积、或关心热路径分配时读本文。

## 可靠性与性能语义（写代码时需要知道的）

- **快照迭代**：回调内退订/新增只改注册表，本趟仍按快照跑完（退订者本趟仍收到，新增者下趟起收到），不会跳人。
- **跨实例重入安全，同实例重入被拒绝**：回调内可同步再发布**其他参数实例**（同型或异型），重入层用按深度复用的独立缓冲区；**同一参数实例在分发期间不得被再次发布**（fail-fast 报错拒绝）——事件链用新实例，或 `AesirTimer.NextFrame` 延后一帧。`SetSender` 是发布者侧 API，订阅者不要在分发期间调。
- **死引用自动清理**：订阅者被 Destroy 后绑定残留会在下次分发循环结束后移除（编辑器内 Warning 提示检查退订，玩家构建静默）。**但该事件类型不再被发布时不会清理**——按需发布即无累积。
- **热路径零反射、零排序、零装箱**：订阅走 `Action<T>` 委托直调；注册表以 `Type` 为键、注册期维护有序；分发无 `object[]` 间接层；顶层与重入层都复用迭代缓冲区/死绑定列表（Clear 保留容量，稳态零分配）。空间过滤器的发布者 GameObject/Collider2D 按趟解析一次共享。
- **可选耗时告警**：预放置实例的 `executionMsLimit`（ms，默认 0 关闭），超阈值输出 Warning；仅顶层分发计时。
- **业务异常 fail-fast**：过滤器或订阅者抛出的首个业务异常原样向发布方传播并终止当趟分发（含 `Last`），本层迭代缓冲、死绑定缓冲与分发标记由 `finally` 复位，失败投递不记录成功快照；异常不会使参数或后续分发永久失效，移除故障监听后同一参数可再次发布。主动 `Cancel` 属正常控制流，`First`/`Last` 仍收到。必须执行的收尾由业务侧 `finally` 承担，不要依赖 `Last` 档在异常路径执行。诊断监听 `AesirEventDiagnostics.TraceProduced` 抛出的异常仍被门面隔离并记录，不影响业务发布者（与 0.39.2 前的逐监听隔离不同）。

## 类型精确匹配契约（基类订阅收不到派生发布）

注册表以参数实例的**运行期类型**为键，分发按同一键精确查表，**不沿基类链回退**：

- 泛型订阅 `AddListener<T>` 以 `typeof(T)` 建键：`AddListener<BaseEventArgs>` 不会被 `new DerivedEventArgs().Invoke()` 触发——无报错、无日志，回调静默不执行。「用基类订阅、发布派生实例」的写法必然落空，生成代码时不要这样组合。
- 非泛型订阅 `AddListener(subscriber, 实例模板, Action<AesirEventArgs>)` 以模板实例的运行期类型为键，回调以基类委托接收实例。要接收多种派生类型，对每种派生类型各订阅一次。
- 退订 `RemoveListener<T>` 同样按 `typeof(T)` 建键，与泛型订阅对称。

```csharp
// ✗ 静默不命中
EventModule.AddListener<BaseEventArgs>(this, e => OnBase(e));
new DerivedEventArgs().Invoke(this);

// ✓ 派生实例模板 + 基类委托
EventModule.AddListener(this, new DerivedEventArgs(), e => OnBase(e));
new DerivedEventArgs().Invoke(this);
```

设计理由：精确匹配保住「分发零排序、O(1) 查表」的性能模型；多态分发（基类链回退）会破坏该设计，当前不提供。完整契约见包内 `Documentation~/event-module.md` 订阅章节「类型精确匹配契约」。

