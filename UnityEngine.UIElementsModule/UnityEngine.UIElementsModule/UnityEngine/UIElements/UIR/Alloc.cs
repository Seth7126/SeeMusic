using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200033D RID: 829
	public sealed class Alloc : ValueType
	{
		// Token: 0x06002C3A RID: 11322 RVA: 0x000CEA2C File Offset: 0x000CCC2C
		// Note: this type is marked as 'beforefieldinit'.
		static Alloc()
		{
			Il2CppClassPointerStore<Alloc>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "Alloc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Alloc>.NativeClassPtr);
			Alloc.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alloc>.NativeClassPtr, "start");
			Alloc.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alloc>.NativeClassPtr, "size");
			Alloc.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alloc>.NativeClassPtr, "handle");
			Alloc.NativeFieldInfoPtr_shortLived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Alloc>.NativeClassPtr, "shortLived");
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x0000679C File Offset: 0x0000499C
		public Alloc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x000CEAAC File Offset: 0x000CCCAC
		public Alloc()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Alloc>.NativeClassPtr))
		{
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06002C3D RID: 11325 RVA: 0x000CEAC0 File Offset: 0x000CCCC0
		// (set) Token: 0x06002C3E RID: 11326 RVA: 0x000CEAE8 File Offset: 0x000CCCE8
		public unsafe uint start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x000CEB0C File Offset: 0x000CCD0C
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x000CEB34 File Offset: 0x000CCD34
		public unsafe uint size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x000CEB58 File Offset: 0x000CCD58
		// (set) Token: 0x06002C42 RID: 11330 RVA: 0x000CEB8C File Offset: 0x000CCD8C
		public unsafe Object handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_handle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_handle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06002C43 RID: 11331 RVA: 0x000CEBB4 File Offset: 0x000CCDB4
		// (set) Token: 0x06002C44 RID: 11332 RVA: 0x000CEBDC File Offset: 0x000CCDDC
		public unsafe bool shortLived
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_shortLived);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Alloc.NativeFieldInfoPtr_shortLived)) = value;
			}
		}

		// Token: 0x04001EDD RID: 7901
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x04001EDE RID: 7902
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x04001EDF RID: 7903
		private static readonly IntPtr NativeFieldInfoPtr_handle;

		// Token: 0x04001EE0 RID: 7904
		private static readonly IntPtr NativeFieldInfoPtr_shortLived;
	}
}
