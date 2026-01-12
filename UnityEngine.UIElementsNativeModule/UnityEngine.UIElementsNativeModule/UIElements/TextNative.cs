using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.UIElements
{
	// Token: 0x02000040 RID: 64
	public static class TextNative : Object
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x00008504 File Offset: 0x00006704
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161905, RefRangeEnd = 1161906, XrefRangeStart = 1161897, XrefRangeEnd = 1161905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetCursorPosition(TextNativeSettings settings, Rect rect, int cursorIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextNativeSettings_Rect_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00008588 File Offset: 0x00006788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161915, RefRangeEnd = 1161916, XrefRangeStart = 1161906, XrefRangeEnd = 1161915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeTextWidth(TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_ComputeTextWidth_Public_Static_Single_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000085E8 File Offset: 0x000067E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161925, RefRangeEnd = 1161926, XrefRangeStart = 1161916, XrefRangeEnd = 1161925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeTextHeight(TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_ComputeTextHeight_Public_Static_Single_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00008648 File Offset: 0x00006848
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161944, RefRangeEnd = 1161946, XrefRangeStart = 1161926, XrefRangeEnd = 1161944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeArray<TextVertex> GetVertices(TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_GetVertices_Public_Static_NativeArray_1_TextVertex_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<TextVertex>(intPtr);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000086A0 File Offset: 0x000068A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161957, RefRangeEnd = 1161959, XrefRangeStart = 1161946, XrefRangeEnd = 1161957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetOffset(TextNativeSettings settings, Rect screenRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_GetOffset_Public_Static_Vector2_TextNativeSettings_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00008710 File Offset: 0x00006910
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662751, RefRangeEnd = 662754, XrefRangeStart = 662751, XrefRangeEnd = 662754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00008778 File Offset: 0x00006978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161959, XrefRangeEnd = 1161961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DoComputeTextWidth(TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoComputeTextWidth_Private_Static_Single_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000087D8 File Offset: 0x000069D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161961, XrefRangeEnd = 1161963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DoComputeTextHeight(TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoComputeTextHeight_Private_Static_Single_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00008838 File Offset: 0x00006A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161963, XrefRangeEnd = 1161965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 DoGetCursorPosition(TextNativeSettings settings, Rect rect, int cursorPosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoGetCursorPosition_Private_Static_Vector2_TextNativeSettings_Rect_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000088BC File Offset: 0x00006ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161965, XrefRangeEnd = 1161967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVertices(TextNativeSettings settings, IntPtr buffer, int vertexSize, ref int vertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_GetVertices_Private_Static_Void_TextNativeSettings_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00008948 File Offset: 0x00006B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161967, XrefRangeEnd = 1161969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 DoGetOffset(TextNativeSettings settings, Rect rect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(settings));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoGetOffset_Private_Static_Vector2_TextNativeSettings_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000089B8 File Offset: 0x00006BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161969, XrefRangeEnd = 1161971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DoComputeTextWidth_Injected(ref TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoComputeTextWidth_Injected_Private_Static_Single_byref_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00008A14 File Offset: 0x00006C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161971, XrefRangeEnd = 1161973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DoComputeTextHeight_Injected(ref TextNativeSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoComputeTextHeight_Injected_Private_Static_Single_byref_TextNativeSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00008A70 File Offset: 0x00006C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161973, XrefRangeEnd = 1161975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoGetCursorPosition_Injected(ref TextNativeSettings settings, ref Rect rect, int cursorPosition, out Vector2 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cursorPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoGetCursorPosition_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_Int32_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00008AF8 File Offset: 0x00006CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161975, XrefRangeEnd = 1161977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVertices_Injected(ref TextNativeSettings settings, IntPtr buffer, int vertexSize, ref int vertexCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_GetVertices_Injected_Private_Static_Void_byref_TextNativeSettings_IntPtr_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00008B80 File Offset: 0x00006D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161977, XrefRangeEnd = 1161979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoGetOffset_Injected(ref TextNativeSettings settings, ref Rect rect, out Vector2 ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rect;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextNative.NativeMethodInfoPtr_DoGetOffset_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00008BF4 File Offset: 0x00006DF4
		// Note: this type is marked as 'beforefieldinit'.
		static TextNative()
		{
			Il2CppClassPointerStore<TextNative>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements", "TextNative");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextNative>.NativeClassPtr);
			TextNative.NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextNativeSettings_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663469);
			TextNative.NativeMethodInfoPtr_ComputeTextWidth_Public_Static_Single_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663470);
			TextNative.NativeMethodInfoPtr_ComputeTextHeight_Public_Static_Single_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663471);
			TextNative.NativeMethodInfoPtr_GetVertices_Public_Static_NativeArray_1_TextVertex_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663472);
			TextNative.NativeMethodInfoPtr_GetOffset_Public_Static_Vector2_TextNativeSettings_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663473);
			TextNative.NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663474);
			TextNative.NativeMethodInfoPtr_DoComputeTextWidth_Private_Static_Single_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663475);
			TextNative.NativeMethodInfoPtr_DoComputeTextHeight_Private_Static_Single_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663476);
			TextNative.NativeMethodInfoPtr_DoGetCursorPosition_Private_Static_Vector2_TextNativeSettings_Rect_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663477);
			TextNative.NativeMethodInfoPtr_GetVertices_Private_Static_Void_TextNativeSettings_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663478);
			TextNative.NativeMethodInfoPtr_DoGetOffset_Private_Static_Vector2_TextNativeSettings_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663479);
			TextNative.NativeMethodInfoPtr_DoComputeTextWidth_Injected_Private_Static_Single_byref_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663480);
			TextNative.NativeMethodInfoPtr_DoComputeTextHeight_Injected_Private_Static_Single_byref_TextNativeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663481);
			TextNative.NativeMethodInfoPtr_DoGetCursorPosition_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_Int32_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663482);
			TextNative.NativeMethodInfoPtr_GetVertices_Injected_Private_Static_Void_byref_TextNativeSettings_IntPtr_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663483);
			TextNative.NativeMethodInfoPtr_DoGetOffset_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextNative>.NativeClassPtr, 100663484);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000025A7 File Offset: 0x000007A7
		public TextNative(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_GetCursorPosition_Public_Static_Vector2_TextNativeSettings_Rect_Int32_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextWidth_Public_Static_Single_TextNativeSettings_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextHeight_Public_Static_Single_TextNativeSettings_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_GetVertices_Public_Static_NativeArray_1_TextVertex_TextNativeSettings_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_GetOffset_Public_Static_Vector2_TextNativeSettings_Rect_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_ComputeTextScaling_Public_Static_Single_Matrix4x4_Single_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_DoComputeTextWidth_Private_Static_Single_TextNativeSettings_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_DoComputeTextHeight_Private_Static_Single_TextNativeSettings_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_DoGetCursorPosition_Private_Static_Vector2_TextNativeSettings_Rect_Int32_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_GetVertices_Private_Static_Void_TextNativeSettings_IntPtr_Int32_byref_Int32_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_DoGetOffset_Private_Static_Vector2_TextNativeSettings_Rect_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_DoComputeTextWidth_Injected_Private_Static_Single_byref_TextNativeSettings_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_DoComputeTextHeight_Injected_Private_Static_Single_byref_TextNativeSettings_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_DoGetCursorPosition_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_Int32_byref_Vector2_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_GetVertices_Injected_Private_Static_Void_byref_TextNativeSettings_IntPtr_Int32_byref_Int32_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_DoGetOffset_Injected_Private_Static_Void_byref_TextNativeSettings_byref_Rect_byref_Vector2_0;
	}
}
