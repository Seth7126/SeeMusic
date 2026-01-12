using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000313 RID: 787
	public sealed class TextureEntry : ValueType
	{
		// Token: 0x060029C4 RID: 10692 RVA: 0x000C3F08 File Offset: 0x000C2108
		// Note: this type is marked as 'beforefieldinit'.
		static TextureEntry()
		{
			Il2CppClassPointerStore<TextureEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "TextureEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureEntry>.NativeClassPtr);
			TextureEntry.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureEntry>.NativeClassPtr, "source");
			TextureEntry.NativeFieldInfoPtr_actual = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureEntry>.NativeClassPtr, "actual");
			TextureEntry.NativeFieldInfoPtr_replaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureEntry>.NativeClassPtr, "replaced");
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x0000679C File Offset: 0x0000499C
		public TextureEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000C3F74 File Offset: 0x000C2174
		public TextureEntry()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureEntry>.NativeClassPtr))
		{
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060029C7 RID: 10695 RVA: 0x000C3F88 File Offset: 0x000C2188
		// (set) Token: 0x060029C8 RID: 10696 RVA: 0x000C3FBC File Offset: 0x000C21BC
		public unsafe Texture source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x000C3FE4 File Offset: 0x000C21E4
		// (set) Token: 0x060029CA RID: 10698 RVA: 0x000C400C File Offset: 0x000C220C
		public unsafe TextureId actual
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_actual);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_actual)) = value;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060029CB RID: 10699 RVA: 0x000C4030 File Offset: 0x000C2230
		// (set) Token: 0x060029CC RID: 10700 RVA: 0x000C4058 File Offset: 0x000C2258
		public unsafe bool replaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_replaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureEntry.NativeFieldInfoPtr_replaced)) = value;
			}
		}

		// Token: 0x04001D31 RID: 7473
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x04001D32 RID: 7474
		private static readonly IntPtr NativeFieldInfoPtr_actual;

		// Token: 0x04001D33 RID: 7475
		private static readonly IntPtr NativeFieldInfoPtr_replaced;
	}
}
