using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000070 RID: 112
	public class ForeignKeyConstraint : Constraint
	{
		// Token: 0x0600099A RID: 2458 RVA: 0x00039010 File Offset: 0x00037210
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695278, RefRangeEnd = 695279, XrefRangeStart = 695276, XrefRangeEnd = 695278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraint(Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0003908C File Offset: 0x0003728C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 695281, RefRangeEnd = 695284, XrefRangeStart = 695279, XrefRangeEnd = 695281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraint(string constraintName, Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(constraintName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00039120 File Offset: 0x00037320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695284, XrefRangeEnd = 695289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraint(string constraintName, string parentTableName, Il2CppStringArray parentColumnNames, Il2CppStringArray childColumnNames, AcceptRejectRule acceptRejectRule, Rule deleteRule, Rule updateRule)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(constraintName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(parentTableName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumnNames);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumnNames);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptRejectRule;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deleteRule;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateRule;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_String_Il2CppStringArray_Il2CppStringArray_AcceptRejectRule_Rule_Rule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x00039204 File Offset: 0x00037404
		public unsafe DataKey ChildKey
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 695290, RefRangeEnd = 695291, XrefRangeStart = 695289, XrefRangeEnd = 695290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DataKey(intPtr);
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x00039250 File Offset: 0x00037450
		public unsafe virtual Il2CppReferenceArray<DataColumn> Columns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695291, XrefRangeEnd = 695293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000392B4 File Offset: 0x000374B4
		public unsafe override DataTable Table
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695293, XrefRangeEnd = 695295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00039318 File Offset: 0x00037518
		public unsafe Il2CppStringArray ParentColumnNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695295, XrefRangeEnd = 695296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00039370 File Offset: 0x00037570
		public unsafe Il2CppStringArray ChildColumnNames
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695296, XrefRangeEnd = 695297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000393C8 File Offset: 0x000375C8
		[CallerCount(0)]
		public unsafe override void CheckCanAddToCollection(ConstraintCollection constraints)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraints);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0003942C File Offset: 0x0003762C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000394B4 File Offset: 0x000376B4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 695302, RefRangeEnd = 695307, XrefRangeStart = 695297, XrefRangeEnd = 695302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyNull(Il2CppReferenceArray<Object> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_IsKeyNull_Internal_Boolean_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0003951C File Offset: 0x0003771C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695307, XrefRangeEnd = 695366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsConstraintViolated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00039578 File Offset: 0x00037778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695366, XrefRangeEnd = 695398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanEnableConstraint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000395D4 File Offset: 0x000377D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695398, XrefRangeEnd = 695410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CascadeCommit(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CascadeCommit_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00039630 File Offset: 0x00037830
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695448, RefRangeEnd = 695449, XrefRangeStart = 695410, XrefRangeEnd = 695448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CascadeDelete(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CascadeDelete_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0003968C File Offset: 0x0003788C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695467, RefRangeEnd = 695468, XrefRangeStart = 695449, XrefRangeEnd = 695467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CascadeRollback(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CascadeRollback_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000396E8 File Offset: 0x000378E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695505, RefRangeEnd = 695506, XrefRangeStart = 695468, XrefRangeEnd = 695505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CascadeUpdate(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CascadeUpdate_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00039744 File Offset: 0x00037944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695506, RefRangeEnd = 695507, XrefRangeStart = 695506, XrefRangeEnd = 695506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckCanClearParentTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanClearParentTable_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x000397A0 File Offset: 0x000379A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695510, RefRangeEnd = 695511, XrefRangeStart = 695507, XrefRangeEnd = 695510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckCanRemoveParentRow(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanRemoveParentRow_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x000397FC File Offset: 0x000379FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 695532, RefRangeEnd = 695533, XrefRangeStart = 695511, XrefRangeEnd = 695532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckCascade(DataRow row, DataRowAction action)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_CheckCascade_Internal_Void_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00039868 File Offset: 0x00037A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695533, XrefRangeEnd = 695552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckConstraint(DataRow childRow, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(childRow);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000398E0 File Offset: 0x00037AE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 695568, RefRangeEnd = 695570, XrefRangeStart = 695552, XrefRangeEnd = 695568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NonVirtualCheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00039924 File Offset: 0x00037B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695570, XrefRangeEnd = 695571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00039974 File Offset: 0x00037B74
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x000399D0 File Offset: 0x00037BD0
		public unsafe virtual AcceptRejectRule AcceptRejectRule
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695571, XrefRangeEnd = 695572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_AcceptRejectRule_Public_Virtual_New_get_AcceptRejectRule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_set_AcceptRejectRule_Public_Virtual_New_set_Void_AcceptRejectRule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00039A30 File Offset: 0x00037C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695572, XrefRangeEnd = 695573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ContainsColumn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00039AA4 File Offset: 0x00037CA4
		[CallerCount(0)]
		public unsafe override Constraint Clone(DataSet destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00039B1C File Offset: 0x00037D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695573, XrefRangeEnd = 695624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Constraint>(intPtr3) : null;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00039BA8 File Offset: 0x00037DA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 695656, RefRangeEnd = 695658, XrefRangeStart = 695624, XrefRangeEnd = 695656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ForeignKeyConstraint Clone(DataTable destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_ForeignKeyConstraint_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ForeignKeyConstraint>(intPtr3) : null;
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00039C18 File Offset: 0x00037E18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 695666, RefRangeEnd = 695669, XrefRangeStart = 695658, XrefRangeEnd = 695666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Create(string relationName, Il2CppReferenceArray<DataColumn> parentColumns, Il2CppReferenceArray<DataColumn> childColumns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(relationName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentColumns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00039CA4 File Offset: 0x00037EA4
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00039D00 File Offset: 0x00037F00
		public unsafe virtual Rule DeleteRule
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695669, XrefRangeEnd = 695670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_DeleteRule_Public_Virtual_New_get_Rule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_set_DeleteRule_Public_Virtual_New_set_Void_Rule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00039D60 File Offset: 0x00037F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695670, XrefRangeEnd = 695678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00039DD4 File Offset: 0x00037FD4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 520955, RefRangeEnd = 520966, XrefRangeStart = 520955, XrefRangeEnd = 520966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00039E30 File Offset: 0x00038030
		public unsafe virtual Il2CppReferenceArray<DataColumn> RelatedColumns
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695678, XrefRangeEnd = 695680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00039E94 File Offset: 0x00038094
		public unsafe Il2CppReferenceArray<DataColumn> RelatedColumnsReference
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 695681, RefRangeEnd = 695692, XrefRangeStart = 695680, XrefRangeEnd = 695681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00039EEC File Offset: 0x000380EC
		public unsafe DataKey ParentKey
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 695681, RefRangeEnd = 695692, XrefRangeStart = 695681, XrefRangeEnd = 695692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DataKey(intPtr);
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00039F38 File Offset: 0x00038138
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 695694, RefRangeEnd = 695696, XrefRangeStart = 695692, XrefRangeEnd = 695694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRelation FindParentRelation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ForeignKeyConstraint.NativeMethodInfoPtr_FindParentRelation_Internal_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRelation>(intPtr3) : null;
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00039F90 File Offset: 0x00038190
		public unsafe virtual DataTable RelatedTable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695696, XrefRangeEnd = 695698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedTable_Public_Virtual_New_get_DataTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00039FF4 File Offset: 0x000381F4
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x0003A050 File Offset: 0x00038250
		public unsafe virtual Rule UpdateRule
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 695698, XrefRangeEnd = 695699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_get_UpdateRule_Public_Virtual_New_get_Rule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ForeignKeyConstraint.NativeMethodInfoPtr_set_UpdateRule_Public_Virtual_New_set_Void_Rule_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0003A0B0 File Offset: 0x000382B0
		// Note: this type is marked as 'beforefieldinit'.
		static ForeignKeyConstraint()
		{
			Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ForeignKeyConstraint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr);
			ForeignKeyConstraint.NativeFieldInfoPtr__deleteRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_deleteRule");
			ForeignKeyConstraint.NativeFieldInfoPtr__updateRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_updateRule");
			ForeignKeyConstraint.NativeFieldInfoPtr__acceptRejectRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_acceptRejectRule");
			ForeignKeyConstraint.NativeFieldInfoPtr__childKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_childKey");
			ForeignKeyConstraint.NativeFieldInfoPtr__parentKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_parentKey");
			ForeignKeyConstraint.NativeFieldInfoPtr__constraintName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_constraintName");
			ForeignKeyConstraint.NativeFieldInfoPtr__parentColumnNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_parentColumnNames");
			ForeignKeyConstraint.NativeFieldInfoPtr__childColumnNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_childColumnNames");
			ForeignKeyConstraint.NativeFieldInfoPtr__parentTableName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, "_parentTableName");
			ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664812);
			ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664813);
			ForeignKeyConstraint.NativeMethodInfoPtr__ctor_Public_Void_String_String_Il2CppStringArray_Il2CppStringArray_AcceptRejectRule_Rule_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664814);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664815);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664816);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664817);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664818);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664819);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664820);
			ForeignKeyConstraint.NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664821);
			ForeignKeyConstraint.NativeMethodInfoPtr_IsKeyNull_Internal_Boolean_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664822);
			ForeignKeyConstraint.NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664823);
			ForeignKeyConstraint.NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664824);
			ForeignKeyConstraint.NativeMethodInfoPtr_CascadeCommit_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664825);
			ForeignKeyConstraint.NativeMethodInfoPtr_CascadeDelete_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664826);
			ForeignKeyConstraint.NativeMethodInfoPtr_CascadeRollback_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664827);
			ForeignKeyConstraint.NativeMethodInfoPtr_CascadeUpdate_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664828);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanClearParentTable_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664829);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckCanRemoveParentRow_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664830);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckCascade_Internal_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664831);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664832);
			ForeignKeyConstraint.NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664833);
			ForeignKeyConstraint.NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664834);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_AcceptRejectRule_Public_Virtual_New_get_AcceptRejectRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664835);
			ForeignKeyConstraint.NativeMethodInfoPtr_set_AcceptRejectRule_Public_Virtual_New_set_Void_AcceptRejectRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664836);
			ForeignKeyConstraint.NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664837);
			ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664838);
			ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664839);
			ForeignKeyConstraint.NativeMethodInfoPtr_Clone_Internal_ForeignKeyConstraint_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664840);
			ForeignKeyConstraint.NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664841);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_DeleteRule_Public_Virtual_New_get_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664842);
			ForeignKeyConstraint.NativeMethodInfoPtr_set_DeleteRule_Public_Virtual_New_set_Void_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664843);
			ForeignKeyConstraint.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664844);
			ForeignKeyConstraint.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664845);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664846);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664847);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664848);
			ForeignKeyConstraint.NativeMethodInfoPtr_FindParentRelation_Internal_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664849);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_RelatedTable_Public_Virtual_New_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664850);
			ForeignKeyConstraint.NativeMethodInfoPtr_get_UpdateRule_Public_Virtual_New_get_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664851);
			ForeignKeyConstraint.NativeMethodInfoPtr_set_UpdateRule_Public_Virtual_New_set_Void_Rule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ForeignKeyConstraint>.NativeClassPtr, 100664852);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0003A4C8 File Offset: 0x000386C8
		public ForeignKeyConstraint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x0003A4D4 File Offset: 0x000386D4
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0003A4FC File Offset: 0x000386FC
		public unsafe Rule _deleteRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__deleteRule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__deleteRule)) = value;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0003A520 File Offset: 0x00038720
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0003A548 File Offset: 0x00038748
		public unsafe Rule _updateRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__updateRule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__updateRule)) = value;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0003A56C File Offset: 0x0003876C
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x0003A594 File Offset: 0x00038794
		public unsafe AcceptRejectRule _acceptRejectRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__acceptRejectRule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__acceptRejectRule)) = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x0003A5B8 File Offset: 0x000387B8
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x0003A5EA File Offset: 0x000387EA
		public DataKey _childKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__childKey);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__childKey), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x0003A620 File Offset: 0x00038820
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x0003A652 File Offset: 0x00038852
		public DataKey _parentKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentKey);
				return new DataKey(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DataKey>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentKey), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DataKey>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x0003A688 File Offset: 0x00038888
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0003A6B1 File Offset: 0x000388B1
		public unsafe string _constraintName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__constraintName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__constraintName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0003A6D8 File Offset: 0x000388D8
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0003A70C File Offset: 0x0003890C
		public unsafe Il2CppStringArray _parentColumnNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentColumnNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentColumnNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0003A734 File Offset: 0x00038934
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x0003A768 File Offset: 0x00038968
		public unsafe Il2CppStringArray _childColumnNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__childColumnNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__childColumnNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0003A790 File Offset: 0x00038990
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0003A7B9 File Offset: 0x000389B9
		public unsafe string _parentTableName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentTableName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ForeignKeyConstraint.NativeFieldInfoPtr__parentTableName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr__deleteRule;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeFieldInfoPtr__updateRule;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeFieldInfoPtr__acceptRejectRule;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeFieldInfoPtr__childKey;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeFieldInfoPtr__parentKey;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeFieldInfoPtr__constraintName;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeFieldInfoPtr__parentColumnNames;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeFieldInfoPtr__childColumnNames;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeFieldInfoPtr__parentTableName;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_Il2CppStringArray_Il2CppStringArray_AcceptRejectRule_Rule_Rule_0;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildKey_Internal_get_DataKey_0;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr_get_Columns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Public_Virtual_get_DataTable_0;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentColumnNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildColumnNames_Internal_get_Il2CppStringArray_0;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanAddToCollection_Internal_Virtual_Void_ConstraintCollection_0;

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeMethodInfoPtr_CanBeRemovedFromCollection_Internal_Virtual_Boolean_ConstraintCollection_Boolean_0;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyNull_Internal_Boolean_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeMethodInfoPtr_IsConstraintViolated_Internal_Virtual_Boolean_0;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeMethodInfoPtr_CanEnableConstraint_Internal_Virtual_Boolean_0;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeMethodInfoPtr_CascadeCommit_Internal_Void_DataRow_0;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeMethodInfoPtr_CascadeDelete_Internal_Void_DataRow_0;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeMethodInfoPtr_CascadeRollback_Internal_Void_DataRow_0;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeMethodInfoPtr_CascadeUpdate_Internal_Void_DataRow_0;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanClearParentTable_Internal_Void_DataTable_0;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanRemoveParentRow_Internal_Void_DataRow_0;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeMethodInfoPtr_CheckCascade_Internal_Void_DataRow_DataRowAction_0;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeMethodInfoPtr_CheckConstraint_Internal_Virtual_Void_DataRow_DataRowAction_0;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeMethodInfoPtr_NonVirtualCheckState_Private_Void_0;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeMethodInfoPtr_CheckState_Internal_Virtual_Void_0;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeMethodInfoPtr_get_AcceptRejectRule_Public_Virtual_New_get_AcceptRejectRule_0;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeMethodInfoPtr_set_AcceptRejectRule_Public_Virtual_New_set_Void_AcceptRejectRule_0;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr_ContainsColumn_Internal_Virtual_Boolean_DataColumn_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_Constraint_DataSet_Boolean_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_ForeignKeyConstraint_DataTable_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_Create_Private_Void_String_Il2CppReferenceArray_1_DataColumn_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_get_DeleteRule_Public_Virtual_New_get_Rule_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_set_DeleteRule_Public_Virtual_New_set_Void_Rule_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_get_RelatedColumns_Public_Virtual_New_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_get_RelatedColumnsReference_Internal_get_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentKey_Internal_get_DataKey_0;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeMethodInfoPtr_FindParentRelation_Internal_DataRelation_0;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeMethodInfoPtr_get_RelatedTable_Public_Virtual_New_get_DataTable_0;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateRule_Public_Virtual_New_get_Rule_0;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeMethodInfoPtr_set_UpdateRule_Public_Virtual_New_set_Void_Rule_0;
	}
}
