using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class UnifiedReceipt : Object
	{
		// Token: 0x0600018B RID: 395 RVA: 0x00009828 File Offset: 0x00007A28
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnifiedReceipt()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnifiedReceipt.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009874 File Offset: 0x00007A74
		// Note: this type is marked as 'beforefieldinit'.
		static UnifiedReceipt()
		{
			Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "UnifiedReceipt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr);
			UnifiedReceipt.NativeFieldInfoPtr_Payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr, "Payload");
			UnifiedReceipt.NativeFieldInfoPtr_Store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr, "Store");
			UnifiedReceipt.NativeFieldInfoPtr_TransactionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr, "TransactionID");
			UnifiedReceipt.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnifiedReceipt>.NativeClassPtr, 100663476);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000027B0 File Offset: 0x000009B0
		public UnifiedReceipt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600018E RID: 398 RVA: 0x000098F4 File Offset: 0x00007AF4
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000991D File Offset: 0x00007B1D
		public unsafe string Payload
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_Payload);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_Payload), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009944 File Offset: 0x00007B44
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000996D File Offset: 0x00007B6D
		public unsafe string Store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_Store);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_Store), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00009994 File Offset: 0x00007B94
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000099BD File Offset: 0x00007BBD
		public unsafe string TransactionID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_TransactionID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnifiedReceipt.NativeFieldInfoPtr_TransactionID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeFieldInfoPtr_Payload;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeFieldInfoPtr_Store;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeFieldInfoPtr_TransactionID;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
