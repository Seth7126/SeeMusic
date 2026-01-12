using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200009D RID: 157
	[Serializable]
	public class StoreID : Object
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0001CE94 File Offset: 0x0001B094
		// Note: this type is marked as 'beforefieldinit'.
		static StoreID()
		{
			Il2CppClassPointerStore<StoreID>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "StoreID");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreID>.NativeClassPtr);
			StoreID.NativeFieldInfoPtr_store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreID>.NativeClassPtr, "store");
			StoreID.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StoreID>.NativeClassPtr, "id");
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00002510 File Offset: 0x00000710
		public StoreID(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0001CEEC File Offset: 0x0001B0EC
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x0001CF15 File Offset: 0x0001B115
		public unsafe string store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreID.NativeFieldInfoPtr_store);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreID.NativeFieldInfoPtr_store), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001CF3C File Offset: 0x0001B13C
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0001CF65 File Offset: 0x0001B165
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreID.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StoreID.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeFieldInfoPtr_store;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeFieldInfoPtr_id;
	}
}
