using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200016C RID: 364
	public static class HttpValidationHelpers : Object
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x0006CB74 File Offset: 0x0006AD74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588522, RefRangeEnd = 588523, XrefRangeStart = 588510, XrefRangeEnd = 588522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CheckBadHeaderValueChars(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpValidationHelpers.NativeMethodInfoPtr_CheckBadHeaderValueChars_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x0006CBC8 File Offset: 0x0006ADC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 588527, RefRangeEnd = 588528, XrefRangeStart = 588523, XrefRangeEnd = 588527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInvalidMethodOrHeaderString(string stringValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HttpValidationHelpers.NativeMethodInfoPtr_IsInvalidMethodOrHeaderString_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x0006CC20 File Offset: 0x0006AE20
		// Note: this type is marked as 'beforefieldinit'.
		static HttpValidationHelpers()
		{
			Il2CppClassPointerStore<HttpValidationHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HttpValidationHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HttpValidationHelpers>.NativeClassPtr);
			HttpValidationHelpers.NativeFieldInfoPtr_s_httpTrimCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HttpValidationHelpers>.NativeClassPtr, "s_httpTrimCharacters");
			HttpValidationHelpers.NativeMethodInfoPtr_CheckBadHeaderValueChars_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpValidationHelpers>.NativeClassPtr, 100666038);
			HttpValidationHelpers.NativeMethodInfoPtr_IsInvalidMethodOrHeaderString_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HttpValidationHelpers>.NativeClassPtr, 100666039);
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0000257C File Offset: 0x0000077C
		public HttpValidationHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0006CC8C File Offset: 0x0006AE8C
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x0006CCB7 File Offset: 0x0006AEB7
		public unsafe static Il2CppStructArray<char> s_httpTrimCharacters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HttpValidationHelpers.NativeFieldInfoPtr_s_httpTrimCharacters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HttpValidationHelpers.NativeFieldInfoPtr_s_httpTrimCharacters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001112 RID: 4370
		private static readonly IntPtr NativeFieldInfoPtr_s_httpTrimCharacters;

		// Token: 0x04001113 RID: 4371
		private static readonly IntPtr NativeMethodInfoPtr_CheckBadHeaderValueChars_Public_Static_String_String_0;

		// Token: 0x04001114 RID: 4372
		private static readonly IntPtr NativeMethodInfoPtr_IsInvalidMethodOrHeaderString_Public_Static_Boolean_String_0;
	}
}
