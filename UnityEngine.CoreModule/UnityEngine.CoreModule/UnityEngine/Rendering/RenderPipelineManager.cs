using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020008EC RID: 2284
	public static class RenderPipelineManager : Object
	{
		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x000980A4 File Offset: 0x000962A4
		// (set) Token: 0x06002F45 RID: 12101 RVA: 0x000980EC File Offset: 0x000962EC
		public unsafe static RenderPipeline currentPipeline
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843711, XrefRangeEnd = 843715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_get_currentPipeline_Public_Static_get_RenderPipeline_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipeline>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843729, RefRangeEnd = 843730, XrefRangeStart = 843715, XrefRangeEnd = 843729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_set_currentPipeline_Private_Static_set_Void_RenderPipeline_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x00098138 File Offset: 0x00096338
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843743, RefRangeEnd = 843745, XrefRangeStart = 843730, XrefRangeEnd = 843743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_beginCameraRendering(Action<ScriptableRenderContext, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_add_beginCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x00098184 File Offset: 0x00096384
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843758, RefRangeEnd = 843760, XrefRangeStart = 843745, XrefRangeEnd = 843758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_beginCameraRendering(Action<ScriptableRenderContext, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_remove_beginCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000981D0 File Offset: 0x000963D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843773, RefRangeEnd = 843774, XrefRangeStart = 843760, XrefRangeEnd = 843773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_endFrameRendering(Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_add_endFrameRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x0009821C File Offset: 0x0009641C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843787, RefRangeEnd = 843788, XrefRangeStart = 843774, XrefRangeEnd = 843787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_endFrameRendering(Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_remove_endFrameRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x00098268 File Offset: 0x00096468
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843801, RefRangeEnd = 843802, XrefRangeStart = 843788, XrefRangeEnd = 843801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_endCameraRendering(Action<ScriptableRenderContext, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_add_endCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000982B4 File Offset: 0x000964B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843815, RefRangeEnd = 843816, XrefRangeStart = 843802, XrefRangeEnd = 843815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_endCameraRendering(Action<ScriptableRenderContext, Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_remove_endCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x00098300 File Offset: 0x00096500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843816, XrefRangeEnd = 843826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginContextRendering(ScriptableRenderContext context, List<Camera> cameras)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_BeginContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x00098360 File Offset: 0x00096560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843826, XrefRangeEnd = 843830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_BeginCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000983C0 File Offset: 0x000965C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843830, XrefRangeEnd = 843840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndContextRendering(ScriptableRenderContext context, List<Camera> cameras)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_EndContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x00098420 File Offset: 0x00096620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843840, XrefRangeEnd = 843844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_EndCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x00098480 File Offset: 0x00096680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843844, XrefRangeEnd = 843848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnActiveRenderPipelineTypeChanged()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_OnActiveRenderPipelineTypeChanged_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000984B4 File Offset: 0x000966B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843848, XrefRangeEnd = 843857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void HandleRenderPipelineChange(RenderPipelineAsset pipelineAsset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pipelineAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_HandleRenderPipelineChange_Internal_Static_Void_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x00098500 File Offset: 0x00096700
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 843907, RefRangeEnd = 843911, XrefRangeStart = 843857, XrefRangeEnd = 843907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CleanupRenderPipeline()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_CleanupRenderPipeline_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x00098534 File Offset: 0x00096734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843911, XrefRangeEnd = 843915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCurrentPipelineAssetType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_GetCurrentPipelineAssetType_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x00098570 File Offset: 0x00096770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843915, XrefRangeEnd = 843967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr, List<Camera.RenderRequest> renderRequests)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pipe);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loopPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderRequests);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_DoRenderLoop_Internal_Private_Static_Void_RenderPipelineAsset_IntPtr_List_1_RenderRequest_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000985E8 File Offset: 0x000967E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844005, RefRangeEnd = 844007, XrefRangeStart = 843967, XrefRangeEnd = 844005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pipelineAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_PrepareRenderPipeline_Internal_Static_Void_RenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x00098634 File Offset: 0x00096834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844007, XrefRangeEnd = 844015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPipelineRequireCreation()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderPipelineManager.NativeMethodInfoPtr_IsPipelineRequireCreation_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x00098678 File Offset: 0x00096878
		// Note: this type is marked as 'beforefieldinit'.
		static RenderPipelineManager()
		{
			Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RenderPipelineManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr);
			RenderPipelineManager.NativeFieldInfoPtr_s_CurrentPipelineAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "s_CurrentPipelineAsset");
			RenderPipelineManager.NativeFieldInfoPtr_s_Cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "s_Cameras");
			RenderPipelineManager.NativeFieldInfoPtr_s_currentPipelineType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "s_currentPipelineType");
			RenderPipelineManager.NativeFieldInfoPtr_s_currentPipeline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "s_currentPipeline");
			RenderPipelineManager.NativeFieldInfoPtr_beginContextRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "beginContextRendering");
			RenderPipelineManager.NativeFieldInfoPtr_endContextRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "endContextRendering");
			RenderPipelineManager.NativeFieldInfoPtr_beginFrameRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "beginFrameRendering");
			RenderPipelineManager.NativeFieldInfoPtr_beginCameraRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "beginCameraRendering");
			RenderPipelineManager.NativeFieldInfoPtr_endFrameRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "endFrameRendering");
			RenderPipelineManager.NativeFieldInfoPtr_endCameraRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "endCameraRendering");
			RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineTypeChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "activeRenderPipelineTypeChanged");
			RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineCreated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "activeRenderPipelineCreated");
			RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineDisposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, "activeRenderPipelineDisposed");
			RenderPipelineManager.NativeMethodInfoPtr_get_currentPipeline_Public_Static_get_RenderPipeline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666741);
			RenderPipelineManager.NativeMethodInfoPtr_set_currentPipeline_Private_Static_set_Void_RenderPipeline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666742);
			RenderPipelineManager.NativeMethodInfoPtr_add_beginCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666743);
			RenderPipelineManager.NativeMethodInfoPtr_remove_beginCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666744);
			RenderPipelineManager.NativeMethodInfoPtr_add_endFrameRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666745);
			RenderPipelineManager.NativeMethodInfoPtr_remove_endFrameRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666746);
			RenderPipelineManager.NativeMethodInfoPtr_add_endCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666747);
			RenderPipelineManager.NativeMethodInfoPtr_remove_endCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666748);
			RenderPipelineManager.NativeMethodInfoPtr_BeginContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666749);
			RenderPipelineManager.NativeMethodInfoPtr_BeginCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666750);
			RenderPipelineManager.NativeMethodInfoPtr_EndContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666751);
			RenderPipelineManager.NativeMethodInfoPtr_EndCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666752);
			RenderPipelineManager.NativeMethodInfoPtr_OnActiveRenderPipelineTypeChanged_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666753);
			RenderPipelineManager.NativeMethodInfoPtr_HandleRenderPipelineChange_Internal_Static_Void_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666754);
			RenderPipelineManager.NativeMethodInfoPtr_CleanupRenderPipeline_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666755);
			RenderPipelineManager.NativeMethodInfoPtr_GetCurrentPipelineAssetType_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666756);
			RenderPipelineManager.NativeMethodInfoPtr_DoRenderLoop_Internal_Private_Static_Void_RenderPipelineAsset_IntPtr_List_1_RenderRequest_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666757);
			RenderPipelineManager.NativeMethodInfoPtr_PrepareRenderPipeline_Internal_Static_Void_RenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666758);
			RenderPipelineManager.NativeMethodInfoPtr_IsPipelineRequireCreation_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderPipelineManager>.NativeClassPtr, 100666759);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000039F2 File Offset: 0x00001BF2
		public RenderPipelineManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x00098928 File Offset: 0x00096B28
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x00098953 File Offset: 0x00096B53
		public unsafe static RenderPipelineAsset s_CurrentPipelineAsset
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_s_CurrentPipelineAsset, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderPipelineAsset>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_s_CurrentPipelineAsset, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x00098968 File Offset: 0x00096B68
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x00098993 File Offset: 0x00096B93
		public unsafe static List<Camera> s_Cameras
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_s_Cameras, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_s_Cameras, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x000989A8 File Offset: 0x00096BA8
		// (set) Token: 0x06002F5E RID: 12126 RVA: 0x000989C8 File Offset: 0x00096BC8
		public unsafe static string s_currentPipelineType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_s_currentPipelineType, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_s_currentPipelineType, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x000989E0 File Offset: 0x00096BE0
		// (set) Token: 0x06002F60 RID: 12128 RVA: 0x00098A0B File Offset: 0x00096C0B
		public unsafe static RenderPipeline s_currentPipeline
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_s_currentPipeline, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderPipeline>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_s_currentPipeline, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002F61 RID: 12129 RVA: 0x00098A20 File Offset: 0x00096C20
		// (set) Token: 0x06002F62 RID: 12130 RVA: 0x00098A4B File Offset: 0x00096C4B
		public unsafe static Action<ScriptableRenderContext, List<Camera>> beginContextRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_beginContextRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, List<Camera>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_beginContextRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x00098A60 File Offset: 0x00096C60
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x00098A8B File Offset: 0x00096C8B
		public unsafe static Action<ScriptableRenderContext, List<Camera>> endContextRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_endContextRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, List<Camera>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_endContextRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x00098AA0 File Offset: 0x00096CA0
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x00098ACB File Offset: 0x00096CCB
		public unsafe static Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>> beginFrameRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_beginFrameRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_beginFrameRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x00098AE0 File Offset: 0x00096CE0
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x00098B0B File Offset: 0x00096D0B
		public unsafe static Action<ScriptableRenderContext, Camera> beginCameraRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_beginCameraRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_beginCameraRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x00098B20 File Offset: 0x00096D20
		// (set) Token: 0x06002F6A RID: 12138 RVA: 0x00098B4B File Offset: 0x00096D4B
		public unsafe static Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>> endFrameRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_endFrameRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, Il2CppReferenceArray<Camera>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_endFrameRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x00098B60 File Offset: 0x00096D60
		// (set) Token: 0x06002F6C RID: 12140 RVA: 0x00098B8B File Offset: 0x00096D8B
		public unsafe static Action<ScriptableRenderContext, Camera> endCameraRendering
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_endCameraRendering, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ScriptableRenderContext, Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_endCameraRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x00098BA0 File Offset: 0x00096DA0
		// (set) Token: 0x06002F6E RID: 12142 RVA: 0x00098BCB File Offset: 0x00096DCB
		public unsafe static Action activeRenderPipelineTypeChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineTypeChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineTypeChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x00098BE0 File Offset: 0x00096DE0
		// (set) Token: 0x06002F70 RID: 12144 RVA: 0x00098C0B File Offset: 0x00096E0B
		public unsafe static Action activeRenderPipelineCreated
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineCreated, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineCreated, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x00098C20 File Offset: 0x00096E20
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x00098C4B File Offset: 0x00096E4B
		public unsafe static Action activeRenderPipelineDisposed
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineDisposed, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderPipelineManager.NativeFieldInfoPtr_activeRenderPipelineDisposed, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x00098C60 File Offset: 0x00096E60
		public static bool pipelineSwitchCompleted
		{
			get
			{
				return RenderPipelineManager.s_CurrentPipelineAsset == GraphicsSettings.currentRenderPipeline && !RenderPipelineManager.IsPipelineRequireCreation();
			}
		}

		// Token: 0x04001D9F RID: 7583
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentPipelineAsset;

		// Token: 0x04001DA0 RID: 7584
		private static readonly IntPtr NativeFieldInfoPtr_s_Cameras;

		// Token: 0x04001DA1 RID: 7585
		private static readonly IntPtr NativeFieldInfoPtr_s_currentPipelineType;

		// Token: 0x04001DA2 RID: 7586
		private static readonly IntPtr NativeFieldInfoPtr_s_currentPipeline;

		// Token: 0x04001DA3 RID: 7587
		private static readonly IntPtr NativeFieldInfoPtr_beginContextRendering;

		// Token: 0x04001DA4 RID: 7588
		private static readonly IntPtr NativeFieldInfoPtr_endContextRendering;

		// Token: 0x04001DA5 RID: 7589
		private static readonly IntPtr NativeFieldInfoPtr_beginFrameRendering;

		// Token: 0x04001DA6 RID: 7590
		private static readonly IntPtr NativeFieldInfoPtr_beginCameraRendering;

		// Token: 0x04001DA7 RID: 7591
		private static readonly IntPtr NativeFieldInfoPtr_endFrameRendering;

		// Token: 0x04001DA8 RID: 7592
		private static readonly IntPtr NativeFieldInfoPtr_endCameraRendering;

		// Token: 0x04001DA9 RID: 7593
		private static readonly IntPtr NativeFieldInfoPtr_activeRenderPipelineTypeChanged;

		// Token: 0x04001DAA RID: 7594
		private static readonly IntPtr NativeFieldInfoPtr_activeRenderPipelineCreated;

		// Token: 0x04001DAB RID: 7595
		private static readonly IntPtr NativeFieldInfoPtr_activeRenderPipelineDisposed;

		// Token: 0x04001DAC RID: 7596
		private static readonly IntPtr NativeMethodInfoPtr_get_currentPipeline_Public_Static_get_RenderPipeline_0;

		// Token: 0x04001DAD RID: 7597
		private static readonly IntPtr NativeMethodInfoPtr_set_currentPipeline_Private_Static_set_Void_RenderPipeline_0;

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeMethodInfoPtr_add_beginCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeMethodInfoPtr_remove_beginCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DB0 RID: 7600
		private static readonly IntPtr NativeMethodInfoPtr_add_endFrameRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04001DB1 RID: 7601
		private static readonly IntPtr NativeMethodInfoPtr_remove_endFrameRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04001DB2 RID: 7602
		private static readonly IntPtr NativeMethodInfoPtr_add_endCameraRendering_Public_Static_add_Void_Action_2_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DB3 RID: 7603
		private static readonly IntPtr NativeMethodInfoPtr_remove_endCameraRendering_Public_Static_rem_Void_Action_2_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DB4 RID: 7604
		private static readonly IntPtr NativeMethodInfoPtr_BeginContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0;

		// Token: 0x04001DB5 RID: 7605
		private static readonly IntPtr NativeMethodInfoPtr_BeginCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DB6 RID: 7606
		private static readonly IntPtr NativeMethodInfoPtr_EndContextRendering_Internal_Static_Void_ScriptableRenderContext_List_1_Camera_0;

		// Token: 0x04001DB7 RID: 7607
		private static readonly IntPtr NativeMethodInfoPtr_EndCameraRendering_Internal_Static_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04001DB8 RID: 7608
		private static readonly IntPtr NativeMethodInfoPtr_OnActiveRenderPipelineTypeChanged_Internal_Static_Void_0;

		// Token: 0x04001DB9 RID: 7609
		private static readonly IntPtr NativeMethodInfoPtr_HandleRenderPipelineChange_Internal_Static_Void_RenderPipelineAsset_0;

		// Token: 0x04001DBA RID: 7610
		private static readonly IntPtr NativeMethodInfoPtr_CleanupRenderPipeline_Internal_Static_Void_0;

		// Token: 0x04001DBB RID: 7611
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPipelineAssetType_Private_Static_String_0;

		// Token: 0x04001DBC RID: 7612
		private static readonly IntPtr NativeMethodInfoPtr_DoRenderLoop_Internal_Private_Static_Void_RenderPipelineAsset_IntPtr_List_1_RenderRequest_0;

		// Token: 0x04001DBD RID: 7613
		private static readonly IntPtr NativeMethodInfoPtr_PrepareRenderPipeline_Internal_Static_Void_RenderPipelineAsset_0;

		// Token: 0x04001DBE RID: 7614
		private static readonly IntPtr NativeMethodInfoPtr_IsPipelineRequireCreation_Private_Static_Boolean_0;
	}
}
