using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000003 RID: 3
	public class MinimumBinaryHeap : Object
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002694 File Offset: 0x00000894
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MinimumBinaryHeap()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MinimumBinaryHeap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MinimumBinaryHeap.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026DF File Offset: 0x000008DF
		// Note: this type is marked as 'beforefieldinit'.
		static MinimumBinaryHeap()
		{
			Il2CppClassPointerStore<MinimumBinaryHeap>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "MinimumBinaryHeap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MinimumBinaryHeap>.NativeClassPtr);
			MinimumBinaryHeap.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MinimumBinaryHeap>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002408 File Offset: 0x00000608
		public MinimumBinaryHeap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
