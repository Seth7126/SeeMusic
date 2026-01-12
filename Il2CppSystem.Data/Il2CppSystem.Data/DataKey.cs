using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200002F RID: 47
	public sealed class DataKey : ValueType
	{
		// Token: 0x06000356 RID: 854 RVA: 0x000166B0 File Offset: 0x000148B0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 683296, RefRangeEnd = 683308, XrefRangeStart = 683260, XrefRangeEnd = 683296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataKey(Il2CppReferenceArray<DataColumn> columns, bool copyColumns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataKey>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref copyColumns;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_DataColumn_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0001672C File Offset: 0x0001492C
		public unsafe Il2CppReferenceArray<DataColumn> ColumnsReference
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00016788 File Offset: 0x00014988
		public unsafe bool HasValue
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 683308, RefRangeEnd = 683324, XrefRangeStart = 683308, XrefRangeEnd = 683308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000167E0 File Offset: 0x000149E0
		public unsafe DataTable Table
		{
			[CallerCount(30)]
			[CachedScanResults(RefRangeStart = 683324, RefRangeEnd = 683354, XrefRangeStart = 683324, XrefRangeEnd = 683324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0001683C File Offset: 0x00014A3C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 683355, RefRangeEnd = 683363, XrefRangeStart = 683354, XrefRangeEnd = 683355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_CheckState_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00016884 File Offset: 0x00014A84
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 683366, RefRangeEnd = 683374, XrefRangeStart = 683363, XrefRangeEnd = 683366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ColumnsEqual(DataKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_ColumnsEqual_Internal_Boolean_DataKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000168F8 File Offset: 0x00014AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683374, XrefRangeEnd = 683377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ColumnsEqual(Il2CppReferenceArray<DataColumn> column1, Il2CppReferenceArray<DataColumn> column2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(column2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_ColumnsEqual_Internal_Static_Boolean_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00016968 File Offset: 0x00014B68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683378, RefRangeEnd = 683380, XrefRangeStart = 683377, XrefRangeEnd = 683378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ContainsColumn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_ContainsColumn_Internal_Boolean_DataColumn_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000169D4 File Offset: 0x00014BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683380, XrefRangeEnd = 683384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00016A2C File Offset: 0x00014C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683384, XrefRangeEnd = 683390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00016A98 File Offset: 0x00014C98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 683391, RefRangeEnd = 683392, XrefRangeStart = 683390, XrefRangeEnd = 683391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(DataKey value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_Equals_Internal_Boolean_DataKey_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00016B0C File Offset: 0x00014D0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 683398, RefRangeEnd = 683403, XrefRangeStart = 683392, XrefRangeEnd = 683398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetColumnNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetColumnNames_Internal_Il2CppStringArray_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00016B68 File Offset: 0x00014D68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 683409, RefRangeEnd = 683413, XrefRangeStart = 683403, XrefRangeEnd = 683409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<IndexField> GetIndexDesc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetIndexDesc_Internal_Il2CppReferenceArray_1_IndexField_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexField>>(intPtr3) : null;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00016BC4 File Offset: 0x00014DC4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 683419, RefRangeEnd = 683426, XrefRangeStart = 683413, XrefRangeEnd = 683419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetKeyValues(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00016C34 File Offset: 0x00014E34
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 683428, RefRangeEnd = 683438, XrefRangeStart = 683426, XrefRangeEnd = 683428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index GetSortIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetSortIndex_Internal_Index_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00016C90 File Offset: 0x00014E90
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 683440, RefRangeEnd = 683445, XrefRangeStart = 683438, XrefRangeEnd = 683440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index GetSortIndex(DataViewRowState recordStates)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordStates;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_GetSortIndex_Internal_Index_DataViewRowState_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00016D00 File Offset: 0x00014F00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 683446, RefRangeEnd = 683449, XrefRangeStart = 683445, XrefRangeEnd = 683446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RecordsEqual(int record1, int record2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_RecordsEqual_Internal_Boolean_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00016D7C File Offset: 0x00014F7C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 683455, RefRangeEnd = 683462, XrefRangeStart = 683449, XrefRangeEnd = 683455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataColumn> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataKey.NativeMethodInfoPtr_ToArray_Internal_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00016DD8 File Offset: 0x00014FD8
		// Note: this type is marked as 'beforefieldinit'.
		static DataKey()
		{
			Il2CppClassPointerStore<DataKey>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataKey");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataKey>.NativeClassPtr);
			DataKey.NativeFieldInfoPtr__columns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataKey>.NativeClassPtr, "_columns");
			DataKey.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663906);
			DataKey.NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663907);
			DataKey.NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663908);
			DataKey.NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663909);
			DataKey.NativeMethodInfoPtr_CheckState_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663910);
			DataKey.NativeMethodInfoPtr_ColumnsEqual_Internal_Boolean_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663911);
			DataKey.NativeMethodInfoPtr_ColumnsEqual_Internal_Static_Boolean_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663912);
			DataKey.NativeMethodInfoPtr_ContainsColumn_Internal_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663913);
			DataKey.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663914);
			DataKey.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663915);
			DataKey.NativeMethodInfoPtr_Equals_Internal_Boolean_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663916);
			DataKey.NativeMethodInfoPtr_GetColumnNames_Internal_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663917);
			DataKey.NativeMethodInfoPtr_GetIndexDesc_Internal_Il2CppReferenceArray_1_IndexField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663918);
			DataKey.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663919);
			DataKey.NativeMethodInfoPtr_GetSortIndex_Internal_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663920);
			DataKey.NativeMethodInfoPtr_GetSortIndex_Internal_Index_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663921);
			DataKey.NativeMethodInfoPtr_RecordsEqual_Internal_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663922);
			DataKey.NativeMethodInfoPtr_ToArray_Internal_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataKey>.NativeClassPtr, 100663923);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000E777 File Offset: 0x0000C977
		public DataKey(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00016F84 File Offset: 0x00015184
		public DataKey()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataKey>.NativeClassPtr))
		{
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00016F98 File Offset: 0x00015198
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00016FCC File Offset: 0x000151CC
		public unsafe Il2CppReferenceArray<DataColumn> _columns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataKey.NativeFieldInfoPtr__columns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataKey.NativeFieldInfoPtr__columns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeFieldInfoPtr__columns;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppReferenceArray_1_DataColumn_Boolean_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValue_Internal_get_Boolean_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_CheckState_Internal_Void_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_ColumnsEqual_Internal_Boolean_DataKey_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_ColumnsEqual_Internal_Static_Boolean_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_ContainsColumn_Internal_Boolean_DataColumn_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Internal_Boolean_DataKey_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnNames_Internal_Il2CppStringArray_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexDesc_Internal_Il2CppReferenceArray_1_IndexField_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_Int32_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_GetSortIndex_Internal_Index_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_GetSortIndex_Internal_Index_DataViewRowState_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_RecordsEqual_Internal_Boolean_Int32_Int32_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Internal_Il2CppReferenceArray_1_DataColumn_0;
	}
}
