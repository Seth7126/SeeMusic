using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000089 RID: 137
	public sealed class NativeDisableUnsafePtrRestrictionAttribute : Attribute
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x0000A350 File Offset: 0x00008550
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeDisableUnsafePtrRestrictionAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeDisableUnsafePtrRestrictionAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeDisableUnsafePtrRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000A39B File Offset: 0x0000859B
		// Note: this type is marked as 'beforefieldinit'.
		static NativeDisableUnsafePtrRestrictionAttribute()
		{
			Il2CppClassPointerStore<NativeDisableUnsafePtrRestrictionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeDisableUnsafePtrRestrictionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeDisableUnsafePtrRestrictionAttribute>.NativeClassPtr);
			NativeDisableUnsafePtrRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeDisableUnsafePtrRestrictionAttribute>.NativeClassPtr, 100663468);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeDisableUnsafePtrRestrictionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
