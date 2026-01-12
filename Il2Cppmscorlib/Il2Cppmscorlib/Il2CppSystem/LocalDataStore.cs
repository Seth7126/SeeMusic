using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001CC RID: 460
	public sealed class LocalDataStore : Object
	{
		// Token: 0x060015DD RID: 5597 RVA: 0x00086514 File Offset: 0x00084714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1274954, XrefRangeEnd = 1274960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStore(LocalDataStoreMgr mgr, int InitialCapacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref InitialCapacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr__ctor_Public_Void_LocalDataStoreMgr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x0008658C File Offset: 0x0008478C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1274960, XrefRangeEnd = 1274962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr_Dispose_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000865D0 File Offset: 0x000847D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1274962, RefRangeEnd = 1274963, XrefRangeStart = 1274962, XrefRangeEnd = 1274962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetData(LocalDataStoreSlot slot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr_GetData_Public_Object_LocalDataStoreSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x00086640 File Offset: 0x00084840
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1274983, RefRangeEnd = 1274984, XrefRangeStart = 1274963, XrefRangeEnd = 1274983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(LocalDataStoreSlot slot, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr_SetData_Public_Void_LocalDataStoreSlot_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000866B4 File Offset: 0x000848B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1274984, XrefRangeEnd = 1274985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeData(int slot, long cookie)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref slot;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr_FreeData_Internal_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x0008671C File Offset: 0x0008491C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275001, RefRangeEnd = 1275002, XrefRangeStart = 1274985, XrefRangeEnd = 1275001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreElement PopulateElement(LocalDataStoreSlot slot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStore.NativeMethodInfoPtr_PopulateElement_Private_LocalDataStoreElement_LocalDataStoreSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreElement>(intPtr3) : null;
			}
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x0008678C File Offset: 0x0008498C
		// Note: this type is marked as 'beforefieldinit'.
		static LocalDataStore()
		{
			Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "LocalDataStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr);
			LocalDataStore.NativeFieldInfoPtr_m_DataTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, "m_DataTable");
			LocalDataStore.NativeFieldInfoPtr_m_Manager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, "m_Manager");
			LocalDataStore.NativeMethodInfoPtr__ctor_Public_Void_LocalDataStoreMgr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666751);
			LocalDataStore.NativeMethodInfoPtr_Dispose_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666752);
			LocalDataStore.NativeMethodInfoPtr_GetData_Public_Object_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666753);
			LocalDataStore.NativeMethodInfoPtr_SetData_Public_Void_LocalDataStoreSlot_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666754);
			LocalDataStore.NativeMethodInfoPtr_FreeData_Internal_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666755);
			LocalDataStore.NativeMethodInfoPtr_PopulateElement_Private_LocalDataStoreElement_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStore>.NativeClassPtr, 100666756);
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x0000215C File Offset: 0x0000035C
		public LocalDataStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x0008685C File Offset: 0x00084A5C
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x00086890 File Offset: 0x00084A90
		public unsafe Il2CppReferenceArray<LocalDataStoreElement> m_DataTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStore.NativeFieldInfoPtr_m_DataTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LocalDataStoreElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStore.NativeFieldInfoPtr_m_DataTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x000868B8 File Offset: 0x00084AB8
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x000868EC File Offset: 0x00084AEC
		public unsafe LocalDataStoreMgr m_Manager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStore.NativeFieldInfoPtr_m_Manager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreMgr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStore.NativeFieldInfoPtr_m_Manager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeFieldInfoPtr_m_DataTable;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeFieldInfoPtr_m_Manager;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LocalDataStoreMgr_Int32_0;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Internal_Void_0;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Object_LocalDataStoreSlot_0;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_LocalDataStoreSlot_Object_0;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr_FreeData_Internal_Void_Int32_Int64_0;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeMethodInfoPtr_PopulateElement_Private_LocalDataStoreElement_LocalDataStoreSlot_0;
	}
}
