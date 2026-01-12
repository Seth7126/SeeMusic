using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x020008EB RID: 2283
	public class RenderPipelineGlobalSettings : ScriptableObject
	{
		// Token: 0x06002F41 RID: 12097 RVA: 0x00098020 File Offset: 0x00096220
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderPipelineGlobalSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderPipelineGlobalSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineGlobalSettings.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x0009806B File Offset: 0x0009626B
		// Note: this type is marked as 'beforefieldinit'.
		static RenderPipelineGlobalSettings()
		{
			Il2CppClassPointerStore<RenderPipelineGlobalSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RenderPipelineGlobalSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderPipelineGlobalSettings>.NativeClassPtr);
			RenderPipelineGlobalSettings.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineGlobalSettings>.NativeClassPtr, 100666740);
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x00084014 File Offset: 0x00082214
		public RenderPipelineGlobalSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001D9E RID: 7582
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
