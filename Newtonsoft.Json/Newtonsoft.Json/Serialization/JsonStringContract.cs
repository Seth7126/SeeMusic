using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000EF RID: 239
	public class JsonStringContract : JsonPrimitiveContract
	{
		// Token: 0x06000BDD RID: 3037 RVA: 0x000425F0 File Offset: 0x000407F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 893892, RefRangeEnd = 893893, XrefRangeStart = 893888, XrefRangeEnd = 893892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonStringContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonStringContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonStringContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00042652 File Offset: 0x00040852
		// Note: this type is marked as 'beforefieldinit'.
		static JsonStringContract()
		{
			Il2CppClassPointerStore<JsonStringContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonStringContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonStringContract>.NativeClassPtr);
			JsonStringContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonStringContract>.NativeClassPtr, 100664803);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0004268B File Offset: 0x0004088B
		public JsonStringContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
