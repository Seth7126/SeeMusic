using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Timeline
{
	// Token: 0x0200003E RID: 62
	public class FrameRateFieldAttribute : PropertyAttribute
	{
		// Token: 0x060003A1 RID: 929 RVA: 0x000143A8 File Offset: 0x000125A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FrameRateFieldAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FrameRateFieldAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameRateFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000143F3 File Offset: 0x000125F3
		// Note: this type is marked as 'beforefieldinit'.
		static FrameRateFieldAttribute()
		{
			Il2CppClassPointerStore<FrameRateFieldAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "FrameRateFieldAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FrameRateFieldAttribute>.NativeClassPtr);
			FrameRateFieldAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameRateFieldAttribute>.NativeClassPtr, 100663802);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001442C File Offset: 0x0001262C
		public FrameRateFieldAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
