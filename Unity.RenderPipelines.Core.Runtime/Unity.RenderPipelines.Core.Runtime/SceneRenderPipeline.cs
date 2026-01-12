using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000004 RID: 4
public class SceneRenderPipeline : MonoBehaviour
{
	// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921311, XrefRangeEnd = 921367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneRenderPipeline.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000021A8 File Offset: 0x000003A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnValidate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneRenderPipeline.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000021EC File Offset: 0x000003EC
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SceneRenderPipeline()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002238 File Offset: 0x00000438
	// Note: this type is marked as 'beforefieldinit'.
	static SceneRenderPipeline()
	{
		Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "", "SceneRenderPipeline");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr);
		SceneRenderPipeline.NativeFieldInfoPtr_renderPipelineAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr, "renderPipelineAsset");
		SceneRenderPipeline.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr, 100663299);
		SceneRenderPipeline.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr, 100663300);
		SceneRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneRenderPipeline>.NativeClassPtr, 100663301);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000022B8 File Offset: 0x000004B8
	public SceneRenderPipeline(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600000C RID: 12 RVA: 0x000022C4 File Offset: 0x000004C4
	// (set) Token: 0x0600000D RID: 13 RVA: 0x000022F8 File Offset: 0x000004F8
	public unsafe RenderPipelineAsset renderPipelineAsset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneRenderPipeline.NativeFieldInfoPtr_renderPipelineAsset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderPipelineAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneRenderPipeline.NativeFieldInfoPtr_renderPipelineAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeFieldInfoPtr_renderPipelineAsset;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
