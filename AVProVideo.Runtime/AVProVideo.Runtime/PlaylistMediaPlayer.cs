using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000022 RID: 34
	public class PlaylistMediaPlayer : MediaPlayer
	{
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000362 RID: 866 RVA: 0x000112CC File Offset: 0x0000F4CC
		public unsafe MediaPlayer CurrentPlayer
		{
			[CallerCount(29)]
			[CachedScanResults(RefRangeStart = 1057236, RefRangeEnd = 1057265, XrefRangeStart = 1057232, XrefRangeEnd = 1057236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_CurrentPlayer_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000363 RID: 867 RVA: 0x00011324 File Offset: 0x0000F524
		public unsafe MediaPlayer NextPlayer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_NextPlayer_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0001137C File Offset: 0x0000F57C
		public unsafe MediaPlaylist Playlist
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_Playlist_Public_get_MediaPlaylist_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlaylist>(intPtr3) : null;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000113D4 File Offset: 0x0000F5D4
		public unsafe int PlaylistIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_PlaylistIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00011424 File Offset: 0x0000F624
		public unsafe MediaPlaylist.MediaItem PlaylistItem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057265, XrefRangeEnd = 1057269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_PlaylistItem_Public_get_MediaItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlaylist.MediaItem>(intPtr3) : null;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0001147C File Offset: 0x0000F67C
		// (set) Token: 0x06000368 RID: 872 RVA: 0x000114CC File Offset: 0x0000F6CC
		public unsafe PlaylistMediaPlayer.Transition DefaultTransition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransition_Public_get_Transition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransition_Public_set_Void_Transition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00011520 File Offset: 0x0000F720
		// (set) Token: 0x0600036A RID: 874 RVA: 0x00011570 File Offset: 0x0000F770
		public unsafe float DefaultTransitionDuration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransitionDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransitionDuration_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600036B RID: 875 RVA: 0x000115C4 File Offset: 0x0000F7C4
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00011614 File Offset: 0x0000F814
		public unsafe PlaylistMediaPlayer.Easing.Preset DefaultTransitionEasing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransitionEasing_Public_get_Preset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransitionEasing_Public_set_Void_Preset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00011668 File Offset: 0x0000F868
		// (set) Token: 0x0600036E RID: 878 RVA: 0x000116B8 File Offset: 0x0000F8B8
		public unsafe bool AutoCloseVideo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_AutoCloseVideo_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_AutoCloseVideo_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0001170C File Offset: 0x0000F90C
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0001175C File Offset: 0x0000F95C
		public unsafe PlaylistMediaPlayer.PlaylistLoopMode LoopMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_LoopMode_Public_get_PlaylistLoopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_LoopMode_Public_set_Void_PlaylistLoopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000117B0 File Offset: 0x0000F9B0
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00011800 File Offset: 0x0000FA00
		public unsafe bool AutoProgress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_get_AutoProgress_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_set_AutoProgress_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00011854 File Offset: 0x0000FA54
		public unsafe override IMediaInfo Info
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057269, XrefRangeEnd = 1057274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_get_Info_Public_Virtual_get_IMediaInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000118B8 File Offset: 0x0000FAB8
		public unsafe override IMediaControl Control
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057274, XrefRangeEnd = 1057279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_get_Control_Public_Virtual_get_IMediaControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMediaControl>(intPtr3) : null;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0001191C File Offset: 0x0000FB1C
		public unsafe override ITextureProducer TextureProducer
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057279, XrefRangeEnd = 1057284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_get_ITextureProducer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextureProducer>(intPtr3) : null;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011980 File Offset: 0x0000FB80
		// (set) Token: 0x06000377 RID: 887 RVA: 0x000119DC File Offset: 0x0000FBDC
		public unsafe override float AudioVolume
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057284, XrefRangeEnd = 1057292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00011A3C File Offset: 0x0000FC3C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00011A98 File Offset: 0x0000FC98
		public unsafe override bool AudioMuted
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057292, XrefRangeEnd = 1057299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00011AF8 File Offset: 0x0000FCF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057299, XrefRangeEnd = 1057305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00011B48 File Offset: 0x0000FD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057305, XrefRangeEnd = 1057311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00011B98 File Offset: 0x0000FD98
		[CallerCount(0)]
		public unsafe bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00011BE8 File Offset: 0x0000FDE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057369, RefRangeEnd = 1057370, XrefRangeStart = 1057311, XrefRangeEnd = 1057369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwapPlayers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_SwapPlayers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00011C2C File Offset: 0x0000FE2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057380, RefRangeEnd = 1057381, XrefRangeStart = 1057370, XrefRangeEnd = 1057380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetCurrentTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetCurrentTexture_Private_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00011C84 File Offset: 0x0000FE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057381, XrefRangeEnd = 1057388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture GetNextTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetNextTexture_Private_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00011CDC File Offset: 0x0000FEDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057388, XrefRangeEnd = 1057414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00011D20 File Offset: 0x0000FF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057414, XrefRangeEnd = 1057449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00011D70 File Offset: 0x0000FF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057449, XrefRangeEnd = 1057474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00011DB4 File Offset: 0x0000FFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057474, XrefRangeEnd = 1057490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref et;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00011E34 File Offset: 0x00010034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057490, XrefRangeEnd = 1057491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PrevItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_PrevItem_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00011E84 File Offset: 0x00010084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057496, RefRangeEnd = 1057497, XrefRangeStart = 1057491, XrefRangeEnd = 1057496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NextItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_NextItem_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00011ED4 File Offset: 0x000100D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057497, XrefRangeEnd = 1057500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanJumpToItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_CanJumpToItem_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00011F38 File Offset: 0x00010138
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1057508, RefRangeEnd = 1057511, XrefRangeStart = 1057500, XrefRangeEnd = 1057508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool JumpToItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_JumpToItem_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00011F9C File Offset: 0x0001019C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057531, RefRangeEnd = 1057532, XrefRangeStart = 1057511, XrefRangeEnd = 1057531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenVideoFile(MediaPlaylist.MediaItem mediaItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_OpenVideoFile_Public_Void_MediaItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00011FF8 File Offset: 0x000101F8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1057536, RefRangeEnd = 1057541, XrefRangeStart = 1057532, XrefRangeEnd = 1057536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTransitioning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_IsTransitioning_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00012048 File Offset: 0x00010248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1057614, RefRangeEnd = 1057615, XrefRangeStart = 1057541, XrefRangeEnd = 1057614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTransition(PlaylistMediaPlayer.Transition transition, float duration, PlaylistMediaPlayer.Easing.Preset easing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref easing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_SetTransition_Private_Void_Transition_Single_Preset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000120C4 File Offset: 0x000102C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057615, XrefRangeEnd = 1057631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlaylistMediaPlayer.NativeMethodInfoPtr_Update_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00012114 File Offset: 0x00010314
		[CallerCount(0)]
		public unsafe virtual Texture GetTexture(int index = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Final_New_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001217C File Offset: 0x0001037C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057631, XrefRangeEnd = 1057636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetTextureCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000121CC File Offset: 0x000103CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057636, XrefRangeEnd = 1057641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001221C File Offset: 0x0001041C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057641, XrefRangeEnd = 1057646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool SupportsTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001226C File Offset: 0x0001046C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057646, XrefRangeEnd = 1057651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long GetTextureTimeStamp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000122BC File Offset: 0x000104BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057651, XrefRangeEnd = 1057656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float GetTexturePixelAspectRatio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001230C File Offset: 0x0001050C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057656, XrefRangeEnd = 1057661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001235C File Offset: 0x0001055C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057661, XrefRangeEnd = 1057665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Matrix4x4 GetYpCbCrTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_Final_New_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000123AC File Offset: 0x000105AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057665, XrefRangeEnd = 1057670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual StereoPacking GetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000123FC File Offset: 0x000105FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057670, XrefRangeEnd = 1057675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TransparencyMode GetTextureTransparency()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_Final_New_TransparencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001244C File Offset: 0x0001064C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057675, XrefRangeEnd = 1057680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AlphaPacking GetTextureAlphaPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001249C File Offset: 0x0001069C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057680, XrefRangeEnd = 1057685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<float> GetAffineTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_Final_New_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000124F4 File Offset: 0x000106F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057685, XrefRangeEnd = 1057689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Matrix4x4 GetTextureMatrix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_Final_New_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00012544 File Offset: 0x00010744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057689, XrefRangeEnd = 1057712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTransitionName(PlaylistMediaPlayer.Transition transition)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr_GetTransitionName_Private_Static_String_Transition_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00012594 File Offset: 0x00010794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057712, XrefRangeEnd = 1057730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlaylistMediaPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000125E0 File Offset: 0x000107E0
		// Note: this type is marked as 'beforefieldinit'.
		static PlaylistMediaPlayer()
		{
			Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "PlaylistMediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr);
			PlaylistMediaPlayer.NativeFieldInfoPtr__transitionShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_transitionShader");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playerA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playerA");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playerB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playerB");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAutoProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlistAutoProgress");
			PlaylistMediaPlayer.NativeFieldInfoPtr__autoCloseVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_autoCloseVideo");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlistLoopMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlistLoopMode");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlist");
			PlaylistMediaPlayer.NativeFieldInfoPtr__pausePreviousOnTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_pausePreviousOnTransition");
			PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_defaultTransition");
			PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_defaultTransitionDuration");
			PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionEasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_defaultTransitionEasing");
			PlaylistMediaPlayer.NativeFieldInfoPtr_PropFromTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "PropFromTex");
			PlaylistMediaPlayer.NativeFieldInfoPtr_PropFade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "PropFade");
			PlaylistMediaPlayer.NativeFieldInfoPtr__isPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_isPaused");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlistIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlistIndex");
			PlaylistMediaPlayer.NativeFieldInfoPtr__nextPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_nextPlayer");
			PlaylistMediaPlayer.NativeFieldInfoPtr__material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_material");
			PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_currentTransition");
			PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_currentTransitionName");
			PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_currentTransitionDuration");
			PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionEasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_currentTransitionEasing");
			PlaylistMediaPlayer.NativeFieldInfoPtr__textureTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_textureTimer");
			PlaylistMediaPlayer.NativeFieldInfoPtr__transitionTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_transitionTimer");
			PlaylistMediaPlayer.NativeFieldInfoPtr__easeFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_easeFunc");
			PlaylistMediaPlayer.NativeFieldInfoPtr__rt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_rt");
			PlaylistMediaPlayer.NativeFieldInfoPtr__currentItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_currentItem");
			PlaylistMediaPlayer.NativeFieldInfoPtr__nextItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_nextItem");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlistAudioVolume");
			PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioMuted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "_playlistAudioMuted");
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_CurrentPlayer_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663647);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_NextPlayer_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663648);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_Playlist_Public_get_MediaPlaylist_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663649);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_PlaylistIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663650);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_PlaylistItem_Public_get_MediaItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663651);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransition_Public_get_Transition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663652);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransition_Public_set_Void_Transition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663653);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransitionDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663654);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransitionDuration_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663655);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_DefaultTransitionEasing_Public_get_Preset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663656);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_DefaultTransitionEasing_Public_set_Void_Preset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663657);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_AutoCloseVideo_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663658);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_AutoCloseVideo_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663659);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_LoopMode_Public_get_PlaylistLoopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663660);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_LoopMode_Public_set_Void_PlaylistLoopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663661);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_AutoProgress_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663662);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_AutoProgress_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663663);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_Info_Public_Virtual_get_IMediaInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663664);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_Control_Public_Virtual_get_IMediaControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663665);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_get_ITextureProducer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663666);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663667);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663668);
			PlaylistMediaPlayer.NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663669);
			PlaylistMediaPlayer.NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663670);
			PlaylistMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663671);
			PlaylistMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663672);
			PlaylistMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663673);
			PlaylistMediaPlayer.NativeMethodInfoPtr_SwapPlayers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663674);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetCurrentTexture_Private_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663675);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetNextTexture_Private_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663676);
			PlaylistMediaPlayer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663677);
			PlaylistMediaPlayer.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663678);
			PlaylistMediaPlayer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663679);
			PlaylistMediaPlayer.NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663680);
			PlaylistMediaPlayer.NativeMethodInfoPtr_PrevItem_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663681);
			PlaylistMediaPlayer.NativeMethodInfoPtr_NextItem_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663682);
			PlaylistMediaPlayer.NativeMethodInfoPtr_CanJumpToItem_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663683);
			PlaylistMediaPlayer.NativeMethodInfoPtr_JumpToItem_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663684);
			PlaylistMediaPlayer.NativeMethodInfoPtr_OpenVideoFile_Public_Void_MediaItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663685);
			PlaylistMediaPlayer.NativeMethodInfoPtr_IsTransitioning_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663686);
			PlaylistMediaPlayer.NativeMethodInfoPtr_SetTransition_Private_Void_Transition_Single_Preset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663687);
			PlaylistMediaPlayer.NativeMethodInfoPtr_Update_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663688);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Final_New_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663689);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663690);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663691);
			PlaylistMediaPlayer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663692);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663693);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663694);
			PlaylistMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663695);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_Final_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663696);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663697);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_Final_New_TransparencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663698);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663699);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_Final_New_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663700);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_Final_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663701);
			PlaylistMediaPlayer.NativeMethodInfoPtr_GetTransitionName_Private_Static_String_Transition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663702);
			PlaylistMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, 100663703);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00012CC8 File Offset: 0x00010EC8
		public PlaylistMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00012CD4 File Offset: 0x00010ED4
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00012D08 File Offset: 0x00010F08
		public unsafe Shader _transitionShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__transitionShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__transitionShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00012D30 File Offset: 0x00010F30
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00012D64 File Offset: 0x00010F64
		public unsafe MediaPlayer _playerA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playerA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playerA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00012D8C File Offset: 0x00010F8C
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00012DC0 File Offset: 0x00010FC0
		public unsafe MediaPlayer _playerB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playerB);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playerB), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00012DE8 File Offset: 0x00010FE8
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00012E10 File Offset: 0x00011010
		public unsafe bool _playlistAutoProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAutoProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAutoProgress)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00012E34 File Offset: 0x00011034
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00012E5C File Offset: 0x0001105C
		public unsafe bool _autoCloseVideo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__autoCloseVideo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__autoCloseVideo)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00012E80 File Offset: 0x00011080
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00012EA8 File Offset: 0x000110A8
		public unsafe PlaylistMediaPlayer.PlaylistLoopMode _playlistLoopMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistLoopMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistLoopMode)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00012ECC File Offset: 0x000110CC
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00012F00 File Offset: 0x00011100
		public unsafe MediaPlaylist _playlist
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlist);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlaylist>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlist), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00012F28 File Offset: 0x00011128
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00012F50 File Offset: 0x00011150
		public unsafe bool _pausePreviousOnTransition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__pausePreviousOnTransition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__pausePreviousOnTransition)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00012F74 File Offset: 0x00011174
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00012F9C File Offset: 0x0001119C
		public unsafe PlaylistMediaPlayer.Transition _defaultTransition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransition)) = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00012FC0 File Offset: 0x000111C0
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00012FE8 File Offset: 0x000111E8
		public unsafe float _defaultTransitionDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionDuration)) = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001300C File Offset: 0x0001120C
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00013034 File Offset: 0x00011234
		public unsafe PlaylistMediaPlayer.Easing.Preset _defaultTransitionEasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionEasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__defaultTransitionEasing)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00013058 File Offset: 0x00011258
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x0001309B File Offset: 0x0001129B
		public unsafe static LazyShaderProperty PropFromTex
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(PlaylistMediaPlayer.NativeFieldInfoPtr_PropFromTex, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlaylistMediaPlayer.NativeFieldInfoPtr_PropFromTex, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x000130B8 File Offset: 0x000112B8
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x000130FB File Offset: 0x000112FB
		public unsafe static LazyShaderProperty PropFade
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(PlaylistMediaPlayer.NativeFieldInfoPtr_PropFade, intPtr);
				return new LazyShaderProperty(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LazyShaderProperty>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlaylistMediaPlayer.NativeFieldInfoPtr_PropFade, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00013118 File Offset: 0x00011318
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00013140 File Offset: 0x00011340
		public unsafe bool _isPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__isPaused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__isPaused)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00013164 File Offset: 0x00011364
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0001318C File Offset: 0x0001138C
		public unsafe int _playlistIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistIndex)) = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003BB RID: 955 RVA: 0x000131B0 File Offset: 0x000113B0
		// (set) Token: 0x060003BC RID: 956 RVA: 0x000131E4 File Offset: 0x000113E4
		public unsafe MediaPlayer _nextPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__nextPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__nextPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0001320C File Offset: 0x0001140C
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00013240 File Offset: 0x00011440
		public unsafe Material _material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00013268 File Offset: 0x00011468
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00013290 File Offset: 0x00011490
		public unsafe PlaylistMediaPlayer.Transition _currentTransition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransition)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000132B4 File Offset: 0x000114B4
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x000132DD File Offset: 0x000114DD
		public unsafe string _currentTransitionName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00013304 File Offset: 0x00011504
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0001332C File Offset: 0x0001152C
		public unsafe float _currentTransitionDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionDuration)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00013350 File Offset: 0x00011550
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00013378 File Offset: 0x00011578
		public unsafe PlaylistMediaPlayer.Easing.Preset _currentTransitionEasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionEasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentTransitionEasing)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0001339C File Offset: 0x0001159C
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x000133C4 File Offset: 0x000115C4
		public unsafe float _textureTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__textureTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__textureTimer)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000133E8 File Offset: 0x000115E8
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00013410 File Offset: 0x00011610
		public unsafe float _transitionTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__transitionTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__transitionTimer)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00013434 File Offset: 0x00011634
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00013468 File Offset: 0x00011668
		public unsafe Func<float, float> _easeFunc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__easeFunc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__easeFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00013490 File Offset: 0x00011690
		// (set) Token: 0x060003CE RID: 974 RVA: 0x000134C4 File Offset: 0x000116C4
		public unsafe RenderTexture _rt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__rt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__rt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000134EC File Offset: 0x000116EC
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00013520 File Offset: 0x00011720
		public unsafe MediaPlaylist.MediaItem _currentItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlaylist.MediaItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__currentItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00013548 File Offset: 0x00011748
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x0001357C File Offset: 0x0001177C
		public unsafe MediaPlaylist.MediaItem _nextItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__nextItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlaylist.MediaItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__nextItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000135A4 File Offset: 0x000117A4
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x000135CC File Offset: 0x000117CC
		public unsafe float _playlistAudioVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioVolume)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000135F0 File Offset: 0x000117F0
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x00013618 File Offset: 0x00011818
		public unsafe bool _playlistAudioMuted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioMuted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.NativeFieldInfoPtr__playlistAudioMuted)) = value;
			}
		}

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr__transitionShader;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr__playerA;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeFieldInfoPtr__playerB;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeFieldInfoPtr__playlistAutoProgress;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeFieldInfoPtr__autoCloseVideo;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeFieldInfoPtr__playlistLoopMode;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeFieldInfoPtr__playlist;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeFieldInfoPtr__pausePreviousOnTransition;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeFieldInfoPtr__defaultTransition;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeFieldInfoPtr__defaultTransitionDuration;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeFieldInfoPtr__defaultTransitionEasing;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeFieldInfoPtr_PropFromTex;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeFieldInfoPtr_PropFade;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr__isPaused;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr__playlistIndex;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr__nextPlayer;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr__material;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr__currentTransition;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr__currentTransitionName;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr__currentTransitionDuration;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr__currentTransitionEasing;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr__textureTimer;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr__transitionTimer;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr__easeFunc;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr__rt;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr__currentItem;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeFieldInfoPtr__nextItem;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr__playlistAudioVolume;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr__playlistAudioMuted;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentPlayer_Public_get_MediaPlayer_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_get_NextPlayer_Public_get_MediaPlayer_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_get_Playlist_Public_get_MediaPlaylist_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_get_PlaylistIndex_Public_get_Int32_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_get_PlaylistItem_Public_get_MediaItem_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultTransition_Public_get_Transition_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultTransition_Public_set_Void_Transition_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultTransitionDuration_Public_get_Single_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultTransitionDuration_Public_set_Void_Single_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultTransitionEasing_Public_get_Preset_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultTransitionEasing_Public_set_Void_Preset_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoCloseVideo_Public_get_Boolean_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoCloseVideo_Public_set_Void_Boolean_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopMode_Public_get_PlaylistLoopMode_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_set_LoopMode_Public_set_Void_PlaylistLoopMode_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoProgress_Public_get_Boolean_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoProgress_Public_set_Void_Boolean_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_get_Info_Public_Virtual_get_IMediaInfo_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_get_Control_Public_Virtual_get_IMediaControl_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureProducer_Public_Virtual_get_ITextureProducer_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioVolume_Public_Virtual_get_Single_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioVolume_Public_Virtual_set_Void_Single_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioMuted_Public_Virtual_get_Boolean_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioMuted_Public_Virtual_set_Void_Boolean_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Void_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Void_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Boolean_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_SwapPlayers_Private_Void_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTexture_Private_Texture_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_GetNextTexture_Private_Texture_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_PrevItem_Public_Boolean_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_NextItem_Public_Boolean_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_CanJumpToItem_Public_Boolean_Int32_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_JumpToItem_Public_Boolean_Int32_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_OpenVideoFile_Public_Void_MediaItem_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_IsTransitioning_Private_Boolean_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_SetTransition_Private_Void_Transition_Single_Preset_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_Update_Protected_Virtual_Void_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Virtual_Final_New_Texture_Int32_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Final_New_Int32_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Final_New_Int64_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Final_New_Single_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_Final_New_Matrix4x4_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_Final_New_TransparencyMode_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_Final_New_Il2CppStructArray_1_Single_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_Final_New_Matrix4x4_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_GetTransitionName_Private_Static_String_Transition_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000023 RID: 35
		public enum Transition
		{
			// Token: 0x040002E1 RID: 737
			None,
			// Token: 0x040002E2 RID: 738
			Fade,
			// Token: 0x040002E3 RID: 739
			Black,
			// Token: 0x040002E4 RID: 740
			White,
			// Token: 0x040002E5 RID: 741
			Transparent,
			// Token: 0x040002E6 RID: 742
			Horiz,
			// Token: 0x040002E7 RID: 743
			Vert,
			// Token: 0x040002E8 RID: 744
			Diag,
			// Token: 0x040002E9 RID: 745
			MirrorH,
			// Token: 0x040002EA RID: 746
			MirrorV,
			// Token: 0x040002EB RID: 747
			MirrorD,
			// Token: 0x040002EC RID: 748
			ScrollV,
			// Token: 0x040002ED RID: 749
			ScrollH,
			// Token: 0x040002EE RID: 750
			Circle,
			// Token: 0x040002EF RID: 751
			Diamond,
			// Token: 0x040002F0 RID: 752
			Blinds,
			// Token: 0x040002F1 RID: 753
			Arrows,
			// Token: 0x040002F2 RID: 754
			SlideH,
			// Token: 0x040002F3 RID: 755
			SlideV,
			// Token: 0x040002F4 RID: 756
			Zoom,
			// Token: 0x040002F5 RID: 757
			RectV,
			// Token: 0x040002F6 RID: 758
			Random
		}

		// Token: 0x02000024 RID: 36
		public enum PlaylistLoopMode
		{
			// Token: 0x040002F8 RID: 760
			None,
			// Token: 0x040002F9 RID: 761
			Loop
		}

		// Token: 0x02000025 RID: 37
		public enum StartMode
		{
			// Token: 0x040002FB RID: 763
			Immediate,
			// Token: 0x040002FC RID: 764
			Manual
		}

		// Token: 0x02000026 RID: 38
		public enum ProgressMode
		{
			// Token: 0x040002FE RID: 766
			OnFinish,
			// Token: 0x040002FF RID: 767
			BeforeFinish,
			// Token: 0x04000300 RID: 768
			Manual
		}

		// Token: 0x02000027 RID: 39
		[Serializable]
		public class Easing : global::Il2CppSystem.Object
		{
			// Token: 0x060003D7 RID: 983 RVA: 0x0001363C File Offset: 0x0001183C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1057211, RefRangeEnd = 1057213, XrefRangeStart = 1057189, XrefRangeEnd = 1057211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Func<float, float> GetFunction(PlaylistMediaPlayer.Easing.Preset preset)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref preset;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_GetFunction_Public_Static_Func_2_Single_Single_Preset_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr3) : null;
				}
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x00013698 File Offset: 0x00011898
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057213, XrefRangeEnd = 1057214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float PowerEaseIn(float t, float power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseIn_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003D9 RID: 985 RVA: 0x00013700 File Offset: 0x00011900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057214, XrefRangeEnd = 1057215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float PowerEaseOut(float t, float power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseOut_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DA RID: 986 RVA: 0x00013768 File Offset: 0x00011968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057215, XrefRangeEnd = 1057216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float PowerEaseInOut(float t, float power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseInOut_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060003DB RID: 987 RVA: 0x000137D0 File Offset: 0x000119D0
			[CallerCount(0)]
			public unsafe static float Step(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_Step_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003DC RID: 988 RVA: 0x00013824 File Offset: 0x00011A24
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float Linear(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003DD RID: 989 RVA: 0x00013878 File Offset: 0x00011A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057216, XrefRangeEnd = 1057217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InQuad(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003DE RID: 990 RVA: 0x000138CC File Offset: 0x00011ACC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057217, XrefRangeEnd = 1057218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float OutQuad(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003DF RID: 991 RVA: 0x00013920 File Offset: 0x00011B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057218, XrefRangeEnd = 1057219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InOutQuad(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x00013974 File Offset: 0x00011B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057219, XrefRangeEnd = 1057220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InCubic(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x000139C8 File Offset: 0x00011BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057220, XrefRangeEnd = 1057221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float OutCubic(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E2 RID: 994 RVA: 0x00013A1C File Offset: 0x00011C1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057221, XrefRangeEnd = 1057222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InOutCubic(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E3 RID: 995 RVA: 0x00013A70 File Offset: 0x00011C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057222, XrefRangeEnd = 1057223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InQuart(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuart_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E4 RID: 996 RVA: 0x00013AC4 File Offset: 0x00011CC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057223, XrefRangeEnd = 1057224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float OutQuart(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuart_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x00013B18 File Offset: 0x00011D18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057224, XrefRangeEnd = 1057225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InOutQuart(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuart_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x00013B6C File Offset: 0x00011D6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057225, XrefRangeEnd = 1057226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InQuint(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuint_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E7 RID: 999 RVA: 0x00013BC0 File Offset: 0x00011DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057226, XrefRangeEnd = 1057227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float OutQuint(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuint_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E8 RID: 1000 RVA: 0x00013C14 File Offset: 0x00011E14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057227, XrefRangeEnd = 1057228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InOutQuint(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuint_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x00013C68 File Offset: 0x00011E68
			[CallerCount(0)]
			public unsafe static float InExpo(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InExpo_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x00013CBC File Offset: 0x00011EBC
			[CallerCount(0)]
			public unsafe static float OutExpo(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutExpo_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003EB RID: 1003 RVA: 0x00013D10 File Offset: 0x00011F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057228, XrefRangeEnd = 1057229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float InOutExpo(float t)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutExpo_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x00013D64 File Offset: 0x00011F64
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1057230, RefRangeEnd = 1057232, XrefRangeStart = 1057229, XrefRangeEnd = 1057230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Easing()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaylistMediaPlayer.Easing.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x00013DB0 File Offset: 0x00011FB0
			// Note: this type is marked as 'beforefieldinit'.
			static Easing()
			{
				Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlaylistMediaPlayer>.NativeClassPtr, "Easing");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr);
				PlaylistMediaPlayer.Easing.NativeFieldInfoPtr_preset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, "preset");
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_GetFunction_Public_Static_Func_2_Single_Single_Preset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663705);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseIn_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663706);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseOut_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663707);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_PowerEaseInOut_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663708);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_Step_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663709);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663710);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663711);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663712);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663713);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663714);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663715);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663716);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuart_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663717);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuart_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663718);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuart_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663719);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InQuint_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663720);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutQuint_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663721);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutQuint_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663722);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InExpo_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663723);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_OutExpo_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663724);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr_InOutExpo_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663725);
				PlaylistMediaPlayer.Easing.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaylistMediaPlayer.Easing>.NativeClassPtr, 100663726);
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public Easing(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x060003EF RID: 1007 RVA: 0x00013FA8 File Offset: 0x000121A8
			// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00013FD0 File Offset: 0x000121D0
			public unsafe PlaylistMediaPlayer.Easing.Preset preset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.Easing.NativeFieldInfoPtr_preset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaylistMediaPlayer.Easing.NativeFieldInfoPtr_preset)) = value;
				}
			}

			// Token: 0x04000301 RID: 769
			private static readonly IntPtr NativeFieldInfoPtr_preset;

			// Token: 0x04000302 RID: 770
			private static readonly IntPtr NativeMethodInfoPtr_GetFunction_Public_Static_Func_2_Single_Single_Preset_0;

			// Token: 0x04000303 RID: 771
			private static readonly IntPtr NativeMethodInfoPtr_PowerEaseIn_Public_Static_Single_Single_Single_0;

			// Token: 0x04000304 RID: 772
			private static readonly IntPtr NativeMethodInfoPtr_PowerEaseOut_Public_Static_Single_Single_Single_0;

			// Token: 0x04000305 RID: 773
			private static readonly IntPtr NativeMethodInfoPtr_PowerEaseInOut_Public_Static_Single_Single_Single_0;

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Static_Single_Single_0;

			// Token: 0x04000307 RID: 775
			private static readonly IntPtr NativeMethodInfoPtr_Linear_Public_Static_Single_Single_0;

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeMethodInfoPtr_InQuad_Public_Static_Single_Single_0;

			// Token: 0x04000309 RID: 777
			private static readonly IntPtr NativeMethodInfoPtr_OutQuad_Public_Static_Single_Single_0;

			// Token: 0x0400030A RID: 778
			private static readonly IntPtr NativeMethodInfoPtr_InOutQuad_Public_Static_Single_Single_0;

			// Token: 0x0400030B RID: 779
			private static readonly IntPtr NativeMethodInfoPtr_InCubic_Public_Static_Single_Single_0;

			// Token: 0x0400030C RID: 780
			private static readonly IntPtr NativeMethodInfoPtr_OutCubic_Public_Static_Single_Single_0;

			// Token: 0x0400030D RID: 781
			private static readonly IntPtr NativeMethodInfoPtr_InOutCubic_Public_Static_Single_Single_0;

			// Token: 0x0400030E RID: 782
			private static readonly IntPtr NativeMethodInfoPtr_InQuart_Public_Static_Single_Single_0;

			// Token: 0x0400030F RID: 783
			private static readonly IntPtr NativeMethodInfoPtr_OutQuart_Public_Static_Single_Single_0;

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeMethodInfoPtr_InOutQuart_Public_Static_Single_Single_0;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeMethodInfoPtr_InQuint_Public_Static_Single_Single_0;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeMethodInfoPtr_OutQuint_Public_Static_Single_Single_0;

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeMethodInfoPtr_InOutQuint_Public_Static_Single_Single_0;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeMethodInfoPtr_InExpo_Public_Static_Single_Single_0;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeMethodInfoPtr_OutExpo_Public_Static_Single_Single_0;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeMethodInfoPtr_InOutExpo_Public_Static_Single_Single_0;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000028 RID: 40
			public enum Preset
			{
				// Token: 0x04000319 RID: 793
				Step,
				// Token: 0x0400031A RID: 794
				Linear,
				// Token: 0x0400031B RID: 795
				InQuad,
				// Token: 0x0400031C RID: 796
				OutQuad,
				// Token: 0x0400031D RID: 797
				InOutQuad,
				// Token: 0x0400031E RID: 798
				InCubic,
				// Token: 0x0400031F RID: 799
				OutCubic,
				// Token: 0x04000320 RID: 800
				InOutCubic,
				// Token: 0x04000321 RID: 801
				InQuint,
				// Token: 0x04000322 RID: 802
				OutQuint,
				// Token: 0x04000323 RID: 803
				InOutQuint,
				// Token: 0x04000324 RID: 804
				InQuart,
				// Token: 0x04000325 RID: 805
				OutQuart,
				// Token: 0x04000326 RID: 806
				InOutQuart,
				// Token: 0x04000327 RID: 807
				InExpo,
				// Token: 0x04000328 RID: 808
				OutExpo,
				// Token: 0x04000329 RID: 809
				InOutExpo,
				// Token: 0x0400032A RID: 810
				Random,
				// Token: 0x0400032B RID: 811
				RandomNotStep
			}
		}
	}
}
