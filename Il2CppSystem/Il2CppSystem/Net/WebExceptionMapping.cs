using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x020001A9 RID: 425
	public static class WebExceptionMapping : Object
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x0007D6A8 File Offset: 0x0007B8A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 592256, RefRangeEnd = 592259, XrefRangeStart = 592238, XrefRangeEnd = 592256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetWebStatusString(WebExceptionStatus status)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebExceptionMapping.NativeMethodInfoPtr_GetWebStatusString_Internal_Static_String_WebExceptionStatus_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0007D6F8 File Offset: 0x0007B8F8
		// Note: this type is marked as 'beforefieldinit'.
		static WebExceptionMapping()
		{
			Il2CppClassPointerStore<WebExceptionMapping>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebExceptionMapping");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebExceptionMapping>.NativeClassPtr);
			WebExceptionMapping.NativeFieldInfoPtr_s_Mapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebExceptionMapping>.NativeClassPtr, "s_Mapping");
			WebExceptionMapping.NativeMethodInfoPtr_GetWebStatusString_Internal_Static_String_WebExceptionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebExceptionMapping>.NativeClassPtr, 100666432);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0000257C File Offset: 0x0000077C
		public WebExceptionMapping(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x0007D750 File Offset: 0x0007B950
		// (set) Token: 0x0600185E RID: 6238 RVA: 0x0007D77B File Offset: 0x0007B97B
		public unsafe static Il2CppStringArray s_Mapping
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WebExceptionMapping.NativeFieldInfoPtr_s_Mapping, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WebExceptionMapping.NativeFieldInfoPtr_s_Mapping, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400143B RID: 5179
		private static readonly IntPtr NativeFieldInfoPtr_s_Mapping;

		// Token: 0x0400143C RID: 5180
		private static readonly IntPtr NativeMethodInfoPtr_GetWebStatusString_Internal_Static_String_WebExceptionStatus_0;
	}
}
