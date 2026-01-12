using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.ComponentModel;

namespace Il2CppSystem.Data
{
	// Token: 0x02000030 RID: 48
	public class DataRelation : Object
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00016FF4 File Offset: 0x000151F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683496, RefRangeEnd = 683498, XrefRangeStart = 683462, XrefRangeEnd = 683496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation(string relationName, DataColumn parentColumn, DataColumn childColumn, bool createConstraints)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumn);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumn);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createConstraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_DataColumn_DataColumn_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0001709C File Offset: 0x0001529C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 683499, RefRangeEnd = 683500, XrefRangeStart = 683498, XrefRangeEnd = 683499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation(string relationName, Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00017130 File Offset: 0x00015330
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 683508, RefRangeEnd = 683513, XrefRangeStart = 683500, XrefRangeEnd = 683508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation(string relationName, Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns, bool createConstraints)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createConstraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x000171D8 File Offset: 0x000153D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683513, XrefRangeEnd = 683525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation(string relationName, string parentTableName, string childTableName, Il2CppStringArray parentColumnNames, Il2CppStringArray childColumnNames, bool nested)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentTableName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(childTableName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumnNames);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumnNames);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x000172B0 File Offset: 0x000154B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683525, XrefRangeEnd = 683539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation(string relationName, string parentTableName, string parentTableNamespace, string childTableName, string childTableNamespace, Il2CppStringArray parentColumnNames, Il2CppStringArray childColumnNames, bool nested)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRelation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentTableName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentTableNamespace);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(childTableName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(childTableNamespace);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumnNames);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumnNames);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000173B8 File Offset: 0x000155B8
		public unsafe virtual Il2CppReferenceArray<DataColumn> ChildColumns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683539, XrefRangeEnd = 683541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ChildColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0001741C File Offset: 0x0001561C
		public unsafe Il2CppReferenceArray<DataColumn> ChildColumnsReference
		{
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 683542, RefRangeEnd = 683581, XrefRangeStart = 683541, XrefRangeEnd = 683542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ChildColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00017474 File Offset: 0x00015674
		public unsafe DataKey ChildKey
		{
			[CallerCount(39)]
			[CachedScanResults(RefRangeStart = 683542, RefRangeEnd = 683581, XrefRangeStart = 683542, XrefRangeEnd = 683581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DataKey(intPtr);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000174C0 File Offset: 0x000156C0
		public unsafe virtual DataTable ChildTable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683581, XrefRangeEnd = 683582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ChildTable_Public_Virtual_New_get_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00017524 File Offset: 0x00015724
		public unsafe virtual DataSet DataSet
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683582, XrefRangeEnd = 683583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_DataSet_Public_Virtual_New_get_DataSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr3) : null;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00017588 File Offset: 0x00015788
		public unsafe Il2CppStringArray ParentColumnNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 683584, RefRangeEnd = 683586, XrefRangeStart = 683583, XrefRangeEnd = 683584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000175E0 File Offset: 0x000157E0
		public unsafe Il2CppStringArray ChildColumnNames
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 683587, RefRangeEnd = 683589, XrefRangeStart = 683586, XrefRangeEnd = 683587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00017638 File Offset: 0x00015838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 683594, RefRangeEnd = 683595, XrefRangeStart = 683589, XrefRangeEnd = 683594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsKeyNull(Il2CppReferenceArray<Object> values)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_IsKeyNull_Private_Static_Boolean_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00017690 File Offset: 0x00015890
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 683604, RefRangeEnd = 683607, XrefRangeStart = 683595, XrefRangeEnd = 683604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<DataRow> GetChildRows(DataKey parentKey, DataKey childKey, DataRow parentRow, DataRowVersion version)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parentKey));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(childKey));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentRow);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_GetChildRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001773C File Offset: 0x0001593C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683616, RefRangeEnd = 683618, XrefRangeStart = 683607, XrefRangeEnd = 683616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<DataRow> GetParentRows(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parentKey));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(childKey));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childRow);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_GetParentRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000177E8 File Offset: 0x000159E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 683628, RefRangeEnd = 683631, XrefRangeStart = 683618, XrefRangeEnd = 683628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DataRow GetParentRow(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(parentKey));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(childKey));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childRow);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_GetParentRow_Internal_Static_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00017894 File Offset: 0x00015A94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683632, RefRangeEnd = 683634, XrefRangeStart = 683631, XrefRangeEnd = 683632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDataSet(DataSet dataSet)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataSet);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000178F0 File Offset: 0x00015AF0
		public unsafe virtual Il2CppReferenceArray<DataColumn> ParentColumns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683634, XrefRangeEnd = 683636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ParentColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00017954 File Offset: 0x00015B54
		public unsafe Il2CppReferenceArray<DataColumn> ParentColumnsReference
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ParentColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000179AC File Offset: 0x00015BAC
		public unsafe DataKey ParentKey
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 683637, RefRangeEnd = 683671, XrefRangeStart = 683636, XrefRangeEnd = 683637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DataKey(intPtr);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000381 RID: 897 RVA: 0x000179F8 File Offset: 0x00015BF8
		public unsafe virtual DataTable ParentTable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683671, XrefRangeEnd = 683672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ParentTable_Public_Virtual_New_get_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00017A5C File Offset: 0x00015C5C
		public unsafe virtual string RelationName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683672, XrefRangeEnd = 683673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_RelationName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00017AB4 File Offset: 0x00015CB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683694, RefRangeEnd = 683696, XrefRangeStart = 683673, XrefRangeEnd = 683694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNamespaceValidityForNestedRelations(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00017B10 File Offset: 0x00015D10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683726, RefRangeEnd = 683728, XrefRangeStart = 683696, XrefRangeEnd = 683726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNestedRelations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_CheckNestedRelations_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00017B54 File Offset: 0x00015D54
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00017BB0 File Offset: 0x00015DB0
		public unsafe virtual bool Nested
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683728, XrefRangeEnd = 683729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_Nested_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683729, XrefRangeEnd = 683842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_set_Nested_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00017C10 File Offset: 0x00015E10
		public unsafe virtual UniqueConstraint ParentKeyConstraint
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683842, XrefRangeEnd = 683843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ParentKeyConstraint_Public_Virtual_New_get_UniqueConstraint_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniqueConstraint>(intPtr3) : null;
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00017C74 File Offset: 0x00015E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParentKeyConstraint(UniqueConstraint value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_SetParentKeyConstraint_Internal_Void_UniqueConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00017CD0 File Offset: 0x00015ED0
		public unsafe virtual ForeignKeyConstraint ChildKeyConstraint
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683843, XrefRangeEnd = 683844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_get_ChildKeyConstraint_Public_Virtual_New_get_ForeignKeyConstraint_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ForeignKeyConstraint>(intPtr3) : null;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00017D34 File Offset: 0x00015F34
		public unsafe PropertyCollection ExtendedProperties
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 683849, RefRangeEnd = 683855, XrefRangeStart = 683844, XrefRangeEnd = 683849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00017D8C File Offset: 0x00015F8C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00017DDC File Offset: 0x00015FDC
		public unsafe bool CheckMultipleNested
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_CheckMultipleNested_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_set_CheckMultipleNested_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00017E30 File Offset: 0x00016030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetChildKeyConstraint(ForeignKeyConstraint value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_SetChildKeyConstraint_Internal_Void_ForeignKeyConstraint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00017E8C File Offset: 0x0001608C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 683869, RefRangeEnd = 683873, XrefRangeStart = 683855, XrefRangeEnd = 683869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_CheckState_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00017ED0 File Offset: 0x000160D0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 683881, RefRangeEnd = 683901, XrefRangeStart = 683873, XrefRangeEnd = 683881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckStateForProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_CheckStateForProperty_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00017F14 File Offset: 0x00016114
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683928, RefRangeEnd = 683930, XrefRangeStart = 683901, XrefRangeEnd = 683928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Create(string relationName, Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns, bool createConstraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createConstraints;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00017FB0 File Offset: 0x000161B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 683987, RefRangeEnd = 683989, XrefRangeStart = 683930, XrefRangeEnd = 683987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation Clone(DataSet destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_Clone_Internal_DataRelation_DataSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00018020 File Offset: 0x00016220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683989, XrefRangeEnd = 683998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_OnPropertyChanging_FamOrAssem_Void_PropertyChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001807C File Offset: 0x0001627C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 683998, XrefRangeEnd = 684011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaisePropertyChanging(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000180D8 File Offset: 0x000162D8
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataRelation.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00018130 File Offset: 0x00016330
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684039, RefRangeEnd = 684041, XrefRangeStart = 684011, XrefRangeEnd = 684039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateMultipleNestedRelations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_ValidateMultipleNestedRelations_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00018174 File Offset: 0x00016374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684062, RefRangeEnd = 684063, XrefRangeStart = 684041, XrefRangeEnd = 684062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAutoGenerated(DataColumn col)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(col);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000397 RID: 919 RVA: 0x000181DC File Offset: 0x000163DC
		public unsafe int ObjectID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRelation.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001822C File Offset: 0x0001642C
		// Note: this type is marked as 'beforefieldinit'.
		static DataRelation()
		{
			Il2CppClassPointerStore<DataRelation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRelation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRelation>.NativeClassPtr);
			DataRelation.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_dataSet");
			DataRelation.NativeFieldInfoPtr__extendedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_extendedProperties");
			DataRelation.NativeFieldInfoPtr__relationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_relationName");
			DataRelation.NativeFieldInfoPtr__childKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_childKey");
			DataRelation.NativeFieldInfoPtr__parentKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_parentKey");
			DataRelation.NativeFieldInfoPtr__parentKeyConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_parentKeyConstraint");
			DataRelation.NativeFieldInfoPtr__childKeyConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_childKeyConstraint");
			DataRelation.NativeFieldInfoPtr__parentColumnNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_parentColumnNames");
			DataRelation.NativeFieldInfoPtr__childColumnNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_childColumnNames");
			DataRelation.NativeFieldInfoPtr__parentTableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_parentTableName");
			DataRelation.NativeFieldInfoPtr__childTableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_childTableName");
			DataRelation.NativeFieldInfoPtr__parentTableNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_parentTableNamespace");
			DataRelation.NativeFieldInfoPtr__childTableNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_childTableNamespace");
			DataRelation.NativeFieldInfoPtr__nested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_nested");
			DataRelation.NativeFieldInfoPtr__createConstraints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_createConstraints");
			DataRelation.NativeFieldInfoPtr__checkMultipleNested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_checkMultipleNested");
			DataRelation.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "s_objectTypeCount");
			DataRelation.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "_objectID");
			DataRelation.NativeFieldInfoPtr_PropertyChanging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, "PropertyChanging");
			DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_DataColumn_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663924);
			DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663925);
			DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663926);
			DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663927);
			DataRelation.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663928);
			DataRelation.NativeMethodInfoPtr_get_ChildColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663929);
			DataRelation.NativeMethodInfoPtr_get_ChildColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663930);
			DataRelation.NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663931);
			DataRelation.NativeMethodInfoPtr_get_ChildTable_Public_Virtual_New_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663932);
			DataRelation.NativeMethodInfoPtr_get_DataSet_Public_Virtual_New_get_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663933);
			DataRelation.NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663934);
			DataRelation.NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663935);
			DataRelation.NativeMethodInfoPtr_IsKeyNull_Private_Static_Boolean_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663936);
			DataRelation.NativeMethodInfoPtr_GetChildRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663937);
			DataRelation.NativeMethodInfoPtr_GetParentRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663938);
			DataRelation.NativeMethodInfoPtr_GetParentRow_Internal_Static_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663939);
			DataRelation.NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663940);
			DataRelation.NativeMethodInfoPtr_get_ParentColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663941);
			DataRelation.NativeMethodInfoPtr_get_ParentColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663942);
			DataRelation.NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663943);
			DataRelation.NativeMethodInfoPtr_get_ParentTable_Public_Virtual_New_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663944);
			DataRelation.NativeMethodInfoPtr_get_RelationName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663945);
			DataRelation.NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663946);
			DataRelation.NativeMethodInfoPtr_CheckNestedRelations_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663947);
			DataRelation.NativeMethodInfoPtr_get_Nested_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663948);
			DataRelation.NativeMethodInfoPtr_set_Nested_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663949);
			DataRelation.NativeMethodInfoPtr_get_ParentKeyConstraint_Public_Virtual_New_get_UniqueConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663950);
			DataRelation.NativeMethodInfoPtr_SetParentKeyConstraint_Internal_Void_UniqueConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663951);
			DataRelation.NativeMethodInfoPtr_get_ChildKeyConstraint_Public_Virtual_New_get_ForeignKeyConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663952);
			DataRelation.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663953);
			DataRelation.NativeMethodInfoPtr_get_CheckMultipleNested_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663954);
			DataRelation.NativeMethodInfoPtr_set_CheckMultipleNested_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663955);
			DataRelation.NativeMethodInfoPtr_SetChildKeyConstraint_Internal_Void_ForeignKeyConstraint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663956);
			DataRelation.NativeMethodInfoPtr_CheckState_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663957);
			DataRelation.NativeMethodInfoPtr_CheckStateForProperty_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663958);
			DataRelation.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663959);
			DataRelation.NativeMethodInfoPtr_Clone_Internal_DataRelation_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663960);
			DataRelation.NativeMethodInfoPtr_OnPropertyChanging_FamOrAssem_Void_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663961);
			DataRelation.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663962);
			DataRelation.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663963);
			DataRelation.NativeMethodInfoPtr_ValidateMultipleNestedRelations_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663964);
			DataRelation.NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663965);
			DataRelation.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRelation>.NativeClassPtr, 100663966);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataRelation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00018734 File Offset: 0x00016934
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00018768 File Offset: 0x00016968
		public unsafe DataSet _dataSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__dataSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00018790 File Offset: 0x00016990
		// (set) Token: 0x0600039D RID: 925 RVA: 0x000187C4 File Offset: 0x000169C4
		public unsafe PropertyCollection _extendedProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__extendedProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__extendedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600039E RID: 926 RVA: 0x000187EC File Offset: 0x000169EC
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00018815 File Offset: 0x00016A15
		public unsafe string _relationName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__relationName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__relationName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0001883C File Offset: 0x00016A3C
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x0001886E File Offset: 0x00016A6E
		public DataKey _childKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childKey);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childKey), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000188A4 File Offset: 0x00016AA4
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x000188D6 File Offset: 0x00016AD6
		public DataKey _parentKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentKey);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentKey), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0001890C File Offset: 0x00016B0C
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00018940 File Offset: 0x00016B40
		public unsafe UniqueConstraint _parentKeyConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentKeyConstraint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniqueConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentKeyConstraint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00018968 File Offset: 0x00016B68
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0001899C File Offset: 0x00016B9C
		public unsafe ForeignKeyConstraint _childKeyConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childKeyConstraint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ForeignKeyConstraint>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childKeyConstraint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x000189C4 File Offset: 0x00016BC4
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x000189F8 File Offset: 0x00016BF8
		public unsafe Il2CppStringArray _parentColumnNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentColumnNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentColumnNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00018A20 File Offset: 0x00016C20
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00018A54 File Offset: 0x00016C54
		public unsafe Il2CppStringArray _childColumnNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childColumnNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childColumnNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00018A7C File Offset: 0x00016C7C
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00018AA5 File Offset: 0x00016CA5
		public unsafe string _parentTableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentTableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentTableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00018ACC File Offset: 0x00016CCC
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00018AF5 File Offset: 0x00016CF5
		public unsafe string _childTableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childTableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childTableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00018B1C File Offset: 0x00016D1C
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00018B45 File Offset: 0x00016D45
		public unsafe string _parentTableNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentTableNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__parentTableNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00018B6C File Offset: 0x00016D6C
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00018B95 File Offset: 0x00016D95
		public unsafe string _childTableNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childTableNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__childTableNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00018BBC File Offset: 0x00016DBC
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00018BE4 File Offset: 0x00016DE4
		public unsafe bool _nested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__nested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__nested)) = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00018C08 File Offset: 0x00016E08
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00018C30 File Offset: 0x00016E30
		public unsafe bool _createConstraints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__createConstraints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__createConstraints)) = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00018C54 File Offset: 0x00016E54
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00018C7C File Offset: 0x00016E7C
		public unsafe bool _checkMultipleNested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__checkMultipleNested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__checkMultipleNested)) = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00018CA0 File Offset: 0x00016EA0
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00018CBE File Offset: 0x00016EBE
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataRelation.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataRelation.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00018CD0 File Offset: 0x00016ED0
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00018CF8 File Offset: 0x00016EF8
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00018D1C File Offset: 0x00016F1C
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00018D50 File Offset: 0x00016F50
		public unsafe PropertyChangedEventHandler PropertyChanging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr_PropertyChanging);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRelation.NativeFieldInfoPtr_PropertyChanging), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr__dataSet;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr__extendedProperties;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr__relationName;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr__childKey;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr__parentKey;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr__parentKeyConstraint;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr__childKeyConstraint;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr__parentColumnNames;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr__childColumnNames;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr__parentTableName;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr__childTableName;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr__parentTableNamespace;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr__childTableNamespace;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr__nested;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr__createConstraints;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr__checkMultipleNested;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeFieldInfoPtr_PropertyChanging;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_DataColumn_DataColumn_Boolean_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_String_Il2CppStringArray_Il2CppStringArray_Boolean_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildTable_Public_Virtual_New_get_DataTable_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_get_DataSet_Public_Virtual_New_get_DataSet_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyNull_Private_Static_Boolean_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_GetChildRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRows_Internal_Static_Il2CppReferenceArray_1_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRow_Internal_Static_DataRow_DataKey_DataKey_DataRow_DataRowVersion_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_SetDataSet_Internal_Void_DataSet_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentTable_Public_Virtual_New_get_DataTable_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_get_RelationName_Public_Virtual_New_get_String_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_CheckNamespaceValidityForNestedRelations_Internal_Void_String_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_CheckNestedRelations_Internal_Void_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_get_Nested_Public_Virtual_New_get_Boolean_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_set_Nested_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentKeyConstraint_Public_Virtual_New_get_UniqueConstraint_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_SetParentKeyConstraint_Internal_Void_UniqueConstraint_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildKeyConstraint_Public_Virtual_New_get_ForeignKeyConstraint_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckMultipleNested_Internal_get_Boolean_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_set_CheckMultipleNested_Internal_set_Void_Boolean_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_SetChildKeyConstraint_Internal_Void_ForeignKeyConstraint_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_CheckState_Internal_Void_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_CheckStateForProperty_Protected_Void_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_Boolean_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_DataRelation_DataSet_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanging_FamOrAssem_Void_PropertyChangedEventArgs_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_ValidateMultipleNestedRelations_Internal_Void_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_IsAutoGenerated_Private_Boolean_DataColumn_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;
	}
}
