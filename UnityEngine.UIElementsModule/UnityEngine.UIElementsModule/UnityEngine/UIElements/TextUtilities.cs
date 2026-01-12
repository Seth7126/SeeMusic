using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B8 RID: 696
	public static class TextUtilities : Object
	{
		// Token: 0x0600259E RID: 9630 RVA: 0x000B2068 File Offset: 0x000B0268
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662751, RefRangeEnd = 662754, XrefRangeStart = 662741, XrefRangeEnd = 662751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeTextScaling(Matrix4x4 worldMatrix, float pixelsPerPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref worldMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000B20D0 File Offset: 0x000B02D0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 662784, RefRangeEnd = 662790, XrefRangeStart = 662754, XrefRangeEnd = 662784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 MeasureVisualElementTextSize(VisualElement ve, string textToMeasure, float width, VisualElement.MeasureMode widthMode, float height, VisualElement.MeasureMode heightMode, ITextHandle textHandle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(textToMeasure);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textHandle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_MeasureVisualElementTextSize_Internal_Static_Vector2_VisualElement_String_Single_MeasureMode_Single_MeasureMode_ITextHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000B21A4 File Offset: 0x000B03A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662790, XrefRangeEnd = 662806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontAsset GetFontAsset(MeshGenerationContextUtils.TextParams textParam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParam));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_TextParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x000B2208 File Offset: 0x000B0408
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662833, RefRangeEnd = 662834, XrefRangeStart = 662806, XrefRangeEnd = 662833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FontAsset GetFontAsset(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x000B2268 File Offset: 0x000B0468
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662848, RefRangeEnd = 662849, XrefRangeStart = 662834, XrefRangeEnd = 662848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Font GetFont(MeshGenerationContextUtils.TextParams textParam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParam));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetFont_Internal_Static_Font_TextParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x000B22CC File Offset: 0x000B04CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662863, RefRangeEnd = 662866, XrefRangeStart = 662849, XrefRangeEnd = 662863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Font GetFont(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetFont_Internal_Static_Font_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000B232C File Offset: 0x000B052C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 662872, RefRangeEnd = 662874, XrefRangeStart = 662866, XrefRangeEnd = 662872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFontAssigned(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x000B2384 File Offset: 0x000B0584
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662878, RefRangeEnd = 662881, XrefRangeStart = 662874, XrefRangeEnd = 662878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFontAssigned(MeshGenerationContextUtils.TextParams textParams)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_TextParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000B23E4 File Offset: 0x000B05E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662881, XrefRangeEnd = 662888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PanelTextSettings GetTextSettingsFrom(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PanelTextSettings>(intPtr3) : null;
			}
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x000B2444 File Offset: 0x000B0644
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662894, RefRangeEnd = 662897, XrefRangeStart = 662888, XrefRangeEnd = 662894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PanelTextSettings GetTextSettingsFrom(MeshGenerationContextUtils.TextParams textParam)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParam));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_TextParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PanelTextSettings>(intPtr3) : null;
			}
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x000B24A8 File Offset: 0x000B06A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 662923, RefRangeEnd = 662924, XrefRangeStart = 662897, XrefRangeEnd = 662923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.UIElements.UIR.TextCoreSettings GetTextCoreSettingsForElement(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextUtilities.NativeMethodInfoPtr_GetTextCoreSettingsForElement_Internal_Static_TextCoreSettings_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000B2500 File Offset: 0x000B0700
		// Note: this type is marked as 'beforefieldinit'.
		static TextUtilities()
		{
			Il2CppClassPointerStore<TextUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr);
			TextUtilities.NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667729);
			TextUtilities.NativeMethodInfoPtr_MeasureVisualElementTextSize_Internal_Static_Vector2_VisualElement_String_Single_MeasureMode_Single_MeasureMode_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667730);
			TextUtilities.NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667731);
			TextUtilities.NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667732);
			TextUtilities.NativeMethodInfoPtr_GetFont_Internal_Static_Font_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667733);
			TextUtilities.NativeMethodInfoPtr_GetFont_Internal_Static_Font_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667734);
			TextUtilities.NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667735);
			TextUtilities.NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667736);
			TextUtilities.NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667737);
			TextUtilities.NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_TextParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667738);
			TextUtilities.NativeMethodInfoPtr_GetTextCoreSettingsForElement_Internal_Static_TextCoreSettings_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextUtilities>.NativeClassPtr, 100667739);
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x000022B4 File Offset: 0x000004B4
		public TextUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A83 RID: 6787
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0;

		// Token: 0x04001A84 RID: 6788
		private static readonly IntPtr NativeMethodInfoPtr_MeasureVisualElementTextSize_Internal_Static_Vector2_VisualElement_String_Single_MeasureMode_Single_MeasureMode_ITextHandle_0;

		// Token: 0x04001A85 RID: 6789
		private static readonly IntPtr NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_TextParams_0;

		// Token: 0x04001A86 RID: 6790
		private static readonly IntPtr NativeMethodInfoPtr_GetFontAsset_Internal_Static_FontAsset_VisualElement_0;

		// Token: 0x04001A87 RID: 6791
		private static readonly IntPtr NativeMethodInfoPtr_GetFont_Internal_Static_Font_TextParams_0;

		// Token: 0x04001A88 RID: 6792
		private static readonly IntPtr NativeMethodInfoPtr_GetFont_Internal_Static_Font_VisualElement_0;

		// Token: 0x04001A89 RID: 6793
		private static readonly IntPtr NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_VisualElement_0;

		// Token: 0x04001A8A RID: 6794
		private static readonly IntPtr NativeMethodInfoPtr_IsFontAssigned_Internal_Static_Boolean_TextParams_0;

		// Token: 0x04001A8B RID: 6795
		private static readonly IntPtr NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_VisualElement_0;

		// Token: 0x04001A8C RID: 6796
		private static readonly IntPtr NativeMethodInfoPtr_GetTextSettingsFrom_Internal_Static_PanelTextSettings_TextParams_0;

		// Token: 0x04001A8D RID: 6797
		private static readonly IntPtr NativeMethodInfoPtr_GetTextCoreSettingsForElement_Internal_Static_TextCoreSettings_VisualElement_0;
	}
}
