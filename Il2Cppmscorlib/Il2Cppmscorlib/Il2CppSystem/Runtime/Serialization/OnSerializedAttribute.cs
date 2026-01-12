using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D2 RID: 1234
	public sealed class OnSerializedAttribute : Attribute
	{
		// Token: 0x06003BDC RID: 15324 RVA: 0x00149C40 File Offset: 0x00147E40
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnSerializedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnSerializedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnSerializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x00149C8B File Offset: 0x00147E8B
		// Note: this type is marked as 'beforefieldinit'.
		static OnSerializedAttribute()
		{
			Il2CppClassPointerStore<OnSerializedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "OnSerializedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnSerializedAttribute>.NativeClassPtr);
			OnSerializedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnSerializedAttribute>.NativeClassPtr, 100671549);
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OnSerializedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040032A7 RID: 12967
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
