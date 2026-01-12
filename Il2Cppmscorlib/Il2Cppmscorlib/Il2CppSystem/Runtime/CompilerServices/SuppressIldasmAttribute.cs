using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000580 RID: 1408
	public sealed class SuppressIldasmAttribute : Attribute
	{
		// Token: 0x06004371 RID: 17265 RVA: 0x0016C570 File Offset: 0x0016A770
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SuppressIldasmAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SuppressIldasmAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SuppressIldasmAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004372 RID: 17266 RVA: 0x0016C5BB File Offset: 0x0016A7BB
		// Note: this type is marked as 'beforefieldinit'.
		static SuppressIldasmAttribute()
		{
			Il2CppClassPointerStore<SuppressIldasmAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "SuppressIldasmAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SuppressIldasmAttribute>.NativeClassPtr);
			SuppressIldasmAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SuppressIldasmAttribute>.NativeClassPtr, 100672250);
		}

		// Token: 0x06004373 RID: 17267 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public SuppressIldasmAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003861 RID: 14433
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
