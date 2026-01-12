using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AudioSynthesis.Wave
{
	// Token: 0x02000007 RID: 7
	public class PcmData32Bit : PcmData
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002958 File Offset: 0x00000B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PcmData32Bit(int bits, Il2CppStructArray<byte> pcmData, bool isDataInLittleEndianFormat)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PcmData32Bit>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PcmData32Bit.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000009 RID: 9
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PcmData32Bit.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A50 File Offset: 0x00000C50
		// Note: this type is marked as 'beforefieldinit'.
		static PcmData32Bit()
		{
			Il2CppClassPointerStore<PcmData32Bit>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Wave", "PcmData32Bit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PcmData32Bit>.NativeClassPtr);
			PcmData32Bit.NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData32Bit>.NativeClassPtr, 100663310);
			PcmData32Bit.NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData32Bit>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000026AC File Offset: 0x000008AC
		public PcmData32Bit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_get_Single_Int32_0;
	}
}
