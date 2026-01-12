using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200035B RID: 859
	public sealed class StylePropertyValue : ValueType
	{
		// Token: 0x06002E92 RID: 11922 RVA: 0x000DA030 File Offset: 0x000D8230
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyValue()
		{
			Il2CppClassPointerStore<StylePropertyValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StylePropertyValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyValue>.NativeClassPtr);
			StylePropertyValue.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyValue>.NativeClassPtr, "sheet");
			StylePropertyValue.NativeFieldInfoPtr_handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyValue>.NativeClassPtr, "handle");
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x0000679C File Offset: 0x0000499C
		public StylePropertyValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000DA088 File Offset: 0x000D8288
		public StylePropertyValue()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyValue>.NativeClassPtr))
		{
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x000DA09C File Offset: 0x000D829C
		// (set) Token: 0x06002E96 RID: 11926 RVA: 0x000DA0D0 File Offset: 0x000D82D0
		public unsafe StyleSheet sheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValue.NativeFieldInfoPtr_sheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValue.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000DA0F8 File Offset: 0x000D82F8
		// (set) Token: 0x06002E98 RID: 11928 RVA: 0x000DA120 File Offset: 0x000D8320
		public unsafe StyleValueHandle handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValue.NativeFieldInfoPtr_handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyValue.NativeFieldInfoPtr_handle)) = value;
			}
		}

		// Token: 0x040020FE RID: 8446
		private static readonly IntPtr NativeFieldInfoPtr_sheet;

		// Token: 0x040020FF RID: 8447
		private static readonly IntPtr NativeFieldInfoPtr_handle;
	}
}
