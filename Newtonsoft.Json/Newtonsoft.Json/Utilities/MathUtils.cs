using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000094 RID: 148
	public static class MathUtils : Object
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x00026D2C File Offset: 0x00024F2C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 885955, RefRangeEnd = 885960, XrefRangeStart = 885955, XrefRangeEnd = 885955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IntLength(ulong i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathUtils.NativeMethodInfoPtr_IntLength_Public_Static_Int32_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00026D80 File Offset: 0x00024F80
		[CallerCount(0)]
		public unsafe static char IntToHex(int n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathUtils.NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00026DD4 File Offset: 0x00024FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 885961, RefRangeEnd = 885962, XrefRangeStart = 885960, XrefRangeEnd = 885961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ApproxEquals(double d1, double d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MathUtils.NativeMethodInfoPtr_ApproxEquals_Public_Static_Boolean_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00026E3C File Offset: 0x0002503C
		// Note: this type is marked as 'beforefieldinit'.
		static MathUtils()
		{
			Il2CppClassPointerStore<MathUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "MathUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MathUtils>.NativeClassPtr);
			MathUtils.NativeMethodInfoPtr_IntLength_Public_Static_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathUtils>.NativeClassPtr, 100664162);
			MathUtils.NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathUtils>.NativeClassPtr, 100664163);
			MathUtils.NativeMethodInfoPtr_ApproxEquals_Public_Static_Boolean_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MathUtils>.NativeClassPtr, 100664164);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00002B3B File Offset: 0x00000D3B
		public MathUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400058E RID: 1422
		private static readonly IntPtr NativeMethodInfoPtr_IntLength_Public_Static_Int32_UInt64_0;

		// Token: 0x0400058F RID: 1423
		private static readonly IntPtr NativeMethodInfoPtr_IntToHex_Public_Static_Char_Int32_0;

		// Token: 0x04000590 RID: 1424
		private static readonly IntPtr NativeMethodInfoPtr_ApproxEquals_Public_Static_Boolean_Double_Double_0;
	}
}
