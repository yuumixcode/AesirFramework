using UnityEngine;

namespace Runestone.AesirModules
{
    /// <summary>
    /// 音频模块的门面级服务接口。Aesir 默认实现由 <see cref="AudioModule" /> 承载，
    /// 可通过 <see cref="AudioModule.SetService" /> 在首次使用前替换为自定义音频后端。
    /// </summary>
    /// <remarks>
    /// 接口与 <see cref="AudioModule" /> 的公开静态 API 一一对应；替换后静态门面全部转发到替换实例。
    /// 通道描述（<see cref="AudioModule.Bgm" /> / <see cref="AudioModule.Sfx" />）是模块配置而非服务能力，
    /// 仍保留在模块上。
    /// </remarks>
    public interface IAudioService
    {
        /// <summary>播放一次音效（fire-and-forget）。</summary>
        void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f, float pitchJitter = 0f);

        /// <summary>替换运行时配置并重新载入音量。</summary>
        void ApplyConfig(AudioConfigSO config);

        /// <summary>播放背景音乐（循环），支持淡变。</summary>
        void PlayBgm(AudioClip clip, float fadeSeconds = 0f);

        /// <summary>停止背景音乐，支持淡出。</summary>
        void StopBgm(float fadeSeconds = 0f);

        /// <summary>当前背景音乐片段；未播放过时为 null。</summary>
        AudioClip CurrentBgm { get; }

        /// <summary>背景音乐是否正在播放。</summary>
        bool IsBgmPlaying { get; }

        /// <summary>暂停全部音频。</summary>
        void PauseAll();

        /// <summary>恢复全部音频。</summary>
        void ResumeAll();

        /// <summary>总音量（0-1）。</summary>
        float MasterVolume { get; set; }

        /// <summary>背景音乐通道音量（0-1）。</summary>
        float BgmVolume { get; set; }

        /// <summary>音效通道音量（0-1）。</summary>
        float SfxVolume { get; set; }

        /// <summary>总静音开关。</summary>
        bool MasterMute { get; set; }

        /// <summary>背景音乐静音开关。</summary>
        bool BgmMute { get; set; }

        /// <summary>音效静音开关。</summary>
        bool SfxMute { get; set; }
    }
}
