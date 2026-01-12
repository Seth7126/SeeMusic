using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public class MediaPlayerEvent : UnityEvent<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode>
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x0001AA8C File Offset: 0x00018C8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058283, RefRangeEnd = 1058284, XrefRangeStart = 1058282, XrefRangeEnd = 1058283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasListeners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerEvent.NativeMethodInfoPtr_HasListeners_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001AADC File Offset: 0x00018CDC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1058294, RefRangeEnd = 1058306, XrefRangeStart = 1058284, XrefRangeEnd = 1058294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void AddListener(UnityAction<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode> call)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(call);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerEvent.NativeMethodInfoPtr_AddListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001AB38 File Offset: 0x00018D38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1058315, RefRangeEnd = 1058319, XrefRangeStart = 1058306, XrefRangeEnd = 1058315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void RemoveListener(UnityAction<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode> call)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(call);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerEvent.NativeMethodInfoPtr_RemoveListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001AB94 File Offset: 0x00018D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058319, XrefRangeEnd = 1058323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void RemoveAllListeners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerEvent.NativeMethodInfoPtr_RemoveAllListeners_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001ABD8 File Offset: 0x00018DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058323, XrefRangeEnd = 1058334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPlayerEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaPlayerEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001AC24 File Offset: 0x00018E24
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPlayerEvent()
		{
			Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "MediaPlayerEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr);
			MediaPlayerEvent.NativeFieldInfoPtr__listeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, "_listeners");
			MediaPlayerEvent.NativeMethodInfoPtr_HasListeners_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, 100663921);
			MediaPlayerEvent.NativeMethodInfoPtr_AddListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, 100663922);
			MediaPlayerEvent.NativeMethodInfoPtr_RemoveListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, 100663923);
			MediaPlayerEvent.NativeMethodInfoPtr_RemoveAllListeners_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, 100663924);
			MediaPlayerEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaPlayerEvent>.NativeClassPtr, 100663925);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001ACCC File Offset: 0x00018ECC
		public MediaPlayerEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001ACD8 File Offset: 0x00018ED8
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001AD0C File Offset: 0x00018F0C
		public unsafe List<UnityAction<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode>> _listeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayerEvent.NativeFieldInfoPtr__listeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityAction<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaPlayerEvent.NativeFieldInfoPtr__listeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr__listeners;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_HasListeners_Public_Boolean_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_AddListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_RemoveListener_Public_Void_UnityAction_3_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAllListeners_Public_Void_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000031 RID: 49
		public enum EventType
		{
			// Token: 0x04000425 RID: 1061
			MetaDataReady,
			// Token: 0x04000426 RID: 1062
			ReadyToPlay,
			// Token: 0x04000427 RID: 1063
			Started,
			// Token: 0x04000428 RID: 1064
			FirstFrameReady,
			// Token: 0x04000429 RID: 1065
			FinishedPlaying,
			// Token: 0x0400042A RID: 1066
			Closing,
			// Token: 0x0400042B RID: 1067
			Error,
			// Token: 0x0400042C RID: 1068
			SubtitleChange,
			// Token: 0x0400042D RID: 1069
			Stalled,
			// Token: 0x0400042E RID: 1070
			Unstalled,
			// Token: 0x0400042F RID: 1071
			ResolutionChanged,
			// Token: 0x04000430 RID: 1072
			StartedSeeking,
			// Token: 0x04000431 RID: 1073
			FinishedSeeking,
			// Token: 0x04000432 RID: 1074
			StartedBuffering,
			// Token: 0x04000433 RID: 1075
			FinishedBuffering,
			// Token: 0x04000434 RID: 1076
			PropertiesChanged,
			// Token: 0x04000435 RID: 1077
			PlaylistItemChanged,
			// Token: 0x04000436 RID: 1078
			PlaylistFinished,
			// Token: 0x04000437 RID: 1079
			TextTracksChanged,
			// Token: 0x04000438 RID: 1080
			Paused,
			// Token: 0x04000439 RID: 1081
			Unpaused,
			// Token: 0x0400043A RID: 1082
			TextCueChanged = 7
		}
	}
}
