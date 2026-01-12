using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000027 RID: 39
	public class TextGenerator : Object
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1044293, RefRangeEnd = 1044294, XrefRangeStart = 1044285, XrefRangeEnd = 1044293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TextGenerator GetTextGenerator()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetTextGenerator_Private_Static_TextGenerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextGenerator>(intPtr3) : null;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000EB20 File Offset: 0x0000CD20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1044309, RefRangeEnd = 1044310, XrefRangeStart = 1044294, XrefRangeEnd = 1044309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GenerateText(TextGenerationSettings settings, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GenerateText_Public_Static_Void_TextGenerationSettings_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000EB84 File Offset: 0x0000CD84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1044319, RefRangeEnd = 1044320, XrefRangeStart = 1044310, XrefRangeEnd = 1044319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetCursorPosition(TextInfo textInfo, Rect screenRect, int index, bool inverseYAxis = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inverseYAxis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextInfo_Rect_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000EC18 File Offset: 0x0000CE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1044348, RefRangeEnd = 1044349, XrefRangeStart = 1044320, XrefRangeEnd = 1044348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetPreferredValues(TextGenerationSettings settings, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetPreferredValues_Public_Static_Vector2_TextGenerationSettings_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000EC88 File Offset: 0x0000CE88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1044362, RefRangeEnd = 1044364, XrefRangeStart = 1044349, XrefRangeEnd = 1044362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Prepare(TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_Prepare_Private_Void_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1045303, RefRangeEnd = 1045305, XrefRangeStart = 1044364, XrefRangeEnd = 1045303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateTextMesh(TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GenerateTextMesh_Private_Void_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000ED70 File Offset: 0x0000CF70
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1045321, RefRangeEnd = 1045335, XrefRangeStart = 1045305, XrefRangeEnd = 1045321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveWordWrappingState(ref WordWrapState state, int index, int count, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_SaveWordWrappingState_Private_Void_byref_WordWrapState_Int32_Int32_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000EE08 File Offset: 0x0000D008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1045351, RefRangeEnd = 1045354, XrefRangeStart = 1045335, XrefRangeEnd = 1045351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RestoreWordWrappingState(ref WordWrapState state, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000EE88 File Offset: 0x0000D088
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1045478, RefRangeEnd = 1045481, XrefRangeStart = 1045354, XrefRangeEnd = 1045478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateHtmlTag(Il2CppStructArray<int> chars, int startIndex, out int endIndex, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &endIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_ValidateHtmlTag_Protected_Boolean_Il2CppStructArray_1_Int32_Int32_byref_Int32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000EF48 File Offset: 0x0000D148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1045522, RefRangeEnd = 1045523, XrefRangeStart = 1045481, XrefRangeEnd = 1045522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveGlyphVertexInfo(float padding, float stylePadding, Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref padding;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stylePadding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_SaveGlyphVertexInfo_Private_Void_Single_Single_Color32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000EFF4 File Offset: 0x0000D1F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1045573, RefRangeEnd = 1045574, XrefRangeStart = 1045523, XrefRangeEnd = 1045573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveSpriteVertexInfo(Color32 vertexColor, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref vertexColor;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_SaveSpriteVertexInfo_Private_Void_Color32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000F078 File Offset: 0x0000D278
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1045621, RefRangeEnd = 1045624, XrefRangeStart = 1045574, XrefRangeEnd = 1045621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawUnderlineMesh(Vector3 start, Vector3 end, ref int index, float startScale, float endScale, float maxScale, float sdfScale, Color32 underlineColor, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startScale;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endScale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxScale;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfScale;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref underlineColor;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_DrawUnderlineMesh_Private_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000F184 File Offset: 0x0000D384
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1045633, RefRangeEnd = 1045638, XrefRangeStart = 1045624, XrefRangeEnd = 1045633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawTextHighlight(Vector3 start, Vector3 end, ref int index, Color32 highlightColor, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highlightColor;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_DrawTextHighlight_Private_Void_Vector3_Vector3_byref_Int32_Color32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000F244 File Offset: 0x0000D444
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1045640, RefRangeEnd = 1045643, XrefRangeStart = 1045638, XrefRangeEnd = 1045640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearMesh(bool updateMesh, TextInfo textInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateMesh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_ClearMesh_Private_Static_Void_Boolean_TextInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1045643, RefRangeEnd = 1045645, XrefRangeStart = 1045643, XrefRangeEnd = 1045643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableMasking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_EnableMasking_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000F2E8 File Offset: 0x0000D4E8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1045645, RefRangeEnd = 1045652, XrefRangeStart = 1045645, XrefRangeEnd = 1045645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableMasking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_DisableMasking_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000F32C File Offset: 0x0000D52C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1045808, RefRangeEnd = 1045809, XrefRangeStart = 1045652, XrefRangeEnd = 1045808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetArraySizes(Il2CppStructArray<int> chars, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_SetArraySizes_Private_Void_Il2CppStructArray_1_Int32_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1045820, RefRangeEnd = 1045821, XrefRangeStart = 1045809, XrefRangeEnd = 1045820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextElement GetTextElement(TextGenerationSettings generationSettings, uint unicode, FontAsset fontAsset, FontStyles fontStyle, TextFontWeight fontWeight, out bool isUsingAlternativeTypeface)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontStyle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontWeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isUsingAlternativeTypeface;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetTextElement_Internal_TextElement_TextGenerationSettings_UInt32_FontAsset_FontStyles_TextFontWeight_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextElement>(intPtr3) : null;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000F48C File Offset: 0x0000D68C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1045821, XrefRangeEnd = 1045827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ComputeMarginSize(Rect rect, Vector4 margins)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref margins;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_ComputeMarginSize_Private_Void_Rect_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000F4F4 File Offset: 0x0000D6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1045827, XrefRangeEnd = 1045829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetSpecialCharacters(TextGenerationSettings generationSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TextGenerationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000F550 File Offset: 0x0000D750
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1045840, RefRangeEnd = 1045842, XrefRangeStart = 1045829, XrefRangeEnd = 1045840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetEllipsisSpecialCharacter(TextGenerationSettings generationSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TextGenerationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000F5AC File Offset: 0x0000D7AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1045853, RefRangeEnd = 1045857, XrefRangeStart = 1045842, XrefRangeEnd = 1045853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetUnderlineSpecialCharacter(TextGenerationSettings generationSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TextGenerationSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000F608 File Offset: 0x0000D808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1045871, RefRangeEnd = 1045872, XrefRangeStart = 1045857, XrefRangeEnd = 1045871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetPaddingForMaterial(Material material, bool extraPadding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref extraPadding;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetPaddingForMaterial_Private_Single_Material_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000F684 File Offset: 0x0000D884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1045872, XrefRangeEnd = 1045880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetPreferredValuesInternal(TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr_GetPreferredValuesInternal_Private_Vector2_TextGenerationSettings_TextInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000F704 File Offset: 0x0000D904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1045880, XrefRangeEnd = 1046079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector2 CalculatePreferredValues(float defaultFontSize, Vector2 marginSize, bool ignoreTextAutoSizing, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref defaultFontSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref marginSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreTextAutoSizing;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generationSettings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextGenerator.NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_Single_Vector2_Boolean_TextGenerationSettings_TextInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1046185, RefRangeEnd = 1046187, XrefRangeStart = 1046079, XrefRangeEnd = 1046185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000F814 File Offset: 0x0000DA14
		// Note: this type is marked as 'beforefieldinit'.
		static TextGenerator()
		{
			Il2CppClassPointerStore<TextGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr);
			TextGenerator.NativeFieldInfoPtr_s_TextGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "s_TextGenerator");
			TextGenerator.NativeFieldInfoPtr_m_RectTransformCorners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_RectTransformCorners");
			TextGenerator.NativeFieldInfoPtr_m_MarginWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MarginWidth");
			TextGenerator.NativeFieldInfoPtr_m_MarginHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MarginHeight");
			TextGenerator.NativeFieldInfoPtr_m_CharBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CharBuffer");
			TextGenerator.NativeFieldInfoPtr_m_PreferredWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_PreferredWidth");
			TextGenerator.NativeFieldInfoPtr_m_PreferredHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_PreferredHeight");
			TextGenerator.NativeFieldInfoPtr_m_CurrentFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CurrentFontAsset");
			TextGenerator.NativeFieldInfoPtr_m_CurrentMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CurrentMaterial");
			TextGenerator.NativeFieldInfoPtr_m_CurrentMaterialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CurrentMaterialIndex");
			TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaterialReferenceStack");
			TextGenerator.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_Padding");
			TextGenerator.NativeFieldInfoPtr_m_CurrentSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CurrentSpriteAsset");
			TextGenerator.NativeFieldInfoPtr_m_TotalCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TotalCharacterCount");
			TextGenerator.NativeFieldInfoPtr_m_FontScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontScale");
			TextGenerator.NativeFieldInfoPtr_m_FontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontSize");
			TextGenerator.NativeFieldInfoPtr_m_FontScaleMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontScaleMultiplier");
			TextGenerator.NativeFieldInfoPtr_m_CurrentFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CurrentFontSize");
			TextGenerator.NativeFieldInfoPtr_m_SizeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SizeStack");
			TextGenerator.NativeFieldInfoPtr_m_FontStyleInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontStyleInternal");
			TextGenerator.NativeFieldInfoPtr_m_FontStyleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontStyleStack");
			TextGenerator.NativeFieldInfoPtr_m_FontWeightInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontWeightInternal");
			TextGenerator.NativeFieldInfoPtr_m_FontWeightStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontWeightStack");
			TextGenerator.NativeFieldInfoPtr_m_LineJustification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineJustification");
			TextGenerator.NativeFieldInfoPtr_m_LineJustificationStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineJustificationStack");
			TextGenerator.NativeFieldInfoPtr_m_BaselineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_BaselineOffset");
			TextGenerator.NativeFieldInfoPtr_m_BaselineOffsetStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_BaselineOffsetStack");
			TextGenerator.NativeFieldInfoPtr_m_FontColor32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FontColor32");
			TextGenerator.NativeFieldInfoPtr_m_HtmlColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_HtmlColor");
			TextGenerator.NativeFieldInfoPtr_m_UnderlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_UnderlineColor");
			TextGenerator.NativeFieldInfoPtr_m_StrikethroughColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_StrikethroughColor");
			TextGenerator.NativeFieldInfoPtr_m_ColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_ColorStack");
			TextGenerator.NativeFieldInfoPtr_m_UnderlineColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_UnderlineColorStack");
			TextGenerator.NativeFieldInfoPtr_m_StrikethroughColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_StrikethroughColorStack");
			TextGenerator.NativeFieldInfoPtr_m_HighlightColorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_HighlightColorStack");
			TextGenerator.NativeFieldInfoPtr_m_ColorGradientPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_ColorGradientPreset");
			TextGenerator.NativeFieldInfoPtr_m_ColorGradientStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_ColorGradientStack");
			TextGenerator.NativeFieldInfoPtr_m_ActionStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_ActionStack");
			TextGenerator.NativeFieldInfoPtr_m_IsFxMatrixSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsFxMatrixSet");
			TextGenerator.NativeFieldInfoPtr_m_LineOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineOffset");
			TextGenerator.NativeFieldInfoPtr_m_LineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineHeight");
			TextGenerator.NativeFieldInfoPtr_m_CSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CSpacing");
			TextGenerator.NativeFieldInfoPtr_m_MonoSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MonoSpacing");
			TextGenerator.NativeFieldInfoPtr_m_XAdvance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_XAdvance");
			TextGenerator.NativeFieldInfoPtr_m_TagLineIndent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TagLineIndent");
			TextGenerator.NativeFieldInfoPtr_m_TagIndent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TagIndent");
			TextGenerator.NativeFieldInfoPtr_m_IndentStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IndentStack");
			TextGenerator.NativeFieldInfoPtr_m_TagNoParsing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TagNoParsing");
			TextGenerator.NativeFieldInfoPtr_m_CharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CharacterCount");
			TextGenerator.NativeFieldInfoPtr_m_FirstCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FirstCharacterOfLine");
			TextGenerator.NativeFieldInfoPtr_m_LastCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LastCharacterOfLine");
			TextGenerator.NativeFieldInfoPtr_m_FirstVisibleCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FirstVisibleCharacterOfLine");
			TextGenerator.NativeFieldInfoPtr_m_LastVisibleCharacterOfLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LastVisibleCharacterOfLine");
			TextGenerator.NativeFieldInfoPtr_m_MaxLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxLineAscender");
			TextGenerator.NativeFieldInfoPtr_m_MaxLineDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxLineDescender");
			TextGenerator.NativeFieldInfoPtr_m_LineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineNumber");
			TextGenerator.NativeFieldInfoPtr_m_LineVisibleCharacterCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineVisibleCharacterCount");
			TextGenerator.NativeFieldInfoPtr_m_FirstOverflowCharacterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FirstOverflowCharacterIndex");
			TextGenerator.NativeFieldInfoPtr_m_PageNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_PageNumber");
			TextGenerator.NativeFieldInfoPtr_m_MarginLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MarginLeft");
			TextGenerator.NativeFieldInfoPtr_m_MarginRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MarginRight");
			TextGenerator.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_Width");
			TextGenerator.NativeFieldInfoPtr_m_MeshExtents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MeshExtents");
			TextGenerator.NativeFieldInfoPtr_m_MaxCapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxCapHeight");
			TextGenerator.NativeFieldInfoPtr_m_MaxAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxAscender");
			TextGenerator.NativeFieldInfoPtr_m_MaxDescender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxDescender");
			TextGenerator.NativeFieldInfoPtr_m_IsNewPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsNewPage");
			TextGenerator.NativeFieldInfoPtr_m_IsNonBreakingSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsNonBreakingSpace");
			TextGenerator.NativeFieldInfoPtr_m_SavedWordWrapState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SavedWordWrapState");
			TextGenerator.NativeFieldInfoPtr_m_SavedLineState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SavedLineState");
			TextGenerator.NativeFieldInfoPtr_m_LoopCountA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LoopCountA");
			TextGenerator.NativeFieldInfoPtr_m_TextElementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TextElementType");
			TextGenerator.NativeFieldInfoPtr_m_IsParsingText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsParsingText");
			TextGenerator.NativeFieldInfoPtr_m_SpriteIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SpriteIndex");
			TextGenerator.NativeFieldInfoPtr_m_SpriteColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SpriteColor");
			TextGenerator.NativeFieldInfoPtr_m_CachedTextElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CachedTextElement");
			TextGenerator.NativeFieldInfoPtr_m_HighlightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_HighlightColor");
			TextGenerator.NativeFieldInfoPtr_m_CharWidthAdjDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_CharWidthAdjDelta");
			TextGenerator.NativeFieldInfoPtr_m_FxMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_FxMatrix");
			TextGenerator.NativeFieldInfoPtr_m_MaxFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaxFontSize");
			TextGenerator.NativeFieldInfoPtr_m_MinFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MinFontSize");
			TextGenerator.NativeFieldInfoPtr_m_IsCharacterWrappingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsCharacterWrappingEnabled");
			TextGenerator.NativeFieldInfoPtr_m_StartOfLineAscender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_StartOfLineAscender");
			TextGenerator.NativeFieldInfoPtr_m_LineSpacingDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_LineSpacingDelta");
			TextGenerator.NativeFieldInfoPtr_m_IsMaskingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsMaskingEnabled");
			TextGenerator.NativeFieldInfoPtr_m_MaterialReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaterialReferences");
			TextGenerator.NativeFieldInfoPtr_m_SpriteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SpriteCount");
			TextGenerator.NativeFieldInfoPtr_m_StyleStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_StyleStack");
			TextGenerator.NativeFieldInfoPtr_m_SpriteAnimationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_SpriteAnimationId");
			TextGenerator.NativeFieldInfoPtr_m_InternalTextParsingBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_InternalTextParsingBuffer");
			TextGenerator.NativeFieldInfoPtr_m_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_Attributes");
			TextGenerator.NativeFieldInfoPtr_m_XmlAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_XmlAttribute");
			TextGenerator.NativeFieldInfoPtr_m_RichTextTag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_RichTextTag");
			TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceIndexLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_MaterialReferenceIndexLookup");
			TextGenerator.NativeFieldInfoPtr_m_IsCalculatingPreferredValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsCalculatingPreferredValues");
			TextGenerator.NativeFieldInfoPtr_m_DefaultSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_DefaultSpriteAsset");
			TextGenerator.NativeFieldInfoPtr_m_TintSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_TintSprite");
			TextGenerator.NativeFieldInfoPtr_m_Ellipsis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_Ellipsis");
			TextGenerator.NativeFieldInfoPtr_m_Underline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_Underline");
			TextGenerator.NativeFieldInfoPtr_m_IsUsingBold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsUsingBold");
			TextGenerator.NativeFieldInfoPtr_m_IsSdfShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_IsSdfShader");
			TextGenerator.NativeFieldInfoPtr_m_InternalTextElementInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_InternalTextElementInfo");
			TextGenerator.NativeFieldInfoPtr_m_RecursiveCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "m_RecursiveCount");
			TextGenerator.NativeMethodInfoPtr_GetTextGenerator_Private_Static_TextGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663528);
			TextGenerator.NativeMethodInfoPtr_GenerateText_Public_Static_Void_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663529);
			TextGenerator.NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextInfo_Rect_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663530);
			TextGenerator.NativeMethodInfoPtr_GetPreferredValues_Public_Static_Vector2_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663531);
			TextGenerator.NativeMethodInfoPtr_Prepare_Private_Void_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663532);
			TextGenerator.NativeMethodInfoPtr_GenerateTextMesh_Private_Void_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663533);
			TextGenerator.NativeMethodInfoPtr_SaveWordWrappingState_Private_Void_byref_WordWrapState_Int32_Int32_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663534);
			TextGenerator.NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663535);
			TextGenerator.NativeMethodInfoPtr_ValidateHtmlTag_Protected_Boolean_Il2CppStructArray_1_Int32_Int32_byref_Int32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663536);
			TextGenerator.NativeMethodInfoPtr_SaveGlyphVertexInfo_Private_Void_Single_Single_Color32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663537);
			TextGenerator.NativeMethodInfoPtr_SaveSpriteVertexInfo_Private_Void_Color32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663538);
			TextGenerator.NativeMethodInfoPtr_DrawUnderlineMesh_Private_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663539);
			TextGenerator.NativeMethodInfoPtr_DrawTextHighlight_Private_Void_Vector3_Vector3_byref_Int32_Color32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663540);
			TextGenerator.NativeMethodInfoPtr_ClearMesh_Private_Static_Void_Boolean_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663541);
			TextGenerator.NativeMethodInfoPtr_EnableMasking_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663542);
			TextGenerator.NativeMethodInfoPtr_DisableMasking_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663543);
			TextGenerator.NativeMethodInfoPtr_SetArraySizes_Private_Void_Il2CppStructArray_1_Int32_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663544);
			TextGenerator.NativeMethodInfoPtr_GetTextElement_Internal_TextElement_TextGenerationSettings_UInt32_FontAsset_FontStyles_TextFontWeight_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663545);
			TextGenerator.NativeMethodInfoPtr_ComputeMarginSize_Private_Void_Rect_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663546);
			TextGenerator.NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663547);
			TextGenerator.NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663548);
			TextGenerator.NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TextGenerationSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663549);
			TextGenerator.NativeMethodInfoPtr_GetPaddingForMaterial_Private_Single_Material_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663550);
			TextGenerator.NativeMethodInfoPtr_GetPreferredValuesInternal_Private_Vector2_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663551);
			TextGenerator.NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_Single_Vector2_Boolean_TextGenerationSettings_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663552);
			TextGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, 100663553);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000233C File Offset: 0x0000053C
		public TextGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00010258 File Offset: 0x0000E458
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00010283 File Offset: 0x0000E483
		public unsafe static TextGenerator s_TextGenerator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextGenerator.NativeFieldInfoPtr_s_TextGenerator, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextGenerator.NativeFieldInfoPtr_s_TextGenerator, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00010298 File Offset: 0x0000E498
		// (set) Token: 0x06000313 RID: 787 RVA: 0x000102CC File Offset: 0x0000E4CC
		public unsafe Il2CppStructArray<Vector3> m_RectTransformCorners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RectTransformCorners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RectTransformCorners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000102F4 File Offset: 0x0000E4F4
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0001031C File Offset: 0x0000E51C
		public unsafe float m_MarginWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginWidth)) = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00010340 File Offset: 0x0000E540
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00010368 File Offset: 0x0000E568
		public unsafe float m_MarginHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginHeight)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0001038C File Offset: 0x0000E58C
		// (set) Token: 0x06000319 RID: 793 RVA: 0x000103C0 File Offset: 0x0000E5C0
		public unsafe Il2CppStructArray<int> m_CharBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600031A RID: 794 RVA: 0x000103E8 File Offset: 0x0000E5E8
		// (set) Token: 0x0600031B RID: 795 RVA: 0x00010410 File Offset: 0x0000E610
		public unsafe float m_PreferredWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PreferredWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PreferredWidth)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00010434 File Offset: 0x0000E634
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0001045C File Offset: 0x0000E65C
		public unsafe float m_PreferredHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PreferredHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PreferredHeight)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00010480 File Offset: 0x0000E680
		// (set) Token: 0x0600031F RID: 799 RVA: 0x000104B4 File Offset: 0x0000E6B4
		public unsafe FontAsset m_CurrentFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000320 RID: 800 RVA: 0x000104DC File Offset: 0x0000E6DC
		// (set) Token: 0x06000321 RID: 801 RVA: 0x00010510 File Offset: 0x0000E710
		public unsafe Material m_CurrentMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000322 RID: 802 RVA: 0x00010538 File Offset: 0x0000E738
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00010560 File Offset: 0x0000E760
		public unsafe int m_CurrentMaterialIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentMaterialIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentMaterialIndex)) = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00010584 File Offset: 0x0000E784
		// (set) Token: 0x06000325 RID: 805 RVA: 0x000105B6 File Offset: 0x0000E7B6
		public TextProcessingStack<MaterialReference> m_MaterialReferenceStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceStack);
				return new TextProcessingStack<MaterialReference>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<MaterialReference>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<MaterialReference>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000326 RID: 806 RVA: 0x000105EC File Offset: 0x0000E7EC
		// (set) Token: 0x06000327 RID: 807 RVA: 0x00010614 File Offset: 0x0000E814
		public unsafe float m_Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Padding)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00010638 File Offset: 0x0000E838
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0001066C File Offset: 0x0000E86C
		public unsafe SpriteAsset m_CurrentSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00010694 File Offset: 0x0000E894
		// (set) Token: 0x0600032B RID: 811 RVA: 0x000106BC File Offset: 0x0000E8BC
		public unsafe int m_TotalCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TotalCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TotalCharacterCount)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600032C RID: 812 RVA: 0x000106E0 File Offset: 0x0000E8E0
		// (set) Token: 0x0600032D RID: 813 RVA: 0x00010708 File Offset: 0x0000E908
		public unsafe float m_FontScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontScale)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0001072C File Offset: 0x0000E92C
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00010754 File Offset: 0x0000E954
		public unsafe float m_FontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontSize)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00010778 File Offset: 0x0000E978
		// (set) Token: 0x06000331 RID: 817 RVA: 0x000107A0 File Offset: 0x0000E9A0
		public unsafe float m_FontScaleMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontScaleMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontScaleMultiplier)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000332 RID: 818 RVA: 0x000107C4 File Offset: 0x0000E9C4
		// (set) Token: 0x06000333 RID: 819 RVA: 0x000107EC File Offset: 0x0000E9EC
		public unsafe float m_CurrentFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CurrentFontSize)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00010810 File Offset: 0x0000EA10
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00010842 File Offset: 0x0000EA42
		public TextProcessingStack<float> m_SizeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SizeStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SizeStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00010878 File Offset: 0x0000EA78
		// (set) Token: 0x06000337 RID: 823 RVA: 0x000108A0 File Offset: 0x0000EAA0
		public unsafe FontStyles m_FontStyleInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontStyleInternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontStyleInternal)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000108C4 File Offset: 0x0000EAC4
		// (set) Token: 0x06000339 RID: 825 RVA: 0x000108EC File Offset: 0x0000EAEC
		public unsafe FontStyleStack m_FontStyleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontStyleStack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontStyleStack)) = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00010910 File Offset: 0x0000EB10
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00010938 File Offset: 0x0000EB38
		public unsafe TextFontWeight m_FontWeightInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontWeightInternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontWeightInternal)) = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0001095C File Offset: 0x0000EB5C
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0001098E File Offset: 0x0000EB8E
		public TextProcessingStack<TextFontWeight> m_FontWeightStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontWeightStack);
				return new TextProcessingStack<TextFontWeight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextFontWeight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontWeightStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextFontWeight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000109C4 File Offset: 0x0000EBC4
		// (set) Token: 0x0600033F RID: 831 RVA: 0x000109EC File Offset: 0x0000EBEC
		public unsafe TextAlignment m_LineJustification
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineJustification);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineJustification)) = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00010A10 File Offset: 0x0000EC10
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00010A42 File Offset: 0x0000EC42
		public TextProcessingStack<TextAlignment> m_LineJustificationStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineJustificationStack);
				return new TextProcessingStack<TextAlignment>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextAlignment>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineJustificationStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextAlignment>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00010A78 File Offset: 0x0000EC78
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		public unsafe float m_BaselineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_BaselineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_BaselineOffset)) = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00010AC4 File Offset: 0x0000ECC4
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00010AF6 File Offset: 0x0000ECF6
		public TextProcessingStack<float> m_BaselineOffsetStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_BaselineOffsetStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_BaselineOffsetStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00010B2C File Offset: 0x0000ED2C
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00010B54 File Offset: 0x0000ED54
		public unsafe Color32 m_FontColor32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontColor32);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FontColor32)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00010B78 File Offset: 0x0000ED78
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		public unsafe Color32 m_HtmlColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HtmlColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HtmlColor)) = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00010BEC File Offset: 0x0000EDEC
		public unsafe Color32 m_UnderlineColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_UnderlineColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_UnderlineColor)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00010C10 File Offset: 0x0000EE10
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00010C38 File Offset: 0x0000EE38
		public unsafe Color32 m_StrikethroughColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StrikethroughColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StrikethroughColor)) = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00010C5C File Offset: 0x0000EE5C
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00010C8E File Offset: 0x0000EE8E
		public TextProcessingStack<Color32> m_ColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00010CC4 File Offset: 0x0000EEC4
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00010CF6 File Offset: 0x0000EEF6
		public TextProcessingStack<Color32> m_UnderlineColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_UnderlineColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_UnderlineColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00010D2C File Offset: 0x0000EF2C
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00010D5E File Offset: 0x0000EF5E
		public TextProcessingStack<Color32> m_StrikethroughColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StrikethroughColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StrikethroughColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00010D94 File Offset: 0x0000EF94
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00010DC6 File Offset: 0x0000EFC6
		public TextProcessingStack<Color32> m_HighlightColorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HighlightColorStack);
				return new TextProcessingStack<Color32>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HighlightColorStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<Color32>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00010DFC File Offset: 0x0000EFFC
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00010E30 File Offset: 0x0000F030
		public unsafe TextColorGradient m_ColorGradientPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorGradientPreset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextColorGradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorGradientPreset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00010E58 File Offset: 0x0000F058
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00010E8A File Offset: 0x0000F08A
		public TextProcessingStack<TextColorGradient> m_ColorGradientStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorGradientStack);
				return new TextProcessingStack<TextColorGradient>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<TextColorGradient>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ColorGradientStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<TextColorGradient>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00010EC0 File Offset: 0x0000F0C0
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00010EF2 File Offset: 0x0000F0F2
		public TextProcessingStack<int> m_ActionStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ActionStack);
				return new TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_ActionStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00010F28 File Offset: 0x0000F128
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00010F50 File Offset: 0x0000F150
		public unsafe bool m_IsFxMatrixSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsFxMatrixSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsFxMatrixSet)) = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00010F74 File Offset: 0x0000F174
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00010F9C File Offset: 0x0000F19C
		public unsafe float m_LineOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineOffset)) = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00010FC0 File Offset: 0x0000F1C0
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		public unsafe float m_LineHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineHeight)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0001100C File Offset: 0x0000F20C
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00011034 File Offset: 0x0000F234
		public unsafe float m_CSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CSpacing)) = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00011058 File Offset: 0x0000F258
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00011080 File Offset: 0x0000F280
		public unsafe float m_MonoSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MonoSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MonoSpacing)) = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000110A4 File Offset: 0x0000F2A4
		// (set) Token: 0x06000367 RID: 871 RVA: 0x000110CC File Offset: 0x0000F2CC
		public unsafe float m_XAdvance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_XAdvance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_XAdvance)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000368 RID: 872 RVA: 0x000110F0 File Offset: 0x0000F2F0
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00011118 File Offset: 0x0000F318
		public unsafe float m_TagLineIndent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagLineIndent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagLineIndent)) = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001113C File Offset: 0x0000F33C
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00011164 File Offset: 0x0000F364
		public unsafe float m_TagIndent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagIndent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagIndent)) = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00011188 File Offset: 0x0000F388
		// (set) Token: 0x0600036D RID: 877 RVA: 0x000111BA File Offset: 0x0000F3BA
		public TextProcessingStack<float> m_IndentStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IndentStack);
				return new TextProcessingStack<float>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IndentStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<float>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000111F0 File Offset: 0x0000F3F0
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00011218 File Offset: 0x0000F418
		public unsafe bool m_TagNoParsing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagNoParsing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TagNoParsing)) = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0001123C File Offset: 0x0000F43C
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00011264 File Offset: 0x0000F464
		public unsafe int m_CharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharacterCount)) = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00011288 File Offset: 0x0000F488
		// (set) Token: 0x06000373 RID: 883 RVA: 0x000112B0 File Offset: 0x0000F4B0
		public unsafe int m_FirstCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstCharacterOfLine)) = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000112D4 File Offset: 0x0000F4D4
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000112FC File Offset: 0x0000F4FC
		public unsafe int m_LastCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LastCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LastCharacterOfLine)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011320 File Offset: 0x0000F520
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00011348 File Offset: 0x0000F548
		public unsafe int m_FirstVisibleCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstVisibleCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstVisibleCharacterOfLine)) = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001136C File Offset: 0x0000F56C
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00011394 File Offset: 0x0000F594
		public unsafe int m_LastVisibleCharacterOfLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LastVisibleCharacterOfLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LastVisibleCharacterOfLine)) = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000113B8 File Offset: 0x0000F5B8
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000113E0 File Offset: 0x0000F5E0
		public unsafe float m_MaxLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxLineAscender)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00011404 File Offset: 0x0000F604
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0001142C File Offset: 0x0000F62C
		public unsafe float m_MaxLineDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxLineDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxLineDescender)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00011450 File Offset: 0x0000F650
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00011478 File Offset: 0x0000F678
		public unsafe int m_LineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineNumber)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0001149C File Offset: 0x0000F69C
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000114C4 File Offset: 0x0000F6C4
		public unsafe int m_LineVisibleCharacterCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineVisibleCharacterCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineVisibleCharacterCount)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000114E8 File Offset: 0x0000F6E8
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00011510 File Offset: 0x0000F710
		public unsafe int m_FirstOverflowCharacterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstOverflowCharacterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FirstOverflowCharacterIndex)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00011534 File Offset: 0x0000F734
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0001155C File Offset: 0x0000F75C
		public unsafe int m_PageNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PageNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_PageNumber)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00011580 File Offset: 0x0000F780
		// (set) Token: 0x06000387 RID: 903 RVA: 0x000115A8 File Offset: 0x0000F7A8
		public unsafe float m_MarginLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginLeft);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginLeft)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000388 RID: 904 RVA: 0x000115CC File Offset: 0x0000F7CC
		// (set) Token: 0x06000389 RID: 905 RVA: 0x000115F4 File Offset: 0x0000F7F4
		public unsafe float m_MarginRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginRight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MarginRight)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00011618 File Offset: 0x0000F818
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00011640 File Offset: 0x0000F840
		public unsafe float m_Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Width)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00011664 File Offset: 0x0000F864
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0001168C File Offset: 0x0000F88C
		public unsafe Extents m_MeshExtents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MeshExtents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MeshExtents)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000116B0 File Offset: 0x0000F8B0
		// (set) Token: 0x0600038F RID: 911 RVA: 0x000116D8 File Offset: 0x0000F8D8
		public unsafe float m_MaxCapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxCapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxCapHeight)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000390 RID: 912 RVA: 0x000116FC File Offset: 0x0000F8FC
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00011724 File Offset: 0x0000F924
		public unsafe float m_MaxAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxAscender)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00011748 File Offset: 0x0000F948
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00011770 File Offset: 0x0000F970
		public unsafe float m_MaxDescender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxDescender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxDescender)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00011794 File Offset: 0x0000F994
		// (set) Token: 0x06000395 RID: 917 RVA: 0x000117BC File Offset: 0x0000F9BC
		public unsafe bool m_IsNewPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsNewPage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsNewPage)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000396 RID: 918 RVA: 0x000117E0 File Offset: 0x0000F9E0
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00011808 File Offset: 0x0000FA08
		public unsafe bool m_IsNonBreakingSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsNonBreakingSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsNonBreakingSpace)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0001182C File Offset: 0x0000FA2C
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0001185E File Offset: 0x0000FA5E
		public WordWrapState m_SavedWordWrapState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SavedWordWrapState);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SavedWordWrapState), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00011894 File Offset: 0x0000FA94
		// (set) Token: 0x0600039B RID: 923 RVA: 0x000118C6 File Offset: 0x0000FAC6
		public WordWrapState m_SavedLineState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SavedLineState);
				return new WordWrapState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SavedLineState), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WordWrapState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000118FC File Offset: 0x0000FAFC
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00011924 File Offset: 0x0000FB24
		public unsafe int m_LoopCountA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LoopCountA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LoopCountA)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00011948 File Offset: 0x0000FB48
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00011970 File Offset: 0x0000FB70
		public unsafe TextElementType m_TextElementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TextElementType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TextElementType)) = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00011994 File Offset: 0x0000FB94
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x000119BC File Offset: 0x0000FBBC
		public unsafe bool m_IsParsingText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsParsingText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsParsingText)) = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000119E0 File Offset: 0x0000FBE0
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00011A08 File Offset: 0x0000FC08
		public unsafe int m_SpriteIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteIndex)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00011A2C File Offset: 0x0000FC2C
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00011A54 File Offset: 0x0000FC54
		public unsafe Color32 m_SpriteColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteColor)) = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00011A78 File Offset: 0x0000FC78
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00011AAC File Offset: 0x0000FCAC
		public unsafe TextElement m_CachedTextElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CachedTextElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CachedTextElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00011AD4 File Offset: 0x0000FCD4
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00011AFC File Offset: 0x0000FCFC
		public unsafe Color32 m_HighlightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HighlightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_HighlightColor)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00011B20 File Offset: 0x0000FD20
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00011B48 File Offset: 0x0000FD48
		public unsafe float m_CharWidthAdjDelta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharWidthAdjDelta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_CharWidthAdjDelta)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00011B6C File Offset: 0x0000FD6C
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00011B94 File Offset: 0x0000FD94
		public unsafe Matrix4x4 m_FxMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FxMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_FxMatrix)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00011BE0 File Offset: 0x0000FDE0
		public unsafe float m_MaxFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaxFontSize)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00011C04 File Offset: 0x0000FE04
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00011C2C File Offset: 0x0000FE2C
		public unsafe float m_MinFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MinFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MinFontSize)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00011C50 File Offset: 0x0000FE50
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00011C78 File Offset: 0x0000FE78
		public unsafe bool m_IsCharacterWrappingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsCharacterWrappingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsCharacterWrappingEnabled)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00011C9C File Offset: 0x0000FE9C
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		public unsafe float m_StartOfLineAscender
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StartOfLineAscender);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StartOfLineAscender)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00011CE8 File Offset: 0x0000FEE8
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00011D10 File Offset: 0x0000FF10
		public unsafe float m_LineSpacingDelta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineSpacingDelta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_LineSpacingDelta)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x00011D34 File Offset: 0x0000FF34
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00011D5C File Offset: 0x0000FF5C
		public unsafe bool m_IsMaskingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsMaskingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsMaskingEnabled)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00011D80 File Offset: 0x0000FF80
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00011DB4 File Offset: 0x0000FFB4
		public unsafe Il2CppReferenceArray<MaterialReference> m_MaterialReferences
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferences);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MaterialReference>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferences), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00011DDC File Offset: 0x0000FFDC
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00011E04 File Offset: 0x00010004
		public unsafe int m_SpriteCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteCount)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00011E28 File Offset: 0x00010028
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00011E5A File Offset: 0x0001005A
		public TextProcessingStack<int> m_StyleStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StyleStack);
				return new TextProcessingStack<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_StyleStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextProcessingStack<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00011E90 File Offset: 0x00010090
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00011EB8 File Offset: 0x000100B8
		public unsafe int m_SpriteAnimationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteAnimationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_SpriteAnimationId)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00011EDC File Offset: 0x000100DC
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00011F10 File Offset: 0x00010110
		public unsafe Il2CppStructArray<uint> m_InternalTextParsingBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_InternalTextParsingBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_InternalTextParsingBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00011F38 File Offset: 0x00010138
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00011F6C File Offset: 0x0001016C
		public unsafe Il2CppStructArray<RichTextTagAttribute> m_Attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RichTextTagAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00011F94 File Offset: 0x00010194
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00011FC8 File Offset: 0x000101C8
		public unsafe Il2CppStructArray<XmlTagAttribute> m_XmlAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_XmlAttribute);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XmlTagAttribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_XmlAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00011FF0 File Offset: 0x000101F0
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00012024 File Offset: 0x00010224
		public unsafe Il2CppStructArray<char> m_RichTextTag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RichTextTag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RichTextTag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0001204C File Offset: 0x0001024C
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00012080 File Offset: 0x00010280
		public unsafe Dictionary<int, int> m_MaterialReferenceIndexLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceIndexLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_MaterialReferenceIndexLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000120A8 File Offset: 0x000102A8
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000120D0 File Offset: 0x000102D0
		public unsafe bool m_IsCalculatingPreferredValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsCalculatingPreferredValues);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsCalculatingPreferredValues)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000120F4 File Offset: 0x000102F4
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00012128 File Offset: 0x00010328
		public unsafe SpriteAsset m_DefaultSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_DefaultSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_DefaultSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00012150 File Offset: 0x00010350
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00012178 File Offset: 0x00010378
		public unsafe bool m_TintSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TintSprite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_TintSprite)) = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0001219C File Offset: 0x0001039C
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x000121CE File Offset: 0x000103CE
		public TextGenerator.SpecialCharacter m_Ellipsis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Ellipsis);
				return new TextGenerator.SpecialCharacter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Ellipsis), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00012204 File Offset: 0x00010404
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00012236 File Offset: 0x00010436
		public TextGenerator.SpecialCharacter m_Underline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Underline);
				return new TextGenerator.SpecialCharacter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_Underline), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0001226C File Offset: 0x0001046C
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00012294 File Offset: 0x00010494
		public unsafe bool m_IsUsingBold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsUsingBold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsUsingBold)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000122B8 File Offset: 0x000104B8
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x000122E0 File Offset: 0x000104E0
		public unsafe bool m_IsSdfShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsSdfShader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_IsSdfShader)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00012304 File Offset: 0x00010504
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00012338 File Offset: 0x00010538
		public unsafe Il2CppReferenceArray<TextElementInfo> m_InternalTextElementInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_InternalTextElementInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TextElementInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_InternalTextElementInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00012360 File Offset: 0x00010560
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00012388 File Offset: 0x00010588
		public unsafe int m_RecursiveCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RecursiveCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.NativeFieldInfoPtr_m_RecursiveCount)) = value;
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000123AC File Offset: 0x000105AC
		public static Vector2 GetCursorPosition(TextGenerationSettings settings, int index)
		{
			bool flag = settings.fontAsset == null || settings.fontAsset.characterLookupTable == null;
			Vector2 vector;
			if (flag)
			{
				Debug.LogWarning("Can't Generate Mesh, No Font Asset has been assigned.");
				vector = Vector2.zero;
			}
			else
			{
				TextInfo textInfo = new TextInfo();
				TextGenerator.GenerateText(settings, textInfo);
				vector = TextGenerator.GetCursorPosition(textInfo, settings.screenRect, index, true);
			}
			return vector;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00012414 File Offset: 0x00010614
		public static float GetPreferredWidth(TextGenerationSettings settings, TextInfo textInfo)
		{
			bool flag = settings.fontAsset == null || settings.fontAsset.characterLookupTable == null;
			float num;
			if (flag)
			{
				Debug.LogWarning("Can't Generate Mesh, No Font Asset has been assigned.");
				num = 0f;
			}
			else
			{
				TextGenerator textGenerator = TextGenerator.GetTextGenerator();
				textGenerator.Prepare(settings, textInfo);
				num = textGenerator.GetPreferredWidthInternal(settings, textInfo);
			}
			return num;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00012474 File Offset: 0x00010674
		public static float GetPreferredHeight(TextGenerationSettings settings, TextInfo textInfo)
		{
			bool flag = settings.fontAsset == null || settings.fontAsset.characterLookupTable == null;
			float num;
			if (flag)
			{
				Debug.LogWarning("Can't Generate Mesh, No Font Asset has been assigned.");
				num = 0f;
			}
			else
			{
				TextGenerator textGenerator = TextGenerator.GetTextGenerator();
				textGenerator.Prepare(settings, textInfo);
				num = textGenerator.GetPreferredHeightInternal(settings, textInfo);
			}
			return num;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00008605 File Offset: 0x00006805
		public bool ValidateRichTextTag(string sourceText, ref int readIndex, ref int writeIndex, TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000124D4 File Offset: 0x000106D4
		public float GetPreferredWidthInternal(TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			bool flag = generationSettings.textSettings == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = (generationSettings.autoSize ? generationSettings.fontSizeMax : this.m_FontSize);
				this.m_MinFontSize = generationSettings.fontSizeMin;
				this.m_MaxFontSize = generationSettings.fontSizeMax;
				this.m_CharWidthAdjDelta = 0f;
				Vector2 largePositiveVector = TextGeneratorUtilities.largePositiveVector2;
				this.m_RecursiveCount = 0;
				float x = this.CalculatePreferredValues(num2, largePositiveVector, true, generationSettings, textInfo).x;
				num = x;
			}
			return num;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001255C File Offset: 0x0001075C
		public float GetPreferredHeightInternal(TextGenerationSettings generationSettings, TextInfo textInfo)
		{
			bool flag = generationSettings.textSettings == null;
			float num;
			if (flag)
			{
				num = 0f;
			}
			else
			{
				float num2 = (generationSettings.autoSize ? generationSettings.fontSizeMax : this.m_FontSize);
				this.m_MinFontSize = generationSettings.fontSizeMin;
				this.m_MaxFontSize = generationSettings.fontSizeMax;
				this.m_CharWidthAdjDelta = 0f;
				Vector2 vector = new Vector2((this.m_MarginWidth != 0f) ? this.m_MarginWidth : 32767f, 32767f);
				this.m_RecursiveCount = 0;
				float y = this.CalculatePreferredValues(num2, vector, !generationSettings.autoSize, generationSettings, textInfo).y;
				num = y;
			}
			return num;
		}

		// Token: 0x04000224 RID: 548
		private static readonly IntPtr NativeFieldInfoPtr_s_TextGenerator;

		// Token: 0x04000225 RID: 549
		private static readonly IntPtr NativeFieldInfoPtr_m_RectTransformCorners;

		// Token: 0x04000226 RID: 550
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginWidth;

		// Token: 0x04000227 RID: 551
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginHeight;

		// Token: 0x04000228 RID: 552
		private static readonly IntPtr NativeFieldInfoPtr_m_CharBuffer;

		// Token: 0x04000229 RID: 553
		private static readonly IntPtr NativeFieldInfoPtr_m_PreferredWidth;

		// Token: 0x0400022A RID: 554
		private static readonly IntPtr NativeFieldInfoPtr_m_PreferredHeight;

		// Token: 0x0400022B RID: 555
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFontAsset;

		// Token: 0x0400022C RID: 556
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentMaterial;

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentMaterialIndex;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeFieldInfoPtr_m_MaterialReferenceStack;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentSpriteAsset;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_m_TotalCharacterCount;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_m_FontScale;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeFieldInfoPtr_m_FontSize;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeFieldInfoPtr_m_FontScaleMultiplier;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFontSize;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_m_SizeStack;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_m_FontStyleInternal;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeFieldInfoPtr_m_FontStyleStack;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeFieldInfoPtr_m_FontWeightInternal;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeFieldInfoPtr_m_FontWeightStack;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeFieldInfoPtr_m_LineJustification;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeFieldInfoPtr_m_LineJustificationStack;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeFieldInfoPtr_m_BaselineOffset;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeFieldInfoPtr_m_BaselineOffsetStack;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeFieldInfoPtr_m_FontColor32;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeFieldInfoPtr_m_HtmlColor;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeFieldInfoPtr_m_UnderlineColor;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeFieldInfoPtr_m_StrikethroughColor;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorStack;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeFieldInfoPtr_m_UnderlineColorStack;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeFieldInfoPtr_m_StrikethroughColorStack;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeFieldInfoPtr_m_HighlightColorStack;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradientPreset;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorGradientStack;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_m_ActionStack;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_m_IsFxMatrixSet;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_m_LineOffset;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_m_LineHeight;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_m_CSpacing;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_m_MonoSpacing;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_m_XAdvance;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_m_TagLineIndent;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_m_TagIndent;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_m_IndentStack;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_m_TagNoParsing;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_m_CharacterCount;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstCharacterOfLine;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_m_LastCharacterOfLine;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstVisibleCharacterOfLine;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeFieldInfoPtr_m_LastVisibleCharacterOfLine;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxLineAscender;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxLineDescender;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeFieldInfoPtr_m_LineNumber;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeFieldInfoPtr_m_LineVisibleCharacterCount;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstOverflowCharacterIndex;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeFieldInfoPtr_m_PageNumber;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginLeft;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeFieldInfoPtr_m_MarginRight;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeFieldInfoPtr_m_MeshExtents;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxCapHeight;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxAscender;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxDescender;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeFieldInfoPtr_m_IsNewPage;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_m_IsNonBreakingSpace;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedWordWrapState;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_m_SavedLineState;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeFieldInfoPtr_m_LoopCountA;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeFieldInfoPtr_m_TextElementType;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeFieldInfoPtr_m_IsParsingText;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteIndex;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteColor;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedTextElement;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_m_HighlightColor;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_m_CharWidthAdjDelta;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_m_FxMatrix;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxFontSize;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeFieldInfoPtr_m_MinFontSize;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeFieldInfoPtr_m_IsCharacterWrappingEnabled;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_m_StartOfLineAscender;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeFieldInfoPtr_m_LineSpacingDelta;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeFieldInfoPtr_m_IsMaskingEnabled;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeFieldInfoPtr_m_MaterialReferences;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteCount;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleStack;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteAnimationId;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalTextParsingBuffer;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeFieldInfoPtr_m_Attributes;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_m_XmlAttribute;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_m_RichTextTag;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_m_MaterialReferenceIndexLookup;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr_m_IsCalculatingPreferredValues;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultSpriteAsset;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeFieldInfoPtr_m_TintSprite;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeFieldInfoPtr_m_Ellipsis;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeFieldInfoPtr_m_Underline;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_m_IsUsingBold;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_m_IsSdfShader;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalTextElementInfo;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_m_RecursiveCount;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_GetTextGenerator_Private_Static_TextGenerator_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_GenerateText_Public_Static_Void_TextGenerationSettings_TextInfo_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextInfo_Rect_Int32_Boolean_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValues_Public_Static_Vector2_TextGenerationSettings_TextInfo_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_Prepare_Private_Void_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTextMesh_Private_Void_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_SaveWordWrappingState_Private_Void_byref_WordWrapState_Int32_Int32_TextInfo_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_RestoreWordWrappingState_Protected_Int32_byref_WordWrapState_TextInfo_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_ValidateHtmlTag_Protected_Boolean_Il2CppStructArray_1_Int32_Int32_byref_Int32_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_SaveGlyphVertexInfo_Private_Void_Single_Single_Color32_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_SaveSpriteVertexInfo_Private_Void_Color32_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_DrawUnderlineMesh_Private_Void_Vector3_Vector3_byref_Int32_Single_Single_Single_Single_Color32_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_DrawTextHighlight_Private_Void_Vector3_Vector3_byref_Int32_Color32_TextGenerationSettings_TextInfo_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_ClearMesh_Private_Static_Void_Boolean_TextInfo_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_EnableMasking_Private_Void_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_DisableMasking_Private_Void_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_SetArraySizes_Private_Void_Il2CppStructArray_1_Int32_TextGenerationSettings_TextInfo_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_GetTextElement_Internal_TextElement_TextGenerationSettings_UInt32_FontAsset_FontStyles_TextFontWeight_byref_Boolean_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_ComputeMarginSize_Private_Void_Rect_Vector4_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_GetSpecialCharacters_Protected_Void_TextGenerationSettings_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_GetEllipsisSpecialCharacter_Protected_Void_TextGenerationSettings_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_GetUnderlineSpecialCharacter_Protected_Void_TextGenerationSettings_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_GetPaddingForMaterial_Private_Single_Material_Boolean_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredValuesInternal_Private_Vector2_TextGenerationSettings_TextInfo_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_CalculatePreferredValues_Protected_Virtual_New_Vector2_Single_Vector2_Boolean_TextGenerationSettings_TextInfo_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000028 RID: 40
		public sealed class SpecialCharacter : ValueType
		{
			// Token: 0x060003E4 RID: 996 RVA: 0x00012610 File Offset: 0x00010810
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1044284, RefRangeEnd = 1044285, XrefRangeStart = 1044271, XrefRangeEnd = 1044284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpecialCharacter(Character character, int materialIndex)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(character);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref materialIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextGenerator.SpecialCharacter.NativeMethodInfoPtr__ctor_Public_Void_Character_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x0001268C File Offset: 0x0001088C
			// Note: this type is marked as 'beforefieldinit'.
			static SpecialCharacter()
			{
				Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextGenerator>.NativeClassPtr, "SpecialCharacter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr);
				TextGenerator.SpecialCharacter.NativeFieldInfoPtr_character = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, "character");
				TextGenerator.SpecialCharacter.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, "fontAsset");
				TextGenerator.SpecialCharacter.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, "material");
				TextGenerator.SpecialCharacter.NativeFieldInfoPtr_materialIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, "materialIndex");
				TextGenerator.SpecialCharacter.NativeMethodInfoPtr__ctor_Public_Void_Character_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr, 100663554);
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x0000248C File Offset: 0x0000068C
			public SpecialCharacter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003E7 RID: 999 RVA: 0x0001271B File Offset: 0x0001091B
			public SpecialCharacter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextGenerator.SpecialCharacter>.NativeClassPtr))
			{
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00012730 File Offset: 0x00010930
			// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00012764 File Offset: 0x00010964
			public unsafe Character character
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_character);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Character>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_character), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x0001278C File Offset: 0x0001098C
			// (set) Token: 0x060003EB RID: 1003 RVA: 0x000127C0 File Offset: 0x000109C0
			public unsafe FontAsset fontAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_fontAsset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x060003EC RID: 1004 RVA: 0x000127E8 File Offset: 0x000109E8
			// (set) Token: 0x060003ED RID: 1005 RVA: 0x0001281C File Offset: 0x00010A1C
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x060003EE RID: 1006 RVA: 0x00012844 File Offset: 0x00010A44
			// (set) Token: 0x060003EF RID: 1007 RVA: 0x0001286C File Offset: 0x00010A6C
			public unsafe int materialIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_materialIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextGenerator.SpecialCharacter.NativeFieldInfoPtr_materialIndex)) = value;
				}
			}

			// Token: 0x040002A5 RID: 677
			private static readonly IntPtr NativeFieldInfoPtr_character;

			// Token: 0x040002A6 RID: 678
			private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

			// Token: 0x040002A7 RID: 679
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x040002A8 RID: 680
			private static readonly IntPtr NativeFieldInfoPtr_materialIndex;

			// Token: 0x040002A9 RID: 681
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Character_Int32_0;
		}
	}
}
