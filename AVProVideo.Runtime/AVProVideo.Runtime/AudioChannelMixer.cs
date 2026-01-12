using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000005 RID: 5
	public class AudioChannelMixer : MonoBehaviour
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003F14 File Offset: 0x00002114
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003F6C File Offset: 0x0000216C
		public unsafe Il2CppStructArray<float> Channel
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr_get_Channel_Public_get_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr_set_Channel_Public_set_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003FC8 File Offset: 0x000021C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055627, XrefRangeEnd = 1055631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000400C File Offset: 0x0000220C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055631, XrefRangeEnd = 1055639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeChannelCount(int numChannels)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numChannels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr_ChangeChannelCount_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004060 File Offset: 0x00002260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055639, XrefRangeEnd = 1055645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000040CC File Offset: 0x000022CC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioChannelMixer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChannelMixer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004118 File Offset: 0x00002318
		// Note: this type is marked as 'beforefieldinit'.
		static AudioChannelMixer()
		{
			Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "AudioChannelMixer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr);
			AudioChannelMixer.NativeFieldInfoPtr_MaxChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, "MaxChannels");
			AudioChannelMixer.NativeFieldInfoPtr__channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, "_channels");
			AudioChannelMixer.NativeMethodInfoPtr_get_Channel_Public_get_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663342);
			AudioChannelMixer.NativeMethodInfoPtr_set_Channel_Public_set_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663343);
			AudioChannelMixer.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663344);
			AudioChannelMixer.NativeMethodInfoPtr_ChangeChannelCount_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663345);
			AudioChannelMixer.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663346);
			AudioChannelMixer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChannelMixer>.NativeClassPtr, 100663347);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000041E8 File Offset: 0x000023E8
		public AudioChannelMixer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000041F4 File Offset: 0x000023F4
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004212 File Offset: 0x00002412
		public unsafe static int MaxChannels
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AudioChannelMixer.NativeFieldInfoPtr_MaxChannels, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioChannelMixer.NativeFieldInfoPtr_MaxChannels, (void*)(&value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004224 File Offset: 0x00002424
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00004258 File Offset: 0x00002458
		public unsafe Il2CppStructArray<float> _channels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioChannelMixer.NativeFieldInfoPtr__channels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioChannelMixer.NativeFieldInfoPtr__channels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr_MaxChannels;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr__channels;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_get_Channel_Public_get_Il2CppStructArray_1_Single_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_set_Channel_Public_set_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_ChangeChannelCount_Private_Void_Int32_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
