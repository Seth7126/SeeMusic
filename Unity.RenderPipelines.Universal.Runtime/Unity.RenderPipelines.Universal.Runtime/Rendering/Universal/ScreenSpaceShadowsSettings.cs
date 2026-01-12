using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000133 RID: 307
	[Serializable]
	public class ScreenSpaceShadowsSettings : Object
	{
		// Token: 0x0600119F RID: 4511 RVA: 0x0004F8B4 File Offset: 0x0004DAB4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenSpaceShadowsSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceShadowsSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceShadowsSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0004F8FF File Offset: 0x0004DAFF
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenSpaceShadowsSettings()
		{
			Il2CppClassPointerStore<ScreenSpaceShadowsSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScreenSpaceShadowsSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceShadowsSettings>.NativeClassPtr);
			ScreenSpaceShadowsSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceShadowsSettings>.NativeClassPtr, 100664957);
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ScreenSpaceShadowsSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
