using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine.Rendering;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000044 RID: 68
	public class Utility : Object
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x00009154 File Offset: 0x00007354
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162034, RefRangeEnd = 1162035, XrefRangeStart = 1162029, XrefRangeEnd = 1162034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVectorArray<T>(MaterialPropertyBlock props, int name, NativeSlice<T> vector4s) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vector4s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.MethodInfoStoreGeneric_SetVectorArray_Public_Static_Void_MaterialPropertyBlock_Int32_NativeSlice_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000091CC File Offset: 0x000073CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162035, XrefRangeEnd = 1162048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_GraphicsResourcesRecreate(Action<bool> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_add_GraphicsResourcesRecreate_Public_Static_add_Void_Action_1_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00009218 File Offset: 0x00007418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162048, XrefRangeEnd = 1162061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_GraphicsResourcesRecreate(Action<bool> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_remove_GraphicsResourcesRecreate_Public_Static_rem_Void_Action_1_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00009264 File Offset: 0x00007464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162061, XrefRangeEnd = 1162072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_EngineUpdate(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_add_EngineUpdate_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000092B0 File Offset: 0x000074B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162072, XrefRangeEnd = 1162083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_EngineUpdate(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_remove_EngineUpdate_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000092FC File Offset: 0x000074FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162083, XrefRangeEnd = 1162094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_FlushPendingResources(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_add_FlushPendingResources_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00009348 File Offset: 0x00007548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162094, XrefRangeEnd = 1162105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_FlushPendingResources(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_remove_FlushPendingResources_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00009394 File Offset: 0x00007594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162105, XrefRangeEnd = 1162118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_RegisterIntermediateRenderers(Action<Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_add_RegisterIntermediateRenderers_Public_Static_add_Void_Action_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000093E0 File Offset: 0x000075E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162118, XrefRangeEnd = 1162131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_RegisterIntermediateRenderers(Action<Camera> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_remove_RegisterIntermediateRenderers_Public_Static_rem_Void_Action_1_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000942C File Offset: 0x0000762C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162131, XrefRangeEnd = 1162144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_RenderNodeExecute(Action<IntPtr> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_add_RenderNodeExecute_Public_Static_add_Void_Action_1_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00009478 File Offset: 0x00007678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162144, XrefRangeEnd = 1162157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_RenderNodeExecute(Action<IntPtr> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_remove_RenderNodeExecute_Public_Static_rem_Void_Action_1_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000094C4 File Offset: 0x000076C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162157, XrefRangeEnd = 1162161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseGraphicsResourcesRecreate(bool recreate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recreate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseGraphicsResourcesRecreate_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000950C File Offset: 0x0000770C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162161, XrefRangeEnd = 1162167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseEngineUpdate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseEngineUpdate_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00009540 File Offset: 0x00007740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162167, XrefRangeEnd = 1162171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseFlushPendingResources()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseFlushPendingResources_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009574 File Offset: 0x00007774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162171, XrefRangeEnd = 1162175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseRegisterIntermediateRenderers(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseRegisterIntermediateRenderers_Internal_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000095C0 File Offset: 0x000077C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162175, XrefRangeEnd = 1162179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseRenderNodeAdd(IntPtr userData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseRenderNodeAdd_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00009608 File Offset: 0x00007808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162179, XrefRangeEnd = 1162183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseRenderNodeExecute(IntPtr userData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseRenderNodeExecute_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009650 File Offset: 0x00007850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162183, XrefRangeEnd = 1162187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RaiseRenderNodeCleanup(IntPtr userData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userData;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RaiseRenderNodeCleanup_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009698 File Offset: 0x00007898
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162189, RefRangeEnd = 1162190, XrefRangeStart = 1162187, XrefRangeEnd = 1162189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr AllocateBuffer(int elementCount, int elementStride, bool vertexBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref elementCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elementStride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_AllocateBuffer_Private_Static_IntPtr_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00009714 File Offset: 0x00007914
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162192, RefRangeEnd = 1162194, XrefRangeStart = 1162190, XrefRangeEnd = 1162192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeBuffer(IntPtr buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_FreeBuffer_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000975C File Offset: 0x0000795C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162196, RefRangeEnd = 1162198, XrefRangeStart = 1162194, XrefRangeEnd = 1162196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateBufferRanges(IntPtr buffer, IntPtr ranges, int rangeCount, int writeRangeStart, int writeRangeEnd)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ranges;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeRangeStart;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeRangeEnd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_UpdateBufferRanges_Private_Static_Void_IntPtr_IntPtr_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000097F0 File Offset: 0x000079F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162200, RefRangeEnd = 1162201, XrefRangeStart = 1162198, XrefRangeEnd = 1162200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVectorArray(MaterialPropertyBlock props, int name, IntPtr vector4s, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vector4s;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SetVectorArray_Private_Static_Void_MaterialPropertyBlock_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00009874 File Offset: 0x00007A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162203, RefRangeEnd = 1162204, XrefRangeStart = 1162201, XrefRangeEnd = 1162203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetVertexDeclaration(Il2CppStructArray<VertexAttributeDescriptor> vertexAttributes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(vertexAttributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_GetVertexDeclaration_Public_Static_IntPtr_Il2CppStructArray_1_VertexAttributeDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000098CC File Offset: 0x00007ACC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162209, RefRangeEnd = 1162210, XrefRangeStart = 1162204, XrefRangeEnd = 1162209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterIntermediateRenderer(Camera camera, Material material, Matrix4x4 transform, Bounds aabb, int renderLayer, int shadowCasting, bool receiveShadows, int sameDistanceSortPriority, ulong sceneCullingMask, int rendererCallbackFlags, IntPtr userData, int userDataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transform;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aabb;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderLayer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowCasting;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sameDistanceSortPriority;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sceneCullingMask;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rendererCallbackFlags;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userData;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userDataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RegisterIntermediateRenderer_Public_Static_Void_Camera_Material_Matrix4x4_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000099F0 File Offset: 0x00007BF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162212, RefRangeEnd = 1162213, XrefRangeStart = 1162210, XrefRangeEnd = 1162212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawRanges(IntPtr ib, IntPtr* vertexStreams, int streamCount, IntPtr ranges, int rangeCount, IntPtr vertexDecl)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ib;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertexStreams);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref streamCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ranges;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexDecl;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_DrawRanges_Public_Static_Void_IntPtr_ptr_IntPtr_Int32_IntPtr_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00009A9C File Offset: 0x00007C9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1162215, RefRangeEnd = 1162219, XrefRangeStart = 1162213, XrefRangeEnd = 1162215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPropertyBlock(MaterialPropertyBlock props)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SetPropertyBlock_Public_Static_Void_MaterialPropertyBlock_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00009AE8 File Offset: 0x00007CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162224, RefRangeEnd = 1162225, XrefRangeStart = 1162219, XrefRangeEnd = 1162224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScissorRect(RectInt scissorRect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scissorRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SetScissorRect_Public_Static_Void_RectInt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00009B30 File Offset: 0x00007D30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162227, RefRangeEnd = 1162229, XrefRangeStart = 1162225, XrefRangeEnd = 1162227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableScissor()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_DisableScissor_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00009B64 File Offset: 0x00007D64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162234, RefRangeEnd = 1162235, XrefRangeStart = 1162229, XrefRangeEnd = 1162234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateStencilState(StencilState stencilState)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stencilState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_CreateStencilState_Public_Static_IntPtr_StencilState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00009BB8 File Offset: 0x00007DB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162237, RefRangeEnd = 1162238, XrefRangeStart = 1162235, XrefRangeEnd = 1162237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetStencilState(IntPtr stencilState, int stencilRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stencilState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SetStencilState_Public_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00009C10 File Offset: 0x00007E10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162240, RefRangeEnd = 1162242, XrefRangeStart = 1162238, XrefRangeEnd = 1162240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasMappedBufferRange()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_HasMappedBufferRange_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00009C54 File Offset: 0x00007E54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1162244, RefRangeEnd = 1162247, XrefRangeStart = 1162242, XrefRangeEnd = 1162244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint InsertCPUFence()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_InsertCPUFence_Public_Static_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00009C98 File Offset: 0x00007E98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1162249, RefRangeEnd = 1162252, XrefRangeStart = 1162247, XrefRangeEnd = 1162249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CPUFencePassed(uint fence)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_CPUFencePassed_Public_Static_Boolean_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00009CEC File Offset: 0x00007EEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162259, RefRangeEnd = 1162261, XrefRangeStart = 1162252, XrefRangeEnd = 1162259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WaitForCPUFencePassed(uint fence)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_WaitForCPUFencePassed_Public_Static_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00009D34 File Offset: 0x00007F34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162263, RefRangeEnd = 1162265, XrefRangeStart = 1162261, XrefRangeEnd = 1162263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SyncRenderThread()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SyncRenderThread_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00009D68 File Offset: 0x00007F68
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1162270, RefRangeEnd = 1162275, XrefRangeStart = 1162265, XrefRangeEnd = 1162270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RectInt GetActiveViewport()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_GetActiveViewport_Public_Static_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00009DAC File Offset: 0x00007FAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162277, RefRangeEnd = 1162278, XrefRangeStart = 1162275, XrefRangeEnd = 1162277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProfileDrawChainBegin()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_ProfileDrawChainBegin_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00009DE0 File Offset: 0x00007FE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162280, RefRangeEnd = 1162281, XrefRangeStart = 1162278, XrefRangeEnd = 1162280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProfileDrawChainEnd()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_ProfileDrawChainEnd_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00009E14 File Offset: 0x00008014
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1162283, RefRangeEnd = 1162285, XrefRangeStart = 1162281, XrefRangeEnd = 1162283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyOfUIREvents(bool subscribe)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subscribe;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_NotifyOfUIREvents_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00009E5C File Offset: 0x0000805C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1162290, RefRangeEnd = 1162291, XrefRangeStart = 1162285, XrefRangeEnd = 1162290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetUnityProjectionMatrix()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_GetUnityProjectionMatrix_Public_Static_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00009EA0 File Offset: 0x000080A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162291, XrefRangeEnd = 1162293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterIntermediateRenderer_Injected(Camera camera, Material material, ref Matrix4x4 transform, ref Bounds aabb, int renderLayer, int shadowCasting, bool receiveShadows, int sameDistanceSortPriority, ulong sceneCullingMask, int rendererCallbackFlags, IntPtr userData, int userDataSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &transform;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &aabb;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderLayer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowCasting;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sameDistanceSortPriority;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sceneCullingMask;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rendererCallbackFlags;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userData;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userDataSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_RegisterIntermediateRenderer_Injected_Private_Static_Void_Camera_Material_byref_Matrix4x4_byref_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00009FC8 File Offset: 0x000081C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162293, XrefRangeEnd = 1162295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetScissorRect_Injected(ref RectInt scissorRect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scissorRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_SetScissorRect_Injected_Private_Static_Void_byref_RectInt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000A010 File Offset: 0x00008210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162295, XrefRangeEnd = 1162297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateStencilState_Injected(ref StencilState stencilState)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &stencilState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_CreateStencilState_Injected_Private_Static_IntPtr_byref_StencilState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000A064 File Offset: 0x00008264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162297, XrefRangeEnd = 1162299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetActiveViewport_Injected(out RectInt ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_GetActiveViewport_Injected_Private_Static_Void_byref_RectInt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000A0AC File Offset: 0x000082AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162299, XrefRangeEnd = 1162301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.NativeMethodInfoPtr_GetUnityProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000A0F4 File Offset: 0x000082F4
		// Note: this type is marked as 'beforefieldinit'.
		static Utility()
		{
			Il2CppClassPointerStore<Utility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.UIElements.UIR", "Utility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utility>.NativeClassPtr);
			Utility.NativeFieldInfoPtr_GraphicsResourcesRecreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "GraphicsResourcesRecreate");
			Utility.NativeFieldInfoPtr_EngineUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "EngineUpdate");
			Utility.NativeFieldInfoPtr_FlushPendingResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "FlushPendingResources");
			Utility.NativeFieldInfoPtr_RegisterIntermediateRenderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "RegisterIntermediateRenderers");
			Utility.NativeFieldInfoPtr_RenderNodeAdd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "RenderNodeAdd");
			Utility.NativeFieldInfoPtr_RenderNodeExecute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "RenderNodeExecute");
			Utility.NativeFieldInfoPtr_RenderNodeCleanup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "RenderNodeCleanup");
			Utility.NativeFieldInfoPtr_s_MarkerRaiseEngineUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility>.NativeClassPtr, "s_MarkerRaiseEngineUpdate");
			Utility.NativeMethodInfoPtr_SetVectorArray_Public_Static_Void_MaterialPropertyBlock_Int32_NativeSlice_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663491);
			Utility.NativeMethodInfoPtr_add_GraphicsResourcesRecreate_Public_Static_add_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663492);
			Utility.NativeMethodInfoPtr_remove_GraphicsResourcesRecreate_Public_Static_rem_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663493);
			Utility.NativeMethodInfoPtr_add_EngineUpdate_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663494);
			Utility.NativeMethodInfoPtr_remove_EngineUpdate_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663495);
			Utility.NativeMethodInfoPtr_add_FlushPendingResources_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663496);
			Utility.NativeMethodInfoPtr_remove_FlushPendingResources_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663497);
			Utility.NativeMethodInfoPtr_add_RegisterIntermediateRenderers_Public_Static_add_Void_Action_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663498);
			Utility.NativeMethodInfoPtr_remove_RegisterIntermediateRenderers_Public_Static_rem_Void_Action_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663499);
			Utility.NativeMethodInfoPtr_add_RenderNodeExecute_Public_Static_add_Void_Action_1_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663500);
			Utility.NativeMethodInfoPtr_remove_RenderNodeExecute_Public_Static_rem_Void_Action_1_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663501);
			Utility.NativeMethodInfoPtr_RaiseGraphicsResourcesRecreate_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663502);
			Utility.NativeMethodInfoPtr_RaiseEngineUpdate_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663503);
			Utility.NativeMethodInfoPtr_RaiseFlushPendingResources_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663504);
			Utility.NativeMethodInfoPtr_RaiseRegisterIntermediateRenderers_Internal_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663505);
			Utility.NativeMethodInfoPtr_RaiseRenderNodeAdd_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663506);
			Utility.NativeMethodInfoPtr_RaiseRenderNodeExecute_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663507);
			Utility.NativeMethodInfoPtr_RaiseRenderNodeCleanup_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663508);
			Utility.NativeMethodInfoPtr_AllocateBuffer_Private_Static_IntPtr_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663509);
			Utility.NativeMethodInfoPtr_FreeBuffer_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663510);
			Utility.NativeMethodInfoPtr_UpdateBufferRanges_Private_Static_Void_IntPtr_IntPtr_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663511);
			Utility.NativeMethodInfoPtr_SetVectorArray_Private_Static_Void_MaterialPropertyBlock_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663512);
			Utility.NativeMethodInfoPtr_GetVertexDeclaration_Public_Static_IntPtr_Il2CppStructArray_1_VertexAttributeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663513);
			Utility.NativeMethodInfoPtr_RegisterIntermediateRenderer_Public_Static_Void_Camera_Material_Matrix4x4_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663514);
			Utility.NativeMethodInfoPtr_DrawRanges_Public_Static_Void_IntPtr_ptr_IntPtr_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663515);
			Utility.NativeMethodInfoPtr_SetPropertyBlock_Public_Static_Void_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663516);
			Utility.NativeMethodInfoPtr_SetScissorRect_Public_Static_Void_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663517);
			Utility.NativeMethodInfoPtr_DisableScissor_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663518);
			Utility.NativeMethodInfoPtr_CreateStencilState_Public_Static_IntPtr_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663519);
			Utility.NativeMethodInfoPtr_SetStencilState_Public_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663520);
			Utility.NativeMethodInfoPtr_HasMappedBufferRange_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663521);
			Utility.NativeMethodInfoPtr_InsertCPUFence_Public_Static_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663522);
			Utility.NativeMethodInfoPtr_CPUFencePassed_Public_Static_Boolean_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663523);
			Utility.NativeMethodInfoPtr_WaitForCPUFencePassed_Public_Static_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663524);
			Utility.NativeMethodInfoPtr_SyncRenderThread_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663525);
			Utility.NativeMethodInfoPtr_GetActiveViewport_Public_Static_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663526);
			Utility.NativeMethodInfoPtr_ProfileDrawChainBegin_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663527);
			Utility.NativeMethodInfoPtr_ProfileDrawChainEnd_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663528);
			Utility.NativeMethodInfoPtr_NotifyOfUIREvents_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663529);
			Utility.NativeMethodInfoPtr_GetUnityProjectionMatrix_Public_Static_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663530);
			Utility.NativeMethodInfoPtr_RegisterIntermediateRenderer_Injected_Private_Static_Void_Camera_Material_byref_Matrix4x4_byref_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663532);
			Utility.NativeMethodInfoPtr_SetScissorRect_Injected_Private_Static_Void_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663533);
			Utility.NativeMethodInfoPtr_CreateStencilState_Injected_Private_Static_IntPtr_byref_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663534);
			Utility.NativeMethodInfoPtr_GetActiveViewport_Injected_Private_Static_Void_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663535);
			Utility.NativeMethodInfoPtr_GetUnityProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility>.NativeClassPtr, 100663536);
			Utility.IsScissorEnabledDelegateField = IL2CPP.ResolveICall<Utility.IsScissorEnabledDelegate>("UnityEngine.UIElements.UIR.Utility::IsScissorEnabled");
			Utility.DebugIsMainThreadDelegateField = IL2CPP.ResolveICall<Utility.DebugIsMainThreadDelegate>("UnityEngine.UIElements.UIR.Utility::DebugIsMainThread");
			Utility.GetDeviceProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<Utility.GetDeviceProjectionMatrix_InjectedDelegate>("UnityEngine.UIElements.UIR.Utility::GetDeviceProjectionMatrix_Injected");
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000025A7 File Offset: 0x000007A7
		public Utility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000A578 File Offset: 0x00008778
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000A5A3 File Offset: 0x000087A3
		public unsafe static Action<bool> GraphicsResourcesRecreate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_GraphicsResourcesRecreate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_GraphicsResourcesRecreate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000A5B8 File Offset: 0x000087B8
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000A5E3 File Offset: 0x000087E3
		public unsafe static Action EngineUpdate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_EngineUpdate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_EngineUpdate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000A5F8 File Offset: 0x000087F8
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000A623 File Offset: 0x00008823
		public unsafe static Action FlushPendingResources
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_FlushPendingResources, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_FlushPendingResources, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000A638 File Offset: 0x00008838
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000A663 File Offset: 0x00008863
		public unsafe static Action<Camera> RegisterIntermediateRenderers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_RegisterIntermediateRenderers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_RegisterIntermediateRenderers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000A678 File Offset: 0x00008878
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000A6A3 File Offset: 0x000088A3
		public unsafe static Action<IntPtr> RenderNodeAdd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_RenderNodeAdd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_RenderNodeAdd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000A6B8 File Offset: 0x000088B8
		// (set) Token: 0x0600022E RID: 558 RVA: 0x0000A6E3 File Offset: 0x000088E3
		public unsafe static Action<IntPtr> RenderNodeExecute
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_RenderNodeExecute, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_RenderNodeExecute, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000A6F8 File Offset: 0x000088F8
		// (set) Token: 0x06000230 RID: 560 RVA: 0x0000A723 File Offset: 0x00008923
		public unsafe static Action<IntPtr> RenderNodeCleanup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_RenderNodeCleanup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IntPtr>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_RenderNodeCleanup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000A738 File Offset: 0x00008938
		// (set) Token: 0x06000232 RID: 562 RVA: 0x0000A756 File Offset: 0x00008956
		public unsafe static ProfilerMarker s_MarkerRaiseEngineUpdate
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(Utility.NativeFieldInfoPtr_s_MarkerRaiseEngineUpdate, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utility.NativeFieldInfoPtr_s_MarkerRaiseEngineUpdate, (void*)(&value));
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00007ACA File Offset: 0x00005CCA
		public static void add_RenderNodeAdd(Action<IntPtr> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00007ACA File Offset: 0x00005CCA
		public static void remove_RenderNodeAdd(Action<IntPtr> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00007ACA File Offset: 0x00005CCA
		public static void add_RenderNodeCleanup(Action<IntPtr> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00007ACA File Offset: 0x00005CCA
		public static void remove_RenderNodeCleanup(Action<IntPtr> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000A766 File Offset: 0x00008966
		public static bool IsScissorEnabled()
		{
			return Utility.IsScissorEnabledDelegateField();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000A774 File Offset: 0x00008974
		public static Matrix4x4 GetDeviceProjectionMatrix()
		{
			Matrix4x4 matrix4x;
			Utility.GetDeviceProjectionMatrix_Injected(out matrix4x);
			return matrix4x;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000A789 File Offset: 0x00008989
		public static bool DebugIsMainThread()
		{
			return Utility.DebugIsMainThreadDelegateField();
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000A795 File Offset: 0x00008995
		public static void GetDeviceProjectionMatrix_Injected(out Matrix4x4 ret)
		{
			Utility.GetDeviceProjectionMatrix_InjectedDelegateField(out ret);
		}

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeFieldInfoPtr_GraphicsResourcesRecreate;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeFieldInfoPtr_EngineUpdate;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr_FlushPendingResources;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeFieldInfoPtr_RegisterIntermediateRenderers;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr_RenderNodeAdd;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_RenderNodeExecute;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_RenderNodeCleanup;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerRaiseEngineUpdate;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Public_Static_Void_MaterialPropertyBlock_Int32_NativeSlice_1_T_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_add_GraphicsResourcesRecreate_Public_Static_add_Void_Action_1_Boolean_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_remove_GraphicsResourcesRecreate_Public_Static_rem_Void_Action_1_Boolean_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_add_EngineUpdate_Public_Static_add_Void_Action_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_remove_EngineUpdate_Public_Static_rem_Void_Action_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_add_FlushPendingResources_Public_Static_add_Void_Action_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_remove_FlushPendingResources_Public_Static_rem_Void_Action_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_add_RegisterIntermediateRenderers_Public_Static_add_Void_Action_1_Camera_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_remove_RegisterIntermediateRenderers_Public_Static_rem_Void_Action_1_Camera_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_add_RenderNodeExecute_Public_Static_add_Void_Action_1_IntPtr_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_remove_RenderNodeExecute_Public_Static_rem_Void_Action_1_IntPtr_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_RaiseGraphicsResourcesRecreate_Internal_Static_Void_Boolean_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_RaiseEngineUpdate_Internal_Static_Void_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_RaiseFlushPendingResources_Internal_Static_Void_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRegisterIntermediateRenderers_Internal_Static_Void_Camera_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRenderNodeAdd_Internal_Static_Void_IntPtr_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRenderNodeExecute_Internal_Static_Void_IntPtr_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_RaiseRenderNodeCleanup_Internal_Static_Void_IntPtr_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_AllocateBuffer_Private_Static_IntPtr_Int32_Int32_Boolean_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_FreeBuffer_Private_Static_Void_IntPtr_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBufferRanges_Private_Static_Void_IntPtr_IntPtr_Int32_Int32_Int32_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_SetVectorArray_Private_Static_Void_MaterialPropertyBlock_Int32_IntPtr_Int32_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_GetVertexDeclaration_Public_Static_IntPtr_Il2CppStructArray_1_VertexAttributeDescriptor_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_RegisterIntermediateRenderer_Public_Static_Void_Camera_Material_Matrix4x4_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_DrawRanges_Public_Static_Void_IntPtr_ptr_IntPtr_Int32_IntPtr_Int32_IntPtr_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertyBlock_Public_Static_Void_MaterialPropertyBlock_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_SetScissorRect_Public_Static_Void_RectInt_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_DisableScissor_Public_Static_Void_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_CreateStencilState_Public_Static_IntPtr_StencilState_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_SetStencilState_Public_Static_Void_IntPtr_Int32_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_HasMappedBufferRange_Public_Static_Boolean_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_InsertCPUFence_Public_Static_UInt32_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_CPUFencePassed_Public_Static_Boolean_UInt32_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_WaitForCPUFencePassed_Public_Static_Void_UInt32_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_SyncRenderThread_Public_Static_Void_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveViewport_Public_Static_RectInt_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_ProfileDrawChainBegin_Public_Static_Void_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_ProfileDrawChainEnd_Public_Static_Void_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_NotifyOfUIREvents_Public_Static_Void_Boolean_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityProjectionMatrix_Public_Static_Matrix4x4_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_RegisterIntermediateRenderer_Injected_Private_Static_Void_Camera_Material_byref_Matrix4x4_byref_Bounds_Int32_Int32_Boolean_Int32_UInt64_Int32_IntPtr_Int32_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_SetScissorRect_Injected_Private_Static_Void_byref_RectInt_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_CreateStencilState_Injected_Private_Static_IntPtr_byref_StencilState_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveViewport_Injected_Private_Static_Void_byref_RectInt_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityProjectionMatrix_Injected_Private_Static_Void_byref_Matrix4x4_0;

		// Token: 0x0400018E RID: 398
		private static readonly Utility.IsScissorEnabledDelegate IsScissorEnabledDelegateField;

		// Token: 0x0400018F RID: 399
		private static readonly Utility.DebugIsMainThreadDelegate DebugIsMainThreadDelegateField;

		// Token: 0x04000190 RID: 400
		private static readonly Utility.GetDeviceProjectionMatrix_InjectedDelegate GetDeviceProjectionMatrix_InjectedDelegateField;

		// Token: 0x02000045 RID: 69
		public enum GPUBufferType
		{
			// Token: 0x04000192 RID: 402
			Vertex,
			// Token: 0x04000193 RID: 403
			Index
		}

		// Token: 0x02000046 RID: 70
		public class GPUBuffer<T> : Object where T : new()
		{
			// Token: 0x0600023B RID: 571 RVA: 0x0000A7A8 File Offset: 0x000089A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161996, XrefRangeEnd = 1162001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GPUBuffer(int elementCount, Utility.GPUBufferType type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref elementCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.GPUBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_GPUBufferType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023C RID: 572 RVA: 0x0000A818 File Offset: 0x00008A18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162001, XrefRangeEnd = 1162019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.GPUBuffer<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0000A85C File Offset: 0x00008A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1162019, XrefRangeEnd = 1162029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UpdateRanges(NativeSlice<GfxUpdateBufferRange> ranges, int rangesMin, int rangesMax)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ranges);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangesMin;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangesMax;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.GPUBuffer<T>.NativeMethodInfoPtr_UpdateRanges_Public_Void_NativeSlice_1_GfxUpdateBufferRange_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x0600023E RID: 574 RVA: 0x0000A8DC File Offset: 0x00008ADC
			public unsafe int ElementStride
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.GPUBuffer<T>.NativeMethodInfoPtr_get_ElementStride_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600023F RID: 575 RVA: 0x0000A92C File Offset: 0x00008B2C
			public unsafe IntPtr BufferPointer
			{
				[CallerCount(169)]
				[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utility.GPUBuffer<T>.NativeMethodInfoPtr_get_BufferPointer_Internal_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000240 RID: 576 RVA: 0x0000A97C File Offset: 0x00008B7C
			// Note: this type is marked as 'beforefieldinit'.
			static GPUBuffer()
			{
				Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Utility>.NativeClassPtr, "GPUBuffer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr);
				Utility.GPUBuffer<T>.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, "buffer");
				Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, "elemCount");
				Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, "elemStride");
				Utility.GPUBuffer<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_GPUBufferType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, 100663537);
				Utility.GPUBuffer<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, 100663538);
				Utility.GPUBuffer<T>.NativeMethodInfoPtr_UpdateRanges_Public_Void_NativeSlice_1_GfxUpdateBufferRange_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, 100663539);
				Utility.GPUBuffer<T>.NativeMethodInfoPtr_get_ElementStride_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, 100663540);
				Utility.GPUBuffer<T>.NativeMethodInfoPtr_get_BufferPointer_Internal_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utility.GPUBuffer<T>>.NativeClassPtr, 100663541);
			}

			// Token: 0x06000241 RID: 577 RVA: 0x000025A7 File Offset: 0x000007A7
			public GPUBuffer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000242 RID: 578 RVA: 0x0000AA84 File Offset: 0x00008C84
			// (set) Token: 0x06000243 RID: 579 RVA: 0x0000AAAC File Offset: 0x00008CAC
			public unsafe IntPtr buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_buffer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_buffer)) = value;
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000244 RID: 580 RVA: 0x0000AAD0 File Offset: 0x00008CD0
			// (set) Token: 0x06000245 RID: 581 RVA: 0x0000AAF8 File Offset: 0x00008CF8
			public unsafe int elemCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemCount)) = value;
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000246 RID: 582 RVA: 0x0000AB1C File Offset: 0x00008D1C
			// (set) Token: 0x06000247 RID: 583 RVA: 0x0000AB44 File Offset: 0x00008D44
			public unsafe int elemStride
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemStride);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Utility.GPUBuffer<T>.NativeFieldInfoPtr_elemStride)) = value;
				}
			}

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr_elemCount;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr_elemStride;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_GPUBufferType_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeMethodInfoPtr_UpdateRanges_Public_Void_NativeSlice_1_GfxUpdateBufferRange_Int32_Int32_0;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeMethodInfoPtr_get_ElementStride_Public_get_Int32_0;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeMethodInfoPtr_get_BufferPointer_Internal_get_IntPtr_0;
		}

		// Token: 0x02000047 RID: 71
		private sealed class MethodInfoStoreGeneric_SetVectorArray_Public_Static_Void_MaterialPropertyBlock_Int32_NativeSlice_1_T_0<T>
		{
			// Token: 0x0400019C RID: 412
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(Utility.NativeMethodInfoPtr_SetVectorArray_Public_Static_Void_MaterialPropertyBlock_Int32_NativeSlice_1_T_0, Il2CppClassPointerStore<Utility>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000048 RID: 72
		public enum RendererCallbacks
		{
			// Token: 0x0400019E RID: 414
			RendererCallback_Init = 1,
			// Token: 0x0400019F RID: 415
			RendererCallback_Exec,
			// Token: 0x040001A0 RID: 416
			RendererCallback_Cleanup = 4
		}

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600024A RID: 586
		private delegate bool IsScissorEnabledDelegate();

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600024C RID: 588
		private delegate bool DebugIsMainThreadDelegate();

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x0600024E RID: 590
		private delegate void GetDeviceProjectionMatrix_InjectedDelegate([Out] IntPtr ret);
	}
}
