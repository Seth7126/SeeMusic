using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E1 RID: 225
	public class JsonLinqContract : JsonContract
	{
		// Token: 0x06000A46 RID: 2630 RVA: 0x00037FE8 File Offset: 0x000361E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890691, RefRangeEnd = 890692, XrefRangeStart = 890690, XrefRangeEnd = 890691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonLinqContract(Type underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonLinqContract>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonLinqContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0003804A File Offset: 0x0003624A
		// Note: this type is marked as 'beforefieldinit'.
		static JsonLinqContract()
		{
			Il2CppClassPointerStore<JsonLinqContract>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonLinqContract");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonLinqContract>.NativeClassPtr);
			JsonLinqContract.NativeMethodInfoPtr__ctor_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonLinqContract>.NativeClassPtr, 100664566);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00034574 File Offset: 0x00032774
		public JsonLinqContract(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_0;
	}
}
