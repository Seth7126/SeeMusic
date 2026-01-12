using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F3 RID: 243
	public static class GoogleBillingStrings : Object
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x000294E8 File Offset: 0x000276E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1070484, RefRangeEnd = 1070487, XrefRangeStart = 1070479, XrefRangeEnd = 1070484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string getWarningMessageMoreThanOneSkuFound(string sku)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleBillingStrings.NativeMethodInfoPtr_getWarningMessageMoreThanOneSkuFound_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002953B File Offset: 0x0002773B
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleBillingStrings()
		{
			Il2CppClassPointerStore<GoogleBillingStrings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "GoogleBillingStrings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleBillingStrings>.NativeClassPtr);
			GoogleBillingStrings.NativeMethodInfoPtr_getWarningMessageMoreThanOneSkuFound_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleBillingStrings>.NativeClassPtr, 100664158);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleBillingStrings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005A9 RID: 1449
		private static readonly IntPtr NativeMethodInfoPtr_getWarningMessageMoreThanOneSkuFound_Internal_Static_String_String_0;
	}
}
