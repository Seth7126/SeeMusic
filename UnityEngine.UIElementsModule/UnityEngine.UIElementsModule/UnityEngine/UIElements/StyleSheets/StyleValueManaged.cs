using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000368 RID: 872
	public sealed class StyleValueManaged : ValueType
	{
		// Token: 0x06002F29 RID: 12073 RVA: 0x000DCF50 File Offset: 0x000DB150
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueManaged()
		{
			Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleValueManaged");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr);
			StyleValueManaged.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr, "id");
			StyleValueManaged.NativeFieldInfoPtr_keyword = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr, "keyword");
			StyleValueManaged.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr, "value");
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleValueManaged(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000DCFBC File Offset: 0x000DB1BC
		public StyleValueManaged()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleValueManaged>.NativeClassPtr))
		{
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06002F2C RID: 12076 RVA: 0x000DCFD0 File Offset: 0x000DB1D0
		// (set) Token: 0x06002F2D RID: 12077 RVA: 0x000DCFF8 File Offset: 0x000DB1F8
		public unsafe StylePropertyId id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_id)) = value;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06002F2E RID: 12078 RVA: 0x000DD01C File Offset: 0x000DB21C
		// (set) Token: 0x06002F2F RID: 12079 RVA: 0x000DD044 File Offset: 0x000DB244
		public unsafe StyleKeyword keyword
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_keyword);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_keyword)) = value;
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x000DD068 File Offset: 0x000DB268
		// (set) Token: 0x06002F31 RID: 12081 RVA: 0x000DD09C File Offset: 0x000DB29C
		public unsafe Object value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValueManaged.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400216F RID: 8559
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x04002170 RID: 8560
		private static readonly IntPtr NativeFieldInfoPtr_keyword;

		// Token: 0x04002171 RID: 8561
		private static readonly IntPtr NativeFieldInfoPtr_value;
	}
}
