using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000091 RID: 145
	public class UniqueConstraint : Constraint
	{
		// Token: 0x06000BB1 RID: 2993 RVA: 0x00044DF8 File Offset: 0x00042FF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697877, RefRangeEnd = 697879, XrefRangeStart = 697866, XrefRangeEnd = 697877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint(DataColumn column)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00044E5C File Offset: 0x0004305C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 697881, RefRangeEnd = 697886, XrefRangeStart = 697879, XrefRangeEnd = 697881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint(string name, Il2CppReferenceArray<DataColumn> columns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00044ED8 File Offset: 0x000430D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697888, RefRangeEnd = 697889, XrefRangeStart = 697886, XrefRangeEnd = 697888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint(Il2CppReferenceArray<DataColumn> columns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00044F3C File Offset: 0x0004313C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697889, XrefRangeEnd = 697892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint(string name, Il2CppStringArray columnNames, bool isPrimaryKey)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columnNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrimaryKey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00044FCC File Offset: 0x000431CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697894, RefRangeEnd = 697895, XrefRangeStart = 697892, XrefRangeEnd = 697894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint(string name, Il2CppReferenceArray<DataColumn> columns, bool isPrimaryKey)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrimaryKey;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0004505C File Offset: 0x0004325C
		public unsafe Il2CppStringArray ColumnNames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 697896, RefRangeEnd = 697897, XrefRangeStart = 697895, XrefRangeEnd = 697896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_get_ColumnNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x000450B4 File Offset: 0x000432B4
		public unsafe Index ConstraintIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_get_ConstraintIndex_Internal_get_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0004510C File Offset: 0x0004330C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697899, RefRangeEnd = 697901, XrefRangeStart = 697897, XrefRangeEnd = 697899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConstraintIndexClear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_ConstraintIndexClear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00045150 File Offset: 0x00043350
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697904, RefRangeEnd = 697906, XrefRangeStart = 697901, XrefRangeEnd = 697904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConstraintIndexInitialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_ConstraintIndexInitialize_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00045194 File Offset: 0x00043394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697906, XrefRangeEnd = 697907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000451E4 File Offset: 0x000433E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NonVirtualCheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00045228 File Offset: 0x00043428
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckCanAddToCollection(ConstraintCollection constraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraints);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0004528C File Offset: 0x0004348C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697907, XrefRangeEnd = 697916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fThrowException;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00045314 File Offset: 0x00043514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697916, XrefRangeEnd = 697917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanEnableConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00045370 File Offset: 0x00043570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697917, XrefRangeEnd = 697937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsConstraintViolated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000453CC File Offset: 0x000435CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697937, XrefRangeEnd = 697951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckConstraint(DataRow row, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00045444 File Offset: 0x00043644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697951, XrefRangeEnd = 697952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ContainsColumn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000454B8 File Offset: 0x000436B8
		[CallerCount(0)]
		public unsafe override Constraint Clone(DataSet destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00045530 File Offset: 0x00043730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697952, XrefRangeEnd = 697992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Constraint Clone(DataSet destination, bool ignorNSforTableLookup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignorNSforTableLookup;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000455BC File Offset: 0x000437BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 698017, RefRangeEnd = 698019, XrefRangeStart = 697992, XrefRangeEnd = 698017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniqueConstraint Clone(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_UniqueConstraint_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniqueConstraint>(intPtr3) : null;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x0004562C File Offset: 0x0004382C
		public unsafe virtual Il2CppReferenceArray<DataColumn> Columns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698019, XrefRangeEnd = 698020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00045690 File Offset: 0x00043890
		public unsafe Il2CppReferenceArray<DataColumn> ColumnsReference
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x000456E8 File Offset: 0x000438E8
		public unsafe bool IsPrimaryKey
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 698020, RefRangeEnd = 698024, XrefRangeStart = 698020, XrefRangeEnd = 698020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_get_IsPrimaryKey_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00045738 File Offset: 0x00043938
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 698029, RefRangeEnd = 698035, XrefRangeStart = 698024, XrefRangeEnd = 698029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Create(string constraintName, Il2CppReferenceArray<DataColumn> columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(constraintName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(columns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000457AC File Offset: 0x000439AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698035, XrefRangeEnd = 698038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object key2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00045820 File Offset: 0x00043A20
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002EE RID: 750
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0004587C File Offset: 0x00043A7C
		public unsafe override bool InCollection
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698038, XrefRangeEnd = 698039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_set_InCollection_Internal_Virtual_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x000458DC File Offset: 0x00043ADC
		public unsafe DataKey Key
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniqueConstraint.NativeMethodInfoPtr_get_Key_Internal_get_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DataKey(intPtr);
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00045928 File Offset: 0x00043B28
		public unsafe override DataTable Table
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 698039, XrefRangeEnd = 698040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UniqueConstraint.NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0004598C File Offset: 0x00043B8C
		// Note: this type is marked as 'beforefieldinit'.
		static UniqueConstraint()
		{
			Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "UniqueConstraint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr);
			UniqueConstraint.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, "_key");
			UniqueConstraint.NativeFieldInfoPtr__constraintIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, "_constraintIndex");
			UniqueConstraint.NativeFieldInfoPtr__bPrimaryKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, "_bPrimaryKey");
			UniqueConstraint.NativeFieldInfoPtr__constraintName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, "_constraintName");
			UniqueConstraint.NativeFieldInfoPtr__columnNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, "_columnNames");
			UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665095);
			UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665096);
			UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665097);
			UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665098);
			UniqueConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665099);
			UniqueConstraint.NativeMethodInfoPtr_get_ColumnNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665100);
			UniqueConstraint.NativeMethodInfoPtr_get_ConstraintIndex_Internal_get_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665101);
			UniqueConstraint.NativeMethodInfoPtr_ConstraintIndexClear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665102);
			UniqueConstraint.NativeMethodInfoPtr_ConstraintIndexInitialize_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665103);
			UniqueConstraint.NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665104);
			UniqueConstraint.NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665105);
			UniqueConstraint.NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665106);
			UniqueConstraint.NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665107);
			UniqueConstraint.NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665108);
			UniqueConstraint.NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665109);
			UniqueConstraint.NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665110);
			UniqueConstraint.NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665111);
			UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665112);
			UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665113);
			UniqueConstraint.NativeMethodInfoPtr_Clone_Internal_UniqueConstraint_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665114);
			UniqueConstraint.NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665115);
			UniqueConstraint.NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665116);
			UniqueConstraint.NativeMethodInfoPtr_get_IsPrimaryKey_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665117);
			UniqueConstraint.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665118);
			UniqueConstraint.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665119);
			UniqueConstraint.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665120);
			UniqueConstraint.NativeMethodInfoPtr_set_InCollection_Internal_Virtual_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665121);
			UniqueConstraint.NativeMethodInfoPtr_get_Key_Internal_get_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665122);
			UniqueConstraint.NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniqueConstraint>.NativeClassPtr, 100665123);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0003A4C8 File Offset: 0x000386C8
		public UniqueConstraint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x00045C64 File Offset: 0x00043E64
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x00045C96 File Offset: 0x00043E96
		public DataKey _key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__key);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__key), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x00045CCC File Offset: 0x00043ECC
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x00045D00 File Offset: 0x00043F00
		public unsafe Index _constraintIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__constraintIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__constraintIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x00045D28 File Offset: 0x00043F28
		// (set) Token: 0x06000BD5 RID: 3029 RVA: 0x00045D50 File Offset: 0x00043F50
		public unsafe bool _bPrimaryKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__bPrimaryKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__bPrimaryKey)) = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x00045D74 File Offset: 0x00043F74
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x00045D9D File Offset: 0x00043F9D
		public unsafe string _constraintName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__constraintName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__constraintName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00045DC4 File Offset: 0x00043FC4
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x00045DF8 File Offset: 0x00043FF8
		public unsafe Il2CppStringArray _columnNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__columnNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniqueConstraint.NativeFieldInfoPtr__columnNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeFieldInfoPtr__key;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeFieldInfoPtr__constraintIndex;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeFieldInfoPtr__bPrimaryKey;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeFieldInfoPtr__constraintName;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeFieldInfoPtr__columnNames;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataColumn_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStringArray_Boolean_0;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Boolean_0;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstraintIndex_Internal_get_Index_0;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeMethodInfoPtr_ConstraintIndexClear_Internal_Void_0;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeMethodInfoPtr_ConstraintIndexInitialize_Internal_Void_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0;

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_UniqueConstraint_DataTable_0;

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPrimaryKey_Public_get_Boolean_0;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_set_InCollection_Internal_Virtual_set_Void_Boolean_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_get_Key_Internal_get_DataKey_0;

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0;
	}
}
