using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;
using UnityEngine.Video;

namespace UnityEngine.Experimental.Video
{
	// Token: 0x02000002 RID: 2
	[StructLayout(2)]
	public struct VideoClipPlayable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180667, XrefRangeEnd = 1180671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(VideoClipPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VideoClipPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E8 File Offset: 0x000002E8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoClipPlayable()
		{
			Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VideoModule.dll", "UnityEngine.Experimental.Video", "VideoClipPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr);
			VideoClipPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr, "m_Handle");
			VideoClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr, 100663297);
			VideoClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VideoClipPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr, 100663298);
			VideoClipPlayable.GetClipInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.GetClipInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::GetClipInternal");
			VideoClipPlayable.SetClipInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.SetClipInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::SetClipInternal");
			VideoClipPlayable.GetLoopedInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.GetLoopedInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::GetLoopedInternal");
			VideoClipPlayable.SetLoopedInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.SetLoopedInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::SetLoopedInternal");
			VideoClipPlayable.GetIsPlayingInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.GetIsPlayingInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::GetIsPlayingInternal");
			VideoClipPlayable.GetStartDelayInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.GetStartDelayInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::GetStartDelayInternal");
			VideoClipPlayable.SetStartDelayInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.SetStartDelayInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::SetStartDelayInternal");
			VideoClipPlayable.GetPauseDelayInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.GetPauseDelayInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::GetPauseDelayInternal");
			VideoClipPlayable.SetPauseDelayInternalDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.SetPauseDelayInternalDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::SetPauseDelayInternal");
			VideoClipPlayable.InternalCreateVideoClipPlayableDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.InternalCreateVideoClipPlayableDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::InternalCreateVideoClipPlayable");
			VideoClipPlayable.ValidateTypeDelegateField = IL2CPP.ResolveICall<VideoClipPlayable.ValidateTypeDelegate>("UnityEngine.Experimental.Video.VideoClipPlayable::ValidateType");
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021F9 File Offset: 0x000003F9
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VideoClipPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000220B File Offset: 0x0000040B
		public static VideoClipPlayable Create(PlayableGraph graph, VideoClip clip, bool looping)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002218 File Offset: 0x00000418
		public static PlayableHandle CreateHandle(PlayableGraph graph, VideoClip clip, bool looping)
		{
			PlayableHandle @null = PlayableHandle.Null;
			bool flag = !VideoClipPlayable.InternalCreateVideoClipPlayable(ref graph, clip, looping, ref @null);
			PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000224C File Offset: 0x0000044C
		public static implicit operator Playable(VideoClipPlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000226C File Offset: 0x0000046C
		public static explicit operator VideoClipPlayable(Playable playable)
		{
			return new VideoClipPlayable(playable.GetHandle());
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000228C File Offset: 0x0000048C
		public VideoClip GetClip()
		{
			return VideoClipPlayable.GetClipInternal(ref this.m_Handle);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022A9 File Offset: 0x000004A9
		public void SetClip(VideoClip value)
		{
			VideoClipPlayable.SetClipInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022BC File Offset: 0x000004BC
		public bool GetLooped()
		{
			return VideoClipPlayable.GetLoopedInternal(ref this.m_Handle);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022D9 File Offset: 0x000004D9
		public void SetLooped(bool value)
		{
			VideoClipPlayable.SetLoopedInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022EC File Offset: 0x000004EC
		public bool IsPlaying()
		{
			return VideoClipPlayable.GetIsPlayingInternal(ref this.m_Handle);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000230C File Offset: 0x0000050C
		public double GetStartDelay()
		{
			return VideoClipPlayable.GetStartDelayInternal(ref this.m_Handle);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002329 File Offset: 0x00000529
		public void SetStartDelay(double value)
		{
			this.ValidateStartDelayInternal(value);
			VideoClipPlayable.SetStartDelayInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002344 File Offset: 0x00000544
		public double GetPauseDelay()
		{
			return VideoClipPlayable.GetPauseDelayInternal(ref this.m_Handle);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002364 File Offset: 0x00000564
		public void GetPauseDelay(double value)
		{
			double pauseDelayInternal = VideoClipPlayable.GetPauseDelayInternal(ref this.m_Handle);
			bool flag = this.m_Handle.GetPlayState() == PlayState.Playing && (value < 0.05 || (pauseDelayInternal != 0.0 && pauseDelayInternal < 0.05));
			if (flag)
			{
				throw new ArgumentException("VideoClipPlayable.pauseDelay: Setting new delay when existing delay is too small or 0.0 (" + pauseDelayInternal.ToString() + "), Video system will not be able to change in time");
			}
			VideoClipPlayable.SetPauseDelayInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000023E6 File Offset: 0x000005E6
		public void Seek(double startTime, double startDelay)
		{
			this.Seek(startTime, startDelay, 0.0);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000023FC File Offset: 0x000005FC
		public void Seek(double startTime, double startDelay, double duration)
		{
			this.ValidateStartDelayInternal(startDelay);
			VideoClipPlayable.SetStartDelayInternal(ref this.m_Handle, startDelay);
			bool flag = duration > 0.0;
			if (flag)
			{
				this.m_Handle.SetDuration(duration + startTime);
				VideoClipPlayable.SetPauseDelayInternal(ref this.m_Handle, startDelay + duration);
			}
			else
			{
				this.m_Handle.SetDuration(double.MaxValue);
				VideoClipPlayable.SetPauseDelayInternal(ref this.m_Handle, 0.0);
			}
			this.m_Handle.SetTime(startTime);
			this.m_Handle.Play();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002498 File Offset: 0x00000698
		public void ValidateStartDelayInternal(double startDelay)
		{
			double startDelayInternal = VideoClipPlayable.GetStartDelayInternal(ref this.m_Handle);
			bool flag = this.IsPlaying() && (startDelay < 0.05 || (startDelayInternal >= 1E-05 && startDelayInternal < 0.05));
			if (flag)
			{
				Debug.LogWarning("VideoClipPlayable.StartDelay: Setting new delay when existing delay is too small or 0.0 (" + startDelayInternal.ToString() + "), Video system will not be able to change in time");
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000250C File Offset: 0x0000070C
		public static VideoClip GetClipInternal(ref PlayableHandle hdl)
		{
			IntPtr intPtr = VideoClipPlayable.GetClipInternalDelegateField(ref hdl);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoClip>(intPtr2) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000253F File Offset: 0x0000073F
		public static void SetClipInternal(ref PlayableHandle hdl, VideoClip clip)
		{
			VideoClipPlayable.SetClipInternalDelegateField(ref hdl, IL2CPP.Il2CppObjectBaseToPtr(clip));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002558 File Offset: 0x00000758
		public static bool GetLoopedInternal(ref PlayableHandle hdl)
		{
			return VideoClipPlayable.GetLoopedInternalDelegateField(ref hdl);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002568 File Offset: 0x00000768
		public static void SetLoopedInternal(ref PlayableHandle hdl, bool looped)
		{
			VideoClipPlayable.SetLoopedInternalDelegateField(ref hdl, looped);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000257C File Offset: 0x0000077C
		public static bool GetIsPlayingInternal(ref PlayableHandle hdl)
		{
			return VideoClipPlayable.GetIsPlayingInternalDelegateField(ref hdl);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000258C File Offset: 0x0000078C
		public static double GetStartDelayInternal(ref PlayableHandle hdl)
		{
			return VideoClipPlayable.GetStartDelayInternalDelegateField(ref hdl);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000259C File Offset: 0x0000079C
		public static void SetStartDelayInternal(ref PlayableHandle hdl, double delay)
		{
			VideoClipPlayable.SetStartDelayInternalDelegateField(ref hdl, delay);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000025B0 File Offset: 0x000007B0
		public static double GetPauseDelayInternal(ref PlayableHandle hdl)
		{
			return VideoClipPlayable.GetPauseDelayInternalDelegateField(ref hdl);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000025C0 File Offset: 0x000007C0
		public static void SetPauseDelayInternal(ref PlayableHandle hdl, double delay)
		{
			VideoClipPlayable.SetPauseDelayInternalDelegateField(ref hdl, delay);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000025D4 File Offset: 0x000007D4
		public static bool InternalCreateVideoClipPlayable(ref PlayableGraph graph, VideoClip clip, bool looping, ref PlayableHandle handle)
		{
			return VideoClipPlayable.InternalCreateVideoClipPlayableDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(clip), looping, ref handle);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000025F5 File Offset: 0x000007F5
		public static bool ValidateType(ref PlayableHandle hdl)
		{
			return VideoClipPlayable.ValidateTypeDelegateField(ref hdl);
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VideoClipPlayable_0;

		// Token: 0x04000004 RID: 4
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000005 RID: 5
		private static readonly VideoClipPlayable.GetClipInternalDelegate GetClipInternalDelegateField;

		// Token: 0x04000006 RID: 6
		private static readonly VideoClipPlayable.SetClipInternalDelegate SetClipInternalDelegateField;

		// Token: 0x04000007 RID: 7
		private static readonly VideoClipPlayable.GetLoopedInternalDelegate GetLoopedInternalDelegateField;

		// Token: 0x04000008 RID: 8
		private static readonly VideoClipPlayable.SetLoopedInternalDelegate SetLoopedInternalDelegateField;

		// Token: 0x04000009 RID: 9
		private static readonly VideoClipPlayable.GetIsPlayingInternalDelegate GetIsPlayingInternalDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly VideoClipPlayable.GetStartDelayInternalDelegate GetStartDelayInternalDelegateField;

		// Token: 0x0400000B RID: 11
		private static readonly VideoClipPlayable.SetStartDelayInternalDelegate SetStartDelayInternalDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly VideoClipPlayable.GetPauseDelayInternalDelegate GetPauseDelayInternalDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly VideoClipPlayable.SetPauseDelayInternalDelegate SetPauseDelayInternalDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly VideoClipPlayable.InternalCreateVideoClipPlayableDelegate InternalCreateVideoClipPlayableDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly VideoClipPlayable.ValidateTypeDelegate ValidateTypeDelegateField;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000021 RID: 33
		private delegate IntPtr GetClipInternalDelegate(IntPtr hdl);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000023 RID: 35
		private delegate void SetClipInternalDelegate(IntPtr hdl, IntPtr clip);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000025 RID: 37
		private delegate bool GetLoopedInternalDelegate(IntPtr hdl);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000027 RID: 39
		private delegate void SetLoopedInternalDelegate(IntPtr hdl, bool looped);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000029 RID: 41
		private delegate bool GetIsPlayingInternalDelegate(IntPtr hdl);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600002B RID: 43
		private delegate double GetStartDelayInternalDelegate(IntPtr hdl);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600002D RID: 45
		private delegate void SetStartDelayInternalDelegate(IntPtr hdl, double delay);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600002F RID: 47
		private delegate double GetPauseDelayInternalDelegate(IntPtr hdl);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000031 RID: 49
		private delegate void SetPauseDelayInternalDelegate(IntPtr hdl, double delay);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000033 RID: 51
		private delegate bool InternalCreateVideoClipPlayableDelegate(IntPtr graph, IntPtr clip, bool looping, IntPtr handle);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000035 RID: 53
		private delegate bool ValidateTypeDelegate(IntPtr hdl);
	}
}
