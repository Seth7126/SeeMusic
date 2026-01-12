using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200058E RID: 1422
	public class ReflectionBlockedAttribute : Attribute
	{
		// Token: 0x060043E0 RID: 17376 RVA: 0x0016E320 File Offset: 0x0016C520
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionBlockedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionBlockedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionBlockedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x0016E36B File Offset: 0x0016C56B
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionBlockedAttribute()
		{
			Il2CppClassPointerStore<ReflectionBlockedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ReflectionBlockedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionBlockedAttribute>.NativeClassPtr);
			ReflectionBlockedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionBlockedAttribute>.NativeClassPtr, 100672295);
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ReflectionBlockedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400389C RID: 14492
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
