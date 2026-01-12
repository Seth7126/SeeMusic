using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AudioSynthesis.Wave
{
	// Token: 0x02000004 RID: 4
	public class PcmData8Bit : PcmData
	{
		// Token: 0x06000012 RID: 18 RVA: 0x0000255C File Offset: 0x0000075C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1123891, XrefRangeEnd = 1123892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PcmData8Bit(int bits, Il2CppStructArray<byte> pcmData, bool isDataInLittleEndianFormat)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PcmData8Bit>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pcmData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDataInLittleEndianFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PcmData8Bit.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000006 RID: 6
		public unsafe override float this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PcmData8Bit.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002654 File Offset: 0x00000854
		// Note: this type is marked as 'beforefieldinit'.
		static PcmData8Bit()
		{
			Il2CppClassPointerStore<PcmData8Bit>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Wave", "PcmData8Bit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PcmData8Bit>.NativeClassPtr);
			PcmData8Bit.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData8Bit>.NativeClassPtr, 100663304);
			PcmData8Bit.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData8Bit>.NativeClassPtr, 100663305);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000026AC File Offset: 0x000008AC
		public PcmData8Bit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0;
	}
}
