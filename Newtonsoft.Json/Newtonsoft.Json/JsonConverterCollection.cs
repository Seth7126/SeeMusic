using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.ObjectModel;

namespace Newtonsoft.Json
{
	// Token: 0x0200001C RID: 28
	public class JsonConverterCollection : Collection<JsonConverter>
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00004AA0 File Offset: 0x00002CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878529, XrefRangeEnd = 878532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonConverterCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonConverterCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonConverterCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004AEB File Offset: 0x00002CEB
		// Note: this type is marked as 'beforefieldinit'.
		static JsonConverterCollection()
		{
			Il2CppClassPointerStore<JsonConverterCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonConverterCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonConverterCollection>.NativeClassPtr);
			JsonConverterCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonConverterCollection>.NativeClassPtr, 100663355);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004B24 File Offset: 0x00002D24
		public JsonConverterCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
