using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Video
{
	// Token: 0x02000023 RID: 35
	public sealed class VideoPlayer : Behaviour
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000282C File Offset: 0x00000A2C
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002878 File Offset: 0x00000A78
		public unsafe string url
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180690, XrefRangeEnd = 1180692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_url_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1180694, RefRangeEnd = 1180695, XrefRangeStart = 1180692, XrefRangeEnd = 1180694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_url_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000043F4 File Offset: 0x000025F4
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000028D4 File Offset: 0x00000AD4
		public unsafe VideoRenderMode renderMode
		{
			get
			{
				return VideoPlayer.get_renderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1180697, RefRangeEnd = 1180712, XrefRangeStart = 1180695, XrefRangeEnd = 1180697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_renderMode_Public_set_Void_VideoRenderMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002928 File Offset: 0x00000B28
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002980 File Offset: 0x00000B80
		public unsafe RenderTexture targetTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1180714, RefRangeEnd = 1180715, XrefRangeStart = 1180712, XrefRangeEnd = 1180714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1180717, RefRangeEnd = 1180727, XrefRangeStart = 1180715, XrefRangeEnd = 1180717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000044ED File Offset: 0x000026ED
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000029DC File Offset: 0x00000BDC
		public unsafe VideoAspectRatio aspectRatio
		{
			get
			{
				return VideoPlayer.get_aspectRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1180729, RefRangeEnd = 1180744, XrefRangeStart = 1180727, XrefRangeEnd = 1180729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_aspectRatio_Public_set_Void_VideoAspectRatio_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002A30 File Offset: 0x00000C30
		public unsafe Texture texture
		{
			[CallerCount(47)]
			[CachedScanResults(RefRangeStart = 1180746, RefRangeEnd = 1180793, XrefRangeStart = 1180744, XrefRangeEnd = 1180746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_texture_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002A88 File Offset: 0x00000C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180793, XrefRangeEnd = 1180795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Prepare()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_Prepare_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002ACC File Offset: 0x00000CCC
		public unsafe bool isPrepared
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1180797, RefRangeEnd = 1180808, XrefRangeStart = 1180795, XrefRangeEnd = 1180797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_isPrepared_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000454F File Offset: 0x0000274F
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002B1C File Offset: 0x00000D1C
		public unsafe bool waitForFirstFrame
		{
			get
			{
				return VideoPlayer.get_waitForFirstFrameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180808, XrefRangeEnd = 1180810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_waitForFirstFrame_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004561 File Offset: 0x00002761
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002B70 File Offset: 0x00000D70
		public unsafe bool playOnAwake
		{
			get
			{
				return VideoPlayer.get_playOnAwakeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1180812, RefRangeEnd = 1180814, XrefRangeStart = 1180810, XrefRangeEnd = 1180812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1180816, RefRangeEnd = 1180848, XrefRangeStart = 1180814, XrefRangeEnd = 1180816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002C08 File Offset: 0x00000E08
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1180850, RefRangeEnd = 1180877, XrefRangeStart = 1180848, XrefRangeEnd = 1180850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002C4C File Offset: 0x00000E4C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1180879, RefRangeEnd = 1180891, XrefRangeStart = 1180877, XrefRangeEnd = 1180879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002C90 File Offset: 0x00000E90
		public unsafe bool isPlaying
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1180893, RefRangeEnd = 1180900, XrefRangeStart = 1180891, XrefRangeEnd = 1180893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002CE0 File Offset: 0x00000EE0
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002D30 File Offset: 0x00000F30
		public unsafe double time
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1180902, RefRangeEnd = 1180913, XrefRangeStart = 1180900, XrefRangeEnd = 1180902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_time_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1180915, RefRangeEnd = 1180922, XrefRangeStart = 1180913, XrefRangeEnd = 1180915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002D84 File Offset: 0x00000F84
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004597 File Offset: 0x00002797
		public unsafe long frame
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1180924, RefRangeEnd = 1180928, XrefRangeStart = 1180922, XrefRangeEnd = 1180924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_frame_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				VideoPlayer.set_frameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1180930, RefRangeEnd = 1180937, XrefRangeStart = 1180928, XrefRangeEnd = 1180930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StepForward()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_StepForward_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000045E3 File Offset: 0x000027E3
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002E18 File Offset: 0x00001018
		public unsafe float playbackSpeed
		{
			get
			{
				return VideoPlayer.get_playbackSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1180939, RefRangeEnd = 1180956, XrefRangeStart = 1180937, XrefRangeEnd = 1180939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_playbackSpeed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002E6C File Offset: 0x0000106C
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000045F5 File Offset: 0x000027F5
		public unsafe bool isLooping
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1180958, RefRangeEnd = 1180959, XrefRangeStart = 1180956, XrefRangeEnd = 1180958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				VideoPlayer.set_isLoopingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000046A7 File Offset: 0x000028A7
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002EBC File Offset: 0x000010BC
		public unsafe bool skipOnDrop
		{
			get
			{
				return VideoPlayer.get_skipOnDropDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1180961, RefRangeEnd = 1180968, XrefRangeStart = 1180959, XrefRangeEnd = 1180961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_skipOnDrop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002F10 File Offset: 0x00001110
		public unsafe ulong frameCount
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1180970, RefRangeEnd = 1180985, XrefRangeStart = 1180968, XrefRangeEnd = 1180970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_frameCount_Public_get_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002F60 File Offset: 0x00001160
		public unsafe float frameRate
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1180987, RefRangeEnd = 1181003, XrefRangeStart = 1180985, XrefRangeEnd = 1180987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_frameRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002FB0 File Offset: 0x000011B0
		public unsafe double length
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1181005, RefRangeEnd = 1181022, XrefRangeStart = 1181003, XrefRangeEnd = 1181005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_length_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003000 File Offset: 0x00001200
		public unsafe uint width
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1181024, RefRangeEnd = 1181030, XrefRangeStart = 1181022, XrefRangeEnd = 1181024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_width_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003050 File Offset: 0x00001250
		public unsafe uint height
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1181032, RefRangeEnd = 1181038, XrefRangeStart = 1181030, XrefRangeEnd = 1181032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_height_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000030A0 File Offset: 0x000012A0
		public unsafe ushort audioTrackCount
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1181040, RefRangeEnd = 1181046, XrefRangeStart = 1181038, XrefRangeEnd = 1181040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_audioTrackCount_Public_get_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000030F0 File Offset: 0x000012F0
		public unsafe static ushort controlledAudioTrackMaxCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181046, XrefRangeEnd = 1181048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_get_controlledAudioTrackMaxCount_Public_Static_get_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000CC RID: 204 RVA: 0x0000473C File Offset: 0x0000293C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00003134 File Offset: 0x00001334
		public unsafe ushort controlledAudioTrackCount
		{
			get
			{
				return this.GetControlledAudioTrackCount();
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181048, XrefRangeEnd = 1181063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_controlledAudioTrackCount_Public_set_Void_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003188 File Offset: 0x00001388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181063, XrefRangeEnd = 1181065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetControlledAudioTrackCount(ushort value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_SetControlledAudioTrackCount_Private_Void_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000031DC File Offset: 0x000013DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1181067, RefRangeEnd = 1181071, XrefRangeStart = 1181065, XrefRangeEnd = 1181067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableAudioTrack(ushort trackIndex, bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_EnableAudioTrack_Public_Void_UInt16_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000477C File Offset: 0x0000297C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00003244 File Offset: 0x00001444
		public unsafe VideoAudioOutputMode audioOutputMode
		{
			get
			{
				return VideoPlayer.get_audioOutputModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1181073, RefRangeEnd = 1181084, XrefRangeStart = 1181071, XrefRangeEnd = 1181073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_audioOutputMode_Public_set_Void_VideoAudioOutputMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003298 File Offset: 0x00001498
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1181086, RefRangeEnd = 1181088, XrefRangeStart = 1181084, XrefRangeEnd = 1181086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTargetAudioSource(ushort trackIndex, AudioSource source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_SetTargetAudioSource_Public_Void_UInt16_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003304 File Offset: 0x00001504
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1181092, RefRangeEnd = 1181096, XrefRangeStart = 1181088, XrefRangeEnd = 1181092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_started(VideoPlayer.EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_add_started_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003360 File Offset: 0x00001560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181096, XrefRangeEnd = 1181100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_started(VideoPlayer.EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_remove_started_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000033BC File Offset: 0x000015BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1181104, RefRangeEnd = 1181105, XrefRangeStart = 1181100, XrefRangeEnd = 1181104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_errorReceived(VideoPlayer.ErrorEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_add_errorReceived_Public_add_Void_ErrorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003418 File Offset: 0x00001618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181105, XrefRangeEnd = 1181109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_errorReceived(VideoPlayer.ErrorEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_remove_errorReceived_Public_rem_Void_ErrorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003474 File Offset: 0x00001674
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1181113, RefRangeEnd = 1181118, XrefRangeStart = 1181109, XrefRangeEnd = 1181113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_seekCompleted(VideoPlayer.EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_add_seekCompleted_Public_add_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000034D0 File Offset: 0x000016D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1181122, RefRangeEnd = 1181123, XrefRangeStart = 1181118, XrefRangeEnd = 1181122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_seekCompleted(VideoPlayer.EventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_remove_seekCompleted_Public_rem_Void_EventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00004839 File Offset: 0x00002A39
		// (set) Token: 0x06000087 RID: 135 RVA: 0x0000352C File Offset: 0x0000172C
		public unsafe bool sendFrameReadyEvents
		{
			get
			{
				return VideoPlayer.get_sendFrameReadyEventsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(25)]
			[CachedScanResults(RefRangeStart = 1181125, RefRangeEnd = 1181150, XrefRangeStart = 1181123, XrefRangeEnd = 1181125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_set_sendFrameReadyEvents_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003580 File Offset: 0x00001780
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1181154, RefRangeEnd = 1181159, XrefRangeStart = 1181150, XrefRangeEnd = 1181154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_frameReady(VideoPlayer.FrameReadyEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_add_frameReady_Public_add_Void_FrameReadyEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000035DC File Offset: 0x000017DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181159, XrefRangeEnd = 1181163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_frameReady(VideoPlayer.FrameReadyEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_remove_frameReady_Public_rem_Void_FrameReadyEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003638 File Offset: 0x00001838
		[CallerCount(0)]
		public unsafe static void InvokePrepareCompletedCallback_Internal(VideoPlayer source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokePrepareCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003684 File Offset: 0x00001884
		[CallerCount(0)]
		public unsafe static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeFrameReadyCallback_Internal_Private_Static_Void_VideoPlayer_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000036E4 File Offset: 0x000018E4
		[CallerCount(0)]
		public unsafe static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeLoopPointReachedCallback_Internal_Private_Static_Void_VideoPlayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003730 File Offset: 0x00001930
		[CallerCount(0)]
		public unsafe static void InvokeStartedCallback_Internal(VideoPlayer source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeStartedCallback_Internal_Private_Static_Void_VideoPlayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000377C File Offset: 0x0000197C
		[CallerCount(0)]
		public unsafe static void InvokeFrameDroppedCallback_Internal(VideoPlayer source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeFrameDroppedCallback_Internal_Private_Static_Void_VideoPlayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000037C8 File Offset: 0x000019C8
		[CallerCount(0)]
		public unsafe static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(errorStr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeErrorReceivedCallback_Internal_Private_Static_Void_VideoPlayer_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000382C File Offset: 0x00001A2C
		[CallerCount(0)]
		public unsafe static void InvokeSeekCompletedCallback_Internal(VideoPlayer source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeSeekCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003878 File Offset: 0x00001A78
		[CallerCount(0)]
		public unsafe static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.NativeMethodInfoPtr_InvokeClockResyncOccurredCallback_Internal_Private_Static_Void_VideoPlayer_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000038D8 File Offset: 0x00001AD8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoPlayer()
		{
			Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VideoModule.dll", "UnityEngine.Video", "VideoPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr);
			VideoPlayer.NativeFieldInfoPtr_prepareCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "prepareCompleted");
			VideoPlayer.NativeFieldInfoPtr_loopPointReached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "loopPointReached");
			VideoPlayer.NativeFieldInfoPtr_started = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "started");
			VideoPlayer.NativeFieldInfoPtr_frameDropped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "frameDropped");
			VideoPlayer.NativeFieldInfoPtr_errorReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "errorReceived");
			VideoPlayer.NativeFieldInfoPtr_seekCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "seekCompleted");
			VideoPlayer.NativeFieldInfoPtr_clockResyncOccurred = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "clockResyncOccurred");
			VideoPlayer.NativeFieldInfoPtr_frameReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "frameReady");
			VideoPlayer.NativeMethodInfoPtr_get_url_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663299);
			VideoPlayer.NativeMethodInfoPtr_set_url_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663300);
			VideoPlayer.NativeMethodInfoPtr_set_renderMode_Public_set_Void_VideoRenderMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663301);
			VideoPlayer.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663302);
			VideoPlayer.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663303);
			VideoPlayer.NativeMethodInfoPtr_set_aspectRatio_Public_set_Void_VideoAspectRatio_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663304);
			VideoPlayer.NativeMethodInfoPtr_get_texture_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663305);
			VideoPlayer.NativeMethodInfoPtr_Prepare_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663306);
			VideoPlayer.NativeMethodInfoPtr_get_isPrepared_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663307);
			VideoPlayer.NativeMethodInfoPtr_set_waitForFirstFrame_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663308);
			VideoPlayer.NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663309);
			VideoPlayer.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663310);
			VideoPlayer.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663311);
			VideoPlayer.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663312);
			VideoPlayer.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663313);
			VideoPlayer.NativeMethodInfoPtr_get_time_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663314);
			VideoPlayer.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663315);
			VideoPlayer.NativeMethodInfoPtr_get_frame_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663316);
			VideoPlayer.NativeMethodInfoPtr_StepForward_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663317);
			VideoPlayer.NativeMethodInfoPtr_set_playbackSpeed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663318);
			VideoPlayer.NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663319);
			VideoPlayer.NativeMethodInfoPtr_set_skipOnDrop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663320);
			VideoPlayer.NativeMethodInfoPtr_get_frameCount_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663321);
			VideoPlayer.NativeMethodInfoPtr_get_frameRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663322);
			VideoPlayer.NativeMethodInfoPtr_get_length_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663323);
			VideoPlayer.NativeMethodInfoPtr_get_width_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663324);
			VideoPlayer.NativeMethodInfoPtr_get_height_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663325);
			VideoPlayer.NativeMethodInfoPtr_get_audioTrackCount_Public_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663326);
			VideoPlayer.NativeMethodInfoPtr_get_controlledAudioTrackMaxCount_Public_Static_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663327);
			VideoPlayer.NativeMethodInfoPtr_set_controlledAudioTrackCount_Public_set_Void_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663328);
			VideoPlayer.NativeMethodInfoPtr_SetControlledAudioTrackCount_Private_Void_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663329);
			VideoPlayer.NativeMethodInfoPtr_EnableAudioTrack_Public_Void_UInt16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663330);
			VideoPlayer.NativeMethodInfoPtr_set_audioOutputMode_Public_set_Void_VideoAudioOutputMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663331);
			VideoPlayer.NativeMethodInfoPtr_SetTargetAudioSource_Public_Void_UInt16_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663332);
			VideoPlayer.NativeMethodInfoPtr_add_started_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663333);
			VideoPlayer.NativeMethodInfoPtr_remove_started_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663334);
			VideoPlayer.NativeMethodInfoPtr_add_errorReceived_Public_add_Void_ErrorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663335);
			VideoPlayer.NativeMethodInfoPtr_remove_errorReceived_Public_rem_Void_ErrorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663336);
			VideoPlayer.NativeMethodInfoPtr_add_seekCompleted_Public_add_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663337);
			VideoPlayer.NativeMethodInfoPtr_remove_seekCompleted_Public_rem_Void_EventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663338);
			VideoPlayer.NativeMethodInfoPtr_set_sendFrameReadyEvents_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663339);
			VideoPlayer.NativeMethodInfoPtr_add_frameReady_Public_add_Void_FrameReadyEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663340);
			VideoPlayer.NativeMethodInfoPtr_remove_frameReady_Public_rem_Void_FrameReadyEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663341);
			VideoPlayer.NativeMethodInfoPtr_InvokePrepareCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663342);
			VideoPlayer.NativeMethodInfoPtr_InvokeFrameReadyCallback_Internal_Private_Static_Void_VideoPlayer_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663343);
			VideoPlayer.NativeMethodInfoPtr_InvokeLoopPointReachedCallback_Internal_Private_Static_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663344);
			VideoPlayer.NativeMethodInfoPtr_InvokeStartedCallback_Internal_Private_Static_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663345);
			VideoPlayer.NativeMethodInfoPtr_InvokeFrameDroppedCallback_Internal_Private_Static_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663346);
			VideoPlayer.NativeMethodInfoPtr_InvokeErrorReceivedCallback_Internal_Private_Static_Void_VideoPlayer_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663347);
			VideoPlayer.NativeMethodInfoPtr_InvokeSeekCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663348);
			VideoPlayer.NativeMethodInfoPtr_InvokeClockResyncOccurredCallback_Internal_Private_Static_Void_VideoPlayer_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, 100663349);
			VideoPlayer.get_sourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_sourceDelegate>("UnityEngine.Video.VideoPlayer::get_source");
			VideoPlayer.set_sourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_sourceDelegate>("UnityEngine.Video.VideoPlayer::set_source");
			VideoPlayer.get_clipDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_clipDelegate>("UnityEngine.Video.VideoPlayer::get_clip");
			VideoPlayer.set_clipDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_clipDelegate>("UnityEngine.Video.VideoPlayer::set_clip");
			VideoPlayer.get_renderModeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_renderModeDelegate>("UnityEngine.Video.VideoPlayer::get_renderMode");
			VideoPlayer.get_targetCameraDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_targetCameraDelegate>("UnityEngine.Video.VideoPlayer::get_targetCamera");
			VideoPlayer.set_targetCameraDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_targetCameraDelegate>("UnityEngine.Video.VideoPlayer::set_targetCamera");
			VideoPlayer.get_targetMaterialRendererDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_targetMaterialRendererDelegate>("UnityEngine.Video.VideoPlayer::get_targetMaterialRenderer");
			VideoPlayer.set_targetMaterialRendererDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_targetMaterialRendererDelegate>("UnityEngine.Video.VideoPlayer::set_targetMaterialRenderer");
			VideoPlayer.get_targetMaterialPropertyDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_targetMaterialPropertyDelegate>("UnityEngine.Video.VideoPlayer::get_targetMaterialProperty");
			VideoPlayer.set_targetMaterialPropertyDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_targetMaterialPropertyDelegate>("UnityEngine.Video.VideoPlayer::set_targetMaterialProperty");
			VideoPlayer.get_aspectRatioDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_aspectRatioDelegate>("UnityEngine.Video.VideoPlayer::get_aspectRatio");
			VideoPlayer.get_targetCameraAlphaDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_targetCameraAlphaDelegate>("UnityEngine.Video.VideoPlayer::get_targetCameraAlpha");
			VideoPlayer.set_targetCameraAlphaDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_targetCameraAlphaDelegate>("UnityEngine.Video.VideoPlayer::set_targetCameraAlpha");
			VideoPlayer.get_targetCamera3DLayoutDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_targetCamera3DLayoutDelegate>("UnityEngine.Video.VideoPlayer::get_targetCamera3DLayout");
			VideoPlayer.set_targetCamera3DLayoutDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_targetCamera3DLayoutDelegate>("UnityEngine.Video.VideoPlayer::set_targetCamera3DLayout");
			VideoPlayer.get_waitForFirstFrameDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_waitForFirstFrameDelegate>("UnityEngine.Video.VideoPlayer::get_waitForFirstFrame");
			VideoPlayer.get_playOnAwakeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_playOnAwakeDelegate>("UnityEngine.Video.VideoPlayer::get_playOnAwake");
			VideoPlayer.get_isPausedDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_isPausedDelegate>("UnityEngine.Video.VideoPlayer::get_isPaused");
			VideoPlayer.get_canSetTimeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canSetTimeDelegate>("UnityEngine.Video.VideoPlayer::get_canSetTime");
			VideoPlayer.set_frameDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_frameDelegate>("UnityEngine.Video.VideoPlayer::set_frame");
			VideoPlayer.get_clockTimeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_clockTimeDelegate>("UnityEngine.Video.VideoPlayer::get_clockTime");
			VideoPlayer.get_canStepDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canStepDelegate>("UnityEngine.Video.VideoPlayer::get_canStep");
			VideoPlayer.get_canSetPlaybackSpeedDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canSetPlaybackSpeedDelegate>("UnityEngine.Video.VideoPlayer::get_canSetPlaybackSpeed");
			VideoPlayer.get_playbackSpeedDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_playbackSpeedDelegate>("UnityEngine.Video.VideoPlayer::get_playbackSpeed");
			VideoPlayer.set_isLoopingDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_isLoopingDelegate>("UnityEngine.Video.VideoPlayer::set_isLooping");
			VideoPlayer.get_canSetTimeSourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canSetTimeSourceDelegate>("UnityEngine.Video.VideoPlayer::get_canSetTimeSource");
			VideoPlayer.get_timeSourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_timeSourceDelegate>("UnityEngine.Video.VideoPlayer::get_timeSource");
			VideoPlayer.set_timeSourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_timeSourceDelegate>("UnityEngine.Video.VideoPlayer::set_timeSource");
			VideoPlayer.get_timeReferenceDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_timeReferenceDelegate>("UnityEngine.Video.VideoPlayer::get_timeReference");
			VideoPlayer.set_timeReferenceDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_timeReferenceDelegate>("UnityEngine.Video.VideoPlayer::set_timeReference");
			VideoPlayer.get_externalReferenceTimeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_externalReferenceTimeDelegate>("UnityEngine.Video.VideoPlayer::get_externalReferenceTime");
			VideoPlayer.set_externalReferenceTimeDelegateField = IL2CPP.ResolveICall<VideoPlayer.set_externalReferenceTimeDelegate>("UnityEngine.Video.VideoPlayer::set_externalReferenceTime");
			VideoPlayer.get_canSetSkipOnDropDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canSetSkipOnDropDelegate>("UnityEngine.Video.VideoPlayer::get_canSetSkipOnDrop");
			VideoPlayer.get_skipOnDropDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_skipOnDropDelegate>("UnityEngine.Video.VideoPlayer::get_skipOnDrop");
			VideoPlayer.get_pixelAspectRatioNumeratorDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_pixelAspectRatioNumeratorDelegate>("UnityEngine.Video.VideoPlayer::get_pixelAspectRatioNumerator");
			VideoPlayer.get_pixelAspectRatioDenominatorDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_pixelAspectRatioDenominatorDelegate>("UnityEngine.Video.VideoPlayer::get_pixelAspectRatioDenominator");
			VideoPlayer.GetAudioLanguageCodeDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetAudioLanguageCodeDelegate>("UnityEngine.Video.VideoPlayer::GetAudioLanguageCode");
			VideoPlayer.GetAudioChannelCountDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetAudioChannelCountDelegate>("UnityEngine.Video.VideoPlayer::GetAudioChannelCount");
			VideoPlayer.GetAudioSampleRateDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetAudioSampleRateDelegate>("UnityEngine.Video.VideoPlayer::GetAudioSampleRate");
			VideoPlayer.GetControlledAudioTrackCountDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetControlledAudioTrackCountDelegate>("UnityEngine.Video.VideoPlayer::GetControlledAudioTrackCount");
			VideoPlayer.IsAudioTrackEnabledDelegateField = IL2CPP.ResolveICall<VideoPlayer.IsAudioTrackEnabledDelegate>("UnityEngine.Video.VideoPlayer::IsAudioTrackEnabled");
			VideoPlayer.get_audioOutputModeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_audioOutputModeDelegate>("UnityEngine.Video.VideoPlayer::get_audioOutputMode");
			VideoPlayer.get_canSetDirectAudioVolumeDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_canSetDirectAudioVolumeDelegate>("UnityEngine.Video.VideoPlayer::get_canSetDirectAudioVolume");
			VideoPlayer.GetDirectAudioVolumeDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetDirectAudioVolumeDelegate>("UnityEngine.Video.VideoPlayer::GetDirectAudioVolume");
			VideoPlayer.SetDirectAudioVolumeDelegateField = IL2CPP.ResolveICall<VideoPlayer.SetDirectAudioVolumeDelegate>("UnityEngine.Video.VideoPlayer::SetDirectAudioVolume");
			VideoPlayer.GetDirectAudioMuteDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetDirectAudioMuteDelegate>("UnityEngine.Video.VideoPlayer::GetDirectAudioMute");
			VideoPlayer.SetDirectAudioMuteDelegateField = IL2CPP.ResolveICall<VideoPlayer.SetDirectAudioMuteDelegate>("UnityEngine.Video.VideoPlayer::SetDirectAudioMute");
			VideoPlayer.GetTargetAudioSourceDelegateField = IL2CPP.ResolveICall<VideoPlayer.GetTargetAudioSourceDelegate>("UnityEngine.Video.VideoPlayer::GetTargetAudioSource");
			VideoPlayer.get_sendFrameReadyEventsDelegateField = IL2CPP.ResolveICall<VideoPlayer.get_sendFrameReadyEventsDelegate>("UnityEngine.Video.VideoPlayer::get_sendFrameReadyEvents");
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004092 File Offset: 0x00002292
		public VideoPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000409C File Offset: 0x0000229C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000040D0 File Offset: 0x000022D0
		public unsafe VideoPlayer.EventHandler prepareCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_prepareCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_prepareCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000040F8 File Offset: 0x000022F8
		// (set) Token: 0x06000097 RID: 151 RVA: 0x0000412C File Offset: 0x0000232C
		public unsafe VideoPlayer.EventHandler loopPointReached
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_loopPointReached);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_loopPointReached), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004154 File Offset: 0x00002354
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00004188 File Offset: 0x00002388
		public unsafe VideoPlayer.EventHandler started
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_started);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_started), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000041B0 File Offset: 0x000023B0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000041E4 File Offset: 0x000023E4
		public unsafe VideoPlayer.EventHandler frameDropped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_frameDropped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_frameDropped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600009C RID: 156 RVA: 0x0000420C File Offset: 0x0000240C
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00004240 File Offset: 0x00002440
		public unsafe VideoPlayer.ErrorEventHandler errorReceived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_errorReceived);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.ErrorEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_errorReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004268 File Offset: 0x00002468
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000429C File Offset: 0x0000249C
		public unsafe VideoPlayer.EventHandler seekCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_seekCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.EventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_seekCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000042C4 File Offset: 0x000024C4
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000042F8 File Offset: 0x000024F8
		public unsafe VideoPlayer.TimeEventHandler clockResyncOccurred
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_clockResyncOccurred);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.TimeEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_clockResyncOccurred), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00004320 File Offset: 0x00002520
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00004354 File Offset: 0x00002554
		public unsafe VideoPlayer.FrameReadyEventHandler frameReady
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_frameReady);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer.FrameReadyEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayer.NativeFieldInfoPtr_frameReady), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004379 File Offset: 0x00002579
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000438B File Offset: 0x0000258B
		public VideoSource source
		{
			get
			{
				return VideoPlayer.get_sourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_sourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000043A4 File Offset: 0x000025A4
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000043D9 File Offset: 0x000025D9
		public VideoClip clip
		{
			get
			{
				IntPtr intPtr = VideoPlayer.get_clipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoClip>(intPtr2) : null;
			}
			set
			{
				VideoPlayer.set_clipDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004408 File Offset: 0x00002608
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000443D File Offset: 0x0000263D
		public Camera targetCamera
		{
			get
			{
				IntPtr intPtr = VideoPlayer.get_targetCameraDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				VideoPlayer.set_targetCameraDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00004458 File Offset: 0x00002658
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000448D File Offset: 0x0000268D
		public Renderer targetMaterialRenderer
		{
			get
			{
				IntPtr intPtr = VideoPlayer.get_targetMaterialRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				VideoPlayer.set_targetMaterialRendererDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000044A8 File Offset: 0x000026A8
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000044D2 File Offset: 0x000026D2
		public string targetMaterialProperty
		{
			get
			{
				IntPtr intPtr = VideoPlayer.get_targetMaterialPropertyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				VideoPlayer.set_targetMaterialPropertyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000044FF File Offset: 0x000026FF
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004511 File Offset: 0x00002711
		public float targetCameraAlpha
		{
			get
			{
				return VideoPlayer.get_targetCameraAlphaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_targetCameraAlphaDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004527 File Offset: 0x00002727
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004539 File Offset: 0x00002739
		public Video3DLayout targetCamera3DLayout
		{
			get
			{
				return VideoPlayer.get_targetCamera3DLayoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_targetCamera3DLayoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004573 File Offset: 0x00002773
		public bool isPaused
		{
			get
			{
				return VideoPlayer.get_isPausedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004585 File Offset: 0x00002785
		public bool canSetTime
		{
			get
			{
				return VideoPlayer.get_canSetTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000045AD File Offset: 0x000027AD
		public double clockTime
		{
			get
			{
				return VideoPlayer.get_clockTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000045BF File Offset: 0x000027BF
		public bool canStep
		{
			get
			{
				return VideoPlayer.get_canStepDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000045D1 File Offset: 0x000027D1
		public bool canSetPlaybackSpeed
		{
			get
			{
				return VideoPlayer.get_canSetPlaybackSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000460B File Offset: 0x0000280B
		public bool canSetTimeSource
		{
			get
			{
				return VideoPlayer.get_canSetTimeSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000461D File Offset: 0x0000281D
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x0000462F File Offset: 0x0000282F
		public VideoTimeSource timeSource
		{
			get
			{
				return VideoPlayer.get_timeSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_timeSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004645 File Offset: 0x00002845
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00004657 File Offset: 0x00002857
		public VideoTimeReference timeReference
		{
			get
			{
				return VideoPlayer.get_timeReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_timeReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000466D File Offset: 0x0000286D
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000467F File Offset: 0x0000287F
		public double externalReferenceTime
		{
			get
			{
				return VideoPlayer.get_externalReferenceTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				VideoPlayer.set_externalReferenceTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004695 File Offset: 0x00002895
		public bool canSetSkipOnDrop
		{
			get
			{
				return VideoPlayer.get_canSetSkipOnDropDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000046B9 File Offset: 0x000028B9
		public uint pixelAspectRatioNumerator
		{
			get
			{
				return VideoPlayer.get_pixelAspectRatioNumeratorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000046CB File Offset: 0x000028CB
		public uint pixelAspectRatioDenominator
		{
			get
			{
				return VideoPlayer.get_pixelAspectRatioDenominatorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000046E0 File Offset: 0x000028E0
		public string GetAudioLanguageCode(ushort trackIndex)
		{
			IntPtr intPtr = VideoPlayer.GetAudioLanguageCodeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000470E File Offset: 0x0000290E
		public ushort GetAudioChannelCount(ushort trackIndex)
		{
			return VideoPlayer.GetAudioChannelCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004724 File Offset: 0x00002924
		public uint GetAudioSampleRate(ushort trackIndex)
		{
			return VideoPlayer.GetAudioSampleRateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004754 File Offset: 0x00002954
		public ushort GetControlledAudioTrackCount()
		{
			return VideoPlayer.GetControlledAudioTrackCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004766 File Offset: 0x00002966
		public bool IsAudioTrackEnabled(ushort trackIndex)
		{
			return VideoPlayer.IsAudioTrackEnabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x0000478E File Offset: 0x0000298E
		public bool canSetDirectAudioVolume
		{
			get
			{
				return VideoPlayer.get_canSetDirectAudioVolumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000047A0 File Offset: 0x000029A0
		public float GetDirectAudioVolume(ushort trackIndex)
		{
			return VideoPlayer.GetDirectAudioVolumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000047B6 File Offset: 0x000029B6
		public void SetDirectAudioVolume(ushort trackIndex, float volume)
		{
			VideoPlayer.SetDirectAudioVolumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex, volume);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000047D0 File Offset: 0x000029D0
		public bool GetDirectAudioMute(ushort trackIndex)
		{
			return VideoPlayer.GetDirectAudioMuteDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000047E6 File Offset: 0x000029E6
		public void SetDirectAudioMute(ushort trackIndex, bool mute)
		{
			VideoPlayer.SetDirectAudioMuteDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex, mute);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004800 File Offset: 0x00002A00
		public AudioSource GetTargetAudioSource(ushort trackIndex)
		{
			IntPtr intPtr = VideoPlayer.GetTargetAudioSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), trackIndex);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000220B File Offset: 0x0000040B
		public void add_prepareCompleted(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000220B File Offset: 0x0000040B
		public void remove_prepareCompleted(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000220B File Offset: 0x0000040B
		public void add_loopPointReached(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000220B File Offset: 0x0000040B
		public void remove_loopPointReached(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000220B File Offset: 0x0000040B
		public void add_frameDropped(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000220B File Offset: 0x0000040B
		public void remove_frameDropped(VideoPlayer.EventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000220B File Offset: 0x0000040B
		public void add_clockResyncOccurred(VideoPlayer.TimeEventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000220B File Offset: 0x0000040B
		public void remove_clockResyncOccurred(VideoPlayer.TimeEventHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_prepareCompleted;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_loopPointReached;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_started;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_frameDropped;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_errorReceived;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_seekCompleted;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_clockResyncOccurred;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr_frameReady;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_get_url_Public_get_String_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_set_url_Public_set_Void_String_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_set_renderMode_Public_set_Void_VideoRenderMode_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_set_aspectRatio_Public_set_Void_VideoAspectRatio_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_get_texture_Public_get_Texture_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_Prepare_Public_Void_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_get_isPrepared_Public_get_Boolean_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_set_waitForFirstFrame_Public_set_Void_Boolean_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Double_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_set_Void_Double_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_get_frame_Public_get_Int64_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_StepForward_Public_Void_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_set_playbackSpeed_Public_set_Void_Single_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_set_skipOnDrop_Public_set_Void_Boolean_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_frameCount_Public_get_UInt64_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_frameRate_Public_get_Single_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_get_Double_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_UInt32_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_UInt32_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_get_audioTrackCount_Public_get_UInt16_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_get_controlledAudioTrackMaxCount_Public_Static_get_UInt16_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_set_controlledAudioTrackCount_Public_set_Void_UInt16_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_SetControlledAudioTrackCount_Private_Void_UInt16_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_EnableAudioTrack_Public_Void_UInt16_Boolean_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_set_audioOutputMode_Public_set_Void_VideoAudioOutputMode_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_SetTargetAudioSource_Public_Void_UInt16_AudioSource_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_add_started_Public_add_Void_EventHandler_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_remove_started_Public_rem_Void_EventHandler_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_add_errorReceived_Public_add_Void_ErrorEventHandler_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_remove_errorReceived_Public_rem_Void_ErrorEventHandler_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_add_seekCompleted_Public_add_Void_EventHandler_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_remove_seekCompleted_Public_rem_Void_EventHandler_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_set_sendFrameReadyEvents_Public_set_Void_Boolean_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_add_frameReady_Public_add_Void_FrameReadyEventHandler_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_remove_frameReady_Public_rem_Void_FrameReadyEventHandler_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_InvokePrepareCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_InvokeFrameReadyCallback_Internal_Private_Static_Void_VideoPlayer_Int64_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_InvokeLoopPointReachedCallback_Internal_Private_Static_Void_VideoPlayer_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_InvokeStartedCallback_Internal_Private_Static_Void_VideoPlayer_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_InvokeFrameDroppedCallback_Internal_Private_Static_Void_VideoPlayer_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_InvokeErrorReceivedCallback_Internal_Private_Static_Void_VideoPlayer_String_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_InvokeSeekCompletedCallback_Internal_Private_Static_Void_VideoPlayer_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_InvokeClockResyncOccurredCallback_Internal_Private_Static_Void_VideoPlayer_Double_0;

		// Token: 0x04000078 RID: 120
		private static readonly VideoPlayer.get_sourceDelegate get_sourceDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly VideoPlayer.set_sourceDelegate set_sourceDelegateField;

		// Token: 0x0400007A RID: 122
		private static readonly VideoPlayer.get_clipDelegate get_clipDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly VideoPlayer.set_clipDelegate set_clipDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly VideoPlayer.get_renderModeDelegate get_renderModeDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly VideoPlayer.get_targetCameraDelegate get_targetCameraDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly VideoPlayer.set_targetCameraDelegate set_targetCameraDelegateField;

		// Token: 0x0400007F RID: 127
		private static readonly VideoPlayer.get_targetMaterialRendererDelegate get_targetMaterialRendererDelegateField;

		// Token: 0x04000080 RID: 128
		private static readonly VideoPlayer.set_targetMaterialRendererDelegate set_targetMaterialRendererDelegateField;

		// Token: 0x04000081 RID: 129
		private static readonly VideoPlayer.get_targetMaterialPropertyDelegate get_targetMaterialPropertyDelegateField;

		// Token: 0x04000082 RID: 130
		private static readonly VideoPlayer.set_targetMaterialPropertyDelegate set_targetMaterialPropertyDelegateField;

		// Token: 0x04000083 RID: 131
		private static readonly VideoPlayer.get_aspectRatioDelegate get_aspectRatioDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly VideoPlayer.get_targetCameraAlphaDelegate get_targetCameraAlphaDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly VideoPlayer.set_targetCameraAlphaDelegate set_targetCameraAlphaDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly VideoPlayer.get_targetCamera3DLayoutDelegate get_targetCamera3DLayoutDelegateField;

		// Token: 0x04000087 RID: 135
		private static readonly VideoPlayer.set_targetCamera3DLayoutDelegate set_targetCamera3DLayoutDelegateField;

		// Token: 0x04000088 RID: 136
		private static readonly VideoPlayer.get_waitForFirstFrameDelegate get_waitForFirstFrameDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly VideoPlayer.get_playOnAwakeDelegate get_playOnAwakeDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly VideoPlayer.get_isPausedDelegate get_isPausedDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly VideoPlayer.get_canSetTimeDelegate get_canSetTimeDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly VideoPlayer.set_frameDelegate set_frameDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly VideoPlayer.get_clockTimeDelegate get_clockTimeDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly VideoPlayer.get_canStepDelegate get_canStepDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly VideoPlayer.get_canSetPlaybackSpeedDelegate get_canSetPlaybackSpeedDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly VideoPlayer.get_playbackSpeedDelegate get_playbackSpeedDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly VideoPlayer.set_isLoopingDelegate set_isLoopingDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly VideoPlayer.get_canSetTimeSourceDelegate get_canSetTimeSourceDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly VideoPlayer.get_timeSourceDelegate get_timeSourceDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly VideoPlayer.set_timeSourceDelegate set_timeSourceDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly VideoPlayer.get_timeReferenceDelegate get_timeReferenceDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly VideoPlayer.set_timeReferenceDelegate set_timeReferenceDelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly VideoPlayer.get_externalReferenceTimeDelegate get_externalReferenceTimeDelegateField;

		// Token: 0x04000098 RID: 152
		private static readonly VideoPlayer.set_externalReferenceTimeDelegate set_externalReferenceTimeDelegateField;

		// Token: 0x04000099 RID: 153
		private static readonly VideoPlayer.get_canSetSkipOnDropDelegate get_canSetSkipOnDropDelegateField;

		// Token: 0x0400009A RID: 154
		private static readonly VideoPlayer.get_skipOnDropDelegate get_skipOnDropDelegateField;

		// Token: 0x0400009B RID: 155
		private static readonly VideoPlayer.get_pixelAspectRatioNumeratorDelegate get_pixelAspectRatioNumeratorDelegateField;

		// Token: 0x0400009C RID: 156
		private static readonly VideoPlayer.get_pixelAspectRatioDenominatorDelegate get_pixelAspectRatioDenominatorDelegateField;

		// Token: 0x0400009D RID: 157
		private static readonly VideoPlayer.GetAudioLanguageCodeDelegate GetAudioLanguageCodeDelegateField;

		// Token: 0x0400009E RID: 158
		private static readonly VideoPlayer.GetAudioChannelCountDelegate GetAudioChannelCountDelegateField;

		// Token: 0x0400009F RID: 159
		private static readonly VideoPlayer.GetAudioSampleRateDelegate GetAudioSampleRateDelegateField;

		// Token: 0x040000A0 RID: 160
		private static readonly VideoPlayer.GetControlledAudioTrackCountDelegate GetControlledAudioTrackCountDelegateField;

		// Token: 0x040000A1 RID: 161
		private static readonly VideoPlayer.IsAudioTrackEnabledDelegate IsAudioTrackEnabledDelegateField;

		// Token: 0x040000A2 RID: 162
		private static readonly VideoPlayer.get_audioOutputModeDelegate get_audioOutputModeDelegateField;

		// Token: 0x040000A3 RID: 163
		private static readonly VideoPlayer.get_canSetDirectAudioVolumeDelegate get_canSetDirectAudioVolumeDelegateField;

		// Token: 0x040000A4 RID: 164
		private static readonly VideoPlayer.GetDirectAudioVolumeDelegate GetDirectAudioVolumeDelegateField;

		// Token: 0x040000A5 RID: 165
		private static readonly VideoPlayer.SetDirectAudioVolumeDelegate SetDirectAudioVolumeDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly VideoPlayer.GetDirectAudioMuteDelegate GetDirectAudioMuteDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly VideoPlayer.SetDirectAudioMuteDelegate SetDirectAudioMuteDelegateField;

		// Token: 0x040000A8 RID: 168
		private static readonly VideoPlayer.GetTargetAudioSourceDelegate GetTargetAudioSourceDelegateField;

		// Token: 0x040000A9 RID: 169
		private static readonly VideoPlayer.get_sendFrameReadyEventsDelegate get_sendFrameReadyEventsDelegateField;

		// Token: 0x02000024 RID: 36
		public sealed class EventHandler : MulticastDelegate
		{
			// Token: 0x060000DF RID: 223 RVA: 0x0000484C File Offset: 0x00002A4C
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayer.EventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.EventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x000048C4 File Offset: 0x00002AC4
			[CallerCount(0)]
			public unsafe void Invoke(VideoPlayer source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.EventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000E1 RID: 225 RVA: 0x0000491D File Offset: 0x00002B1D
			// Note: this type is marked as 'beforefieldinit'.
			static EventHandler()
			{
				Il2CppClassPointerStore<VideoPlayer.EventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "EventHandler");
				VideoPlayer.EventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.EventHandler>.NativeClassPtr, 100663350);
				VideoPlayer.EventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.EventHandler>.NativeClassPtr, 100663351);
			}

			// Token: 0x060000E2 RID: 226 RVA: 0x0000495B File Offset: 0x00002B5B
			public EventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000E3 RID: 227 RVA: 0x00004964 File Offset: 0x00002B64
			public static implicit operator VideoPlayer.EventHandler(Action<VideoPlayer> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoPlayer.EventHandler>(A_0);
			}

			// Token: 0x060000E4 RID: 228 RVA: 0x0000496C File Offset: 0x00002B6C
			public static VideoPlayer.EventHandler operator +(VideoPlayer.EventHandler A_0, VideoPlayer.EventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoPlayer.EventHandler>();
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x0000497A File Offset: 0x00002B7A
			public static VideoPlayer.EventHandler operator -(VideoPlayer.EventHandler A_0, VideoPlayer.EventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoPlayer.EventHandler>();
				}
				return delegate2;
			}

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_0;
		}

		// Token: 0x02000025 RID: 37
		public sealed class ErrorEventHandler : MulticastDelegate
		{
			// Token: 0x060000E6 RID: 230 RVA: 0x0000498C File Offset: 0x00002B8C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 540956, RefRangeEnd = 540965, XrefRangeStart = 540956, XrefRangeEnd = 540965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ErrorEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayer.ErrorEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.ErrorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00004A04 File Offset: 0x00002C04
			[CallerCount(0)]
			public unsafe void Invoke(VideoPlayer source, string message)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.ErrorEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000E8 RID: 232 RVA: 0x00004A75 File Offset: 0x00002C75
			// Note: this type is marked as 'beforefieldinit'.
			static ErrorEventHandler()
			{
				Il2CppClassPointerStore<VideoPlayer.ErrorEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "ErrorEventHandler");
				VideoPlayer.ErrorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.ErrorEventHandler>.NativeClassPtr, 100663352);
				VideoPlayer.ErrorEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.ErrorEventHandler>.NativeClassPtr, 100663353);
			}

			// Token: 0x060000E9 RID: 233 RVA: 0x0000495B File Offset: 0x00002B5B
			public ErrorEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000EA RID: 234 RVA: 0x00004AB3 File Offset: 0x00002CB3
			public static implicit operator VideoPlayer.ErrorEventHandler(Action<VideoPlayer, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoPlayer.ErrorEventHandler>(A_0);
			}

			// Token: 0x060000EB RID: 235 RVA: 0x00004ABB File Offset: 0x00002CBB
			public static VideoPlayer.ErrorEventHandler operator +(VideoPlayer.ErrorEventHandler A_0, VideoPlayer.ErrorEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoPlayer.ErrorEventHandler>();
			}

			// Token: 0x060000EC RID: 236 RVA: 0x00004AC9 File Offset: 0x00002CC9
			public static VideoPlayer.ErrorEventHandler operator -(VideoPlayer.ErrorEventHandler A_0, VideoPlayer.ErrorEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoPlayer.ErrorEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_String_0;
		}

		// Token: 0x02000026 RID: 38
		public sealed class FrameReadyEventHandler : MulticastDelegate
		{
			// Token: 0x060000ED RID: 237 RVA: 0x00004ADC File Offset: 0x00002CDC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1180678, RefRangeEnd = 1180683, XrefRangeStart = 1180671, XrefRangeEnd = 1180678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FrameReadyEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayer.FrameReadyEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.FrameReadyEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00004B54 File Offset: 0x00002D54
			[CallerCount(0)]
			public unsafe void Invoke(VideoPlayer source, long frameIdx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.FrameReadyEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00004BC0 File Offset: 0x00002DC0
			// Note: this type is marked as 'beforefieldinit'.
			static FrameReadyEventHandler()
			{
				Il2CppClassPointerStore<VideoPlayer.FrameReadyEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "FrameReadyEventHandler");
				VideoPlayer.FrameReadyEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.FrameReadyEventHandler>.NativeClassPtr, 100663354);
				VideoPlayer.FrameReadyEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.FrameReadyEventHandler>.NativeClassPtr, 100663355);
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x0000495B File Offset: 0x00002B5B
			public FrameReadyEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000F1 RID: 241 RVA: 0x00004BFE File Offset: 0x00002DFE
			public static implicit operator VideoPlayer.FrameReadyEventHandler(Action<VideoPlayer, long> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoPlayer.FrameReadyEventHandler>(A_0);
			}

			// Token: 0x060000F2 RID: 242 RVA: 0x00004C06 File Offset: 0x00002E06
			public static VideoPlayer.FrameReadyEventHandler operator +(VideoPlayer.FrameReadyEventHandler A_0, VideoPlayer.FrameReadyEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoPlayer.FrameReadyEventHandler>();
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x00004C14 File Offset: 0x00002E14
			public static VideoPlayer.FrameReadyEventHandler operator -(VideoPlayer.FrameReadyEventHandler A_0, VideoPlayer.FrameReadyEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoPlayer.FrameReadyEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Int64_0;
		}

		// Token: 0x02000027 RID: 39
		public sealed class TimeEventHandler : MulticastDelegate
		{
			// Token: 0x060000F4 RID: 244 RVA: 0x00004C28 File Offset: 0x00002E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1180683, XrefRangeEnd = 1180690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayer.TimeEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.TimeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00004CA0 File Offset: 0x00002EA0
			[CallerCount(0)]
			public unsafe void Invoke(VideoPlayer source, double seconds)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayer.TimeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x00004D0C File Offset: 0x00002F0C
			// Note: this type is marked as 'beforefieldinit'.
			static TimeEventHandler()
			{
				Il2CppClassPointerStore<VideoPlayer.TimeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayer>.NativeClassPtr, "TimeEventHandler");
				VideoPlayer.TimeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.TimeEventHandler>.NativeClassPtr, 100663356);
				VideoPlayer.TimeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayer.TimeEventHandler>.NativeClassPtr, 100663357);
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x0000495B File Offset: 0x00002B5B
			public TimeEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000F8 RID: 248 RVA: 0x00004D4A File Offset: 0x00002F4A
			public static implicit operator VideoPlayer.TimeEventHandler(Action<VideoPlayer, double> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoPlayer.TimeEventHandler>(A_0);
			}

			// Token: 0x060000F9 RID: 249 RVA: 0x00004D52 File Offset: 0x00002F52
			public static VideoPlayer.TimeEventHandler operator +(VideoPlayer.TimeEventHandler A_0, VideoPlayer.TimeEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoPlayer.TimeEventHandler>();
			}

			// Token: 0x060000FA RID: 250 RVA: 0x00004D60 File Offset: 0x00002F60
			public static VideoPlayer.TimeEventHandler operator -(VideoPlayer.TimeEventHandler A_0, VideoPlayer.TimeEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoPlayer.TimeEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x040000B0 RID: 176
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040000B1 RID: 177
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoPlayer_Double_0;
		}

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate VideoSource get_sourceDelegate(IntPtr @this);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000FE RID: 254
		private delegate void set_sourceDelegate(IntPtr @this, VideoSource value);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate IntPtr get_clipDelegate(IntPtr @this);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000102 RID: 258
		private delegate void set_clipDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate VideoRenderMode get_renderModeDelegate(IntPtr @this);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate IntPtr get_targetCameraDelegate(IntPtr @this);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate void set_targetCameraDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate IntPtr get_targetMaterialRendererDelegate(IntPtr @this);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate void set_targetMaterialRendererDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate IntPtr get_targetMaterialPropertyDelegate(IntPtr @this);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate void set_targetMaterialPropertyDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate VideoAspectRatio get_aspectRatioDelegate(IntPtr @this);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate float get_targetCameraAlphaDelegate(IntPtr @this);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate void set_targetCameraAlphaDelegate(IntPtr @this, float value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate Video3DLayout get_targetCamera3DLayoutDelegate(IntPtr @this);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600011A RID: 282
		private delegate void set_targetCamera3DLayoutDelegate(IntPtr @this, Video3DLayout value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600011C RID: 284
		private delegate bool get_waitForFirstFrameDelegate(IntPtr @this);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate bool get_playOnAwakeDelegate(IntPtr @this);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000120 RID: 288
		private delegate bool get_isPausedDelegate(IntPtr @this);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000122 RID: 290
		private delegate bool get_canSetTimeDelegate(IntPtr @this);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000124 RID: 292
		private delegate void set_frameDelegate(IntPtr @this, long value);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000126 RID: 294
		private delegate double get_clockTimeDelegate(IntPtr @this);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000128 RID: 296
		private delegate bool get_canStepDelegate(IntPtr @this);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600012A RID: 298
		private delegate bool get_canSetPlaybackSpeedDelegate(IntPtr @this);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600012C RID: 300
		private delegate float get_playbackSpeedDelegate(IntPtr @this);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x0600012E RID: 302
		private delegate void set_isLoopingDelegate(IntPtr @this, bool value);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x06000130 RID: 304
		private delegate bool get_canSetTimeSourceDelegate(IntPtr @this);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x06000132 RID: 306
		private delegate VideoTimeSource get_timeSourceDelegate(IntPtr @this);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000134 RID: 308
		private delegate void set_timeSourceDelegate(IntPtr @this, VideoTimeSource value);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000136 RID: 310
		private delegate VideoTimeReference get_timeReferenceDelegate(IntPtr @this);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000138 RID: 312
		private delegate void set_timeReferenceDelegate(IntPtr @this, VideoTimeReference value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x0600013A RID: 314
		private delegate double get_externalReferenceTimeDelegate(IntPtr @this);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600013C RID: 316
		private delegate void set_externalReferenceTimeDelegate(IntPtr @this, double value);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600013E RID: 318
		private delegate bool get_canSetSkipOnDropDelegate(IntPtr @this);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000140 RID: 320
		private delegate bool get_skipOnDropDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000142 RID: 322
		private delegate uint get_pixelAspectRatioNumeratorDelegate(IntPtr @this);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000144 RID: 324
		private delegate uint get_pixelAspectRatioDenominatorDelegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000146 RID: 326
		private delegate IntPtr GetAudioLanguageCodeDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000148 RID: 328
		private delegate ushort GetAudioChannelCountDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600014A RID: 330
		private delegate uint GetAudioSampleRateDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600014C RID: 332
		private delegate ushort GetControlledAudioTrackCountDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x0600014E RID: 334
		private delegate bool IsAudioTrackEnabledDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000150 RID: 336
		private delegate VideoAudioOutputMode get_audioOutputModeDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000152 RID: 338
		private delegate bool get_canSetDirectAudioVolumeDelegate(IntPtr @this);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000154 RID: 340
		private delegate float GetDirectAudioVolumeDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000156 RID: 342
		private delegate void SetDirectAudioVolumeDelegate(IntPtr @this, ushort trackIndex, float volume);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate bool GetDirectAudioMuteDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate void SetDirectAudioMuteDelegate(IntPtr @this, ushort trackIndex, bool mute);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate IntPtr GetTargetAudioSourceDelegate(IntPtr @this, ushort trackIndex);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate bool get_sendFrameReadyEventsDelegate(IntPtr @this);
	}
}
