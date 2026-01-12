using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Burst
{
	// Token: 0x02000004 RID: 4
	public class BurstCompileAttribute : Attribute
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BurstCompileAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BurstCompileAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompileAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021AF File Offset: 0x000003AF
		// Note: this type is marked as 'beforefieldinit'.
		static BurstCompileAttribute()
		{
			Il2CppClassPointerStore<BurstCompileAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Burst.dll", "Unity.Burst", "BurstCompileAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BurstCompileAttribute>.NativeClassPtr);
			BurstCompileAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompileAttribute>.NativeClassPtr, 100663299);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020D4 File Offset: 0x000002D4
		public BurstCompileAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
