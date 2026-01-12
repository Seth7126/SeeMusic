using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000023 RID: 35
	public sealed class TextElementInfo : ValueType
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0000C948 File Offset: 0x0000AB48
		// Note: this type is marked as 'beforefieldinit'.
		static TextElementInfo()
		{
			Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextElementInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr);
			TextElementInfo.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "character");
			TextElementInfo.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "index");
			TextElementInfo.NativeFieldInfoPtr_elementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "elementType");
			TextElementInfo.NativeFieldInfoPtr_textElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "textElement");
			TextElementInfo.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "fontAsset");
			TextElementInfo.NativeFieldInfoPtr_spriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "spriteAsset");
			TextElementInfo.NativeFieldInfoPtr_spriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "spriteIndex");
			TextElementInfo.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "material");
			TextElementInfo.NativeFieldInfoPtr_materialReferenceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "materialReferenceIndex");
			TextElementInfo.NativeFieldInfoPtr_isUsingAlternateTypeface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "isUsingAlternateTypeface");
			TextElementInfo.NativeFieldInfoPtr_pointSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "pointSize");
			TextElementInfo.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "lineNumber");
			TextElementInfo.NativeFieldInfoPtr_pageNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "pageNumber");
			TextElementInfo.NativeFieldInfoPtr_vertexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "vertexIndex");
			TextElementInfo.NativeFieldInfoPtr_vertexTopLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "vertexTopLeft");
			TextElementInfo.NativeFieldInfoPtr_vertexBottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "vertexBottomLeft");
			TextElementInfo.NativeFieldInfoPtr_vertexTopRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "vertexTopRight");
			TextElementInfo.NativeFieldInfoPtr_vertexBottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "vertexBottomRight");
			TextElementInfo.NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "topLeft");
			TextElementInfo.NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "bottomLeft");
			TextElementInfo.NativeFieldInfoPtr_topRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "topRight");
			TextElementInfo.NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "bottomRight");
			TextElementInfo.NativeFieldInfoPtr_origin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "origin");
			TextElementInfo.NativeFieldInfoPtr_ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "ascender");
			TextElementInfo.NativeFieldInfoPtr_baseLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "baseLine");
			TextElementInfo.NativeFieldInfoPtr_descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "descender");
			TextElementInfo.NativeFieldInfoPtr_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "xAdvance");
			TextElementInfo.NativeFieldInfoPtr_aspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "aspectRatio");
			TextElementInfo.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "scale");
			TextElementInfo.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "color");
			TextElementInfo.NativeFieldInfoPtr_underlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "underlineColor");
			TextElementInfo.NativeFieldInfoPtr_strikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "strikethroughColor");
			TextElementInfo.NativeFieldInfoPtr_highlightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "highlightColor");
			TextElementInfo.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "style");
			TextElementInfo.NativeFieldInfoPtr_isVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr, "isVisible");
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000248C File Offset: 0x0000068C
		public TextElementInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000CC34 File Offset: 0x0000AE34
		public TextElementInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextElementInfo>.NativeClassPtr))
		{
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000CC48 File Offset: 0x0000AE48
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public unsafe char character
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_character);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_character)) = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000CC94 File Offset: 0x0000AE94
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0000CD08 File Offset: 0x0000AF08
		public unsafe TextElementType elementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_elementType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_elementType)) = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000CD60 File Offset: 0x0000AF60
		public unsafe TextElement textElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_textElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_textElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000CD88 File Offset: 0x0000AF88
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		public unsafe FontAsset fontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_fontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000CDE4 File Offset: 0x0000AFE4
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000CE18 File Offset: 0x0000B018
		public unsafe SpriteAsset spriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_spriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_spriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CE40 File Offset: 0x0000B040
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000CE68 File Offset: 0x0000B068
		public unsafe int spriteIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_spriteIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_spriteIndex)) = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000CE8C File Offset: 0x0000B08C
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000CEC0 File Offset: 0x0000B0C0
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000CEE8 File Offset: 0x0000B0E8
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000CF10 File Offset: 0x0000B110
		public unsafe int materialReferenceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_materialReferenceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_materialReferenceIndex)) = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000CF34 File Offset: 0x0000B134
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000CF5C File Offset: 0x0000B15C
		public unsafe bool isUsingAlternateTypeface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_isUsingAlternateTypeface);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_isUsingAlternateTypeface)) = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000CF80 File Offset: 0x0000B180
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		public unsafe float pointSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_pointSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_pointSize)) = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000CFF4 File Offset: 0x0000B1F4
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000D018 File Offset: 0x0000B218
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000D040 File Offset: 0x0000B240
		public unsafe int pageNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_pageNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_pageNumber)) = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000D064 File Offset: 0x0000B264
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000D08C File Offset: 0x0000B28C
		public unsafe int vertexIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexIndex)) = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000D0B0 File Offset: 0x0000B2B0
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		public unsafe TextVertex vertexTopLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexTopLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexTopLeft)) = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D0FC File Offset: 0x0000B2FC
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000D124 File Offset: 0x0000B324
		public unsafe TextVertex vertexBottomLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexBottomLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexBottomLeft)) = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000D148 File Offset: 0x0000B348
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0000D170 File Offset: 0x0000B370
		public unsafe TextVertex vertexTopRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexTopRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexTopRight)) = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000D194 File Offset: 0x0000B394
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		public unsafe TextVertex vertexBottomRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexBottomRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_vertexBottomRight)) = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000D208 File Offset: 0x0000B408
		public unsafe Vector3 topLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_topLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_topLeft)) = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000D22C File Offset: 0x0000B42C
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000D254 File Offset: 0x0000B454
		public unsafe Vector3 bottomLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_bottomLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_bottomLeft)) = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000D278 File Offset: 0x0000B478
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
		public unsafe Vector3 topRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_topRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_topRight)) = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
		// (set) Token: 0x06000276 RID: 630 RVA: 0x0000D2EC File Offset: 0x0000B4EC
		public unsafe Vector3 bottomRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_bottomRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_bottomRight)) = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000D310 File Offset: 0x0000B510
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000D338 File Offset: 0x0000B538
		public unsafe float origin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_origin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_origin)) = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000D35C File Offset: 0x0000B55C
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0000D384 File Offset: 0x0000B584
		public unsafe float ascender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_ascender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_ascender)) = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0000D3D0 File Offset: 0x0000B5D0
		public unsafe float baseLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_baseLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_baseLine)) = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000D3F4 File Offset: 0x0000B5F4
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000D41C File Offset: 0x0000B61C
		public unsafe float descender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_descender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_descender)) = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000D440 File Offset: 0x0000B640
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000D468 File Offset: 0x0000B668
		public unsafe float xAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_xAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_xAdvance)) = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000D48C File Offset: 0x0000B68C
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000D4B4 File Offset: 0x0000B6B4
		public unsafe float aspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_aspectRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_aspectRatio)) = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000D500 File Offset: 0x0000B700
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000D524 File Offset: 0x0000B724
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000D54C File Offset: 0x0000B74C
		public unsafe Color32 color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000D570 File Offset: 0x0000B770
		// (set) Token: 0x06000288 RID: 648 RVA: 0x0000D598 File Offset: 0x0000B798
		public unsafe Color32 underlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_underlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_underlineColor)) = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
		public unsafe Color32 strikethroughColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_strikethroughColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_strikethroughColor)) = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000D608 File Offset: 0x0000B808
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000D630 File Offset: 0x0000B830
		public unsafe Color32 highlightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_highlightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_highlightColor)) = value;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000D654 File Offset: 0x0000B854
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000D67C File Offset: 0x0000B87C
		public unsafe FontStyles style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_style);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_style)) = value;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000D6C8 File Offset: 0x0000B8C8
		public unsafe bool isVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_isVisible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElementInfo.NativeFieldInfoPtr_isVisible)) = value;
			}
		}

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_character;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_elementType;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_textElement;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_spriteAsset;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_spriteIndex;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeFieldInfoPtr_materialReferenceIndex;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeFieldInfoPtr_isUsingAlternateTypeface;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeFieldInfoPtr_pointSize;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeFieldInfoPtr_pageNumber;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeFieldInfoPtr_vertexIndex;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeFieldInfoPtr_vertexTopLeft;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeFieldInfoPtr_vertexBottomLeft;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeFieldInfoPtr_vertexTopRight;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeFieldInfoPtr_vertexBottomRight;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_topLeft;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeFieldInfoPtr_bottomLeft;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeFieldInfoPtr_topRight;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeFieldInfoPtr_bottomRight;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeFieldInfoPtr_origin;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeFieldInfoPtr_ascender;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeFieldInfoPtr_baseLine;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeFieldInfoPtr_descender;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeFieldInfoPtr_xAdvance;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeFieldInfoPtr_aspectRatio;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeFieldInfoPtr_underlineColor;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColor;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeFieldInfoPtr_highlightColor;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeFieldInfoPtr_style;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeFieldInfoPtr_isVisible;
	}
}
