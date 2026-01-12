using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000026 RID: 38
	public class TextGenerationSettings : Object
	{
		// Token: 0x06000291 RID: 657 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1043796, RefRangeEnd = 1043797, XrefRangeStart = 1043772, XrefRangeEnd = 1043796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(TextGenerationSettings other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerationSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextGenerationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D754 File Offset: 0x0000B954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1043797, XrefRangeEnd = 1043802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextGenerationSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D7C8 File Offset: 0x0000B9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1043802, XrefRangeEnd = 1043860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextGenerationSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D824 File Offset: 0x0000BA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1043860, XrefRangeEnd = 1044269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextGenerationSettings.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D87C File Offset: 0x0000BA7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1044270, RefRangeEnd = 1044271, XrefRangeStart = 1044269, XrefRangeEnd = 1044270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextGenerationSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerationSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		// Note: this type is marked as 'beforefieldinit'.
		static TextGenerationSettings()
		{
			Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextGenerationSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr);
			TextGenerationSettings.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "text");
			TextGenerationSettings.NativeFieldInfoPtr_screenRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "screenRect");
			TextGenerationSettings.NativeFieldInfoPtr_margins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "margins");
			TextGenerationSettings.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "scale");
			TextGenerationSettings.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontAsset");
			TextGenerationSettings.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "material");
			TextGenerationSettings.NativeFieldInfoPtr_spriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "spriteAsset");
			TextGenerationSettings.NativeFieldInfoPtr_styleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "styleSheet");
			TextGenerationSettings.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontStyle");
			TextGenerationSettings.NativeFieldInfoPtr_textSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "textSettings");
			TextGenerationSettings.NativeFieldInfoPtr_textAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "textAlignment");
			TextGenerationSettings.NativeFieldInfoPtr_overflowMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "overflowMode");
			TextGenerationSettings.NativeFieldInfoPtr_wordWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "wordWrap");
			TextGenerationSettings.NativeFieldInfoPtr_wordWrappingRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "wordWrappingRatio");
			TextGenerationSettings.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "color");
			TextGenerationSettings.NativeFieldInfoPtr_fontColorGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontColorGradient");
			TextGenerationSettings.NativeFieldInfoPtr_tintSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "tintSprites");
			TextGenerationSettings.NativeFieldInfoPtr_overrideRichTextColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "overrideRichTextColors");
			TextGenerationSettings.NativeFieldInfoPtr_fontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontSize");
			TextGenerationSettings.NativeFieldInfoPtr_autoSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "autoSize");
			TextGenerationSettings.NativeFieldInfoPtr_fontSizeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontSizeMin");
			TextGenerationSettings.NativeFieldInfoPtr_fontSizeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontSizeMax");
			TextGenerationSettings.NativeFieldInfoPtr_enableKerning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "enableKerning");
			TextGenerationSettings.NativeFieldInfoPtr_richText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "richText");
			TextGenerationSettings.NativeFieldInfoPtr_isRightToLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "isRightToLeft");
			TextGenerationSettings.NativeFieldInfoPtr_extraPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "extraPadding");
			TextGenerationSettings.NativeFieldInfoPtr_parseControlCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "parseControlCharacters");
			TextGenerationSettings.NativeFieldInfoPtr_characterSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "characterSpacing");
			TextGenerationSettings.NativeFieldInfoPtr_wordSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "wordSpacing");
			TextGenerationSettings.NativeFieldInfoPtr_lineSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "lineSpacing");
			TextGenerationSettings.NativeFieldInfoPtr_paragraphSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "paragraphSpacing");
			TextGenerationSettings.NativeFieldInfoPtr_lineSpacingMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "lineSpacingMax");
			TextGenerationSettings.NativeFieldInfoPtr_maxVisibleCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "maxVisibleCharacters");
			TextGenerationSettings.NativeFieldInfoPtr_maxVisibleWords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "maxVisibleWords");
			TextGenerationSettings.NativeFieldInfoPtr_maxVisibleLines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "maxVisibleLines");
			TextGenerationSettings.NativeFieldInfoPtr_firstVisibleCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "firstVisibleCharacter");
			TextGenerationSettings.NativeFieldInfoPtr_useMaxVisibleDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "useMaxVisibleDescender");
			TextGenerationSettings.NativeFieldInfoPtr_fontWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "fontWeight");
			TextGenerationSettings.NativeFieldInfoPtr_pageToDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "pageToDisplay");
			TextGenerationSettings.NativeFieldInfoPtr_horizontalMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "horizontalMapping");
			TextGenerationSettings.NativeFieldInfoPtr_verticalMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "verticalMapping");
			TextGenerationSettings.NativeFieldInfoPtr_uvLineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "uvLineOffset");
			TextGenerationSettings.NativeFieldInfoPtr_geometrySortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "geometrySortingOrder");
			TextGenerationSettings.NativeFieldInfoPtr_inverseYAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "inverseYAxis");
			TextGenerationSettings.NativeFieldInfoPtr_charWidthMaxAdj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, "charWidthMaxAdj");
			TextGenerationSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, 100663523);
			TextGenerationSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, 100663524);
			TextGenerationSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, 100663525);
			TextGenerationSettings.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, 100663526);
			TextGenerationSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerationSettings>.NativeClassPtr, 100663527);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000233C File Offset: 0x0000053C
		public TextGenerationSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000DCE0 File Offset: 0x0000BEE0
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000DD09 File Offset: 0x0000BF09
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000DD30 File Offset: 0x0000BF30
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000DD58 File Offset: 0x0000BF58
		public unsafe Rect screenRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_screenRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_screenRect)) = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000DD7C File Offset: 0x0000BF7C
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000DDA4 File Offset: 0x0000BFA4
		public unsafe Vector4 margins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_margins);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_margins)) = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000DDC8 File Offset: 0x0000BFC8
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000DE14 File Offset: 0x0000C014
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000DE48 File Offset: 0x0000C048
		public unsafe FontAsset fontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000DE70 File Offset: 0x0000C070
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000DEA4 File Offset: 0x0000C0A4
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000DECC File Offset: 0x0000C0CC
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000DF00 File Offset: 0x0000C100
		public unsafe SpriteAsset spriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_spriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_spriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000DF28 File Offset: 0x0000C128
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000DF5C File Offset: 0x0000C15C
		public unsafe TextStyleSheet styleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_styleSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextStyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_styleSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000DF84 File Offset: 0x0000C184
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000DFAC File Offset: 0x0000C1AC
		public unsafe FontStyles fontStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontStyle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontStyle)) = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000E004 File Offset: 0x0000C204
		public unsafe TextSettings textSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_textSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_textSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000E02C File Offset: 0x0000C22C
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000E054 File Offset: 0x0000C254
		public unsafe TextAlignment textAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_textAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_textAlignment)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000E078 File Offset: 0x0000C278
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		public unsafe TextOverflowMode overflowMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_overflowMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_overflowMode)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000E0EC File Offset: 0x0000C2EC
		public unsafe bool wordWrap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordWrap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordWrap)) = value;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000E110 File Offset: 0x0000C310
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000E138 File Offset: 0x0000C338
		public unsafe float wordWrappingRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordWrappingRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordWrappingRatio)) = value;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000E15C File Offset: 0x0000C35C
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000E184 File Offset: 0x0000C384
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000E1A8 File Offset: 0x0000C3A8
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000E1DC File Offset: 0x0000C3DC
		public unsafe TextColorGradient fontColorGradient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontColorGradient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextColorGradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontColorGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000E204 File Offset: 0x0000C404
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000E22C File Offset: 0x0000C42C
		public unsafe bool tintSprites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_tintSprites);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_tintSprites)) = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000E250 File Offset: 0x0000C450
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000E278 File Offset: 0x0000C478
		public unsafe bool overrideRichTextColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_overrideRichTextColors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_overrideRichTextColors)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000E29C File Offset: 0x0000C49C
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		public unsafe float fontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSize)) = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000E2E8 File Offset: 0x0000C4E8
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000E310 File Offset: 0x0000C510
		public unsafe bool autoSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_autoSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_autoSize)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000E334 File Offset: 0x0000C534
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000E35C File Offset: 0x0000C55C
		public unsafe float fontSizeMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSizeMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSizeMin)) = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000E380 File Offset: 0x0000C580
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		public unsafe float fontSizeMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSizeMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontSizeMax)) = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000E3CC File Offset: 0x0000C5CC
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000E3F4 File Offset: 0x0000C5F4
		public unsafe bool enableKerning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_enableKerning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_enableKerning)) = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000E418 File Offset: 0x0000C618
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000E440 File Offset: 0x0000C640
		public unsafe bool richText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_richText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_richText)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000E464 File Offset: 0x0000C664
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000E48C File Offset: 0x0000C68C
		public unsafe bool isRightToLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_isRightToLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_isRightToLeft)) = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000E4B0 File Offset: 0x0000C6B0
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000E4D8 File Offset: 0x0000C6D8
		public unsafe bool extraPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_extraPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_extraPadding)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000E4FC File Offset: 0x0000C6FC
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000E524 File Offset: 0x0000C724
		public unsafe bool parseControlCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_parseControlCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_parseControlCharacters)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000E548 File Offset: 0x0000C748
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000E570 File Offset: 0x0000C770
		public unsafe float characterSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_characterSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_characterSpacing)) = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000E594 File Offset: 0x0000C794
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000E5BC File Offset: 0x0000C7BC
		public unsafe float wordSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_wordSpacing)) = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000E5E0 File Offset: 0x0000C7E0
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000E608 File Offset: 0x0000C808
		public unsafe float lineSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_lineSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_lineSpacing)) = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000E62C File Offset: 0x0000C82C
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000E654 File Offset: 0x0000C854
		public unsafe float paragraphSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_paragraphSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_paragraphSpacing)) = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000E678 File Offset: 0x0000C878
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
		public unsafe float lineSpacingMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_lineSpacingMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_lineSpacingMax)) = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000E6C4 File Offset: 0x0000C8C4
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		public unsafe int maxVisibleCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleCharacters)) = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000E710 File Offset: 0x0000C910
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000E738 File Offset: 0x0000C938
		public unsafe int maxVisibleWords
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleWords);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleWords)) = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000E75C File Offset: 0x0000C95C
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000E784 File Offset: 0x0000C984
		public unsafe int maxVisibleLines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleLines);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_maxVisibleLines)) = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000E7A8 File Offset: 0x0000C9A8
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000E7D0 File Offset: 0x0000C9D0
		public unsafe int firstVisibleCharacter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_firstVisibleCharacter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_firstVisibleCharacter)) = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000E81C File Offset: 0x0000CA1C
		public unsafe bool useMaxVisibleDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_useMaxVisibleDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_useMaxVisibleDescender)) = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000E840 File Offset: 0x0000CA40
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000E868 File Offset: 0x0000CA68
		public unsafe TextFontWeight fontWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_fontWeight)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000E88C File Offset: 0x0000CA8C
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		public unsafe int pageToDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_pageToDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_pageToDisplay)) = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000E8D8 File Offset: 0x0000CAD8
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0000E900 File Offset: 0x0000CB00
		public unsafe TextureMapping horizontalMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_horizontalMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_horizontalMapping)) = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000E924 File Offset: 0x0000CB24
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000E94C File Offset: 0x0000CB4C
		public unsafe TextureMapping verticalMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_verticalMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_verticalMapping)) = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000E970 File Offset: 0x0000CB70
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000E998 File Offset: 0x0000CB98
		public unsafe float uvLineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_uvLineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_uvLineOffset)) = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000E9BC File Offset: 0x0000CBBC
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		public unsafe VertexSortingOrder geometrySortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_geometrySortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_geometrySortingOrder)) = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000EA08 File Offset: 0x0000CC08
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000EA30 File Offset: 0x0000CC30
		public unsafe bool inverseYAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_inverseYAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_inverseYAxis)) = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000EA54 File Offset: 0x0000CC54
		// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000EA7C File Offset: 0x0000CC7C
		public unsafe float charWidthMaxAdj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_charWidthMaxAdj);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerationSettings.NativeFieldInfoPtr_charWidthMaxAdj)) = value;
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000EAA0 File Offset: 0x0000CCA0
		public static bool operator ==(TextGenerationSettings left, TextGenerationSettings right)
		{
			return Object.Equals(left, right);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000EABC File Offset: 0x0000CCBC
		public static bool operator !=(TextGenerationSettings left, TextGenerationSettings right)
		{
			return !Object.Equals(left, right);
		}

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeFieldInfoPtr_screenRect;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeFieldInfoPtr_margins;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeFieldInfoPtr_spriteAsset;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeFieldInfoPtr_styleSheet;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeFieldInfoPtr_textSettings;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeFieldInfoPtr_textAlignment;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeFieldInfoPtr_overflowMode;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeFieldInfoPtr_wordWrap;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeFieldInfoPtr_wordWrappingRatio;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_fontColorGradient;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_tintSprites;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeFieldInfoPtr_overrideRichTextColors;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_fontSize;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_autoSize;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_fontSizeMin;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr_fontSizeMax;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeFieldInfoPtr_enableKerning;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeFieldInfoPtr_richText;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeFieldInfoPtr_isRightToLeft;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeFieldInfoPtr_extraPadding;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeFieldInfoPtr_parseControlCharacters;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeFieldInfoPtr_characterSpacing;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeFieldInfoPtr_wordSpacing;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeFieldInfoPtr_lineSpacing;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeFieldInfoPtr_paragraphSpacing;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeFieldInfoPtr_lineSpacingMax;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeFieldInfoPtr_maxVisibleCharacters;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeFieldInfoPtr_maxVisibleWords;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeFieldInfoPtr_maxVisibleLines;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeFieldInfoPtr_firstVisibleCharacter;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeFieldInfoPtr_useMaxVisibleDescender;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeFieldInfoPtr_fontWeight;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeFieldInfoPtr_pageToDisplay;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeFieldInfoPtr_horizontalMapping;

		// Token: 0x0400021A RID: 538
		private static readonly IntPtr NativeFieldInfoPtr_verticalMapping;

		// Token: 0x0400021B RID: 539
		private static readonly IntPtr NativeFieldInfoPtr_uvLineOffset;

		// Token: 0x0400021C RID: 540
		private static readonly IntPtr NativeFieldInfoPtr_geometrySortingOrder;

		// Token: 0x0400021D RID: 541
		private static readonly IntPtr NativeFieldInfoPtr_inverseYAxis;

		// Token: 0x0400021E RID: 542
		private static readonly IntPtr NativeFieldInfoPtr_charWidthMaxAdj;

		// Token: 0x0400021F RID: 543
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextGenerationSettings_0;

		// Token: 0x04000220 RID: 544
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000221 RID: 545
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000222 RID: 546
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000223 RID: 547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
