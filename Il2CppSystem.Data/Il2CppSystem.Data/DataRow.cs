using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Data
{
	// Token: 0x02000035 RID: 53
	public class DataRow : Object
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x0001ABC8 File Offset: 0x00018DC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684469, RefRangeEnd = 684470, XrefRangeStart = 684462, XrefRangeEnd = 684469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow(DataRowBuilder builder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRow>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr__ctor_FamOrAssem_Void_DataRowBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x0001AC2C File Offset: 0x00018E2C
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0001AC84 File Offset: 0x00018E84
		public unsafe DataColumn LastChangedColumn
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_LastChangedColumn_Internal_get_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 684471, RefRangeEnd = 684473, XrefRangeStart = 684470, XrefRangeEnd = 684471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_LastChangedColumn_Internal_set_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		public unsafe bool HasPropertyChanged
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_HasPropertyChanged_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0001AD30 File Offset: 0x00018F30
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0001AD80 File Offset: 0x00018F80
		public unsafe int RBTreeNodeId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_RBTreeNodeId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 684482, RefRangeEnd = 684486, XrefRangeStart = 684473, XrefRangeEnd = 684482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_RBTreeNodeId_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0001AE20 File Offset: 0x00019020
		public unsafe string RowError
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 684488, RefRangeEnd = 684493, XrefRangeStart = 684486, XrefRangeEnd = 684488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_RowError_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 684507, RefRangeEnd = 684515, XrefRangeStart = 684493, XrefRangeEnd = 684507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_RowError_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001AE7C File Offset: 0x0001907C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684515, XrefRangeEnd = 684517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RowErrorChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_RowErrorChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001AEC0 File Offset: 0x000190C0
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0001AF10 File Offset: 0x00019110
		public unsafe long rowID
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_rowID_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 684518, RefRangeEnd = 684523, XrefRangeStart = 684517, XrefRangeEnd = 684518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_rowID_Internal_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0001AF64 File Offset: 0x00019164
		public unsafe DataRowState RowState
		{
			[CallerCount(43)]
			[CachedScanResults(RefRangeStart = 684525, RefRangeEnd = 684568, XrefRangeStart = 684523, XrefRangeEnd = 684525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_RowState_Public_get_DataRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0001AFB4 File Offset: 0x000191B4
		public unsafe DataTable Table
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001B00C File Offset: 0x0001920C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 684570, RefRangeEnd = 684576, XrefRangeStart = 684568, XrefRangeEnd = 684570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckForLoops(DataRelation rel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_CheckForLoops_Internal_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0001B068 File Offset: 0x00019268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684579, RefRangeEnd = 684581, XrefRangeStart = 684576, XrefRangeEnd = 684579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNestedParentCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetNestedParentCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000103 RID: 259
		public unsafe string this[string columnName]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 684589, RefRangeEnd = 684590, XrefRangeStart = 684581, XrefRangeEnd = 684589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(columnName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_Item_Public_set_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000104 RID: 260
		public unsafe Object this[DataColumn column]
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 684607, RefRangeEnd = 684618, XrefRangeStart = 684590, XrefRangeEnd = 684607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 684632, RefRangeEnd = 684644, XrefRangeStart = 684618, XrefRangeEnd = 684632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_Item_Public_set_Void_DataColumn_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000105 RID: 261
		public unsafe Object this[DataColumn column, DataRowVersion version]
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 684657, RefRangeEnd = 684661, XrefRangeStart = 684644, XrefRangeEnd = 684657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000106 RID: 262
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0001B290 File Offset: 0x00019490
		public unsafe Il2CppReferenceArray<Object> ItemArray
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 684722, RefRangeEnd = 684723, XrefRangeStart = 684661, XrefRangeEnd = 684722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_set_ItemArray_Public_set_Void_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001B2EC File Offset: 0x000194EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684758, RefRangeEnd = 684760, XrefRangeStart = 684723, XrefRangeEnd = 684758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AcceptChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_AcceptChanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001B330 File Offset: 0x00019530
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 684761, RefRangeEnd = 684764, XrefRangeStart = 684760, XrefRangeEnd = 684761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginEdit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_BeginEdit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001B374 File Offset: 0x00019574
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 684765, RefRangeEnd = 684771, XrefRangeStart = 684764, XrefRangeEnd = 684765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool BeginEditInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_BeginEditInternal_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001B3C4 File Offset: 0x000195C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 684773, RefRangeEnd = 684776, XrefRangeStart = 684771, XrefRangeEnd = 684773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelEdit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_CancelEdit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001B408 File Offset: 0x00019608
		[CallerCount(0)]
		public unsafe void CheckColumn(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_CheckColumn_Private_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001B464 File Offset: 0x00019664
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684776, RefRangeEnd = 684778, XrefRangeStart = 684776, XrefRangeEnd = 684776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckInTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_CheckInTable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001B4A8 File Offset: 0x000196A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684779, RefRangeEnd = 684781, XrefRangeStart = 684778, XrefRangeEnd = 684779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_Delete_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001B4EC File Offset: 0x000196EC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 684785, RefRangeEnd = 684798, XrefRangeStart = 684781, XrefRangeEnd = 684785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndEdit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_EndEdit_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001B530 File Offset: 0x00019730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684804, RefRangeEnd = 684806, XrefRangeStart = 684798, XrefRangeEnd = 684804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColumnError(int columnIndex, string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref columnIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetColumnError_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001B59C File Offset: 0x0001979C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 684839, RefRangeEnd = 684845, XrefRangeStart = 684806, XrefRangeEnd = 684839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetColumnError(DataColumn column, string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(error);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetColumnError_Public_Void_DataColumn_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001B610 File Offset: 0x00019810
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 684863, RefRangeEnd = 684867, XrefRangeStart = 684845, XrefRangeEnd = 684863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetColumnError(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetColumnError_Public_String_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001B674 File Offset: 0x00019874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684870, RefRangeEnd = 684871, XrefRangeStart = 684867, XrefRangeEnd = 684870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearErrors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_ClearErrors_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001B6B8 File Offset: 0x000198B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684874, RefRangeEnd = 684875, XrefRangeStart = 684871, XrefRangeEnd = 684874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearError(DataColumn column)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_ClearError_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001B714 File Offset: 0x00019914
		public unsafe bool HasErrors
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 684875, RefRangeEnd = 684880, XrefRangeStart = 684875, XrefRangeEnd = 684875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_get_HasErrors_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001B764 File Offset: 0x00019964
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684884, RefRangeEnd = 684885, XrefRangeStart = 684880, XrefRangeEnd = 684884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataColumn> GetColumnsInError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetColumnsInError_Public_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataColumn>>(intPtr3) : null;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x0001B7BC File Offset: 0x000199BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684890, RefRangeEnd = 684891, XrefRangeStart = 684885, XrefRangeEnd = 684890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetChildRows(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001B82C File Offset: 0x00019A2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 684896, RefRangeEnd = 684898, XrefRangeStart = 684891, XrefRangeEnd = 684896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetChildRows(DataRelation relation, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001B8AC File Offset: 0x00019AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684898, XrefRangeEnd = 684899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn GetDataColumn(string columnName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(columnName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetDataColumn_Internal_DataColumn_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001B91C File Offset: 0x00019B1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684900, RefRangeEnd = 684901, XrefRangeStart = 684899, XrefRangeEnd = 684900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetParentRow(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001B98C File Offset: 0x00019B8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 684906, RefRangeEnd = 684912, XrefRangeStart = 684901, XrefRangeEnd = 684906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetParentRow(DataRelation relation, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001BA0C File Offset: 0x00019C0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684915, RefRangeEnd = 684916, XrefRangeStart = 684912, XrefRangeEnd = 684915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetNestedParentRow(DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetNestedParentRow_Internal_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001BA74 File Offset: 0x00019C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684916, XrefRangeEnd = 684921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetParentRows(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001BAE4 File Offset: 0x00019CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684926, RefRangeEnd = 684927, XrefRangeStart = 684921, XrefRangeEnd = 684926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DataRow> GetParentRows(DataRelation relation, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DataRow>>(intPtr3) : null;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001BB64 File Offset: 0x00019D64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684927, XrefRangeEnd = 684930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetColumnValues(Il2CppReferenceArray<DataColumn> columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001BBD4 File Offset: 0x00019DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 684930, XrefRangeEnd = 684933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetColumnValues(Il2CppReferenceArray<DataColumn> columns, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001BC54 File Offset: 0x00019E54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 684934, RefRangeEnd = 684937, XrefRangeStart = 684933, XrefRangeEnd = 684934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetKeyValues(DataKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001BCC8 File Offset: 0x00019EC8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 684939, RefRangeEnd = 684951, XrefRangeStart = 684937, XrefRangeEnd = 684939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetKeyValues(DataKey key, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001BD50 File Offset: 0x00019F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684951, RefRangeEnd = 684952, XrefRangeStart = 684951, XrefRangeEnd = 684951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrentRecordNo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetCurrentRecordNo_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001BDA0 File Offset: 0x00019FA0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 684952, RefRangeEnd = 684959, XrefRangeStart = 684952, XrefRangeEnd = 684952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDefaultRecord()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetDefaultRecord_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001BDF0 File Offset: 0x00019FF0
		[CallerCount(0)]
		public unsafe int GetOriginalRecordNo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetOriginalRecordNo_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001BE40 File Offset: 0x0001A040
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 684959, RefRangeEnd = 684960, XrefRangeStart = 684959, XrefRangeEnd = 684959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetProposedRecordNo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetProposedRecordNo_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001BE90 File Offset: 0x0001A090
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 684962, RefRangeEnd = 684982, XrefRangeStart = 684960, XrefRangeEnd = 684962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRecordFromVersion(DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetRecordFromVersion_Internal_Int32_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001BEF4 File Offset: 0x0001A0F4
		[CallerCount(0)]
		public unsafe DataRowVersion GetDefaultRowVersion(DataViewRowState viewState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetDefaultRowVersion_Internal_DataRowVersion_DataViewRowState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001BF58 File Offset: 0x0001A158
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 684982, RefRangeEnd = 684995, XrefRangeStart = 684982, XrefRangeEnd = 684982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataViewRowState GetRecordState(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_GetRecordState_Internal_DataViewRowState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001BFBC File Offset: 0x0001A1BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 684996, RefRangeEnd = 684999, XrefRangeStart = 684995, XrefRangeEnd = 684996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasKeyChanged(DataKey key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001C028 File Offset: 0x0001A228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685004, RefRangeEnd = 685005, XrefRangeStart = 684999, XrefRangeEnd = 685004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasKeyChanged(DataKey key, DataRowVersion version1, DataRowVersion version2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_DataRowVersion_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001C0BC File Offset: 0x0001A2BC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 685005, RefRangeEnd = 685019, XrefRangeStart = 685005, XrefRangeEnd = 685005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasVersion(DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref version;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_HasVersion_Public_Boolean_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001C120 File Offset: 0x0001A320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685020, RefRangeEnd = 685021, XrefRangeStart = 685019, XrefRangeEnd = 685020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HaveValuesChanged(Il2CppReferenceArray<DataColumn> columns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001C188 File Offset: 0x0001A388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685032, RefRangeEnd = 685033, XrefRangeStart = 685021, XrefRangeEnd = 685032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HaveValuesChanged(Il2CppReferenceArray<DataColumn> columns, DataRowVersion version1, DataRowVersion version2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(columns);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_DataRowVersion_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001C218 File Offset: 0x0001A418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685090, RefRangeEnd = 685091, XrefRangeStart = 685033, XrefRangeEnd = 685090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RejectChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_RejectChanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001C25C File Offset: 0x0001A45C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 685092, RefRangeEnd = 685095, XrefRangeStart = 685091, XrefRangeEnd = 685092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetLastChangedColumn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_ResetLastChangedColumn_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001C2A0 File Offset: 0x0001A4A0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 685100, RefRangeEnd = 685109, XrefRangeStart = 685095, XrefRangeEnd = 685100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetKeyValues(DataKey key, Il2CppReferenceArray<Object> keyValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(key));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyValues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001C318 File Offset: 0x0001A518
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 685145, RefRangeEnd = 685148, XrefRangeStart = 685109, XrefRangeEnd = 685145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNestedParentRow(DataRow parentRow, bool setNonNested)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentRow);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setNonNested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetNestedParentRow_Internal_Void_DataRow_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001C384 File Offset: 0x0001A584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685182, RefRangeEnd = 685183, XrefRangeStart = 685148, XrefRangeEnd = 685182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParentRowToDBNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001C3C8 File Offset: 0x0001A5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 685183, XrefRangeEnd = 685196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParentRowToDBNull(DataRelation relation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(relation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_DataRelation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001C424 File Offset: 0x0001A624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 685210, RefRangeEnd = 685211, XrefRangeStart = 685196, XrefRangeEnd = 685210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CopyValuesIntoStore(ArrayList storeList, ArrayList nullbitList, int storeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbitList);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRow.NativeMethodInfoPtr_CopyValuesIntoStore_Internal_Int32_ArrayList_ArrayList_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001C4B8 File Offset: 0x0001A6B8
		// Note: this type is marked as 'beforefieldinit'.
		static DataRow()
		{
			Il2CppClassPointerStore<DataRow>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRow");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataRow>.NativeClassPtr);
			DataRow.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_table");
			DataRow.NativeFieldInfoPtr__columns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_columns");
			DataRow.NativeFieldInfoPtr__oldRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_oldRecord");
			DataRow.NativeFieldInfoPtr__newRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_newRecord");
			DataRow.NativeFieldInfoPtr__tempRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_tempRecord");
			DataRow.NativeFieldInfoPtr__rowID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_rowID");
			DataRow.NativeFieldInfoPtr__action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_action");
			DataRow.NativeFieldInfoPtr__inChangingEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_inChangingEvent");
			DataRow.NativeFieldInfoPtr__inDeletingEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_inDeletingEvent");
			DataRow.NativeFieldInfoPtr__inCascade = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_inCascade");
			DataRow.NativeFieldInfoPtr__lastChangedColumn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_lastChangedColumn");
			DataRow.NativeFieldInfoPtr__countColumnChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_countColumnChange");
			DataRow.NativeFieldInfoPtr__error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_error");
			DataRow.NativeFieldInfoPtr__rbTreeNodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_rbTreeNodeId");
			DataRow.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "s_objectTypeCount");
			DataRow.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataRow>.NativeClassPtr, "_objectID");
			DataRow.NativeMethodInfoPtr__ctor_FamOrAssem_Void_DataRowBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664020);
			DataRow.NativeMethodInfoPtr_get_LastChangedColumn_Internal_get_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664021);
			DataRow.NativeMethodInfoPtr_set_LastChangedColumn_Internal_set_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664022);
			DataRow.NativeMethodInfoPtr_get_HasPropertyChanged_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664023);
			DataRow.NativeMethodInfoPtr_get_RBTreeNodeId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664024);
			DataRow.NativeMethodInfoPtr_set_RBTreeNodeId_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664025);
			DataRow.NativeMethodInfoPtr_get_RowError_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664026);
			DataRow.NativeMethodInfoPtr_set_RowError_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664027);
			DataRow.NativeMethodInfoPtr_RowErrorChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664028);
			DataRow.NativeMethodInfoPtr_get_rowID_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664029);
			DataRow.NativeMethodInfoPtr_set_rowID_Internal_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664030);
			DataRow.NativeMethodInfoPtr_get_RowState_Public_get_DataRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664031);
			DataRow.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664032);
			DataRow.NativeMethodInfoPtr_CheckForLoops_Internal_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664033);
			DataRow.NativeMethodInfoPtr_GetNestedParentCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664034);
			DataRow.NativeMethodInfoPtr_set_Item_Public_set_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664035);
			DataRow.NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664036);
			DataRow.NativeMethodInfoPtr_set_Item_Public_set_Void_DataColumn_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664037);
			DataRow.NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664038);
			DataRow.NativeMethodInfoPtr_set_ItemArray_Public_set_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664039);
			DataRow.NativeMethodInfoPtr_AcceptChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664040);
			DataRow.NativeMethodInfoPtr_BeginEdit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664041);
			DataRow.NativeMethodInfoPtr_BeginEditInternal_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664042);
			DataRow.NativeMethodInfoPtr_CancelEdit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664043);
			DataRow.NativeMethodInfoPtr_CheckColumn_Private_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664044);
			DataRow.NativeMethodInfoPtr_CheckInTable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664045);
			DataRow.NativeMethodInfoPtr_Delete_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664046);
			DataRow.NativeMethodInfoPtr_EndEdit_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664047);
			DataRow.NativeMethodInfoPtr_SetColumnError_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664048);
			DataRow.NativeMethodInfoPtr_SetColumnError_Public_Void_DataColumn_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664049);
			DataRow.NativeMethodInfoPtr_GetColumnError_Public_String_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664050);
			DataRow.NativeMethodInfoPtr_ClearErrors_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664051);
			DataRow.NativeMethodInfoPtr_ClearError_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664052);
			DataRow.NativeMethodInfoPtr_get_HasErrors_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664053);
			DataRow.NativeMethodInfoPtr_GetColumnsInError_Public_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664054);
			DataRow.NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664055);
			DataRow.NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664056);
			DataRow.NativeMethodInfoPtr_GetDataColumn_Internal_DataColumn_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664057);
			DataRow.NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664058);
			DataRow.NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664059);
			DataRow.NativeMethodInfoPtr_GetNestedParentRow_Internal_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664060);
			DataRow.NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664061);
			DataRow.NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664062);
			DataRow.NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664063);
			DataRow.NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664064);
			DataRow.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664065);
			DataRow.NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664066);
			DataRow.NativeMethodInfoPtr_GetCurrentRecordNo_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664067);
			DataRow.NativeMethodInfoPtr_GetDefaultRecord_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664068);
			DataRow.NativeMethodInfoPtr_GetOriginalRecordNo_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664069);
			DataRow.NativeMethodInfoPtr_GetProposedRecordNo_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664070);
			DataRow.NativeMethodInfoPtr_GetRecordFromVersion_Internal_Int32_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664071);
			DataRow.NativeMethodInfoPtr_GetDefaultRowVersion_Internal_DataRowVersion_DataViewRowState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664072);
			DataRow.NativeMethodInfoPtr_GetRecordState_Internal_DataViewRowState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664073);
			DataRow.NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664074);
			DataRow.NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_DataRowVersion_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664075);
			DataRow.NativeMethodInfoPtr_HasVersion_Public_Boolean_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664076);
			DataRow.NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664077);
			DataRow.NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_DataRowVersion_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664078);
			DataRow.NativeMethodInfoPtr_RejectChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664079);
			DataRow.NativeMethodInfoPtr_ResetLastChangedColumn_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664080);
			DataRow.NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664081);
			DataRow.NativeMethodInfoPtr_SetNestedParentRow_Internal_Void_DataRow_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664082);
			DataRow.NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664083);
			DataRow.NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_DataRelation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664084);
			DataRow.NativeMethodInfoPtr_CopyValuesIntoStore_Internal_Int32_ArrayList_ArrayList_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRow>.NativeClassPtr, 100664085);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000022B0 File Offset: 0x000004B0
		public DataRow(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0001CB50 File Offset: 0x0001AD50
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0001CB84 File Offset: 0x0001AD84
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0001CBE0 File Offset: 0x0001ADE0
		public unsafe DataColumnCollection _columns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__columns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumnCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__columns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0001CC08 File Offset: 0x0001AE08
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0001CC30 File Offset: 0x0001AE30
		public unsafe int _oldRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__oldRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__oldRecord)) = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0001CC54 File Offset: 0x0001AE54
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		public unsafe int _newRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__newRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__newRecord)) = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0001CCA0 File Offset: 0x0001AEA0
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0001CCC8 File Offset: 0x0001AEC8
		public unsafe int _tempRecord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__tempRecord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__tempRecord)) = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0001CCEC File Offset: 0x0001AEEC
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0001CD14 File Offset: 0x0001AF14
		public unsafe long _rowID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__rowID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__rowID)) = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0001CD38 File Offset: 0x0001AF38
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0001CD60 File Offset: 0x0001AF60
		public unsafe DataRowAction _action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__action);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__action)) = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0001CD84 File Offset: 0x0001AF84
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0001CDAC File Offset: 0x0001AFAC
		public unsafe bool _inChangingEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inChangingEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inChangingEvent)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0001CDD0 File Offset: 0x0001AFD0
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0001CDF8 File Offset: 0x0001AFF8
		public unsafe bool _inDeletingEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inDeletingEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inDeletingEvent)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0001CE1C File Offset: 0x0001B01C
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0001CE44 File Offset: 0x0001B044
		public unsafe bool _inCascade
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inCascade);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__inCascade)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0001CE68 File Offset: 0x0001B068
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0001CE9C File Offset: 0x0001B09C
		public unsafe DataColumn _lastChangedColumn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__lastChangedColumn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__lastChangedColumn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0001CEEC File Offset: 0x0001B0EC
		public unsafe int _countColumnChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__countColumnChange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__countColumnChange)) = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0001CF10 File Offset: 0x0001B110
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0001CF44 File Offset: 0x0001B144
		public unsafe DataError _error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__error);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataError>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__error), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001CF6C File Offset: 0x0001B16C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0001CF94 File Offset: 0x0001B194
		public unsafe int _rbTreeNodeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__rbTreeNodeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__rbTreeNodeId)) = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0001CFB8 File Offset: 0x0001B1B8
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0001CFD6 File Offset: 0x0001B1D6
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataRow.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataRow.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0001CFE8 File Offset: 0x0001B1E8
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0001D010 File Offset: 0x0001B210
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataRow.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr__columns;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr__oldRecord;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr__newRecord;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr__tempRecord;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr__rowID;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr__action;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr__inChangingEvent;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr__inDeletingEvent;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr__inCascade;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeFieldInfoPtr__lastChangedColumn;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeFieldInfoPtr__countColumnChange;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeFieldInfoPtr__error;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeFieldInfoPtr__rbTreeNodeId;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_FamOrAssem_Void_DataRowBuilder_0;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeMethodInfoPtr_get_LastChangedColumn_Internal_get_DataColumn_0;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeMethodInfoPtr_set_LastChangedColumn_Internal_set_Void_DataColumn_0;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeMethodInfoPtr_get_HasPropertyChanged_Internal_get_Boolean_0;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeMethodInfoPtr_get_RBTreeNodeId_Internal_get_Int32_0;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeMethodInfoPtr_set_RBTreeNodeId_Internal_set_Void_Int32_0;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeMethodInfoPtr_get_RowError_Public_get_String_0;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_set_RowError_Public_set_Void_String_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_RowErrorChanged_Private_Void_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_get_rowID_Internal_get_Int64_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_set_rowID_Internal_set_Void_Int64_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_get_RowState_Public_get_DataRowState_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Public_get_DataTable_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_CheckForLoops_Internal_Void_DataRelation_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr_GetNestedParentCount_Internal_Int32_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_String_Object_0;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_0;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_DataColumn_Object_0;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_DataColumn_DataRowVersion_0;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeMethodInfoPtr_set_ItemArray_Public_set_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeMethodInfoPtr_AcceptChanges_Public_Void_0;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeMethodInfoPtr_BeginEdit_Public_Void_0;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_BeginEditInternal_Private_Boolean_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_CancelEdit_Public_Void_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_CheckColumn_Private_Void_DataColumn_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_CheckInTable_Internal_Void_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Void_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_EndEdit_Public_Void_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_SetColumnError_Public_Void_Int32_String_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_SetColumnError_Public_Void_DataColumn_String_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnError_Public_String_DataColumn_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_ClearErrors_Public_Void_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_ClearError_Internal_Void_DataColumn_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_get_HasErrors_Public_get_Boolean_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnsInError_Public_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_GetChildRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_GetDataColumn_Internal_DataColumn_String_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRow_Public_DataRow_DataRelation_DataRowVersion_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_GetNestedParentRow_Internal_DataRow_DataRowVersion_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_GetParentRows_Public_Il2CppReferenceArray_1_DataRow_DataRelation_DataRowVersion_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnValues_Internal_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_DataColumn_DataRowVersion_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_GetKeyValues_Internal_Il2CppReferenceArray_1_Object_DataKey_DataRowVersion_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentRecordNo_Internal_Int32_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultRecord_Internal_Int32_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_GetOriginalRecordNo_Internal_Int32_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_GetProposedRecordNo_Private_Int32_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordFromVersion_Internal_Int32_DataRowVersion_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultRowVersion_Internal_DataRowVersion_DataViewRowState_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordState_Internal_DataViewRowState_Int32_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_HasKeyChanged_Internal_Boolean_DataKey_DataRowVersion_DataRowVersion_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_HasVersion_Public_Boolean_DataRowVersion_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_HaveValuesChanged_Internal_Boolean_Il2CppReferenceArray_1_DataColumn_DataRowVersion_DataRowVersion_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_RejectChanges_Public_Void_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_ResetLastChangedColumn_Internal_Void_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyValues_Internal_Void_DataKey_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_SetNestedParentRow_Internal_Void_DataRow_Boolean_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_SetParentRowToDBNull_Internal_Void_DataRelation_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_CopyValuesIntoStore_Internal_Int32_ArrayList_ArrayList_Int32_0;
	}
}
