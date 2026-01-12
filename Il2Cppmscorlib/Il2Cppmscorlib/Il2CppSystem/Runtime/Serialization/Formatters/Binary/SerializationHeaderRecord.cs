using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EB RID: 1259
	public sealed class SerializationHeaderRecord : Object
	{
		// Token: 0x06003C62 RID: 15458 RVA: 0x0014CB90 File Offset: 0x0014AD90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1057230, RefRangeEnd = 1057232, XrefRangeStart = 1057230, XrefRangeEnd = 1057232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationHeaderRecord()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x0014CBDC File Offset: 0x0014ADDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329566, RefRangeEnd = 1329568, XrefRangeStart = 1329565, XrefRangeEnd = 1329566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationHeaderRecord(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref majorVersion;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minorVersion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x0014CC88 File Offset: 0x0014AE88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329574, RefRangeEnd = 1329576, XrefRangeStart = 1329568, XrefRangeEnd = 1329574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x0014CCE4 File Offset: 0x0014AEE4
		[CallerCount(0)]
		public unsafe static int GetInt32(Il2CppStructArray<byte> buffer, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr_GetInt32_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x0014CD50 File Offset: 0x0014AF50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329578, RefRangeEnd = 1329580, XrefRangeStart = 1329576, XrefRangeEnd = 1329578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x0014CDAC File Offset: 0x0014AFAC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dump()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationHeaderRecord.NativeMethodInfoPtr_Dump_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x0014CDF0 File Offset: 0x0014AFF0
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationHeaderRecord()
		{
			Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "SerializationHeaderRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr);
			SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMajorVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "binaryFormatterMajorVersion");
			SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMinorVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "binaryFormatterMinorVersion");
			SerializationHeaderRecord.NativeFieldInfoPtr_binaryHeaderEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "binaryHeaderEnum");
			SerializationHeaderRecord.NativeFieldInfoPtr_topId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "topId");
			SerializationHeaderRecord.NativeFieldInfoPtr_headerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "headerId");
			SerializationHeaderRecord.NativeFieldInfoPtr_majorVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "majorVersion");
			SerializationHeaderRecord.NativeFieldInfoPtr_minorVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, "minorVersion");
			SerializationHeaderRecord.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671622);
			SerializationHeaderRecord.NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671623);
			SerializationHeaderRecord.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671624);
			SerializationHeaderRecord.NativeMethodInfoPtr_GetInt32_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671625);
			SerializationHeaderRecord.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671626);
			SerializationHeaderRecord.NativeMethodInfoPtr_Dump_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationHeaderRecord>.NativeClassPtr, 100671627);
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationHeaderRecord(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x0014CF24 File Offset: 0x0014B124
		// (set) Token: 0x06003C6B RID: 15467 RVA: 0x0014CF4C File Offset: 0x0014B14C
		public unsafe int binaryFormatterMajorVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMajorVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMajorVersion)) = value;
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x0014CF70 File Offset: 0x0014B170
		// (set) Token: 0x06003C6D RID: 15469 RVA: 0x0014CF98 File Offset: 0x0014B198
		public unsafe int binaryFormatterMinorVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMinorVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryFormatterMinorVersion)) = value;
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x0014CFBC File Offset: 0x0014B1BC
		// (set) Token: 0x06003C6F RID: 15471 RVA: 0x0014CFE4 File Offset: 0x0014B1E4
		public unsafe BinaryHeaderEnum binaryHeaderEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryHeaderEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_binaryHeaderEnum)) = value;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003C70 RID: 15472 RVA: 0x0014D008 File Offset: 0x0014B208
		// (set) Token: 0x06003C71 RID: 15473 RVA: 0x0014D030 File Offset: 0x0014B230
		public unsafe int topId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_topId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_topId)) = value;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x0014D054 File Offset: 0x0014B254
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x0014D07C File Offset: 0x0014B27C
		public unsafe int headerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_headerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_headerId)) = value;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x0014D0A0 File Offset: 0x0014B2A0
		// (set) Token: 0x06003C75 RID: 15477 RVA: 0x0014D0C8 File Offset: 0x0014B2C8
		public unsafe int majorVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_majorVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_majorVersion)) = value;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x0014D0EC File Offset: 0x0014B2EC
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x0014D114 File Offset: 0x0014B314
		public unsafe int minorVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_minorVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationHeaderRecord.NativeFieldInfoPtr_minorVersion)) = value;
			}
		}

		// Token: 0x04003385 RID: 13189
		private static readonly IntPtr NativeFieldInfoPtr_binaryFormatterMajorVersion;

		// Token: 0x04003386 RID: 13190
		private static readonly IntPtr NativeFieldInfoPtr_binaryFormatterMinorVersion;

		// Token: 0x04003387 RID: 13191
		private static readonly IntPtr NativeFieldInfoPtr_binaryHeaderEnum;

		// Token: 0x04003388 RID: 13192
		private static readonly IntPtr NativeFieldInfoPtr_topId;

		// Token: 0x04003389 RID: 13193
		private static readonly IntPtr NativeFieldInfoPtr_headerId;

		// Token: 0x0400338A RID: 13194
		private static readonly IntPtr NativeFieldInfoPtr_majorVersion;

		// Token: 0x0400338B RID: 13195
		private static readonly IntPtr NativeFieldInfoPtr_minorVersion;

		// Token: 0x0400338C RID: 13196
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400338D RID: 13197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400338E RID: 13198
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x0400338F RID: 13199
		private static readonly IntPtr NativeMethodInfoPtr_GetInt32_Private_Static_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04003390 RID: 13200
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;

		// Token: 0x04003391 RID: 13201
		private static readonly IntPtr NativeMethodInfoPtr_Dump_Public_Void_0;
	}
}
