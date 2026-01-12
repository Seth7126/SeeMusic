using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.References
{
	// Token: 0x0200003A RID: 58
	public static class JsonReferenceExtensions : Object
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072696, XrefRangeEnd = 1072716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object FindParentDocument(this IJsonReference obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReferenceExtensions.NativeMethodInfoPtr_FindParentDocument_Public_Static_Object_IJsonReference_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000DA46 File Offset: 0x0000BC46
		// Note: this type is marked as 'beforefieldinit'.
		static JsonReferenceExtensions()
		{
			Il2CppClassPointerStore<JsonReferenceExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.References", "JsonReferenceExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReferenceExtensions>.NativeClassPtr);
			JsonReferenceExtensions.NativeMethodInfoPtr_FindParentDocument_Public_Static_Object_IJsonReference_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReferenceExtensions>.NativeClassPtr, 100663567);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002344 File Offset: 0x00000544
		public JsonReferenceExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_FindParentDocument_Public_Static_Object_IJsonReference_0;
	}
}
