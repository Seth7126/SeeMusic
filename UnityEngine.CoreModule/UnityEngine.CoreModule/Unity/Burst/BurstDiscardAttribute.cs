using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Burst
{
	// Token: 0x020000B7 RID: 183
	public class BurstDiscardAttribute : Attribute
	{
		// Token: 0x06000331 RID: 817 RVA: 0x0000C2EC File Offset: 0x0000A4EC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BurstDiscardAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BurstDiscardAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstDiscardAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000C337 File Offset: 0x0000A537
		// Note: this type is marked as 'beforefieldinit'.
		static BurstDiscardAttribute()
		{
			Il2CppClassPointerStore<BurstDiscardAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Burst", "BurstDiscardAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstDiscardAttribute>.NativeClassPtr);
			BurstDiscardAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstDiscardAttribute>.NativeClassPtr, 100663501);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000020D4 File Offset: 0x000002D4
		public BurstDiscardAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
