using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Serialization;

namespace Il2CppSystem.Data.Common
{
	// Token: 0x020000C7 RID: 199
	public class DataStorage : Object
	{
		// Token: 0x060011DA RID: 4570 RVA: 0x00065810 File Offset: 0x00063A10
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 712044, RefRangeEnd = 712062, XrefRangeStart = 712039, XrefRangeEnd = 712044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataStorage(DataColumn column, Type type, Object defaultValue, StorageType storageType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataStorage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storageType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x000658B8 File Offset: 0x00063AB8
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 712063, RefRangeEnd = 712078, XrefRangeStart = 712062, XrefRangeEnd = 712063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataStorage(DataColumn column, Type type, Object defaultValue, Object nullValue, StorageType storageType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataStorage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storageType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00065978 File Offset: 0x00063B78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 712094, RefRangeEnd = 712099, XrefRangeStart = 712078, XrefRangeEnd = 712094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataStorage(DataColumn column, Type type, Object defaultValue, Object nullValue, bool isICloneable, StorageType storageType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataStorage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isICloneable;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storageType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_Boolean_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00065A48 File Offset: 0x00063C48
		public unsafe DataSetDateTime DateTimeMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_get_DateTimeMode_Internal_get_DataSetDateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x00065A98 File Offset: 0x00063C98
		public unsafe IFormatProvider FormatProvider
		{
			[CallerCount(24)]
			[CachedScanResults(RefRangeStart = 712101, RefRangeEnd = 712125, XrefRangeStart = 712099, XrefRangeEnd = 712101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x00065AF0 File Offset: 0x00063CF0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 712125, RefRangeEnd = 712135, XrefRangeStart = 712125, XrefRangeEnd = 712125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Aggregate(Il2CppStructArray<int> recordNos, AggregateType kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_Aggregate_Public_Virtual_New_Object_Il2CppStructArray_1_Int32_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x00065B7C File Offset: 0x00063D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712135, XrefRangeEnd = 712140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object AggregateCount(Il2CppStructArray<int> recordNos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recordNos);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_AggregateCount_Public_Object_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x00065BEC File Offset: 0x00063DEC
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 712142, RefRangeEnd = 712159, XrefRangeStart = 712140, XrefRangeEnd = 712142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareBits(int recordNo1, int recordNo2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordNo2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_CompareBits_Protected_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x00065C64 File Offset: 0x00063E64
		[CallerCount(0)]
		public unsafe virtual int Compare(int recordNo1, int recordNo2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordNo2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x00065CE4 File Offset: 0x00063EE4
		[CallerCount(0)]
		public unsafe virtual int CompareValueTo(int recordNo1, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_CompareValueTo_Public_Abstract_Virtual_New_Int32_Int32_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00065D6C File Offset: 0x00063F6C
		[CallerCount(0)]
		public unsafe virtual Object ConvertValue(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_ConvertValue_Public_Virtual_New_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x00065DE4 File Offset: 0x00063FE4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 712162, RefRangeEnd = 712168, XrefRangeStart = 712159, XrefRangeEnd = 712162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyBits(int srcRecordNo, int dstRecordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref srcRecordNo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstRecordNo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_CopyBits_Protected_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x00065E4C File Offset: 0x0006404C
		[CallerCount(0)]
		public unsafe virtual void Copy(int recordNo1, int recordNo2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordNo2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_Copy_Public_Abstract_Virtual_New_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00065EC0 File Offset: 0x000640C0
		[CallerCount(0)]
		public unsafe virtual Object Get(int recordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_Object_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x00065F34 File Offset: 0x00064134
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 712169, RefRangeEnd = 712174, XrefRangeStart = 712168, XrefRangeEnd = 712169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetBits(int recordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetBits_Protected_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x00065F9C File Offset: 0x0006419C
		[CallerCount(0)]
		public unsafe virtual int GetStringLength(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_GetStringLength_Public_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0006600C File Offset: 0x0006420C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 712175, RefRangeEnd = 712198, XrefRangeStart = 712174, XrefRangeEnd = 712175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasValue(int recordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_HasValue_Protected_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x00066070 File Offset: 0x00064270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712198, XrefRangeEnd = 712200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsNull(int recordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_IsNull_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x000660E0 File Offset: 0x000642E0
		[CallerCount(0)]
		public unsafe virtual void Set(int recordNo, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_Int32_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00066158 File Offset: 0x00064358
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 712202, RefRangeEnd = 712208, XrefRangeStart = 712200, XrefRangeEnd = 712202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNullBit(int recordNo, bool flag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordNo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_SetNullBit_Protected_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000661C0 File Offset: 0x000643C0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 712215, RefRangeEnd = 712233, XrefRangeStart = 712208, XrefRangeEnd = 712215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetCapacity(int capacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_SetCapacity_Public_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00066220 File Offset: 0x00064420
		[CallerCount(0)]
		public unsafe virtual Object ConvertXmlToObject(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_ConvertXmlToObject_Public_Abstract_Virtual_New_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00066298 File Offset: 0x00064498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712233, XrefRangeEnd = 712234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlAttrib);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_ConvertXmlToObject_Public_Virtual_New_Object_XmlReader_XmlRootAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00066328 File Offset: 0x00064528
		[CallerCount(0)]
		public unsafe virtual string ConvertObjectToXml(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_ConvertObjectToXml_Public_Abstract_Virtual_New_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x00066398 File Offset: 0x00064598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712234, XrefRangeEnd = 712235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ConvertObjectToXml(Object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlAttrib);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_ConvertObjectToXml_Public_Virtual_New_Void_Object_XmlWriter_XmlRootAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x0006642C File Offset: 0x0006462C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712282, RefRangeEnd = 712283, XrefRangeStart = 712235, XrefRangeEnd = 712282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DataStorage CreateStorage(DataColumn column, Type dataType, StorageType typeCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_CreateStorage_Public_Static_DataStorage_DataColumn_Type_StorageType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataStorage>(intPtr3) : null;
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x000664B8 File Offset: 0x000646B8
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 712294, RefRangeEnd = 712328, XrefRangeStart = 712283, XrefRangeEnd = 712294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StorageType GetStorageType(Type dataType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetStorageType_Internal_Static_StorageType_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x00066510 File Offset: 0x00064710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712328, XrefRangeEnd = 712332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetTypeStorage(StorageType storageType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetTypeStorage_Internal_Static_Type_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0006656C File Offset: 0x0006476C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 712336, RefRangeEnd = 712339, XrefRangeStart = 712332, XrefRangeEnd = 712336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTypeCustomType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x000665C4 File Offset: 0x000647C4
		[CallerCount(0)]
		public unsafe static bool IsTypeCustomType(StorageType typeCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x00066618 File Offset: 0x00064818
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 712339, RefRangeEnd = 712342, XrefRangeStart = 712339, XrefRangeEnd = 712339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSqlType(StorageType storageType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref storageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsSqlType_Internal_Static_Boolean_StorageType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0006666C File Offset: 0x0006486C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 712353, RefRangeEnd = 712355, XrefRangeStart = 712342, XrefRangeEnd = 712353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSqlType(Type dataType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsSqlType_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x000666C4 File Offset: 0x000648C4
		[CallerCount(0)]
		public unsafe static bool DetermineIfValueType(StorageType typeCode, Type dataType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_DetermineIfValueType_Private_Static_Boolean_StorageType_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x00066730 File Offset: 0x00064930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712370, RefRangeEnd = 712371, XrefRangeStart = 712355, XrefRangeEnd = 712370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ImplementsInterfaces(StorageType typeCode, Type dataType, out bool sqlType, out bool nullable, out bool xmlSerializable, out bool changeTracking, out bool revertibleChangeTracking)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sqlType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nullable;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &xmlSerializable;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &changeTracking;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &revertibleChangeTracking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_ImplementsInterfaces_Internal_Static_Void_StorageType_Type_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000667F4 File Offset: 0x000649F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 712371, XrefRangeEnd = 712392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Tuple<bool, bool, bool, bool> InspectTypeForInterfaces(Type dataType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_InspectTypeForInterfaces_Private_Static_Tuple_4_Boolean_Boolean_Boolean_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Tuple<bool, bool, bool, bool>>(intPtr3) : null;
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00066854 File Offset: 0x00064A54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 712399, RefRangeEnd = 712401, XrefRangeStart = 712392, XrefRangeEnd = 712399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ImplementsINullableValue(StorageType typeCode, Type dataType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_ImplementsINullableValue_Internal_Static_Boolean_StorageType_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x000668C0 File Offset: 0x00064AC0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 712411, RefRangeEnd = 712426, XrefRangeStart = 712401, XrefRangeEnd = 712411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsObjectNull(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsObjectNull_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00066918 File Offset: 0x00064B18
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 712429, RefRangeEnd = 712438, XrefRangeStart = 712426, XrefRangeEnd = 712429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsObjectSqlNull(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_IsObjectSqlNull_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00066970 File Offset: 0x00064B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712438, RefRangeEnd = 712439, XrefRangeStart = 712438, XrefRangeEnd = 712438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetEmptyStorageInternal(int recordCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetEmptyStorageInternal_Internal_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x000669D8 File Offset: 0x00064BD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712439, RefRangeEnd = 712440, XrefRangeStart = 712439, XrefRangeEnd = 712439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyValueInternal(int record, Object store, BitArray nullbits, int storeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_CopyValueInternal_Internal_Void_Int32_Object_BitArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x00066A70 File Offset: 0x00064C70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712750, RefRangeEnd = 712751, XrefRangeStart = 712440, XrefRangeEnd = 712750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStorageInternal(Object store, BitArray nullbits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_SetStorageInternal_Internal_Void_Object_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x00066AE4 File Offset: 0x00064CE4
		[CallerCount(0)]
		public unsafe virtual Object GetEmptyStorage(int recordCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_GetEmptyStorage_Protected_Abstract_Virtual_New_Object_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x00066B58 File Offset: 0x00064D58
		[CallerCount(0)]
		public unsafe virtual void CopyValue(int record, Object store, BitArray nullbits, int storeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_CopyValue_Protected_Abstract_Virtual_New_Void_Int32_Object_BitArray_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x00066BFC File Offset: 0x00064DFC
		[CallerCount(0)]
		public unsafe virtual void SetStorage(Object store, BitArray nullbits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataStorage.NativeMethodInfoPtr_SetStorage_Protected_Abstract_Virtual_New_Void_Object_BitArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x00066C78 File Offset: 0x00064E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNullStorage(BitArray nullbits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_SetNullStorage_Protected_Void_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00066CD4 File Offset: 0x00064ED4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 712772, RefRangeEnd = 712775, XrefRangeStart = 712751, XrefRangeEnd = 712772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetType(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetType_Internal_Static_Type_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00066D34 File Offset: 0x00064F34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 712780, RefRangeEnd = 712782, XrefRangeStart = 712775, XrefRangeEnd = 712780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetQualifiedName(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataStorage.NativeMethodInfoPtr_GetQualifiedName_Internal_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00066D88 File Offset: 0x00064F88
		// Note: this type is marked as 'beforefieldinit'.
		static DataStorage()
		{
			Il2CppClassPointerStore<DataStorage>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.Common", "DataStorage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataStorage>.NativeClassPtr);
			DataStorage.NativeFieldInfoPtr_s_storageClassType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "s_storageClassType");
			DataStorage.NativeFieldInfoPtr__column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_column");
			DataStorage.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_table");
			DataStorage.NativeFieldInfoPtr__dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_dataType");
			DataStorage.NativeFieldInfoPtr__storageTypeCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_storageTypeCode");
			DataStorage.NativeFieldInfoPtr__dbNullBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_dbNullBits");
			DataStorage.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_defaultValue");
			DataStorage.NativeFieldInfoPtr__nullValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_nullValue");
			DataStorage.NativeFieldInfoPtr__isCloneable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_isCloneable");
			DataStorage.NativeFieldInfoPtr__isCustomDefinedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_isCustomDefinedType");
			DataStorage.NativeFieldInfoPtr__isStringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_isStringType");
			DataStorage.NativeFieldInfoPtr__isValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "_isValueType");
			DataStorage.NativeFieldInfoPtr_s_inspectTypeForInterfaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "s_inspectTypeForInterfaces");
			DataStorage.NativeFieldInfoPtr_s_typeImplementsInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, "s_typeImplementsInterface");
			DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666008);
			DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666009);
			DataStorage.NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666010);
			DataStorage.NativeMethodInfoPtr_get_DateTimeMode_Internal_get_DataSetDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666011);
			DataStorage.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666012);
			DataStorage.NativeMethodInfoPtr_Aggregate_Public_Virtual_New_Object_Il2CppStructArray_1_Int32_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666013);
			DataStorage.NativeMethodInfoPtr_AggregateCount_Public_Object_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666014);
			DataStorage.NativeMethodInfoPtr_CompareBits_Protected_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666015);
			DataStorage.NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666016);
			DataStorage.NativeMethodInfoPtr_CompareValueTo_Public_Abstract_Virtual_New_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666017);
			DataStorage.NativeMethodInfoPtr_ConvertValue_Public_Virtual_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666018);
			DataStorage.NativeMethodInfoPtr_CopyBits_Protected_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666019);
			DataStorage.NativeMethodInfoPtr_Copy_Public_Abstract_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666020);
			DataStorage.NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666021);
			DataStorage.NativeMethodInfoPtr_GetBits_Protected_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666022);
			DataStorage.NativeMethodInfoPtr_GetStringLength_Public_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666023);
			DataStorage.NativeMethodInfoPtr_HasValue_Protected_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666024);
			DataStorage.NativeMethodInfoPtr_IsNull_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666025);
			DataStorage.NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666026);
			DataStorage.NativeMethodInfoPtr_SetNullBit_Protected_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666027);
			DataStorage.NativeMethodInfoPtr_SetCapacity_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666028);
			DataStorage.NativeMethodInfoPtr_ConvertXmlToObject_Public_Abstract_Virtual_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666029);
			DataStorage.NativeMethodInfoPtr_ConvertXmlToObject_Public_Virtual_New_Object_XmlReader_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666030);
			DataStorage.NativeMethodInfoPtr_ConvertObjectToXml_Public_Abstract_Virtual_New_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666031);
			DataStorage.NativeMethodInfoPtr_ConvertObjectToXml_Public_Virtual_New_Void_Object_XmlWriter_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666032);
			DataStorage.NativeMethodInfoPtr_CreateStorage_Public_Static_DataStorage_DataColumn_Type_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666033);
			DataStorage.NativeMethodInfoPtr_GetStorageType_Internal_Static_StorageType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666034);
			DataStorage.NativeMethodInfoPtr_GetTypeStorage_Internal_Static_Type_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666035);
			DataStorage.NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666036);
			DataStorage.NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666037);
			DataStorage.NativeMethodInfoPtr_IsSqlType_Internal_Static_Boolean_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666038);
			DataStorage.NativeMethodInfoPtr_IsSqlType_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666039);
			DataStorage.NativeMethodInfoPtr_DetermineIfValueType_Private_Static_Boolean_StorageType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666040);
			DataStorage.NativeMethodInfoPtr_ImplementsInterfaces_Internal_Static_Void_StorageType_Type_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666041);
			DataStorage.NativeMethodInfoPtr_InspectTypeForInterfaces_Private_Static_Tuple_4_Boolean_Boolean_Boolean_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666042);
			DataStorage.NativeMethodInfoPtr_ImplementsINullableValue_Internal_Static_Boolean_StorageType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666043);
			DataStorage.NativeMethodInfoPtr_IsObjectNull_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666044);
			DataStorage.NativeMethodInfoPtr_IsObjectSqlNull_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666045);
			DataStorage.NativeMethodInfoPtr_GetEmptyStorageInternal_Internal_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666046);
			DataStorage.NativeMethodInfoPtr_CopyValueInternal_Internal_Void_Int32_Object_BitArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666047);
			DataStorage.NativeMethodInfoPtr_SetStorageInternal_Internal_Void_Object_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666048);
			DataStorage.NativeMethodInfoPtr_GetEmptyStorage_Protected_Abstract_Virtual_New_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666049);
			DataStorage.NativeMethodInfoPtr_CopyValue_Protected_Abstract_Virtual_New_Void_Int32_Object_BitArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666050);
			DataStorage.NativeMethodInfoPtr_SetStorage_Protected_Abstract_Virtual_New_Void_Object_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666051);
			DataStorage.NativeMethodInfoPtr_SetNullStorage_Protected_Void_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666052);
			DataStorage.NativeMethodInfoPtr_GetType_Internal_Static_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666053);
			DataStorage.NativeMethodInfoPtr_GetQualifiedName_Internal_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataStorage>.NativeClassPtr, 100666054);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataStorage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600120B RID: 4619 RVA: 0x0006727C File Offset: 0x0006547C
		// (set) Token: 0x0600120C RID: 4620 RVA: 0x000672A7 File Offset: 0x000654A7
		public unsafe static Il2CppReferenceArray<Type> s_storageClassType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataStorage.NativeFieldInfoPtr_s_storageClassType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataStorage.NativeFieldInfoPtr_s_storageClassType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x000672BC File Offset: 0x000654BC
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x000672F0 File Offset: 0x000654F0
		public unsafe DataColumn _column
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__column);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__column), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x00067318 File Offset: 0x00065518
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x0006734C File Offset: 0x0006554C
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x00067374 File Offset: 0x00065574
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x000673A8 File Offset: 0x000655A8
		public unsafe Type _dataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__dataType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__dataType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x000673D0 File Offset: 0x000655D0
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x000673F8 File Offset: 0x000655F8
		public unsafe StorageType _storageTypeCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__storageTypeCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__storageTypeCode)) = value;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0006741C File Offset: 0x0006561C
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x00067450 File Offset: 0x00065650
		public unsafe BitArray _dbNullBits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__dbNullBits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__dbNullBits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x00067478 File Offset: 0x00065678
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x000674AC File Offset: 0x000656AC
		public unsafe Object _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__defaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x000674D4 File Offset: 0x000656D4
		// (set) Token: 0x0600121A RID: 4634 RVA: 0x00067508 File Offset: 0x00065708
		public unsafe Object _nullValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__nullValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__nullValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x00067530 File Offset: 0x00065730
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x00067558 File Offset: 0x00065758
		public unsafe bool _isCloneable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isCloneable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isCloneable)) = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0006757C File Offset: 0x0006577C
		// (set) Token: 0x0600121E RID: 4638 RVA: 0x000675A4 File Offset: 0x000657A4
		public unsafe bool _isCustomDefinedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isCustomDefinedType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isCustomDefinedType)) = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x000675C8 File Offset: 0x000657C8
		// (set) Token: 0x06001220 RID: 4640 RVA: 0x000675F0 File Offset: 0x000657F0
		public unsafe bool _isStringType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isStringType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isStringType)) = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00067614 File Offset: 0x00065814
		// (set) Token: 0x06001222 RID: 4642 RVA: 0x0006763C File Offset: 0x0006583C
		public unsafe bool _isValueType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isValueType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataStorage.NativeFieldInfoPtr__isValueType)) = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x00067660 File Offset: 0x00065860
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x0006768B File Offset: 0x0006588B
		public unsafe static Func<Type, Tuple<bool, bool, bool, bool>> s_inspectTypeForInterfaces
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataStorage.NativeFieldInfoPtr_s_inspectTypeForInterfaces, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, Tuple<bool, bool, bool, bool>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataStorage.NativeFieldInfoPtr_s_inspectTypeForInterfaces, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x000676A0 File Offset: 0x000658A0
		// (set) Token: 0x06001226 RID: 4646 RVA: 0x000676CB File Offset: 0x000658CB
		public unsafe static ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>> s_typeImplementsInterface
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DataStorage.NativeFieldInfoPtr_s_typeImplementsInterface, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<Type, Tuple<bool, bool, bool, bool>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataStorage.NativeFieldInfoPtr_s_typeImplementsInterface, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EE5 RID: 3813
		private static readonly IntPtr NativeFieldInfoPtr_s_storageClassType;

		// Token: 0x04000EE6 RID: 3814
		private static readonly IntPtr NativeFieldInfoPtr__column;

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeFieldInfoPtr__dataType;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeFieldInfoPtr__storageTypeCode;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeFieldInfoPtr__dbNullBits;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x04000EEC RID: 3820
		private static readonly IntPtr NativeFieldInfoPtr__nullValue;

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeFieldInfoPtr__isCloneable;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeFieldInfoPtr__isCustomDefinedType;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeFieldInfoPtr__isStringType;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeFieldInfoPtr__isValueType;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeFieldInfoPtr_s_inspectTypeForInterfaces;

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeFieldInfoPtr_s_typeImplementsInterface;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_StorageType_0;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_StorageType_0;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_DataColumn_Type_Object_Object_Boolean_StorageType_0;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeMode_Internal_get_DataSetDateTime_0;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeMethodInfoPtr_Aggregate_Public_Virtual_New_Object_Il2CppStructArray_1_Int32_AggregateType_0;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeMethodInfoPtr_AggregateCount_Public_Object_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeMethodInfoPtr_CompareBits_Protected_Int32_Int32_Int32_0;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Abstract_Virtual_New_Int32_Int32_Int32_0;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeMethodInfoPtr_CompareValueTo_Public_Abstract_Virtual_New_Int32_Int32_Object_0;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValue_Public_Virtual_New_Object_Object_0;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeMethodInfoPtr_CopyBits_Protected_Void_Int32_Int32_0;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Abstract_Virtual_New_Void_Int32_Int32_0;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Abstract_Virtual_New_Object_Int32_0;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeMethodInfoPtr_GetBits_Protected_Object_Int32_0;

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeMethodInfoPtr_GetStringLength_Public_Virtual_New_Int32_Int32_0;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeMethodInfoPtr_HasValue_Protected_Boolean_Int32_0;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Virtual_New_Boolean_Int32_0;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeMethodInfoPtr_Set_Public_Abstract_Virtual_New_Void_Int32_Object_0;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeMethodInfoPtr_SetNullBit_Protected_Void_Int32_Boolean_0;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeMethodInfoPtr_SetCapacity_Public_Virtual_New_Void_Int32_0;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeMethodInfoPtr_ConvertXmlToObject_Public_Abstract_Virtual_New_Object_String_0;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeMethodInfoPtr_ConvertXmlToObject_Public_Virtual_New_Object_XmlReader_XmlRootAttribute_0;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeMethodInfoPtr_ConvertObjectToXml_Public_Abstract_Virtual_New_String_Object_0;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeMethodInfoPtr_ConvertObjectToXml_Public_Virtual_New_Void_Object_XmlWriter_XmlRootAttribute_0;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeMethodInfoPtr_CreateStorage_Public_Static_DataStorage_DataColumn_Type_StorageType_0;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeMethodInfoPtr_GetStorageType_Internal_Static_StorageType_Type_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeStorage_Internal_Static_Type_StorageType_0;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_Type_0;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeMethodInfoPtr_IsTypeCustomType_Internal_Static_Boolean_StorageType_0;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeMethodInfoPtr_IsSqlType_Internal_Static_Boolean_StorageType_0;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeMethodInfoPtr_IsSqlType_Public_Static_Boolean_Type_0;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr_DetermineIfValueType_Private_Static_Boolean_StorageType_Type_0;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeMethodInfoPtr_ImplementsInterfaces_Internal_Static_Void_StorageType_Type_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_byref_Boolean_0;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeMethodInfoPtr_InspectTypeForInterfaces_Private_Static_Tuple_4_Boolean_Boolean_Boolean_Boolean_Type_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_ImplementsINullableValue_Internal_Static_Boolean_StorageType_Type_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_IsObjectNull_Public_Static_Boolean_Object_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr_IsObjectSqlNull_Public_Static_Boolean_Object_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_GetEmptyStorageInternal_Internal_Object_Int32_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr_CopyValueInternal_Internal_Void_Int32_Object_BitArray_Int32_0;

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_SetStorageInternal_Internal_Void_Object_BitArray_0;

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeMethodInfoPtr_GetEmptyStorage_Protected_Abstract_Virtual_New_Object_Int32_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeMethodInfoPtr_CopyValue_Protected_Abstract_Virtual_New_Void_Int32_Object_BitArray_Int32_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_SetStorage_Protected_Abstract_Virtual_New_Void_Object_BitArray_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_SetNullStorage_Protected_Void_BitArray_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Internal_Static_Type_String_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_GetQualifiedName_Internal_Static_String_Type_0;
	}
}
