using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000027 RID: 39
	public class XStreamingElement : Object
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x0000BC64 File Offset: 0x00009E64
		// Note: this type is marked as 'beforefieldinit'.
		static XStreamingElement()
		{
			Il2CppClassPointerStore<XStreamingElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "XStreamingElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XStreamingElement>.NativeClassPtr);
			XStreamingElement.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XStreamingElement>.NativeClassPtr, "name");
			XStreamingElement.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XStreamingElement>.NativeClassPtr, "content");
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002198 File Offset: 0x00000398
		public XStreamingElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000BCBC File Offset: 0x00009EBC
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000BCF0 File Offset: 0x00009EF0
		public unsafe XName name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XStreamingElement.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XStreamingElement.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000BD18 File Offset: 0x00009F18
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000BD4C File Offset: 0x00009F4C
		public unsafe Object content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XStreamingElement.NativeFieldInfoPtr_content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XStreamingElement.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeFieldInfoPtr_content;
	}
}
