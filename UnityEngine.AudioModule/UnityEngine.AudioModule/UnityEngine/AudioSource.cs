using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Audio;

namespace UnityEngine
{
	// Token: 0x0200001E RID: 30
	public sealed class AudioSource : AudioBehaviour
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00003EC0 File Offset: 0x000020C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171189, RefRangeEnd = 1171190, XrefRangeStart = 1171187, XrefRangeEnd = 1171189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPitch(AudioSource source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_GetPitch_Private_Static_Single_AudioSource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003F18 File Offset: 0x00002118
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1171192, RefRangeEnd = 1171198, XrefRangeStart = 1171190, XrefRangeEnd = 1171192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPitch(AudioSource source, float pitch)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_SetPitch_Private_Static_Void_AudioSource_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003F78 File Offset: 0x00002178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171198, XrefRangeEnd = 1171200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PlayHelper(AudioSource source, ulong delay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_PlayHelper_Private_Static_Void_AudioSource_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003FD8 File Offset: 0x000021D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171200, XrefRangeEnd = 1171202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play(double delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_Play_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000402C File Offset: 0x0000222C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171202, XrefRangeEnd = 1171204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PlayOneShotHelper(AudioSource source, AudioClip clip, float volumeScale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clip);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volumeScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_PlayOneShotHelper_Private_Static_Void_AudioSource_AudioClip_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000040A4 File Offset: 0x000022A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171204, XrefRangeEnd = 1171206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop(bool stopOneShots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stopOneShots;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_Stop_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000040F8 File Offset: 0x000022F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171208, RefRangeEnd = 1171209, XrefRangeStart = 1171206, XrefRangeEnd = 1171208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSpectrumDataHelper(AudioSource source, [Out] Il2CppStructArray<float> samples, int channel, FFTWindow window)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref window;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_AudioSource_Il2CppStructArray_1_Single_Int32_FFTWindow_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*samples = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004198 File Offset: 0x00002398
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000041E8 File Offset: 0x000023E8
		public unsafe float volume
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1171211, RefRangeEnd = 1171220, XrefRangeStart = 1171209, XrefRangeEnd = 1171211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_volume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1171222, RefRangeEnd = 1171240, XrefRangeStart = 1171220, XrefRangeEnd = 1171222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000423C File Offset: 0x0000243C
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000428C File Offset: 0x0000248C
		public unsafe float pitch
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171189, RefRangeEnd = 1171190, XrefRangeStart = 1171189, XrefRangeEnd = 1171190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_pitch_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1171192, RefRangeEnd = 1171198, XrefRangeStart = 1171192, XrefRangeEnd = 1171198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_pitch_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000042E0 File Offset: 0x000024E0
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004330 File Offset: 0x00002530
		public unsafe float time
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1171242, RefRangeEnd = 1171257, XrefRangeStart = 1171240, XrefRangeEnd = 1171242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_time_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1171259, RefRangeEnd = 1171266, XrefRangeStart = 1171257, XrefRangeEnd = 1171259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_time_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004384 File Offset: 0x00002584
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000043D4 File Offset: 0x000025D4
		public unsafe int timeSamples
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1171268, RefRangeEnd = 1171285, XrefRangeStart = 1171266, XrefRangeEnd = 1171268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_timeSamples_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1171287, RefRangeEnd = 1171298, XrefRangeStart = 1171285, XrefRangeEnd = 1171287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_timeSamples_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004428 File Offset: 0x00002628
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00004480 File Offset: 0x00002680
		public unsafe AudioClip clip
		{
			[CallerCount(357)]
			[CachedScanResults(RefRangeStart = 1171300, RefRangeEnd = 1171657, XrefRangeStart = 1171298, XrefRangeEnd = 1171300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_clip_Public_get_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
			}
			[CallerCount(38)]
			[CachedScanResults(RefRangeStart = 1171659, RefRangeEnd = 1171697, XrefRangeStart = 1171657, XrefRangeEnd = 1171659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_clip_Public_set_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000044DC File Offset: 0x000026DC
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00004534 File Offset: 0x00002734
		public unsafe AudioMixerGroup outputAudioMixerGroup
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171699, RefRangeEnd = 1171700, XrefRangeStart = 1171697, XrefRangeEnd = 1171699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_outputAudioMixerGroup_Public_get_AudioMixerGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioMixerGroup>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1171702, RefRangeEnd = 1171706, XrefRangeStart = 1171700, XrefRangeEnd = 1171702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_outputAudioMixerGroup_Public_set_Void_AudioMixerGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004590 File Offset: 0x00002790
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 1171708, RefRangeEnd = 1171738, XrefRangeStart = 1171706, XrefRangeEnd = 1171708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000045D4 File Offset: 0x000027D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171741, RefRangeEnd = 1171742, XrefRangeStart = 1171738, XrefRangeEnd = 1171741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayScheduled(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_PlayScheduled_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004628 File Offset: 0x00002828
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171754, RefRangeEnd = 1171755, XrefRangeStart = 1171742, XrefRangeEnd = 1171754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayOneShot(AudioClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004684 File Offset: 0x00002884
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1171767, RefRangeEnd = 1171771, XrefRangeStart = 1171755, XrefRangeEnd = 1171767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayOneShot(AudioClip clip, float volumeScale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volumeScale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000046F0 File Offset: 0x000028F0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1171773, RefRangeEnd = 1171785, XrefRangeStart = 1171771, XrefRangeEnd = 1171773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004734 File Offset: 0x00002934
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1171787, RefRangeEnd = 1171799, XrefRangeStart = 1171785, XrefRangeEnd = 1171787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004778 File Offset: 0x00002978
		public unsafe bool isPlaying
		{
			[CallerCount(33)]
			[CachedScanResults(RefRangeStart = 1171801, RefRangeEnd = 1171834, XrefRangeStart = 1171799, XrefRangeEnd = 1171801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000047C8 File Offset: 0x000029C8
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004818 File Offset: 0x00002A18
		public unsafe bool loop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171836, RefRangeEnd = 1171837, XrefRangeStart = 1171834, XrefRangeEnd = 1171836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_loop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1171839, RefRangeEnd = 1171846, XrefRangeStart = 1171837, XrefRangeEnd = 1171839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_loop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000486C File Offset: 0x00002A6C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000048BC File Offset: 0x00002ABC
		public unsafe bool playOnAwake
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171848, RefRangeEnd = 1171850, XrefRangeStart = 1171846, XrefRangeEnd = 1171848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_playOnAwake_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1171852, RefRangeEnd = 1171856, XrefRangeStart = 1171850, XrefRangeEnd = 1171852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004910 File Offset: 0x00002B10
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004960 File Offset: 0x00002B60
		public unsafe float panStereo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171856, XrefRangeEnd = 1171858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_panStereo_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171860, RefRangeEnd = 1171861, XrefRangeStart = 1171858, XrefRangeEnd = 1171860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_panStereo_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000551D File Offset: 0x0000371D
		// (set) Token: 0x060000AA RID: 170 RVA: 0x000049B4 File Offset: 0x00002BB4
		public unsafe float spatialBlend
		{
			get
			{
				return AudioSource.get_spatialBlendDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171863, RefRangeEnd = 1171864, XrefRangeStart = 1171861, XrefRangeEnd = 1171863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_spatialBlend_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000552F File Offset: 0x0000372F
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004A08 File Offset: 0x00002C08
		public unsafe bool spatialize
		{
			get
			{
				return AudioSource.get_spatializeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171866, RefRangeEnd = 1171867, XrefRangeStart = 1171864, XrefRangeEnd = 1171866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_spatialize_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00005541 File Offset: 0x00003741
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00004A5C File Offset: 0x00002C5C
		public unsafe bool spatializePostEffects
		{
			get
			{
				return AudioSource.get_spatializePostEffectsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171869, RefRangeEnd = 1171870, XrefRangeStart = 1171867, XrefRangeEnd = 1171869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_spatializePostEffects_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000055A1 File Offset: 0x000037A1
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00004AB0 File Offset: 0x00002CB0
		public unsafe bool bypassEffects
		{
			get
			{
				return AudioSource.get_bypassEffectsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171872, RefRangeEnd = 1171875, XrefRangeStart = 1171870, XrefRangeEnd = 1171872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_bypassEffects_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000055B3 File Offset: 0x000037B3
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00004B04 File Offset: 0x00002D04
		public unsafe bool bypassListenerEffects
		{
			get
			{
				return AudioSource.get_bypassListenerEffectsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171877, RefRangeEnd = 1171880, XrefRangeStart = 1171875, XrefRangeEnd = 1171877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_bypassListenerEffects_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000055C5 File Offset: 0x000037C5
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00004B58 File Offset: 0x00002D58
		public unsafe bool bypassReverbZones
		{
			get
			{
				return AudioSource.get_bypassReverbZonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171882, RefRangeEnd = 1171885, XrefRangeStart = 1171880, XrefRangeEnd = 1171882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_bypassReverbZones_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005627 File Offset: 0x00003827
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00004BAC File Offset: 0x00002DAC
		public unsafe int priority
		{
			get
			{
				return AudioSource.get_priorityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171887, RefRangeEnd = 1171890, XrefRangeStart = 1171885, XrefRangeEnd = 1171887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_priority_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004C00 File Offset: 0x00002E00
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00004C50 File Offset: 0x00002E50
		public unsafe bool mute
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1171892, RefRangeEnd = 1171893, XrefRangeStart = 1171890, XrefRangeEnd = 1171892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_get_mute_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1171895, RefRangeEnd = 1171906, XrefRangeStart = 1171893, XrefRangeEnd = 1171895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_mute_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005661 File Offset: 0x00003861
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004CA4 File Offset: 0x00002EA4
		public unsafe float maxDistance
		{
			get
			{
				return AudioSource.get_maxDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1171908, RefRangeEnd = 1171911, XrefRangeStart = 1171906, XrefRangeEnd = 1171908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_set_maxDistance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004CF8 File Offset: 0x00002EF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171208, RefRangeEnd = 1171209, XrefRangeStart = 1171208, XrefRangeEnd = 1171209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetSpectrumData(Il2CppStructArray<float> samples, int channel, FFTWindow window)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref window;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSource.NativeMethodInfoPtr_GetSpectrumData_Public_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004D78 File Offset: 0x00002F78
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSource()
		{
			Il2CppClassPointerStore<AudioSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSource>.NativeClassPtr);
			AudioSource.NativeMethodInfoPtr_GetPitch_Private_Static_Single_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663348);
			AudioSource.NativeMethodInfoPtr_SetPitch_Private_Static_Void_AudioSource_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663349);
			AudioSource.NativeMethodInfoPtr_PlayHelper_Private_Static_Void_AudioSource_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663350);
			AudioSource.NativeMethodInfoPtr_Play_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663351);
			AudioSource.NativeMethodInfoPtr_PlayOneShotHelper_Private_Static_Void_AudioSource_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663352);
			AudioSource.NativeMethodInfoPtr_Stop_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663353);
			AudioSource.NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_AudioSource_Il2CppStructArray_1_Single_Int32_FFTWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663354);
			AudioSource.NativeMethodInfoPtr_get_volume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663355);
			AudioSource.NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663356);
			AudioSource.NativeMethodInfoPtr_get_pitch_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663357);
			AudioSource.NativeMethodInfoPtr_set_pitch_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663358);
			AudioSource.NativeMethodInfoPtr_get_time_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663359);
			AudioSource.NativeMethodInfoPtr_set_time_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663360);
			AudioSource.NativeMethodInfoPtr_get_timeSamples_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663361);
			AudioSource.NativeMethodInfoPtr_set_timeSamples_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663362);
			AudioSource.NativeMethodInfoPtr_get_clip_Public_get_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663363);
			AudioSource.NativeMethodInfoPtr_set_clip_Public_set_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663364);
			AudioSource.NativeMethodInfoPtr_get_outputAudioMixerGroup_Public_get_AudioMixerGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663365);
			AudioSource.NativeMethodInfoPtr_set_outputAudioMixerGroup_Public_set_Void_AudioMixerGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663366);
			AudioSource.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663367);
			AudioSource.NativeMethodInfoPtr_PlayScheduled_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663368);
			AudioSource.NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663369);
			AudioSource.NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663370);
			AudioSource.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663371);
			AudioSource.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663372);
			AudioSource.NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663373);
			AudioSource.NativeMethodInfoPtr_get_loop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663374);
			AudioSource.NativeMethodInfoPtr_set_loop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663375);
			AudioSource.NativeMethodInfoPtr_get_playOnAwake_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663376);
			AudioSource.NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663377);
			AudioSource.NativeMethodInfoPtr_get_panStereo_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663378);
			AudioSource.NativeMethodInfoPtr_set_panStereo_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663379);
			AudioSource.NativeMethodInfoPtr_set_spatialBlend_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663380);
			AudioSource.NativeMethodInfoPtr_set_spatialize_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663381);
			AudioSource.NativeMethodInfoPtr_set_spatializePostEffects_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663382);
			AudioSource.NativeMethodInfoPtr_set_bypassEffects_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663383);
			AudioSource.NativeMethodInfoPtr_set_bypassListenerEffects_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663384);
			AudioSource.NativeMethodInfoPtr_set_bypassReverbZones_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663385);
			AudioSource.NativeMethodInfoPtr_set_priority_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663386);
			AudioSource.NativeMethodInfoPtr_get_mute_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663387);
			AudioSource.NativeMethodInfoPtr_set_mute_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663388);
			AudioSource.NativeMethodInfoPtr_set_maxDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663389);
			AudioSource.NativeMethodInfoPtr_GetSpectrumData_Public_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSource>.NativeClassPtr, 100663390);
			AudioSource.SetCustomCurveHelperDelegateField = IL2CPP.ResolveICall<AudioSource.SetCustomCurveHelperDelegate>("UnityEngine.AudioSource::SetCustomCurveHelper");
			AudioSource.GetCustomCurveHelperDelegateField = IL2CPP.ResolveICall<AudioSource.GetCustomCurveHelperDelegate>("UnityEngine.AudioSource::GetCustomCurveHelper");
			AudioSource.GetOutputDataHelperDelegateField = IL2CPP.ResolveICall<AudioSource.GetOutputDataHelperDelegate>("UnityEngine.AudioSource::GetOutputDataHelper");
			AudioSource.SetScheduledStartTimeDelegateField = IL2CPP.ResolveICall<AudioSource.SetScheduledStartTimeDelegate>("UnityEngine.AudioSource::SetScheduledStartTime");
			AudioSource.SetScheduledEndTimeDelegateField = IL2CPP.ResolveICall<AudioSource.SetScheduledEndTimeDelegate>("UnityEngine.AudioSource::SetScheduledEndTime");
			AudioSource.UnPauseDelegateField = IL2CPP.ResolveICall<AudioSource.UnPauseDelegate>("UnityEngine.AudioSource::UnPause");
			AudioSource.get_isVirtualDelegateField = IL2CPP.ResolveICall<AudioSource.get_isVirtualDelegate>("UnityEngine.AudioSource::get_isVirtual");
			AudioSource.get_ignoreListenerVolumeDelegateField = IL2CPP.ResolveICall<AudioSource.get_ignoreListenerVolumeDelegate>("UnityEngine.AudioSource::get_ignoreListenerVolume");
			AudioSource.set_ignoreListenerVolumeDelegateField = IL2CPP.ResolveICall<AudioSource.set_ignoreListenerVolumeDelegate>("UnityEngine.AudioSource::set_ignoreListenerVolume");
			AudioSource.get_ignoreListenerPauseDelegateField = IL2CPP.ResolveICall<AudioSource.get_ignoreListenerPauseDelegate>("UnityEngine.AudioSource::get_ignoreListenerPause");
			AudioSource.set_ignoreListenerPauseDelegateField = IL2CPP.ResolveICall<AudioSource.set_ignoreListenerPauseDelegate>("UnityEngine.AudioSource::set_ignoreListenerPause");
			AudioSource.get_velocityUpdateModeDelegateField = IL2CPP.ResolveICall<AudioSource.get_velocityUpdateModeDelegate>("UnityEngine.AudioSource::get_velocityUpdateMode");
			AudioSource.set_velocityUpdateModeDelegateField = IL2CPP.ResolveICall<AudioSource.set_velocityUpdateModeDelegate>("UnityEngine.AudioSource::set_velocityUpdateMode");
			AudioSource.get_spatialBlendDelegateField = IL2CPP.ResolveICall<AudioSource.get_spatialBlendDelegate>("UnityEngine.AudioSource::get_spatialBlend");
			AudioSource.get_spatializeDelegateField = IL2CPP.ResolveICall<AudioSource.get_spatializeDelegate>("UnityEngine.AudioSource::get_spatialize");
			AudioSource.get_spatializePostEffectsDelegateField = IL2CPP.ResolveICall<AudioSource.get_spatializePostEffectsDelegate>("UnityEngine.AudioSource::get_spatializePostEffects");
			AudioSource.get_reverbZoneMixDelegateField = IL2CPP.ResolveICall<AudioSource.get_reverbZoneMixDelegate>("UnityEngine.AudioSource::get_reverbZoneMix");
			AudioSource.set_reverbZoneMixDelegateField = IL2CPP.ResolveICall<AudioSource.set_reverbZoneMixDelegate>("UnityEngine.AudioSource::set_reverbZoneMix");
			AudioSource.get_bypassEffectsDelegateField = IL2CPP.ResolveICall<AudioSource.get_bypassEffectsDelegate>("UnityEngine.AudioSource::get_bypassEffects");
			AudioSource.get_bypassListenerEffectsDelegateField = IL2CPP.ResolveICall<AudioSource.get_bypassListenerEffectsDelegate>("UnityEngine.AudioSource::get_bypassListenerEffects");
			AudioSource.get_bypassReverbZonesDelegateField = IL2CPP.ResolveICall<AudioSource.get_bypassReverbZonesDelegate>("UnityEngine.AudioSource::get_bypassReverbZones");
			AudioSource.get_dopplerLevelDelegateField = IL2CPP.ResolveICall<AudioSource.get_dopplerLevelDelegate>("UnityEngine.AudioSource::get_dopplerLevel");
			AudioSource.set_dopplerLevelDelegateField = IL2CPP.ResolveICall<AudioSource.set_dopplerLevelDelegate>("UnityEngine.AudioSource::set_dopplerLevel");
			AudioSource.get_spreadDelegateField = IL2CPP.ResolveICall<AudioSource.get_spreadDelegate>("UnityEngine.AudioSource::get_spread");
			AudioSource.set_spreadDelegateField = IL2CPP.ResolveICall<AudioSource.set_spreadDelegate>("UnityEngine.AudioSource::set_spread");
			AudioSource.get_priorityDelegateField = IL2CPP.ResolveICall<AudioSource.get_priorityDelegate>("UnityEngine.AudioSource::get_priority");
			AudioSource.get_minDistanceDelegateField = IL2CPP.ResolveICall<AudioSource.get_minDistanceDelegate>("UnityEngine.AudioSource::get_minDistance");
			AudioSource.set_minDistanceDelegateField = IL2CPP.ResolveICall<AudioSource.set_minDistanceDelegate>("UnityEngine.AudioSource::set_minDistance");
			AudioSource.get_maxDistanceDelegateField = IL2CPP.ResolveICall<AudioSource.get_maxDistanceDelegate>("UnityEngine.AudioSource::get_maxDistance");
			AudioSource.get_rolloffModeDelegateField = IL2CPP.ResolveICall<AudioSource.get_rolloffModeDelegate>("UnityEngine.AudioSource::get_rolloffMode");
			AudioSource.set_rolloffModeDelegateField = IL2CPP.ResolveICall<AudioSource.set_rolloffModeDelegate>("UnityEngine.AudioSource::set_rolloffMode");
			AudioSource.SetSpatializerFloatDelegateField = IL2CPP.ResolveICall<AudioSource.SetSpatializerFloatDelegate>("UnityEngine.AudioSource::SetSpatializerFloat");
			AudioSource.GetSpatializerFloatDelegateField = IL2CPP.ResolveICall<AudioSource.GetSpatializerFloatDelegate>("UnityEngine.AudioSource::GetSpatializerFloat");
			AudioSource.GetAmbisonicDecoderFloatDelegateField = IL2CPP.ResolveICall<AudioSource.GetAmbisonicDecoderFloatDelegate>("UnityEngine.AudioSource::GetAmbisonicDecoderFloat");
			AudioSource.SetAmbisonicDecoderFloatDelegateField = IL2CPP.ResolveICall<AudioSource.SetAmbisonicDecoderFloatDelegate>("UnityEngine.AudioSource::SetAmbisonicDecoderFloat");
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00003E34 File Offset: 0x00002034
		public AudioSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005311 File Offset: 0x00003511
		public static void SetCustomCurveHelper(AudioSource source, AudioSourceCurveType type, AnimationCurve curve)
		{
			AudioSource.SetCustomCurveHelperDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), type, IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005334 File Offset: 0x00003534
		public static AnimationCurve GetCustomCurveHelper(AudioSource source, AudioSourceCurveType type)
		{
			IntPtr intPtr = AudioSource.GetCustomCurveHelperDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), type);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005370 File Offset: 0x00003570
		public static void GetOutputDataHelper(AudioSource source, [Out] Il2CppStructArray<float> samples, int channel)
		{
			AudioSource.GetOutputDataHelperDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(samples), channel);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005392 File Offset: 0x00003592
		public void Play(ulong delay)
		{
			AudioSource.PlayHelper(this, delay);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000539D File Offset: 0x0000359D
		public void PlayDelayed(float delay)
		{
			this.Play((delay < 0f) ? 0.0 : (-(double)delay));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000053BD File Offset: 0x000035BD
		public void SetScheduledStartTime(double time)
		{
			AudioSource.SetScheduledStartTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), time);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000053D3 File Offset: 0x000035D3
		public void SetScheduledEndTime(double time)
		{
			AudioSource.SetScheduledEndTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), time);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000053E9 File Offset: 0x000035E9
		public void UnPause()
		{
			AudioSource.UnPauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000053FB File Offset: 0x000035FB
		public bool isVirtual
		{
			get
			{
				return AudioSource.get_isVirtualDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000540D File Offset: 0x0000360D
		public static void PlayClipAtPoint(AudioClip clip, Vector3 position)
		{
			AudioSource.PlayClipAtPoint(clip, position, 1f);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005420 File Offset: 0x00003620
		public static void PlayClipAtPoint(AudioClip clip, Vector3 position, float volume)
		{
			GameObject gameObject = new GameObject("One shot audio");
			gameObject.transform.position = position;
			AudioSource audioSource = gameObject.AddComponent(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<AudioSource>())).Cast<AudioSource>();
			audioSource.clip = clip;
			audioSource.spatialBlend = 1f;
			audioSource.volume = volume;
			audioSource.Play();
			Object.Destroy(gameObject, clip.length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000054A5 File Offset: 0x000036A5
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000054B7 File Offset: 0x000036B7
		public bool ignoreListenerVolume
		{
			get
			{
				return AudioSource.get_ignoreListenerVolumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_ignoreListenerVolumeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000054CD File Offset: 0x000036CD
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x000054DF File Offset: 0x000036DF
		public bool ignoreListenerPause
		{
			get
			{
				return AudioSource.get_ignoreListenerPauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_ignoreListenerPauseDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000054F5 File Offset: 0x000036F5
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005507 File Offset: 0x00003707
		public AudioVelocityUpdateMode velocityUpdateMode
		{
			get
			{
				return AudioSource.get_velocityUpdateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_velocityUpdateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005553 File Offset: 0x00003753
		public void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
		{
			AudioSource.SetCustomCurveHelper(this, type, curve);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005560 File Offset: 0x00003760
		public AnimationCurve GetCustomCurve(AudioSourceCurveType type)
		{
			return AudioSource.GetCustomCurveHelper(this, type);
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005579 File Offset: 0x00003779
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0000558B File Offset: 0x0000378B
		public float reverbZoneMix
		{
			get
			{
				return AudioSource.get_reverbZoneMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_reverbZoneMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000055D7 File Offset: 0x000037D7
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000055E9 File Offset: 0x000037E9
		public float dopplerLevel
		{
			get
			{
				return AudioSource.get_dopplerLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_dopplerLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000055FF File Offset: 0x000037FF
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00005611 File Offset: 0x00003811
		public float spread
		{
			get
			{
				return AudioSource.get_spreadDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_spreadDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005639 File Offset: 0x00003839
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000564B File Offset: 0x0000384B
		public float minDistance
		{
			get
			{
				return AudioSource.get_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005673 File Offset: 0x00003873
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005685 File Offset: 0x00003885
		public AudioRolloffMode rolloffMode
		{
			get
			{
				return AudioSource.get_rolloffModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioSource.set_rolloffModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000569C File Offset: 0x0000389C
		public Il2CppStructArray<float> GetOutputData(int numSamples, int channel)
		{
			Il2CppStructArray<float> il2CppStructArray = new float[numSamples];
			AudioSource.GetOutputDataHelper(this, il2CppStructArray, channel);
			return il2CppStructArray;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000056BF File Offset: 0x000038BF
		public void GetOutputData(Il2CppStructArray<float> samples, int channel)
		{
			AudioSource.GetOutputDataHelper(this, samples, channel);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000056CC File Offset: 0x000038CC
		public Il2CppStructArray<float> GetSpectrumData(int numSamples, int channel, FFTWindow window)
		{
			Il2CppStructArray<float> il2CppStructArray = new float[numSamples];
			AudioSource.GetSpectrumDataHelper(this, il2CppStructArray, channel, window);
			return il2CppStructArray;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000056F0 File Offset: 0x000038F0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00005712 File Offset: 0x00003912
		public float minVolume
		{
			get
			{
				Debug.LogError("minVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
				return 0f;
			}
			set
			{
				Debug.LogError("minVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005720 File Offset: 0x00003920
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005742 File Offset: 0x00003942
		public float maxVolume
		{
			get
			{
				Debug.LogError("maxVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
				return 0f;
			}
			set
			{
				Debug.LogError("maxVolume is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005750 File Offset: 0x00003950
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005772 File Offset: 0x00003972
		public float rolloffFactor
		{
			get
			{
				Debug.LogError("rolloffFactor is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
				return 0f;
			}
			set
			{
				Debug.LogError("rolloffFactor is not supported anymore. Use min-, maxDistance and rolloffMode instead.");
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005780 File Offset: 0x00003980
		public bool SetSpatializerFloat(int index, float value)
		{
			return AudioSource.SetSpatializerFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, value);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000579A File Offset: 0x0000399A
		public bool GetSpatializerFloat(int index, out float value)
		{
			return AudioSource.GetSpatializerFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out value);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000057B4 File Offset: 0x000039B4
		public bool GetAmbisonicDecoderFloat(int index, out float value)
		{
			return AudioSource.GetAmbisonicDecoderFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000057CE File Offset: 0x000039CE
		public bool SetAmbisonicDecoderFloat(int index, float value)
		{
			return AudioSource.SetAmbisonicDecoderFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, value);
		}

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_GetPitch_Private_Static_Single_AudioSource_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_SetPitch_Private_Static_Void_AudioSource_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_PlayHelper_Private_Static_Void_AudioSource_UInt64_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_Play_Private_Void_Double_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_PlayOneShotHelper_Private_Static_Void_AudioSource_AudioClip_Single_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Private_Void_Boolean_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_AudioSource_Il2CppStructArray_1_Single_Int32_FFTWindow_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_get_volume_Public_get_Single_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_get_pitch_Public_get_Single_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_set_pitch_Public_set_Void_Single_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Single_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_set_Void_Single_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_get_timeSamples_Public_get_Int32_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_set_timeSamples_Public_set_Void_Int32_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_get_clip_Public_get_AudioClip_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_set_clip_Public_set_Void_AudioClip_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_get_outputAudioMixerGroup_Public_get_AudioMixerGroup_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_set_outputAudioMixerGroup_Public_set_Void_AudioMixerGroup_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_PlayScheduled_Public_Void_Double_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_PlayOneShot_Public_Void_AudioClip_Single_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_get_isPlaying_Public_get_Boolean_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_get_loop_Public_get_Boolean_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_set_loop_Public_set_Void_Boolean_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_get_playOnAwake_Public_get_Boolean_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_set_playOnAwake_Public_set_Void_Boolean_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_get_panStereo_Public_get_Single_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_set_panStereo_Public_set_Void_Single_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_set_spatialBlend_Public_set_Void_Single_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_set_spatialize_Public_set_Void_Boolean_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_set_spatializePostEffects_Public_set_Void_Boolean_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_set_bypassEffects_Public_set_Void_Boolean_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_set_bypassListenerEffects_Public_set_Void_Boolean_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_set_bypassReverbZones_Public_set_Void_Boolean_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_set_priority_Public_set_Void_Int32_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_get_mute_Public_get_Boolean_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_set_mute_Public_set_Void_Boolean_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_set_maxDistance_Public_set_Void_Single_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_GetSpectrumData_Public_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0;

		// Token: 0x040000B2 RID: 178
		private static readonly AudioSource.SetCustomCurveHelperDelegate SetCustomCurveHelperDelegateField;

		// Token: 0x040000B3 RID: 179
		private static readonly AudioSource.GetCustomCurveHelperDelegate GetCustomCurveHelperDelegateField;

		// Token: 0x040000B4 RID: 180
		private static readonly AudioSource.GetOutputDataHelperDelegate GetOutputDataHelperDelegateField;

		// Token: 0x040000B5 RID: 181
		private static readonly AudioSource.SetScheduledStartTimeDelegate SetScheduledStartTimeDelegateField;

		// Token: 0x040000B6 RID: 182
		private static readonly AudioSource.SetScheduledEndTimeDelegate SetScheduledEndTimeDelegateField;

		// Token: 0x040000B7 RID: 183
		private static readonly AudioSource.UnPauseDelegate UnPauseDelegateField;

		// Token: 0x040000B8 RID: 184
		private static readonly AudioSource.get_isVirtualDelegate get_isVirtualDelegateField;

		// Token: 0x040000B9 RID: 185
		private static readonly AudioSource.get_ignoreListenerVolumeDelegate get_ignoreListenerVolumeDelegateField;

		// Token: 0x040000BA RID: 186
		private static readonly AudioSource.set_ignoreListenerVolumeDelegate set_ignoreListenerVolumeDelegateField;

		// Token: 0x040000BB RID: 187
		private static readonly AudioSource.get_ignoreListenerPauseDelegate get_ignoreListenerPauseDelegateField;

		// Token: 0x040000BC RID: 188
		private static readonly AudioSource.set_ignoreListenerPauseDelegate set_ignoreListenerPauseDelegateField;

		// Token: 0x040000BD RID: 189
		private static readonly AudioSource.get_velocityUpdateModeDelegate get_velocityUpdateModeDelegateField;

		// Token: 0x040000BE RID: 190
		private static readonly AudioSource.set_velocityUpdateModeDelegate set_velocityUpdateModeDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly AudioSource.get_spatialBlendDelegate get_spatialBlendDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly AudioSource.get_spatializeDelegate get_spatializeDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly AudioSource.get_spatializePostEffectsDelegate get_spatializePostEffectsDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly AudioSource.get_reverbZoneMixDelegate get_reverbZoneMixDelegateField;

		// Token: 0x040000C3 RID: 195
		private static readonly AudioSource.set_reverbZoneMixDelegate set_reverbZoneMixDelegateField;

		// Token: 0x040000C4 RID: 196
		private static readonly AudioSource.get_bypassEffectsDelegate get_bypassEffectsDelegateField;

		// Token: 0x040000C5 RID: 197
		private static readonly AudioSource.get_bypassListenerEffectsDelegate get_bypassListenerEffectsDelegateField;

		// Token: 0x040000C6 RID: 198
		private static readonly AudioSource.get_bypassReverbZonesDelegate get_bypassReverbZonesDelegateField;

		// Token: 0x040000C7 RID: 199
		private static readonly AudioSource.get_dopplerLevelDelegate get_dopplerLevelDelegateField;

		// Token: 0x040000C8 RID: 200
		private static readonly AudioSource.set_dopplerLevelDelegate set_dopplerLevelDelegateField;

		// Token: 0x040000C9 RID: 201
		private static readonly AudioSource.get_spreadDelegate get_spreadDelegateField;

		// Token: 0x040000CA RID: 202
		private static readonly AudioSource.set_spreadDelegate set_spreadDelegateField;

		// Token: 0x040000CB RID: 203
		private static readonly AudioSource.get_priorityDelegate get_priorityDelegateField;

		// Token: 0x040000CC RID: 204
		private static readonly AudioSource.get_minDistanceDelegate get_minDistanceDelegateField;

		// Token: 0x040000CD RID: 205
		private static readonly AudioSource.set_minDistanceDelegate set_minDistanceDelegateField;

		// Token: 0x040000CE RID: 206
		private static readonly AudioSource.get_maxDistanceDelegate get_maxDistanceDelegateField;

		// Token: 0x040000CF RID: 207
		private static readonly AudioSource.get_rolloffModeDelegate get_rolloffModeDelegateField;

		// Token: 0x040000D0 RID: 208
		private static readonly AudioSource.set_rolloffModeDelegate set_rolloffModeDelegateField;

		// Token: 0x040000D1 RID: 209
		private static readonly AudioSource.SetSpatializerFloatDelegate SetSpatializerFloatDelegateField;

		// Token: 0x040000D2 RID: 210
		private static readonly AudioSource.GetSpatializerFloatDelegate GetSpatializerFloatDelegateField;

		// Token: 0x040000D3 RID: 211
		private static readonly AudioSource.GetAmbisonicDecoderFloatDelegate GetAmbisonicDecoderFloatDelegateField;

		// Token: 0x040000D4 RID: 212
		private static readonly AudioSource.SetAmbisonicDecoderFloatDelegate SetAmbisonicDecoderFloatDelegateField;

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000EA RID: 234
		private delegate void SetCustomCurveHelperDelegate(IntPtr source, AudioSourceCurveType type, IntPtr curve);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000EC RID: 236
		private delegate IntPtr GetCustomCurveHelperDelegate(IntPtr source, AudioSourceCurveType type);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000EE RID: 238
		private delegate void GetOutputDataHelperDelegate(IntPtr source, [Out] IntPtr samples, int channel);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000F0 RID: 240
		private delegate void SetScheduledStartTimeDelegate(IntPtr @this, double time);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000F2 RID: 242
		private delegate void SetScheduledEndTimeDelegate(IntPtr @this, double time);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000F4 RID: 244
		private delegate void UnPauseDelegate(IntPtr @this);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000F6 RID: 246
		private delegate bool get_isVirtualDelegate(IntPtr @this);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000F8 RID: 248
		private delegate bool get_ignoreListenerVolumeDelegate(IntPtr @this);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000FA RID: 250
		private delegate void set_ignoreListenerVolumeDelegate(IntPtr @this, bool value);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate bool get_ignoreListenerPauseDelegate(IntPtr @this);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000FE RID: 254
		private delegate void set_ignoreListenerPauseDelegate(IntPtr @this, bool value);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate AudioVelocityUpdateMode get_velocityUpdateModeDelegate(IntPtr @this);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000102 RID: 258
		private delegate void set_velocityUpdateModeDelegate(IntPtr @this, AudioVelocityUpdateMode value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate float get_spatialBlendDelegate(IntPtr @this);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate bool get_spatializeDelegate(IntPtr @this);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate bool get_spatializePostEffectsDelegate(IntPtr @this);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate float get_reverbZoneMixDelegate(IntPtr @this);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate void set_reverbZoneMixDelegate(IntPtr @this, float value);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate bool get_bypassEffectsDelegate(IntPtr @this);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate bool get_bypassListenerEffectsDelegate(IntPtr @this);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate bool get_bypassReverbZonesDelegate(IntPtr @this);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate float get_dopplerLevelDelegate(IntPtr @this);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate void set_dopplerLevelDelegate(IntPtr @this, float value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate float get_spreadDelegate(IntPtr @this);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600011A RID: 282
		private delegate void set_spreadDelegate(IntPtr @this, float value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600011C RID: 284
		private delegate int get_priorityDelegate(IntPtr @this);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate float get_minDistanceDelegate(IntPtr @this);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000120 RID: 288
		private delegate void set_minDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000122 RID: 290
		private delegate float get_maxDistanceDelegate(IntPtr @this);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000124 RID: 292
		private delegate AudioRolloffMode get_rolloffModeDelegate(IntPtr @this);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000126 RID: 294
		private delegate void set_rolloffModeDelegate(IntPtr @this, AudioRolloffMode value);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000128 RID: 296
		private delegate bool SetSpatializerFloatDelegate(IntPtr @this, int index, float value);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600012A RID: 298
		private delegate bool GetSpatializerFloatDelegate(IntPtr @this, int index, [Out] IntPtr value);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600012C RID: 300
		private delegate bool GetAmbisonicDecoderFloatDelegate(IntPtr @this, int index, [Out] IntPtr value);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x0600012E RID: 302
		private delegate bool SetAmbisonicDecoderFloatDelegate(IntPtr @this, int index, float value);
	}
}
