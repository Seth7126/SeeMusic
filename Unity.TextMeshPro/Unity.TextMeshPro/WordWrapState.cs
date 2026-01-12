using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200001E RID: 30
	public sealed class WordWrapState : ValueType
	{
		// Token: 0x06000284 RID: 644 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		// Note: this type is marked as 'beforefieldinit'.
		static WordWrapState()
		{
			Il2CppClassPointerStore<WordWrapState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "WordWrapState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr);
			WordWrapState.NativeFieldInfoPtr_previous_WordBreak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "previous_WordBreak");
			WordWrapState.NativeFieldInfoPtr_total_CharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "total_CharacterCount");
			WordWrapState.NativeFieldInfoPtr_visible_CharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visible_CharacterCount");
			WordWrapState.NativeFieldInfoPtr_visible_SpriteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visible_SpriteCount");
			WordWrapState.NativeFieldInfoPtr_visible_LinkCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visible_LinkCount");
			WordWrapState.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "firstCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_firstVisibleCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "firstVisibleCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lastCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_lastVisibleCharIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lastVisibleCharIndex");
			WordWrapState.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineNumber");
			WordWrapState.NativeFieldInfoPtr_maxCapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxCapHeight");
			WordWrapState.NativeFieldInfoPtr_maxAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxAscender");
			WordWrapState.NativeFieldInfoPtr_maxDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxDescender");
			WordWrapState.NativeFieldInfoPtr_startOfLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "startOfLineAscender");
			WordWrapState.NativeFieldInfoPtr_maxLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxLineAscender");
			WordWrapState.NativeFieldInfoPtr_maxLineDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxLineDescender");
			WordWrapState.NativeFieldInfoPtr_pageAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "pageAscender");
			WordWrapState.NativeFieldInfoPtr_horizontalAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "horizontalAlignment");
			WordWrapState.NativeFieldInfoPtr_marginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "marginLeft");
			WordWrapState.NativeFieldInfoPtr_marginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "marginRight");
			WordWrapState.NativeFieldInfoPtr_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "xAdvance");
			WordWrapState.NativeFieldInfoPtr_preferredWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "preferredWidth");
			WordWrapState.NativeFieldInfoPtr_preferredHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "preferredHeight");
			WordWrapState.NativeFieldInfoPtr_previousLineScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "previousLineScale");
			WordWrapState.NativeFieldInfoPtr_wordCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "wordCount");
			WordWrapState.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontStyle");
			WordWrapState.NativeFieldInfoPtr_italicAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "italicAngle");
			WordWrapState.NativeFieldInfoPtr_fontScaleMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontScaleMultiplier");
			WordWrapState.NativeFieldInfoPtr_currentFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentFontSize");
			WordWrapState.NativeFieldInfoPtr_baselineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "baselineOffset");
			WordWrapState.NativeFieldInfoPtr_lineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineOffset");
			WordWrapState.NativeFieldInfoPtr_isDrivenLineSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "isDrivenLineSpacing");
			WordWrapState.NativeFieldInfoPtr_glyphHorizontalAdvanceAdjustment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "glyphHorizontalAdvanceAdjustment");
			WordWrapState.NativeFieldInfoPtr_cSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "cSpace");
			WordWrapState.NativeFieldInfoPtr_mSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "mSpace");
			WordWrapState.NativeFieldInfoPtr_textInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "textInfo");
			WordWrapState.NativeFieldInfoPtr_lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineInfo");
			WordWrapState.NativeFieldInfoPtr_vertexColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "vertexColor");
			WordWrapState.NativeFieldInfoPtr_underlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "underlineColor");
			WordWrapState.NativeFieldInfoPtr_strikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "strikethroughColor");
			WordWrapState.NativeFieldInfoPtr_highlightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "highlightColor");
			WordWrapState.NativeFieldInfoPtr_basicStyleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "basicStyleStack");
			WordWrapState.NativeFieldInfoPtr_italicAngleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "italicAngleStack");
			WordWrapState.NativeFieldInfoPtr_colorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "colorStack");
			WordWrapState.NativeFieldInfoPtr_underlineColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "underlineColorStack");
			WordWrapState.NativeFieldInfoPtr_strikethroughColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "strikethroughColorStack");
			WordWrapState.NativeFieldInfoPtr_highlightColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "highlightColorStack");
			WordWrapState.NativeFieldInfoPtr_highlightStateStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "highlightStateStack");
			WordWrapState.NativeFieldInfoPtr_colorGradientStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "colorGradientStack");
			WordWrapState.NativeFieldInfoPtr_sizeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "sizeStack");
			WordWrapState.NativeFieldInfoPtr_indentStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "indentStack");
			WordWrapState.NativeFieldInfoPtr_fontWeightStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontWeightStack");
			WordWrapState.NativeFieldInfoPtr_styleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "styleStack");
			WordWrapState.NativeFieldInfoPtr_baselineStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "baselineStack");
			WordWrapState.NativeFieldInfoPtr_actionStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "actionStack");
			WordWrapState.NativeFieldInfoPtr_materialReferenceStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "materialReferenceStack");
			WordWrapState.NativeFieldInfoPtr_lineJustificationStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineJustificationStack");
			WordWrapState.NativeFieldInfoPtr_spriteAnimationID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "spriteAnimationID");
			WordWrapState.NativeFieldInfoPtr_currentFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentFontAsset");
			WordWrapState.NativeFieldInfoPtr_currentSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentSpriteAsset");
			WordWrapState.NativeFieldInfoPtr_currentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentMaterial");
			WordWrapState.NativeFieldInfoPtr_currentMaterialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentMaterialIndex");
			WordWrapState.NativeFieldInfoPtr_meshExtents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "meshExtents");
			WordWrapState.NativeFieldInfoPtr_tagNoParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "tagNoParsing");
			WordWrapState.NativeFieldInfoPtr_isNonBreakingSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "isNonBreakingSpace");
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00003C5C File Offset: 0x00001E5C
		public WordWrapState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000DF14 File Offset: 0x0000C114
		public WordWrapState()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr))
		{
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000DF28 File Offset: 0x0000C128
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000DF50 File Offset: 0x0000C150
		public unsafe int previous_WordBreak
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previous_WordBreak);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previous_WordBreak)) = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000DF74 File Offset: 0x0000C174
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000DF9C File Offset: 0x0000C19C
		public unsafe int total_CharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_total_CharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_total_CharacterCount)) = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000DFE8 File Offset: 0x0000C1E8
		public unsafe int visible_CharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_CharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_CharacterCount)) = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000E00C File Offset: 0x0000C20C
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000E034 File Offset: 0x0000C234
		public unsafe int visible_SpriteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_SpriteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_SpriteCount)) = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000E058 File Offset: 0x0000C258
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000E080 File Offset: 0x0000C280
		public unsafe int visible_LinkCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_LinkCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visible_LinkCount)) = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000E0A4 File Offset: 0x0000C2A4
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000E0CC File Offset: 0x0000C2CC
		public unsafe int firstCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_firstCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_firstCharacterIndex)) = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000E118 File Offset: 0x0000C318
		public unsafe int firstVisibleCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_firstVisibleCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_firstVisibleCharacterIndex)) = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000E13C File Offset: 0x0000C33C
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000E164 File Offset: 0x0000C364
		public unsafe int lastCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lastCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lastCharacterIndex)) = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000E188 File Offset: 0x0000C388
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000E1B0 File Offset: 0x0000C3B0
		public unsafe int lastVisibleCharIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lastVisibleCharIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lastVisibleCharIndex)) = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000E220 File Offset: 0x0000C420
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000E248 File Offset: 0x0000C448
		public unsafe float maxCapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxCapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxCapHeight)) = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000E26C File Offset: 0x0000C46C
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000E294 File Offset: 0x0000C494
		public unsafe float maxAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxAscender)) = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x0000E2E0 File Offset: 0x0000C4E0
		public unsafe float maxDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxDescender)) = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000E304 File Offset: 0x0000C504
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000E32C File Offset: 0x0000C52C
		public unsafe float startOfLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_startOfLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_startOfLineAscender)) = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000E350 File Offset: 0x0000C550
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000E378 File Offset: 0x0000C578
		public unsafe float maxLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxLineAscender)) = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000E39C File Offset: 0x0000C59C
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		public unsafe float maxLineDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxLineDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_maxLineDescender)) = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000E410 File Offset: 0x0000C610
		public unsafe float pageAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_pageAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_pageAscender)) = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000E434 File Offset: 0x0000C634
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000E45C File Offset: 0x0000C65C
		public unsafe HorizontalAlignmentOptions horizontalAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_horizontalAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_horizontalAlignment)) = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000E480 File Offset: 0x0000C680
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		public unsafe float marginLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_marginLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_marginLeft)) = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		public unsafe float marginRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_marginRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_marginRight)) = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000E518 File Offset: 0x0000C718
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000E540 File Offset: 0x0000C740
		public unsafe float xAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_xAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_xAdvance)) = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000E564 File Offset: 0x0000C764
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000E58C File Offset: 0x0000C78C
		public unsafe float preferredWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_preferredWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_preferredWidth)) = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000E5B0 File Offset: 0x0000C7B0
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000E5D8 File Offset: 0x0000C7D8
		public unsafe float preferredHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_preferredHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_preferredHeight)) = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000E5FC File Offset: 0x0000C7FC
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000E624 File Offset: 0x0000C824
		public unsafe float previousLineScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousLineScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousLineScale)) = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000E648 File Offset: 0x0000C848
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000E670 File Offset: 0x0000C870
		public unsafe int wordCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_wordCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_wordCount)) = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000E694 File Offset: 0x0000C894
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000E6BC File Offset: 0x0000C8BC
		public unsafe FontStyles fontStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontStyle)) = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000E708 File Offset: 0x0000C908
		public unsafe int italicAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_italicAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_italicAngle)) = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000E72C File Offset: 0x0000C92C
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0000E754 File Offset: 0x0000C954
		public unsafe float fontScaleMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontScaleMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontScaleMultiplier)) = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000E778 File Offset: 0x0000C978
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		public unsafe float currentFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontSize)) = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		public unsafe float baselineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineOffset)) = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000E810 File Offset: 0x0000CA10
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000E838 File Offset: 0x0000CA38
		public unsafe float lineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineOffset)) = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000E85C File Offset: 0x0000CA5C
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000E884 File Offset: 0x0000CA84
		public unsafe bool isDrivenLineSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_isDrivenLineSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_isDrivenLineSpacing)) = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000E8A8 File Offset: 0x0000CAA8
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000E8D0 File Offset: 0x0000CAD0
		public unsafe float glyphHorizontalAdvanceAdjustment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_glyphHorizontalAdvanceAdjustment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_glyphHorizontalAdvanceAdjustment)) = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000E91C File Offset: 0x0000CB1C
		public unsafe float cSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_cSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_cSpace)) = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000E940 File Offset: 0x0000CB40
		// (set) Token: 0x060002CC RID: 716 RVA: 0x0000E968 File Offset: 0x0000CB68
		public unsafe float mSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_mSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_mSpace)) = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000E98C File Offset: 0x0000CB8C
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
		public unsafe TMP_TextInfo textInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_textInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_textInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000E9E8 File Offset: 0x0000CBE8
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000EA10 File Offset: 0x0000CC10
		public unsafe TMP_LineInfo lineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineInfo)) = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000EA34 File Offset: 0x0000CC34
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000EA5C File Offset: 0x0000CC5C
		public unsafe Color32 vertexColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_vertexColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_vertexColor)) = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000EA80 File Offset: 0x0000CC80
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000EAA8 File Offset: 0x0000CCA8
		public unsafe Color32 underlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColor)) = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000EACC File Offset: 0x0000CCCC
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000EAF4 File Offset: 0x0000CCF4
		public unsafe Color32 strikethroughColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColor)) = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000EB18 File Offset: 0x0000CD18
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000EB40 File Offset: 0x0000CD40
		public unsafe Color32 highlightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColor)) = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000EB64 File Offset: 0x0000CD64
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000EB8C File Offset: 0x0000CD8C
		public unsafe TMP_FontStyleStack basicStyleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_basicStyleStack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_basicStyleStack)) = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000EBB0 File Offset: 0x0000CDB0
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000EBE2 File Offset: 0x0000CDE2
		public TMP_TextProcessingStack<int> italicAngleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_italicAngleStack);
				return new TMP_TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_italicAngleStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000EC18 File Offset: 0x0000CE18
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000EC4A File Offset: 0x0000CE4A
		public TMP_TextProcessingStack<Color32> colorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000EC80 File Offset: 0x0000CE80
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000ECB2 File Offset: 0x0000CEB2
		public TMP_TextProcessingStack<Color32> underlineColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000ED1A File Offset: 0x0000CF1A
		public TMP_TextProcessingStack<Color32> strikethroughColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000ED50 File Offset: 0x0000CF50
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000ED82 File Offset: 0x0000CF82
		public TMP_TextProcessingStack<Color32> highlightColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColorStack);
				return new TMP_TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000EDEA File Offset: 0x0000CFEA
		public TMP_TextProcessingStack<HighlightState> highlightStateStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightStateStack);
				return new TMP_TextProcessingStack<HighlightState>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<HighlightState>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightStateStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<HighlightState>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000EE20 File Offset: 0x0000D020
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000EE52 File Offset: 0x0000D052
		public TMP_TextProcessingStack<TMP_ColorGradient> colorGradientStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorGradientStack);
				return new TMP_TextProcessingStack<TMP_ColorGradient>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<TMP_ColorGradient>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorGradientStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<TMP_ColorGradient>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000EE88 File Offset: 0x0000D088
		// (set) Token: 0x060002EA RID: 746 RVA: 0x0000EEBA File Offset: 0x0000D0BA
		public TMP_TextProcessingStack<float> sizeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_sizeStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_sizeStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000EEF0 File Offset: 0x0000D0F0
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000EF22 File Offset: 0x0000D122
		public TMP_TextProcessingStack<float> indentStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_indentStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_indentStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000EF58 File Offset: 0x0000D158
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000EF8A File Offset: 0x0000D18A
		public TMP_TextProcessingStack<FontWeight> fontWeightStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontWeightStack);
				return new TMP_TextProcessingStack<FontWeight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<FontWeight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontWeightStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<FontWeight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000EFF2 File Offset: 0x0000D1F2
		public TMP_TextProcessingStack<int> styleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_styleStack);
				return new TMP_TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_styleStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000F028 File Offset: 0x0000D228
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000F05A File Offset: 0x0000D25A
		public TMP_TextProcessingStack<float> baselineStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineStack);
				return new TMP_TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F090 File Offset: 0x0000D290
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000F0C2 File Offset: 0x0000D2C2
		public TMP_TextProcessingStack<int> actionStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_actionStack);
				return new TMP_TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_actionStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000F0F8 File Offset: 0x0000D2F8
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000F12A File Offset: 0x0000D32A
		public TMP_TextProcessingStack<MaterialReference> materialReferenceStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_materialReferenceStack);
				return new TMP_TextProcessingStack<MaterialReference>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<MaterialReference>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_materialReferenceStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<MaterialReference>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000F160 File Offset: 0x0000D360
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000F192 File Offset: 0x0000D392
		public TMP_TextProcessingStack<HorizontalAlignmentOptions> lineJustificationStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineJustificationStack);
				return new TMP_TextProcessingStack<HorizontalAlignmentOptions>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TMP_TextProcessingStack<HorizontalAlignmentOptions>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineJustificationStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TMP_TextProcessingStack<HorizontalAlignmentOptions>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public unsafe int spriteAnimationID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_spriteAnimationID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_spriteAnimationID)) = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000F214 File Offset: 0x0000D414
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000F248 File Offset: 0x0000D448
		public unsafe TMP_FontAsset currentFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000F270 File Offset: 0x0000D470
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		public unsafe TMP_SpriteAsset currentSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000F2CC File Offset: 0x0000D4CC
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000F300 File Offset: 0x0000D500
		public unsafe Material currentMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000F328 File Offset: 0x0000D528
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0000F350 File Offset: 0x0000D550
		public unsafe int currentMaterialIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentMaterialIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentMaterialIndex)) = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000F374 File Offset: 0x0000D574
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000F39C File Offset: 0x0000D59C
		public unsafe Extents meshExtents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_meshExtents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_meshExtents)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000F3E8 File Offset: 0x0000D5E8
		public unsafe bool tagNoParsing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_tagNoParsing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_tagNoParsing)) = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000F40C File Offset: 0x0000D60C
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000F434 File Offset: 0x0000D634
		public unsafe bool isNonBreakingSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_isNonBreakingSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_isNonBreakingSpace)) = value;
			}
		}

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeFieldInfoPtr_previous_WordBreak;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeFieldInfoPtr_total_CharacterCount;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeFieldInfoPtr_visible_CharacterCount;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeFieldInfoPtr_visible_SpriteCount;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeFieldInfoPtr_visible_LinkCount;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_firstVisibleCharacterIndex;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_lastVisibleCharIndex;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_maxCapHeight;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr_maxAscender;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr_maxDescender;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr_startOfLineAscender;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeFieldInfoPtr_maxLineAscender;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeFieldInfoPtr_maxLineDescender;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeFieldInfoPtr_pageAscender;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeFieldInfoPtr_horizontalAlignment;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeFieldInfoPtr_marginLeft;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeFieldInfoPtr_marginRight;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeFieldInfoPtr_xAdvance;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeFieldInfoPtr_preferredWidth;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeFieldInfoPtr_preferredHeight;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_previousLineScale;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_wordCount;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_italicAngle;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_fontScaleMultiplier;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_currentFontSize;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr_baselineOffset;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeFieldInfoPtr_lineOffset;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeFieldInfoPtr_isDrivenLineSpacing;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeFieldInfoPtr_glyphHorizontalAdvanceAdjustment;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeFieldInfoPtr_cSpace;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeFieldInfoPtr_mSpace;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeFieldInfoPtr_textInfo;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeFieldInfoPtr_lineInfo;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr_vertexColor;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeFieldInfoPtr_underlineColor;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColor;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeFieldInfoPtr_highlightColor;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeFieldInfoPtr_basicStyleStack;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeFieldInfoPtr_italicAngleStack;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeFieldInfoPtr_colorStack;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeFieldInfoPtr_underlineColorStack;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColorStack;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeFieldInfoPtr_highlightColorStack;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeFieldInfoPtr_highlightStateStack;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_colorGradientStack;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeFieldInfoPtr_sizeStack;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeFieldInfoPtr_indentStack;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeFieldInfoPtr_fontWeightStack;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeFieldInfoPtr_styleStack;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeFieldInfoPtr_baselineStack;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeFieldInfoPtr_actionStack;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeFieldInfoPtr_materialReferenceStack;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeFieldInfoPtr_lineJustificationStack;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeFieldInfoPtr_spriteAnimationID;

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeFieldInfoPtr_currentFontAsset;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeFieldInfoPtr_currentSpriteAsset;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeFieldInfoPtr_currentMaterial;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeFieldInfoPtr_currentMaterialIndex;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_meshExtents;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_tagNoParsing;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeFieldInfoPtr_isNonBreakingSpace;
	}
}
