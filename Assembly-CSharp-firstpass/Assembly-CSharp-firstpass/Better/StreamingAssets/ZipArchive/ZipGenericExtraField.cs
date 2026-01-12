using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000A8 RID: 168
	public sealed class ZipGenericExtraField : ValueType
	{
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00034DD4 File Offset: 0x00032FD4
		public unsafe ushort Tag
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 927463, RefRangeEnd = 927465, XrefRangeStart = 927463, XrefRangeEnd = 927465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipGenericExtraField.NativeMethodInfoPtr_get_Tag_Public_get_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00034E2C File Offset: 0x0003302C
		public unsafe ushort Size
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipGenericExtraField.NativeMethodInfoPtr_get_Size_Public_get_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00034E84 File Offset: 0x00033084
		public unsafe Il2CppStructArray<byte> Data
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipGenericExtraField.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x00034EE0 File Offset: 0x000330E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040914, XrefRangeEnd = 1040915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryReadBlock(BinaryReader reader, long endExtraField, out ZipGenericExtraField field)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endExtraField;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ZipGenericExtraField.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_Int64_byref_ZipGenericExtraField_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			field = ((intPtr4 == 0) ? null : new ZipGenericExtraField(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00034F7C File Offset: 0x0003317C
		// Note: this type is marked as 'beforefieldinit'.
		static ZipGenericExtraField()
		{
			Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipGenericExtraField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr);
			ZipGenericExtraField.NativeFieldInfoPtr_SizeOfHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, "SizeOfHeader");
			ZipGenericExtraField.NativeFieldInfoPtr__tag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, "_tag");
			ZipGenericExtraField.NativeFieldInfoPtr__size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, "_size");
			ZipGenericExtraField.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, "_data");
			ZipGenericExtraField.NativeMethodInfoPtr_get_Tag_Public_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, 100664475);
			ZipGenericExtraField.NativeMethodInfoPtr_get_Size_Public_get_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, 100664476);
			ZipGenericExtraField.NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, 100664477);
			ZipGenericExtraField.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_Int64_byref_ZipGenericExtraField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr, 100664478);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00002827 File Offset: 0x00000A27
		public ZipGenericExtraField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0003504C File Offset: 0x0003324C
		public ZipGenericExtraField()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZipGenericExtraField>.NativeClassPtr))
		{
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00035060 File Offset: 0x00033260
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x0003507E File Offset: 0x0003327E
		public unsafe static int SizeOfHeader
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipGenericExtraField.NativeFieldInfoPtr_SizeOfHeader, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipGenericExtraField.NativeFieldInfoPtr_SizeOfHeader, (void*)(&value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00035090 File Offset: 0x00033290
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x000350B8 File Offset: 0x000332B8
		public unsafe ushort _tag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__tag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__tag)) = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x000350DC File Offset: 0x000332DC
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00035104 File Offset: 0x00033304
		public unsafe ushort _size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__size)) = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00035128 File Offset: 0x00033328
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x0003515C File Offset: 0x0003335C
		public unsafe Il2CppStructArray<byte> _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipGenericExtraField.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfHeader;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeFieldInfoPtr__tag;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeFieldInfoPtr__size;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_get_Tag_Public_get_UInt16_0;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeMethodInfoPtr_get_Size_Public_get_UInt16_0;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Public_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_Int64_byref_ZipGenericExtraField_0;
	}
}
