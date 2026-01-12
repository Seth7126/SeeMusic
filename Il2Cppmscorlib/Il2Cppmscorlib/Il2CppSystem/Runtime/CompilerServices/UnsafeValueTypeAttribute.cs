using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000583 RID: 1411
	[Serializable]
	public sealed class UnsafeValueTypeAttribute : Attribute
	{
		// Token: 0x0600437F RID: 17279 RVA: 0x0016C878 File Offset: 0x0016AA78
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnsafeValueTypeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnsafeValueTypeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnsafeValueTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x0016C8C3 File Offset: 0x0016AAC3
		// Note: this type is marked as 'beforefieldinit'.
		static UnsafeValueTypeAttribute()
		{
			Il2CppClassPointerStore<UnsafeValueTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "UnsafeValueTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnsafeValueTypeAttribute>.NativeClassPtr);
			UnsafeValueTypeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnsafeValueTypeAttribute>.NativeClassPtr, 100672254);
		}

		// Token: 0x06004381 RID: 17281 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public UnsafeValueTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003867 RID: 14439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
