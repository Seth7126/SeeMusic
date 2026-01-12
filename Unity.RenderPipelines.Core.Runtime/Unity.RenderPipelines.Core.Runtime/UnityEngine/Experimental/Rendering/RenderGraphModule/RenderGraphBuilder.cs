using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000051 RID: 81
	public sealed class RenderGraphBuilder : ValueType
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x000153CC File Offset: 0x000135CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925846, XrefRangeEnd = 925852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle UseColorBuffer([In] ref TextureHandle input, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_UseColorBuffer_Public_TextureHandle_byref_TextureHandle_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00015448 File Offset: 0x00013648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925852, XrefRangeEnd = 925859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle UseDepthBuffer([In] ref TextureHandle input, DepthAccess flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_UseDepthBuffer_Public_TextureHandle_byref_TextureHandle_DepthAccess_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000154C4 File Offset: 0x000136C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925859, XrefRangeEnd = 925868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ReadTexture([In] ref TextureHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_ReadTexture_Public_TextureHandle_byref_TextureHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001552C File Offset: 0x0001372C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925868, XrefRangeEnd = 925870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle WriteTexture([In] ref TextureHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_WriteTexture_Public_TextureHandle_byref_TextureHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00015594 File Offset: 0x00013794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925870, XrefRangeEnd = 925873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle ReadWriteTexture([In] ref TextureHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_ReadWriteTexture_Public_TextureHandle_byref_TextureHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000155FC File Offset: 0x000137FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925873, XrefRangeEnd = 925875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateTransientTexture([In] ref TextureDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureDesc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001566C File Offset: 0x0001386C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925875, XrefRangeEnd = 925878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureHandle CreateTransientTexture([In] ref TextureHandle texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &texture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000156D4 File Offset: 0x000138D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925878, XrefRangeEnd = 925879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListHandle UseRendererList([In] ref RendererListHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_UseRendererList_Public_RendererListHandle_byref_RendererListHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001573C File Offset: 0x0001393C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925879, XrefRangeEnd = 925880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle ReadComputeBuffer([In] ref ComputeBufferHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_ReadComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000157A4 File Offset: 0x000139A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925880, XrefRangeEnd = 925882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle WriteComputeBuffer([In] ref ComputeBufferHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_WriteComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001580C File Offset: 0x00013A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925882, XrefRangeEnd = 925884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle CreateTransientComputeBuffer([In] ref ComputeBufferDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(desc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001587C File Offset: 0x00013A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925884, XrefRangeEnd = 925897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputeBufferHandle CreateTransientComputeBuffer([In] ref ComputeBufferHandle computebuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &computebuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000158E4 File Offset: 0x00013AE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925950, RefRangeEnd = 925952, XrefRangeStart = 925897, XrefRangeEnd = 925950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderFunc<PassData>(RenderFunc<PassData> renderFunc) where PassData : class, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderFunc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.MethodInfoStoreGeneric_SetRenderFunc_Public_Void_RenderFunc_1_PassData_0<PassData>.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00015944 File Offset: 0x00013B44
		[CallerCount(0)]
		public unsafe void EnableAsyncCompute(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000159A0 File Offset: 0x00013BA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925952, RefRangeEnd = 925954, XrefRangeStart = 925952, XrefRangeEnd = 925952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AllowPassCulling(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000159FC File Offset: 0x00013BFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 925955, RefRangeEnd = 925959, XrefRangeStart = 925954, XrefRangeEnd = 925955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00015A44 File Offset: 0x00013C44
		[CallerCount(0)]
		public unsafe void AllowRendererListCulling(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00015AA0 File Offset: 0x00013CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RendererListHandle DependsOn([In] ref RendererListHandle input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_DependsOn_Public_RendererListHandle_byref_RendererListHandle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00015B08 File Offset: 0x00013D08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 925962, RefRangeEnd = 925963, XrefRangeStart = 925959, XrefRangeEnd = 925962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphBuilder(RenderGraphPass renderPass, RenderGraphResourceRegistry resources, RenderGraph renderGraph)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderPass);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resources);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderGraph);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphPass_RenderGraphResourceRegistry_RenderGraph_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00015BA0 File Offset: 0x00013DA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 925955, RefRangeEnd = 925959, XrefRangeStart = 925955, XrefRangeEnd = 925959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00015BFC File Offset: 0x00013DFC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckResource([In] ref ResourceHandle res, bool dontCheckTransientReadWrite = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &res;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dontCheckTransientReadWrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_CheckResource_Private_Void_byref_ResourceHandle_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00015C6C File Offset: 0x00013E6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 925963, RefRangeEnd = 925965, XrefRangeStart = 925963, XrefRangeEnd = 925963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateDebugData(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphBuilder.NativeMethodInfoPtr_GenerateDebugData_Internal_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00015CC8 File Offset: 0x00013EC8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphBuilder()
		{
			Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr);
			RenderGraphBuilder.NativeFieldInfoPtr_m_RenderPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, "m_RenderPass");
			RenderGraphBuilder.NativeFieldInfoPtr_m_Resources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, "m_Resources");
			RenderGraphBuilder.NativeFieldInfoPtr_m_RenderGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, "m_RenderGraph");
			RenderGraphBuilder.NativeFieldInfoPtr_m_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, "m_Disposed");
			RenderGraphBuilder.NativeMethodInfoPtr_UseColorBuffer_Public_TextureHandle_byref_TextureHandle_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663671);
			RenderGraphBuilder.NativeMethodInfoPtr_UseDepthBuffer_Public_TextureHandle_byref_TextureHandle_DepthAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663672);
			RenderGraphBuilder.NativeMethodInfoPtr_ReadTexture_Public_TextureHandle_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663673);
			RenderGraphBuilder.NativeMethodInfoPtr_WriteTexture_Public_TextureHandle_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663674);
			RenderGraphBuilder.NativeMethodInfoPtr_ReadWriteTexture_Public_TextureHandle_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663675);
			RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663676);
			RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663677);
			RenderGraphBuilder.NativeMethodInfoPtr_UseRendererList_Public_RendererListHandle_byref_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663678);
			RenderGraphBuilder.NativeMethodInfoPtr_ReadComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663679);
			RenderGraphBuilder.NativeMethodInfoPtr_WriteComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663680);
			RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663681);
			RenderGraphBuilder.NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663682);
			RenderGraphBuilder.NativeMethodInfoPtr_SetRenderFunc_Public_Void_RenderFunc_1_PassData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663683);
			RenderGraphBuilder.NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663684);
			RenderGraphBuilder.NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663685);
			RenderGraphBuilder.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663686);
			RenderGraphBuilder.NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663687);
			RenderGraphBuilder.NativeMethodInfoPtr_DependsOn_Public_RendererListHandle_byref_RendererListHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663688);
			RenderGraphBuilder.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphPass_RenderGraphResourceRegistry_RenderGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663689);
			RenderGraphBuilder.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663690);
			RenderGraphBuilder.NativeMethodInfoPtr_CheckResource_Private_Void_byref_ResourceHandle_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663691);
			RenderGraphBuilder.NativeMethodInfoPtr_GenerateDebugData_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr, 100663692);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0000415B File Offset: 0x0000235B
		public RenderGraphBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00015F00 File Offset: 0x00014100
		public RenderGraphBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr))
		{
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00015F14 File Offset: 0x00014114
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00015F48 File Offset: 0x00014148
		public unsafe RenderGraphPass m_RenderPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_RenderPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_RenderPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00015F70 File Offset: 0x00014170
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00015FA4 File Offset: 0x000141A4
		public unsafe RenderGraphResourceRegistry m_Resources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_Resources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourceRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_Resources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00015FCC File Offset: 0x000141CC
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00016000 File Offset: 0x00014200
		public unsafe RenderGraph m_RenderGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_RenderGraph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_RenderGraph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00016028 File Offset: 0x00014228
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00016050 File Offset: 0x00014250
		public unsafe bool m_Disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_Disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphBuilder.NativeFieldInfoPtr_m_Disposed)) = value;
			}
		}

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderPass;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_m_Resources;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraph;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr_m_Disposed;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_UseColorBuffer_Public_TextureHandle_byref_TextureHandle_Int32_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_UseDepthBuffer_Public_TextureHandle_byref_TextureHandle_DepthAccess_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_ReadTexture_Public_TextureHandle_byref_TextureHandle_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_WriteTexture_Public_TextureHandle_byref_TextureHandle_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_ReadWriteTexture_Public_TextureHandle_byref_TextureHandle_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureDesc_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_CreateTransientTexture_Public_TextureHandle_byref_TextureHandle_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_UseRendererList_Public_RendererListHandle_byref_RendererListHandle_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_ReadComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_WriteComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferDesc_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_CreateTransientComputeBuffer_Public_ComputeBufferHandle_byref_ComputeBufferHandle_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderFunc_Public_Void_RenderFunc_1_PassData_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_EnableAsyncCompute_Public_Void_Boolean_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_AllowPassCulling_Public_Void_Boolean_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_AllowRendererListCulling_Public_Void_Boolean_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_DependsOn_Public_RendererListHandle_byref_RendererListHandle_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RenderGraphPass_RenderGraphResourceRegistry_RenderGraph_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_CheckResource_Private_Void_byref_ResourceHandle_Boolean_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDebugData_Internal_Void_Boolean_0;

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_SetRenderFunc_Public_Void_RenderFunc_1_PassData_0<PassData>
		{
			// Token: 0x0400034C RID: 844
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RenderGraphBuilder.NativeMethodInfoPtr_SetRenderFunc_Public_Void_RenderFunc_1_PassData_0, Il2CppClassPointerStore<RenderGraphBuilder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<PassData>.NativeClassPtr)) }))));
		}
	}
}
