using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200002C RID: 44
	public class AudioOutputManager : Object
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x000159D8 File Offset: 0x00013BD8
		public unsafe static AudioOutputManager Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1057998, XrefRangeEnd = 1058013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.NativeMethodInfoPtr_get_Instance_Public_Static_get_AudioOutputManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioOutputManager>(intPtr3) : null;
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00015A20 File Offset: 0x00013C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058013, XrefRangeEnd = 1058022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioOutputManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00015A6C File Offset: 0x00013C6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058073, RefRangeEnd = 1058074, XrefRangeStart = 1058022, XrefRangeEnd = 1058073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RequestAudio(AudioOutput outputComponent, MediaPlayer mediaPlayer, Il2CppStructArray<float> audioData, int audioChannelCount, int channelMask, AudioOutput.AudioOutputMode audioOutputMode, bool supportPositionalAudio)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(outputComponent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mediaPlayer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioChannelCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioOutputMode;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportPositionalAudio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.NativeMethodInfoPtr_RequestAudio_Public_Void_AudioOutput_MediaPlayer_Il2CppStructArray_1_Single_Int32_Int32_AudioOutputMode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00015B44 File Offset: 0x00013D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058074, XrefRangeEnd = 1058075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ZeroAudio(Il2CppStructArray<float> audioData, int startPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.NativeMethodInfoPtr_ZeroAudio_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00015BB0 File Offset: 0x00013DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058075, XrefRangeEnd = 1058078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GrabAudio(MediaPlayer player, Il2CppStructArray<float> audioData, int channelCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.NativeMethodInfoPtr_GrabAudio_Private_Boolean_MediaPlayer_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00015C44 File Offset: 0x00013E44
		// Note: this type is marked as 'beforefieldinit'.
		static AudioOutputManager()
		{
			Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "AudioOutputManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr);
			AudioOutputManager.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, "_instance");
			AudioOutputManager.NativeFieldInfoPtr__instances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, "_instances");
			AudioOutputManager.NativeMethodInfoPtr_get_Instance_Public_Static_get_AudioOutputManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, 100663771);
			AudioOutputManager.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, 100663772);
			AudioOutputManager.NativeMethodInfoPtr_RequestAudio_Public_Void_AudioOutput_MediaPlayer_Il2CppStructArray_1_Single_Int32_Int32_AudioOutputMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, 100663773);
			AudioOutputManager.NativeMethodInfoPtr_ZeroAudio_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, 100663774);
			AudioOutputManager.NativeMethodInfoPtr_GrabAudio_Private_Boolean_MediaPlayer_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, 100663775);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public AudioOutputManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00015D00 File Offset: 0x00013F00
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00015D2B File Offset: 0x00013F2B
		public unsafe static AudioOutputManager _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AudioOutputManager.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioOutputManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioOutputManager.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00015D40 File Offset: 0x00013F40
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00015D74 File Offset: 0x00013F74
		public unsafe Dictionary<MediaPlayer, AudioOutputManager.PlayerInstance> _instances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.NativeFieldInfoPtr__instances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<MediaPlayer, AudioOutputManager.PlayerInstance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.NativeFieldInfoPtr__instances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr__instances;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_AudioOutputManager_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_RequestAudio_Public_Void_AudioOutput_MediaPlayer_Il2CppStructArray_1_Single_Int32_Int32_AudioOutputMode_Boolean_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_ZeroAudio_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_GrabAudio_Private_Boolean_MediaPlayer_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0200002D RID: 45
		public class PlayerInstance : Object
		{
			// Token: 0x06000457 RID: 1111 RVA: 0x00015D9C File Offset: 0x00013F9C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlayerInstance()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioOutputManager.PlayerInstance.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000458 RID: 1112 RVA: 0x00015DE8 File Offset: 0x00013FE8
			// Note: this type is marked as 'beforefieldinit'.
			static PlayerInstance()
			{
				Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioOutputManager>.NativeClassPtr, "PlayerInstance");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr);
				AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_outputs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr, "outputs");
				AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_pcmData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr, "pcmData");
				AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_isPcmDataReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr, "isPcmDataReady");
				AudioOutputManager.PlayerInstance.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioOutputManager.PlayerInstance>.NativeClassPtr, 100663776);
			}

			// Token: 0x06000459 RID: 1113 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public PlayerInstance(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x0600045A RID: 1114 RVA: 0x00015E64 File Offset: 0x00014064
			// (set) Token: 0x0600045B RID: 1115 RVA: 0x00015E98 File Offset: 0x00014098
			public unsafe HashSet<AudioOutput> outputs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_outputs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<AudioOutput>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_outputs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A3 RID: 419
			// (get) Token: 0x0600045C RID: 1116 RVA: 0x00015EC0 File Offset: 0x000140C0
			// (set) Token: 0x0600045D RID: 1117 RVA: 0x00015EF4 File Offset: 0x000140F4
			public unsafe Il2CppStructArray<float> pcmData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_pcmData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_pcmData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A4 RID: 420
			// (get) Token: 0x0600045E RID: 1118 RVA: 0x00015F1C File Offset: 0x0001411C
			// (set) Token: 0x0600045F RID: 1119 RVA: 0x00015F44 File Offset: 0x00014144
			public unsafe bool isPcmDataReady
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_isPcmDataReady);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioOutputManager.PlayerInstance.NativeFieldInfoPtr_isPcmDataReady)) = value;
				}
			}

			// Token: 0x04000373 RID: 883
			private static readonly IntPtr NativeFieldInfoPtr_outputs;

			// Token: 0x04000374 RID: 884
			private static readonly IntPtr NativeFieldInfoPtr_pcmData;

			// Token: 0x04000375 RID: 885
			private static readonly IntPtr NativeFieldInfoPtr_isPcmDataReady;

			// Token: 0x04000376 RID: 886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
