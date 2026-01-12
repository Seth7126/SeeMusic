using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D1 RID: 1233
	public sealed class OnSerializingAttribute : Attribute
	{
		// Token: 0x06003BD9 RID: 15321 RVA: 0x00149BBC File Offset: 0x00147DBC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnSerializingAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnSerializingAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnSerializingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BDA RID: 15322 RVA: 0x00149C07 File Offset: 0x00147E07
		// Note: this type is marked as 'beforefieldinit'.
		static OnSerializingAttribute()
		{
			Il2CppClassPointerStore<OnSerializingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "OnSerializingAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnSerializingAttribute>.NativeClassPtr);
			OnSerializingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnSerializingAttribute>.NativeClassPtr, 100671548);
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OnSerializingAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040032A6 RID: 12966
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
