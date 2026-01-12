using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Experimental.Audio;

namespace UnityEngineInternal.Video
{
	// Token: 0x0200005D RID: 93
	public class VideoPlayback
	{
		// Token: 0x0600015F RID: 351 RVA: 0x00004D71 File Offset: 0x00002F71
		public void StartPlayback()
		{
			VideoPlayback.StartPlaybackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00004F53 File Offset: 0x00003153
		public void PausePlayback()
		{
			VideoPlayback.PausePlaybackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00004F65 File Offset: 0x00003165
		public void StopPlayback()
		{
			VideoPlayback.StopPlaybackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00004F77 File Offset: 0x00003177
		public VideoError GetStatus()
		{
			return VideoPlayback.GetStatusDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004F89 File Offset: 0x00003189
		public bool IsReady()
		{
			return VideoPlayback.IsReadyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00004F9B File Offset: 0x0000319B
		public bool IsPlaying()
		{
			return VideoPlayback.IsPlayingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00004FAD File Offset: 0x000031AD
		public void Step()
		{
			VideoPlayback.StepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004FBF File Offset: 0x000031BF
		public bool CanStep()
		{
			return VideoPlayback.CanStepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004FD1 File Offset: 0x000031D1
		public uint GetWidth()
		{
			return VideoPlayback.GetWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004FE3 File Offset: 0x000031E3
		public uint GetHeight()
		{
			return VideoPlayback.GetHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004FF5 File Offset: 0x000031F5
		public float GetFrameRate()
		{
			return VideoPlayback.GetFrameRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00005007 File Offset: 0x00003207
		public float GetDuration()
		{
			return VideoPlayback.GetDurationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005019 File Offset: 0x00003219
		public ulong GetFrameCount()
		{
			return VideoPlayback.GetFrameCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000502B File Offset: 0x0000322B
		public uint GetPixelAspectRatioNumerator()
		{
			return VideoPlayback.GetPixelAspectRatioNumeratorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000503D File Offset: 0x0000323D
		public uint GetPixelAspectRatioDenominator()
		{
			return VideoPlayback.GetPixelAspectRatioDenominatorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000504F File Offset: 0x0000324F
		public VideoPixelFormat GetPixelFormat()
		{
			return VideoPlayback.GetPixelFormatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005061 File Offset: 0x00003261
		public bool CanNotSkipOnDrop()
		{
			return VideoPlayback.CanNotSkipOnDropDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005073 File Offset: 0x00003273
		public void SetSkipOnDrop(bool skipOnDrop)
		{
			VideoPlayback.SetSkipOnDropDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), skipOnDrop);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005089 File Offset: 0x00003289
		public bool GetTexture(Texture texture, out long outputFrameNum)
		{
			return VideoPlayback.GetTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(texture), out outputFrameNum);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000050A8 File Offset: 0x000032A8
		public float GetPlaybackSpeed()
		{
			return VideoPlayback.GetPlaybackSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000050BA File Offset: 0x000032BA
		public void SetPlaybackSpeed(float value)
		{
			VideoPlayback.SetPlaybackSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000050D0 File Offset: 0x000032D0
		public bool GetLoop()
		{
			return VideoPlayback.GetLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000050E2 File Offset: 0x000032E2
		public void SetLoop(bool value)
		{
			VideoPlayback.SetLoopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000050F8 File Offset: 0x000032F8
		public void SetAdjustToLinearSpace(bool enable)
		{
			VideoPlayback.SetAdjustToLinearSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), enable);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000510E File Offset: 0x0000330E
		public ushort GetAudioTrackCount()
		{
			return VideoPlayback.GetAudioTrackCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00005120 File Offset: 0x00003320
		public ushort GetAudioChannelCount(ushort trackIdx)
		{
			return VideoPlayback.GetAudioChannelCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIdx);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00005136 File Offset: 0x00003336
		public uint GetAudioSampleRate(ushort trackIdx)
		{
			return VideoPlayback.GetAudioSampleRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIdx);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000514C File Offset: 0x0000334C
		public void SetAudioTarget(ushort trackIdx, bool enabled, bool softwareOutput, AudioSource audioSource)
		{
			VideoPlayback.SetAudioTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIdx, enabled, softwareOutput, IL2CPP.Il2CppObjectBaseToPtr(audioSource));
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00005173 File Offset: 0x00003373
		public uint GetAudioSampleProviderId(ushort trackIndex)
		{
			return VideoPlayback.GetAudioSampleProviderIdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000518C File Offset: 0x0000338C
		public AudioSampleProvider GetAudioSampleProvider(ushort trackIndex)
		{
			bool flag = trackIndex >= this.GetAudioTrackCount();
			if (flag)
			{
				throw new ArgumentOutOfRangeException("trackIndex", trackIndex, "VideoPlayback has " + this.GetAudioTrackCount().ToString() + " tracks.");
			}
			AudioSampleProvider audioSampleProvider = AudioSampleProvider.Lookup(this.GetAudioSampleProviderId(trackIndex), null, trackIndex);
			bool flag2 = audioSampleProvider == null;
			if (flag2)
			{
				throw new InvalidOperationException("VideoPlayback.GetAudioSampleProvider got null provider.");
			}
			bool flag3 = audioSampleProvider.owner != null;
			if (flag3)
			{
				throw new InvalidOperationException("Internal error: VideoPlayback.GetAudioSampleProvider got unexpected non-null provider owner.");
			}
			bool flag4 = audioSampleProvider.trackIndex != trackIndex;
			if (flag4)
			{
				throw new InvalidOperationException("Internal error: VideoPlayback.GetAudioSampleProvider got provider for track " + audioSampleProvider.trackIndex.ToString() + " instead of " + trackIndex.ToString());
			}
			return audioSampleProvider;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000525A File Offset: 0x0000345A
		public static bool PlatformSupportsH265()
		{
			return VideoPlayback.PlatformSupportsH265DelegateField();
		}

		// Token: 0x040000C5 RID: 197
		private static readonly VideoPlayback.StartPlaybackDelegate StartPlaybackDelegateField = IL2CPP.ResolveICall<VideoPlayback.StartPlaybackDelegate>("UnityEngineInternal.Video.VideoPlayback::StartPlayback");

		// Token: 0x040000C6 RID: 198
		private static readonly VideoPlayback.PausePlaybackDelegate PausePlaybackDelegateField = IL2CPP.ResolveICall<VideoPlayback.PausePlaybackDelegate>("UnityEngineInternal.Video.VideoPlayback::PausePlayback");

		// Token: 0x040000C7 RID: 199
		private static readonly VideoPlayback.StopPlaybackDelegate StopPlaybackDelegateField = IL2CPP.ResolveICall<VideoPlayback.StopPlaybackDelegate>("UnityEngineInternal.Video.VideoPlayback::StopPlayback");

		// Token: 0x040000C8 RID: 200
		private static readonly VideoPlayback.GetStatusDelegate GetStatusDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetStatusDelegate>("UnityEngineInternal.Video.VideoPlayback::GetStatus");

		// Token: 0x040000C9 RID: 201
		private static readonly VideoPlayback.IsReadyDelegate IsReadyDelegateField = IL2CPP.ResolveICall<VideoPlayback.IsReadyDelegate>("UnityEngineInternal.Video.VideoPlayback::IsReady");

		// Token: 0x040000CA RID: 202
		private static readonly VideoPlayback.IsPlayingDelegate IsPlayingDelegateField = IL2CPP.ResolveICall<VideoPlayback.IsPlayingDelegate>("UnityEngineInternal.Video.VideoPlayback::IsPlaying");

		// Token: 0x040000CB RID: 203
		private static readonly VideoPlayback.StepDelegate StepDelegateField = IL2CPP.ResolveICall<VideoPlayback.StepDelegate>("UnityEngineInternal.Video.VideoPlayback::Step");

		// Token: 0x040000CC RID: 204
		private static readonly VideoPlayback.CanStepDelegate CanStepDelegateField = IL2CPP.ResolveICall<VideoPlayback.CanStepDelegate>("UnityEngineInternal.Video.VideoPlayback::CanStep");

		// Token: 0x040000CD RID: 205
		private static readonly VideoPlayback.GetWidthDelegate GetWidthDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetWidthDelegate>("UnityEngineInternal.Video.VideoPlayback::GetWidth");

		// Token: 0x040000CE RID: 206
		private static readonly VideoPlayback.GetHeightDelegate GetHeightDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetHeightDelegate>("UnityEngineInternal.Video.VideoPlayback::GetHeight");

		// Token: 0x040000CF RID: 207
		private static readonly VideoPlayback.GetFrameRateDelegate GetFrameRateDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetFrameRateDelegate>("UnityEngineInternal.Video.VideoPlayback::GetFrameRate");

		// Token: 0x040000D0 RID: 208
		private static readonly VideoPlayback.GetDurationDelegate GetDurationDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetDurationDelegate>("UnityEngineInternal.Video.VideoPlayback::GetDuration");

		// Token: 0x040000D1 RID: 209
		private static readonly VideoPlayback.GetFrameCountDelegate GetFrameCountDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetFrameCountDelegate>("UnityEngineInternal.Video.VideoPlayback::GetFrameCount");

		// Token: 0x040000D2 RID: 210
		private static readonly VideoPlayback.GetPixelAspectRatioNumeratorDelegate GetPixelAspectRatioNumeratorDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetPixelAspectRatioNumeratorDelegate>("UnityEngineInternal.Video.VideoPlayback::GetPixelAspectRatioNumerator");

		// Token: 0x040000D3 RID: 211
		private static readonly VideoPlayback.GetPixelAspectRatioDenominatorDelegate GetPixelAspectRatioDenominatorDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetPixelAspectRatioDenominatorDelegate>("UnityEngineInternal.Video.VideoPlayback::GetPixelAspectRatioDenominator");

		// Token: 0x040000D4 RID: 212
		private static readonly VideoPlayback.GetPixelFormatDelegate GetPixelFormatDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetPixelFormatDelegate>("UnityEngineInternal.Video.VideoPlayback::GetPixelFormat");

		// Token: 0x040000D5 RID: 213
		private static readonly VideoPlayback.CanNotSkipOnDropDelegate CanNotSkipOnDropDelegateField = IL2CPP.ResolveICall<VideoPlayback.CanNotSkipOnDropDelegate>("UnityEngineInternal.Video.VideoPlayback::CanNotSkipOnDrop");

		// Token: 0x040000D6 RID: 214
		private static readonly VideoPlayback.SetSkipOnDropDelegate SetSkipOnDropDelegateField = IL2CPP.ResolveICall<VideoPlayback.SetSkipOnDropDelegate>("UnityEngineInternal.Video.VideoPlayback::SetSkipOnDrop");

		// Token: 0x040000D7 RID: 215
		private static readonly VideoPlayback.GetTextureDelegate GetTextureDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetTextureDelegate>("UnityEngineInternal.Video.VideoPlayback::GetTexture");

		// Token: 0x040000D8 RID: 216
		private static readonly VideoPlayback.GetPlaybackSpeedDelegate GetPlaybackSpeedDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetPlaybackSpeedDelegate>("UnityEngineInternal.Video.VideoPlayback::GetPlaybackSpeed");

		// Token: 0x040000D9 RID: 217
		private static readonly VideoPlayback.SetPlaybackSpeedDelegate SetPlaybackSpeedDelegateField = IL2CPP.ResolveICall<VideoPlayback.SetPlaybackSpeedDelegate>("UnityEngineInternal.Video.VideoPlayback::SetPlaybackSpeed");

		// Token: 0x040000DA RID: 218
		private static readonly VideoPlayback.GetLoopDelegate GetLoopDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetLoopDelegate>("UnityEngineInternal.Video.VideoPlayback::GetLoop");

		// Token: 0x040000DB RID: 219
		private static readonly VideoPlayback.SetLoopDelegate SetLoopDelegateField = IL2CPP.ResolveICall<VideoPlayback.SetLoopDelegate>("UnityEngineInternal.Video.VideoPlayback::SetLoop");

		// Token: 0x040000DC RID: 220
		private static readonly VideoPlayback.SetAdjustToLinearSpaceDelegate SetAdjustToLinearSpaceDelegateField = IL2CPP.ResolveICall<VideoPlayback.SetAdjustToLinearSpaceDelegate>("UnityEngineInternal.Video.VideoPlayback::SetAdjustToLinearSpace");

		// Token: 0x040000DD RID: 221
		private static readonly VideoPlayback.GetAudioTrackCountDelegate GetAudioTrackCountDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetAudioTrackCountDelegate>("UnityEngineInternal.Video.VideoPlayback::GetAudioTrackCount");

		// Token: 0x040000DE RID: 222
		private static readonly VideoPlayback.GetAudioChannelCountDelegate GetAudioChannelCountDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetAudioChannelCountDelegate>("UnityEngineInternal.Video.VideoPlayback::GetAudioChannelCount");

		// Token: 0x040000DF RID: 223
		private static readonly VideoPlayback.GetAudioSampleRateDelegate GetAudioSampleRateDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetAudioSampleRateDelegate>("UnityEngineInternal.Video.VideoPlayback::GetAudioSampleRate");

		// Token: 0x040000E0 RID: 224
		private static readonly VideoPlayback.SetAudioTargetDelegate SetAudioTargetDelegateField = IL2CPP.ResolveICall<VideoPlayback.SetAudioTargetDelegate>("UnityEngineInternal.Video.VideoPlayback::SetAudioTarget");

		// Token: 0x040000E1 RID: 225
		private static readonly VideoPlayback.GetAudioSampleProviderIdDelegate GetAudioSampleProviderIdDelegateField = IL2CPP.ResolveICall<VideoPlayback.GetAudioSampleProviderIdDelegate>("UnityEngineInternal.Video.VideoPlayback::GetAudioSampleProviderId");

		// Token: 0x040000E2 RID: 226
		private static readonly VideoPlayback.PlatformSupportsH265Delegate PlatformSupportsH265DelegateField = IL2CPP.ResolveICall<VideoPlayback.PlatformSupportsH265Delegate>("UnityEngineInternal.Video.VideoPlayback::PlatformSupportsH265");

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000180 RID: 384
		private delegate void StartPlaybackDelegate(IntPtr @this);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x06000182 RID: 386
		private delegate void PausePlaybackDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x06000184 RID: 388
		private delegate void StopPlaybackDelegate(IntPtr @this);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x06000186 RID: 390
		private delegate VideoError GetStatusDelegate(IntPtr @this);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x06000188 RID: 392
		private delegate bool IsReadyDelegate(IntPtr @this);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x0600018A RID: 394
		private delegate bool IsPlayingDelegate(IntPtr @this);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x0600018C RID: 396
		private delegate void StepDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x0600018E RID: 398
		private delegate bool CanStepDelegate(IntPtr @this);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000190 RID: 400
		private delegate uint GetWidthDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x06000192 RID: 402
		private delegate uint GetHeightDelegate(IntPtr @this);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate float GetFrameRateDelegate(IntPtr @this);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate float GetDurationDelegate(IntPtr @this);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate ulong GetFrameCountDelegate(IntPtr @this);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x0600019A RID: 410
		private delegate uint GetPixelAspectRatioNumeratorDelegate(IntPtr @this);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x0600019C RID: 412
		private delegate uint GetPixelAspectRatioDenominatorDelegate(IntPtr @this);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x0600019E RID: 414
		private delegate VideoPixelFormat GetPixelFormatDelegate(IntPtr @this);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060001A0 RID: 416
		private delegate bool CanNotSkipOnDropDelegate(IntPtr @this);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060001A2 RID: 418
		private delegate void SetSkipOnDropDelegate(IntPtr @this, bool skipOnDrop);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x060001A4 RID: 420
		private delegate bool GetTextureDelegate(IntPtr @this, IntPtr texture, [Out] IntPtr outputFrameNum);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x060001A6 RID: 422
		private delegate float GetPlaybackSpeedDelegate(IntPtr @this);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x060001A8 RID: 424
		private delegate void SetPlaybackSpeedDelegate(IntPtr @this, float value);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x060001AA RID: 426
		private delegate bool GetLoopDelegate(IntPtr @this);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x060001AC RID: 428
		private delegate void SetLoopDelegate(IntPtr @this, bool value);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x060001AE RID: 430
		private delegate void SetAdjustToLinearSpaceDelegate(IntPtr @this, bool enable);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x060001B0 RID: 432
		private delegate ushort GetAudioTrackCountDelegate(IntPtr @this);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x060001B2 RID: 434
		private delegate ushort GetAudioChannelCountDelegate(IntPtr @this, ushort trackIdx);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x060001B4 RID: 436
		private delegate uint GetAudioSampleRateDelegate(IntPtr @this, ushort trackIdx);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x060001B6 RID: 438
		private delegate void SetAudioTargetDelegate(IntPtr @this, ushort trackIdx, bool enabled, bool softwareOutput, IntPtr audioSource);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x060001B8 RID: 440
		private delegate uint GetAudioSampleProviderIdDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x060001BA RID: 442
		private delegate bool PlatformSupportsH265Delegate();
	}
}
