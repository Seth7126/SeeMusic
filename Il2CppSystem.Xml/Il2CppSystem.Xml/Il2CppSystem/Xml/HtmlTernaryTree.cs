using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000024 RID: 36
	public class HtmlTernaryTree : Object
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0000DE64 File Offset: 0x0000C064
		// Note: this type is marked as 'beforefieldinit'.
		static HtmlTernaryTree()
		{
			Il2CppClassPointerStore<HtmlTernaryTree>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "HtmlTernaryTree");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HtmlTernaryTree>.NativeClassPtr);
			HtmlTernaryTree.NativeFieldInfoPtr_htmlElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HtmlTernaryTree>.NativeClassPtr, "htmlElements");
			HtmlTernaryTree.NativeFieldInfoPtr_htmlAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HtmlTernaryTree>.NativeClassPtr, "htmlAttributes");
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000021EC File Offset: 0x000003EC
		public HtmlTernaryTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000DEBC File Offset: 0x0000C0BC
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000DEE7 File Offset: 0x0000C0E7
		public unsafe static Il2CppStructArray<byte> htmlElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HtmlTernaryTree.NativeFieldInfoPtr_htmlElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HtmlTernaryTree.NativeFieldInfoPtr_htmlElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000DF27 File Offset: 0x0000C127
		public unsafe static Il2CppStructArray<byte> htmlAttributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HtmlTernaryTree.NativeFieldInfoPtr_htmlAttributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HtmlTernaryTree.NativeFieldInfoPtr_htmlAttributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeFieldInfoPtr_htmlElements;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeFieldInfoPtr_htmlAttributes;
	}
}
