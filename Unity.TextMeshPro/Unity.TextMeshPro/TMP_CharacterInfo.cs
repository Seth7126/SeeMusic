using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000026 RID: 38
	public sealed class TMP_CharacterInfo : ValueType
	{
		// Token: 0x06000345 RID: 837 RVA: 0x000107BC File Offset: 0x0000E9BC
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_CharacterInfo()
		{
			Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_CharacterInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr);
			TMP_CharacterInfo.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "character");
			TMP_CharacterInfo.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "index");
			TMP_CharacterInfo.NativeFieldInfoPtr_stringLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "stringLength");
			TMP_CharacterInfo.NativeFieldInfoPtr_elementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "elementType");
			TMP_CharacterInfo.NativeFieldInfoPtr_textElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "textElement");
			TMP_CharacterInfo.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "fontAsset");
			TMP_CharacterInfo.NativeFieldInfoPtr_spriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "spriteAsset");
			TMP_CharacterInfo.NativeFieldInfoPtr_spriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "spriteIndex");
			TMP_CharacterInfo.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "material");
			TMP_CharacterInfo.NativeFieldInfoPtr_materialReferenceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "materialReferenceIndex");
			TMP_CharacterInfo.NativeFieldInfoPtr_isUsingAlternateTypeface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "isUsingAlternateTypeface");
			TMP_CharacterInfo.NativeFieldInfoPtr_pointSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "pointSize");
			TMP_CharacterInfo.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "lineNumber");
			TMP_CharacterInfo.NativeFieldInfoPtr_pageNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "pageNumber");
			TMP_CharacterInfo.NativeFieldInfoPtr_vertexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "vertexIndex");
			TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "vertex_BL");
			TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "vertex_TL");
			TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "vertex_TR");
			TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "vertex_BR");
			TMP_CharacterInfo.NativeFieldInfoPtr_topLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "topLeft");
			TMP_CharacterInfo.NativeFieldInfoPtr_bottomLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "bottomLeft");
			TMP_CharacterInfo.NativeFieldInfoPtr_topRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "topRight");
			TMP_CharacterInfo.NativeFieldInfoPtr_bottomRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "bottomRight");
			TMP_CharacterInfo.NativeFieldInfoPtr_origin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "origin");
			TMP_CharacterInfo.NativeFieldInfoPtr_xAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "xAdvance");
			TMP_CharacterInfo.NativeFieldInfoPtr_ascender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "ascender");
			TMP_CharacterInfo.NativeFieldInfoPtr_baseLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "baseLine");
			TMP_CharacterInfo.NativeFieldInfoPtr_descender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "descender");
			TMP_CharacterInfo.NativeFieldInfoPtr_adjustedAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "adjustedAscender");
			TMP_CharacterInfo.NativeFieldInfoPtr_adjustedDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "adjustedDescender");
			TMP_CharacterInfo.NativeFieldInfoPtr_aspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "aspectRatio");
			TMP_CharacterInfo.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "scale");
			TMP_CharacterInfo.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "color");
			TMP_CharacterInfo.NativeFieldInfoPtr_underlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "underlineColor");
			TMP_CharacterInfo.NativeFieldInfoPtr_underlineVertexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "underlineVertexIndex");
			TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "strikethroughColor");
			TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughVertexIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "strikethroughVertexIndex");
			TMP_CharacterInfo.NativeFieldInfoPtr_highlightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "highlightColor");
			TMP_CharacterInfo.NativeFieldInfoPtr_highlightState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "highlightState");
			TMP_CharacterInfo.NativeFieldInfoPtr_style = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "style");
			TMP_CharacterInfo.NativeFieldInfoPtr_isVisible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr, "isVisible");
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00003C5C File Offset: 0x00001E5C
		public TMP_CharacterInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00010B20 File Offset: 0x0000ED20
		public TMP_CharacterInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_CharacterInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00010B34 File Offset: 0x0000ED34
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00010B5C File Offset: 0x0000ED5C
		public unsafe char character
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_character);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_character)) = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00010B80 File Offset: 0x0000ED80
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00010BA8 File Offset: 0x0000EDA8
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00010BCC File Offset: 0x0000EDCC
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		public unsafe int stringLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_stringLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_stringLength)) = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00010C18 File Offset: 0x0000EE18
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00010C40 File Offset: 0x0000EE40
		public unsafe TMP_TextElementType elementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_elementType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_elementType)) = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00010C64 File Offset: 0x0000EE64
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00010C98 File Offset: 0x0000EE98
		public unsafe TMP_TextElement textElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_textElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_TextElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_textElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00010CC0 File Offset: 0x0000EEC0
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00010CF4 File Offset: 0x0000EEF4
		public unsafe TMP_FontAsset fontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_fontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00010D1C File Offset: 0x0000EF1C
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00010D50 File Offset: 0x0000EF50
		public unsafe TMP_SpriteAsset spriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_spriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_spriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00010D78 File Offset: 0x0000EF78
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		public unsafe int spriteIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_spriteIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_spriteIndex)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00010DC4 File Offset: 0x0000EFC4
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00010E20 File Offset: 0x0000F020
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00010E48 File Offset: 0x0000F048
		public unsafe int materialReferenceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_materialReferenceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_materialReferenceIndex)) = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00010E6C File Offset: 0x0000F06C
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00010E94 File Offset: 0x0000F094
		public unsafe bool isUsingAlternateTypeface
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_isUsingAlternateTypeface);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_isUsingAlternateTypeface)) = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00010EE0 File Offset: 0x0000F0E0
		public unsafe float pointSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_pointSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_pointSize)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00010F04 File Offset: 0x0000F104
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00010F2C File Offset: 0x0000F12C
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00010F50 File Offset: 0x0000F150
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00010F78 File Offset: 0x0000F178
		public unsafe int pageNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_pageNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_pageNumber)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00010F9C File Offset: 0x0000F19C
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00010FC4 File Offset: 0x0000F1C4
		public unsafe int vertexIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertexIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertexIndex)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00011010 File Offset: 0x0000F210
		public unsafe TMP_Vertex vertex_BL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BL);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BL)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00011034 File Offset: 0x0000F234
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0001105C File Offset: 0x0000F25C
		public unsafe TMP_Vertex vertex_TL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TL);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TL)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00011080 File Offset: 0x0000F280
		// (set) Token: 0x0600036B RID: 875 RVA: 0x000110A8 File Offset: 0x0000F2A8
		public unsafe TMP_Vertex vertex_TR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_TR)) = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000110CC File Offset: 0x0000F2CC
		// (set) Token: 0x0600036D RID: 877 RVA: 0x000110F4 File Offset: 0x0000F2F4
		public unsafe TMP_Vertex vertex_BR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_vertex_BR)) = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00011118 File Offset: 0x0000F318
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00011140 File Offset: 0x0000F340
		public unsafe Vector3 topLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_topLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_topLeft)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00011164 File Offset: 0x0000F364
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0001118C File Offset: 0x0000F38C
		public unsafe Vector3 bottomLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_bottomLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_bottomLeft)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000111B0 File Offset: 0x0000F3B0
		// (set) Token: 0x06000373 RID: 883 RVA: 0x000111D8 File Offset: 0x0000F3D8
		public unsafe Vector3 topRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_topRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_topRight)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000111FC File Offset: 0x0000F3FC
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00011224 File Offset: 0x0000F424
		public unsafe Vector3 bottomRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_bottomRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_bottomRight)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011248 File Offset: 0x0000F448
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00011270 File Offset: 0x0000F470
		public unsafe float origin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_origin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_origin)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00011294 File Offset: 0x0000F494
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000112BC File Offset: 0x0000F4BC
		public unsafe float xAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_xAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_xAdvance)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000112E0 File Offset: 0x0000F4E0
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00011308 File Offset: 0x0000F508
		public unsafe float ascender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_ascender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_ascender)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0001132C File Offset: 0x0000F52C
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00011354 File Offset: 0x0000F554
		public unsafe float baseLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_baseLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_baseLine)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00011378 File Offset: 0x0000F578
		// (set) Token: 0x0600037F RID: 895 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public unsafe float descender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_descender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_descender)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000113C4 File Offset: 0x0000F5C4
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000113EC File Offset: 0x0000F5EC
		public unsafe float adjustedAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_adjustedAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_adjustedAscender)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00011410 File Offset: 0x0000F610
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00011438 File Offset: 0x0000F638
		public unsafe float adjustedDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_adjustedDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_adjustedDescender)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0001145C File Offset: 0x0000F65C
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00011484 File Offset: 0x0000F684
		public unsafe float aspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_aspectRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_aspectRatio)) = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000386 RID: 902 RVA: 0x000114A8 File Offset: 0x0000F6A8
		// (set) Token: 0x06000387 RID: 903 RVA: 0x000114D0 File Offset: 0x0000F6D0
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000388 RID: 904 RVA: 0x000114F4 File Offset: 0x0000F6F4
		// (set) Token: 0x06000389 RID: 905 RVA: 0x0001151C File Offset: 0x0000F71C
		public unsafe Color32 color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00011540 File Offset: 0x0000F740
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00011568 File Offset: 0x0000F768
		public unsafe Color32 underlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_underlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_underlineColor)) = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0001158C File Offset: 0x0000F78C
		// (set) Token: 0x0600038D RID: 909 RVA: 0x000115B4 File Offset: 0x0000F7B4
		public unsafe int underlineVertexIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_underlineVertexIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_underlineVertexIndex)) = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000115D8 File Offset: 0x0000F7D8
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00011600 File Offset: 0x0000F800
		public unsafe Color32 strikethroughColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughColor)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00011624 File Offset: 0x0000F824
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0001164C File Offset: 0x0000F84C
		public unsafe int strikethroughVertexIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughVertexIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_strikethroughVertexIndex)) = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00011670 File Offset: 0x0000F870
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00011698 File Offset: 0x0000F898
		public unsafe Color32 highlightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_highlightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_highlightColor)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000394 RID: 916 RVA: 0x000116BC File Offset: 0x0000F8BC
		// (set) Token: 0x06000395 RID: 917 RVA: 0x000116E4 File Offset: 0x0000F8E4
		public unsafe HighlightState highlightState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_highlightState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_highlightState)) = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00011708 File Offset: 0x0000F908
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00011730 File Offset: 0x0000F930
		public unsafe FontStyles style
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_style);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_style)) = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00011754 File Offset: 0x0000F954
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0001177C File Offset: 0x0000F97C
		public unsafe bool isVisible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_isVisible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_CharacterInfo.NativeFieldInfoPtr_isVisible)) = value;
			}
		}

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeFieldInfoPtr_character;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_stringLength;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeFieldInfoPtr_elementType;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_textElement;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_spriteAsset;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr_spriteIndex;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeFieldInfoPtr_materialReferenceIndex;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeFieldInfoPtr_isUsingAlternateTypeface;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeFieldInfoPtr_pointSize;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_pageNumber;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeFieldInfoPtr_vertexIndex;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_vertex_BL;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_vertex_TL;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeFieldInfoPtr_vertex_TR;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeFieldInfoPtr_vertex_BR;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeFieldInfoPtr_topLeft;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeFieldInfoPtr_bottomLeft;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeFieldInfoPtr_topRight;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeFieldInfoPtr_bottomRight;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeFieldInfoPtr_origin;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeFieldInfoPtr_xAdvance;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeFieldInfoPtr_ascender;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeFieldInfoPtr_baseLine;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeFieldInfoPtr_descender;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr_adjustedAscender;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr_adjustedDescender;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_aspectRatio;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_underlineColor;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_underlineVertexIndex;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughColor;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_strikethroughVertexIndex;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_highlightColor;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_highlightState;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_style;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_isVisible;
	}
}
