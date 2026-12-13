---
title: IAudioService
description: "Runestone.AesirModules.IAudioService 的 API 文档"
---

# `IAudioService`

!!! note ""

    - **种类:** `interface`
    - **命名空间:** `Runestone.AesirModules`
    - **程序集:** `Runestone.AesirModules`

## 声明

``` csharp
public interface IAudioService
```

音频模块的门面级服务接口。Aesir 默认实现由 AudioModule 承载， 可通过 SetService 在首次使用前替换为自定义音频后端。

**备注**

接口与 AudioModule 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。 通道描述（Bgm / Sfx）是模块配置而非服务能力， 仍保留在模块上。

## 属性

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`CurrentBgm`](#property-currentbgm) | — |
| [`BgmMute`](#property-bgmmute) | — |
| [`IsBgmPlaying`](#property-isbgmplaying) | — |
| [`MasterMute`](#property-mastermute) | — |
| [`SfxMute`](#property-sfxmute) | — |
| [`BgmVolume`](#property-bgmvolume) | — |
| [`MasterVolume`](#property-mastervolume) | — |
| [`SfxVolume`](#property-sfxvolume) | — |

</div>

### CurrentBgm {#property-currentbgm}

``` csharp
public AudioClip CurrentBgm { get; }
```

### BgmMute {#property-bgmmute}

``` csharp
public bool BgmMute { get; set; }
```

### IsBgmPlaying {#property-isbgmplaying}

``` csharp
public bool IsBgmPlaying { get; }
```

### MasterMute {#property-mastermute}

``` csharp
public bool MasterMute { get; set; }
```

### SfxMute {#property-sfxmute}

``` csharp
public bool SfxMute { get; set; }
```

### BgmVolume {#property-bgmvolume}

``` csharp
public float BgmVolume { get; set; }
```

### MasterVolume {#property-mastervolume}

``` csharp
public float MasterVolume { get; set; }
```

### SfxVolume {#property-sfxvolume}

``` csharp
public float SfxVolume { get; set; }
```

## 方法

<div class="api-summary-table" markdown="1">

| 名称 | 描述 |
| :--- | :--- |
| [`ApplyConfig(AudioConfigSO)`](#method-applyconfig-audioconfigso) | 替换运行时配置并重新载入音量。 |
| [`PauseAll()`](#method-pauseall) | 暂停全部音频。 |
| [`PlayBgm(AudioClip, float)`](#method-playbgm-audioclip-float) | — |
| [`PlaySfx(AudioClip, float, float, float)`](#method-playsfx-audioclip-float-float-float) | — |
| [`ResumeAll()`](#method-resumeall) | 恢复全部音频。 |
| [`StopBgm(float)`](#method-stopbgm-float) | — |

</div>

### ApplyConfig(AudioConfigSO) {#method-applyconfig-audioconfigso}

替换运行时配置并重新载入音量。

``` csharp
public abstract void ApplyConfig(AudioConfigSO config)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `config` | `AudioConfigSO` | — |

</div>

### PauseAll() {#method-pauseall}

暂停全部音频。

``` csharp
public abstract void PauseAll()
```

### PlayBgm(AudioClip, float) {#method-playbgm-audioclip-float}

``` csharp
public abstract void PlayBgm(AudioClip clip, float fadeSeconds = 0f)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `clip` | `AudioClip` | — |
| `fadeSeconds` | `float` | — |

</div>

### PlaySfx(AudioClip, float, float, float) {#method-playsfx-audioclip-float-float-float}

``` csharp
public abstract void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f, float pitchJitter = 0f)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `clip` | `AudioClip` | — |
| `volume` | `float` | — |
| `pitch` | `float` | — |
| `pitchJitter` | `float` | — |

</div>

### ResumeAll() {#method-resumeall}

恢复全部音频。

``` csharp
public abstract void ResumeAll()
```

### StopBgm(float) {#method-stopbgm-float}

``` csharp
public abstract void StopBgm(float fadeSeconds = 0f)
```

**参数**

<div class="api-params-table" markdown="1">

| 名称 | 类型 | 说明 |
| :--- | :--- | :--- |
| `fadeSeconds` | `float` | — |

</div>

## Additional Notes

> 首个 `## Additional Notes` 是增量生成文档标识符，请勿修改标题级别和内容！本文档由 [`Script Doc Generator`](https://github.com/yuumixcode/AesirFramework) 辅助生成。
