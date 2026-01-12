using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000E1 RID: 225
	[Serializable]
	public class FlagsAttribute : Attribute
	{
		// Token: 0x06000BE3 RID: 3043 RVA: 0x00046C30 File Offset: 0x00044E30
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FlagsAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FlagsAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00046C7B File Offset: 0x00044E7B
		// Note: this type is marked as 'beforefieldinit'.
		static FlagsAttribute()
		{
			Il2CppClassPointerStore<FlagsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "FlagsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FlagsAttribute>.NativeClassPtr);
			FlagsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FlagsAttribute>.NativeClassPtr, 100665080);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public FlagsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
