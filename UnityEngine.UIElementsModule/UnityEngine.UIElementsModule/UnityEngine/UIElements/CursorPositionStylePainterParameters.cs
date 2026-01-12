using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200007C RID: 124
	public sealed class CursorPositionStylePainterParameters : ValueType
	{
		// Token: 0x0600053F RID: 1343 RVA: 0x00019FAC File Offset: 0x000181AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 625643, RefRangeEnd = 625646, XrefRangeStart = 625632, XrefRangeEnd = 625643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CursorPositionStylePainterParameters GetDefault(VisualElement ve, string text)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CursorPositionStylePainterParameters.NativeMethodInfoPtr_GetDefault_Public_Static_CursorPositionStylePainterParameters_VisualElement_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CursorPositionStylePainterParameters(intPtr);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001A018 File Offset: 0x00018218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 625648, RefRangeEnd = 625649, XrefRangeStart = 625646, XrefRangeEnd = 625648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextNativeSettings GetTextNativeSettings(float scaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scaling;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CursorPositionStylePainterParameters.NativeMethodInfoPtr_GetTextNativeSettings_Internal_TextNativeSettings_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TextNativeSettings(intPtr);
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001A07C File Offset: 0x0001827C
		// Note: this type is marked as 'beforefieldinit'.
		static CursorPositionStylePainterParameters()
		{
			Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CursorPositionStylePainterParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr);
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "rect");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "text");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "font");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "fontSize");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "fontStyle");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_anchor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "anchor");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_wordWrapWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "wordWrapWidth");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_richText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "richText");
			CursorPositionStylePainterParameters.NativeFieldInfoPtr_cursorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, "cursorIndex");
			CursorPositionStylePainterParameters.NativeMethodInfoPtr_GetDefault_Public_Static_CursorPositionStylePainterParameters_VisualElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, 100663899);
			CursorPositionStylePainterParameters.NativeMethodInfoPtr_GetTextNativeSettings_Internal_TextNativeSettings_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr, 100663900);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0000679C File Offset: 0x0000499C
		public CursorPositionStylePainterParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001A188 File Offset: 0x00018388
		public CursorPositionStylePainterParameters()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CursorPositionStylePainterParameters>.NativeClassPtr))
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001A19C File Offset: 0x0001839C
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0001A1C4 File Offset: 0x000183C4
		public unsafe Rect rect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_rect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_rect)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001A1E8 File Offset: 0x000183E8
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0001A211 File Offset: 0x00018411
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001A238 File Offset: 0x00018438
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0001A26C File Offset: 0x0001846C
		public unsafe Font font
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_font);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001A294 File Offset: 0x00018494
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0001A2BC File Offset: 0x000184BC
		public unsafe int fontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontSize)) = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001A2E0 File Offset: 0x000184E0
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001A308 File Offset: 0x00018508
		public unsafe FontStyle fontStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_fontStyle)) = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001A32C File Offset: 0x0001852C
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0001A354 File Offset: 0x00018554
		public unsafe TextAnchor anchor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_anchor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_anchor)) = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001A378 File Offset: 0x00018578
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001A3A0 File Offset: 0x000185A0
		public unsafe float wordWrapWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_wordWrapWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_wordWrapWidth)) = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001A3C4 File Offset: 0x000185C4
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001A3EC File Offset: 0x000185EC
		public unsafe bool richText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_richText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_richText)) = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001A410 File Offset: 0x00018610
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0001A438 File Offset: 0x00018638
		public unsafe int cursorIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_cursorIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CursorPositionStylePainterParameters.NativeFieldInfoPtr_cursorIndex)) = value;
			}
		}

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_rect;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeFieldInfoPtr_font;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeFieldInfoPtr_fontSize;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeFieldInfoPtr_anchor;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeFieldInfoPtr_wordWrapWidth;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeFieldInfoPtr_richText;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeFieldInfoPtr_cursorIndex;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_GetDefault_Public_Static_CursorPositionStylePainterParameters_VisualElement_String_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_GetTextNativeSettings_Internal_TextNativeSettings_Single_0;
	}
}
