using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Data
{
	// Token: 0x02000087 RID: 135
	public sealed class Index : Object
	{
		// Token: 0x06000AE6 RID: 2790 RVA: 0x0004067C File Offset: 0x0003E87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696735, XrefRangeEnd = 696736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index(DataTable table, Il2CppReferenceArray<IndexField> indexFields, DataViewRowState recordStates, IFilter rowFilter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexFields);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr__ctor_Public_Void_DataTable_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00040724 File Offset: 0x0003E924
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696744, RefRangeEnd = 696745, XrefRangeStart = 696736, XrefRangeEnd = 696744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index(DataTable table, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparison);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr__ctor_Public_Void_DataTable_Comparison_1_DataRow_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000407CC File Offset: 0x0003E9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696745, XrefRangeEnd = 696752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<IndexField> GetAllFields(DataColumnCollection columns)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetAllFields_Private_Static_Il2CppReferenceArray_1_IndexField_DataColumnCollection_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexField>>(intPtr3) : null;
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0004082C File Offset: 0x0003EA2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696805, RefRangeEnd = 696807, XrefRangeStart = 696752, XrefRangeEnd = 696805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Index(DataTable table, Il2CppReferenceArray<IndexField> indexFields, Comparison<DataRow> comparison, DataViewRowState recordStates, IFilter rowFilter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexFields);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparison);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr__ctor_Private_Void_DataTable_Il2CppReferenceArray_1_IndexField_Comparison_1_DataRow_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000408EC File Offset: 0x0003EAEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696808, RefRangeEnd = 696809, XrefRangeStart = 696807, XrefRangeEnd = 696808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equal(Il2CppReferenceArray<IndexField> indexDesc, DataViewRowState recordStates, IFilter rowFilter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indexDesc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recordStates;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowFilter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_Equal_Public_Boolean_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x00040980 File Offset: 0x0003EB80
		public unsafe bool HasRemoteAggregate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_HasRemoteAggregate_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x000409D0 File Offset: 0x0003EBD0
		public unsafe int ObjectID
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00040A20 File Offset: 0x0003EC20
		public unsafe DataViewRowState RecordStates
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_RecordStates_Public_get_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00040A70 File Offset: 0x0003EC70
		public unsafe IFilter RowFilter
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 696813, RefRangeEnd = 696818, XrefRangeStart = 696809, XrefRangeEnd = 696813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_RowFilter_Public_get_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFilter>(intPtr3) : null;
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00040AC8 File Offset: 0x0003ECC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 696822, RefRangeEnd = 696825, XrefRangeStart = 696818, XrefRangeEnd = 696822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRecord(int recordIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetRecord_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00040B2C File Offset: 0x0003ED2C
		public unsafe bool HasDuplicates
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696825, XrefRangeEnd = 696829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x00040B7C File Offset: 0x0003ED7C
		public unsafe int RecordCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_RecordCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00040BCC File Offset: 0x0003EDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696829, XrefRangeEnd = 696831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AcceptRecord(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00040C30 File Offset: 0x0003EE30
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 696845, RefRangeEnd = 696850, XrefRangeStart = 696831, XrefRangeEnd = 696845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AcceptRecord(int record, IFilter filter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00040CAC File Offset: 0x0003EEAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696854, RefRangeEnd = 696855, XrefRangeStart = 696850, XrefRangeEnd = 696854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ListChangedAdd(DataViewListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_ListChangedAdd_Internal_Void_DataViewListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00040D08 File Offset: 0x0003EF08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696859, RefRangeEnd = 696860, XrefRangeStart = 696855, XrefRangeEnd = 696859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ListChangedRemove(DataViewListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_ListChangedRemove_Internal_Void_DataViewListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00040D64 File Offset: 0x0003EF64
		public unsafe int RefCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_RefCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00040DB4 File Offset: 0x0003EFB4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 696877, RefRangeEnd = 696882, XrefRangeStart = 696860, XrefRangeEnd = 696877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_AddRef_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00040DF8 File Offset: 0x0003EFF8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 696899, RefRangeEnd = 696913, XrefRangeStart = 696882, XrefRangeEnd = 696899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RemoveRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_RemoveRef_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00040E48 File Offset: 0x0003F048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696922, RefRangeEnd = 696923, XrefRangeStart = 696913, XrefRangeEnd = 696922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyChangeAction(int record, int action, int changeRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_ApplyChangeAction_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00040EC4 File Offset: 0x0003F0C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696926, RefRangeEnd = 696928, XrefRangeStart = 696923, XrefRangeEnd = 696926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckUnique()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_CheckUnique_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x00040F14 File Offset: 0x0003F114
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 696931, RefRangeEnd = 696936, XrefRangeStart = 696928, XrefRangeEnd = 696931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareRecords(int record1, int record2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_CompareRecords_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00040F8C File Offset: 0x0003F18C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696936, XrefRangeEnd = 696938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareDataRows(int record1, int record2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_CompareDataRows_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00041004 File Offset: 0x0003F204
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696942, RefRangeEnd = 696943, XrefRangeStart = 696938, XrefRangeEnd = 696942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareDuplicateRecords(int record1, int record2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_CompareDuplicateRecords_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0004107C File Offset: 0x0003F27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696943, XrefRangeEnd = 696945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareRecordToKey(int record1, Il2CppReferenceArray<Object> vals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vals);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_CompareRecordToKey_Private_Int32_Int32_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000410F8 File Offset: 0x0003F2F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696946, RefRangeEnd = 696947, XrefRangeStart = 696945, XrefRangeEnd = 696946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRecordFromIndex(int recordIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_DeleteRecordFromIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0004114C File Offset: 0x0003F34C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696947, XrefRangeEnd = 696948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRecord(int recordIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x000411A0 File Offset: 0x0003F3A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 696962, RefRangeEnd = 696965, XrefRangeStart = 696948, XrefRangeEnd = 696962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRecord(int recordIndex, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00041208 File Offset: 0x0003F408
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 696968, RefRangeEnd = 696971, XrefRangeStart = 696965, XrefRangeEnd = 696968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RBTree<int>.RBTreeEnumerator GetEnumerator(int startIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetEnumerator_Public_RBTreeEnumerator_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RBTree<int>.RBTreeEnumerator(intPtr);
			}
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00041268 File Offset: 0x0003F468
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 696975, RefRangeEnd = 696979, XrefRangeStart = 696971, XrefRangeEnd = 696975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndex(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x000412CC File Offset: 0x0003F4CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696986, RefRangeEnd = 696988, XrefRangeStart = 696979, XrefRangeEnd = 696986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndex(int record, int changeRecord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetIndex_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x00041344 File Offset: 0x0003F544
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 697002, RefRangeEnd = 697005, XrefRangeStart = 696988, XrefRangeEnd = 697002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetUniqueKeyValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetUniqueKeyValues_Public_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0004139C File Offset: 0x0003F59C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697017, RefRangeEnd = 697019, XrefRangeStart = 697005, XrefRangeEnd = 697017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNodeByKey(Object originalKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(originalKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FindNodeByKey_Private_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00041404 File Offset: 0x0003F604
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 697038, RefRangeEnd = 697054, XrefRangeStart = 697019, XrefRangeEnd = 697038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNodeByKeys(Il2CppReferenceArray<Object> originalKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(originalKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FindNodeByKeys_Private_Int32_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0004146C File Offset: 0x0003F66C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697054, XrefRangeEnd = 697065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNodeByKeyRecord(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FindNodeByKeyRecord_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000414D0 File Offset: 0x0003F6D0
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 697077, RefRangeEnd = 697093, XrefRangeStart = 697065, XrefRangeEnd = 697077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Range GetRangeFromNode(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetRangeFromNode_Private_Range_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00041534 File Offset: 0x0003F734
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697095, RefRangeEnd = 697096, XrefRangeStart = 697093, XrefRangeEnd = 697095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Range FindRecords(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FindRecords_Public_Range_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0004159C File Offset: 0x0003F79C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 697098, RefRangeEnd = 697101, XrefRangeStart = 697096, XrefRangeEnd = 697098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Range FindRecords(Il2CppReferenceArray<Object> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FindRecords_Public_Range_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00041604 File Offset: 0x0003F804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697119, RefRangeEnd = 697120, XrefRangeStart = 697101, XrefRangeEnd = 697119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FireResetEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_FireResetEvent_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00041648 File Offset: 0x0003F848
		[CallerCount(0)]
		public unsafe int GetChangeAction(DataViewRowState oldState, DataViewRowState newState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetChangeAction_Private_Int32_DataViewRowState_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x000416C0 File Offset: 0x0003F8C0
		[CallerCount(0)]
		public unsafe static int GetReplaceAction(DataViewRowState oldState)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetReplaceAction_Private_Static_Int32_DataViewRowState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x00041714 File Offset: 0x0003F914
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697123, RefRangeEnd = 697125, XrefRangeStart = 697120, XrefRangeEnd = 697123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetRow(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetRow_Public_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0004177C File Offset: 0x0003F97C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697128, RefRangeEnd = 697130, XrefRangeStart = 697125, XrefRangeEnd = 697128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetRows(Il2CppReferenceArray<Object> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000417EC File Offset: 0x0003F9EC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 697142, RefRangeEnd = 697155, XrefRangeStart = 697130, XrefRangeEnd = 697142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetRows(Range range)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref range;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Range_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00041854 File Offset: 0x0003FA54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697191, RefRangeEnd = 697193, XrefRangeStart = 697155, XrefRangeEnd = 697191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitRecords(IFilter filter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(filter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_InitRecords_Private_Void_IFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x000418B0 File Offset: 0x0003FAB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697196, RefRangeEnd = 697198, XrefRangeStart = 697193, XrefRangeEnd = 697196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InsertRecordToIndex(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_InsertRecordToIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00041914 File Offset: 0x0003FB14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697215, RefRangeEnd = 697217, XrefRangeStart = 697198, XrefRangeEnd = 697215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InsertRecord(int record, bool fireEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fireEvent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_InsertRecord_Private_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0004198C File Offset: 0x0003FB8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697218, RefRangeEnd = 697219, XrefRangeStart = 697217, XrefRangeEnd = 697218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyInIndex(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x000419F4 File Offset: 0x0003FBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697219, XrefRangeEnd = 697220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyInIndex(Il2CppReferenceArray<Object> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00041A5C File Offset: 0x0003FC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697220, XrefRangeEnd = 697231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsKeyRecordInIndex(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_IsKeyRecordInIndex_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00041AC0 File Offset: 0x0003FCC0
		public unsafe bool DoListChanged
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697231, XrefRangeEnd = 697235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_DoListChanged_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00041B10 File Offset: 0x0003FD10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697244, RefRangeEnd = 697246, XrefRangeStart = 697235, XrefRangeEnd = 697244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnListChanged(ListChangedType changedType, int newIndex, int oldIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00041B8C File Offset: 0x0003FD8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697255, RefRangeEnd = 697257, XrefRangeStart = 697246, XrefRangeEnd = 697255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnListChanged(ListChangedType changedType, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00041BF4 File Offset: 0x0003FDF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 697284, RefRangeEnd = 697288, XrefRangeStart = 697257, XrefRangeEnd = 697284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnListChanged(ListChangedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00041C50 File Offset: 0x0003FE50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 697302, RefRangeEnd = 697305, XrefRangeStart = 697288, XrefRangeEnd = 697302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaintainDataView(ListChangedType changedType, int record, bool trackAddRemove)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref changedType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackAddRemove;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_MaintainDataView_Private_Void_ListChangedType_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x00041CCC File Offset: 0x0003FECC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 697335, RefRangeEnd = 697341, XrefRangeStart = 697305, XrefRangeEnd = 697335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x00041D10 File Offset: 0x0003FF10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697358, RefRangeEnd = 697359, XrefRangeStart = 697341, XrefRangeEnd = 697358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordChanged(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x00041D64 File Offset: 0x0003FF64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697369, RefRangeEnd = 697370, XrefRangeStart = 697359, XrefRangeEnd = 697369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordChanged(int oldIndex, int newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00041DCC File Offset: 0x0003FFCC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 697382, RefRangeEnd = 697385, XrefRangeStart = 697370, XrefRangeEnd = 697382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordStateChanged(int record, DataViewRowState oldState, DataViewRowState newState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldState;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x00041E48 File Offset: 0x00040048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697408, RefRangeEnd = 697409, XrefRangeStart = 697385, XrefRangeEnd = 697408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordStateChanged(int oldRecord, DataViewRowState oldOldState, DataViewRowState oldNewState, int newRecord, DataViewRowState newOldState, DataViewRowState newNewState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldRecord;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldOldState;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref oldNewState;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newRecord;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newOldState;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newNewState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00041EFC File Offset: 0x000400FC
		public unsafe DataTable Table
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x00041F54 File Offset: 0x00040154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697430, RefRangeEnd = 697432, XrefRangeStart = 697409, XrefRangeEnd = 697430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUniqueKeyValues(List<Il2CppReferenceArray<Object>> list, int curNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref curNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.NativeMethodInfoPtr_GetUniqueKeyValues_Private_Void_List_1_Il2CppReferenceArray_1_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x00041FC0 File Offset: 0x000401C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697432, XrefRangeEnd = 697434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfReference<T>(List<T> list, T item) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = item;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Index.MethodInfoStoreGeneric_IndexOfReference_Internal_Static_Int32_List_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00042070 File Offset: 0x00040270
		// Note: this type is marked as 'beforefieldinit'.
		static Index()
		{
			Il2CppClassPointerStore<Index>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "Index");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Index>.NativeClassPtr);
			Index.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_table");
			Index.NativeFieldInfoPtr__indexFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_indexFields");
			Index.NativeFieldInfoPtr__comparison = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_comparison");
			Index.NativeFieldInfoPtr__recordStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_recordStates");
			Index.NativeFieldInfoPtr__rowFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_rowFilter");
			Index.NativeFieldInfoPtr__records = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_records");
			Index.NativeFieldInfoPtr__recordCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_recordCount");
			Index.NativeFieldInfoPtr__refCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_refCount");
			Index.NativeFieldInfoPtr__listeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_listeners");
			Index.NativeFieldInfoPtr__suspendEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_suspendEvents");
			Index.NativeFieldInfoPtr__isSharable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_isSharable");
			Index.NativeFieldInfoPtr__hasRemoteAggregate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_hasRemoteAggregate");
			Index.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "s_objectTypeCount");
			Index.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index>.NativeClassPtr, "_objectID");
			Index.NativeMethodInfoPtr__ctor_Public_Void_DataTable_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664989);
			Index.NativeMethodInfoPtr__ctor_Public_Void_DataTable_Comparison_1_DataRow_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664990);
			Index.NativeMethodInfoPtr_GetAllFields_Private_Static_Il2CppReferenceArray_1_IndexField_DataColumnCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664991);
			Index.NativeMethodInfoPtr__ctor_Private_Void_DataTable_Il2CppReferenceArray_1_IndexField_Comparison_1_DataRow_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664992);
			Index.NativeMethodInfoPtr_Equal_Public_Boolean_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664993);
			Index.NativeMethodInfoPtr_get_HasRemoteAggregate_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664994);
			Index.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664995);
			Index.NativeMethodInfoPtr_get_RecordStates_Public_get_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664996);
			Index.NativeMethodInfoPtr_get_RowFilter_Public_get_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664997);
			Index.NativeMethodInfoPtr_GetRecord_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664998);
			Index.NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100664999);
			Index.NativeMethodInfoPtr_get_RecordCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665000);
			Index.NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665001);
			Index.NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665002);
			Index.NativeMethodInfoPtr_ListChangedAdd_Internal_Void_DataViewListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665003);
			Index.NativeMethodInfoPtr_ListChangedRemove_Internal_Void_DataViewListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665004);
			Index.NativeMethodInfoPtr_get_RefCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665005);
			Index.NativeMethodInfoPtr_AddRef_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665006);
			Index.NativeMethodInfoPtr_RemoveRef_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665007);
			Index.NativeMethodInfoPtr_ApplyChangeAction_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665008);
			Index.NativeMethodInfoPtr_CheckUnique_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665009);
			Index.NativeMethodInfoPtr_CompareRecords_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665010);
			Index.NativeMethodInfoPtr_CompareDataRows_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665011);
			Index.NativeMethodInfoPtr_CompareDuplicateRecords_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665012);
			Index.NativeMethodInfoPtr_CompareRecordToKey_Private_Int32_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665013);
			Index.NativeMethodInfoPtr_DeleteRecordFromIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665014);
			Index.NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665015);
			Index.NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665016);
			Index.NativeMethodInfoPtr_GetEnumerator_Public_RBTreeEnumerator_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665017);
			Index.NativeMethodInfoPtr_GetIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665018);
			Index.NativeMethodInfoPtr_GetIndex_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665019);
			Index.NativeMethodInfoPtr_GetUniqueKeyValues_Public_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665020);
			Index.NativeMethodInfoPtr_FindNodeByKey_Private_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665021);
			Index.NativeMethodInfoPtr_FindNodeByKeys_Private_Int32_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665022);
			Index.NativeMethodInfoPtr_FindNodeByKeyRecord_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665023);
			Index.NativeMethodInfoPtr_GetRangeFromNode_Private_Range_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665024);
			Index.NativeMethodInfoPtr_FindRecords_Public_Range_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665025);
			Index.NativeMethodInfoPtr_FindRecords_Public_Range_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665026);
			Index.NativeMethodInfoPtr_FireResetEvent_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665027);
			Index.NativeMethodInfoPtr_GetChangeAction_Private_Int32_DataViewRowState_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665028);
			Index.NativeMethodInfoPtr_GetReplaceAction_Private_Static_Int32_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665029);
			Index.NativeMethodInfoPtr_GetRow_Public_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665030);
			Index.NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665031);
			Index.NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Range_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665032);
			Index.NativeMethodInfoPtr_InitRecords_Private_Void_IFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665033);
			Index.NativeMethodInfoPtr_InsertRecordToIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665034);
			Index.NativeMethodInfoPtr_InsertRecord_Private_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665035);
			Index.NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665036);
			Index.NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665037);
			Index.NativeMethodInfoPtr_IsKeyRecordInIndex_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665038);
			Index.NativeMethodInfoPtr_get_DoListChanged_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665039);
			Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665040);
			Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665041);
			Index.NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665042);
			Index.NativeMethodInfoPtr_MaintainDataView_Private_Void_ListChangedType_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665043);
			Index.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665044);
			Index.NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665045);
			Index.NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665046);
			Index.NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665047);
			Index.NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665048);
			Index.NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665049);
			Index.NativeMethodInfoPtr_GetUniqueKeyValues_Private_Void_List_1_Il2CppReferenceArray_1_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665050);
			Index.NativeMethodInfoPtr_IndexOfReference_Internal_Static_Int32_List_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index>.NativeClassPtr, 100665051);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x000022B0 File Offset: 0x000004B0
		public Index(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x000426A4 File Offset: 0x000408A4
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x000426D8 File Offset: 0x000408D8
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00042700 File Offset: 0x00040900
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00042734 File Offset: 0x00040934
		public unsafe Il2CppReferenceArray<IndexField> _indexFields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__indexFields);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IndexField>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__indexFields), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0004275C File Offset: 0x0004095C
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00042790 File Offset: 0x00040990
		public unsafe Comparison<DataRow> _comparison
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__comparison);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<DataRow>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__comparison), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x000427B8 File Offset: 0x000409B8
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x000427E0 File Offset: 0x000409E0
		public unsafe DataViewRowState _recordStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__recordStates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__recordStates)) = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00042804 File Offset: 0x00040A04
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00042838 File Offset: 0x00040A38
		public unsafe WeakReference _rowFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__rowFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__rowFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00042860 File Offset: 0x00040A60
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00042894 File Offset: 0x00040A94
		public unsafe Index.IndexTree _records
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__records);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index.IndexTree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__records), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x000428BC File Offset: 0x00040ABC
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x000428E4 File Offset: 0x00040AE4
		public unsafe int _recordCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__recordCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__recordCount)) = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00042908 File Offset: 0x00040B08
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00042930 File Offset: 0x00040B30
		public unsafe int _refCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__refCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__refCount)) = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00042954 File Offset: 0x00040B54
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00042988 File Offset: 0x00040B88
		public unsafe Listeners<DataViewListener> _listeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__listeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Listeners<DataViewListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__listeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x000429B0 File Offset: 0x00040BB0
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x000429D8 File Offset: 0x00040BD8
		public unsafe bool _suspendEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__suspendEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__suspendEvents)) = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x000429FC File Offset: 0x00040BFC
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x00042A24 File Offset: 0x00040C24
		public unsafe bool _isSharable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__isSharable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__isSharable)) = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x00042A48 File Offset: 0x00040C48
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x00042A70 File Offset: 0x00040C70
		public unsafe bool _hasRemoteAggregate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__hasRemoteAggregate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__hasRemoteAggregate)) = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x00042A94 File Offset: 0x00040C94
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00042AB2 File Offset: 0x00040CB2
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Index.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Index.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00042AC4 File Offset: 0x00040CC4
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x00042AEC File Offset: 0x00040CEC
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeFieldInfoPtr__indexFields;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeFieldInfoPtr__comparison;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeFieldInfoPtr__recordStates;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeFieldInfoPtr__rowFilter;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeFieldInfoPtr__records;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeFieldInfoPtr__recordCount;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeFieldInfoPtr__refCount;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeFieldInfoPtr__listeners;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeFieldInfoPtr__suspendEvents;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeFieldInfoPtr__isSharable;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeFieldInfoPtr__hasRemoteAggregate;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DataTable_Comparison_1_DataRow_DataViewRowState_IFilter_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_GetAllFields_Private_Static_Il2CppReferenceArray_1_IndexField_DataColumnCollection_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DataTable_Il2CppReferenceArray_1_IndexField_Comparison_1_DataRow_DataViewRowState_IFilter_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_Equal_Public_Boolean_Il2CppReferenceArray_1_IndexField_DataViewRowState_IFilter_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRemoteAggregate_Internal_get_Boolean_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_get_RecordStates_Public_get_DataViewRowState_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr_get_RowFilter_Public_get_IFilter_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr_GetRecord_Public_Int32_Int32_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_get_RecordCount_Public_get_Int32_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_AcceptRecord_Private_Boolean_Int32_IFilter_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_ListChangedAdd_Internal_Void_DataViewListener_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_ListChangedRemove_Internal_Void_DataViewListener_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_get_RefCount_Public_get_Int32_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_AddRef_Public_Void_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_RemoveRef_Public_Int32_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_ApplyChangeAction_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_CheckUnique_Public_Boolean_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_CompareRecords_Private_Int32_Int32_Int32_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_CompareDataRows_Private_Int32_Int32_Int32_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_CompareDuplicateRecords_Private_Int32_Int32_Int32_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_CompareRecordToKey_Private_Int32_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRecordFromIndex_Public_Void_Int32_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRecord_Private_Void_Int32_Boolean_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_RBTreeEnumerator_Int32_Int32_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_GetIndex_Public_Int32_Int32_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_GetIndex_Private_Int32_Int32_Int32_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_GetUniqueKeyValues_Public_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeByKey_Private_Int32_Object_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeByKeys_Private_Int32_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeByKeyRecord_Private_Int32_Int32_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_GetRangeFromNode_Private_Range_Int32_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_FindRecords_Public_Range_Object_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_FindRecords_Public_Range_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_FireResetEvent_Internal_Void_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr_GetChangeAction_Private_Int32_DataViewRowState_DataViewRowState_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr_GetReplaceAction_Private_Static_Int32_DataViewRowState_0;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeMethodInfoPtr_GetRow_Public_DataRow_Int32_0;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_GetRows_Public_Il2CppReferenceArray_1_DataRow_Range_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_InitRecords_Private_Void_IFilter_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_InsertRecordToIndex_Public_Int32_Int32_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_InsertRecord_Private_Int32_Int32_Boolean_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Object_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyInIndex_Public_Boolean_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyRecordInIndex_Public_Boolean_Int32_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_get_DoListChanged_Private_get_Boolean_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_Int32_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedType_Int32_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_OnListChanged_Private_Void_ListChangedEventArgs_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_MaintainDataView_Private_Void_ListChangedType_Int32_Boolean_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_RecordChanged_Public_Void_Int32_Int32_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_RecordStateChanged_Public_Void_Int32_DataViewRowState_DataViewRowState_Int32_DataViewRowState_DataViewRowState_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Internal_get_DataTable_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_GetUniqueKeyValues_Private_Void_List_1_Il2CppReferenceArray_1_Object_Int32_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfReference_Internal_Static_Int32_List_1_T_T_0;

		// Token: 0x02000088 RID: 136
		public sealed class IndexTree : RBTree<int>
		{
			// Token: 0x06000B43 RID: 2883 RVA: 0x00042B10 File Offset: 0x00040D10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696715, XrefRangeEnd = 696719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IndexTree(Index index)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(index);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.IndexTree.NativeMethodInfoPtr__ctor_Internal_Void_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B44 RID: 2884 RVA: 0x00042B74 File Offset: 0x00040D74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696719, XrefRangeEnd = 696721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int CompareNode(int record1, int record2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.IndexTree.NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B45 RID: 2885 RVA: 0x00042BEC File Offset: 0x00040DEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696721, XrefRangeEnd = 696723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int CompareSateliteTreeNode(int record1, int record2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.IndexTree.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B46 RID: 2886 RVA: 0x00042C64 File Offset: 0x00040E64
			// Note: this type is marked as 'beforefieldinit'.
			static IndexTree()
			{
				Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Index>.NativeClassPtr, "IndexTree");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr);
				Index.IndexTree.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr, "_index");
				Index.IndexTree.NativeMethodInfoPtr__ctor_Internal_Void_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr, 100665052);
				Index.IndexTree.NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr, 100665053);
				Index.IndexTree.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.IndexTree>.NativeClassPtr, 100665054);
			}

			// Token: 0x06000B47 RID: 2887 RVA: 0x00042CDF File Offset: 0x00040EDF
			public IndexTree(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00042CE8 File Offset: 0x00040EE8
			// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00042D1C File Offset: 0x00040F1C
			public unsafe Index _index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.IndexTree.NativeFieldInfoPtr__index);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.IndexTree.NativeFieldInfoPtr__index), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400097B RID: 2427
			private static readonly IntPtr NativeFieldInfoPtr__index;

			// Token: 0x0400097C RID: 2428
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Index_0;

			// Token: 0x0400097D RID: 2429
			private static readonly IntPtr NativeMethodInfoPtr_CompareNode_Protected_Virtual_Int32_Int32_Int32_0;

			// Token: 0x0400097E RID: 2430
			private static readonly IntPtr NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Virtual_Int32_Int32_Int32_0;
		}

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("System.Data.Index/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique : Object
		{
			// Token: 0x06000B4A RID: 2890 RVA: 0x00042D44 File Offset: 0x00040F44
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4B RID: 2891 RVA: 0x00042D90 File Offset: 0x00040F90
			[CallerCount(0)]
			public unsafe bool __ctor_b__22_0(DataViewListener listener)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr___ctor_b__22_0_Internal_Boolean_DataViewListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B4C RID: 2892 RVA: 0x00042DF8 File Offset: 0x00040FF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696723, XrefRangeEnd = 696725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnListChanged_b__85_0(DataViewListener listener, ListChangedEventArgs args, bool arg2, bool arg3)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg2;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg3;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr__OnListChanged_b__85_0_Internal_Void_DataViewListener_ListChangedEventArgs_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4D RID: 2893 RVA: 0x00042E90 File Offset: 0x00041090
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique()
			{
				Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Index>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr);
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, "<>9");
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, "<>9__22_0");
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__85_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, "<>9__85_0");
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, 100665056);
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr___ctor_b__22_0_Internal_Boolean_DataViewListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, 100665057);
				Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeMethodInfoPtr__OnListChanged_b__85_0_Internal_Void_DataViewListener_ListChangedEventArgs_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>.NativeClassPtr, 100665058);
			}

			// Token: 0x06000B4E RID: 2894 RVA: 0x000022B0 File Offset: 0x000004B0
			public ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00042F34 File Offset: 0x00041134
			// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00042F5F File Offset: 0x0004115F
			public unsafe static Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00042F74 File Offset: 0x00041174
			// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00042F9F File Offset: 0x0004119F
			public unsafe static Listeners<DataViewListener>.Func<DataViewListener, bool> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Listeners<DataViewListener>.Func<DataViewListener, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00042FB4 File Offset: 0x000411B4
			// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00042FDF File Offset: 0x000411DF
			public unsafe static Listeners<DataViewListener>.Action<DataViewListener, ListChangedEventArgs, bool, bool> __9__85_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__85_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Listeners<DataViewListener>.Action<DataViewListener, ListChangedEventArgs, bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Index.ObjectCompilerGeneratedNPrivateSealedObFu3DaBoDaAc5LiBoUnique.NativeFieldInfoPtr___9__85_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400097F RID: 2431
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000980 RID: 2432
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x04000981 RID: 2433
			private static readonly IntPtr NativeFieldInfoPtr___9__85_0;

			// Token: 0x04000982 RID: 2434
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000983 RID: 2435
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__22_0_Internal_Boolean_DataViewListener_0;

			// Token: 0x04000984 RID: 2436
			private static readonly IntPtr NativeMethodInfoPtr__OnListChanged_b__85_0_Internal_Void_DataViewListener_ListChangedEventArgs_Boolean_Boolean_0;
		}

		// Token: 0x0200008A RID: 138
		[ObfuscatedName("System.Data.Index/<>c__DisplayClass86_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedLichUnique : Object
		{
			// Token: 0x06000B55 RID: 2901 RVA: 0x00042FF4 File Offset: 0x000411F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedLichUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B56 RID: 2902 RVA: 0x00043040 File Offset: 0x00041240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696725, XrefRangeEnd = 696735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MaintainDataView_b__0(DataViewListener listener, ListChangedType type, DataRow row, bool track)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(row);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref track;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeMethodInfoPtr__MaintainDataView_b__0_Internal_Void_DataViewListener_ListChangedType_DataRow_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B57 RID: 2903 RVA: 0x000430D8 File Offset: 0x000412D8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedLichUnique()
			{
				Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Index>.NativeClassPtr, "<>c__DisplayClass86_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr);
				Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeFieldInfoPtr_changedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr, "changedType");
				Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr, 100665059);
				Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeMethodInfoPtr__MaintainDataView_b__0_Internal_Void_DataViewListener_ListChangedType_DataRow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Index.ObjectCompilerGeneratedNPrivateSealedLichUnique>.NativeClassPtr, 100665060);
			}

			// Token: 0x06000B58 RID: 2904 RVA: 0x000022B0 File Offset: 0x000004B0
			public ObjectCompilerGeneratedNPrivateSealedLichUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C8 RID: 712
			// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00043140 File Offset: 0x00041340
			// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00043168 File Offset: 0x00041368
			public unsafe ListChangedType changedType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeFieldInfoPtr_changedType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Index.ObjectCompilerGeneratedNPrivateSealedLichUnique.NativeFieldInfoPtr_changedType)) = value;
				}
			}

			// Token: 0x04000985 RID: 2437
			private static readonly IntPtr NativeFieldInfoPtr_changedType;

			// Token: 0x04000986 RID: 2438
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000987 RID: 2439
			private static readonly IntPtr NativeMethodInfoPtr__MaintainDataView_b__0_Internal_Void_DataViewListener_ListChangedType_DataRow_Boolean_0;
		}

		// Token: 0x0200008B RID: 139
		private sealed class MethodInfoStoreGeneric_IndexOfReference_Internal_Static_Int32_List_1_T_T_0<T>
		{
			// Token: 0x04000988 RID: 2440
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Index.NativeMethodInfoPtr_IndexOfReference_Internal_Static_Int32_List_1_T_T_0, Il2CppClassPointerStore<Index>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
