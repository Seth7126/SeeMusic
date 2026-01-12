using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000490 RID: 1168
	[Serializable]
	public class Header : Object
	{
		// Token: 0x0600388B RID: 14475 RVA: 0x00139754 File Offset: 0x00137954
		// Note: this type is marked as 'beforefieldinit'.
		static Header()
		{
			Il2CppClassPointerStore<Header>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "Header");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Header>.NativeClassPtr);
			Header.NativeFieldInfoPtr_HeaderNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Header>.NativeClassPtr, "HeaderNamespace");
			Header.NativeFieldInfoPtr_MustUnderstand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Header>.NativeClassPtr, "MustUnderstand");
			Header.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Header>.NativeClassPtr, "Name");
			Header.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Header>.NativeClassPtr, "Value");
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x0000215C File Offset: 0x0000035C
		public Header(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x001397D4 File Offset: 0x001379D4
		// (set) Token: 0x0600388E RID: 14478 RVA: 0x001397FD File Offset: 0x001379FD
		public unsafe string HeaderNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_HeaderNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_HeaderNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x0600388F RID: 14479 RVA: 0x00139824 File Offset: 0x00137A24
		// (set) Token: 0x06003890 RID: 14480 RVA: 0x0013984C File Offset: 0x00137A4C
		public unsafe bool MustUnderstand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_MustUnderstand);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_MustUnderstand)) = value;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06003891 RID: 14481 RVA: 0x00139870 File Offset: 0x00137A70
		// (set) Token: 0x06003892 RID: 14482 RVA: 0x00139899 File Offset: 0x00137A99
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06003893 RID: 14483 RVA: 0x001398C0 File Offset: 0x00137AC0
		// (set) Token: 0x06003894 RID: 14484 RVA: 0x001398F4 File Offset: 0x00137AF4
		public unsafe Object Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_Value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Header.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003080 RID: 12416
		private static readonly IntPtr NativeFieldInfoPtr_HeaderNamespace;

		// Token: 0x04003081 RID: 12417
		private static readonly IntPtr NativeFieldInfoPtr_MustUnderstand;

		// Token: 0x04003082 RID: 12418
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04003083 RID: 12419
		private static readonly IntPtr NativeFieldInfoPtr_Value;
	}
}
