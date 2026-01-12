using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020004FF RID: 1279
	public class ColorUtility : Object
	{
		// Token: 0x0600189B RID: 6299 RVA: 0x00048318 File Offset: 0x00046518
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 773722, XrefRangeEnd = 773724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoTryParseHtmlColor(string htmlString, out Color32 color)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(htmlString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtility.NativeMethodInfoPtr_DoTryParseHtmlColor_Internal_Static_Boolean_String_byref_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00048384 File Offset: 0x00046584
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 773726, RefRangeEnd = 773731, XrefRangeStart = 773724, XrefRangeEnd = 773726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseHtmlString(string htmlString, out Color color)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(htmlString);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtility.NativeMethodInfoPtr_TryParseHtmlString_Public_Static_Boolean_String_byref_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000483F0 File Offset: 0x000465F0
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 773765, RefRangeEnd = 773782, XrefRangeStart = 773731, XrefRangeEnd = 773765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToHtmlStringRGB(Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtility.NativeMethodInfoPtr_ToHtmlStringRGB_Public_Static_String_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00048440 File Offset: 0x00046640
		[CallerCount(44)]
		[CachedScanResults(RefRangeStart = 773825, RefRangeEnd = 773869, XrefRangeStart = 773782, XrefRangeEnd = 773825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToHtmlStringRGBA(Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtility.NativeMethodInfoPtr_ToHtmlStringRGBA_Public_Static_String_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00048490 File Offset: 0x00046690
		// Note: this type is marked as 'beforefieldinit'.
		static ColorUtility()
		{
			Il2CppClassPointerStore<ColorUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "ColorUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorUtility>.NativeClassPtr);
			ColorUtility.NativeMethodInfoPtr_DoTryParseHtmlColor_Internal_Static_Boolean_String_byref_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtility>.NativeClassPtr, 100664878);
			ColorUtility.NativeMethodInfoPtr_TryParseHtmlString_Public_Static_Boolean_String_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtility>.NativeClassPtr, 100664879);
			ColorUtility.NativeMethodInfoPtr_ToHtmlStringRGB_Public_Static_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtility>.NativeClassPtr, 100664880);
			ColorUtility.NativeMethodInfoPtr_ToHtmlStringRGBA_Public_Static_String_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtility>.NativeClassPtr, 100664881);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ColorUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F2C RID: 3884
		private static readonly IntPtr NativeMethodInfoPtr_DoTryParseHtmlColor_Internal_Static_Boolean_String_byref_Color32_0;

		// Token: 0x04000F2D RID: 3885
		private static readonly IntPtr NativeMethodInfoPtr_TryParseHtmlString_Public_Static_Boolean_String_byref_Color_0;

		// Token: 0x04000F2E RID: 3886
		private static readonly IntPtr NativeMethodInfoPtr_ToHtmlStringRGB_Public_Static_String_Color_0;

		// Token: 0x04000F2F RID: 3887
		private static readonly IntPtr NativeMethodInfoPtr_ToHtmlStringRGBA_Public_Static_String_Color_0;
	}
}
