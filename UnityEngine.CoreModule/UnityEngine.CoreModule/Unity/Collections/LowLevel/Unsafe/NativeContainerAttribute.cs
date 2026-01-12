using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000080 RID: 128
	public sealed class NativeContainerAttribute : Attribute
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0000A024 File Offset: 0x00008224
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeContainerAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeContainerAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeContainerAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000A06F File Offset: 0x0000826F
		// Note: this type is marked as 'beforefieldinit'.
		static NativeContainerAttribute()
		{
			Il2CppClassPointerStore<NativeContainerAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeContainerAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeContainerAttribute>.NativeClassPtr);
			NativeContainerAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeContainerAttribute>.NativeClassPtr, 100663463);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeContainerAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
