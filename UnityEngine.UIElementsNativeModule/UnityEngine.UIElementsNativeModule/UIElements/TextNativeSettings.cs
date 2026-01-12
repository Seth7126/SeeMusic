using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003E RID: 62
	public sealed class TextNativeSettings : ValueType
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00008064 File Offset: 0x00006264
		// Note: this type is marked as 'beforefieldinit'.
		static TextNativeSettings()
		{
			Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements", "TextNativeSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr);
			TextNativeSettings.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "text");
			TextNativeSettings.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "font");
			TextNativeSettings.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "size");
			TextNativeSettings.NativeFieldInfoPtr_scaling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "scaling");
			TextNativeSettings.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "style");
			TextNativeSettings.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "color");
			TextNativeSettings.NativeFieldInfoPtr_anchor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "anchor");
			TextNativeSettings.NativeFieldInfoPtr_wordWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "wordWrap");
			TextNativeSettings.NativeFieldInfoPtr_wordWrapWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "wordWrapWidth");
			TextNativeSettings.NativeFieldInfoPtr_richText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr, "richText");
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000815C File Offset: 0x0000635C
		public TextNativeSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00008165 File Offset: 0x00006365
		public TextNativeSettings()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextNativeSettings>.NativeClassPtr))
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00008178 File Offset: 0x00006378
		// (set) Token: 0x060001BB RID: 443 RVA: 0x000081A1 File Offset: 0x000063A1
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000081C8 File Offset: 0x000063C8
		// (set) Token: 0x060001BD RID: 445 RVA: 0x000081FC File Offset: 0x000063FC
		public unsafe Font font
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_font);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00008224 File Offset: 0x00006424
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000824C File Offset: 0x0000644C
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00008270 File Offset: 0x00006470
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00008298 File Offset: 0x00006498
		public unsafe float scaling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_scaling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_scaling)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000082BC File Offset: 0x000064BC
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x000082E4 File Offset: 0x000064E4
		public unsafe FontStyle style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_style);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_style)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00008308 File Offset: 0x00006508
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00008330 File Offset: 0x00006530
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00008354 File Offset: 0x00006554
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000837C File Offset: 0x0000657C
		public unsafe TextAnchor anchor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_anchor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_anchor)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000083A0 File Offset: 0x000065A0
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000083C8 File Offset: 0x000065C8
		public unsafe bool wordWrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_wordWrap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_wordWrap)) = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000083EC File Offset: 0x000065EC
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00008414 File Offset: 0x00006614
		public unsafe float wordWrapWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_wordWrapWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_wordWrapWidth)) = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00008438 File Offset: 0x00006638
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00008460 File Offset: 0x00006660
		public unsafe bool richText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_richText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextNativeSettings.NativeFieldInfoPtr_richText)) = value;
			}
		}

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeFieldInfoPtr_font;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeFieldInfoPtr_scaling;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeFieldInfoPtr_style;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeFieldInfoPtr_anchor;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeFieldInfoPtr_wordWrap;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_wordWrapWidth;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_richText;
	}
}
