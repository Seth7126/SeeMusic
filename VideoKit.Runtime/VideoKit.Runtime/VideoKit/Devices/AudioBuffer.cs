using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace VideoKit.Devices
{
	// Token: 0x02000048 RID: 72
	public sealed class AudioBuffer : ValueType
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0001144C File Offset: 0x0000F64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111281, XrefRangeEnd = 1111282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioBuffer Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioBuffer.NativeMethodInfoPtr_Clone_Public_AudioBuffer_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new AudioBuffer(intPtr);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0001149C File Offset: 0x0000F69C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111296, RefRangeEnd = 1111297, XrefRangeStart = 1111282, XrefRangeEnd = 1111296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioBuffer(AudioDevice device, IntPtr audioBuffer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioBuffer.NativeMethodInfoPtr__ctor_Internal_Void_AudioDevice_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00011518 File Offset: 0x0000F718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111297, XrefRangeEnd = 1111298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioBuffer(AudioDevice device, NativeArray<float> sampleBuffer, int sampleRate, int channelCount, long timestamp)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sampleBuffer));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioBuffer.NativeMethodInfoPtr__ctor_Private_Void_AudioDevice_NativeArray_1_Single_Int32_Int32_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000115D8 File Offset: 0x0000F7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111298, XrefRangeEnd = 1111301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeArray<float> Wrap(float* buffer, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioBuffer.NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_ptr_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<float>(intPtr);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00011640 File Offset: 0x0000F840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111301, XrefRangeEnd = 1111304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeArray<float> Wrap(Il2CppStructArray<float> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioBuffer.NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<float>(intPtr);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00011694 File Offset: 0x0000F894
		// Note: this type is marked as 'beforefieldinit'.
		static AudioBuffer()
		{
			Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices", "AudioBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr);
			AudioBuffer.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "device");
			AudioBuffer.NativeFieldInfoPtr_sampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "sampleBuffer");
			AudioBuffer.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "sampleRate");
			AudioBuffer.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "channelCount");
			AudioBuffer.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "timestamp");
			AudioBuffer.NativeFieldInfoPtr_nativeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, "nativeBuffer");
			AudioBuffer.NativeMethodInfoPtr_Clone_Public_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, 100663624);
			AudioBuffer.NativeMethodInfoPtr__ctor_Internal_Void_AudioDevice_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, 100663625);
			AudioBuffer.NativeMethodInfoPtr__ctor_Private_Void_AudioDevice_NativeArray_1_Single_Int32_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, 100663626);
			AudioBuffer.NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_ptr_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, 100663627);
			AudioBuffer.NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr, 100663628);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000033EF File Offset: 0x000015EF
		public AudioBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000117A0 File Offset: 0x0000F9A0
		public AudioBuffer()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioBuffer>.NativeClassPtr))
		{
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600035D RID: 861 RVA: 0x000117B4 File Offset: 0x0000F9B4
		// (set) Token: 0x0600035E RID: 862 RVA: 0x000117E8 File Offset: 0x0000F9E8
		public unsafe AudioDevice device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_device);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_device), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00011810 File Offset: 0x0000FA10
		// (set) Token: 0x06000360 RID: 864 RVA: 0x00011842 File Offset: 0x0000FA42
		public NativeArray<float> sampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_sampleBuffer);
				return new NativeArray<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_sampleBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00011878 File Offset: 0x0000FA78
		// (set) Token: 0x06000362 RID: 866 RVA: 0x000118A0 File Offset: 0x0000FAA0
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000363 RID: 867 RVA: 0x000118C4 File Offset: 0x0000FAC4
		// (set) Token: 0x06000364 RID: 868 RVA: 0x000118EC File Offset: 0x0000FAEC
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00011910 File Offset: 0x0000FB10
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00011938 File Offset: 0x0000FB38
		public unsafe long timestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_timestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_timestamp)) = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0001195C File Offset: 0x0000FB5C
		// (set) Token: 0x06000368 RID: 872 RVA: 0x00011984 File Offset: 0x0000FB84
		public unsafe IntPtr nativeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_nativeBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioBuffer.NativeFieldInfoPtr_nativeBuffer)) = value;
			}
		}

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_device;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_sampleBuffer;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_timestamp;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_nativeBuffer;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_AudioBuffer_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_AudioDevice_IntPtr_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_AudioDevice_NativeArray_1_Single_Int32_Int32_Int64_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_ptr_Single_Int32_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_Wrap_Private_Static_NativeArray_1_Single_Il2CppStructArray_1_Single_0;
	}
}
