using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000553 RID: 1363
	public sealed class HideInInspector : Attribute
	{
		// Token: 0x06001C6C RID: 7276 RVA: 0x00059B30 File Offset: 0x00057D30
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HideInInspector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HideInInspector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HideInInspector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00059B7B File Offset: 0x00057D7B
		// Note: this type is marked as 'beforefieldinit'.
		static HideInInspector()
		{
			Il2CppClassPointerStore<HideInInspector>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "HideInInspector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HideInInspector>.NativeClassPtr);
			HideInInspector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HideInInspector>.NativeClassPtr, 100665333);
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000020D4 File Offset: 0x000002D4
		public HideInInspector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011CF RID: 4559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
