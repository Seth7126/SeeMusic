using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Wave
{
	// Token: 0x02000003 RID: 3
	public class PcmData : Object
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021D4 File Offset: 0x000003D4
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PcmData.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002224 File Offset: 0x00000424
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1123876, RefRangeEnd = 1123881, XrefRangeStart = 1123863, XrefRangeEnd = 1123876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PcmData(int bits, Il2CppStructArray<byte> pcmData, bool isDataInLittleEndianFormat)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PcmData>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PcmData.NativeMethodInfoPtr__ctor_Protected_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000005 RID: 5
		public unsafe virtual float this[int index]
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PcmData.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000231C File Offset: 0x0000051C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1123888, RefRangeEnd = 1123891, XrefRangeStart = 1123881, XrefRangeEnd = 1123888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PcmData Create(int bits, Il2CppStructArray<byte> pcmData, bool isDataInLittleEndianFormat)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PcmData.NativeMethodInfoPtr_Create_Public_Static_PcmData_Int32_Il2CppStructArray_1_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PcmData>(intPtr3) : null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023A0 File Offset: 0x000005A0
		// Note: this type is marked as 'beforefieldinit'.
		static PcmData()
		{
			Il2CppClassPointerStore<PcmData>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Wave", "PcmData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PcmData>.NativeClassPtr);
			PcmData.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PcmData>.NativeClassPtr, "data");
			PcmData.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PcmData>.NativeClassPtr, "bytes");
			PcmData.NativeFieldInfoPtr_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PcmData>.NativeClassPtr, "length");
			PcmData.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData>.NativeClassPtr, 100663300);
			PcmData.NativeMethodInfoPtr__ctor_Protected_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData>.NativeClassPtr, 100663301);
			PcmData.NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData>.NativeClassPtr, 100663302);
			PcmData.NativeMethodInfoPtr_Create_Public_Static_PcmData_Int32_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PcmData>.NativeClassPtr, 100663303);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000245C File Offset: 0x0000065C
		public PcmData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002468 File Offset: 0x00000668
		// (set) Token: 0x0600000D RID: 13 RVA: 0x0000249C File Offset: 0x0000069C
		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000024EC File Offset: 0x000006EC
		public unsafe byte bytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_bytes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_bytes)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002510 File Offset: 0x00000710
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002538 File Offset: 0x00000738
		public unsafe int length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PcmData.NativeFieldInfoPtr_length)) = value;
			}
		}

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_bytes;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_length;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Int32_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Abstract_Virtual_New_get_Single_Int32_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_PcmData_Int32_Il2CppStructArray_1_Byte_Boolean_0;
	}
}
