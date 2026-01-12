using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x0200008A RID: 138
	public sealed class NativeDisableContainerSafetyRestrictionAttribute : Attribute
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x0000A3D4 File Offset: 0x000085D4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeDisableContainerSafetyRestrictionAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeDisableContainerSafetyRestrictionAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeDisableContainerSafetyRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000A41F File Offset: 0x0000861F
		// Note: this type is marked as 'beforefieldinit'.
		static NativeDisableContainerSafetyRestrictionAttribute()
		{
			Il2CppClassPointerStore<NativeDisableContainerSafetyRestrictionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeDisableContainerSafetyRestrictionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeDisableContainerSafetyRestrictionAttribute>.NativeClassPtr);
			NativeDisableContainerSafetyRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeDisableContainerSafetyRestrictionAttribute>.NativeClassPtr, 100663469);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeDisableContainerSafetyRestrictionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
