using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x0200053A RID: 1338
	public sealed class OptionalAttribute : Attribute
	{
		// Token: 0x0600419E RID: 16798 RVA: 0x00164078 File Offset: 0x00162278
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionalAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionalAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionalAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x001640C3 File Offset: 0x001622C3
		// Note: this type is marked as 'beforefieldinit'.
		static OptionalAttribute()
		{
			Il2CppClassPointerStore<OptionalAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "OptionalAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionalAttribute>.NativeClassPtr);
			OptionalAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionalAttribute>.NativeClassPtr, 100672042);
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OptionalAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003732 RID: 14130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
