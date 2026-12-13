using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Runestone.AesirModules.Tests.Editor.Audio
{
    /// <summary>
    /// <see cref="IAudioService" /> 服务替换契约：替换入口只在首次使用前有效，
    /// 替换后 <see cref="AudioModule" /> 的静态门面全部转发到自定义实现。
    /// </summary>
    public class AudioServiceReplacementTests
    {
        static readonly MethodInfo ResetStatics = typeof(AudioModule).GetMethod("ResetStatics",
            BindingFlags.NonPublic | BindingFlags.Static);

        [SetUp]
        [TearDown]
        public void ResetModuleStatics() => ResetStatics.Invoke(null, null);

        [Test]
        public void SetService_BeforeFirstUse_RoutesStaticFacade()
        {
            var service = new FakeAudioService();
            AudioModule.SetService(service);

            AudioModule.PlaySfx(null, 0.5f, 1.2f, 0.1f);
            AudioModule.MasterVolume = 0.3f;

            Assert.AreEqual(1, service.PlaySfxCalls, "替换后 PlaySfx 应转发到自定义服务");
            Assert.AreEqual(0.3f, service.MasterVolume, 0.0001f, "替换后 MasterVolume 应转发到自定义服务");
        }

        [Test]
        public void SetService_AfterFirstUse_Throws()
        {
            _ = AudioModule.Service;

            Assert.Throws<InvalidOperationException>(() => AudioModule.SetService(new FakeAudioService()),
                "首次使用后替换入口必须抛异常");
        }

        [Test]
        public void SetService_Null_Throws() =>
            Assert.Throws<ArgumentNullException>(() => AudioModule.SetService(null));

        sealed class FakeAudioService : IAudioService
        {
            public int PlaySfxCalls;

            public void PlaySfx(AudioClip clip, float volume = 1f, float pitch = 1f, float pitchJitter = 0f) =>
                PlaySfxCalls++;

            public void ApplyConfig(AudioConfigSO config)
            {
            }

            public void PlayBgm(AudioClip clip, float fadeSeconds = 0f)
            {
            }

            public void StopBgm(float fadeSeconds = 0f)
            {
            }

            public AudioClip CurrentBgm => null;

            public bool IsBgmPlaying => false;

            public void PauseAll()
            {
            }

            public void ResumeAll()
            {
            }

            public float MasterVolume { get; set; }

            public float BgmVolume { get; set; }

            public float SfxVolume { get; set; }

            public bool MasterMute { get; set; }

            public bool BgmMute { get; set; }

            public bool SfxMute { get; set; }
        }
    }
}
