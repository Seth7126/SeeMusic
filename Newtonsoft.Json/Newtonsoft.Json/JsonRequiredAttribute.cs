using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json
{
	// Token: 0x02000029 RID: 41
	public sealed class JsonRequiredAttribute : Attribute
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00008D90 File Offset: 0x00006F90
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonRequiredAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonRequiredAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonRequiredAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00008DDB File Offset: 0x00006FDB
		// Note: this type is marked as 'beforefieldinit'.
		static JsonRequiredAttribute()
		{
			Il2CppClassPointerStore<JsonRequiredAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonRequiredAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonRequiredAttribute>.NativeClassPtr);
			JsonRequiredAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonRequiredAttribute>.NativeClassPtr, 100663462);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000020D4 File Offset: 0x000002D4
		public JsonRequiredAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
