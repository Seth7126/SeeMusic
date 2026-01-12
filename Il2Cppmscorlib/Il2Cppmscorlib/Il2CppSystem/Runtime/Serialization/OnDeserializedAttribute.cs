using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D4 RID: 1236
	public sealed class OnDeserializedAttribute : Attribute
	{
		// Token: 0x06003BE2 RID: 15330 RVA: 0x00149D48 File Offset: 0x00147F48
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnDeserializedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnDeserializedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnDeserializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BE3 RID: 15331 RVA: 0x00149D93 File Offset: 0x00147F93
		// Note: this type is marked as 'beforefieldinit'.
		static OnDeserializedAttribute()
		{
			Il2CppClassPointerStore<OnDeserializedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "OnDeserializedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnDeserializedAttribute>.NativeClassPtr);
			OnDeserializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnDeserializedAttribute>.NativeClassPtr, 100671551);
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OnDeserializedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040032A9 RID: 12969
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
