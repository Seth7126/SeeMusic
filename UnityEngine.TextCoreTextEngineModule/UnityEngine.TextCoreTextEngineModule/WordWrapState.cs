using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002D RID: 45
	public sealed class WordWrapState : ValueType
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x000129E0 File Offset: 0x00010BE0
		// Note: this type is marked as 'beforefieldinit'.
		static WordWrapState()
		{
			Il2CppClassPointerStore<WordWrapState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "WordWrapState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr);
			WordWrapState.NativeFieldInfoPtr_previousWordBreak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "previousWordBreak");
			WordWrapState.NativeFieldInfoPtr_totalCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "totalCharacterCount");
			WordWrapState.NativeFieldInfoPtr_visibleCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visibleCharacterCount");
			WordWrapState.NativeFieldInfoPtr_visibleSpriteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visibleSpriteCount");
			WordWrapState.NativeFieldInfoPtr_visibleLinkCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "visibleLinkCount");
			WordWrapState.NativeFieldInfoPtr_firstCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "firstCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_firstVisibleCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "firstVisibleCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_lastCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lastCharacterIndex");
			WordWrapState.NativeFieldInfoPtr_lastVisibleCharIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lastVisibleCharIndex");
			WordWrapState.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineNumber");
			WordWrapState.NativeFieldInfoPtr_maxCapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxCapHeight");
			WordWrapState.NativeFieldInfoPtr_maxAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxAscender");
			WordWrapState.NativeFieldInfoPtr_maxDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxDescender");
			WordWrapState.NativeFieldInfoPtr_maxLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxLineAscender");
			WordWrapState.NativeFieldInfoPtr_maxLineDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "maxLineDescender");
			WordWrapState.NativeFieldInfoPtr_previousLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "previousLineAscender");
			WordWrapState.NativeFieldInfoPtr_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "xAdvance");
			WordWrapState.NativeFieldInfoPtr_preferredWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "preferredWidth");
			WordWrapState.NativeFieldInfoPtr_preferredHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "preferredHeight");
			WordWrapState.NativeFieldInfoPtr_previousLineScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "previousLineScale");
			WordWrapState.NativeFieldInfoPtr_wordCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "wordCount");
			WordWrapState.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontStyle");
			WordWrapState.NativeFieldInfoPtr_fontScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontScale");
			WordWrapState.NativeFieldInfoPtr_fontScaleMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontScaleMultiplier");
			WordWrapState.NativeFieldInfoPtr_currentFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentFontSize");
			WordWrapState.NativeFieldInfoPtr_baselineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "baselineOffset");
			WordWrapState.NativeFieldInfoPtr_lineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineOffset");
			WordWrapState.NativeFieldInfoPtr_textInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "textInfo");
			WordWrapState.NativeFieldInfoPtr_lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineInfo");
			WordWrapState.NativeFieldInfoPtr_vertexColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "vertexColor");
			WordWrapState.NativeFieldInfoPtr_underlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "underlineColor");
			WordWrapState.NativeFieldInfoPtr_strikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "strikethroughColor");
			WordWrapState.NativeFieldInfoPtr_highlightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "highlightColor");
			WordWrapState.NativeFieldInfoPtr_basicStyleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "basicStyleStack");
			WordWrapState.NativeFieldInfoPtr_colorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "colorStack");
			WordWrapState.NativeFieldInfoPtr_underlineColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "underlineColorStack");
			WordWrapState.NativeFieldInfoPtr_strikethroughColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "strikethroughColorStack");
			WordWrapState.NativeFieldInfoPtr_highlightColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "highlightColorStack");
			WordWrapState.NativeFieldInfoPtr_colorGradientStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "colorGradientStack");
			WordWrapState.NativeFieldInfoPtr_sizeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "sizeStack");
			WordWrapState.NativeFieldInfoPtr_indentStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "indentStack");
			WordWrapState.NativeFieldInfoPtr_fontWeightStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "fontWeightStack");
			WordWrapState.NativeFieldInfoPtr_styleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "styleStack");
			WordWrapState.NativeFieldInfoPtr_baselineStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "baselineStack");
			WordWrapState.NativeFieldInfoPtr_actionStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "actionStack");
			WordWrapState.NativeFieldInfoPtr_materialReferenceStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "materialReferenceStack");
			WordWrapState.NativeFieldInfoPtr_lineJustificationStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "lineJustificationStack");
			WordWrapState.NativeFieldInfoPtr_spriteAnimationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "spriteAnimationId");
			WordWrapState.NativeFieldInfoPtr_currentFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentFontAsset");
			WordWrapState.NativeFieldInfoPtr_currentSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentSpriteAsset");
			WordWrapState.NativeFieldInfoPtr_currentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentMaterial");
			WordWrapState.NativeFieldInfoPtr_currentMaterialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "currentMaterialIndex");
			WordWrapState.NativeFieldInfoPtr_meshExtents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "meshExtents");
			WordWrapState.NativeFieldInfoPtr_tagNoParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "tagNoParsing");
			WordWrapState.NativeFieldInfoPtr_isNonBreakingSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, "isNonBreakingSpace");
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000248C File Offset: 0x0000068C
		public WordWrapState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00012E5C File Offset: 0x0001105C
		public WordWrapState()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr))
		{
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00012E70 File Offset: 0x00011070
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00012E98 File Offset: 0x00011098
		public unsafe int previousWordBreak
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousWordBreak);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousWordBreak)) = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00012EBC File Offset: 0x000110BC
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00012EE4 File Offset: 0x000110E4
		public unsafe int totalCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_totalCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_totalCharacterCount)) = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00012F08 File Offset: 0x00011108
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00012F30 File Offset: 0x00011130
		public unsafe int visibleCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleCharacterCount)) = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00012F54 File Offset: 0x00011154
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x00012F7C File Offset: 0x0001117C
		public unsafe int visibleSpriteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleSpriteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleSpriteCount)) = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00012FA0 File Offset: 0x000111A0
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00012FC8 File Offset: 0x000111C8
		public unsafe int visibleLinkCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleLinkCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_visibleLinkCount)) = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00012FEC File Offset: 0x000111EC
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x00013014 File Offset: 0x00011214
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00013038 File Offset: 0x00011238
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00013060 File Offset: 0x00011260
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00013084 File Offset: 0x00011284
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x000130AC File Offset: 0x000112AC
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

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x000130D0 File Offset: 0x000112D0
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x000130F8 File Offset: 0x000112F8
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

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0001311C File Offset: 0x0001131C
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x00013144 File Offset: 0x00011344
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

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00013168 File Offset: 0x00011368
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00013190 File Offset: 0x00011390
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

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000131B4 File Offset: 0x000113B4
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000131DC File Offset: 0x000113DC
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

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00013200 File Offset: 0x00011400
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00013228 File Offset: 0x00011428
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0001324C File Offset: 0x0001144C
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00013274 File Offset: 0x00011474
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

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00013298 File Offset: 0x00011498
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x000132C0 File Offset: 0x000114C0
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x000132E4 File Offset: 0x000114E4
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0001330C File Offset: 0x0001150C
		public unsafe float previousLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_previousLineAscender)) = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00013330 File Offset: 0x00011530
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00013358 File Offset: 0x00011558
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0001337C File Offset: 0x0001157C
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x000133A4 File Offset: 0x000115A4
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x000133C8 File Offset: 0x000115C8
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x000133F0 File Offset: 0x000115F0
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00013414 File Offset: 0x00011614
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0001343C File Offset: 0x0001163C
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

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00013460 File Offset: 0x00011660
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00013488 File Offset: 0x00011688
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000134AC File Offset: 0x000116AC
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x000134D4 File Offset: 0x000116D4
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

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000134F8 File Offset: 0x000116F8
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00013520 File Offset: 0x00011720
		public unsafe float fontScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontScale)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00013544 File Offset: 0x00011744
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0001356C File Offset: 0x0001176C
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00013590 File Offset: 0x00011790
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x000135B8 File Offset: 0x000117B8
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x000135DC File Offset: 0x000117DC
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00013604 File Offset: 0x00011804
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00013628 File Offset: 0x00011828
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00013650 File Offset: 0x00011850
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00013674 File Offset: 0x00011874
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x000136A8 File Offset: 0x000118A8
		public unsafe TextInfo textInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_textInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_textInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x000136D0 File Offset: 0x000118D0
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x000136F8 File Offset: 0x000118F8
		public unsafe LineInfo lineInfo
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001371C File Offset: 0x0001191C
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00013744 File Offset: 0x00011944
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

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00013768 File Offset: 0x00011968
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00013790 File Offset: 0x00011990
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

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x000137B4 File Offset: 0x000119B4
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x000137DC File Offset: 0x000119DC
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00013800 File Offset: 0x00011A00
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00013828 File Offset: 0x00011A28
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001384C File Offset: 0x00011A4C
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00013874 File Offset: 0x00011A74
		public unsafe FontStyleStack basicStyleStack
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00013898 File Offset: 0x00011A98
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x000138CA File Offset: 0x00011ACA
		public TextProcessingStack<Color32> colorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00013900 File Offset: 0x00011B00
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00013932 File Offset: 0x00011B32
		public TextProcessingStack<Color32> underlineColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_underlineColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00013968 File Offset: 0x00011B68
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0001399A File Offset: 0x00011B9A
		public TextProcessingStack<Color32> strikethroughColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_strikethroughColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x000139D0 File Offset: 0x00011BD0
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00013A02 File Offset: 0x00011C02
		public TextProcessingStack<Color32> highlightColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_highlightColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00013A38 File Offset: 0x00011C38
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00013A6A File Offset: 0x00011C6A
		public TextProcessingStack<TextColorGradient> colorGradientStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorGradientStack);
				return new TextProcessingStack<TextColorGradient>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextColorGradient>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_colorGradientStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextColorGradient>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00013AA0 File Offset: 0x00011CA0
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00013AD2 File Offset: 0x00011CD2
		public TextProcessingStack<float> sizeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_sizeStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_sizeStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00013B08 File Offset: 0x00011D08
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00013B3A File Offset: 0x00011D3A
		public TextProcessingStack<float> indentStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_indentStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_indentStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00013B70 File Offset: 0x00011D70
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00013BA2 File Offset: 0x00011DA2
		public TextProcessingStack<TextFontWeight> fontWeightStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontWeightStack);
				return new TextProcessingStack<TextFontWeight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextFontWeight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_fontWeightStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextFontWeight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00013BD8 File Offset: 0x00011DD8
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00013C0A File Offset: 0x00011E0A
		public TextProcessingStack<int> styleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_styleStack);
				return new TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_styleStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00013C40 File Offset: 0x00011E40
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00013C72 File Offset: 0x00011E72
		public TextProcessingStack<float> baselineStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_baselineStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00013CA8 File Offset: 0x00011EA8
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00013CDA File Offset: 0x00011EDA
		public TextProcessingStack<int> actionStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_actionStack);
				return new TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_actionStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00013D10 File Offset: 0x00011F10
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00013D42 File Offset: 0x00011F42
		public TextProcessingStack<MaterialReference> materialReferenceStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_materialReferenceStack);
				return new TextProcessingStack<MaterialReference>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<MaterialReference>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_materialReferenceStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<MaterialReference>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00013D78 File Offset: 0x00011F78
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00013DAA File Offset: 0x00011FAA
		public TextProcessingStack<TextAlignment> lineJustificationStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineJustificationStack);
				return new TextProcessingStack<TextAlignment>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextAlignment>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_lineJustificationStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextAlignment>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00013DE0 File Offset: 0x00011FE0
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00013E08 File Offset: 0x00012008
		public unsafe int spriteAnimationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_spriteAnimationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_spriteAnimationId)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00013E2C File Offset: 0x0001202C
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00013E60 File Offset: 0x00012060
		public unsafe FontAsset currentFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00013E88 File Offset: 0x00012088
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00013EBC File Offset: 0x000120BC
		public unsafe SpriteAsset currentSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WordWrapState.NativeFieldInfoPtr_currentSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00013EE4 File Offset: 0x000120E4
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00013F18 File Offset: 0x00012118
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00013F40 File Offset: 0x00012140
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00013F68 File Offset: 0x00012168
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00013F8C File Offset: 0x0001218C
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00013FB4 File Offset: 0x000121B4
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

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00013FD8 File Offset: 0x000121D8
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00014000 File Offset: 0x00012200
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00014024 File Offset: 0x00012224
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0001404C File Offset: 0x0001224C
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

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_previousWordBreak;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeFieldInfoPtr_totalCharacterCount;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_visibleCharacterCount;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_visibleSpriteCount;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeFieldInfoPtr_visibleLinkCount;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeFieldInfoPtr_firstCharacterIndex;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeFieldInfoPtr_firstVisibleCharacterIndex;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_lastCharacterIndex;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_lastVisibleCharIndex;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_maxCapHeight;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_maxAscender;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_maxDescender;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_maxLineAscender;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeFieldInfoPtr_maxLineDescender;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeFieldInfoPtr_previousLineAscender;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeFieldInfoPtr_xAdvance;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeFieldInfoPtr_preferredWidth;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeFieldInfoPtr_preferredHeight;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeFieldInfoPtr_previousLineScale;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeFieldInfoPtr_wordCount;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeFieldInfoPtr_fontScale;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeFieldInfoPtr_fontScaleMultiplier;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeFieldInfoPtr_currentFontSize;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeFieldInfoPtr_baselineOffset;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeFieldInfoPtr_lineOffset;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeFieldInfoPtr_textInfo;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeFieldInfoPtr_lineInfo;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeFieldInfoPtr_vertexColor;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeFieldInfoPtr_underlineColor;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColor;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeFieldInfoPtr_highlightColor;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeFieldInfoPtr_basicStyleStack;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr_colorStack;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeFieldInfoPtr_underlineColorStack;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColorStack;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeFieldInfoPtr_highlightColorStack;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeFieldInfoPtr_colorGradientStack;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_sizeStack;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_indentStack;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_fontWeightStack;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_styleStack;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr_baselineStack;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeFieldInfoPtr_actionStack;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeFieldInfoPtr_materialReferenceStack;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr_lineJustificationStack;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_spriteAnimationId;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr_currentFontAsset;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_currentSpriteAsset;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeFieldInfoPtr_currentMaterial;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeFieldInfoPtr_currentMaterialIndex;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeFieldInfoPtr_meshExtents;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeFieldInfoPtr_tagNoParsing;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeFieldInfoPtr_isNonBreakingSpace;
	}
}
