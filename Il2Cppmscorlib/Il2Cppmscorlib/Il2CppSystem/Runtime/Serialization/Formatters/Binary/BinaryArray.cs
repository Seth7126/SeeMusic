using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F7 RID: 1271
	public sealed class BinaryArray : Object
	{
		// Token: 0x06003D12 RID: 15634 RVA: 0x0014F7F8 File Offset: 0x0014D9F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryArray.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x0014F844 File Offset: 0x0014DA44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329769, RefRangeEnd = 1329770, XrefRangeStart = 1329768, XrefRangeEnd = 1329769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryArray(BinaryHeaderEnum binaryHeaderEnum)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref binaryHeaderEnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryArray.NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x0014F8A4 File Offset: 0x0014DAA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1329773, RefRangeEnd = 1329776, XrefRangeStart = 1329770, XrefRangeEnd = 1329773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Set(int objectId, int rank, Il2CppStructArray<int> lengthA, Il2CppStructArray<int> lowerBoundA, BinaryTypeEnum binaryTypeEnum, Object typeInformation, BinaryArrayTypeEnum binaryArrayTypeEnum, int assemId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lengthA);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lowerBoundA);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref binaryTypeEnum;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeInformation);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref binaryArrayTypeEnum;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assemId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryArray.NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_BinaryTypeEnum_Object_BinaryArrayTypeEnum_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x0014F98C File Offset: 0x0014DB8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1329785, RefRangeEnd = 1329788, XrefRangeStart = 1329776, XrefRangeEnd = 1329785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(__BinaryWriter sout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sout);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryArray.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x0014F9E8 File Offset: 0x0014DBE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329821, RefRangeEnd = 1329822, XrefRangeStart = 1329788, XrefRangeEnd = 1329821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Read(__BinaryParser input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryArray.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x0014FA44 File Offset: 0x0014DC44
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryArray()
		{
			Il2CppClassPointerStore<BinaryArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "BinaryArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr);
			BinaryArray.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "objectId");
			BinaryArray.NativeFieldInfoPtr_rank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "rank");
			BinaryArray.NativeFieldInfoPtr_lengthA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "lengthA");
			BinaryArray.NativeFieldInfoPtr_lowerBoundA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "lowerBoundA");
			BinaryArray.NativeFieldInfoPtr_binaryTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "binaryTypeEnum");
			BinaryArray.NativeFieldInfoPtr_typeInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "typeInformation");
			BinaryArray.NativeFieldInfoPtr_assemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "assemId");
			BinaryArray.NativeFieldInfoPtr_binaryHeaderEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "binaryHeaderEnum");
			BinaryArray.NativeFieldInfoPtr_binaryArrayTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, "binaryArrayTypeEnum");
			BinaryArray.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, 100671675);
			BinaryArray.NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, 100671676);
			BinaryArray.NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_BinaryTypeEnum_Object_BinaryArrayTypeEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, 100671677);
			BinaryArray.NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, 100671678);
			BinaryArray.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryArray>.NativeClassPtr, 100671679);
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x0000215C File Offset: 0x0000035C
		public BinaryArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x0014FB8C File Offset: 0x0014DD8C
		// (set) Token: 0x06003D1A RID: 15642 RVA: 0x0014FBB4 File Offset: 0x0014DDB4
		public unsafe int objectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_objectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_objectId)) = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003D1B RID: 15643 RVA: 0x0014FBD8 File Offset: 0x0014DDD8
		// (set) Token: 0x06003D1C RID: 15644 RVA: 0x0014FC00 File Offset: 0x0014DE00
		public unsafe int rank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_rank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_rank)) = value;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003D1D RID: 15645 RVA: 0x0014FC24 File Offset: 0x0014DE24
		// (set) Token: 0x06003D1E RID: 15646 RVA: 0x0014FC58 File Offset: 0x0014DE58
		public unsafe Il2CppStructArray<int> lengthA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_lengthA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_lengthA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06003D1F RID: 15647 RVA: 0x0014FC80 File Offset: 0x0014DE80
		// (set) Token: 0x06003D20 RID: 15648 RVA: 0x0014FCB4 File Offset: 0x0014DEB4
		public unsafe Il2CppStructArray<int> lowerBoundA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_lowerBoundA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_lowerBoundA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x0014FCDC File Offset: 0x0014DEDC
		// (set) Token: 0x06003D22 RID: 15650 RVA: 0x0014FD04 File Offset: 0x0014DF04
		public unsafe BinaryTypeEnum binaryTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryTypeEnum)) = value;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06003D23 RID: 15651 RVA: 0x0014FD28 File Offset: 0x0014DF28
		// (set) Token: 0x06003D24 RID: 15652 RVA: 0x0014FD5C File Offset: 0x0014DF5C
		public unsafe Object typeInformation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_typeInformation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_typeInformation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003D25 RID: 15653 RVA: 0x0014FD84 File Offset: 0x0014DF84
		// (set) Token: 0x06003D26 RID: 15654 RVA: 0x0014FDAC File Offset: 0x0014DFAC
		public unsafe int assemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_assemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_assemId)) = value;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x0014FDD0 File Offset: 0x0014DFD0
		// (set) Token: 0x06003D28 RID: 15656 RVA: 0x0014FDF8 File Offset: 0x0014DFF8
		public unsafe BinaryHeaderEnum binaryHeaderEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryHeaderEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryHeaderEnum)) = value;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06003D29 RID: 15657 RVA: 0x0014FE1C File Offset: 0x0014E01C
		// (set) Token: 0x06003D2A RID: 15658 RVA: 0x0014FE44 File Offset: 0x0014E044
		public unsafe BinaryArrayTypeEnum binaryArrayTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryArrayTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryArray.NativeFieldInfoPtr_binaryArrayTypeEnum)) = value;
			}
		}

		// Token: 0x040033EB RID: 13291
		private static readonly IntPtr NativeFieldInfoPtr_objectId;

		// Token: 0x040033EC RID: 13292
		private static readonly IntPtr NativeFieldInfoPtr_rank;

		// Token: 0x040033ED RID: 13293
		private static readonly IntPtr NativeFieldInfoPtr_lengthA;

		// Token: 0x040033EE RID: 13294
		private static readonly IntPtr NativeFieldInfoPtr_lowerBoundA;

		// Token: 0x040033EF RID: 13295
		private static readonly IntPtr NativeFieldInfoPtr_binaryTypeEnum;

		// Token: 0x040033F0 RID: 13296
		private static readonly IntPtr NativeFieldInfoPtr_typeInformation;

		// Token: 0x040033F1 RID: 13297
		private static readonly IntPtr NativeFieldInfoPtr_assemId;

		// Token: 0x040033F2 RID: 13298
		private static readonly IntPtr NativeFieldInfoPtr_binaryHeaderEnum;

		// Token: 0x040033F3 RID: 13299
		private static readonly IntPtr NativeFieldInfoPtr_binaryArrayTypeEnum;

		// Token: 0x040033F4 RID: 13300
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040033F5 RID: 13301
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_BinaryHeaderEnum_0;

		// Token: 0x040033F6 RID: 13302
		private static readonly IntPtr NativeMethodInfoPtr_Set_Internal_Void_Int32_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_BinaryTypeEnum_Object_BinaryArrayTypeEnum_Int32_0;

		// Token: 0x040033F7 RID: 13303
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Final_New_Void___BinaryWriter_0;

		// Token: 0x040033F8 RID: 13304
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Void___BinaryParser_0;
	}
}
