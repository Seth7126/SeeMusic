using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001CD RID: 461
	public sealed class LocalDataStoreSlot : Object
	{
		// Token: 0x060015E9 RID: 5609 RVA: 0x00086914 File Offset: 0x00084B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1275002, XrefRangeEnd = 1275004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalDataStoreSlot(LocalDataStoreMgr mgr, int slot, long cookie)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cookie;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreSlot.NativeMethodInfoPtr__ctor_Internal_Void_LocalDataStoreMgr_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060015EA RID: 5610 RVA: 0x0008699C File Offset: 0x00084B9C
		public unsafe LocalDataStoreMgr Manager
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreSlot.NativeMethodInfoPtr_get_Manager_Internal_get_LocalDataStoreMgr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalDataStoreMgr>(intPtr3) : null;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x000869F4 File Offset: 0x00084BF4
		public unsafe int Slot
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreSlot.NativeMethodInfoPtr_get_Slot_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x00086A44 File Offset: 0x00084C44
		public unsafe long Cookie
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreSlot.NativeMethodInfoPtr_get_Cookie_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00086A94 File Offset: 0x00084C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1275004, XrefRangeEnd = 1275010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LocalDataStoreSlot.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x00086AD8 File Offset: 0x00084CD8
		// Note: this type is marked as 'beforefieldinit'.
		static LocalDataStoreSlot()
		{
			Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "LocalDataStoreSlot");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr);
			LocalDataStoreSlot.NativeFieldInfoPtr_m_mgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, "m_mgr");
			LocalDataStoreSlot.NativeFieldInfoPtr_m_slot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, "m_slot");
			LocalDataStoreSlot.NativeFieldInfoPtr_m_cookie = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, "m_cookie");
			LocalDataStoreSlot.NativeMethodInfoPtr__ctor_Internal_Void_LocalDataStoreMgr_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, 100666757);
			LocalDataStoreSlot.NativeMethodInfoPtr_get_Manager_Internal_get_LocalDataStoreMgr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, 100666758);
			LocalDataStoreSlot.NativeMethodInfoPtr_get_Slot_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, 100666759);
			LocalDataStoreSlot.NativeMethodInfoPtr_get_Cookie_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, 100666760);
			LocalDataStoreSlot.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LocalDataStoreSlot>.NativeClassPtr, 100666761);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x0000215C File Offset: 0x0000035C
		public LocalDataStoreSlot(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x00086BA8 File Offset: 0x00084DA8
		// (set) Token: 0x060015F1 RID: 5617 RVA: 0x00086BDC File Offset: 0x00084DDC
		public unsafe LocalDataStoreMgr m_mgr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_mgr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalDataStoreMgr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_mgr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x00086C04 File Offset: 0x00084E04
		// (set) Token: 0x060015F3 RID: 5619 RVA: 0x00086C2C File Offset: 0x00084E2C
		public unsafe int m_slot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_slot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_slot)) = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060015F4 RID: 5620 RVA: 0x00086C50 File Offset: 0x00084E50
		// (set) Token: 0x060015F5 RID: 5621 RVA: 0x00086C78 File Offset: 0x00084E78
		public unsafe long m_cookie
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_cookie);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LocalDataStoreSlot.NativeFieldInfoPtr_m_cookie)) = value;
			}
		}

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeFieldInfoPtr_m_mgr;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeFieldInfoPtr_m_slot;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeFieldInfoPtr_m_cookie;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LocalDataStoreMgr_Int32_Int64_0;

		// Token: 0x0400142F RID: 5167
		private static readonly IntPtr NativeMethodInfoPtr_get_Manager_Internal_get_LocalDataStoreMgr_0;

		// Token: 0x04001430 RID: 5168
		private static readonly IntPtr NativeMethodInfoPtr_get_Slot_Internal_get_Int32_0;

		// Token: 0x04001431 RID: 5169
		private static readonly IntPtr NativeMethodInfoPtr_get_Cookie_Internal_get_Int64_0;

		// Token: 0x04001432 RID: 5170
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
