using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001BB RID: 443
	public class NetRes : Object
	{
		// Token: 0x06001962 RID: 6498 RVA: 0x00082960 File Offset: 0x00080B60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 593622, RefRangeEnd = 593623, XrefRangeStart = 593611, XrefRangeEnd = 593622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWebStatusString(string Res, WebExceptionStatus Status)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(Res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Status;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetRes.NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_String_WebExceptionStatus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x000829C8 File Offset: 0x00080BC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 593628, RefRangeEnd = 593629, XrefRangeStart = 593623, XrefRangeEnd = 593628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWebStatusString(WebExceptionStatus Status)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetRes.NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_WebExceptionStatus_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00082A18 File Offset: 0x00080C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 593648, RefRangeEnd = 593649, XrefRangeStart = 593629, XrefRangeEnd = 593648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWebStatusCodeString(FtpStatusCode statusCode, string statusDescription)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref statusCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(statusDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NetRes.NativeMethodInfoPtr_GetWebStatusCodeString_Public_Static_String_FtpStatusCode_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00082A80 File Offset: 0x00080C80
		// Note: this type is marked as 'beforefieldinit'.
		static NetRes()
		{
			Il2CppClassPointerStore<NetRes>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "NetRes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NetRes>.NativeClassPtr);
			NetRes.NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_String_WebExceptionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetRes>.NativeClassPtr, 100666568);
			NetRes.NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_WebExceptionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetRes>.NativeClassPtr, 100666569);
			NetRes.NativeMethodInfoPtr_GetWebStatusCodeString_Public_Static_String_FtpStatusCode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NetRes>.NativeClassPtr, 100666570);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x0000257C File Offset: 0x0000077C
		public NetRes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001509 RID: 5385
		private static readonly IntPtr NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_String_WebExceptionStatus_0;

		// Token: 0x0400150A RID: 5386
		private static readonly IntPtr NativeMethodInfoPtr_GetWebStatusString_Public_Static_String_WebExceptionStatus_0;

		// Token: 0x0400150B RID: 5387
		private static readonly IntPtr NativeMethodInfoPtr_GetWebStatusCodeString_Public_Static_String_FtpStatusCode_String_0;
	}
}
