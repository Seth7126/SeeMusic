using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D3 RID: 1235
	public sealed class OnDeserializingAttribute : Attribute
	{
		// Token: 0x06003BDF RID: 15327 RVA: 0x00149CC4 File Offset: 0x00147EC4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnDeserializingAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnDeserializingAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnDeserializingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x00149D0F File Offset: 0x00147F0F
		// Note: this type is marked as 'beforefieldinit'.
		static OnDeserializingAttribute()
		{
			Il2CppClassPointerStore<OnDeserializingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "OnDeserializingAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnDeserializingAttribute>.NativeClassPtr);
			OnDeserializingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnDeserializingAttribute>.NativeClassPtr, 100671550);
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OnDeserializingAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040032A8 RID: 12968
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
