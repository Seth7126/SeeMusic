using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200016B RID: 363
	public static class HttpStatusDescription : Object
	{
		// Token: 0x060014F8 RID: 5368 RVA: 0x0006CA7C File Offset: 0x0006AC7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 588444, RefRangeEnd = 588448, XrefRangeStart = 588443, XrefRangeEnd = 588444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Get(HttpStatusCode code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpStatusDescription.NativeMethodInfoPtr_Get_Internal_Static_String_HttpStatusCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x0006CACC File Offset: 0x0006ACCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588509, RefRangeEnd = 588510, XrefRangeStart = 588448, XrefRangeEnd = 588509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Get(int code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpStatusDescription.NativeMethodInfoPtr_Get_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x0006CB1C File Offset: 0x0006AD1C
		// Note: this type is marked as 'beforefieldinit'.
		static HttpStatusDescription()
		{
			Il2CppClassPointerStore<HttpStatusDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HttpStatusDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpStatusDescription>.NativeClassPtr);
			HttpStatusDescription.NativeMethodInfoPtr_Get_Internal_Static_String_HttpStatusCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpStatusDescription>.NativeClassPtr, 100666036);
			HttpStatusDescription.NativeMethodInfoPtr_Get_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpStatusDescription>.NativeClassPtr, 100666037);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x0000257C File Offset: 0x0000077C
		public HttpStatusDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001110 RID: 4368
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_String_HttpStatusCode_0;

		// Token: 0x04001111 RID: 4369
		private static readonly IntPtr NativeMethodInfoPtr_Get_Internal_Static_String_Int32_0;
	}
}
