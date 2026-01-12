using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AC RID: 684
	public static class StyleValueKeywordExtension : Object
	{
		// Token: 0x060024F1 RID: 9457 RVA: 0x000AECAC File Offset: 0x000ACEAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 662181, RefRangeEnd = 662184, XrefRangeStart = 662173, XrefRangeEnd = 662181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToUssString(this StyleValueKeyword svk)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref svk;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueKeywordExtension.NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueKeyword_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000AECFA File Offset: 0x000ACEFA
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueKeywordExtension()
		{
			Il2CppClassPointerStore<StyleValueKeywordExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleValueKeywordExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueKeywordExtension>.NativeClassPtr);
			StyleValueKeywordExtension.NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueKeyword_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueKeywordExtension>.NativeClassPtr, 100667653);
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleValueKeywordExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A05 RID: 6661
		private static readonly IntPtr NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueKeyword_0;
	}
}
