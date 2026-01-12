using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x0200006C RID: 108
	public sealed class NativeDisableParallelForRestrictionAttribute : Attribute
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00007134 File Offset: 0x00005334
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeDisableParallelForRestrictionAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeDisableParallelForRestrictionAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeDisableParallelForRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000717F File Offset: 0x0000537F
		// Note: this type is marked as 'beforefieldinit'.
		static NativeDisableParallelForRestrictionAttribute()
		{
			Il2CppClassPointerStore<NativeDisableParallelForRestrictionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeDisableParallelForRestrictionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeDisableParallelForRestrictionAttribute>.NativeClassPtr);
			NativeDisableParallelForRestrictionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeDisableParallelForRestrictionAttribute>.NativeClassPtr, 100663392);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeDisableParallelForRestrictionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
