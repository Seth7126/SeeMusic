using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem
{
	// Token: 0x020001CE RID: 462
	public sealed class LocalDataStoreMgr : Object
	{
		// Token: 0x060015F6 RID: 5622 RVA: 0x00086C9C File Offset: 0x00084E9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275032, RefRangeEnd = 1275033, XrefRangeStart = 1275010, XrefRangeEnd = 1275032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreHolder CreateLocalDataStore()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_CreateLocalDataStore_Public_LocalDataStoreHolder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreHolder>(intPtr3) : null;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00086CF4 File Offset: 0x00084EF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1275041, RefRangeEnd = 1275043, XrefRangeStart = 1275033, XrefRangeEnd = 1275041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteLocalDataStore(LocalDataStore store)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_DeleteLocalDataStore_Public_Void_LocalDataStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00086D50 File Offset: 0x00084F50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1275060, RefRangeEnd = 1275062, XrefRangeStart = 1275043, XrefRangeEnd = 1275060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreSlot AllocateDataSlot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_AllocateDataSlot_Public_LocalDataStoreSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00086DA8 File Offset: 0x00084FA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1275071, RefRangeEnd = 1275073, XrefRangeStart = 1275062, XrefRangeEnd = 1275071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreSlot AllocateNamedDataSlot(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_AllocateNamedDataSlot_Public_LocalDataStoreSlot_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
			}
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x00086E18 File Offset: 0x00085018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275084, RefRangeEnd = 1275085, XrefRangeStart = 1275073, XrefRangeEnd = 1275084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreSlot GetNamedDataSlot(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_GetNamedDataSlot_Public_LocalDataStoreSlot_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreSlot>(intPtr3) : null;
			}
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00086E88 File Offset: 0x00085088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275093, RefRangeEnd = 1275094, XrefRangeStart = 1275085, XrefRangeEnd = 1275093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeNamedDataSlot(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00086EE4 File Offset: 0x000850E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275105, RefRangeEnd = 1275106, XrefRangeStart = 1275094, XrefRangeEnd = 1275105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeDataSlot(int slot, long cookie)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_FreeDataSlot_Internal_Void_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x00086F4C File Offset: 0x0008514C
		[CallerCount(0)]
		public unsafe void ValidateSlot(LocalDataStoreSlot slot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_ValidateSlot_Public_Void_LocalDataStoreSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x00086FA8 File Offset: 0x000851A8
		[CallerCount(167)]
		[CachedScanResults(RefRangeStart = 726975, RefRangeEnd = 727142, XrefRangeStart = 726975, XrefRangeEnd = 727142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSlotTableLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr_GetSlotTableLength_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x00086FF8 File Offset: 0x000851F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1275126, RefRangeEnd = 1275127, XrefRangeStart = 1275106, XrefRangeEnd = 1275126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreMgr()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreMgr.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00087044 File Offset: 0x00085244
		// Note: this type is marked as 'beforefieldinit'.
		static LocalDataStoreMgr()
		{
			Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "LocalDataStoreMgr");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr);
			LocalDataStoreMgr.NativeFieldInfoPtr_InitialSlotTableSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "InitialSlotTableSize");
			LocalDataStoreMgr.NativeFieldInfoPtr_SlotTableDoubleThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "SlotTableDoubleThreshold");
			LocalDataStoreMgr.NativeFieldInfoPtr_LargeSlotTableSizeIncrease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "LargeSlotTableSizeIncrease");
			LocalDataStoreMgr.NativeFieldInfoPtr_m_SlotInfoTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "m_SlotInfoTable");
			LocalDataStoreMgr.NativeFieldInfoPtr_m_FirstAvailableSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "m_FirstAvailableSlot");
			LocalDataStoreMgr.NativeFieldInfoPtr_m_ManagedLocalDataStores = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "m_ManagedLocalDataStores");
			LocalDataStoreMgr.NativeFieldInfoPtr_m_KeyToSlotMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "m_KeyToSlotMap");
			LocalDataStoreMgr.NativeFieldInfoPtr_m_CookieGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, "m_CookieGenerator");
			LocalDataStoreMgr.NativeMethodInfoPtr_CreateLocalDataStore_Public_LocalDataStoreHolder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666762);
			LocalDataStoreMgr.NativeMethodInfoPtr_DeleteLocalDataStore_Public_Void_LocalDataStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666763);
			LocalDataStoreMgr.NativeMethodInfoPtr_AllocateDataSlot_Public_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666764);
			LocalDataStoreMgr.NativeMethodInfoPtr_AllocateNamedDataSlot_Public_LocalDataStoreSlot_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666765);
			LocalDataStoreMgr.NativeMethodInfoPtr_GetNamedDataSlot_Public_LocalDataStoreSlot_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666766);
			LocalDataStoreMgr.NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666767);
			LocalDataStoreMgr.NativeMethodInfoPtr_FreeDataSlot_Internal_Void_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666768);
			LocalDataStoreMgr.NativeMethodInfoPtr_ValidateSlot_Public_Void_LocalDataStoreSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666769);
			LocalDataStoreMgr.NativeMethodInfoPtr_GetSlotTableLength_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666770);
			LocalDataStoreMgr.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreMgr>.NativeClassPtr, 100666771);
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0000215C File Offset: 0x0000035C
		public LocalDataStoreMgr(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x000871DC File Offset: 0x000853DC
		// (set) Token: 0x06001603 RID: 5635 RVA: 0x000871FA File Offset: 0x000853FA
		public unsafe static int InitialSlotTableSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LocalDataStoreMgr.NativeFieldInfoPtr_InitialSlotTableSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalDataStoreMgr.NativeFieldInfoPtr_InitialSlotTableSize, (void*)(&value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x0008720C File Offset: 0x0008540C
		// (set) Token: 0x06001605 RID: 5637 RVA: 0x0008722A File Offset: 0x0008542A
		public unsafe static int SlotTableDoubleThreshold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LocalDataStoreMgr.NativeFieldInfoPtr_SlotTableDoubleThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalDataStoreMgr.NativeFieldInfoPtr_SlotTableDoubleThreshold, (void*)(&value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x0008723C File Offset: 0x0008543C
		// (set) Token: 0x06001607 RID: 5639 RVA: 0x0008725A File Offset: 0x0008545A
		public unsafe static int LargeSlotTableSizeIncrease
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LocalDataStoreMgr.NativeFieldInfoPtr_LargeSlotTableSizeIncrease, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LocalDataStoreMgr.NativeFieldInfoPtr_LargeSlotTableSizeIncrease, (void*)(&value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x0008726C File Offset: 0x0008546C
		// (set) Token: 0x06001609 RID: 5641 RVA: 0x000872A0 File Offset: 0x000854A0
		public unsafe Il2CppStructArray<bool> m_SlotInfoTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_SlotInfoTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_SlotInfoTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x000872C8 File Offset: 0x000854C8
		// (set) Token: 0x0600160B RID: 5643 RVA: 0x000872F0 File Offset: 0x000854F0
		public unsafe int m_FirstAvailableSlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_FirstAvailableSlot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_FirstAvailableSlot)) = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x00087314 File Offset: 0x00085514
		// (set) Token: 0x0600160D RID: 5645 RVA: 0x00087348 File Offset: 0x00085548
		public unsafe List<LocalDataStore> m_ManagedLocalDataStores
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_ManagedLocalDataStores);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LocalDataStore>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_ManagedLocalDataStores), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x00087370 File Offset: 0x00085570
		// (set) Token: 0x0600160F RID: 5647 RVA: 0x000873A4 File Offset: 0x000855A4
		public unsafe Dictionary<string, LocalDataStoreSlot> m_KeyToSlotMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_KeyToSlotMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, LocalDataStoreSlot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_KeyToSlotMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x000873CC File Offset: 0x000855CC
		// (set) Token: 0x06001611 RID: 5649 RVA: 0x000873F4 File Offset: 0x000855F4
		public unsafe long m_CookieGenerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_CookieGenerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreMgr.NativeFieldInfoPtr_m_CookieGenerator)) = value;
			}
		}

		// Token: 0x04001433 RID: 5171
		private static readonly IntPtr NativeFieldInfoPtr_InitialSlotTableSize;

		// Token: 0x04001434 RID: 5172
		private static readonly IntPtr NativeFieldInfoPtr_SlotTableDoubleThreshold;

		// Token: 0x04001435 RID: 5173
		private static readonly IntPtr NativeFieldInfoPtr_LargeSlotTableSizeIncrease;

		// Token: 0x04001436 RID: 5174
		private static readonly IntPtr NativeFieldInfoPtr_m_SlotInfoTable;

		// Token: 0x04001437 RID: 5175
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstAvailableSlot;

		// Token: 0x04001438 RID: 5176
		private static readonly IntPtr NativeFieldInfoPtr_m_ManagedLocalDataStores;

		// Token: 0x04001439 RID: 5177
		private static readonly IntPtr NativeFieldInfoPtr_m_KeyToSlotMap;

		// Token: 0x0400143A RID: 5178
		private static readonly IntPtr NativeFieldInfoPtr_m_CookieGenerator;

		// Token: 0x0400143B RID: 5179
		private static readonly IntPtr NativeMethodInfoPtr_CreateLocalDataStore_Public_LocalDataStoreHolder_0;

		// Token: 0x0400143C RID: 5180
		private static readonly IntPtr NativeMethodInfoPtr_DeleteLocalDataStore_Public_Void_LocalDataStore_0;

		// Token: 0x0400143D RID: 5181
		private static readonly IntPtr NativeMethodInfoPtr_AllocateDataSlot_Public_LocalDataStoreSlot_0;

		// Token: 0x0400143E RID: 5182
		private static readonly IntPtr NativeMethodInfoPtr_AllocateNamedDataSlot_Public_LocalDataStoreSlot_String_0;

		// Token: 0x0400143F RID: 5183
		private static readonly IntPtr NativeMethodInfoPtr_GetNamedDataSlot_Public_LocalDataStoreSlot_String_0;

		// Token: 0x04001440 RID: 5184
		private static readonly IntPtr NativeMethodInfoPtr_FreeNamedDataSlot_Public_Void_String_0;

		// Token: 0x04001441 RID: 5185
		private static readonly IntPtr NativeMethodInfoPtr_FreeDataSlot_Internal_Void_Int32_Int64_0;

		// Token: 0x04001442 RID: 5186
		private static readonly IntPtr NativeMethodInfoPtr_ValidateSlot_Public_Void_LocalDataStoreSlot_0;

		// Token: 0x04001443 RID: 5187
		private static readonly IntPtr NativeMethodInfoPtr_GetSlotTableLength_Internal_Int32_0;

		// Token: 0x04001444 RID: 5188
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
