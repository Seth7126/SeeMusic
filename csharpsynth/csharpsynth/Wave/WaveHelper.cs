using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Wave
{
	// Token: 0x02000008 RID: 8
	public static class WaveHelper : Object
	{
		// Token: 0x06000022 RID: 34 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123892, XrefRangeEnd = 1123901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetChannelPcmData(Il2CppStructArray<byte> pcmData, int bits, int channelCount, int expectedChannels)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcmData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectedChannels;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveHelper.NativeMethodInfoPtr_GetChannelPcmData_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B40 File Offset: 0x00000D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123901, XrefRangeEnd = 1123908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SwapEndianess(Il2CppStructArray<byte> data, int bits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaveHelper.NativeMethodInfoPtr_SwapEndianess_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002BA0 File Offset: 0x00000DA0
		// Note: this type is marked as 'beforefieldinit'.
		static WaveHelper()
		{
			Il2CppClassPointerStore<WaveHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Wave", "WaveHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaveHelper>.NativeClassPtr);
			WaveHelper.NativeMethodInfoPtr_GetChannelPcmData_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveHelper>.NativeClassPtr, 100663312);
			WaveHelper.NativeMethodInfoPtr_SwapEndianess_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaveHelper>.NativeClassPtr, 100663313);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000245C File Offset: 0x0000065C
		public WaveHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_GetChannelPcmData_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Int32_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_SwapEndianess_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_0;
	}
}
