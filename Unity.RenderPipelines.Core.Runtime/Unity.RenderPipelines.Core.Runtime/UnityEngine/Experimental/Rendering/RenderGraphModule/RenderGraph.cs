using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000047 RID: 71
	public class RenderGraph : Object
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0001127C File Offset: 0x0000F47C
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x000112C8 File Offset: 0x0000F4C8
		public unsafe string name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_set_name_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00011324 File Offset: 0x0000F524
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00011368 File Offset: 0x0000F568
		public unsafe static bool requireDebugData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924474, XrefRangeEnd = 924478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_get_requireDebugData_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924478, XrefRangeEnd = 924482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_set_requireDebugData_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003BC RID: 956 RVA: 0x000113B0 File Offset: 0x0000F5B0
		public unsafe RenderGraphDefaultResources defaultResources
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_get_defaultResources_Public_get_RenderGraphDefaultResources_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderGraphDefaultResources>(intPtr3) : null;
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00011408 File Offset: 0x0000F608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924482, XrefRangeEnd = 924584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraph(string name = "RenderGraph")
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001146C File Offset: 0x0000F66C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924584, XrefRangeEnd = 924595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000114B0 File Offset: 0x0000F6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924595, XrefRangeEnd = 924597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDebug(DebugUI.Panel panel = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_RegisterDebug_Public_Void_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001150C File Offset: 0x0000F70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924597, XrefRangeEnd = 924603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnRegisterDebug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_UnRegisterDebug_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00011550 File Offset: 0x0000F750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924603, XrefRangeEnd = 924607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<RenderGraph> GetRegisteredRenderGraphs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetRegisteredRenderGraphs_Public_Static_List_1_RenderGraph_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<RenderGraph>>(intPtr3) : null;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00011598 File Offset: 0x0000F798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924607, XrefRangeEnd = 924610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphDebugData GetDebugData(string executionName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(executionName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetDebugData_Internal_RenderGraphDebugData_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderGraphDebugData>(intPtr3) : null;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00011608 File Offset: 0x0000F808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924610, XrefRangeEnd = 924617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_EndFrame_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001164C File Offset: 0x0000F84C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 924618, RefRangeEnd = 924628, XrefRangeStart = 924617, XrefRangeEnd = 924618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ImportTexture(RTHandle rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ImportTexture_Public_TextureHandle_RTHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000116B4 File Offset: 0x0000F8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924628, XrefRangeEnd = 924629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ImportBackbuffer(RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ImportBackbuffer_Public_TextureHandle_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00011718 File Offset: 0x0000F918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924629, XrefRangeEnd = 924630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateTexture([In] ref TextureDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_byref_TextureDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00011780 File Offset: 0x0000F980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924630, XrefRangeEnd = 924631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateSharedTexture([In] ref TextureDesc desc, bool explicitRelease = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref explicitRelease;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateSharedTexture_Public_TextureHandle_byref_TextureDesc_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000117FC File Offset: 0x0000F9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924631, XrefRangeEnd = 924632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseSharedTexture(TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ReleaseSharedTexture_Public_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00011850 File Offset: 0x0000FA50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924632, XrefRangeEnd = 924634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateTexture(TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000118B4 File Offset: 0x0000FAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924634, XrefRangeEnd = 924639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTextureIfInvalid([In] ref TextureDesc desc, ref TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &texture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateTextureIfInvalid_Public_Void_byref_TextureDesc_byref_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00011924 File Offset: 0x0000FB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924639, XrefRangeEnd = 924640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc GetTextureDesc(TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetTextureDesc_Public_TextureDesc_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TextureDesc(intPtr);
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00011984 File Offset: 0x0000FB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924640, XrefRangeEnd = 924642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListHandle CreateRendererList([In] ref RendererListDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateRendererList_Public_RendererListHandle_byref_RendererListDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000119EC File Offset: 0x0000FBEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924642, XrefRangeEnd = 924644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle ImportComputeBuffer(ComputeBuffer computeBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ImportComputeBuffer_Public_ComputeBufferHandle_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00011A54 File Offset: 0x0000FC54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924644, XrefRangeEnd = 924646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle CreateComputeBuffer([In] ref ComputeBufferDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00011ABC File Offset: 0x0000FCBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924646, XrefRangeEnd = 924648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle CreateComputeBuffer([In] ref ComputeBufferHandle computeBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &computeBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00011B20 File Offset: 0x0000FD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924648, XrefRangeEnd = 924649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferDesc GetComputeBufferDesc([In] ref ComputeBufferHandle computeBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &computeBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetComputeBufferDesc_Public_ComputeBufferDesc_byref_ComputeBufferHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ComputeBufferDesc(intPtr);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00011B80 File Offset: 0x0000FD80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 924655, RefRangeEnd = 924657, XrefRangeStart = 924649, XrefRangeEnd = 924655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphBuilder AddRenderPass<PassData>(string passName, out PassData passData, ProfilingSampler sampler) where PassData : class, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(passName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(PassData).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref passData;
			}
			ptr2 = intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampler);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RenderGraph.MethodInfoStoreGeneric_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_ProfilingSampler_0<PassData>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(PassData).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				passData = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<PassData>(intPtr5, false, false));
			}
			return new RenderGraphBuilder(intPtr3);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00011C60 File Offset: 0x0000FE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924657, XrefRangeEnd = 924658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphBuilder AddRenderPass<PassData>(string passName, out PassData passData) where PassData : class, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(passName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(PassData).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref passData;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RenderGraph.MethodInfoStoreGeneric_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_0<PassData>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(PassData).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				passData = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<PassData>(intPtr5, false, false));
			}
			return new RenderGraphBuilder(intPtr3);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00011D28 File Offset: 0x0000FF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924658, XrefRangeEnd = 924685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphExecution RecordAndExecute([In] ref RenderGraphParameters parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_RecordAndExecute_Public_RenderGraphExecution_byref_RenderGraphParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RenderGraphExecution(intPtr);
			}
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00011D8C File Offset: 0x0000FF8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924701, RefRangeEnd = 924702, XrefRangeStart = 924685, XrefRangeEnd = 924701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_Execute_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00011DD0 File Offset: 0x0000FFD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924731, RefRangeEnd = 924732, XrefRangeStart = 924702, XrefRangeEnd = 924731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginProfilingSampler(ProfilingSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_BeginProfilingSampler_Public_Void_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00011E2C File Offset: 0x0001002C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 924761, RefRangeEnd = 924763, XrefRangeStart = 924732, XrefRangeEnd = 924761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndProfilingSampler(ProfilingSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_EndProfilingSampler_Public_Void_ProfilingSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00011E88 File Offset: 0x00010088
		[CallerCount(0)]
		public unsafe DynamicArray<RenderGraph.CompiledPassInfo> GetCompiledPassInfos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetCompiledPassInfos_Internal_DynamicArray_1_CompiledPassInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicArray<RenderGraph.CompiledPassInfo>>(intPtr3) : null;
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00011EE0 File Offset: 0x000100E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924763, XrefRangeEnd = 924774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearCompiledGraph()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ClearCompiledGraph_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00011F24 File Offset: 0x00010124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924774, XrefRangeEnd = 924778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvalidateContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_InvalidateContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00011F68 File Offset: 0x00010168
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 924780, RefRangeEnd = 924782, XrefRangeStart = 924778, XrefRangeEnd = 924780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPassAdded(RenderGraphPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_OnPassAdded_Internal_Void_RenderGraphPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00011FC4 File Offset: 0x000101C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924782, XrefRangeEnd = 924793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onGraphRegistered(RenderGraph.OnGraphRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_add_onGraphRegistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00012010 File Offset: 0x00010210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924793, XrefRangeEnd = 924804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onGraphRegistered(RenderGraph.OnGraphRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_remove_onGraphRegistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001205C File Offset: 0x0001025C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924804, XrefRangeEnd = 924815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onGraphUnregistered(RenderGraph.OnGraphRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_add_onGraphUnregistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000120A8 File Offset: 0x000102A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924815, XrefRangeEnd = 924826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onGraphUnregistered(RenderGraph.OnGraphRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_remove_onGraphUnregistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000120F4 File Offset: 0x000102F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924826, XrefRangeEnd = 924837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onExecutionRegistered(RenderGraph.OnExecutionRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_add_onExecutionRegistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00012140 File Offset: 0x00010340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924837, XrefRangeEnd = 924848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onExecutionRegistered(RenderGraph.OnExecutionRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_remove_onExecutionRegistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0001218C File Offset: 0x0001038C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924848, XrefRangeEnd = 924859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onExecutionUnregistered(RenderGraph.OnExecutionRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_add_onExecutionUnregistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000121D8 File Offset: 0x000103D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924859, XrefRangeEnd = 924870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onExecutionUnregistered(RenderGraph.OnExecutionRegisteredDelegate value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_remove_onExecutionUnregistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00012224 File Offset: 0x00010424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924870, XrefRangeEnd = 924879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitResourceInfosData(DynamicArray<RenderGraph.CompiledResourceInfo> resourceInfos, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceInfos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_InitResourceInfosData_Private_Void_DynamicArray_1_CompiledResourceInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00012290 File Offset: 0x00010490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924912, RefRangeEnd = 924913, XrefRangeStart = 924879, XrefRangeEnd = 924912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeCompilationData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_InitializeCompilationData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x000122D4 File Offset: 0x000104D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 924981, RefRangeEnd = 924982, XrefRangeStart = 924913, XrefRangeEnd = 924981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CountReferences()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CountReferences_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00012318 File Offset: 0x00010518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925047, RefRangeEnd = 925048, XrefRangeStart = 924982, XrefRangeEnd = 925047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullUnusedPasses()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CullUnusedPasses_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0001235C File Offset: 0x0001055C
		[CallerCount(0)]
		public unsafe void UpdatePassSynchronization(ref RenderGraph.CompiledPassInfo currentPassInfo, ref RenderGraph.CompiledPassInfo producerPassInfo, int currentPassIndex, int lastProducer, ref int intLastSyncIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(currentPassInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(producerPassInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentPassIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastProducer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &intLastSyncIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_UpdatePassSynchronization_Private_Void_byref_CompiledPassInfo_byref_CompiledPassInfo_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0001240C File Offset: 0x0001060C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925059, RefRangeEnd = 925061, XrefRangeStart = 925048, XrefRangeEnd = 925059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResourceSynchronization(ref int lastGraphicsPipeSync, ref int lastComputePipeSync, int currentPassIndex, [In] ref RenderGraph.CompiledResourceInfo resource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lastGraphicsPipeSync;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastComputePipeSync;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentPassIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(resource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_UpdateResourceSynchronization_Private_Void_byref_Int32_byref_Int32_Int32_byref_CompiledResourceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000124A4 File Offset: 0x000106A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925078, RefRangeEnd = 925079, XrefRangeStart = 925061, XrefRangeEnd = 925078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLatestProducerIndex(int passIndex, [In] ref RenderGraph.CompiledResourceInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref passIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetLatestProducerIndex_Private_Int32_Int32_byref_CompiledResourceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00012520 File Offset: 0x00010720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925086, RefRangeEnd = 925088, XrefRangeStart = 925079, XrefRangeEnd = 925086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLatestValidReadIndex([In] ref RenderGraph.CompiledResourceInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetLatestValidReadIndex_Private_Int32_byref_CompiledResourceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012588 File Offset: 0x00010788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925098, RefRangeEnd = 925099, XrefRangeStart = 925088, XrefRangeEnd = 925098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFirstValidWriteIndex([In] ref RenderGraph.CompiledResourceInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetFirstValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000125F0 File Offset: 0x000107F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925106, RefRangeEnd = 925108, XrefRangeStart = 925099, XrefRangeEnd = 925106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLatestValidWriteIndex([In] ref RenderGraph.CompiledResourceInfo info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetLatestValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00012658 File Offset: 0x00010858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925108, XrefRangeEnd = 925117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRendererLists()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CreateRendererLists_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001269C File Offset: 0x0001089C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925206, RefRangeEnd = 925207, XrefRangeStart = 925117, XrefRangeEnd = 925206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateResourceAllocationAndSynchronization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_UpdateResourceAllocationAndSynchronization_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x000126E0 File Offset: 0x000108E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925223, RefRangeEnd = 925225, XrefRangeStart = 925207, XrefRangeEnd = 925223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AreRendererListsEmpty(List<RendererListHandle> rendererLists)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererLists);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_AreRendererListsEmpty_Private_Boolean_List_1_RendererListHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00012748 File Offset: 0x00010948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925236, RefRangeEnd = 925238, XrefRangeStart = 925225, XrefRangeEnd = 925236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryCullPassAtIndex(int passIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref passIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_TryCullPassAtIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001279C File Offset: 0x0001099C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925238, XrefRangeEnd = 925249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullRendererLists()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CullRendererLists_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000127E0 File Offset: 0x000109E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925292, RefRangeEnd = 925293, XrefRangeStart = 925249, XrefRangeEnd = 925292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompileRenderGraph()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CompileRenderGraph_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00012824 File Offset: 0x00010A24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925374, RefRangeEnd = 925376, XrefRangeStart = 925293, XrefRangeEnd = 925374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref RenderGraph.CompiledPassInfo CompilePassImmediatly(RenderGraphPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CompilePassImmediatly_Private_byref_CompiledPassInfo_RenderGraphPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref RenderGraph.CompiledPassInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00012894 File Offset: 0x00010A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925376, XrefRangeEnd = 925378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecutePassImmediatly(RenderGraphPass pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ExecutePassImmediatly_Private_Void_RenderGraphPass_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000128F0 File Offset: 0x00010AF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 925390, RefRangeEnd = 925393, XrefRangeStart = 925378, XrefRangeEnd = 925390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCompiledPass(ref RenderGraph.CompiledPassInfo passInfo, int passIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(passInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref passIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ExecuteCompiledPass_Private_Void_byref_CompiledPassInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00012960 File Offset: 0x00010B60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925406, RefRangeEnd = 925407, XrefRangeStart = 925393, XrefRangeEnd = 925406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteRenderGraph()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ExecuteRenderGraph_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000129A4 File Offset: 0x00010BA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925422, RefRangeEnd = 925423, XrefRangeStart = 925407, XrefRangeEnd = 925422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreRenderPassSetRenderTargets([In] ref RenderGraph.CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(passInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_PreRenderPassSetRenderTargets_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00012A18 File Offset: 0x00010C18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925456, RefRangeEnd = 925457, XrefRangeStart = 925423, XrefRangeEnd = 925456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreRenderPassExecute([In] ref RenderGraph.CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(passInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_PreRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00012A8C File Offset: 0x00010C8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925484, RefRangeEnd = 925485, XrefRangeStart = 925457, XrefRangeEnd = 925484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PostRenderPassExecute(ref RenderGraph.CompiledPassInfo passInfo, RenderGraphContext rgContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(passInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_PostRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012B00 File Offset: 0x00010D00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925501, RefRangeEnd = 925502, XrefRangeStart = 925485, XrefRangeEnd = 925501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderPasses()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ClearRenderPasses_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012B44 File Offset: 0x00010D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925502, XrefRangeEnd = 925518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseImmediateModeResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_ReleaseImmediateModeResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00012B88 File Offset: 0x00010D88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925539, RefRangeEnd = 925541, XrefRangeStart = 925518, XrefRangeEnd = 925539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogFrameInformation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_LogFrameInformation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00012BCC File Offset: 0x00010DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925541, XrefRangeEnd = 925553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogRendererListsCreation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_LogRendererListsCreation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00012C10 File Offset: 0x00010E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925585, RefRangeEnd = 925586, XrefRangeStart = 925553, XrefRangeEnd = 925585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogRenderPassBegin([In] ref RenderGraph.CompiledPassInfo passInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(passInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_LogRenderPassBegin_Private_Void_byref_CompiledPassInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012C6C File Offset: 0x00010E6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925622, RefRangeEnd = 925623, XrefRangeStart = 925586, XrefRangeEnd = 925622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogCulledPasses()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_LogCulledPasses_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012CB0 File Offset: 0x00010EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925633, RefRangeEnd = 925634, XrefRangeStart = 925623, XrefRangeEnd = 925633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingSampler GetDefaultProfilingSampler(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GetDefaultProfilingSampler_Private_ProfilingSampler_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr3) : null;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00012D20 File Offset: 0x00010F20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925657, RefRangeEnd = 925659, XrefRangeStart = 925634, XrefRangeEnd = 925657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateImportedResourceLifeTime(ref RenderGraphDebugData.ResourceDebugData data, List<int> passList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(passList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_UpdateImportedResourceLifeTime_Private_Void_byref_ResourceDebugData_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012D94 File Offset: 0x00010F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925659, XrefRangeEnd = 925817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateDebugData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_GenerateDebugData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012DD8 File Offset: 0x00010FD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925839, RefRangeEnd = 925840, XrefRangeStart = 925817, XrefRangeEnd = 925839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupDebugData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.NativeMethodInfoPtr_CleanupDebugData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00012E1C File Offset: 0x0001101C
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraph()
		{
			Il2CppClassPointerStore<RenderGraph>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr);
			RenderGraph.NativeFieldInfoPtr_kMaxMRTCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "kMaxMRTCount");
			RenderGraph.NativeFieldInfoPtr_m_Resources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_Resources");
			RenderGraph.NativeFieldInfoPtr_m_RenderGraphPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_RenderGraphPool");
			RenderGraph.NativeFieldInfoPtr_m_RenderPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_RenderPasses");
			RenderGraph.NativeFieldInfoPtr_m_RendererLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_RendererLists");
			RenderGraph.NativeFieldInfoPtr_m_DebugParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_DebugParameters");
			RenderGraph.NativeFieldInfoPtr_m_FrameInformationLogger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_FrameInformationLogger");
			RenderGraph.NativeFieldInfoPtr_m_DefaultResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_DefaultResources");
			RenderGraph.NativeFieldInfoPtr_m_DefaultProfilingSamplers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_DefaultProfilingSamplers");
			RenderGraph.NativeFieldInfoPtr_m_ExecutionExceptionWasRaised = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_ExecutionExceptionWasRaised");
			RenderGraph.NativeFieldInfoPtr_m_RenderGraphContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_RenderGraphContext");
			RenderGraph.NativeFieldInfoPtr_m_PreviousCommandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_PreviousCommandBuffer");
			RenderGraph.NativeFieldInfoPtr_m_CurrentImmediatePassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CurrentImmediatePassIndex");
			RenderGraph.NativeFieldInfoPtr_m_ImmediateModeResourceList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_ImmediateModeResourceList");
			RenderGraph.NativeFieldInfoPtr_m_CompiledResourcesInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CompiledResourcesInfos");
			RenderGraph.NativeFieldInfoPtr_m_CompiledPassInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CompiledPassInfos");
			RenderGraph.NativeFieldInfoPtr_m_CullingStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CullingStack");
			RenderGraph.NativeFieldInfoPtr_m_ExecutionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_ExecutionCount");
			RenderGraph.NativeFieldInfoPtr_m_CurrentFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CurrentFrameIndex");
			RenderGraph.NativeFieldInfoPtr_m_HasRenderGraphBegun = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_HasRenderGraphBegun");
			RenderGraph.NativeFieldInfoPtr_m_CurrentExecutionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_CurrentExecutionName");
			RenderGraph.NativeFieldInfoPtr_m_RendererListCulling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_RendererListCulling");
			RenderGraph.NativeFieldInfoPtr_m_DebugData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "m_DebugData");
			RenderGraph.NativeFieldInfoPtr_s_RegisteredGraphs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "s_RegisteredGraphs");
			RenderGraph.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "<name>k__BackingField");
			RenderGraph.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "<requireDebugData>k__BackingField");
			RenderGraph.NativeFieldInfoPtr_onGraphRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "onGraphRegistered");
			RenderGraph.NativeFieldInfoPtr_onGraphUnregistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "onGraphUnregistered");
			RenderGraph.NativeFieldInfoPtr_onExecutionRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "onExecutionRegistered");
			RenderGraph.NativeFieldInfoPtr_onExecutionUnregistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "onExecutionUnregistered");
			RenderGraph.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663575);
			RenderGraph.NativeMethodInfoPtr_set_name_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663576);
			RenderGraph.NativeMethodInfoPtr_get_requireDebugData_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663577);
			RenderGraph.NativeMethodInfoPtr_set_requireDebugData_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663578);
			RenderGraph.NativeMethodInfoPtr_get_defaultResources_Public_get_RenderGraphDefaultResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663579);
			RenderGraph.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663580);
			RenderGraph.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663581);
			RenderGraph.NativeMethodInfoPtr_RegisterDebug_Public_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663582);
			RenderGraph.NativeMethodInfoPtr_UnRegisterDebug_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663583);
			RenderGraph.NativeMethodInfoPtr_GetRegisteredRenderGraphs_Public_Static_List_1_RenderGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663584);
			RenderGraph.NativeMethodInfoPtr_GetDebugData_Internal_RenderGraphDebugData_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663585);
			RenderGraph.NativeMethodInfoPtr_EndFrame_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663586);
			RenderGraph.NativeMethodInfoPtr_ImportTexture_Public_TextureHandle_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663587);
			RenderGraph.NativeMethodInfoPtr_ImportBackbuffer_Public_TextureHandle_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663588);
			RenderGraph.NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_byref_TextureDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663589);
			RenderGraph.NativeMethodInfoPtr_CreateSharedTexture_Public_TextureHandle_byref_TextureDesc_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663590);
			RenderGraph.NativeMethodInfoPtr_ReleaseSharedTexture_Public_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663591);
			RenderGraph.NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663592);
			RenderGraph.NativeMethodInfoPtr_CreateTextureIfInvalid_Public_Void_byref_TextureDesc_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663593);
			RenderGraph.NativeMethodInfoPtr_GetTextureDesc_Public_TextureDesc_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663594);
			RenderGraph.NativeMethodInfoPtr_CreateRendererList_Public_RendererListHandle_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663595);
			RenderGraph.NativeMethodInfoPtr_ImportComputeBuffer_Public_ComputeBufferHandle_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663596);
			RenderGraph.NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663597);
			RenderGraph.NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663598);
			RenderGraph.NativeMethodInfoPtr_GetComputeBufferDesc_Public_ComputeBufferDesc_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663599);
			RenderGraph.NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663600);
			RenderGraph.NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663601);
			RenderGraph.NativeMethodInfoPtr_RecordAndExecute_Public_RenderGraphExecution_byref_RenderGraphParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663602);
			RenderGraph.NativeMethodInfoPtr_Execute_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663603);
			RenderGraph.NativeMethodInfoPtr_BeginProfilingSampler_Public_Void_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663604);
			RenderGraph.NativeMethodInfoPtr_EndProfilingSampler_Public_Void_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663605);
			RenderGraph.NativeMethodInfoPtr_GetCompiledPassInfos_Internal_DynamicArray_1_CompiledPassInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663606);
			RenderGraph.NativeMethodInfoPtr_ClearCompiledGraph_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663607);
			RenderGraph.NativeMethodInfoPtr_InvalidateContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663608);
			RenderGraph.NativeMethodInfoPtr_OnPassAdded_Internal_Void_RenderGraphPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663609);
			RenderGraph.NativeMethodInfoPtr_add_onGraphRegistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663610);
			RenderGraph.NativeMethodInfoPtr_remove_onGraphRegistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663611);
			RenderGraph.NativeMethodInfoPtr_add_onGraphUnregistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663612);
			RenderGraph.NativeMethodInfoPtr_remove_onGraphUnregistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663613);
			RenderGraph.NativeMethodInfoPtr_add_onExecutionRegistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663614);
			RenderGraph.NativeMethodInfoPtr_remove_onExecutionRegistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663615);
			RenderGraph.NativeMethodInfoPtr_add_onExecutionUnregistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663616);
			RenderGraph.NativeMethodInfoPtr_remove_onExecutionUnregistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663617);
			RenderGraph.NativeMethodInfoPtr_InitResourceInfosData_Private_Void_DynamicArray_1_CompiledResourceInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663618);
			RenderGraph.NativeMethodInfoPtr_InitializeCompilationData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663619);
			RenderGraph.NativeMethodInfoPtr_CountReferences_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663620);
			RenderGraph.NativeMethodInfoPtr_CullUnusedPasses_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663621);
			RenderGraph.NativeMethodInfoPtr_UpdatePassSynchronization_Private_Void_byref_CompiledPassInfo_byref_CompiledPassInfo_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663622);
			RenderGraph.NativeMethodInfoPtr_UpdateResourceSynchronization_Private_Void_byref_Int32_byref_Int32_Int32_byref_CompiledResourceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663623);
			RenderGraph.NativeMethodInfoPtr_GetLatestProducerIndex_Private_Int32_Int32_byref_CompiledResourceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663624);
			RenderGraph.NativeMethodInfoPtr_GetLatestValidReadIndex_Private_Int32_byref_CompiledResourceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663625);
			RenderGraph.NativeMethodInfoPtr_GetFirstValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663626);
			RenderGraph.NativeMethodInfoPtr_GetLatestValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663627);
			RenderGraph.NativeMethodInfoPtr_CreateRendererLists_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663628);
			RenderGraph.NativeMethodInfoPtr_UpdateResourceAllocationAndSynchronization_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663629);
			RenderGraph.NativeMethodInfoPtr_AreRendererListsEmpty_Private_Boolean_List_1_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663630);
			RenderGraph.NativeMethodInfoPtr_TryCullPassAtIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663631);
			RenderGraph.NativeMethodInfoPtr_CullRendererLists_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663632);
			RenderGraph.NativeMethodInfoPtr_CompileRenderGraph_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663633);
			RenderGraph.NativeMethodInfoPtr_CompilePassImmediatly_Private_byref_CompiledPassInfo_RenderGraphPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663634);
			RenderGraph.NativeMethodInfoPtr_ExecutePassImmediatly_Private_Void_RenderGraphPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663635);
			RenderGraph.NativeMethodInfoPtr_ExecuteCompiledPass_Private_Void_byref_CompiledPassInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663636);
			RenderGraph.NativeMethodInfoPtr_ExecuteRenderGraph_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663637);
			RenderGraph.NativeMethodInfoPtr_PreRenderPassSetRenderTargets_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663638);
			RenderGraph.NativeMethodInfoPtr_PreRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663639);
			RenderGraph.NativeMethodInfoPtr_PostRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663640);
			RenderGraph.NativeMethodInfoPtr_ClearRenderPasses_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663641);
			RenderGraph.NativeMethodInfoPtr_ReleaseImmediateModeResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663642);
			RenderGraph.NativeMethodInfoPtr_LogFrameInformation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663643);
			RenderGraph.NativeMethodInfoPtr_LogRendererListsCreation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663644);
			RenderGraph.NativeMethodInfoPtr_LogRenderPassBegin_Private_Void_byref_CompiledPassInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663645);
			RenderGraph.NativeMethodInfoPtr_LogCulledPasses_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663646);
			RenderGraph.NativeMethodInfoPtr_GetDefaultProfilingSampler_Private_ProfilingSampler_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663647);
			RenderGraph.NativeMethodInfoPtr_UpdateImportedResourceLifeTime_Private_Void_byref_ResourceDebugData_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663648);
			RenderGraph.NativeMethodInfoPtr_GenerateDebugData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663649);
			RenderGraph.NativeMethodInfoPtr_CleanupDebugData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, 100663650);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraph(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00013694 File Offset: 0x00011894
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000136B2 File Offset: 0x000118B2
		public unsafe static int kMaxMRTCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_kMaxMRTCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_kMaxMRTCount, (void*)(&value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000136C4 File Offset: 0x000118C4
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x000136F8 File Offset: 0x000118F8
		public unsafe RenderGraphResourceRegistry m_Resources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_Resources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_Resources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00013720 File Offset: 0x00011920
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00013754 File Offset: 0x00011954
		public unsafe RenderGraphObjectPool m_RenderGraphPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderGraphPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphObjectPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderGraphPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0001377C File Offset: 0x0001197C
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x000137B0 File Offset: 0x000119B0
		public unsafe List<RenderGraphPass> m_RenderPasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderPasses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderGraphPass>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderPasses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000137D8 File Offset: 0x000119D8
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x0001380C File Offset: 0x00011A0C
		public unsafe List<RendererListHandle> m_RendererLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RendererLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RendererListHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RendererLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00013834 File Offset: 0x00011A34
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00013868 File Offset: 0x00011A68
		public unsafe RenderGraphDebugParams m_DebugParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DebugParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphDebugParams>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DebugParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00013890 File Offset: 0x00011A90
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x000138C4 File Offset: 0x00011AC4
		public unsafe RenderGraphLogger m_FrameInformationLogger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_FrameInformationLogger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphLogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_FrameInformationLogger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x000138EC File Offset: 0x00011AEC
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x00013920 File Offset: 0x00011B20
		public unsafe RenderGraphDefaultResources m_DefaultResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DefaultResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphDefaultResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DefaultResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00013948 File Offset: 0x00011B48
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001397C File Offset: 0x00011B7C
		public unsafe Dictionary<int, ProfilingSampler> m_DefaultProfilingSamplers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DefaultProfilingSamplers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ProfilingSampler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DefaultProfilingSamplers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x000139A4 File Offset: 0x00011BA4
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x000139CC File Offset: 0x00011BCC
		public unsafe bool m_ExecutionExceptionWasRaised
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ExecutionExceptionWasRaised);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ExecutionExceptionWasRaised)) = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x000139F0 File Offset: 0x00011BF0
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00013A24 File Offset: 0x00011C24
		public unsafe RenderGraphContext m_RenderGraphContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderGraphContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RenderGraphContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00013A4C File Offset: 0x00011C4C
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00013A80 File Offset: 0x00011C80
		public unsafe CommandBuffer m_PreviousCommandBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_PreviousCommandBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_PreviousCommandBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00013AA8 File Offset: 0x00011CA8
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00013AD0 File Offset: 0x00011CD0
		public unsafe int m_CurrentImmediatePassIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentImmediatePassIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentImmediatePassIndex)) = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00013AF4 File Offset: 0x00011CF4
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00013B28 File Offset: 0x00011D28
		public unsafe Il2CppReferenceArray<List<int>> m_ImmediateModeResourceList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ImmediateModeResourceList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ImmediateModeResourceList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00013B50 File Offset: 0x00011D50
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00013B84 File Offset: 0x00011D84
		public unsafe Il2CppReferenceArray<DynamicArray<RenderGraph.CompiledResourceInfo>> m_CompiledResourcesInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CompiledResourcesInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicArray<RenderGraph.CompiledResourceInfo>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CompiledResourcesInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00013BAC File Offset: 0x00011DAC
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00013BE0 File Offset: 0x00011DE0
		public unsafe DynamicArray<RenderGraph.CompiledPassInfo> m_CompiledPassInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CompiledPassInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicArray<RenderGraph.CompiledPassInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CompiledPassInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00013C08 File Offset: 0x00011E08
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00013C3C File Offset: 0x00011E3C
		public unsafe Stack<int> m_CullingStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CullingStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CullingStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00013C64 File Offset: 0x00011E64
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00013C8C File Offset: 0x00011E8C
		public unsafe int m_ExecutionCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ExecutionCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_ExecutionCount)) = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00013CB0 File Offset: 0x00011EB0
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00013CD8 File Offset: 0x00011ED8
		public unsafe int m_CurrentFrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentFrameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentFrameIndex)) = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00013CFC File Offset: 0x00011EFC
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00013D24 File Offset: 0x00011F24
		public unsafe bool m_HasRenderGraphBegun
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_HasRenderGraphBegun);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_HasRenderGraphBegun)) = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00013D48 File Offset: 0x00011F48
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00013D71 File Offset: 0x00011F71
		public unsafe string m_CurrentExecutionName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentExecutionName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_CurrentExecutionName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00013D98 File Offset: 0x00011F98
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x00013DC0 File Offset: 0x00011FC0
		public unsafe bool m_RendererListCulling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RendererListCulling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_RendererListCulling)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00013DE4 File Offset: 0x00011FE4
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x00013E18 File Offset: 0x00012018
		public unsafe Dictionary<string, RenderGraphDebugData> m_DebugData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DebugData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, RenderGraphDebugData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_m_DebugData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00013E40 File Offset: 0x00012040
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00013E6B File Offset: 0x0001206B
		public unsafe static List<RenderGraph> s_RegisteredGraphs
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_s_RegisteredGraphs, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderGraph>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_s_RegisteredGraphs, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00013E80 File Offset: 0x00012080
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00013EA9 File Offset: 0x000120A9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00013ED0 File Offset: 0x000120D0
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00013EEE File Offset: 0x000120EE
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00013F00 File Offset: 0x00012100
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00013F2B File Offset: 0x0001212B
		public unsafe static RenderGraph.OnGraphRegisteredDelegate onGraphRegistered
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_onGraphRegistered, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph.OnGraphRegisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_onGraphRegistered, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00013F40 File Offset: 0x00012140
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00013F6B File Offset: 0x0001216B
		public unsafe static RenderGraph.OnGraphRegisteredDelegate onGraphUnregistered
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_onGraphUnregistered, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph.OnGraphRegisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_onGraphUnregistered, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00013F80 File Offset: 0x00012180
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00013FAB File Offset: 0x000121AB
		public unsafe static RenderGraph.OnExecutionRegisteredDelegate onExecutionRegistered
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_onExecutionRegistered, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph.OnExecutionRegisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_onExecutionRegistered, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00013FC0 File Offset: 0x000121C0
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00013FEB File Offset: 0x000121EB
		public unsafe static RenderGraph.OnExecutionRegisteredDelegate onExecutionUnregistered
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraph.NativeFieldInfoPtr_onExecutionUnregistered, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph.OnExecutionRegisteredDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraph.NativeFieldInfoPtr_onExecutionUnregistered, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_kMaxMRTCount;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_m_Resources;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraphPool;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderPasses;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererLists;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugParameters;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameInformationLogger;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultResources;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultProfilingSamplers;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecutionExceptionWasRaised;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraphContext;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousCommandBuffer;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentImmediatePassIndex;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_m_ImmediateModeResourceList;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_m_CompiledResourcesInfos;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_m_CompiledPassInfos;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingStack;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecutionCount;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFrameIndex;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeFieldInfoPtr_m_HasRenderGraphBegun;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentExecutionName;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererListCulling;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugData;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeFieldInfoPtr_s_RegisteredGraphs;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeFieldInfoPtr_onGraphRegistered;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_onGraphUnregistered;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_onExecutionRegistered;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_onExecutionUnregistered;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Private_set_Void_String_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_get_requireDebugData_Internal_Static_get_Boolean_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_set_requireDebugData_Internal_Static_set_Void_Boolean_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultResources_Public_get_RenderGraphDefaultResources_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDebug_Public_Void_Panel_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_UnRegisterDebug_Public_Void_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_GetRegisteredRenderGraphs_Public_Static_List_1_RenderGraph_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugData_Internal_RenderGraphDebugData_String_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_EndFrame_Public_Void_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_ImportTexture_Public_TextureHandle_RTHandle_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_ImportBackbuffer_Public_TextureHandle_RenderTargetIdentifier_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_byref_TextureDesc_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_CreateSharedTexture_Public_TextureHandle_byref_TextureDesc_Boolean_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseSharedTexture_Public_Void_TextureHandle_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_CreateTexture_Public_TextureHandle_TextureHandle_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_CreateTextureIfInvalid_Public_Void_byref_TextureDesc_byref_TextureHandle_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureDesc_Public_TextureDesc_TextureHandle_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererList_Public_RendererListHandle_byref_RendererListDesc_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_ImportComputeBuffer_Public_ComputeBufferHandle_ComputeBuffer_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_CreateComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_GetComputeBufferDesc_Public_ComputeBufferDesc_byref_ComputeBufferHandle_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_ProfilingSampler_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_RecordAndExecute_Public_RenderGraphExecution_byref_RenderGraphParameters_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Internal_Void_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_BeginProfilingSampler_Public_Void_ProfilingSampler_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_EndProfilingSampler_Public_Void_ProfilingSampler_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_GetCompiledPassInfos_Internal_DynamicArray_1_CompiledPassInfo_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_ClearCompiledGraph_Internal_Void_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_InvalidateContext_Private_Void_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_OnPassAdded_Internal_Void_RenderGraphPass_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_add_onGraphRegistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_remove_onGraphRegistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_add_onGraphUnregistered_Internal_Static_add_Void_OnGraphRegisteredDelegate_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_remove_onGraphUnregistered_Internal_Static_rem_Void_OnGraphRegisteredDelegate_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_add_onExecutionRegistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_remove_onExecutionRegistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_add_onExecutionUnregistered_Internal_Static_add_Void_OnExecutionRegisteredDelegate_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_remove_onExecutionUnregistered_Internal_Static_rem_Void_OnExecutionRegisteredDelegate_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_InitResourceInfosData_Private_Void_DynamicArray_1_CompiledResourceInfo_Int32_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_InitializeCompilationData_Private_Void_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_CountReferences_Private_Void_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_CullUnusedPasses_Private_Void_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePassSynchronization_Private_Void_byref_CompiledPassInfo_byref_CompiledPassInfo_Int32_Int32_byref_Int32_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResourceSynchronization_Private_Void_byref_Int32_byref_Int32_Int32_byref_CompiledResourceInfo_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_GetLatestProducerIndex_Private_Int32_Int32_byref_CompiledResourceInfo_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_GetLatestValidReadIndex_Private_Int32_byref_CompiledResourceInfo_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_GetLatestValidWriteIndex_Private_Int32_byref_CompiledResourceInfo_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererLists_Private_Void_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_UpdateResourceAllocationAndSynchronization_Private_Void_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_AreRendererListsEmpty_Private_Boolean_List_1_RendererListHandle_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_TryCullPassAtIndex_Private_Void_Int32_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_CullRendererLists_Private_Void_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_CompileRenderGraph_Internal_Void_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_CompilePassImmediatly_Private_byref_CompiledPassInfo_RenderGraphPass_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_ExecutePassImmediatly_Private_Void_RenderGraphPass_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCompiledPass_Private_Void_byref_CompiledPassInfo_Int32_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteRenderGraph_Private_Void_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_PreRenderPassSetRenderTargets_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_PreRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_PostRenderPassExecute_Private_Void_byref_CompiledPassInfo_RenderGraphContext_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderPasses_Private_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseImmediateModeResources_Private_Void_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_LogFrameInformation_Private_Void_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_LogRendererListsCreation_Private_Void_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_LogRenderPassBegin_Private_Void_byref_CompiledPassInfo_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_LogCulledPasses_Private_Void_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultProfilingSampler_Private_ProfilingSampler_String_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_UpdateImportedResourceLifeTime_Private_Void_byref_ResourceDebugData_List_1_Int32_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDebugData_Private_Void_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_CleanupDebugData_Private_Void_0;

		// Token: 0x02000048 RID: 72
		public sealed class CompiledResourceInfo : ValueType
		{
			// Token: 0x06000442 RID: 1090 RVA: 0x00014000 File Offset: 0x00012200
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 924441, RefRangeEnd = 924444, XrefRangeStart = 924428, XrefRangeEnd = 924441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.CompiledResourceInfo.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x00014048 File Offset: 0x00012248
			// Note: this type is marked as 'beforefieldinit'.
			static CompiledResourceInfo()
			{
				Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "CompiledResourceInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr);
				RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_producers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr, "producers");
				RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_consumers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr, "consumers");
				RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_refCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr, "refCount");
				RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_imported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr, "imported");
				RenderGraph.CompiledResourceInfo.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr, 100663652);
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x0000415B File Offset: 0x0000235B
			public CompiledResourceInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000445 RID: 1093 RVA: 0x000140D7 File Offset: 0x000122D7
			public CompiledResourceInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.CompiledResourceInfo>.NativeClassPtr))
			{
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x06000446 RID: 1094 RVA: 0x000140EC File Offset: 0x000122EC
			// (set) Token: 0x06000447 RID: 1095 RVA: 0x00014120 File Offset: 0x00012320
			public unsafe List<int> producers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_producers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_producers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x06000448 RID: 1096 RVA: 0x00014148 File Offset: 0x00012348
			// (set) Token: 0x06000449 RID: 1097 RVA: 0x0001417C File Offset: 0x0001237C
			public unsafe List<int> consumers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_consumers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_consumers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x0600044A RID: 1098 RVA: 0x000141A4 File Offset: 0x000123A4
			// (set) Token: 0x0600044B RID: 1099 RVA: 0x000141CC File Offset: 0x000123CC
			public unsafe int refCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_refCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_refCount)) = value;
				}
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x0600044C RID: 1100 RVA: 0x000141F0 File Offset: 0x000123F0
			// (set) Token: 0x0600044D RID: 1101 RVA: 0x00014218 File Offset: 0x00012418
			public unsafe bool imported
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_imported);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledResourceInfo.NativeFieldInfoPtr_imported)) = value;
				}
			}

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeFieldInfoPtr_producers;

			// Token: 0x04000309 RID: 777
			private static readonly IntPtr NativeFieldInfoPtr_consumers;

			// Token: 0x0400030A RID: 778
			private static readonly IntPtr NativeFieldInfoPtr_refCount;

			// Token: 0x0400030B RID: 779
			private static readonly IntPtr NativeFieldInfoPtr_imported;

			// Token: 0x0400030C RID: 780
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;
		}

		// Token: 0x02000049 RID: 73
		public sealed class CompiledPassInfo : ValueType
		{
			// Token: 0x1700015D RID: 349
			// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001423C File Offset: 0x0001243C
			public unsafe bool allowPassCulling
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 924444, RefRangeEnd = 924445, XrefRangeStart = 924444, XrefRangeEnd = 924444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.CompiledPassInfo.NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600044F RID: 1103 RVA: 0x00014294 File Offset: 0x00012494
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 924468, RefRangeEnd = 924470, XrefRangeStart = 924445, XrefRangeEnd = 924468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset(RenderGraphPass pass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pass);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.CompiledPassInfo.NativeMethodInfoPtr_Reset_Public_Void_RenderGraphPass_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000450 RID: 1104 RVA: 0x000142F4 File Offset: 0x000124F4
			// Note: this type is marked as 'beforefieldinit'.
			static CompiledPassInfo()
			{
				Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "CompiledPassInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr);
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_pass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "pass");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceCreateList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "resourceCreateList");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceReleaseList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "resourceReleaseList");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_refCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "refCount");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_culled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "culled");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_hasSideEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "hasSideEffect");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncToPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "syncToPassIndex");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncFromPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "syncFromPassIndex");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_needGraphicsFence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "needGraphicsFence");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "fence");
				RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_enableAsyncCompute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, "enableAsyncCompute");
				RenderGraph.CompiledPassInfo.NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, 100663653);
				RenderGraph.CompiledPassInfo.NativeMethodInfoPtr_Reset_Public_Void_RenderGraphPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr, 100663654);
			}

			// Token: 0x06000451 RID: 1105 RVA: 0x0000415B File Offset: 0x0000235B
			public CompiledPassInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000452 RID: 1106 RVA: 0x00014423 File Offset: 0x00012623
			public CompiledPassInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.CompiledPassInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000453 RID: 1107 RVA: 0x00014438 File Offset: 0x00012638
			// (set) Token: 0x06000454 RID: 1108 RVA: 0x0001446C File Offset: 0x0001266C
			public unsafe RenderGraphPass pass
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_pass);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphPass>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_pass), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000455 RID: 1109 RVA: 0x00014494 File Offset: 0x00012694
			// (set) Token: 0x06000456 RID: 1110 RVA: 0x000144C8 File Offset: 0x000126C8
			public unsafe Il2CppReferenceArray<List<int>> resourceCreateList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceCreateList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceCreateList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000457 RID: 1111 RVA: 0x000144F0 File Offset: 0x000126F0
			// (set) Token: 0x06000458 RID: 1112 RVA: 0x00014524 File Offset: 0x00012724
			public unsafe Il2CppReferenceArray<List<int>> resourceReleaseList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceReleaseList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<List<int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_resourceReleaseList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x06000459 RID: 1113 RVA: 0x0001454C File Offset: 0x0001274C
			// (set) Token: 0x0600045A RID: 1114 RVA: 0x00014574 File Offset: 0x00012774
			public unsafe int refCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_refCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_refCount)) = value;
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x0600045B RID: 1115 RVA: 0x00014598 File Offset: 0x00012798
			// (set) Token: 0x0600045C RID: 1116 RVA: 0x000145C0 File Offset: 0x000127C0
			public unsafe bool culled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_culled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_culled)) = value;
				}
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x0600045D RID: 1117 RVA: 0x000145E4 File Offset: 0x000127E4
			// (set) Token: 0x0600045E RID: 1118 RVA: 0x0001460C File Offset: 0x0001280C
			public unsafe bool hasSideEffect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_hasSideEffect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_hasSideEffect)) = value;
				}
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x0600045F RID: 1119 RVA: 0x00014630 File Offset: 0x00012830
			// (set) Token: 0x06000460 RID: 1120 RVA: 0x00014658 File Offset: 0x00012858
			public unsafe int syncToPassIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncToPassIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncToPassIndex)) = value;
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x06000461 RID: 1121 RVA: 0x0001467C File Offset: 0x0001287C
			// (set) Token: 0x06000462 RID: 1122 RVA: 0x000146A4 File Offset: 0x000128A4
			public unsafe int syncFromPassIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncFromPassIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_syncFromPassIndex)) = value;
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000463 RID: 1123 RVA: 0x000146C8 File Offset: 0x000128C8
			// (set) Token: 0x06000464 RID: 1124 RVA: 0x000146F0 File Offset: 0x000128F0
			public unsafe bool needGraphicsFence
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_needGraphicsFence);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_needGraphicsFence)) = value;
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x06000465 RID: 1125 RVA: 0x00014714 File Offset: 0x00012914
			// (set) Token: 0x06000466 RID: 1126 RVA: 0x0001473C File Offset: 0x0001293C
			public unsafe GraphicsFence fence
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_fence);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_fence)) = value;
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x06000467 RID: 1127 RVA: 0x00014760 File Offset: 0x00012960
			// (set) Token: 0x06000468 RID: 1128 RVA: 0x00014788 File Offset: 0x00012988
			public unsafe bool enableAsyncCompute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_enableAsyncCompute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.CompiledPassInfo.NativeFieldInfoPtr_enableAsyncCompute)) = value;
				}
			}

			// Token: 0x0400030D RID: 781
			private static readonly IntPtr NativeFieldInfoPtr_pass;

			// Token: 0x0400030E RID: 782
			private static readonly IntPtr NativeFieldInfoPtr_resourceCreateList;

			// Token: 0x0400030F RID: 783
			private static readonly IntPtr NativeFieldInfoPtr_resourceReleaseList;

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeFieldInfoPtr_refCount;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeFieldInfoPtr_culled;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeFieldInfoPtr_hasSideEffect;

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeFieldInfoPtr_syncToPassIndex;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeFieldInfoPtr_syncFromPassIndex;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeFieldInfoPtr_needGraphicsFence;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeFieldInfoPtr_fence;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeFieldInfoPtr_enableAsyncCompute;

			// Token: 0x04000318 RID: 792
			private static readonly IntPtr NativeMethodInfoPtr_get_allowPassCulling_Public_get_Boolean_0;

			// Token: 0x04000319 RID: 793
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_RenderGraphPass_0;
		}

		// Token: 0x0200004A RID: 74
		public class ProfilingScopePassData : Object
		{
			// Token: 0x06000469 RID: 1129 RVA: 0x000147AC File Offset: 0x000129AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ProfilingScopePassData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.ProfilingScopePassData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.ProfilingScopePassData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x000147F8 File Offset: 0x000129F8
			// Note: this type is marked as 'beforefieldinit'.
			static ProfilingScopePassData()
			{
				Il2CppClassPointerStore<RenderGraph.ProfilingScopePassData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "ProfilingScopePassData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraph.ProfilingScopePassData>.NativeClassPtr);
				RenderGraph.ProfilingScopePassData.NativeFieldInfoPtr_sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.ProfilingScopePassData>.NativeClassPtr, "sampler");
				RenderGraph.ProfilingScopePassData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.ProfilingScopePassData>.NativeClassPtr, 100663655);
			}

			// Token: 0x0600046B RID: 1131 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ProfilingScopePassData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x0600046C RID: 1132 RVA: 0x0001484C File Offset: 0x00012A4C
			// (set) Token: 0x0600046D RID: 1133 RVA: 0x00014880 File Offset: 0x00012A80
			public unsafe ProfilingSampler sampler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.ProfilingScopePassData.NativeFieldInfoPtr_sampler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraph.ProfilingScopePassData.NativeFieldInfoPtr_sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400031A RID: 794
			private static readonly IntPtr NativeFieldInfoPtr_sampler;

			// Token: 0x0400031B RID: 795
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200004B RID: 75
		public sealed class OnGraphRegisteredDelegate : MulticastDelegate
		{
			// Token: 0x0600046E RID: 1134 RVA: 0x000148A8 File Offset: 0x00012AA8
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnGraphRegisteredDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600046F RID: 1135 RVA: 0x00014920 File Offset: 0x00012B20
			[CallerCount(0)]
			public unsafe void Invoke(RenderGraph graph)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x0001497C File Offset: 0x00012B7C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(RenderGraph graph, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x00014A1C File Offset: 0x00012C1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x00014A78 File Offset: 0x00012C78
			// Note: this type is marked as 'beforefieldinit'.
			static OnGraphRegisteredDelegate()
			{
				Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "OnGraphRegisteredDelegate");
				RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr, 100663656);
				RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr, 100663657);
				RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr, 100663658);
				RenderGraph.OnGraphRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnGraphRegisteredDelegate>.NativeClassPtr, 100663659);
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x00010B99 File Offset: 0x0000ED99
			public OnGraphRegisteredDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000474 RID: 1140 RVA: 0x00014AE9 File Offset: 0x00012CE9
			public static implicit operator RenderGraph.OnGraphRegisteredDelegate(Action<RenderGraph> A_0)
			{
				return DelegateSupport.ConvertDelegate<RenderGraph.OnGraphRegisteredDelegate>(A_0);
			}

			// Token: 0x06000475 RID: 1141 RVA: 0x00014AF1 File Offset: 0x00012CF1
			public static RenderGraph.OnGraphRegisteredDelegate operator +(RenderGraph.OnGraphRegisteredDelegate A_0, RenderGraph.OnGraphRegisteredDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<RenderGraph.OnGraphRegisteredDelegate>();
			}

			// Token: 0x06000476 RID: 1142 RVA: 0x00014AFF File Offset: 0x00012CFF
			public static RenderGraph.OnGraphRegisteredDelegate operator -(RenderGraph.OnGraphRegisteredDelegate A_0, RenderGraph.OnGraphRegisteredDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<RenderGraph.OnGraphRegisteredDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400031C RID: 796
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400031D RID: 797
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_0;

			// Token: 0x0400031E RID: 798
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_AsyncCallback_Object_0;

			// Token: 0x0400031F RID: 799
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200004C RID: 76
		public sealed class OnExecutionRegisteredDelegate : MulticastDelegate
		{
			// Token: 0x06000477 RID: 1143 RVA: 0x00014B10 File Offset: 0x00012D10
			[CallerCount(77)]
			[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnExecutionRegisteredDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000478 RID: 1144 RVA: 0x00014B88 File Offset: 0x00012D88
			[CallerCount(0)]
			public unsafe void Invoke(RenderGraph graph, string executionName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(executionName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000479 RID: 1145 RVA: 0x00014BFC File Offset: 0x00012DFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(RenderGraph graph, string executionName, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(executionName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600047A RID: 1146 RVA: 0x00014CB4 File Offset: 0x00012EB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600047B RID: 1147 RVA: 0x00014D10 File Offset: 0x00012F10
			// Note: this type is marked as 'beforefieldinit'.
			static OnExecutionRegisteredDelegate()
			{
				Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "OnExecutionRegisteredDelegate");
				RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr, 100663660);
				RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr, 100663661);
				RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr, 100663662);
				RenderGraph.OnExecutionRegisteredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.OnExecutionRegisteredDelegate>.NativeClassPtr, 100663663);
			}

			// Token: 0x0600047C RID: 1148 RVA: 0x00010B99 File Offset: 0x0000ED99
			public OnExecutionRegisteredDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600047D RID: 1149 RVA: 0x00014D81 File Offset: 0x00012F81
			public static implicit operator RenderGraph.OnExecutionRegisteredDelegate(Action<RenderGraph, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<RenderGraph.OnExecutionRegisteredDelegate>(A_0);
			}

			// Token: 0x0600047E RID: 1150 RVA: 0x00014D89 File Offset: 0x00012F89
			public static RenderGraph.OnExecutionRegisteredDelegate operator +(RenderGraph.OnExecutionRegisteredDelegate A_0, RenderGraph.OnExecutionRegisteredDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<RenderGraph.OnExecutionRegisteredDelegate>();
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x00014D97 File Offset: 0x00012F97
			public static RenderGraph.OnExecutionRegisteredDelegate operator -(RenderGraph.OnExecutionRegisteredDelegate A_0, RenderGraph.OnExecutionRegisteredDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<RenderGraph.OnExecutionRegisteredDelegate>();
				}
				return delegate2;
			}

			// Token: 0x04000320 RID: 800
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000321 RID: 801
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraph_String_0;

			// Token: 0x04000322 RID: 802
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraph_String_AsyncCallback_Object_0;

			// Token: 0x04000323 RID: 803
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique : Object
		{
			// Token: 0x06000480 RID: 1152 RVA: 0x00014DA8 File Offset: 0x00012FA8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x00014DF4 File Offset: 0x00012FF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924470, XrefRangeEnd = 924472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _BeginProfilingSampler_b__61_0(RenderGraph.ProfilingScopePassData data, RenderGraphContext ctx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__BeginProfilingSampler_b__61_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000482 RID: 1154 RVA: 0x00014E68 File Offset: 0x00013068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924472, XrefRangeEnd = 924474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _EndProfilingSampler_b__62_0(RenderGraph.ProfilingScopePassData data, RenderGraphContext ctx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__EndProfilingSampler_b__62_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000483 RID: 1155 RVA: 0x00014EDC File Offset: 0x000130DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique()
			{
				Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraph>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr);
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, "<>9");
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__61_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, "<>9__61_0");
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__62_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, "<>9__62_0");
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, 100663665);
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__BeginProfilingSampler_b__61_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, 100663666);
				RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeMethodInfoPtr__EndProfilingSampler_b__62_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>.NativeClassPtr, 100663667);
			}

			// Token: 0x06000484 RID: 1156 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000485 RID: 1157 RVA: 0x00014F80 File Offset: 0x00013180
			// (set) Token: 0x06000486 RID: 1158 RVA: 0x00014FAB File Offset: 0x000131AB
			public unsafe static RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000487 RID: 1159 RVA: 0x00014FC0 File Offset: 0x000131C0
			// (set) Token: 0x06000488 RID: 1160 RVA: 0x00014FEB File Offset: 0x000131EB
			public unsafe static RenderFunc<RenderGraph.ProfilingScopePassData> __9__61_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__61_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderFunc<RenderGraph.ProfilingScopePassData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__61_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000489 RID: 1161 RVA: 0x00015000 File Offset: 0x00013200
			// (set) Token: 0x0600048A RID: 1162 RVA: 0x0001502B File Offset: 0x0001322B
			public unsafe static RenderFunc<RenderGraph.ProfilingScopePassData> __9__62_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__62_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderFunc<RenderGraph.ProfilingScopePassData>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraph.ObjectCompilerGeneratedNPrivateSealedObRe1PrRe1PrUnique.NativeFieldInfoPtr___9__62_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000324 RID: 804
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000325 RID: 805
			private static readonly IntPtr NativeFieldInfoPtr___9__61_0;

			// Token: 0x04000326 RID: 806
			private static readonly IntPtr NativeFieldInfoPtr___9__62_0;

			// Token: 0x04000327 RID: 807
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000328 RID: 808
			private static readonly IntPtr NativeMethodInfoPtr__BeginProfilingSampler_b__61_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0;

			// Token: 0x04000329 RID: 809
			private static readonly IntPtr NativeMethodInfoPtr__EndProfilingSampler_b__62_0_Internal_Void_ProfilingScopePassData_RenderGraphContext_0;
		}

		// Token: 0x0200004E RID: 78
		private sealed class MethodInfoStoreGeneric_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_ProfilingSampler_0<PassData>
		{
			// Token: 0x0400032A RID: 810
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraph.NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_ProfilingSampler_0, Il2CppClassPointerStore<RenderGraph>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<PassData>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_0<PassData>
		{
			// Token: 0x0400032B RID: 811
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraph.NativeMethodInfoPtr_AddRenderPass_Public_RenderGraphBuilder_String_byref_PassData_0, Il2CppClassPointerStore<RenderGraph>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<PassData>.NativeClassPtr)) }))));
		}
	}
}
