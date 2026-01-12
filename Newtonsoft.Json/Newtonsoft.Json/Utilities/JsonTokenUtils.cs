using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000085 RID: 133
	public static class JsonTokenUtils : Object
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x00025488 File Offset: 0x00023688
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 885842, RefRangeEnd = 885846, XrefRangeStart = 885842, XrefRangeEnd = 885842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEndToken(JsonToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTokenUtils.NativeMethodInfoPtr_IsEndToken_Internal_Static_Boolean_JsonToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000254DC File Offset: 0x000236DC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 885846, RefRangeEnd = 885851, XrefRangeStart = 885846, XrefRangeEnd = 885846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsStartToken(JsonToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTokenUtils.NativeMethodInfoPtr_IsStartToken_Internal_Static_Boolean_JsonToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00025530 File Offset: 0x00023730
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 885851, RefRangeEnd = 885855, XrefRangeStart = 885851, XrefRangeEnd = 885851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimitiveToken(JsonToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTokenUtils.NativeMethodInfoPtr_IsPrimitiveToken_Internal_Static_Boolean_JsonToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00025584 File Offset: 0x00023784
		// Note: this type is marked as 'beforefieldinit'.
		static JsonTokenUtils()
		{
			Il2CppClassPointerStore<JsonTokenUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "JsonTokenUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTokenUtils>.NativeClassPtr);
			JsonTokenUtils.NativeMethodInfoPtr_IsEndToken_Internal_Static_Boolean_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTokenUtils>.NativeClassPtr, 100664132);
			JsonTokenUtils.NativeMethodInfoPtr_IsStartToken_Internal_Static_Boolean_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTokenUtils>.NativeClassPtr, 100664133);
			JsonTokenUtils.NativeMethodInfoPtr_IsPrimitiveToken_Internal_Static_Boolean_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTokenUtils>.NativeClassPtr, 100664134);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonTokenUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_IsEndToken_Internal_Static_Boolean_JsonToken_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_IsStartToken_Internal_Static_Boolean_JsonToken_0;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimitiveToken_Internal_Static_Boolean_JsonToken_0;
	}
}
