using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x02000020 RID: 32
	public sealed class JsonIgnoreAttribute : Attribute
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00005074 File Offset: 0x00003274
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonIgnoreAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonIgnoreAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonIgnoreAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000050BF File Offset: 0x000032BF
		// Note: this type is marked as 'beforefieldinit'.
		static JsonIgnoreAttribute()
		{
			Il2CppClassPointerStore<JsonIgnoreAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonIgnoreAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonIgnoreAttribute>.NativeClassPtr);
			JsonIgnoreAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonIgnoreAttribute>.NativeClassPtr, 100663365);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000020D4 File Offset: 0x000002D4
		public JsonIgnoreAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
