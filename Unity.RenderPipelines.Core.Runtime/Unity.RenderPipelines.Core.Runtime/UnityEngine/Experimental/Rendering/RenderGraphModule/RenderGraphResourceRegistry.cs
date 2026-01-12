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
	// Token: 0x02000068 RID: 104
	public class RenderGraphResourceRegistry : Object
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001BAD0 File Offset: 0x00019CD0
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001BB18 File Offset: 0x00019D18
		public unsafe static RenderGraphResourceRegistry current
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926832, XrefRangeEnd = 926834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_get_current_Internal_Static_get_RenderGraphResourceRegistry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926834, XrefRangeEnd = 926838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_set_current_Internal_Static_set_Void_RenderGraphResourceRegistry_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001BB64 File Offset: 0x00019D64
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 926863, RefRangeEnd = 926868, XrefRangeStart = 926838, XrefRangeEnd = 926863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RTHandle GetTexture([In] ref TextureHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTexture_Internal_RTHandle_byref_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001BBD0 File Offset: 0x00019DD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926876, RefRangeEnd = 926878, XrefRangeStart = 926868, XrefRangeEnd = 926876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TextureNeedsFallback([In] ref TextureHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_TextureNeedsFallback_Internal_Boolean_byref_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001BC34 File Offset: 0x00019E34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926887, RefRangeEnd = 926888, XrefRangeStart = 926878, XrefRangeEnd = 926887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererList GetRendererList([In] ref RendererListHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRendererList_Internal_RendererList_byref_RendererListHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001BC98 File Offset: 0x00019E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 926907, RefRangeEnd = 926908, XrefRangeStart = 926888, XrefRangeEnd = 926907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBuffer GetComputeBuffer([In] ref ComputeBufferHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBuffer_Internal_ComputeBuffer_byref_ComputeBufferHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr3) : null;
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001BD04 File Offset: 0x00019F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926908, XrefRangeEnd = 926933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphResourceRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001BD50 File Offset: 0x00019F50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927003, RefRangeEnd = 927004, XrefRangeStart = 926933, XrefRangeEnd = 927003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphResourceRegistry(RenderGraphDebugParams renderGraphDebug, RenderGraphLogger frameInformationLogger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderGraphDebug);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(frameInformationLogger);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphDebugParams_RenderGraphLogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001BDCC File Offset: 0x00019FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927030, RefRangeEnd = 927031, XrefRangeStart = 927004, XrefRangeEnd = 927030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginRenderGraph(int executionCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref executionCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_BeginRenderGraph_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001BE20 File Offset: 0x0001A020
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 927042, RefRangeEnd = 927044, XrefRangeStart = 927031, XrefRangeEnd = 927042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginExecute(int currentFrameIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentFrameIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_BeginExecute_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001BE74 File Offset: 0x0001A074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927044, XrefRangeEnd = 927048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndExecute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_EndExecute_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001BEB8 File Offset: 0x0001A0B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927048, XrefRangeEnd = 927052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckHandleValidity([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CheckHandleValidity_Private_Void_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001BF10 File Offset: 0x0001A110
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 927053, RefRangeEnd = 927062, XrefRangeStart = 927052, XrefRangeEnd = 927053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckHandleValidity(RenderGraphResourceType type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CheckHandleValidity_Private_Void_RenderGraphResourceType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001BF78 File Offset: 0x0001A178
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 927077, RefRangeEnd = 927084, XrefRangeStart = 927062, XrefRangeEnd = 927077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncrementWriteCount([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IncrementWriteCount_Internal_Void_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001BFD0 File Offset: 0x0001A1D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927084, XrefRangeEnd = 927099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRenderGraphResourceName([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001C030 File Offset: 0x0001A230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927105, RefRangeEnd = 927106, XrefRangeStart = 927099, XrefRangeEnd = 927105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetRenderGraphResourceName(RenderGraphResourceType type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_RenderGraphResourceType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001C0A0 File Offset: 0x0001A2A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 927119, RefRangeEnd = 927123, XrefRangeStart = 927106, XrefRangeEnd = 927119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRenderGraphResourceImported([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001C104 File Offset: 0x0001A304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927124, RefRangeEnd = 927125, XrefRangeStart = 927123, XrefRangeEnd = 927124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRenderGraphResourceShared(RenderGraphResourceType type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceShared_Internal_Boolean_RenderGraphResourceType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001C17C File Offset: 0x0001A37C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927140, RefRangeEnd = 927141, XrefRangeStart = 927125, XrefRangeEnd = 927140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsGraphicsResourceCreated([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IsGraphicsResourceCreated_Internal_Boolean_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001C1E0 File Offset: 0x0001A3E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927149, RefRangeEnd = 927150, XrefRangeStart = 927141, XrefRangeEnd = 927149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRendererListCreated([In] ref RendererListHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRendererListCreated_Internal_Boolean_byref_RendererListHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001C244 File Offset: 0x0001A444
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927154, RefRangeEnd = 927155, XrefRangeStart = 927150, XrefRangeEnd = 927154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRenderGraphResourceImported(RenderGraphResourceType type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_RenderGraphResourceType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001C2BC File Offset: 0x0001A4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927155, XrefRangeEnd = 927168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetRenderGraphResourceTransientIndex([In] ref ResourceHandle res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceTransientIndex_Internal_Int32_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001C320 File Offset: 0x0001A520
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927173, RefRangeEnd = 927174, XrefRangeStart = 927168, XrefRangeEnd = 927173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ImportTexture(RTHandle rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportTexture_Internal_TextureHandle_RTHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001C388 File Offset: 0x0001A588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927187, RefRangeEnd = 927188, XrefRangeStart = 927174, XrefRangeEnd = 927187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateSharedTexture([In] ref TextureDesc desc, bool explicitRelease)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateSharedTexture_Internal_TextureHandle_byref_TextureDesc_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001C404 File Offset: 0x0001A604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927209, RefRangeEnd = 927210, XrefRangeStart = 927188, XrefRangeEnd = 927209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseSharedTexture(TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleaseSharedTexture_Internal_Void_TextureHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001C458 File Offset: 0x0001A658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927224, RefRangeEnd = 927225, XrefRangeStart = 927210, XrefRangeEnd = 927224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ImportBackbuffer(RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportBackbuffer_Internal_TextureHandle_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001C4BC File Offset: 0x0001A6BC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 927230, RefRangeEnd = 927235, XrefRangeStart = 927225, XrefRangeEnd = 927230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateTexture([In] ref TextureDesc desc, int transientPassIndex = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transientPassIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateTexture_Internal_TextureHandle_byref_TextureDesc_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001C538 File Offset: 0x0001A738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927236, RefRangeEnd = 927237, XrefRangeStart = 927235, XrefRangeEnd = 927236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTextureResourceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResourceCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001C588 File Offset: 0x0001A788
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 927247, RefRangeEnd = 927255, XrefRangeStart = 927237, XrefRangeEnd = 927247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureResource GetTextureResource([In] ref ResourceHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResource_Private_TextureResource_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextureResource>(intPtr3) : null;
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 927266, RefRangeEnd = 927270, XrefRangeStart = 927255, XrefRangeEnd = 927266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc GetTextureResourceDesc([In] ref ResourceHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResourceDesc_Internal_TextureDesc_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TextureDesc(intPtr);
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001C654 File Offset: 0x0001A854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927270, XrefRangeEnd = 927272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceTextureClear([In] ref ResourceHandle handle, Color clearColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ForceTextureClear_Internal_Void_byref_ResourceHandle_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001C6BC File Offset: 0x0001A8BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927277, RefRangeEnd = 927278, XrefRangeStart = 927272, XrefRangeEnd = 927277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListHandle CreateRendererList([In] ref RendererListDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateRendererList_Internal_RendererListHandle_byref_RendererListDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001C724 File Offset: 0x0001A924
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927287, RefRangeEnd = 927288, XrefRangeStart = 927278, XrefRangeEnd = 927287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle ImportComputeBuffer(ComputeBuffer computeBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportComputeBuffer_Internal_ComputeBufferHandle_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001C78C File Offset: 0x0001A98C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 927297, RefRangeEnd = 927301, XrefRangeStart = 927288, XrefRangeEnd = 927297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle CreateComputeBuffer([In] ref ComputeBufferDesc desc, int transientPassIndex = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transientPassIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateComputeBuffer_Internal_ComputeBufferHandle_byref_ComputeBufferDesc_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001C808 File Offset: 0x0001AA08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 927312, RefRangeEnd = 927314, XrefRangeStart = 927301, XrefRangeEnd = 927312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferDesc GetComputeBufferResourceDesc([In] ref ResourceHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResourceDesc_Internal_ComputeBufferDesc_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ComputeBufferDesc(intPtr);
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001C868 File Offset: 0x0001AA68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927315, RefRangeEnd = 927316, XrefRangeStart = 927314, XrefRangeEnd = 927315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetComputeBufferResourceCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResourceCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001C8B8 File Offset: 0x0001AAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927316, XrefRangeEnd = 927326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferResource GetComputeBufferResource([In] ref ResourceHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResource_Private_ComputeBufferResource_byref_ResourceHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComputeBufferResource>(intPtr3) : null;
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001C924 File Offset: 0x0001AB24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927329, RefRangeEnd = 927330, XrefRangeStart = 927326, XrefRangeEnd = 927329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSharedResourceLastFrameIndex(int type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_UpdateSharedResourceLastFrameIndex_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001C98C File Offset: 0x0001AB8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927330, XrefRangeEnd = 927335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ManageSharedRenderGraphResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ManageSharedRenderGraphResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001C9D0 File Offset: 0x0001ABD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927338, RefRangeEnd = 927339, XrefRangeStart = 927335, XrefRangeEnd = 927338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreatePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreatePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001CA50 File Offset: 0x0001AC50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927339, XrefRangeEnd = 927355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(res);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001CAC4 File Offset: 0x0001ACC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 927358, RefRangeEnd = 927360, XrefRangeStart = 927355, XrefRangeEnd = 927358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleasePooledResource(RenderGraphContext rgContext, int type, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleasePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001CB44 File Offset: 0x0001AD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927360, XrefRangeEnd = 927375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseTextureCallback(RenderGraphContext rgContext, IRenderGraphResource res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(res);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleaseTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001CBB8 File Offset: 0x0001ADB8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateTextureDesc([In] ref TextureDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateTextureDesc_Private_Void_byref_TextureDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001CC14 File Offset: 0x0001AE14
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateRendererListDesc([In] ref RendererListDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateRendererListDesc_Private_Void_byref_RendererListDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0001CC70 File Offset: 0x0001AE70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateComputeBufferDesc([In] ref ComputeBufferDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateComputeBufferDesc_Private_Void_byref_ComputeBufferDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001CCCC File Offset: 0x0001AECC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 927403, RefRangeEnd = 927406, XrefRangeStart = 927375, XrefRangeEnd = 927403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRendererLists(List<RendererListHandle> rendererLists, ScriptableRenderContext context, bool manualDispatch = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rendererLists);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref manualDispatch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateRendererLists_Internal_Void_List_1_RendererListHandle_ScriptableRenderContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0001CD4C File Offset: 0x0001AF4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927414, RefRangeEnd = 927415, XrefRangeStart = 927406, XrefRangeEnd = 927414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(bool onException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onException;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0001CDA0 File Offset: 0x0001AFA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927415, RefRangeEnd = 927416, XrefRangeStart = 927415, XrefRangeEnd = 927415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PurgeUnusedGraphicsResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927425, RefRangeEnd = 927426, XrefRangeStart = 927416, XrefRangeEnd = 927425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0001CE28 File Offset: 0x0001B028
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927432, RefRangeEnd = 927433, XrefRangeStart = 927426, XrefRangeEnd = 927432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushLogs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_FlushLogs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0001CE6C File Offset: 0x0001B06C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927448, RefRangeEnd = 927449, XrefRangeStart = 927433, XrefRangeEnd = 927448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.NativeMethodInfoPtr_LogResources_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0001CEB0 File Offset: 0x0001B0B0
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphResourceRegistry()
		{
			Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphResourceRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr);
			RenderGraphResourceRegistry.NativeFieldInfoPtr_kSharedResourceLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "kSharedResourceLifetime");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_CurrentRegistry");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_RenderGraphResources");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RendererListResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_RendererListResources");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphDebug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_RenderGraphDebug");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ResourceLogger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_ResourceLogger");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_FrameInformationLogger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_FrameInformationLogger");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_CurrentFrameIndex");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ExecutionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_ExecutionCount");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentBackbuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_CurrentBackbuffer");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_kInitialRendererListCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "kInitialRendererListCount");
			RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ActiveRendererLists = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "m_ActiveRendererLists");
			RenderGraphResourceRegistry.NativeMethodInfoPtr_get_current_Internal_Static_get_RenderGraphResourceRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663833);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_set_current_Internal_Static_set_Void_RenderGraphResourceRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663834);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTexture_Internal_RTHandle_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663835);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_TextureNeedsFallback_Internal_Boolean_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663836);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRendererList_Internal_RendererList_byref_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663837);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBuffer_Internal_ComputeBuffer_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663838);
			RenderGraphResourceRegistry.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663839);
			RenderGraphResourceRegistry.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphDebugParams_RenderGraphLogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663840);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_BeginRenderGraph_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663841);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_BeginExecute_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663842);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_EndExecute_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663843);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CheckHandleValidity_Private_Void_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663844);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CheckHandleValidity_Private_Void_RenderGraphResourceType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663845);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IncrementWriteCount_Internal_Void_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663846);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663847);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_RenderGraphResourceType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663848);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663849);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceShared_Internal_Boolean_RenderGraphResourceType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663850);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IsGraphicsResourceCreated_Internal_Boolean_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663851);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRendererListCreated_Internal_Boolean_byref_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663852);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_RenderGraphResourceType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663853);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetRenderGraphResourceTransientIndex_Internal_Int32_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663854);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportTexture_Internal_TextureHandle_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663855);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateSharedTexture_Internal_TextureHandle_byref_TextureDesc_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663856);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleaseSharedTexture_Internal_Void_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663857);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportBackbuffer_Internal_TextureHandle_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663858);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateTexture_Internal_TextureHandle_byref_TextureDesc_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663859);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResourceCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663860);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResource_Private_TextureResource_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663861);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetTextureResourceDesc_Internal_TextureDesc_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663862);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ForceTextureClear_Internal_Void_byref_ResourceHandle_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663863);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateRendererList_Internal_RendererListHandle_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663864);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ImportComputeBuffer_Internal_ComputeBufferHandle_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663865);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateComputeBuffer_Internal_ComputeBufferHandle_byref_ComputeBufferDesc_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663866);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResourceDesc_Internal_ComputeBufferDesc_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663867);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResourceCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663868);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_GetComputeBufferResource_Private_ComputeBufferResource_byref_ResourceHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663869);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_UpdateSharedResourceLastFrameIndex_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663870);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ManageSharedRenderGraphResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663871);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreatePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663872);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663873);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleasePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663874);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ReleaseTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663875);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateTextureDesc_Private_Void_byref_TextureDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663876);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateRendererListDesc_Private_Void_byref_RendererListDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663877);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_ValidateComputeBufferDesc_Private_Void_byref_ComputeBufferDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663878);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_CreateRendererLists_Internal_Void_List_1_RendererListHandle_ScriptableRenderContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663879);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663880);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663881);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663882);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_FlushLogs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663883);
			RenderGraphResourceRegistry.NativeMethodInfoPtr_LogResources_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, 100663884);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphResourceRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001D3E0 File Offset: 0x0001B5E0
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001D3FE File Offset: 0x0001B5FE
		public unsafe static int kSharedResourceLifetime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_kSharedResourceLifetime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_kSharedResourceLifetime, (void*)(&value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001D410 File Offset: 0x0001B610
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001D43B File Offset: 0x0001B63B
		public unsafe static RenderGraphResourceRegistry m_CurrentRegistry
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentRegistry, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentRegistry, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001D450 File Offset: 0x0001B650
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001D484 File Offset: 0x0001B684
		public unsafe Il2CppReferenceArray<RenderGraphResourceRegistry.RenderGraphResourcesData> m_RenderGraphResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RenderGraphResourceRegistry.RenderGraphResourcesData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001D4AC File Offset: 0x0001B6AC
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
		public unsafe DynamicArray<RendererListResource> m_RendererListResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RendererListResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicArray<RendererListResource>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RendererListResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001D508 File Offset: 0x0001B708
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x0001D53C File Offset: 0x0001B73C
		public unsafe RenderGraphDebugParams m_RenderGraphDebug
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphDebug);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphDebugParams>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_RenderGraphDebug), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001D564 File Offset: 0x0001B764
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x0001D598 File Offset: 0x0001B798
		public unsafe RenderGraphLogger m_ResourceLogger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ResourceLogger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphLogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ResourceLogger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001D5C0 File Offset: 0x0001B7C0
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		public unsafe RenderGraphLogger m_FrameInformationLogger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_FrameInformationLogger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphLogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_FrameInformationLogger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001D61C File Offset: 0x0001B81C
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0001D644 File Offset: 0x0001B844
		public unsafe int m_CurrentFrameIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentFrameIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentFrameIndex)) = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001D668 File Offset: 0x0001B868
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0001D690 File Offset: 0x0001B890
		public unsafe int m_ExecutionCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ExecutionCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ExecutionCount)) = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001D6B4 File Offset: 0x0001B8B4
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001D6E8 File Offset: 0x0001B8E8
		public unsafe RTHandle m_CurrentBackbuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentBackbuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_CurrentBackbuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001D710 File Offset: 0x0001B910
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0001D72E File Offset: 0x0001B92E
		public unsafe static int kInitialRendererListCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_kInitialRendererListCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraphResourceRegistry.NativeFieldInfoPtr_kInitialRendererListCount, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001D740 File Offset: 0x0001B940
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0001D774 File Offset: 0x0001B974
		public unsafe List<RendererList> m_ActiveRendererLists
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ActiveRendererLists);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RendererList>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.NativeFieldInfoPtr_m_ActiveRendererLists), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeFieldInfoPtr_kSharedResourceLifetime;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentRegistry;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraphResources;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererListResources;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraphDebug;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeFieldInfoPtr_m_ResourceLogger;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameInformationLogger;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFrameIndex;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecutionCount;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentBackbuffer;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeFieldInfoPtr_kInitialRendererListCount;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveRendererLists;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_get_current_Internal_Static_get_RenderGraphResourceRegistry_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_set_current_Internal_Static_set_Void_RenderGraphResourceRegistry_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Internal_RTHandle_byref_TextureHandle_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_TextureNeedsFallback_Internal_Boolean_byref_TextureHandle_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_GetRendererList_Internal_RendererList_byref_RendererListHandle_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_GetComputeBuffer_Internal_ComputeBuffer_byref_ComputeBufferHandle_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphDebugParams_RenderGraphLogger_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_BeginRenderGraph_Internal_Void_Int32_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_BeginExecute_Internal_Void_Int32_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_EndExecute_Internal_Void_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_CheckHandleValidity_Private_Void_byref_ResourceHandle_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_CheckHandleValidity_Private_Void_RenderGraphResourceType_Int32_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_IncrementWriteCount_Internal_Void_byref_ResourceHandle_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_byref_ResourceHandle_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderGraphResourceName_Internal_String_RenderGraphResourceType_Int32_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_byref_ResourceHandle_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_IsRenderGraphResourceShared_Internal_Boolean_RenderGraphResourceType_Int32_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_IsGraphicsResourceCreated_Internal_Boolean_byref_ResourceHandle_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_IsRendererListCreated_Internal_Boolean_byref_RendererListHandle_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_IsRenderGraphResourceImported_Internal_Boolean_RenderGraphResourceType_Int32_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderGraphResourceTransientIndex_Internal_Int32_byref_ResourceHandle_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_ImportTexture_Internal_TextureHandle_RTHandle_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_CreateSharedTexture_Internal_TextureHandle_byref_TextureDesc_Boolean_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseSharedTexture_Internal_Void_TextureHandle_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_ImportBackbuffer_Internal_TextureHandle_RenderTargetIdentifier_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_CreateTexture_Internal_TextureHandle_byref_TextureDesc_Int32_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureResourceCount_Internal_Int32_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureResource_Private_TextureResource_byref_ResourceHandle_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureResourceDesc_Internal_TextureDesc_byref_ResourceHandle_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_ForceTextureClear_Internal_Void_byref_ResourceHandle_Color_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererList_Internal_RendererListHandle_byref_RendererListDesc_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_ImportComputeBuffer_Internal_ComputeBufferHandle_ComputeBuffer_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_CreateComputeBuffer_Internal_ComputeBufferHandle_byref_ComputeBufferDesc_Int32_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_GetComputeBufferResourceDesc_Internal_ComputeBufferDesc_byref_ResourceHandle_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_GetComputeBufferResourceCount_Internal_Int32_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_GetComputeBufferResource_Private_ComputeBufferResource_byref_ResourceHandle_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSharedResourceLastFrameIndex_Internal_Void_Int32_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_ManageSharedRenderGraphResources_Private_Void_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_CreatePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_CreateTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePooledResource_Internal_Void_RenderGraphContext_Int32_Int32_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseTextureCallback_Private_Void_RenderGraphContext_IRenderGraphResource_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTextureDesc_Private_Void_byref_TextureDesc_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_ValidateRendererListDesc_Private_Void_byref_RendererListDesc_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_ValidateComputeBufferDesc_Private_Void_byref_ComputeBufferDesc_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_CreateRendererLists_Internal_Void_List_1_RendererListHandle_ScriptableRenderContext_Boolean_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_Boolean_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Internal_Void_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_FlushLogs_Internal_Void_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_LogResources_Private_Void_0;

		// Token: 0x02000069 RID: 105
		public sealed class ResourceCallback : MulticastDelegate
		{
			// Token: 0x0600062D RID: 1581 RVA: 0x0001D79C File Offset: 0x0001B99C
			[CallerCount(77)]
			[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062E RID: 1582 RVA: 0x0001D814 File Offset: 0x0001BA14
			[CallerCount(0)]
			public unsafe void Invoke(RenderGraphContext rgContext, IRenderGraphResource res)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(res);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraphContext_IRenderGraphResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062F RID: 1583 RVA: 0x0001D888 File Offset: 0x0001BA88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(RenderGraphContext rgContext, IRenderGraphResource res, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rgContext);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(res);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraphContext_IRenderGraphResource_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000630 RID: 1584 RVA: 0x0001D940 File Offset: 0x0001BB40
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000631 RID: 1585 RVA: 0x0001D99C File Offset: 0x0001BB9C
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceCallback()
			{
				Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "ResourceCallback");
				RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr, 100663885);
				RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraphContext_IRenderGraphResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr, 100663886);
				RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraphContext_IRenderGraphResource_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr, 100663887);
				RenderGraphResourceRegistry.ResourceCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.ResourceCallback>.NativeClassPtr, 100663888);
			}

			// Token: 0x06000632 RID: 1586 RVA: 0x00010B99 File Offset: 0x0000ED99
			public ResourceCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000633 RID: 1587 RVA: 0x0001DA0D File Offset: 0x0001BC0D
			public static implicit operator RenderGraphResourceRegistry.ResourceCallback(Action<RenderGraphContext, IRenderGraphResource> A_0)
			{
				return DelegateSupport.ConvertDelegate<RenderGraphResourceRegistry.ResourceCallback>(A_0);
			}

			// Token: 0x06000634 RID: 1588 RVA: 0x0001DA15 File Offset: 0x0001BC15
			public static RenderGraphResourceRegistry.ResourceCallback operator +(RenderGraphResourceRegistry.ResourceCallback A_0, RenderGraphResourceRegistry.ResourceCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<RenderGraphResourceRegistry.ResourceCallback>();
			}

			// Token: 0x06000635 RID: 1589 RVA: 0x0001DA23 File Offset: 0x0001BC23
			public static RenderGraphResourceRegistry.ResourceCallback operator -(RenderGraphResourceRegistry.ResourceCallback A_0, RenderGraphResourceRegistry.ResourceCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<RenderGraphResourceRegistry.ResourceCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400045A RID: 1114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400045B RID: 1115
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RenderGraphContext_IRenderGraphResource_0;

			// Token: 0x0400045C RID: 1116
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_RenderGraphContext_IRenderGraphResource_AsyncCallback_Object_0;

			// Token: 0x0400045D RID: 1117
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200006A RID: 106
		public class RenderGraphResourcesData : Object
		{
			// Token: 0x06000636 RID: 1590 RVA: 0x0001DA34 File Offset: 0x0001BC34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926785, XrefRangeEnd = 926789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear(bool onException, int frameIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref onException;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_Clear_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000637 RID: 1591 RVA: 0x0001DA9C File Offset: 0x0001BC9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926789, XrefRangeEnd = 926793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Cleanup()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000638 RID: 1592 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926793, XrefRangeEnd = 926794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PurgeUnusedGraphicsResources(int frameIndex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref frameIndex;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x0001DB34 File Offset: 0x0001BD34
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 926817, RefRangeEnd = 926823, XrefRangeStart = 926794, XrefRangeEnd = 926817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int AddNewRenderGraphResource<ResType>(out ResType outRes, bool pooledResource = true) where ResType : IRenderGraphResource, new()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr2;
					if (!typeof(ResType).IsValueType)
					{
						intPtr = 0;
						intPtr2 = &intPtr;
					}
					else
					{
						intPtr2 = ref outRes;
					}
					ptr2 = intPtr2;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pooledResource;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.RenderGraphResourcesData.MethodInfoStoreGeneric_AddNewRenderGraphResource_Public_Int32_byref_ResType_Boolean_0<ResType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				if (!typeof(ResType).IsValueType)
				{
					IntPtr intPtr5 = intPtr;
					outRes = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<ResType>(intPtr5, false, false));
				}
				return *IL2CPP.il2cpp_object_unbox(intPtr3);
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x0001DBFC File Offset: 0x0001BDFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926823, XrefRangeEnd = 926832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderGraphResourcesData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x0001DC48 File Offset: 0x0001BE48
			// Note: this type is marked as 'beforefieldinit'.
			static RenderGraphResourcesData()
			{
				Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphResourceRegistry>.NativeClassPtr, "RenderGraphResourcesData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr);
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_resourceArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, "resourceArray");
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_sharedResourcesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, "sharedResourcesCount");
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, "pool");
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_createResourceCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, "createResourceCallback");
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_releaseResourceCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, "releaseResourceCallback");
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_Clear_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, 100663889);
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, 100663890);
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, 100663891);
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_AddNewRenderGraphResource_Public_Int32_byref_ResType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, 100663892);
				RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr, 100663893);
			}

			// Token: 0x0600063C RID: 1596 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public RenderGraphResourcesData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001DD3C File Offset: 0x0001BF3C
			// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001DD70 File Offset: 0x0001BF70
			public unsafe DynamicArray<IRenderGraphResource> resourceArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_resourceArray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicArray<IRenderGraphResource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_resourceArray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001DD98 File Offset: 0x0001BF98
			// (set) Token: 0x06000640 RID: 1600 RVA: 0x0001DDC0 File Offset: 0x0001BFC0
			public unsafe int sharedResourcesCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_sharedResourcesCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_sharedResourcesCount)) = value;
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x06000641 RID: 1601 RVA: 0x0001DDE4 File Offset: 0x0001BFE4
			// (set) Token: 0x06000642 RID: 1602 RVA: 0x0001DE18 File Offset: 0x0001C018
			public unsafe IRenderGraphResourcePool pool
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_pool);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRenderGraphResourcePool>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_pool), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CA RID: 458
			// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001DE40 File Offset: 0x0001C040
			// (set) Token: 0x06000644 RID: 1604 RVA: 0x0001DE74 File Offset: 0x0001C074
			public unsafe RenderGraphResourceRegistry.ResourceCallback createResourceCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_createResourceCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry.ResourceCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_createResourceCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CB RID: 459
			// (get) Token: 0x06000645 RID: 1605 RVA: 0x0001DE9C File Offset: 0x0001C09C
			// (set) Token: 0x06000646 RID: 1606 RVA: 0x0001DED0 File Offset: 0x0001C0D0
			public unsafe RenderGraphResourceRegistry.ResourceCallback releaseResourceCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_releaseResourceCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry.ResourceCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeFieldInfoPtr_releaseResourceCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400045E RID: 1118
			private static readonly IntPtr NativeFieldInfoPtr_resourceArray;

			// Token: 0x0400045F RID: 1119
			private static readonly IntPtr NativeFieldInfoPtr_sharedResourcesCount;

			// Token: 0x04000460 RID: 1120
			private static readonly IntPtr NativeFieldInfoPtr_pool;

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_createResourceCallback;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeFieldInfoPtr_releaseResourceCallback;

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_Boolean_Int32_0;

			// Token: 0x04000464 RID: 1124
			private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

			// Token: 0x04000465 RID: 1125
			private static readonly IntPtr NativeMethodInfoPtr_PurgeUnusedGraphicsResources_Public_Void_Int32_0;

			// Token: 0x04000466 RID: 1126
			private static readonly IntPtr NativeMethodInfoPtr_AddNewRenderGraphResource_Public_Int32_byref_ResType_Boolean_0;

			// Token: 0x04000467 RID: 1127
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200006B RID: 107
			private sealed class MethodInfoStoreGeneric_AddNewRenderGraphResource_Public_Int32_byref_ResType_Boolean_0<ResType>
			{
				// Token: 0x04000468 RID: 1128
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphResourceRegistry.RenderGraphResourcesData.NativeMethodInfoPtr_AddNewRenderGraphResource_Public_Int32_byref_ResType_Boolean_0, Il2CppClassPointerStore<RenderGraphResourceRegistry.RenderGraphResourcesData>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<ResType>.NativeClassPtr)) }))));
			}
		}
	}
}
