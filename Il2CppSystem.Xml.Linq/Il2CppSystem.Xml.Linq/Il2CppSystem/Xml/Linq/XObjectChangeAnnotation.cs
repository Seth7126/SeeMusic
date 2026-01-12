using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000024 RID: 36
	public class XObjectChangeAnnotation : Object
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x0000B474 File Offset: 0x00009674
		// Note: this type is marked as 'beforefieldinit'.
		static XObjectChangeAnnotation()
		{
			Il2CppClassPointerStore<XObjectChangeAnnotation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XObjectChangeAnnotation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XObjectChangeAnnotation>.NativeClassPtr);
			XObjectChangeAnnotation.NativeFieldInfoPtr_changing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeAnnotation>.NativeClassPtr, "changing");
			XObjectChangeAnnotation.NativeFieldInfoPtr_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XObjectChangeAnnotation>.NativeClassPtr, "changed");
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002198 File Offset: 0x00000398
		public XObjectChangeAnnotation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000B4CC File Offset: 0x000096CC
		// (set) Token: 0x060001CB RID: 459 RVA: 0x0000B500 File Offset: 0x00009700
		public unsafe EventHandler<XObjectChangeEventArgs> changing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeAnnotation.NativeFieldInfoPtr_changing);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<XObjectChangeEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeAnnotation.NativeFieldInfoPtr_changing), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000B528 File Offset: 0x00009728
		// (set) Token: 0x060001CD RID: 461 RVA: 0x0000B55C File Offset: 0x0000975C
		public unsafe EventHandler<XObjectChangeEventArgs> changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeAnnotation.NativeFieldInfoPtr_changed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandler<XObjectChangeEventArgs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XObjectChangeAnnotation.NativeFieldInfoPtr_changed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeFieldInfoPtr_changing;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_changed;
	}
}
