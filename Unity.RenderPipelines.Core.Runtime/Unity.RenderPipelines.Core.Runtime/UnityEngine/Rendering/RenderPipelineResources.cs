using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x0200010B RID: 267
	public class RenderPipelineResources : ScriptableObject
	{
		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0003CBD0 File Offset: 0x0003ADD0
		public unsafe virtual string packagePath
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderPipelineResources.NativeMethodInfoPtr_get_packagePath_Protected_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0003CC28 File Offset: 0x0003AE28
		public unsafe string packagePath_Internal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineResources.NativeMethodInfoPtr_get_packagePath_Internal_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0003CC74 File Offset: 0x0003AE74
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 54210, RefRangeEnd = 54229, XrefRangeStart = 54210, XrefRangeEnd = 54229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderPipelineResources()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineResources.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003CCC0 File Offset: 0x0003AEC0
		// Note: this type is marked as 'beforefieldinit'.
		static RenderPipelineResources()
		{
			Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "RenderPipelineResources");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr);
			RenderPipelineResources.NativeMethodInfoPtr_get_packagePath_Protected_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr, 100664593);
			RenderPipelineResources.NativeMethodInfoPtr_get_packagePath_Internal_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr, 100664594);
			RenderPipelineResources.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineResources>.NativeClassPtr, 100664595);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0000C200 File Offset: 0x0000A400
		public RenderPipelineResources(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_get_packagePath_Protected_Virtual_New_get_String_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_get_packagePath_Internal_Internal_get_String_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
