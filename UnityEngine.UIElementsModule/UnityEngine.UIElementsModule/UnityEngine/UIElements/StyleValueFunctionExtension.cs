using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A9 RID: 681
	public static class StyleValueFunctionExtension : Object
	{
		// Token: 0x060024E9 RID: 9449 RVA: 0x000AEAA0 File Offset: 0x000ACCA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 662169, XrefRangeEnd = 662173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToUssString(this StyleValueFunction svf)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref svf;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueFunctionExtension.NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueFunction_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x000AEAEE File Offset: 0x000ACCEE
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueFunctionExtension()
		{
			Il2CppClassPointerStore<StyleValueFunctionExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleValueFunctionExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueFunctionExtension>.NativeClassPtr);
			StyleValueFunctionExtension.NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueFunctionExtension>.NativeClassPtr, 100667650);
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleValueFunctionExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x000AEB28 File Offset: 0x000ACD28
		public static StyleValueFunction FromUssString(string ussValue)
		{
			ussValue = ussValue.ToLower();
			string text = ussValue;
			string text2 = text;
			StyleValueFunction styleValueFunction;
			if (!(text2 == "var"))
			{
				if (!(text2 == "env"))
				{
					if (!(text2 == "linear-gradient"))
					{
						throw new ArgumentOutOfRangeException("ussValue", ussValue, "Unknown function name");
					}
					styleValueFunction = StyleValueFunction.LinearGradient;
				}
				else
				{
					styleValueFunction = StyleValueFunction.Env;
				}
			}
			else
			{
				styleValueFunction = StyleValueFunction.Var;
			}
			return styleValueFunction;
		}

		// Token: 0x040019F6 RID: 6646
		private static readonly IntPtr NativeMethodInfoPtr_ToUssString_Public_Static_String_StyleValueFunction_0;
	}
}
