using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000366 RID: 870
	public static class StyleSheetExtensions : Object
	{
		// Token: 0x06002F23 RID: 12067 RVA: 0x000DCD80 File Offset: 0x000DAF80
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 675847, RefRangeEnd = 675853, XrefRangeStart = 675838, XrefRangeEnd = 675847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadAsString(this StyleSheet sheet, StyleValueHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetExtensions.NativeMethodInfoPtr_ReadAsString_Public_Static_String_StyleSheet_StyleValueHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000DCDE8 File Offset: 0x000DAFE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675854, RefRangeEnd = 675856, XrefRangeStart = 675853, XrefRangeEnd = 675854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsVarFunction(this StyleValueHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetExtensions.NativeMethodInfoPtr_IsVarFunction_Public_Static_Boolean_StyleValueHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000DCE3C File Offset: 0x000DB03C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSheetExtensions()
		{
			Il2CppClassPointerStore<StyleSheetExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleSheetExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheetExtensions>.NativeClassPtr);
			StyleSheetExtensions.NativeMethodInfoPtr_ReadAsString_Public_Static_String_StyleSheet_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetExtensions>.NativeClassPtr, 100668602);
			StyleSheetExtensions.NativeMethodInfoPtr_IsVarFunction_Public_Static_Boolean_StyleValueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetExtensions>.NativeClassPtr, 100668603);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSheetExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002161 RID: 8545
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsString_Public_Static_String_StyleSheet_StyleValueHandle_0;

		// Token: 0x04002162 RID: 8546
		private static readonly IntPtr NativeMethodInfoPtr_IsVarFunction_Public_Static_Boolean_StyleValueHandle_0;
	}
}
