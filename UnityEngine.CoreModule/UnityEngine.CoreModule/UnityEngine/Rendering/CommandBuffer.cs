using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Profiling;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Rendering
{
	// Token: 0x0200085D RID: 2141
	public class CommandBuffer : Object
	{
		// Token: 0x06002B07 RID: 11015 RVA: 0x00088B34 File Offset: 0x00086D34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841542, XrefRangeEnd = 841544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetSinglePassStereo(SinglePassStereoMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetSinglePassStereo_Private_Void_SinglePassStereoMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x00088B88 File Offset: 0x00086D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841544, XrefRangeEnd = 841546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr InitBuffer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x00088BCC File Offset: 0x00086DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841546, XrefRangeEnd = 841548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr CreateGPUFence_Internal(GraphicsFenceType fenceType, SynchronisationStageFlags stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fenceType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_CreateGPUFence_Internal_Private_IntPtr_GraphicsFenceType_SynchronisationStageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x00088C44 File Offset: 0x00086E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841548, XrefRangeEnd = 841550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitOnGPUFence_Internal(IntPtr fencePtr, SynchronisationStageFlags stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fencePtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_WaitOnGPUFence_Internal_Private_Void_IntPtr_SynchronisationStageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x00088CAC File Offset: 0x00086EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841550, XrefRangeEnd = 841552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ReleaseBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x00088CF0 File Offset: 0x00086EF0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 841554, RefRangeEnd = 841560, XrefRangeStart = 841552, XrefRangeEnd = 841554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeFloatParam(ComputeShader computeShader, int nameID, float val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeFloatParam_Public_Void_ComputeShader_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x00088D70 File Offset: 0x00086F70
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 841562, RefRangeEnd = 841579, XrefRangeStart = 841560, XrefRangeEnd = 841562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeIntParam(ComputeShader computeShader, int nameID, int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeIntParam_Public_Void_ComputeShader_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x00088DF0 File Offset: 0x00086FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841581, RefRangeEnd = 841582, XrefRangeStart = 841579, XrefRangeEnd = 841581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeMatrixParam(ComputeShader computeShader, int nameID, Matrix4x4 val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeMatrixParam_Public_Void_ComputeShader_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x00088E70 File Offset: 0x00087070
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841584, RefRangeEnd = 841586, XrefRangeStart = 841582, XrefRangeEnd = 841584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetComputeFloats(ComputeShader computeShader, int nameID, Il2CppStructArray<float> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeFloats_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x00088EF4 File Offset: 0x000870F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841588, RefRangeEnd = 841590, XrefRangeStart = 841586, XrefRangeEnd = 841588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetComputeInts(ComputeShader computeShader, int nameID, Il2CppStructArray<int> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeInts_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x00088F78 File Offset: 0x00087178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841590, XrefRangeEnd = 841592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, ref RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref element;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeTextureParam_Private_Void_ComputeShader_Int32_Int32_byref_RenderTargetIdentifier_Int32_RenderTextureSubElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x00089034 File Offset: 0x00087234
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 841594, RefRangeEnd = 841636, XrefRangeStart = 841592, XrefRangeEnd = 841594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetComputeGraphicsBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeGraphicsBufferParam_Private_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x000890CC File Offset: 0x000872CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841638, RefRangeEnd = 841639, XrefRangeStart = 841636, XrefRangeEnd = 841638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_SetComputeConstantComputeBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeConstantComputeBufferParam_Private_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x00089178 File Offset: 0x00087378
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 841641, RefRangeEnd = 841665, XrefRangeStart = 841639, XrefRangeEnd = 841641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsX;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsY;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DispatchCompute_Private_Void_ComputeShader_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x0008EBC4 File Offset: 0x0008CDC4
		// (set) Token: 0x06002B15 RID: 11029 RVA: 0x00089220 File Offset: 0x00087420
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = CommandBuffer.get_nameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 841667, RefRangeEnd = 841673, XrefRangeStart = 841665, XrefRangeEnd = 841667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_set_name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x0008927C File Offset: 0x0008747C
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 841675, RefRangeEnd = 841717, XrefRangeStart = 841673, XrefRangeEnd = 841675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000892C0 File Offset: 0x000874C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841717, XrefRangeEnd = 841719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawMesh_Private_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x00089384 File Offset: 0x00087584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841719, XrefRangeEnd = 841721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawRenderer_Private_Void_Renderer_Material_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x0008941C File Offset: 0x0008761C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841721, XrefRangeEnd = 841723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawRendererList(UnityEngine.Rendering.RendererUtils.RendererList rendererList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawRendererList_Private_Void_RendererList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x00089470 File Offset: 0x00087670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841723, XrefRangeEnd = 841725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instanceCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawProcedural_Private_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x00089540 File Offset: 0x00087740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841725, XrefRangeEnd = 841727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matrices);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x0008961C File Offset: 0x0008781C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841727, XrefRangeEnd = 841729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawOcclusionMesh(RectInt normalizedCamViewport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref normalizedCamViewport;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Private_Void_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x00089670 File Offset: 0x00087870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841729, XrefRangeEnd = 841731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRandomWriteTarget_GraphicsBuffer(int index, GraphicsBuffer uav, bool preserveCounterValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uav);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveCounterValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRandomWriteTarget_GraphicsBuffer_Private_Void_Int32_GraphicsBuffer_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x000896F0 File Offset: 0x000878F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 841733, RefRangeEnd = 841738, XrefRangeStart = 841731, XrefRangeEnd = 841733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRandomWriteTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ClearRandomWriteTargets_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x00089734 File Offset: 0x00087934
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 841740, RefRangeEnd = 841761, XrefRangeStart = 841738, XrefRangeEnd = 841740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewport(Rect pixelRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pixelRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetViewport_Public_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x00089788 File Offset: 0x00087988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841763, RefRangeEnd = 841764, XrefRangeStart = 841761, XrefRangeEnd = 841763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableScissorRect(Rect scissor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scissor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EnableScissorRect_Public_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x000897DC File Offset: 0x000879DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 841766, RefRangeEnd = 841769, XrefRangeStart = 841764, XrefRangeEnd = 841766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableScissorRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DisableScissorRect_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x00089820 File Offset: 0x00087A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841769, XrefRangeEnd = 841771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit_Texture(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceDepthSlice;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destDepthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Texture_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x00089904 File Offset: 0x00087B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841771, XrefRangeEnd = 841773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit_Identifier(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceDepthSlice;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destDepthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Identifier_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x000899E4 File Offset: 0x00087BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841773, XrefRangeEnd = 841775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTemporaryRTWithDescriptor(int nameID, RenderTextureDescriptor desc, FilterMode filter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Private_Void_Int32_RenderTextureDescriptor_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x00089A60 File Offset: 0x00087C60
		[CallerCount(44)]
		[CachedScanResults(RefRangeStart = 841777, RefRangeEnd = 841821, XrefRangeStart = 841775, XrefRangeEnd = 841777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTemporaryRT(int nameID, RenderTextureDescriptor desc, FilterMode filter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x00089ADC File Offset: 0x00087CDC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 841823, RefRangeEnd = 841828, XrefRangeStart = 841821, XrefRangeEnd = 841823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTemporaryRT(int nameID, RenderTextureDescriptor desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x00089B44 File Offset: 0x00087D44
		[CallerCount(53)]
		[CachedScanResults(RefRangeStart = 841830, RefRangeEnd = 841883, XrefRangeStart = 841828, XrefRangeEnd = 841830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseTemporaryRT(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ReleaseTemporaryRT_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x00089B98 File Offset: 0x00087D98
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 841885, RefRangeEnd = 841904, XrefRangeStart = 841883, XrefRangeEnd = 841885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderTarget(RTClearFlags clearFlags, Color backgroundColor, float depth, uint stencil)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencil;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_RTClearFlags_Color_Single_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x00089C28 File Offset: 0x00087E28
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 841908, RefRangeEnd = 841917, XrefRangeStart = 841904, XrefRangeEnd = 841908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x00089CA4 File Offset: 0x00087EA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841921, RefRangeEnd = 841923, XrefRangeStart = 841917, XrefRangeEnd = 841921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderTarget(bool clearDepth, bool clearColor, Color backgroundColor, float depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearDepth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref backgroundColor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x00089D34 File Offset: 0x00087F34
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 841925, RefRangeEnd = 841954, XrefRangeStart = 841923, XrefRangeEnd = 841925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalFloat(int nameID, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalFloat_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x00089D9C File Offset: 0x00087F9C
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 841956, RefRangeEnd = 841983, XrefRangeStart = 841954, XrefRangeEnd = 841956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalInt(int nameID, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalInt_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x00089E04 File Offset: 0x00088004
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 841985, RefRangeEnd = 841993, XrefRangeStart = 841983, XrefRangeEnd = 841985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalInteger(int nameID, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalInteger_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x00089E6C File Offset: 0x0008806C
		[CallerCount(117)]
		[CachedScanResults(RefRangeStart = 841995, RefRangeEnd = 842112, XrefRangeStart = 841993, XrefRangeEnd = 841995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalVector(int nameID, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Public_Void_Int32_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x00089ED4 File Offset: 0x000880D4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 842114, RefRangeEnd = 842125, XrefRangeStart = 842112, XrefRangeEnd = 842114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalColor(int nameID, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalColor_Public_Void_Int32_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x00089F3C File Offset: 0x0008813C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 842127, RefRangeEnd = 842143, XrefRangeStart = 842125, XrefRangeEnd = 842127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalMatrix(int nameID, Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrix_Public_Void_Int32_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x00089FA4 File Offset: 0x000881A4
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 842145, RefRangeEnd = 842169, XrefRangeStart = 842143, XrefRangeEnd = 842145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableShaderKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EnableShaderKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x0008A000 File Offset: 0x00088200
		[CallerCount(46)]
		[CachedScanResults(RefRangeStart = 842171, RefRangeEnd = 842217, XrefRangeStart = 842169, XrefRangeEnd = 842171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableShaderKeyword(string keyword)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(keyword);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DisableShaderKeyword_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0008A05C File Offset: 0x0008825C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 842219, RefRangeEnd = 842240, XrefRangeStart = 842217, XrefRangeEnd = 842219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewProjectionMatrices(Matrix4x4 view, Matrix4x4 proj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref view;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proj;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetViewProjectionMatrices_Public_Void_Matrix4x4_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x0008A0C4 File Offset: 0x000882C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842242, RefRangeEnd = 842246, XrefRangeStart = 842240, XrefRangeEnd = 842242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalDepthBias(float bias, float slopeBias)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bias;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref slopeBias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalDepthBias_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x0008A12C File Offset: 0x0008832C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842248, RefRangeEnd = 842249, XrefRangeStart = 842246, XrefRangeEnd = 842248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExecutionFlags(CommandBufferExecutionFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetExecutionFlags_Public_Void_CommandBufferExecutionFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x0008A180 File Offset: 0x00088380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842251, RefRangeEnd = 842252, XrefRangeStart = 842249, XrefRangeEnd = 842251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateAgainstExecutionFlags(CommandBufferExecutionFlags requiredFlags, CommandBufferExecutionFlags invalidFlags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref requiredFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invalidFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ValidateAgainstExecutionFlags_Private_Boolean_CommandBufferExecutionFlags_CommandBufferExecutionFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0008A1F8 File Offset: 0x000883F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842254, RefRangeEnd = 842258, XrefRangeStart = 842252, XrefRangeEnd = 842254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalFloatArray(int nameID, Il2CppStructArray<float> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalFloatArray_Public_Void_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0008A264 File Offset: 0x00088464
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 842260, RefRangeEnd = 842271, XrefRangeStart = 842258, XrefRangeEnd = 842260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalVectorArray(int nameID, Il2CppStructArray<Vector4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0008A2D0 File Offset: 0x000884D0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 842273, RefRangeEnd = 842286, XrefRangeStart = 842271, XrefRangeEnd = 842273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalMatrixArray(int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0008A33C File Offset: 0x0008853C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842288, RefRangeEnd = 842290, XrefRangeStart = 842286, XrefRangeEnd = 842288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLateLatchProjectionMatrices(Il2CppStructArray<Matrix4x4> projectionMat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectionMat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetLateLatchProjectionMatrices_Public_Void_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x0008A398 File Offset: 0x00088598
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 842292, RefRangeEnd = 842300, XrefRangeStart = 842290, XrefRangeEnd = 842292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkLateLatchMatrixShaderPropertyID(CameraLateLatchMatrixType matrixPropertyType, int shaderPropertyID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrixPropertyType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPropertyID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_MarkLateLatchMatrixShaderPropertyID_Public_Void_CameraLateLatchMatrixType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x0008A400 File Offset: 0x00088600
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842302, RefRangeEnd = 842306, XrefRangeStart = 842300, XrefRangeEnd = 842302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnmarkLateLatchMatrix(CameraLateLatchMatrixType matrixPropertyType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrixPropertyType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_UnmarkLateLatchMatrix_Public_Void_CameraLateLatchMatrixType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x0008A454 File Offset: 0x00088654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842306, XrefRangeEnd = 842308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalTexture_Impl(int nameID, ref RenderTargetIdentifier rt, RenderTextureSubElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rt;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref element;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Impl_Private_Void_Int32_byref_RenderTargetIdentifier_RenderTextureSubElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x0008A4D0 File Offset: 0x000886D0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 842310, RefRangeEnd = 842321, XrefRangeStart = 842308, XrefRangeEnd = 842310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalBufferInternal(int nameID, ComputeBuffer value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalBufferInternal_Private_Void_Int32_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0008A53C File Offset: 0x0008873C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 842323, RefRangeEnd = 842343, XrefRangeStart = 842321, XrefRangeEnd = 842323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginSample(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_BeginSample_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0008A598 File Offset: 0x00088798
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 842345, RefRangeEnd = 842364, XrefRangeStart = 842343, XrefRangeEnd = 842345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndSample(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EndSample_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0008A5F4 File Offset: 0x000887F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842366, RefRangeEnd = 842367, XrefRangeStart = 842364, XrefRangeEnd = 842366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginSample(UnityEngine.Profiling.CustomSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_BeginSample_Public_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0008A650 File Offset: 0x00088850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842369, RefRangeEnd = 842370, XrefRangeStart = 842367, XrefRangeEnd = 842369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndSample(UnityEngine.Profiling.CustomSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EndSample_Public_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0008A6AC File Offset: 0x000888AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842366, RefRangeEnd = 842367, XrefRangeStart = 842366, XrefRangeEnd = 842367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginSample_CustomSampler(UnityEngine.Profiling.CustomSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_BeginSample_CustomSampler_Private_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x0008A708 File Offset: 0x00088908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842369, RefRangeEnd = 842370, XrefRangeStart = 842369, XrefRangeEnd = 842370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndSample_CustomSampler(UnityEngine.Profiling.CustomSampler sampler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EndSample_CustomSampler_Private_Void_CustomSampler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x0008A764 File Offset: 0x00088964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842370, XrefRangeEnd = 842372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IssuePluginEventAndDataInternal(IntPtr callback, int eventID, IntPtr data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callback;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_IssuePluginEventAndDataInternal_Private_Void_IntPtr_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x0008A7E0 File Offset: 0x000889E0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 842374, RefRangeEnd = 842379, XrefRangeStart = 842372, XrefRangeEnd = 842374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalConstantBufferInternal(ComputeBuffer buffer, int nameID, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBufferInternal_Private_Void_ComputeBuffer_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x0008A874 File Offset: 0x00088A74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842381, RefRangeEnd = 842383, XrefRangeStart = 842379, XrefRangeEnd = 842381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInstanceMultiplier(uint multiplier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiplier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetInstanceMultiplier_Public_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x0008A8C8 File Offset: 0x00088AC8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842387, RefRangeEnd = 842391, XrefRangeStart = 842383, XrefRangeEnd = 842387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x0008A91C File Offset: 0x00088B1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842395, RefRangeEnd = 842399, XrefRangeStart = 842391, XrefRangeEnd = 842395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref loadAction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x0008A998 File Offset: 0x00088B98
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 842403, RefRangeEnd = 842424, XrefRangeStart = 842399, XrefRangeEnd = 842403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x0008AA38 File Offset: 0x00088C38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 842428, RefRangeEnd = 842431, XrefRangeStart = 842424, XrefRangeEnd = 842428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x0008AAA0 File Offset: 0x00088CA0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 842435, RefRangeEnd = 842440, XrefRangeStart = 842431, XrefRangeEnd = 842435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_CubemapFace_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x0008AB30 File Offset: 0x00088D30
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 842444, RefRangeEnd = 842449, XrefRangeStart = 842440, XrefRangeEnd = 842444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x0008ABD0 File Offset: 0x00088DD0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 842453, RefRangeEnd = 842463, XrefRangeStart = 842449, XrefRangeEnd = 842453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x0008AC84 File Offset: 0x00088E84
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 842469, RefRangeEnd = 842478, XrefRangeStart = 842463, XrefRangeEnd = 842469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTarget(Il2CppStructArray<RenderTargetIdentifier> colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0008AD2C File Offset: 0x00088F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842478, XrefRangeEnd = 842480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetSingle_Internal(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Private_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0008ADCC File Offset: 0x00088FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842480, XrefRangeEnd = 842482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetColorDepth_Internal(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Private_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0008AE94 File Offset: 0x00089094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842482, XrefRangeEnd = 842484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetMultiSubtarget(Il2CppStructArray<RenderTargetIdentifier> colors, RenderTargetIdentifier depth, Il2CppStructArray<RenderBufferLoadAction> colorLoadActions, Il2CppStructArray<RenderBufferStoreAction> colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorLoadActions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorStoreActions);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0008AF90 File Offset: 0x00089190
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 842490, RefRangeEnd = 842493, XrefRangeStart = 842484, XrefRangeEnd = 842490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBufferData(ComputeBuffer buffer, Array data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetBufferData_Public_Void_ComputeBuffer_Array_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x0008B004 File Offset: 0x00089204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842493, XrefRangeEnd = 842495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalSetComputeBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref managedBufferStartIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref graphicsBufferStartIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elemSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_InternalSetComputeBufferData_Private_Void_ComputeBuffer_Array_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0008B0C4 File Offset: 0x000892C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842495, XrefRangeEnd = 842502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CommandBuffer.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0008B114 File Offset: 0x00089314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842510, RefRangeEnd = 842511, XrefRangeStart = 842502, XrefRangeEnd = 842510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0008B158 File Offset: 0x00089358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842511, XrefRangeEnd = 842515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0008B1AC File Offset: 0x000893AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842518, RefRangeEnd = 842522, XrefRangeStart = 842515, XrefRangeEnd = 842518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommandBuffer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0008B1F8 File Offset: 0x000893F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842510, RefRangeEnd = 842511, XrefRangeStart = 842510, XrefRangeEnd = 842511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x0008B23C File Offset: 0x0008943C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842527, RefRangeEnd = 842528, XrefRangeStart = 842522, XrefRangeEnd = 842527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsFence CreateAsyncGraphicsFence()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_CreateAsyncGraphicsFence_Public_GraphicsFence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x0008B28C File Offset: 0x0008948C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842528, XrefRangeEnd = 842533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsFence CreateGraphicsFence(GraphicsFenceType fenceType, SynchronisationStageFlags stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fenceType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_CreateGraphicsFence_Public_GraphicsFence_GraphicsFenceType_SynchronisationStageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x0008B304 File Offset: 0x00089504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842542, RefRangeEnd = 842543, XrefRangeStart = 842533, XrefRangeEnd = 842542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitOnAsyncGraphicsFence(GraphicsFence fence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x0008B358 File Offset: 0x00089558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842543, XrefRangeEnd = 842552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitOnAsyncGraphicsFence(GraphicsFence fence, SynchronisationStage stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0008B3C0 File Offset: 0x000895C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842552, XrefRangeEnd = 842556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitOnAsyncGraphicsFence(GraphicsFence fence, SynchronisationStageFlags stage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fence;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStageFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0008B428 File Offset: 0x00089628
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841584, RefRangeEnd = 841586, XrefRangeStart = 841584, XrefRangeEnd = 841586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeFloatParams(ComputeShader computeShader, int nameID, Il2CppStructArray<float> values = null)
		{
			if (values == null)
			{
				values = new Il2CppStructArray<float>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeFloatParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x0008B4C4 File Offset: 0x000896C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 841588, RefRangeEnd = 841590, XrefRangeStart = 841588, XrefRangeEnd = 841590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeIntParams(ComputeShader computeShader, int nameID, Il2CppStructArray<int> values = null)
		{
			if (values == null)
			{
				values = new Il2CppStructArray<int>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(values);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeIntParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x0008B560 File Offset: 0x00089760
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842559, RefRangeEnd = 842561, XrefRangeStart = 842556, XrefRangeEnd = 842559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_String_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x0008B5F8 File Offset: 0x000897F8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 842563, RefRangeEnd = 842579, XrefRangeStart = 842561, XrefRangeEnd = 842563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x0008B68C File Offset: 0x0008988C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 842581, RefRangeEnd = 842591, XrefRangeStart = 842579, XrefRangeEnd = 842581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x0008B734 File Offset: 0x00089934
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 841594, RefRangeEnd = 841636, XrefRangeStart = 841594, XrefRangeEnd = 841636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, GraphicsBuffer buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeBufferParam_Public_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x0008B7CC File Offset: 0x000899CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 841638, RefRangeEnd = 841639, XrefRangeStart = 841638, XrefRangeEnd = 841639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, ComputeBuffer buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeConstantBufferParam_Public_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x0008B878 File Offset: 0x00089A78
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 841641, RefRangeEnd = 841665, XrefRangeStart = 841641, XrefRangeEnd = 841665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DispatchCompute(ComputeShader computeShader, int kernelIndex, int threadGroupsX, int threadGroupsY, int threadGroupsZ)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kernelIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsX;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsY;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadGroupsZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DispatchCompute_Public_Void_ComputeShader_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x0008B920 File Offset: 0x00089B20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842615, RefRangeEnd = 842619, XrefRangeStart = 842591, XrefRangeEnd = 842615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x0008B9E4 File Offset: 0x00089BE4
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 842620, RefRangeEnd = 842642, XrefRangeStart = 842619, XrefRangeEnd = 842620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x0008BA90 File Offset: 0x00089C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842642, XrefRangeEnd = 842643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x0008BB28 File Offset: 0x00089D28
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 842644, RefRangeEnd = 842657, XrefRangeStart = 842643, XrefRangeEnd = 842644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0008BBAC File Offset: 0x00089DAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842692, RefRangeEnd = 842694, XrefRangeStart = 842657, XrefRangeEnd = 842692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderer(Renderer renderer, Material material, int submeshIndex, int shaderPass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x0008BC44 File Offset: 0x00089E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842694, XrefRangeEnd = 842695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderer(Renderer renderer, Material material, int submeshIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x0008BCC8 File Offset: 0x00089EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842696, RefRangeEnd = 842697, XrefRangeStart = 842695, XrefRangeEnd = 842696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRenderer(Renderer renderer, Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x0008BD3C File Offset: 0x00089F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842699, RefRangeEnd = 842700, XrefRangeStart = 842697, XrefRangeEnd = 842699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawRendererList(UnityEngine.Rendering.RendererUtils.RendererList rendererList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawRendererList_Public_Void_RendererList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x0008BD90 File Offset: 0x00089F90
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 842708, RefRangeEnd = 842721, XrefRangeStart = 842700, XrefRangeEnd = 842708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instanceCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x0008BE60 File Offset: 0x0008A060
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842729, RefRangeEnd = 842733, XrefRangeStart = 842721, XrefRangeEnd = 842729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instanceCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x0008BF18 File Offset: 0x0008A118
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 842741, RefRangeEnd = 842745, XrefRangeStart = 842733, XrefRangeEnd = 842741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawProcedural(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x0008BFC0 File Offset: 0x0008A1C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842762, RefRangeEnd = 842763, XrefRangeStart = 842745, XrefRangeEnd = 842762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matrices);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawMeshInstanced_Public_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x0008C09C File Offset: 0x0008A29C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842765, RefRangeEnd = 842766, XrefRangeStart = 842763, XrefRangeEnd = 842765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawOcclusionMesh(RectInt normalizedCamViewport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref normalizedCamViewport;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_DrawOcclusionMesh_Public_Void_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x0008C0F0 File Offset: 0x0008A2F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 842770, RefRangeEnd = 842776, XrefRangeStart = 842766, XrefRangeEnd = 842770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRandomWriteTarget(int index, GraphicsBuffer buffer, bool preserveCounterValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveCounterValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRandomWriteTarget_Public_Void_Int32_GraphicsBuffer_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x0008C170 File Offset: 0x0008A370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842781, RefRangeEnd = 842782, XrefRangeStart = 842776, XrefRangeEnd = 842781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(Texture source, RenderTargetIdentifier dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x0008C1DC File Offset: 0x0008A3DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842787, RefRangeEnd = 842789, XrefRangeStart = 842782, XrefRangeEnd = 842787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(Texture source, RenderTargetIdentifier dest, Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x0008C260 File Offset: 0x0008A460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842794, RefRangeEnd = 842795, XrefRangeStart = 842789, XrefRangeEnd = 842794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x0008C2C8 File Offset: 0x0008A4C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842800, RefRangeEnd = 842801, XrefRangeStart = 842795, XrefRangeEnd = 842800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x0008C348 File Offset: 0x0008A548
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 842806, RefRangeEnd = 842812, XrefRangeStart = 842801, XrefRangeEnd = 842806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x0008C3DC File Offset: 0x0008A5DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 842815, RefRangeEnd = 842816, XrefRangeStart = 842812, XrefRangeEnd = 842815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalFloat(string name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalFloat_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x0008C448 File Offset: 0x0008A648
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 842819, RefRangeEnd = 842822, XrefRangeStart = 842816, XrefRangeEnd = 842819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalInteger(string name, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalInteger_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x0008C4B4 File Offset: 0x0008A6B4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 842825, RefRangeEnd = 842831, XrefRangeStart = 842822, XrefRangeEnd = 842825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalVector(string name, Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Public_Void_String_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x0008C520 File Offset: 0x0008A720
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 842834, RefRangeEnd = 842842, XrefRangeStart = 842831, XrefRangeEnd = 842834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalTexture(string name, RenderTargetIdentifier value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_String_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x0008C58C File Offset: 0x0008A78C
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 842844, RefRangeEnd = 842895, XrefRangeStart = 842842, XrefRangeEnd = 842844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalTexture(int nameID, RenderTargetIdentifier value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x0008C5F4 File Offset: 0x0008A7F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842895, XrefRangeEnd = 842897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalTexture(int nameID, RenderTargetIdentifier value, RenderTextureSubElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref element;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_RenderTextureSubElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x0008C670 File Offset: 0x0008A870
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 842310, RefRangeEnd = 842321, XrefRangeStart = 842310, XrefRangeEnd = 842321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalBuffer(int nameID, ComputeBuffer value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalBuffer_Public_Void_Int32_ComputeBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x0008C6DC File Offset: 0x0008A8DC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 842374, RefRangeEnd = 842379, XrefRangeStart = 842374, XrefRangeEnd = 842379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalConstantBuffer(ComputeBuffer buffer, int nameID, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x0008C770 File Offset: 0x0008A970
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842900, RefRangeEnd = 842902, XrefRangeStart = 842897, XrefRangeEnd = 842900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalConstantBuffer(ComputeBuffer buffer, string name, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x0008C808 File Offset: 0x0008AA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSinglePassStereo(SinglePassStereoMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetSinglePassStereo_Public_Void_SinglePassStereoMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x0008C85C File Offset: 0x0008AA5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 842916, RefRangeEnd = 842918, XrefRangeStart = 842902, XrefRangeEnd = 842916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IssuePluginEventAndData(IntPtr callback, int eventID, IntPtr data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref callback;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_IssuePluginEventAndData_Public_Void_IntPtr_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x0008C8D8 File Offset: 0x0008AAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842918, XrefRangeEnd = 842920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetComputeMatrixParam_Injected(ComputeShader computeShader, int nameID, ref Matrix4x4 val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameID;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetComputeMatrixParam_Injected_Private_Void_ComputeShader_Int32_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x0008C958 File Offset: 0x0008AB58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842920, XrefRangeEnd = 842922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawMesh_Injected(Mesh mesh, ref Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Void_Mesh_byref_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x0008CA1C File Offset: 0x0008AC1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842922, XrefRangeEnd = 842924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawRendererList_Injected(ref UnityEngine.Rendering.RendererUtils.RendererList rendererList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rendererList;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawRendererList_Injected_Private_Void_byref_RendererList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x0008CA74 File Offset: 0x0008AC74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842924, XrefRangeEnd = 842926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawProcedural_Injected(ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int vertexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &matrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shaderPass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topology;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vertexCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref instanceCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawProcedural_Injected_Private_Void_byref_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x0008CB48 File Offset: 0x0008AD48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842926, XrefRangeEnd = 842928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Internal_DrawOcclusionMesh_Injected(ref RectInt normalizedCamViewport)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &normalizedCamViewport;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Injected_Private_Void_byref_RectInt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x0008CBA0 File Offset: 0x0008ADA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842928, XrefRangeEnd = 842930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewport_Injected(ref Rect pixelRect)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pixelRect;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetViewport_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x0008CBF8 File Offset: 0x0008ADF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842930, XrefRangeEnd = 842932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableScissorRect_Injected(ref Rect scissor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scissor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_EnableScissorRect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x0008CC50 File Offset: 0x0008AE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842932, XrefRangeEnd = 842934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit_Texture_Injected(Texture source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceDepthSlice;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destDepthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Texture_Injected_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x0008CD38 File Offset: 0x0008AF38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842934, XrefRangeEnd = 842936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blit_Identifier_Injected(ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, Material mat, int pass, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &source;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dest;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceDepthSlice;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destDepthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_Blit_Identifier_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x0008CE1C File Offset: 0x0008B01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842936, XrefRangeEnd = 842938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetTemporaryRTWithDescriptor_Injected(int nameID, ref RenderTextureDescriptor desc, FilterMode filter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &desc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Injected_Private_Void_Int32_byref_RenderTextureDescriptor_FilterMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x0008CE98 File Offset: 0x0008B098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842938, XrefRangeEnd = 842940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderTarget_Injected(RTClearFlags clearFlags, ref Color backgroundColor, float depth, uint stencil)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref clearFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &backgroundColor;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencil;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Injected_Private_Void_RTClearFlags_byref_Color_Single_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x0008CF28 File Offset: 0x0008B128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842940, XrefRangeEnd = 842942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalVector_Injected(int nameID, ref Vector4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Injected_Private_Void_Int32_byref_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x0008CF90 File Offset: 0x0008B190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842942, XrefRangeEnd = 842944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalColor_Injected(int nameID, ref Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalColor_Injected_Private_Void_Int32_byref_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x0008CFF8 File Offset: 0x0008B1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842944, XrefRangeEnd = 842946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGlobalMatrix_Injected(int nameID, ref Matrix4x4 value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrix_Injected_Private_Void_Int32_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x0008D060 File Offset: 0x0008B260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842946, XrefRangeEnd = 842948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewProjectionMatrices_Injected(ref Matrix4x4 view, ref Matrix4x4 proj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &view;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &proj;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetViewProjectionMatrices_Injected_Private_Void_byref_Matrix4x4_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x0008D0CC File Offset: 0x0008B2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842948, XrefRangeEnd = 842950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetSingle_Internal_Injected(ref RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &rt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x0008D170 File Offset: 0x0008B370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842950, XrefRangeEnd = 842952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetColorDepth_Internal_Injected(ref RenderTargetIdentifier color, ref RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorLoadAction;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorStoreAction;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x0008D238 File Offset: 0x0008B438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 842952, XrefRangeEnd = 842954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderTargetMultiSubtarget_Injected(Il2CppStructArray<RenderTargetIdentifier> colors, ref RenderTargetIdentifier depth, Il2CppStructArray<RenderBufferLoadAction> colorLoadActions, Il2CppStructArray<RenderBufferStoreAction> colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(colors);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorLoadActions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(colorStoreActions);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthLoadAction;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthStoreAction;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommandBuffer.NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Injected_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_byref_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x0008D335 File Offset: 0x0008B535
		public void SetComputeFloatParams(ComputeShader computeShader, int nameID, params float[] values)
		{
			this.SetComputeFloatParams(computeShader, nameID, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x0008D34E File Offset: 0x0008B54E
		public void SetComputeIntParams(ComputeShader computeShader, int nameID, params int[] values)
		{
			this.SetComputeIntParams(computeShader, nameID, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x0008D368 File Offset: 0x0008B568
		// Note: this type is marked as 'beforefieldinit'.
		static CommandBuffer()
		{
			Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CommandBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr);
			CommandBuffer.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, "m_Ptr");
			CommandBuffer.NativeMethodInfoPtr_Internal_SetSinglePassStereo_Private_Void_SinglePassStereoMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666437);
			CommandBuffer.NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666438);
			CommandBuffer.NativeMethodInfoPtr_CreateGPUFence_Internal_Private_IntPtr_GraphicsFenceType_SynchronisationStageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666439);
			CommandBuffer.NativeMethodInfoPtr_WaitOnGPUFence_Internal_Private_Void_IntPtr_SynchronisationStageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666440);
			CommandBuffer.NativeMethodInfoPtr_ReleaseBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666441);
			CommandBuffer.NativeMethodInfoPtr_SetComputeFloatParam_Public_Void_ComputeShader_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666442);
			CommandBuffer.NativeMethodInfoPtr_SetComputeIntParam_Public_Void_ComputeShader_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666443);
			CommandBuffer.NativeMethodInfoPtr_SetComputeMatrixParam_Public_Void_ComputeShader_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666444);
			CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeFloats_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666445);
			CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeInts_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666446);
			CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeTextureParam_Private_Void_ComputeShader_Int32_Int32_byref_RenderTargetIdentifier_Int32_RenderTextureSubElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666447);
			CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeGraphicsBufferParam_Private_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666448);
			CommandBuffer.NativeMethodInfoPtr_Internal_SetComputeConstantComputeBufferParam_Private_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666449);
			CommandBuffer.NativeMethodInfoPtr_Internal_DispatchCompute_Private_Void_ComputeShader_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666450);
			CommandBuffer.NativeMethodInfoPtr_set_name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666451);
			CommandBuffer.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666452);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawMesh_Private_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666453);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawRenderer_Private_Void_Renderer_Material_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666454);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawRendererList_Private_Void_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666455);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawProcedural_Private_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666456);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666457);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Private_Void_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666458);
			CommandBuffer.NativeMethodInfoPtr_SetRandomWriteTarget_GraphicsBuffer_Private_Void_Int32_GraphicsBuffer_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666459);
			CommandBuffer.NativeMethodInfoPtr_ClearRandomWriteTargets_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666460);
			CommandBuffer.NativeMethodInfoPtr_SetViewport_Public_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666461);
			CommandBuffer.NativeMethodInfoPtr_EnableScissorRect_Public_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666462);
			CommandBuffer.NativeMethodInfoPtr_DisableScissorRect_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666463);
			CommandBuffer.NativeMethodInfoPtr_Blit_Texture_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666464);
			CommandBuffer.NativeMethodInfoPtr_Blit_Identifier_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666465);
			CommandBuffer.NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Private_Void_Int32_RenderTextureDescriptor_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666466);
			CommandBuffer.NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666467);
			CommandBuffer.NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666468);
			CommandBuffer.NativeMethodInfoPtr_ReleaseTemporaryRT_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666469);
			CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_RTClearFlags_Color_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666470);
			CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666471);
			CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666472);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalFloat_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666473);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalInt_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666474);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalInteger_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666475);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Public_Void_Int32_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666476);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalColor_Public_Void_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666477);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrix_Public_Void_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666478);
			CommandBuffer.NativeMethodInfoPtr_EnableShaderKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666479);
			CommandBuffer.NativeMethodInfoPtr_DisableShaderKeyword_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666480);
			CommandBuffer.NativeMethodInfoPtr_SetViewProjectionMatrices_Public_Void_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666481);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalDepthBias_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666482);
			CommandBuffer.NativeMethodInfoPtr_SetExecutionFlags_Public_Void_CommandBufferExecutionFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666483);
			CommandBuffer.NativeMethodInfoPtr_ValidateAgainstExecutionFlags_Private_Boolean_CommandBufferExecutionFlags_CommandBufferExecutionFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666484);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalFloatArray_Public_Void_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666485);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666486);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666487);
			CommandBuffer.NativeMethodInfoPtr_SetLateLatchProjectionMatrices_Public_Void_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666488);
			CommandBuffer.NativeMethodInfoPtr_MarkLateLatchMatrixShaderPropertyID_Public_Void_CameraLateLatchMatrixType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666489);
			CommandBuffer.NativeMethodInfoPtr_UnmarkLateLatchMatrix_Public_Void_CameraLateLatchMatrixType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666490);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Impl_Private_Void_Int32_byref_RenderTargetIdentifier_RenderTextureSubElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666491);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalBufferInternal_Private_Void_Int32_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666492);
			CommandBuffer.NativeMethodInfoPtr_BeginSample_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666493);
			CommandBuffer.NativeMethodInfoPtr_EndSample_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666494);
			CommandBuffer.NativeMethodInfoPtr_BeginSample_Public_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666495);
			CommandBuffer.NativeMethodInfoPtr_EndSample_Public_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666496);
			CommandBuffer.NativeMethodInfoPtr_BeginSample_CustomSampler_Private_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666497);
			CommandBuffer.NativeMethodInfoPtr_EndSample_CustomSampler_Private_Void_CustomSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666498);
			CommandBuffer.NativeMethodInfoPtr_IssuePluginEventAndDataInternal_Private_Void_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666499);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBufferInternal_Private_Void_ComputeBuffer_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666500);
			CommandBuffer.NativeMethodInfoPtr_SetInstanceMultiplier_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666501);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666502);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666503);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666504);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666505);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666506);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666507);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666508);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666509);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Private_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666510);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Private_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666511);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666512);
			CommandBuffer.NativeMethodInfoPtr_SetBufferData_Public_Void_ComputeBuffer_Array_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666513);
			CommandBuffer.NativeMethodInfoPtr_InternalSetComputeBufferData_Private_Void_ComputeBuffer_Array_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666514);
			CommandBuffer.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666515);
			CommandBuffer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666516);
			CommandBuffer.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666517);
			CommandBuffer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666518);
			CommandBuffer.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666519);
			CommandBuffer.NativeMethodInfoPtr_CreateAsyncGraphicsFence_Public_GraphicsFence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666520);
			CommandBuffer.NativeMethodInfoPtr_CreateGraphicsFence_Public_GraphicsFence_GraphicsFenceType_SynchronisationStageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666521);
			CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666522);
			CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666523);
			CommandBuffer.NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStageFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666524);
			CommandBuffer.NativeMethodInfoPtr_SetComputeFloatParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666525);
			CommandBuffer.NativeMethodInfoPtr_SetComputeIntParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666526);
			CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_String_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666527);
			CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666528);
			CommandBuffer.NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666529);
			CommandBuffer.NativeMethodInfoPtr_SetComputeBufferParam_Public_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666530);
			CommandBuffer.NativeMethodInfoPtr_SetComputeConstantBufferParam_Public_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666531);
			CommandBuffer.NativeMethodInfoPtr_DispatchCompute_Public_Void_ComputeShader_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666532);
			CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666533);
			CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666534);
			CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666535);
			CommandBuffer.NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666536);
			CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666537);
			CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666538);
			CommandBuffer.NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666539);
			CommandBuffer.NativeMethodInfoPtr_DrawRendererList_Public_Void_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666540);
			CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666541);
			CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666542);
			CommandBuffer.NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666543);
			CommandBuffer.NativeMethodInfoPtr_DrawMeshInstanced_Public_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666544);
			CommandBuffer.NativeMethodInfoPtr_DrawOcclusionMesh_Public_Void_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666545);
			CommandBuffer.NativeMethodInfoPtr_SetRandomWriteTarget_Public_Void_Int32_GraphicsBuffer_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666546);
			CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666547);
			CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666548);
			CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666549);
			CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666550);
			CommandBuffer.NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666551);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalFloat_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666552);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalInteger_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666553);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Public_Void_String_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666554);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_String_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666555);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666556);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_RenderTextureSubElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666557);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalBuffer_Public_Void_Int32_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666558);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666559);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666560);
			CommandBuffer.NativeMethodInfoPtr_SetSinglePassStereo_Public_Void_SinglePassStereoMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666561);
			CommandBuffer.NativeMethodInfoPtr_IssuePluginEventAndData_Public_Void_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666562);
			CommandBuffer.NativeMethodInfoPtr_SetComputeMatrixParam_Injected_Private_Void_ComputeShader_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666563);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Void_Mesh_byref_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666564);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawRendererList_Injected_Private_Void_byref_RendererList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666565);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawProcedural_Injected_Private_Void_byref_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666566);
			CommandBuffer.NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Injected_Private_Void_byref_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666567);
			CommandBuffer.NativeMethodInfoPtr_SetViewport_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666568);
			CommandBuffer.NativeMethodInfoPtr_EnableScissorRect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666569);
			CommandBuffer.NativeMethodInfoPtr_Blit_Texture_Injected_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666570);
			CommandBuffer.NativeMethodInfoPtr_Blit_Identifier_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666571);
			CommandBuffer.NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Injected_Private_Void_Int32_byref_RenderTextureDescriptor_FilterMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666572);
			CommandBuffer.NativeMethodInfoPtr_ClearRenderTarget_Injected_Private_Void_RTClearFlags_byref_Color_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666573);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalVector_Injected_Private_Void_Int32_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666574);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalColor_Injected_Private_Void_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666575);
			CommandBuffer.NativeMethodInfoPtr_SetGlobalMatrix_Injected_Private_Void_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666576);
			CommandBuffer.NativeMethodInfoPtr_SetViewProjectionMatrices_Injected_Private_Void_byref_Matrix4x4_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666577);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666578);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666579);
			CommandBuffer.NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Injected_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_byref_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommandBuffer>.NativeClassPtr, 100666580);
			CommandBuffer.WaitAllAsyncReadbackRequestsDelegateField = IL2CPP.ResolveICall<CommandBuffer.WaitAllAsyncReadbackRequestsDelegate>("UnityEngine.Rendering.CommandBuffer::WaitAllAsyncReadbackRequests");
			CommandBuffer.Internal_RequestAsyncReadback_1DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_1Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_1");
			CommandBuffer.Internal_RequestAsyncReadback_2DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_2Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_2");
			CommandBuffer.Internal_RequestAsyncReadback_3DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_3Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_3");
			CommandBuffer.Internal_RequestAsyncReadback_4DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_4Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_4");
			CommandBuffer.Internal_RequestAsyncReadback_5DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_5Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_5");
			CommandBuffer.Internal_RequestAsyncReadback_6DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_6Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_6");
			CommandBuffer.Internal_RequestAsyncReadback_7DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_7Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_7");
			CommandBuffer.Internal_RequestAsyncReadback_8DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_8Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_8");
			CommandBuffer.Internal_RequestAsyncReadback_9DelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_RequestAsyncReadback_9Delegate>("UnityEngine.Rendering.CommandBuffer::Internal_RequestAsyncReadback_9");
			CommandBuffer.SetInvertCullingDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetInvertCullingDelegate>("UnityEngine.Rendering.CommandBuffer::SetInvertCulling");
			CommandBuffer.SetComputeVectorArrayParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetComputeVectorArrayParamDelegate>("UnityEngine.Rendering.CommandBuffer::SetComputeVectorArrayParam");
			CommandBuffer.SetComputeMatrixArrayParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetComputeMatrixArrayParamDelegate>("UnityEngine.Rendering.CommandBuffer::SetComputeMatrixArrayParam");
			CommandBuffer.Internal_SetComputeBufferParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetComputeBufferParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetComputeBufferParam");
			CommandBuffer.Internal_SetComputeConstantGraphicsBufferParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetComputeConstantGraphicsBufferParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetComputeConstantGraphicsBufferParam");
			CommandBuffer.Internal_DispatchComputeIndirectDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DispatchComputeIndirectDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DispatchComputeIndirect");
			CommandBuffer.Internal_DispatchComputeIndirectGraphicsBufferDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DispatchComputeIndirectGraphicsBufferDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DispatchComputeIndirectGraphicsBuffer");
			CommandBuffer.Internal_SetRayTracingBufferParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingBufferParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingBufferParam");
			CommandBuffer.Internal_SetRayTracingConstantComputeBufferParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingConstantComputeBufferParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingConstantComputeBufferParam");
			CommandBuffer.Internal_SetRayTracingConstantGraphicsBufferParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingConstantGraphicsBufferParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingConstantGraphicsBufferParam");
			CommandBuffer.Internal_SetRayTracingTextureParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingTextureParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingTextureParam");
			CommandBuffer.Internal_SetRayTracingFloatParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingFloatParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingFloatParam");
			CommandBuffer.Internal_SetRayTracingIntParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingIntParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingIntParam");
			CommandBuffer.Internal_SetRayTracingVectorArrayParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingVectorArrayParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingVectorArrayParam");
			CommandBuffer.Internal_SetRayTracingMatrixArrayParamDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingMatrixArrayParamDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingMatrixArrayParam");
			CommandBuffer.Internal_SetRayTracingFloatsDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingFloatsDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingFloats");
			CommandBuffer.Internal_SetRayTracingIntsDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingIntsDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingInts");
			CommandBuffer.Internal_SetRayTracingAccelerationStructureDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingAccelerationStructureDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingAccelerationStructure");
			CommandBuffer.SetRayTracingShaderPassDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetRayTracingShaderPassDelegate>("UnityEngine.Rendering.CommandBuffer::SetRayTracingShaderPass");
			CommandBuffer.Internal_DispatchRaysDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DispatchRaysDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DispatchRays");
			CommandBuffer.Internal_ResolveAntiAliasedSurfaceDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_ResolveAntiAliasedSurfaceDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_ResolveAntiAliasedSurface");
			CommandBuffer.CopyCounterValueCCDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyCounterValueCCDelegate>("UnityEngine.Rendering.CommandBuffer::CopyCounterValueCC");
			CommandBuffer.CopyCounterValueGCDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyCounterValueGCDelegate>("UnityEngine.Rendering.CommandBuffer::CopyCounterValueGC");
			CommandBuffer.CopyCounterValueCGDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyCounterValueCGDelegate>("UnityEngine.Rendering.CommandBuffer::CopyCounterValueCG");
			CommandBuffer.CopyCounterValueGGDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyCounterValueGGDelegate>("UnityEngine.Rendering.CommandBuffer::CopyCounterValueGG");
			CommandBuffer.get_nameDelegateField = IL2CPP.ResolveICall<CommandBuffer.get_nameDelegate>("UnityEngine.Rendering.CommandBuffer::get_name");
			CommandBuffer.get_sizeInBytesDelegateField = IL2CPP.ResolveICall<CommandBuffer.get_sizeInBytesDelegate>("UnityEngine.Rendering.CommandBuffer::get_sizeInBytes");
			CommandBuffer.Internal_DrawMeshInstancedProceduralDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawMeshInstancedProceduralDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawMeshInstancedProcedural");
			CommandBuffer.Internal_DrawMeshInstancedIndirectDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawMeshInstancedIndirectDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawMeshInstancedIndirect");
			CommandBuffer.Internal_DrawMeshInstancedIndirectGraphicsBufferDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawMeshInstancedIndirectGraphicsBufferDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawMeshInstancedIndirectGraphicsBuffer");
			CommandBuffer.SetRandomWriteTarget_TextureDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetRandomWriteTarget_TextureDelegate>("UnityEngine.Rendering.CommandBuffer::SetRandomWriteTarget_Texture");
			CommandBuffer.SetRandomWriteTarget_BufferDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetRandomWriteTarget_BufferDelegate>("UnityEngine.Rendering.CommandBuffer::SetRandomWriteTarget_Buffer");
			CommandBuffer.CopyTexture_InternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyTexture_InternalDelegate>("UnityEngine.Rendering.CommandBuffer::CopyTexture_Internal");
			CommandBuffer.GetTemporaryRTDelegateField = IL2CPP.ResolveICall<CommandBuffer.GetTemporaryRTDelegate>("UnityEngine.Rendering.CommandBuffer::GetTemporaryRT");
			CommandBuffer.GetTemporaryRTArrayDelegateField = IL2CPP.ResolveICall<CommandBuffer.GetTemporaryRTArrayDelegate>("UnityEngine.Rendering.CommandBuffer::GetTemporaryRTArray");
			CommandBuffer.SetGlobalFloatArrayListImplDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetGlobalFloatArrayListImplDelegate>("UnityEngine.Rendering.CommandBuffer::SetGlobalFloatArrayListImpl");
			CommandBuffer.SetGlobalVectorArrayListImplDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetGlobalVectorArrayListImplDelegate>("UnityEngine.Rendering.CommandBuffer::SetGlobalVectorArrayListImpl");
			CommandBuffer.SetGlobalMatrixArrayListImplDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetGlobalMatrixArrayListImplDelegate>("UnityEngine.Rendering.CommandBuffer::SetGlobalMatrixArrayListImpl");
			CommandBuffer.SetGlobalGraphicsBufferInternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetGlobalGraphicsBufferInternalDelegate>("UnityEngine.Rendering.CommandBuffer::SetGlobalGraphicsBufferInternal");
			CommandBuffer.SetShadowSamplingMode_ImplDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetShadowSamplingMode_ImplDelegate>("UnityEngine.Rendering.CommandBuffer::SetShadowSamplingMode_Impl");
			CommandBuffer.IssuePluginEventInternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.IssuePluginEventInternalDelegate>("UnityEngine.Rendering.CommandBuffer::IssuePluginEventInternal");
			CommandBuffer.IssuePluginCustomBlitInternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.IssuePluginCustomBlitInternalDelegate>("UnityEngine.Rendering.CommandBuffer::IssuePluginCustomBlitInternal");
			CommandBuffer.IssuePluginCustomTextureUpdateInternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.IssuePluginCustomTextureUpdateInternalDelegate>("UnityEngine.Rendering.CommandBuffer::IssuePluginCustomTextureUpdateInternal");
			CommandBuffer.SetGlobalConstantGraphicsBufferInternalDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetGlobalConstantGraphicsBufferInternalDelegate>("UnityEngine.Rendering.CommandBuffer::SetGlobalConstantGraphicsBufferInternal");
			CommandBuffer.InternalSetComputeBufferNativeDataDelegateField = IL2CPP.ResolveICall<CommandBuffer.InternalSetComputeBufferNativeDataDelegate>("UnityEngine.Rendering.CommandBuffer::InternalSetComputeBufferNativeData");
			CommandBuffer.InternalSetComputeBufferCounterValueDelegateField = IL2CPP.ResolveICall<CommandBuffer.InternalSetComputeBufferCounterValueDelegate>("UnityEngine.Rendering.CommandBuffer::InternalSetComputeBufferCounterValue");
			CommandBuffer.InternalSetGraphicsBufferNativeDataDelegateField = IL2CPP.ResolveICall<CommandBuffer.InternalSetGraphicsBufferNativeDataDelegate>("UnityEngine.Rendering.CommandBuffer::InternalSetGraphicsBufferNativeData");
			CommandBuffer.InternalSetGraphicsBufferDataDelegateField = IL2CPP.ResolveICall<CommandBuffer.InternalSetGraphicsBufferDataDelegate>("UnityEngine.Rendering.CommandBuffer::InternalSetGraphicsBufferData");
			CommandBuffer.InternalSetGraphicsBufferCounterValueDelegateField = IL2CPP.ResolveICall<CommandBuffer.InternalSetGraphicsBufferCounterValueDelegate>("UnityEngine.Rendering.CommandBuffer::InternalSetGraphicsBufferCounterValue");
			CommandBuffer.CopyBufferImplDelegateField = IL2CPP.ResolveICall<CommandBuffer.CopyBufferImplDelegate>("UnityEngine.Rendering.CommandBuffer::CopyBufferImpl");
			CommandBuffer.ConvertTexture_Internal_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.ConvertTexture_Internal_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::ConvertTexture_Internal_Injected");
			CommandBuffer.SetComputeVectorParam_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetComputeVectorParam_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::SetComputeVectorParam_Injected");
			CommandBuffer.Internal_SetRayTracingVectorParam_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingVectorParam_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingVectorParam_Injected");
			CommandBuffer.Internal_SetRayTracingMatrixParam_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_SetRayTracingMatrixParam_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_SetRayTracingMatrixParam_Injected");
			CommandBuffer.Internal_BuildRayTracingAccelerationStructure_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_BuildRayTracingAccelerationStructure_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_BuildRayTracingAccelerationStructure_Injected");
			CommandBuffer.Internal_GenerateMips_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_GenerateMips_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_GenerateMips_Injected");
			CommandBuffer.Internal_DrawProceduralIndexed_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawProceduralIndexed_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawProceduralIndexed_Injected");
			CommandBuffer.Internal_DrawProceduralIndirect_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawProceduralIndirect_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawProceduralIndirect_Injected");
			CommandBuffer.Internal_DrawProceduralIndexedIndirect_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawProceduralIndexedIndirect_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawProceduralIndexedIndirect_Injected");
			CommandBuffer.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawProceduralIndirectGraphicsBuffer_Injected");
			CommandBuffer.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected");
			CommandBuffer.SetViewMatrix_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetViewMatrix_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::SetViewMatrix_Injected");
			CommandBuffer.SetProjectionMatrix_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetProjectionMatrix_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::SetProjectionMatrix_Injected");
			CommandBuffer.IncrementUpdateCount_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.IncrementUpdateCount_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::IncrementUpdateCount_Injected");
			CommandBuffer.SetRenderTargetMulti_Internal_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetRenderTargetMulti_Internal_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::SetRenderTargetMulti_Internal_Injected");
			CommandBuffer.SetRenderTargetColorDepthSubtarget_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.SetRenderTargetColorDepthSubtarget_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::SetRenderTargetColorDepthSubtarget_Injected");
			CommandBuffer.Internal_ProcessVTFeedback_InjectedDelegateField = IL2CPP.ResolveICall<CommandBuffer.Internal_ProcessVTFeedback_InjectedDelegate>("UnityEngine.Rendering.CommandBuffer::Internal_ProcessVTFeedback_Injected");
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000039F2 File Offset: 0x00001BF2
		public CommandBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x0008E370 File Offset: 0x0008C570
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x0008E398 File Offset: 0x0008C598
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandBuffer.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommandBuffer.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x0008E3B9 File Offset: 0x0008C5B9
		public void ConvertTexture(RenderTargetIdentifier src, RenderTargetIdentifier dst)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.ConvertTexture_Internal(src, 0, dst, 0);
		}

		// Token: 0x06002B9E RID: 11166 RVA: 0x0008E3D0 File Offset: 0x0008C5D0
		public void ConvertTexture(RenderTargetIdentifier src, int srcElement, RenderTargetIdentifier dst, int dstElement)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.ConvertTexture_Internal(src, srcElement, dst, dstElement);
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x0008E3E8 File Offset: 0x0008C5E8
		public void WaitAllAsyncReadbackRequests()
		{
			CommandBuffer.WaitAllAsyncReadbackRequestsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x0008E3FA File Offset: 0x0008C5FA
		public void RequestAsyncReadback(ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_1(src, callback, null);
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x0008E413 File Offset: 0x0008C613
		public void RequestAsyncReadback(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_8(src, callback, null);
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x0008E42C File Offset: 0x0008C62C
		public void RequestAsyncReadback(ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_2(src, size, offset, callback, null);
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x0008E448 File Offset: 0x0008C648
		public void RequestAsyncReadback(GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_9(src, size, offset, callback, null);
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x0008E464 File Offset: 0x0008C664
		public void RequestAsyncReadback(Texture src, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_3(src, callback, null);
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x0008E47D File Offset: 0x0008C67D
		public void RequestAsyncReadback(Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_4(src, mipIndex, callback, null);
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x0008E497 File Offset: 0x0008C697
		public void RequestAsyncReadback(Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_5(src, mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback, null);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x0008E4C0 File Offset: 0x0008C6C0
		public void RequestAsyncReadback(Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_5(src, mipIndex, dstFormat, callback, null);
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x0008E4DC File Offset: 0x0008C6DC
		public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_6(src, mipIndex, x, width, y, height, z, depth, callback, null);
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x0008E510 File Offset: 0x0008C710
		public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_7(src, mipIndex, x, width, y, height, z, depth, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(dstFormat, QualitySettings.activeColorSpace == ColorSpace.Linear), callback, null);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x0008E550 File Offset: 0x0008C750
		public void RequestAsyncReadback(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_RequestAsyncReadback_7(src, mipIndex, x, width, y, height, z, depth, dstFormat, callback, null);
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeArray<T>(ref Unity.Collections.NativeArray output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, TextureFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x0000386C File Offset: 0x00001A6C
		public void RequestAsyncReadbackIntoNativeSlice<T>(ref Unity.Collections.NativeSlice output, Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback) where T : struct
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x0008E583 File Offset: 0x0008C783
		public unsafe void Internal_RequestAsyncReadback_1(ComputeBuffer src, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_1DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x0008E5B0 File Offset: 0x0008C7B0
		public unsafe void Internal_RequestAsyncReadback_2(ComputeBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_2DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), size, offset, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x0008E5E5 File Offset: 0x0008C7E5
		public unsafe void Internal_RequestAsyncReadback_3(Texture src, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_3DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x0008E612 File Offset: 0x0008C812
		public unsafe void Internal_RequestAsyncReadback_4(Texture src, int mipIndex, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_4DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x0008E643 File Offset: 0x0008C843
		public unsafe void Internal_RequestAsyncReadback_5(Texture src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_5DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, dstFormat, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x0008E678 File Offset: 0x0008C878
		public unsafe void Internal_RequestAsyncReadback_6(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_6DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, x, width, y, height, z, depth, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x0008E6CC File Offset: 0x0008C8CC
		public unsafe void Internal_RequestAsyncReadback_7(Texture src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_7DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), mipIndex, x, width, y, height, z, depth, dstFormat, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x0008E724 File Offset: 0x0008C924
		public unsafe void Internal_RequestAsyncReadback_8(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_8DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x0008E751 File Offset: 0x0008C951
		public unsafe void Internal_RequestAsyncReadback_9(GraphicsBuffer src, int size, int offset, Action<AsyncGPUReadbackRequest> callback, [Optional] AsyncRequestNativeArrayData* nativeArrayData)
		{
			CommandBuffer.Internal_RequestAsyncReadback_9DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), size, offset, IL2CPP.Il2CppObjectBaseToPtr(callback), IL2CPP.Il2CppObjectBaseToPtr(nativeArrayData));
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x0008E786 File Offset: 0x0008C986
		public void SetInvertCulling(bool invertCulling)
		{
			CommandBuffer.SetInvertCullingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), invertCulling);
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x0008E79C File Offset: 0x0008C99C
		public void ConvertTexture_Internal(RenderTargetIdentifier src, int srcElement, RenderTargetIdentifier dst, int dstElement)
		{
			this.ConvertTexture_Internal_Injected(ref src, srcElement, ref dst, dstElement);
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x0008E7AB File Offset: 0x0008C9AB
		public void SetComputeVectorParam(ComputeShader computeShader, int nameID, Vector4 val)
		{
			this.SetComputeVectorParam_Injected(computeShader, nameID, ref val);
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x0008E7B7 File Offset: 0x0008C9B7
		public void SetComputeVectorArrayParam(ComputeShader computeShader, int nameID, Il2CppStructArray<Vector4> values)
		{
			CommandBuffer.SetComputeVectorArrayParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x0008E7DF File Offset: 0x0008C9DF
		public void SetComputeMatrixArrayParam(ComputeShader computeShader, int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			CommandBuffer.SetComputeMatrixArrayParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x0008E807 File Offset: 0x0008CA07
		public void Internal_SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer)
		{
			CommandBuffer.Internal_SetComputeBufferParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), kernelIndex, nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x0008E833 File Offset: 0x0008CA33
		public void Internal_SetComputeConstantGraphicsBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			CommandBuffer.Internal_SetComputeConstantGraphicsBufferParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x0008E863 File Offset: 0x0008CA63
		public void Internal_DispatchComputeIndirect(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset)
		{
			CommandBuffer.Internal_DispatchComputeIndirectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), kernelIndex, IL2CPP.Il2CppObjectBaseToPtr(indirectBuffer), argsOffset);
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x0008E88F File Offset: 0x0008CA8F
		public void Internal_DispatchComputeIndirectGraphicsBuffer(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset)
		{
			CommandBuffer.Internal_DispatchComputeIndirectGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), kernelIndex, IL2CPP.Il2CppObjectBaseToPtr(indirectBuffer), argsOffset);
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x0008E8BB File Offset: 0x0008CABB
		public void Internal_SetRayTracingBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer)
		{
			CommandBuffer.Internal_SetRayTracingBufferParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x0008E8E3 File Offset: 0x0008CAE3
		public void Internal_SetRayTracingConstantComputeBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size)
		{
			CommandBuffer.Internal_SetRayTracingConstantComputeBufferParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x0008E913 File Offset: 0x0008CB13
		public void Internal_SetRayTracingConstantGraphicsBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			CommandBuffer.Internal_SetRayTracingConstantGraphicsBufferParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(buffer), offset, size);
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x0008E943 File Offset: 0x0008CB43
		public void Internal_SetRayTracingTextureParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ref RenderTargetIdentifier rt)
		{
			CommandBuffer.Internal_SetRayTracingTextureParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, ref rt);
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x0008E966 File Offset: 0x0008CB66
		public void Internal_SetRayTracingFloatParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, float val)
		{
			CommandBuffer.Internal_SetRayTracingFloatParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, val);
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x0008E989 File Offset: 0x0008CB89
		public void Internal_SetRayTracingIntParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, int val)
		{
			CommandBuffer.Internal_SetRayTracingIntParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, val);
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x0008E9AC File Offset: 0x0008CBAC
		public void Internal_SetRayTracingVectorParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Vector4 val)
		{
			this.Internal_SetRayTracingVectorParam_Injected(rayTracingShader, nameID, ref val);
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x0008E9B8 File Offset: 0x0008CBB8
		public void Internal_SetRayTracingVectorArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<Vector4> values)
		{
			CommandBuffer.Internal_SetRayTracingVectorArrayParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0008E9E0 File Offset: 0x0008CBE0
		public void Internal_SetRayTracingMatrixParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Matrix4x4 val)
		{
			this.Internal_SetRayTracingMatrixParam_Injected(rayTracingShader, nameID, ref val);
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0008E9EC File Offset: 0x0008CBEC
		public void Internal_SetRayTracingMatrixArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			CommandBuffer.Internal_SetRayTracingMatrixArrayParamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x0008EA14 File Offset: 0x0008CC14
		public void Internal_SetRayTracingFloats(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<float> values)
		{
			CommandBuffer.Internal_SetRayTracingFloatsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x0008EA3C File Offset: 0x0008CC3C
		public void Internal_SetRayTracingInts(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<int> values)
		{
			CommandBuffer.Internal_SetRayTracingIntsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x0008EA64 File Offset: 0x0008CC64
		public void Internal_BuildRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin)
		{
			this.Internal_BuildRayTracingAccelerationStructure_Injected(accelerationStructure, ref relativeOrigin);
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x0008EA6F File Offset: 0x0008CC6F
		public void Internal_SetRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure accelerationStructure)
		{
			CommandBuffer.Internal_SetRayTracingAccelerationStructureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, IL2CPP.Il2CppObjectBaseToPtr(accelerationStructure));
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x0008EA97 File Offset: 0x0008CC97
		public void SetRayTracingShaderPass(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string passName)
		{
			CommandBuffer.SetRayTracingShaderPassDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), IL2CPP.ManagedStringToIl2Cpp(passName));
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x0008EABB File Offset: 0x0008CCBB
		public void Internal_DispatchRays(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string rayGenShaderName, uint width, uint height, uint depth, [Optional] Camera camera)
		{
			CommandBuffer.Internal_DispatchRaysDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), IL2CPP.ManagedStringToIl2Cpp(rayGenShaderName), width, height, depth, IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x0008EAF4 File Offset: 0x0008CCF4
		public void Internal_GenerateMips(RenderTargetIdentifier rt)
		{
			this.Internal_GenerateMips_Injected(ref rt);
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0008EAFE File Offset: 0x0008CCFE
		public void Internal_ResolveAntiAliasedSurface(RenderTexture rt, RenderTexture target)
		{
			CommandBuffer.Internal_ResolveAntiAliasedSurfaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rt), IL2CPP.Il2CppObjectBaseToPtr(target));
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0008EB22 File Offset: 0x0008CD22
		public void CopyCounterValueCC(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes)
		{
			CommandBuffer.CopyCounterValueCCDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0008EB4A File Offset: 0x0008CD4A
		public void CopyCounterValueGC(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes)
		{
			CommandBuffer.CopyCounterValueGCDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0008EB72 File Offset: 0x0008CD72
		public void CopyCounterValueCG(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes)
		{
			CommandBuffer.CopyCounterValueCGDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x0008EB9A File Offset: 0x0008CD9A
		public void CopyCounterValueGG(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes)
		{
			CommandBuffer.CopyCounterValueGGDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst), dstOffsetBytes);
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x0008EBEE File Offset: 0x0008CDEE
		public int sizeInBytes
		{
			get
			{
				return CommandBuffer.get_sizeInBytesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0008EC00 File Offset: 0x0008CE00
		public void Internal_DrawRenderer(Renderer renderer, Material material, int submeshIndex)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_DrawRenderer(renderer, material, submeshIndex, -1);
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x0008EC17 File Offset: 0x0008CE17
		public void Internal_DrawRenderer(Renderer renderer, Material material)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_DrawRenderer(renderer, material, 0);
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x0008EC30 File Offset: 0x0008CE30
		public void Internal_DrawProceduralIndexed(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			this.Internal_DrawProceduralIndexed_Injected(indexBuffer, ref matrix, material, shaderPass, topology, indexCount, instanceCount, properties);
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0008EC51 File Offset: 0x0008CE51
		public void Internal_DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			this.Internal_DrawProceduralIndirect_Injected(ref matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0008EC68 File Offset: 0x0008CE68
		public void Internal_DrawProceduralIndexedIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			this.Internal_DrawProceduralIndexedIndirect_Injected(indexBuffer, ref matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0008EC89 File Offset: 0x0008CE89
		public void Internal_DrawProceduralIndirectGraphicsBuffer(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			this.Internal_DrawProceduralIndirectGraphicsBuffer_Injected(ref matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x0008ECA0 File Offset: 0x0008CEA0
		public void Internal_DrawProceduralIndexedIndirectGraphicsBuffer(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			this.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(indexBuffer, ref matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0008ECC1 File Offset: 0x0008CEC1
		public void Internal_DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawMeshInstancedProceduralDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, count, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x0008ECFC File Offset: 0x0008CEFC
		public void Internal_DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawMeshInstancedIndirectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x0008ED4C File Offset: 0x0008CF4C
		public void Internal_DrawMeshInstancedIndirectGraphicsBuffer(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawMeshInstancedIndirectGraphicsBufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x0008ED99 File Offset: 0x0008CF99
		public void SetRandomWriteTarget_Texture(int index, ref RenderTargetIdentifier rt)
		{
			CommandBuffer.SetRandomWriteTarget_TextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref rt);
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x0008EDB3 File Offset: 0x0008CFB3
		public void SetRandomWriteTarget_Buffer(int index, ComputeBuffer uav, bool preserveCounterValue)
		{
			CommandBuffer.SetRandomWriteTarget_BufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, IL2CPP.Il2CppObjectBaseToPtr(uav), preserveCounterValue);
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x0008EDD8 File Offset: 0x0008CFD8
		public void CopyTexture_Internal(ref RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, ref RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY, int mode)
		{
			CommandBuffer.CopyTexture_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref src, srcElement, srcMip, srcX, srcY, srcWidth, srcHeight, ref dst, dstElement, dstMip, dstX, dstY, mode);
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x0008EE2C File Offset: 0x0008D02C
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale)
		{
			CommandBuffer.GetTemporaryRTDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, width, height, depthBuffer, filter, format, antiAliasing, enableRandomWrite, memorylessMode, useDynamicScale);
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x0008EE74 File Offset: 0x0008D074
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, antiAliasing, enableRandomWrite, memorylessMode, false);
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x0008EE9C File Offset: 0x0008D09C
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, antiAliasing, enableRandomWrite, RenderTextureMemoryless.None);
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x0008EEC0 File Offset: 0x0008D0C0
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, antiAliasing, false, RenderTextureMemoryless.None);
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x0008EEE2 File Offset: 0x0008D0E2
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, 1);
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x0008EEF8 File Offset: 0x0008D0F8
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, readWrite), antiAliasing, enableRandomWrite, memorylessMode, useDynamicScale);
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x0008EF28 File Offset: 0x0008D128
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, readWrite, antiAliasing, enableRandomWrite, memorylessMode, false);
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x0008EF50 File Offset: 0x0008D150
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, readWrite, antiAliasing, enableRandomWrite, RenderTextureMemoryless.None);
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x0008EF78 File Offset: 0x0008D178
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, readWrite, antiAliasing, false);
		}

		// Token: 0x06002C01 RID: 11265 RVA: 0x0008EF9C File Offset: 0x0008D19C
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, format, readWrite, 1);
		}

		// Token: 0x06002C02 RID: 11266 RVA: 0x0008EFBD File Offset: 0x0008D1BD
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter, RenderTextureFormat format)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, RenderTextureReadWrite.Default));
		}

		// Token: 0x06002C03 RID: 11267 RVA: 0x0008EFD6 File Offset: 0x0008D1D6
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer, FilterMode filter)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, filter, SystemInfo.GetGraphicsFormat(UnityEngine.Experimental.Rendering.DefaultFormat.EnumValue0));
		}

		// Token: 0x06002C04 RID: 11268 RVA: 0x0008EFED File Offset: 0x0008D1ED
		public void GetTemporaryRT(int nameID, int width, int height, int depthBuffer)
		{
			this.GetTemporaryRT(nameID, width, height, depthBuffer, FilterMode.Point);
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x0008EFFD File Offset: 0x0008D1FD
		public void GetTemporaryRT(int nameID, int width, int height)
		{
			this.GetTemporaryRT(nameID, width, height, 0);
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x0008F00C File Offset: 0x0008D20C
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite, bool useDynamicScale)
		{
			CommandBuffer.GetTemporaryRTArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, width, height, slices, depthBuffer, filter, format, antiAliasing, enableRandomWrite, useDynamicScale);
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x0008F054 File Offset: 0x0008D254
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, format, antiAliasing, enableRandomWrite, false);
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x0008F07C File Offset: 0x0008D27C
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, format, antiAliasing, false);
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x0008F0A0 File Offset: 0x0008D2A0
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, format, 1);
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x0008F0C4 File Offset: 0x0008D2C4
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, bool enableRandomWrite)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, readWrite), antiAliasing, enableRandomWrite, false);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x0008F0F0 File Offset: 0x0008D2F0
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, readWrite), antiAliasing, false);
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x0008F11C File Offset: 0x0008D31C
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, readWrite), 1, false);
		}

		// Token: 0x06002C0D RID: 11277 RVA: 0x0008F148 File Offset: 0x0008D348
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, RenderTextureFormat format)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, UnityEngine.Experimental.Rendering.GraphicsFormatUtility.GetGraphicsFormat(format, RenderTextureReadWrite.Default), 1, false);
		}

		// Token: 0x06002C0E RID: 11278 RVA: 0x0008F170 File Offset: 0x0008D370
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, filter, SystemInfo.GetGraphicsFormat(UnityEngine.Experimental.Rendering.DefaultFormat.EnumValue0), 1, false);
		}

		// Token: 0x06002C0F RID: 11279 RVA: 0x0008F196 File Offset: 0x0008D396
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices, int depthBuffer)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, depthBuffer, FilterMode.Point);
		}

		// Token: 0x06002C10 RID: 11280 RVA: 0x0008F1A8 File Offset: 0x0008D3A8
		public void GetTemporaryRTArray(int nameID, int width, int height, int slices)
		{
			this.GetTemporaryRTArray(nameID, width, height, slices, 0);
		}

		// Token: 0x06002C11 RID: 11281 RVA: 0x0008F1B8 File Offset: 0x0008D3B8
		public void SetViewMatrix(Matrix4x4 view)
		{
			this.SetViewMatrix_Injected(ref view);
		}

		// Token: 0x06002C12 RID: 11282 RVA: 0x0008F1C2 File Offset: 0x0008D3C2
		public void SetProjectionMatrix(Matrix4x4 proj)
		{
			this.SetProjectionMatrix_Injected(ref proj);
		}

		// Token: 0x06002C13 RID: 11283 RVA: 0x0008F1CC File Offset: 0x0008D3CC
		public void SetGlobalFloatArrayListImpl(int nameID, Object values)
		{
			CommandBuffer.SetGlobalFloatArrayListImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002C14 RID: 11284 RVA: 0x0008F1EB File Offset: 0x0008D3EB
		public void SetGlobalVectorArrayListImpl(int nameID, Object values)
		{
			CommandBuffer.SetGlobalVectorArrayListImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002C15 RID: 11285 RVA: 0x0008F20A File Offset: 0x0008D40A
		public void SetGlobalMatrixArrayListImpl(int nameID, Object values)
		{
			CommandBuffer.SetGlobalMatrixArrayListImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x06002C16 RID: 11286 RVA: 0x0008F229 File Offset: 0x0008D429
		public void SetGlobalGraphicsBufferInternal(int nameID, GraphicsBuffer value)
		{
			CommandBuffer.SetGlobalGraphicsBufferInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(value));
		}

		// Token: 0x06002C17 RID: 11287 RVA: 0x0008F248 File Offset: 0x0008D448
		public void SetShadowSamplingMode_Impl(ref RenderTargetIdentifier shadowmap, ShadowSamplingMode mode)
		{
			CommandBuffer.SetShadowSamplingMode_ImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref shadowmap, mode);
		}

		// Token: 0x06002C18 RID: 11288 RVA: 0x0008F262 File Offset: 0x0008D462
		public void IssuePluginEventInternal(IntPtr callback, int eventID)
		{
			CommandBuffer.IssuePluginEventInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), callback, eventID);
		}

		// Token: 0x06002C19 RID: 11289 RVA: 0x0008F27C File Offset: 0x0008D47C
		public void IssuePluginCustomBlitInternal(IntPtr callback, uint command, ref RenderTargetIdentifier source, ref RenderTargetIdentifier dest, uint commandParam, uint commandFlags)
		{
			CommandBuffer.IssuePluginCustomBlitInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), callback, command, ref source, ref dest, commandParam, commandFlags);
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x0008F2A6 File Offset: 0x0008D4A6
		public void IssuePluginCustomTextureUpdateInternal(IntPtr callback, Texture targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2)
		{
			CommandBuffer.IssuePluginCustomTextureUpdateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), callback, IL2CPP.Il2CppObjectBaseToPtr(targetTexture), userData, useNewUnityRenderingExtTextureUpdateParamsV2);
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x0008F2CD File Offset: 0x0008D4CD
		public void SetGlobalConstantGraphicsBufferInternal(GraphicsBuffer buffer, int nameID, int offset, int size)
		{
			CommandBuffer.SetGlobalConstantGraphicsBufferInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), nameID, offset, size);
		}

		// Token: 0x06002C1C RID: 11292 RVA: 0x0008F2F4 File Offset: 0x0008D4F4
		public void IncrementUpdateCount(RenderTargetIdentifier dest)
		{
			this.IncrementUpdateCount_Injected(ref dest);
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x0008F300 File Offset: 0x0008D500
		public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			bool flag = mipLevel < 0;
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid value for mipLevel ({0})", mipLevel));
			}
			this.SetRenderTargetSingle_Internal(new RenderTargetIdentifier(rt, mipLevel, cubemapFace, 0), RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
		}

		// Token: 0x06002C1E RID: 11294 RVA: 0x0008F349 File Offset: 0x0008D549
		public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.SetRenderTargetColorDepth_Internal(color, depth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderTargetFlags.None);
		}

		// Token: 0x06002C1F RID: 11295 RVA: 0x0008F364 File Offset: 0x0008D564
		public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			bool flag = mipLevel < 0;
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid value for mipLevel ({0})", mipLevel));
			}
			this.SetRenderTargetColorDepth_Internal(new RenderTargetIdentifier(color, mipLevel, CubemapFace.Unknown, 0), depth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderTargetFlags.None);
		}

		// Token: 0x06002C20 RID: 11296 RVA: 0x0008F3B0 File Offset: 0x0008D5B0
		public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			bool flag = mipLevel < 0;
			if (flag)
			{
				throw new ArgumentException(string.Format("Invalid value for mipLevel ({0})", mipLevel));
			}
			this.SetRenderTargetColorDepth_Internal(new RenderTargetIdentifier(color, mipLevel, cubemapFace, 0), depth, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderTargetFlags.None);
		}

		// Token: 0x06002C21 RID: 11297 RVA: 0x0008F3FC File Offset: 0x0008D5FC
		public void SetRenderTarget(Il2CppStructArray<RenderTargetIdentifier> colors, RenderTargetIdentifier depth)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			bool flag = colors.Length < 1;
			if (flag)
			{
				throw new ArgumentException(string.Format("colors.Length must be at least 1, but was {0}", colors.Length));
			}
			bool flag2 = colors.Length > SystemInfo.supportedRenderTargetCount;
			if (flag2)
			{
				throw new ArgumentException(string.Format("colors.Length is {0} and exceeds the maximum number of supported render targets ({1})", colors.Length, SystemInfo.supportedRenderTargetCount));
			}
			this.SetRenderTargetMulti_Internal(colors, depth, null, null, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, RenderTargetFlags.None);
		}

		// Token: 0x06002C22 RID: 11298 RVA: 0x0008F473 File Offset: 0x0008D673
		public void SetRenderTargetMulti_Internal(Il2CppStructArray<RenderTargetIdentifier> colors, RenderTargetIdentifier depth, Il2CppStructArray<RenderBufferLoadAction> colorLoadActions, Il2CppStructArray<RenderBufferStoreAction> colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags)
		{
			this.SetRenderTargetMulti_Internal_Injected(colors, ref depth, colorLoadActions, colorStoreActions, depthLoadAction, depthStoreAction, flags);
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x0008F488 File Offset: 0x0008D688
		public void SetRenderTargetColorDepthSubtarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			this.SetRenderTargetColorDepthSubtarget_Injected(ref color, ref depth, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction, mipLevel, cubemapFace, depthSlice);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x0008F4AC File Offset: 0x0008D6AC
		public void Internal_ProcessVTFeedback(RenderTargetIdentifier rt, IntPtr resolver, int slice, int x, int width, int y, int height, int mip)
		{
			this.Internal_ProcessVTFeedback_Injected(ref rt, resolver, slice, x, width, y, height, mip);
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x0008F4D0 File Offset: 0x0008D6D0
		public void SetBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to RenderingCommandBuffer.SetBufferData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			bool flag3 = managedBufferStartIndex < 0 || graphicsBufferStartIndex < 0 || count < 0 || managedBufferStartIndex + count > data.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException(string.Format("Bad indices/count arguments (managedBufferStartIndex:{0} graphicsBufferStartIndex:{1} count:{2})", managedBufferStartIndex, graphicsBufferStartIndex, count));
			}
			this.InternalSetComputeBufferData(buffer, data, managedBufferStartIndex, graphicsBufferStartIndex, count, Marshal.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0008F578 File Offset: 0x0008D778
		public void SetBufferCounterValue(ComputeBuffer buffer, uint counterValue)
		{
			this.InternalSetComputeBufferCounterValue(buffer, counterValue);
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x0008F584 File Offset: 0x0008D784
		public void InternalSetComputeBufferNativeData(ComputeBuffer buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			CommandBuffer.InternalSetComputeBufferNativeDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), data, nativeBufferStartIndex, graphicsBufferStartIndex, count, elemSize);
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x0008F5B3 File Offset: 0x0008D7B3
		public void InternalSetComputeBufferCounterValue(ComputeBuffer buffer, uint counterValue)
		{
			CommandBuffer.InternalSetComputeBufferCounterValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), counterValue);
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x0008F5D4 File Offset: 0x0008D7D4
		public void SetBufferData(GraphicsBuffer buffer, Array data)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to RenderingCommandBuffer.SetBufferData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			this.InternalSetGraphicsBufferData(buffer, data, 0, 0, data.Length, Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x0008F63C File Offset: 0x0008D83C
		public void SetBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsArrayBlittable(data);
			if (flag2)
			{
				throw new ArgumentException(string.Format("Array passed to RenderingCommandBuffer.SetBufferData(array) must be blittable.\n{0}", Unity.Collections.LowLevel.Unsafe.UnsafeUtility.GetReasonForArrayNonBlittable(data)));
			}
			bool flag3 = managedBufferStartIndex < 0 || graphicsBufferStartIndex < 0 || count < 0 || managedBufferStartIndex + count > data.Length;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException(string.Format("Bad indices/count arguments (managedBufferStartIndex:{0} graphicsBufferStartIndex:{1} count:{2})", managedBufferStartIndex, graphicsBufferStartIndex, count));
			}
			this.InternalSetGraphicsBufferData(buffer, data, managedBufferStartIndex, graphicsBufferStartIndex, count, Marshal.SizeOf(data.GetType().GetElementType()));
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x0008F6E4 File Offset: 0x0008D8E4
		public void SetBufferCounterValue(GraphicsBuffer buffer, uint counterValue)
		{
			this.InternalSetGraphicsBufferCounterValue(buffer, counterValue);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x0008F6F0 File Offset: 0x0008D8F0
		public void InternalSetGraphicsBufferNativeData(GraphicsBuffer buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			CommandBuffer.InternalSetGraphicsBufferNativeDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), data, nativeBufferStartIndex, graphicsBufferStartIndex, count, elemSize);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x0008F71F File Offset: 0x0008D91F
		public void InternalSetGraphicsBufferData(GraphicsBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize)
		{
			CommandBuffer.InternalSetGraphicsBufferDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), IL2CPP.Il2CppObjectBaseToPtr(data), managedBufferStartIndex, graphicsBufferStartIndex, count, elemSize);
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0008F753 File Offset: 0x0008D953
		public void InternalSetGraphicsBufferCounterValue(GraphicsBuffer buffer, uint counterValue)
		{
			CommandBuffer.InternalSetGraphicsBufferCounterValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(buffer), counterValue);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x0008F772 File Offset: 0x0008D972
		public void CopyBufferImpl(GraphicsBuffer source, GraphicsBuffer dest)
		{
			CommandBuffer.CopyBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest));
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x0008F798 File Offset: 0x0008D998
		public GPUFence CreateGPUFence(SynchronisationStage stage)
		{
			return default(GPUFence);
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0008F7B4 File Offset: 0x0008D9B4
		public GPUFence CreateGPUFence()
		{
			return default(GPUFence);
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x0000854F File Offset: 0x0000674F
		public void WaitOnGPUFence(GPUFence fence, SynchronisationStage stage)
		{
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x0000854F File Offset: 0x0000674F
		public void WaitOnGPUFence(GPUFence fence)
		{
		}

		// Token: 0x06002C34 RID: 11316 RVA: 0x0008F7CF File Offset: 0x0008D9CF
		public void SetComputeBufferData(ComputeBuffer buffer, Array data)
		{
			this.SetBufferData(buffer, data);
		}

		// Token: 0x06002C35 RID: 11317 RVA: 0x0008F7DB File Offset: 0x0008D9DB
		public void SetComputeBufferData(ComputeBuffer buffer, Array data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count)
		{
			this.SetBufferData(buffer, data, managedBufferStartIndex, graphicsBufferStartIndex, count);
		}

		// Token: 0x06002C36 RID: 11318 RVA: 0x0008F7EC File Offset: 0x0008D9EC
		public void SetComputeBufferCounterValue(ComputeBuffer buffer, uint counterValue)
		{
			this.SetBufferCounterValue(buffer, counterValue);
		}

		// Token: 0x06002C37 RID: 11319 RVA: 0x0008F7F8 File Offset: 0x0008D9F8
		public GraphicsFence CreateAsyncGraphicsFence(SynchronisationStage stage)
		{
			return this.CreateGraphicsFence(GraphicsFenceType.AsyncQueueSynchronisation, GraphicsFence.TranslateSynchronizationStageToFlags(stage));
		}

		// Token: 0x06002C38 RID: 11320 RVA: 0x0008F817 File Offset: 0x0008DA17
		public void SetComputeFloatParam(ComputeShader computeShader, string name, float val)
		{
			this.SetComputeFloatParam(computeShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C39 RID: 11321 RVA: 0x0008F829 File Offset: 0x0008DA29
		public void SetComputeIntParam(ComputeShader computeShader, string name, int val)
		{
			this.SetComputeIntParam(computeShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C3A RID: 11322 RVA: 0x0008F83B File Offset: 0x0008DA3B
		public void SetComputeVectorParam(ComputeShader computeShader, string name, Vector4 val)
		{
			this.SetComputeVectorParam(computeShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C3B RID: 11323 RVA: 0x0008F84D File Offset: 0x0008DA4D
		public void SetComputeVectorArrayParam(ComputeShader computeShader, string name, Il2CppStructArray<Vector4> values)
		{
			this.SetComputeVectorArrayParam(computeShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x0008F85F File Offset: 0x0008DA5F
		public void SetComputeMatrixParam(ComputeShader computeShader, string name, Matrix4x4 val)
		{
			this.SetComputeMatrixParam(computeShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x0008F871 File Offset: 0x0008DA71
		public void SetComputeMatrixArrayParam(ComputeShader computeShader, string name, Il2CppStructArray<Matrix4x4> values)
		{
			this.SetComputeMatrixArrayParam(computeShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x0008F883 File Offset: 0x0008DA83
		public void SetComputeFloatParams(ComputeShader computeShader, string name, Il2CppStructArray<float> values)
		{
			this.Internal_SetComputeFloats(computeShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x0008F895 File Offset: 0x0008DA95
		public void SetComputeFloatParams(ComputeShader computeShader, string name, params float[] values)
		{
			this.SetComputeFloatParams(computeShader, name, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x0008F8AE File Offset: 0x0008DAAE
		public void SetComputeIntParams(ComputeShader computeShader, string name, Il2CppStructArray<int> values)
		{
			this.Internal_SetComputeInts(computeShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x0008F8C0 File Offset: 0x0008DAC0
		public void SetComputeIntParams(ComputeShader computeShader, string name, params int[] values)
		{
			this.SetComputeIntParams(computeShader, name, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06002C42 RID: 11330 RVA: 0x0008F8D9 File Offset: 0x0008DAD9
		public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel)
		{
			this.Internal_SetComputeTextureParam(computeShader, kernelIndex, Shader.PropertyToID(name), ref rt, mipLevel, RenderTextureSubElement.Default);
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x0008F8F0 File Offset: 0x0008DAF0
		public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, string name, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element)
		{
			this.Internal_SetComputeTextureParam(computeShader, kernelIndex, Shader.PropertyToID(name), ref rt, mipLevel, element);
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x0008F908 File Offset: 0x0008DB08
		public void SetComputeTextureParam(ComputeShader computeShader, int kernelIndex, int nameID, RenderTargetIdentifier rt, int mipLevel, RenderTextureSubElement element)
		{
			this.Internal_SetComputeTextureParam(computeShader, kernelIndex, nameID, ref rt, mipLevel, element);
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x0008F91B File Offset: 0x0008DB1B
		public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, int nameID, ComputeBuffer buffer)
		{
			this.Internal_SetComputeBufferParam(computeShader, kernelIndex, nameID, buffer);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x0008F92A File Offset: 0x0008DB2A
		public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, ComputeBuffer buffer)
		{
			this.Internal_SetComputeBufferParam(computeShader, kernelIndex, Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x0008F93E File Offset: 0x0008DB3E
		public void SetComputeBufferParam(ComputeShader computeShader, int kernelIndex, string name, GraphicsBuffer buffer)
		{
			this.Internal_SetComputeGraphicsBufferParam(computeShader, kernelIndex, Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x0008F952 File Offset: 0x0008DB52
		public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, ComputeBuffer buffer, int offset, int size)
		{
			this.Internal_SetComputeConstantComputeBufferParam(computeShader, Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x0008F968 File Offset: 0x0008DB68
		public void SetComputeConstantBufferParam(ComputeShader computeShader, int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			this.Internal_SetComputeConstantGraphicsBufferParam(computeShader, nameID, buffer, offset, size);
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x0008F979 File Offset: 0x0008DB79
		public void SetComputeConstantBufferParam(ComputeShader computeShader, string name, GraphicsBuffer buffer, int offset, int size)
		{
			this.Internal_SetComputeConstantGraphicsBufferParam(computeShader, Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x0008F98F File Offset: 0x0008DB8F
		public void DispatchCompute(ComputeShader computeShader, int kernelIndex, ComputeBuffer indirectBuffer, uint argsOffset)
		{
			this.Internal_DispatchComputeIndirect(computeShader, kernelIndex, indirectBuffer, argsOffset);
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x0008F99E File Offset: 0x0008DB9E
		public void DispatchCompute(ComputeShader computeShader, int kernelIndex, GraphicsBuffer indirectBuffer, uint argsOffset)
		{
			this.Internal_DispatchComputeIndirectGraphicsBuffer(computeShader, kernelIndex, indirectBuffer, argsOffset);
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x0008F9B0 File Offset: 0x0008DBB0
		public void BuildRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure accelerationStructure)
		{
			Vector3 vector = new Vector3(0f, 0f, 0f);
			this.Internal_BuildRayTracingAccelerationStructure(accelerationStructure, vector);
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x0008F9DD File Offset: 0x0008DBDD
		public void BuildRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure accelerationStructure, Vector3 relativeOrigin)
		{
			this.Internal_BuildRayTracingAccelerationStructure(accelerationStructure, relativeOrigin);
		}

		// Token: 0x06002C4F RID: 11343 RVA: 0x0008F9E9 File Offset: 0x0008DBE9
		public void SetRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure rayTracingAccelerationStructure)
		{
			this.Internal_SetRayTracingAccelerationStructure(rayTracingShader, Shader.PropertyToID(name), rayTracingAccelerationStructure);
		}

		// Token: 0x06002C50 RID: 11344 RVA: 0x0008F9FB File Offset: 0x0008DBFB
		public void SetRayTracingAccelerationStructure(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure rayTracingAccelerationStructure)
		{
			this.Internal_SetRayTracingAccelerationStructure(rayTracingShader, nameID, rayTracingAccelerationStructure);
		}

		// Token: 0x06002C51 RID: 11345 RVA: 0x0008FA08 File Offset: 0x0008DC08
		public void SetRayTracingBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, ComputeBuffer buffer)
		{
			this.Internal_SetRayTracingBufferParam(rayTracingShader, Shader.PropertyToID(name), buffer);
		}

		// Token: 0x06002C52 RID: 11346 RVA: 0x0008FA1A File Offset: 0x0008DC1A
		public void SetRayTracingBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer)
		{
			this.Internal_SetRayTracingBufferParam(rayTracingShader, nameID, buffer);
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x0008FA27 File Offset: 0x0008DC27
		public void SetRayTracingConstantBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ComputeBuffer buffer, int offset, int size)
		{
			this.Internal_SetRayTracingConstantComputeBufferParam(rayTracingShader, nameID, buffer, offset, size);
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x0008FA38 File Offset: 0x0008DC38
		public void SetRayTracingConstantBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, ComputeBuffer buffer, int offset, int size)
		{
			this.Internal_SetRayTracingConstantComputeBufferParam(rayTracingShader, Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x0008FA4E File Offset: 0x0008DC4E
		public void SetRayTracingConstantBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, GraphicsBuffer buffer, int offset, int size)
		{
			this.Internal_SetRayTracingConstantGraphicsBufferParam(rayTracingShader, nameID, buffer, offset, size);
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x0008FA5F File Offset: 0x0008DC5F
		public void SetRayTracingConstantBufferParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, GraphicsBuffer buffer, int offset, int size)
		{
			this.Internal_SetRayTracingConstantGraphicsBufferParam(rayTracingShader, Shader.PropertyToID(name), buffer, offset, size);
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x0008FA75 File Offset: 0x0008DC75
		public void SetRayTracingTextureParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, RenderTargetIdentifier rt)
		{
			this.Internal_SetRayTracingTextureParam(rayTracingShader, Shader.PropertyToID(name), ref rt);
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x0008FA88 File Offset: 0x0008DC88
		public void SetRayTracingTextureParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, RenderTargetIdentifier rt)
		{
			this.Internal_SetRayTracingTextureParam(rayTracingShader, nameID, ref rt);
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x0008FA96 File Offset: 0x0008DC96
		public void SetRayTracingFloatParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, float val)
		{
			this.Internal_SetRayTracingFloatParam(rayTracingShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x0008FAA8 File Offset: 0x0008DCA8
		public void SetRayTracingFloatParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, float val)
		{
			this.Internal_SetRayTracingFloatParam(rayTracingShader, nameID, val);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x0008FAB5 File Offset: 0x0008DCB5
		public void SetRayTracingFloatParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Il2CppStructArray<float> values)
		{
			this.Internal_SetRayTracingFloats(rayTracingShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x0008FAC7 File Offset: 0x0008DCC7
		public void SetRayTracingFloatParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, params float[] values)
		{
			this.SetRayTracingFloatParams(rayTracingShader, name, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x0008FAE0 File Offset: 0x0008DCE0
		public void SetRayTracingFloatParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<float> values)
		{
			this.Internal_SetRayTracingFloats(rayTracingShader, nameID, values);
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x0008FAED File Offset: 0x0008DCED
		public void SetRayTracingFloatParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, params float[] values)
		{
			this.SetRayTracingFloatParams(rayTracingShader, nameID, new Il2CppStructArray<float>(values));
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x0008FB06 File Offset: 0x0008DD06
		public void SetRayTracingIntParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, int val)
		{
			this.Internal_SetRayTracingIntParam(rayTracingShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x0008FB18 File Offset: 0x0008DD18
		public void SetRayTracingIntParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, int val)
		{
			this.Internal_SetRayTracingIntParam(rayTracingShader, nameID, val);
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x0008FB25 File Offset: 0x0008DD25
		public void SetRayTracingIntParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Il2CppStructArray<int> values)
		{
			this.Internal_SetRayTracingInts(rayTracingShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x0008FB37 File Offset: 0x0008DD37
		public void SetRayTracingIntParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, params int[] values)
		{
			this.SetRayTracingIntParams(rayTracingShader, name, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x0008FB50 File Offset: 0x0008DD50
		public void SetRayTracingIntParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<int> values)
		{
			this.Internal_SetRayTracingInts(rayTracingShader, nameID, values);
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x0008FB5D File Offset: 0x0008DD5D
		public void SetRayTracingIntParams(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, params int[] values)
		{
			this.SetRayTracingIntParams(rayTracingShader, nameID, new Il2CppStructArray<int>(values));
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x0008FB76 File Offset: 0x0008DD76
		public void SetRayTracingVectorParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Vector4 val)
		{
			this.Internal_SetRayTracingVectorParam(rayTracingShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x0008FB88 File Offset: 0x0008DD88
		public void SetRayTracingVectorParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Vector4 val)
		{
			this.Internal_SetRayTracingVectorParam(rayTracingShader, nameID, val);
		}

		// Token: 0x06002C67 RID: 11367 RVA: 0x0008FB95 File Offset: 0x0008DD95
		public void SetRayTracingVectorArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Il2CppStructArray<Vector4> values)
		{
			this.Internal_SetRayTracingVectorArrayParam(rayTracingShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C68 RID: 11368 RVA: 0x0008FBA7 File Offset: 0x0008DDA7
		public void SetRayTracingVectorArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, params Vector4[] values)
		{
			this.SetRayTracingVectorArrayParam(rayTracingShader, name, new Il2CppStructArray<Vector4>(values));
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x0008FBC0 File Offset: 0x0008DDC0
		public void SetRayTracingVectorArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<Vector4> values)
		{
			this.Internal_SetRayTracingVectorArrayParam(rayTracingShader, nameID, values);
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x0008FBCD File Offset: 0x0008DDCD
		public void SetRayTracingVectorArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, params Vector4[] values)
		{
			this.SetRayTracingVectorArrayParam(rayTracingShader, nameID, new Il2CppStructArray<Vector4>(values));
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x0008FBE6 File Offset: 0x0008DDE6
		public void SetRayTracingMatrixParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Matrix4x4 val)
		{
			this.Internal_SetRayTracingMatrixParam(rayTracingShader, Shader.PropertyToID(name), val);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x0008FBF8 File Offset: 0x0008DDF8
		public void SetRayTracingMatrixParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Matrix4x4 val)
		{
			this.Internal_SetRayTracingMatrixParam(rayTracingShader, nameID, val);
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x0008FC05 File Offset: 0x0008DE05
		public void SetRayTracingMatrixArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, Il2CppStructArray<Matrix4x4> values)
		{
			this.Internal_SetRayTracingMatrixArrayParam(rayTracingShader, Shader.PropertyToID(name), values);
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x0008FC17 File Offset: 0x0008DE17
		public void SetRayTracingMatrixArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string name, params Matrix4x4[] values)
		{
			this.SetRayTracingMatrixArrayParam(rayTracingShader, name, new Il2CppStructArray<Matrix4x4>(values));
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x0008FC30 File Offset: 0x0008DE30
		public void SetRayTracingMatrixArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, Il2CppStructArray<Matrix4x4> values)
		{
			this.Internal_SetRayTracingMatrixArrayParam(rayTracingShader, nameID, values);
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x0008FC3D File Offset: 0x0008DE3D
		public void SetRayTracingMatrixArrayParam(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, params Matrix4x4[] values)
		{
			this.SetRayTracingMatrixArrayParam(rayTracingShader, nameID, new Il2CppStructArray<Matrix4x4>(values));
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x0008FC56 File Offset: 0x0008DE56
		public void DispatchRays(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, string rayGenName, uint width, uint height, uint depth, [Optional] Camera camera)
		{
			this.Internal_DispatchRays(rayTracingShader, rayGenName, width, height, depth, camera);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x0008FC69 File Offset: 0x0008DE69
		public void GenerateMips(RenderTargetIdentifier rt)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_GenerateMips(rt);
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x0008FC80 File Offset: 0x0008DE80
		public void GenerateMips(RenderTexture rt)
		{
			bool flag = rt == null;
			if (flag)
			{
				throw new ArgumentNullException("rt");
			}
			this.GenerateMips(new RenderTargetIdentifier(rt));
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x0008FCB4 File Offset: 0x0008DEB4
		public void ResolveAntiAliasedSurface(RenderTexture rt, [Optional] RenderTexture target)
		{
			bool flag = rt == null;
			if (flag)
			{
				throw new ArgumentNullException("rt");
			}
			this.Internal_ResolveAntiAliasedSurface(rt, target);
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x0008FCE4 File Offset: 0x0008DEE4
		public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = material == null;
			if (flag2)
			{
				throw new ArgumentNullException("material");
			}
			this.Internal_DrawProceduralIndexed(indexBuffer, matrix, material, shaderPass, topology, indexCount, instanceCount, properties);
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x0008FD30 File Offset: 0x0008DF30
		public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount)
		{
			this.DrawProcedural(indexBuffer, matrix, material, shaderPass, topology, indexCount, instanceCount, null);
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x0008FD51 File Offset: 0x0008DF51
		public void DrawProcedural(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount)
		{
			this.DrawProcedural(indexBuffer, matrix, material, shaderPass, topology, indexCount, 1);
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x0008FD68 File Offset: 0x0008DF68
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = material == null;
			if (flag)
			{
				throw new ArgumentNullException("material");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_DrawProceduralIndirect(matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x0008FDBB File Offset: 0x0008DFBB
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawProceduralIndirect(matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x0008FDCF File Offset: 0x0008DFCF
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs)
		{
			this.DrawProceduralIndirect(matrix, material, shaderPass, topology, bufferWithArgs, 0);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x0008FDE4 File Offset: 0x0008DFE4
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = material == null;
			if (flag2)
			{
				throw new ArgumentNullException("material");
			}
			bool flag3 = bufferWithArgs == null;
			if (flag3)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.Internal_DrawProceduralIndexedIndirect(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x0008FE44 File Offset: 0x0008E044
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawProceduralIndirect(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x0008FE65 File Offset: 0x0008E065
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs)
		{
			this.DrawProceduralIndirect(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, 0);
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x0008FE7C File Offset: 0x0008E07C
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = material == null;
			if (flag)
			{
				throw new ArgumentNullException("material");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_DrawProceduralIndirectGraphicsBuffer(matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x0008FECF File Offset: 0x0008E0CF
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawProceduralIndirect(matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x0008FEE3 File Offset: 0x0008E0E3
		public void DrawProceduralIndirect(Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs)
		{
			this.DrawProceduralIndirect(matrix, material, shaderPass, topology, bufferWithArgs, 0);
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x0008FEF8 File Offset: 0x0008E0F8
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = material == null;
			if (flag2)
			{
				throw new ArgumentNullException("material");
			}
			bool flag3 = bufferWithArgs == null;
			if (flag3)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.Internal_DrawProceduralIndexedIndirectGraphicsBuffer(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x0008FF58 File Offset: 0x0008E158
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawProceduralIndirect(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x0008FF79 File Offset: 0x0008E179
		public void DrawProceduralIndirect(GraphicsBuffer indexBuffer, Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs)
		{
			this.DrawProceduralIndirect(indexBuffer, matrix, material, shaderPass, topology, bufferWithArgs, 0);
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x0008FF8D File Offset: 0x0008E18D
		public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Il2CppStructArray<Matrix4x4> matrices, int count)
		{
			this.DrawMeshInstanced(mesh, submeshIndex, material, shaderPass, matrices, count, null);
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x0008FFA1 File Offset: 0x0008E1A1
		public void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, int shaderPass, Il2CppStructArray<Matrix4x4> matrices)
		{
			this.DrawMeshInstanced(mesh, submeshIndex, material, shaderPass, matrices, matrices.Length);
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x0008FFB8 File Offset: 0x0008E1B8
		public void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, int shaderPass, int count, [Optional] MaterialPropertyBlock properties)
		{
			bool flag = !SystemInfo.supportsInstancing;
			if (flag)
			{
				throw new InvalidOperationException("DrawMeshInstancedProcedural is not supported.");
			}
			bool flag2 = mesh == null;
			if (flag2)
			{
				throw new ArgumentNullException("mesh");
			}
			bool flag3 = submeshIndex < 0 || submeshIndex >= mesh.subMeshCount;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("submeshIndex", "submeshIndex out of range.");
			}
			bool flag4 = material == null;
			if (flag4)
			{
				throw new ArgumentNullException("material");
			}
			bool flag5 = count <= 0;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			bool flag6 = count > 0;
			if (flag6)
			{
				this.Internal_DrawMeshInstancedProcedural(mesh, submeshIndex, material, shaderPass, count, properties);
			}
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x00090070 File Offset: 0x0008E270
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = !SystemInfo.supportsInstancing;
			if (flag)
			{
				throw new InvalidOperationException("Instancing is not supported.");
			}
			bool flag2 = mesh == null;
			if (flag2)
			{
				throw new ArgumentNullException("mesh");
			}
			bool flag3 = submeshIndex < 0 || submeshIndex >= mesh.subMeshCount;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("submeshIndex", "submeshIndex out of range.");
			}
			bool flag4 = material == null;
			if (flag4)
			{
				throw new ArgumentNullException("material");
			}
			bool flag5 = bufferWithArgs == null;
			if (flag5)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.Internal_DrawMeshInstancedIndirect(mesh, submeshIndex, material, shaderPass, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x00090110 File Offset: 0x0008E310
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawMeshInstancedIndirect(mesh, submeshIndex, material, shaderPass, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x00090124 File Offset: 0x0008E324
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, ComputeBuffer bufferWithArgs)
		{
			this.DrawMeshInstancedIndirect(mesh, submeshIndex, material, shaderPass, bufferWithArgs, 0, null);
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x00090138 File Offset: 0x0008E338
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			bool flag = !SystemInfo.supportsInstancing;
			if (flag)
			{
				throw new InvalidOperationException("Instancing is not supported.");
			}
			bool flag2 = mesh == null;
			if (flag2)
			{
				throw new ArgumentNullException("mesh");
			}
			bool flag3 = submeshIndex < 0 || submeshIndex >= mesh.subMeshCount;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("submeshIndex", "submeshIndex out of range.");
			}
			bool flag4 = material == null;
			if (flag4)
			{
				throw new ArgumentNullException("material");
			}
			bool flag5 = bufferWithArgs == null;
			if (flag5)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			this.Internal_DrawMeshInstancedIndirectGraphicsBuffer(mesh, submeshIndex, material, shaderPass, bufferWithArgs, argsOffset, properties);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000901D8 File Offset: 0x0008E3D8
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs, int argsOffset)
		{
			this.DrawMeshInstancedIndirect(mesh, submeshIndex, material, shaderPass, bufferWithArgs, argsOffset, null);
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000901EC File Offset: 0x0008E3EC
		public void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, int shaderPass, GraphicsBuffer bufferWithArgs)
		{
			this.DrawMeshInstancedIndirect(mesh, submeshIndex, material, shaderPass, bufferWithArgs, 0, null);
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000901FF File Offset: 0x0008E3FF
		public void SetRandomWriteTarget(int index, RenderTargetIdentifier rt)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.SetRandomWriteTarget_Texture(index, ref rt);
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x00090215 File Offset: 0x0008E415
		public void SetRandomWriteTarget(int index, ComputeBuffer buffer, bool preserveCounterValue)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.SetRandomWriteTarget_Buffer(index, buffer, preserveCounterValue);
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x0009022B File Offset: 0x0008E42B
		public void SetRandomWriteTarget(int index, ComputeBuffer buffer)
		{
			this.SetRandomWriteTarget(index, buffer, false);
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x00090238 File Offset: 0x0008E438
		public void SetRandomWriteTarget(int index, GraphicsBuffer buffer)
		{
			this.SetRandomWriteTarget(index, buffer, false);
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x00090245 File Offset: 0x0008E445
		public void CopyCounterValue(ComputeBuffer src, ComputeBuffer dst, uint dstOffsetBytes)
		{
			this.CopyCounterValueCC(src, dst, dstOffsetBytes);
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x00090252 File Offset: 0x0008E452
		public void CopyCounterValue(GraphicsBuffer src, ComputeBuffer dst, uint dstOffsetBytes)
		{
			this.CopyCounterValueGC(src, dst, dstOffsetBytes);
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x0009025F File Offset: 0x0008E45F
		public void CopyCounterValue(ComputeBuffer src, GraphicsBuffer dst, uint dstOffsetBytes)
		{
			this.CopyCounterValueCG(src, dst, dstOffsetBytes);
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x0009026C File Offset: 0x0008E46C
		public void CopyCounterValue(GraphicsBuffer src, GraphicsBuffer dst, uint dstOffsetBytes)
		{
			this.CopyCounterValueGG(src, dst, dstOffsetBytes);
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x0009027C File Offset: 0x0008E47C
		public void CopyTexture(RenderTargetIdentifier src, RenderTargetIdentifier dst)
		{
			this.CopyTexture_Internal(ref src, -1, -1, -1, -1, -1, -1, ref dst, -1, -1, -1, -1, 1);
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000902A0 File Offset: 0x0008E4A0
		public void CopyTexture(RenderTargetIdentifier src, int srcElement, RenderTargetIdentifier dst, int dstElement)
		{
			this.CopyTexture_Internal(ref src, srcElement, -1, -1, -1, -1, -1, ref dst, dstElement, -1, -1, -1, 2);
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000902C8 File Offset: 0x0008E4C8
		public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, RenderTargetIdentifier dst, int dstElement, int dstMip)
		{
			this.CopyTexture_Internal(ref src, srcElement, srcMip, -1, -1, -1, -1, ref dst, dstElement, dstMip, -1, -1, 3);
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000902F0 File Offset: 0x0008E4F0
		public void CopyTexture(RenderTargetIdentifier src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, RenderTargetIdentifier dst, int dstElement, int dstMip, int dstX, int dstY)
		{
			this.CopyTexture_Internal(ref src, srcElement, srcMip, srcX, srcY, srcWidth, srcHeight, ref dst, dstElement, dstMip, dstX, dstY, 4);
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x0009031C File Offset: 0x0008E51C
		public void Blit(Texture source, RenderTargetIdentifier dest, Vector2 scale, Vector2 offset)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Texture(source, ref dest, null, -1, scale, offset, Texture2DArray.allSlices, 0);
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x00090348 File Offset: 0x0008E548
		public void Blit(Texture source, RenderTargetIdentifier dest, Material mat, int pass)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Texture(source, ref dest, mat, pass, new Vector2(1f, 1f), new Vector2(0f, 0f), Texture2DArray.allSlices, 0);
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x00090390 File Offset: 0x0008E590
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Vector2 scale, Vector2 offset)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Identifier(ref source, ref dest, null, -1, scale, offset, Texture2DArray.allSlices, 0);
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x000903C0 File Offset: 0x0008E5C0
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, int sourceDepthSlice, int destDepthSlice)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Identifier(ref source, ref dest, null, -1, new Vector2(1f, 1f), new Vector2(0f, 0f), sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x00090408 File Offset: 0x0008E608
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Identifier(ref source, ref dest, null, -1, scale, offset, sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x00090434 File Offset: 0x0008E634
		public void Blit(RenderTargetIdentifier source, RenderTargetIdentifier dest, Material mat, int pass, int destDepthSlice)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Blit_Identifier(ref source, ref dest, mat, pass, new Vector2(1f, 1f), new Vector2(0f, 0f), Texture2DArray.allSlices, destDepthSlice);
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x0009047E File Offset: 0x0008E67E
		public void SetGlobalInt(string name, int value)
		{
			this.SetGlobalInt(Shader.PropertyToID(name), value);
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x0009048F File Offset: 0x0008E68F
		public void SetGlobalColor(string name, Color value)
		{
			this.SetGlobalColor(Shader.PropertyToID(name), value);
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x000904A0 File Offset: 0x0008E6A0
		public void SetGlobalMatrix(string name, Matrix4x4 value)
		{
			this.SetGlobalMatrix(Shader.PropertyToID(name), value);
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x000904B1 File Offset: 0x0008E6B1
		public void SetGlobalFloatArray(string propertyName, List<float> values)
		{
			this.SetGlobalFloatArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x000904C4 File Offset: 0x0008E6C4
		public void SetGlobalFloatArray(int nameID, List<float> values)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Count == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			this.SetGlobalFloatArrayListImpl(nameID, values);
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x00090506 File Offset: 0x0008E706
		public void SetGlobalFloatArray(string propertyName, Il2CppStructArray<float> values)
		{
			this.SetGlobalFloatArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x00090517 File Offset: 0x0008E717
		public void SetGlobalVectorArray(string propertyName, List<Vector4> values)
		{
			this.SetGlobalVectorArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x00090528 File Offset: 0x0008E728
		public void SetGlobalVectorArray(int nameID, List<Vector4> values)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Count == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			this.SetGlobalVectorArrayListImpl(nameID, values);
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x0009056A File Offset: 0x0008E76A
		public void SetGlobalVectorArray(string propertyName, Il2CppStructArray<Vector4> values)
		{
			this.SetGlobalVectorArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x0009057B File Offset: 0x0008E77B
		public void SetGlobalMatrixArray(string propertyName, List<Matrix4x4> values)
		{
			this.SetGlobalMatrixArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x0009058C File Offset: 0x0008E78C
		public void SetGlobalMatrixArray(int nameID, List<Matrix4x4> values)
		{
			bool flag = values == null;
			if (flag)
			{
				throw new ArgumentNullException("values");
			}
			bool flag2 = values.Count == 0;
			if (flag2)
			{
				throw new ArgumentException("Zero-sized array is not allowed.");
			}
			this.SetGlobalMatrixArrayListImpl(nameID, values);
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000905CE File Offset: 0x0008E7CE
		public void SetGlobalMatrixArray(string propertyName, Il2CppStructArray<Matrix4x4> values)
		{
			this.SetGlobalMatrixArray(Shader.PropertyToID(propertyName), values);
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000905DF File Offset: 0x0008E7DF
		public void SetGlobalTexture(string name, RenderTargetIdentifier value, RenderTextureSubElement element)
		{
			this.SetGlobalTexture(Shader.PropertyToID(name), value, element);
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x000905F1 File Offset: 0x0008E7F1
		public void SetGlobalBuffer(string name, ComputeBuffer value)
		{
			this.SetGlobalBufferInternal(Shader.PropertyToID(name), value);
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x00090602 File Offset: 0x0008E802
		public void SetGlobalBuffer(string name, GraphicsBuffer value)
		{
			this.SetGlobalGraphicsBufferInternal(Shader.PropertyToID(name), value);
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x00090613 File Offset: 0x0008E813
		public void SetGlobalBuffer(int nameID, GraphicsBuffer value)
		{
			this.SetGlobalGraphicsBufferInternal(nameID, value);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x0009061F File Offset: 0x0008E81F
		public void SetGlobalConstantBuffer(GraphicsBuffer buffer, int nameID, int offset, int size)
		{
			this.SetGlobalConstantGraphicsBufferInternal(buffer, nameID, offset, size);
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x0009062E File Offset: 0x0008E82E
		public void SetGlobalConstantBuffer(GraphicsBuffer buffer, string name, int offset, int size)
		{
			this.SetGlobalConstantGraphicsBufferInternal(buffer, Shader.PropertyToID(name), offset, size);
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x00090642 File Offset: 0x0008E842
		public void SetShadowSamplingMode(RenderTargetIdentifier shadowmap, ShadowSamplingMode mode)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.SetShadowSamplingMode_Impl(ref shadowmap, mode);
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x00090658 File Offset: 0x0008E858
		public void IssuePluginEvent(IntPtr callback, int eventID)
		{
			bool flag = callback == IntPtr.Zero;
			if (flag)
			{
				throw new ArgumentException("Null callback specified.");
			}
			this.IssuePluginEventInternal(callback, eventID);
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x00090689 File Offset: 0x0008E889
		public void IssuePluginCustomBlit(IntPtr callback, uint command, RenderTargetIdentifier source, RenderTargetIdentifier dest, uint commandParam, uint commandFlags)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.IssuePluginCustomBlitInternal(callback, command, ref source, ref dest, commandParam, commandFlags);
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000906A6 File Offset: 0x0008E8A6
		public void IssuePluginCustomTextureUpdate(IntPtr callback, Texture targetTexture, uint userData)
		{
			this.IssuePluginCustomTextureUpdateInternal(callback, targetTexture, userData, false);
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000906A6 File Offset: 0x0008E8A6
		public void IssuePluginCustomTextureUpdateV1(IntPtr callback, Texture targetTexture, uint userData)
		{
			this.IssuePluginCustomTextureUpdateInternal(callback, targetTexture, userData, false);
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000906B4 File Offset: 0x0008E8B4
		public void IssuePluginCustomTextureUpdateV2(IntPtr callback, Texture targetTexture, uint userData)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.IssuePluginCustomTextureUpdateInternal(callback, targetTexture, userData, true);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000906CC File Offset: 0x0008E8CC
		public void ProcessVTFeedback(RenderTargetIdentifier rt, IntPtr resolver, int slice, int x, int width, int y, int height, int mip)
		{
			this.ValidateAgainstExecutionFlags(CommandBufferExecutionFlags.None, CommandBufferExecutionFlags.AsyncCompute);
			this.Internal_ProcessVTFeedback(rt, resolver, slice, x, width, y, height, mip);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000906F7 File Offset: 0x0008E8F7
		public void CopyBuffer(GraphicsBuffer source, GraphicsBuffer dest)
		{
			Graphics.ValidateCopyBuffer(source, dest);
			this.CopyBufferImpl(source, dest);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x0009070B File Offset: 0x0008E90B
		public void ConvertTexture_Internal_Injected(ref RenderTargetIdentifier src, int srcElement, ref RenderTargetIdentifier dst, int dstElement)
		{
			CommandBuffer.ConvertTexture_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref src, srcElement, ref dst, dstElement);
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x0009072D File Offset: 0x0008E92D
		public void SetComputeVectorParam_Injected(ComputeShader computeShader, int nameID, ref Vector4 val)
		{
			CommandBuffer.SetComputeVectorParam_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(computeShader), nameID, ref val);
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x00090750 File Offset: 0x0008E950
		public void Internal_SetRayTracingVectorParam_Injected(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ref Vector4 val)
		{
			CommandBuffer.Internal_SetRayTracingVectorParam_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, ref val);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x00090773 File Offset: 0x0008E973
		public void Internal_SetRayTracingMatrixParam_Injected(UnityEngine.Experimental.Rendering.RayTracingShader rayTracingShader, int nameID, ref Matrix4x4 val)
		{
			CommandBuffer.Internal_SetRayTracingMatrixParam_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(rayTracingShader), nameID, ref val);
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x00090796 File Offset: 0x0008E996
		public void Internal_BuildRayTracingAccelerationStructure_Injected(UnityEngine.Experimental.Rendering.RayTracingAccelerationStructure accelerationStructure, ref Vector3 relativeOrigin)
		{
			CommandBuffer.Internal_BuildRayTracingAccelerationStructure_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(accelerationStructure), ref relativeOrigin);
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000907B5 File Offset: 0x0008E9B5
		public void Internal_GenerateMips_Injected(ref RenderTargetIdentifier rt)
		{
			CommandBuffer.Internal_GenerateMips_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rt);
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000907CC File Offset: 0x0008E9CC
		public void Internal_DrawProceduralIndexed_Injected(GraphicsBuffer indexBuffer, ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawProceduralIndexed_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), ref matrix, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, topology, indexCount, instanceCount, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x00090818 File Offset: 0x0008EA18
		public void Internal_DrawProceduralIndirect_Injected(ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawProceduralIndirect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref matrix, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x00090860 File Offset: 0x0008EA60
		public void Internal_DrawProceduralIndexedIndirect_Injected(GraphicsBuffer indexBuffer, ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawProceduralIndexedIndirect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), ref matrix, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000908B4 File Offset: 0x0008EAB4
		public void Internal_DrawProceduralIndirectGraphicsBuffer_Injected(ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref matrix, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000908FC File Offset: 0x0008EAFC
		public void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(GraphicsBuffer indexBuffer, ref Matrix4x4 matrix, Material material, int shaderPass, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties)
		{
			CommandBuffer.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), ref matrix, IL2CPP.Il2CppObjectBaseToPtr(material), shaderPass, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x0009094D File Offset: 0x0008EB4D
		public void SetViewMatrix_Injected(ref Matrix4x4 view)
		{
			CommandBuffer.SetViewMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref view);
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x00090963 File Offset: 0x0008EB63
		public void SetProjectionMatrix_Injected(ref Matrix4x4 proj)
		{
			CommandBuffer.SetProjectionMatrix_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref proj);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x00090979 File Offset: 0x0008EB79
		public void IncrementUpdateCount_Injected(ref RenderTargetIdentifier dest)
		{
			CommandBuffer.IncrementUpdateCount_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref dest);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x00090990 File Offset: 0x0008EB90
		public void SetRenderTargetMulti_Internal_Injected(Il2CppStructArray<RenderTargetIdentifier> colors, ref RenderTargetIdentifier depth, Il2CppStructArray<RenderBufferLoadAction> colorLoadActions, Il2CppStructArray<RenderBufferStoreAction> colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags)
		{
			CommandBuffer.SetRenderTargetMulti_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(colors), ref depth, IL2CPP.Il2CppObjectBaseToPtr(colorLoadActions), IL2CPP.Il2CppObjectBaseToPtr(colorStoreActions), depthLoadAction, depthStoreAction, flags);
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000909D8 File Offset: 0x0008EBD8
		public void SetRenderTargetColorDepthSubtarget_Injected(ref RenderTargetIdentifier color, ref RenderTargetIdentifier depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice)
		{
			CommandBuffer.SetRenderTargetColorDepthSubtarget_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref color, ref depth, colorLoadAction, colorStoreAction, depthLoadAction, depthStoreAction, mipLevel, cubemapFace, depthSlice);
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x00090A1C File Offset: 0x0008EC1C
		public void Internal_ProcessVTFeedback_Injected(ref RenderTargetIdentifier rt, IntPtr resolver, int slice, int x, int width, int y, int height, int mip)
		{
			CommandBuffer.Internal_ProcessVTFeedback_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rt, resolver, slice, x, width, y, height, mip);
		}

		// Token: 0x04001A95 RID: 6805
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04001A96 RID: 6806
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetSinglePassStereo_Private_Void_SinglePassStereoMode_0;

		// Token: 0x04001A97 RID: 6807
		private static readonly IntPtr NativeMethodInfoPtr_InitBuffer_Private_Static_IntPtr_0;

		// Token: 0x04001A98 RID: 6808
		private static readonly IntPtr NativeMethodInfoPtr_CreateGPUFence_Internal_Private_IntPtr_GraphicsFenceType_SynchronisationStageFlags_0;

		// Token: 0x04001A99 RID: 6809
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnGPUFence_Internal_Private_Void_IntPtr_SynchronisationStageFlags_0;

		// Token: 0x04001A9A RID: 6810
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseBuffer_Private_Void_0;

		// Token: 0x04001A9B RID: 6811
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeFloatParam_Public_Void_ComputeShader_Int32_Single_0;

		// Token: 0x04001A9C RID: 6812
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeIntParam_Public_Void_ComputeShader_Int32_Int32_0;

		// Token: 0x04001A9D RID: 6813
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeMatrixParam_Public_Void_ComputeShader_Int32_Matrix4x4_0;

		// Token: 0x04001A9E RID: 6814
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetComputeFloats_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04001A9F RID: 6815
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetComputeInts_Private_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001AA0 RID: 6816
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetComputeTextureParam_Private_Void_ComputeShader_Int32_Int32_byref_RenderTargetIdentifier_Int32_RenderTextureSubElement_0;

		// Token: 0x04001AA1 RID: 6817
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetComputeGraphicsBufferParam_Private_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0;

		// Token: 0x04001AA2 RID: 6818
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetComputeConstantComputeBufferParam_Private_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x04001AA3 RID: 6819
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DispatchCompute_Private_Void_ComputeShader_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001AA4 RID: 6820
		private static readonly IntPtr NativeMethodInfoPtr_set_name_Public_set_Void_String_0;

		// Token: 0x04001AA5 RID: 6821
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04001AA6 RID: 6822
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMesh_Private_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001AA7 RID: 6823
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawRenderer_Private_Void_Renderer_Material_Int32_Int32_0;

		// Token: 0x04001AA8 RID: 6824
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawRendererList_Private_Void_RendererList_0;

		// Token: 0x04001AA9 RID: 6825
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawProcedural_Private_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001AAA RID: 6826
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001AAB RID: 6827
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Private_Void_RectInt_0;

		// Token: 0x04001AAC RID: 6828
		private static readonly IntPtr NativeMethodInfoPtr_SetRandomWriteTarget_GraphicsBuffer_Private_Void_Int32_GraphicsBuffer_Boolean_0;

		// Token: 0x04001AAD RID: 6829
		private static readonly IntPtr NativeMethodInfoPtr_ClearRandomWriteTargets_Public_Void_0;

		// Token: 0x04001AAE RID: 6830
		private static readonly IntPtr NativeMethodInfoPtr_SetViewport_Public_Void_Rect_0;

		// Token: 0x04001AAF RID: 6831
		private static readonly IntPtr NativeMethodInfoPtr_EnableScissorRect_Public_Void_Rect_0;

		// Token: 0x04001AB0 RID: 6832
		private static readonly IntPtr NativeMethodInfoPtr_DisableScissorRect_Public_Void_0;

		// Token: 0x04001AB1 RID: 6833
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Texture_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0;

		// Token: 0x04001AB2 RID: 6834
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Identifier_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_Vector2_Vector2_Int32_Int32_0;

		// Token: 0x04001AB3 RID: 6835
		private static readonly IntPtr NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Private_Void_Int32_RenderTextureDescriptor_FilterMode_0;

		// Token: 0x04001AB4 RID: 6836
		private static readonly IntPtr NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_FilterMode_0;

		// Token: 0x04001AB5 RID: 6837
		private static readonly IntPtr NativeMethodInfoPtr_GetTemporaryRT_Public_Void_Int32_RenderTextureDescriptor_0;

		// Token: 0x04001AB6 RID: 6838
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseTemporaryRT_Public_Void_Int32_0;

		// Token: 0x04001AB7 RID: 6839
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTarget_Public_Void_RTClearFlags_Color_Single_UInt32_0;

		// Token: 0x04001AB8 RID: 6840
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_0;

		// Token: 0x04001AB9 RID: 6841
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTarget_Public_Void_Boolean_Boolean_Color_Single_0;

		// Token: 0x04001ABA RID: 6842
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloat_Public_Void_Int32_Single_0;

		// Token: 0x04001ABB RID: 6843
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalInt_Public_Void_Int32_Int32_0;

		// Token: 0x04001ABC RID: 6844
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalInteger_Public_Void_Int32_Int32_0;

		// Token: 0x04001ABD RID: 6845
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVector_Public_Void_Int32_Vector4_0;

		// Token: 0x04001ABE RID: 6846
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalColor_Public_Void_Int32_Color_0;

		// Token: 0x04001ABF RID: 6847
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrix_Public_Void_Int32_Matrix4x4_0;

		// Token: 0x04001AC0 RID: 6848
		private static readonly IntPtr NativeMethodInfoPtr_EnableShaderKeyword_Public_Void_String_0;

		// Token: 0x04001AC1 RID: 6849
		private static readonly IntPtr NativeMethodInfoPtr_DisableShaderKeyword_Public_Void_String_0;

		// Token: 0x04001AC2 RID: 6850
		private static readonly IntPtr NativeMethodInfoPtr_SetViewProjectionMatrices_Public_Void_Matrix4x4_Matrix4x4_0;

		// Token: 0x04001AC3 RID: 6851
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalDepthBias_Public_Void_Single_Single_0;

		// Token: 0x04001AC4 RID: 6852
		private static readonly IntPtr NativeMethodInfoPtr_SetExecutionFlags_Public_Void_CommandBufferExecutionFlags_0;

		// Token: 0x04001AC5 RID: 6853
		private static readonly IntPtr NativeMethodInfoPtr_ValidateAgainstExecutionFlags_Private_Boolean_CommandBufferExecutionFlags_CommandBufferExecutionFlags_0;

		// Token: 0x04001AC6 RID: 6854
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloatArray_Public_Void_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04001AC7 RID: 6855
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVectorArray_Public_Void_Int32_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04001AC8 RID: 6856
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrixArray_Public_Void_Int32_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x04001AC9 RID: 6857
		private static readonly IntPtr NativeMethodInfoPtr_SetLateLatchProjectionMatrices_Public_Void_Il2CppStructArray_1_Matrix4x4_0;

		// Token: 0x04001ACA RID: 6858
		private static readonly IntPtr NativeMethodInfoPtr_MarkLateLatchMatrixShaderPropertyID_Public_Void_CameraLateLatchMatrixType_Int32_0;

		// Token: 0x04001ACB RID: 6859
		private static readonly IntPtr NativeMethodInfoPtr_UnmarkLateLatchMatrix_Public_Void_CameraLateLatchMatrixType_0;

		// Token: 0x04001ACC RID: 6860
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Impl_Private_Void_Int32_byref_RenderTargetIdentifier_RenderTextureSubElement_0;

		// Token: 0x04001ACD RID: 6861
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalBufferInternal_Private_Void_Int32_ComputeBuffer_0;

		// Token: 0x04001ACE RID: 6862
		private static readonly IntPtr NativeMethodInfoPtr_BeginSample_Public_Void_String_0;

		// Token: 0x04001ACF RID: 6863
		private static readonly IntPtr NativeMethodInfoPtr_EndSample_Public_Void_String_0;

		// Token: 0x04001AD0 RID: 6864
		private static readonly IntPtr NativeMethodInfoPtr_BeginSample_Public_Void_CustomSampler_0;

		// Token: 0x04001AD1 RID: 6865
		private static readonly IntPtr NativeMethodInfoPtr_EndSample_Public_Void_CustomSampler_0;

		// Token: 0x04001AD2 RID: 6866
		private static readonly IntPtr NativeMethodInfoPtr_BeginSample_CustomSampler_Private_Void_CustomSampler_0;

		// Token: 0x04001AD3 RID: 6867
		private static readonly IntPtr NativeMethodInfoPtr_EndSample_CustomSampler_Private_Void_CustomSampler_0;

		// Token: 0x04001AD4 RID: 6868
		private static readonly IntPtr NativeMethodInfoPtr_IssuePluginEventAndDataInternal_Private_Void_IntPtr_Int32_IntPtr_0;

		// Token: 0x04001AD5 RID: 6869
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalConstantBufferInternal_Private_Void_ComputeBuffer_Int32_Int32_Int32_0;

		// Token: 0x04001AD6 RID: 6870
		private static readonly IntPtr NativeMethodInfoPtr_SetInstanceMultiplier_Public_Void_UInt32_0;

		// Token: 0x04001AD7 RID: 6871
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_0;

		// Token: 0x04001AD8 RID: 6872
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04001AD9 RID: 6873
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04001ADA RID: 6874
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_0;

		// Token: 0x04001ADB RID: 6875
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_Int32_CubemapFace_Int32_0;

		// Token: 0x04001ADC RID: 6876
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0;

		// Token: 0x04001ADD RID: 6877
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04001ADE RID: 6878
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Int32_CubemapFace_Int32_0;

		// Token: 0x04001ADF RID: 6879
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Private_Void_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04001AE0 RID: 6880
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Private_Void_RenderTargetIdentifier_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0;

		// Token: 0x04001AE1 RID: 6881
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0;

		// Token: 0x04001AE2 RID: 6882
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferData_Public_Void_ComputeBuffer_Array_0;

		// Token: 0x04001AE3 RID: 6883
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetComputeBufferData_Private_Void_ComputeBuffer_Array_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001AE4 RID: 6884
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001AE5 RID: 6885
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001AE6 RID: 6886
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;

		// Token: 0x04001AE7 RID: 6887
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001AE8 RID: 6888
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04001AE9 RID: 6889
		private static readonly IntPtr NativeMethodInfoPtr_CreateAsyncGraphicsFence_Public_GraphicsFence_0;

		// Token: 0x04001AEA RID: 6890
		private static readonly IntPtr NativeMethodInfoPtr_CreateGraphicsFence_Public_GraphicsFence_GraphicsFenceType_SynchronisationStageFlags_0;

		// Token: 0x04001AEB RID: 6891
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_0;

		// Token: 0x04001AEC RID: 6892
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStage_0;

		// Token: 0x04001AED RID: 6893
		private static readonly IntPtr NativeMethodInfoPtr_WaitOnAsyncGraphicsFence_Public_Void_GraphicsFence_SynchronisationStageFlags_0;

		// Token: 0x04001AEE RID: 6894
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeFloatParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Single_0;

		// Token: 0x04001AEF RID: 6895
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeIntParams_Public_Void_ComputeShader_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001AF0 RID: 6896
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_String_RenderTargetIdentifier_0;

		// Token: 0x04001AF1 RID: 6897
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_0;

		// Token: 0x04001AF2 RID: 6898
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeTextureParam_Public_Void_ComputeShader_Int32_Int32_RenderTargetIdentifier_Int32_0;

		// Token: 0x04001AF3 RID: 6899
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeBufferParam_Public_Void_ComputeShader_Int32_Int32_GraphicsBuffer_0;

		// Token: 0x04001AF4 RID: 6900
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeConstantBufferParam_Public_Void_ComputeShader_Int32_ComputeBuffer_Int32_Int32_0;

		// Token: 0x04001AF5 RID: 6901
		private static readonly IntPtr NativeMethodInfoPtr_DispatchCompute_Public_Void_ComputeShader_Int32_Int32_Int32_Int32_0;

		// Token: 0x04001AF6 RID: 6902
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001AF7 RID: 6903
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_Int32_0;

		// Token: 0x04001AF8 RID: 6904
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_Int32_0;

		// Token: 0x04001AF9 RID: 6905
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Void_Mesh_Matrix4x4_Material_0;

		// Token: 0x04001AFA RID: 6906
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_Int32_0;

		// Token: 0x04001AFB RID: 6907
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_Int32_0;

		// Token: 0x04001AFC RID: 6908
		private static readonly IntPtr NativeMethodInfoPtr_DrawRenderer_Public_Void_Renderer_Material_0;

		// Token: 0x04001AFD RID: 6909
		private static readonly IntPtr NativeMethodInfoPtr_DrawRendererList_Public_Void_RendererList_0;

		// Token: 0x04001AFE RID: 6910
		private static readonly IntPtr NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001AFF RID: 6911
		private static readonly IntPtr NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_0;

		// Token: 0x04001B00 RID: 6912
		private static readonly IntPtr NativeMethodInfoPtr_DrawProcedural_Public_Void_Matrix4x4_Material_Int32_MeshTopology_Int32_0;

		// Token: 0x04001B01 RID: 6913
		private static readonly IntPtr NativeMethodInfoPtr_DrawMeshInstanced_Public_Void_Mesh_Int32_Material_Int32_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001B02 RID: 6914
		private static readonly IntPtr NativeMethodInfoPtr_DrawOcclusionMesh_Public_Void_RectInt_0;

		// Token: 0x04001B03 RID: 6915
		private static readonly IntPtr NativeMethodInfoPtr_SetRandomWriteTarget_Public_Void_Int32_GraphicsBuffer_Boolean_0;

		// Token: 0x04001B04 RID: 6916
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_0;

		// Token: 0x04001B05 RID: 6917
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_Texture_RenderTargetIdentifier_Material_0;

		// Token: 0x04001B06 RID: 6918
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_0;

		// Token: 0x04001B07 RID: 6919
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_0;

		// Token: 0x04001B08 RID: 6920
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Void_RenderTargetIdentifier_RenderTargetIdentifier_Material_Int32_0;

		// Token: 0x04001B09 RID: 6921
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalFloat_Public_Void_String_Single_0;

		// Token: 0x04001B0A RID: 6922
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalInteger_Public_Void_String_Int32_0;

		// Token: 0x04001B0B RID: 6923
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVector_Public_Void_String_Vector4_0;

		// Token: 0x04001B0C RID: 6924
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Public_Void_String_RenderTargetIdentifier_0;

		// Token: 0x04001B0D RID: 6925
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_0;

		// Token: 0x04001B0E RID: 6926
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalTexture_Public_Void_Int32_RenderTargetIdentifier_RenderTextureSubElement_0;

		// Token: 0x04001B0F RID: 6927
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalBuffer_Public_Void_Int32_ComputeBuffer_0;

		// Token: 0x04001B10 RID: 6928
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_Int32_Int32_Int32_0;

		// Token: 0x04001B11 RID: 6929
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalConstantBuffer_Public_Void_ComputeBuffer_String_Int32_Int32_0;

		// Token: 0x04001B12 RID: 6930
		private static readonly IntPtr NativeMethodInfoPtr_SetSinglePassStereo_Public_Void_SinglePassStereoMode_0;

		// Token: 0x04001B13 RID: 6931
		private static readonly IntPtr NativeMethodInfoPtr_IssuePluginEventAndData_Public_Void_IntPtr_Int32_IntPtr_0;

		// Token: 0x04001B14 RID: 6932
		private static readonly IntPtr NativeMethodInfoPtr_SetComputeMatrixParam_Injected_Private_Void_ComputeShader_Int32_byref_Matrix4x4_0;

		// Token: 0x04001B15 RID: 6933
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Void_Mesh_byref_Matrix4x4_Material_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001B16 RID: 6934
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawRendererList_Injected_Private_Void_byref_RendererList_0;

		// Token: 0x04001B17 RID: 6935
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawProcedural_Injected_Private_Void_byref_Matrix4x4_Material_Int32_MeshTopology_Int32_Int32_MaterialPropertyBlock_0;

		// Token: 0x04001B18 RID: 6936
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawOcclusionMesh_Injected_Private_Void_byref_RectInt_0;

		// Token: 0x04001B19 RID: 6937
		private static readonly IntPtr NativeMethodInfoPtr_SetViewport_Injected_Private_Void_byref_Rect_0;

		// Token: 0x04001B1A RID: 6938
		private static readonly IntPtr NativeMethodInfoPtr_EnableScissorRect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x04001B1B RID: 6939
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Texture_Injected_Private_Void_Texture_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0;

		// Token: 0x04001B1C RID: 6940
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Identifier_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_Material_Int32_byref_Vector2_byref_Vector2_Int32_Int32_0;

		// Token: 0x04001B1D RID: 6941
		private static readonly IntPtr NativeMethodInfoPtr_GetTemporaryRTWithDescriptor_Injected_Private_Void_Int32_byref_RenderTextureDescriptor_FilterMode_0;

		// Token: 0x04001B1E RID: 6942
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTarget_Injected_Private_Void_RTClearFlags_byref_Color_Single_UInt32_0;

		// Token: 0x04001B1F RID: 6943
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalVector_Injected_Private_Void_Int32_byref_Vector4_0;

		// Token: 0x04001B20 RID: 6944
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalColor_Injected_Private_Void_Int32_byref_Color_0;

		// Token: 0x04001B21 RID: 6945
		private static readonly IntPtr NativeMethodInfoPtr_SetGlobalMatrix_Injected_Private_Void_Int32_byref_Matrix4x4_0;

		// Token: 0x04001B22 RID: 6946
		private static readonly IntPtr NativeMethodInfoPtr_SetViewProjectionMatrices_Injected_Private_Void_byref_Matrix4x4_byref_Matrix4x4_0;

		// Token: 0x04001B23 RID: 6947
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetSingle_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_0;

		// Token: 0x04001B24 RID: 6948
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetColorDepth_Internal_Injected_Private_Void_byref_RenderTargetIdentifier_byref_RenderTargetIdentifier_RenderBufferLoadAction_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_RenderTargetFlags_0;

		// Token: 0x04001B25 RID: 6949
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetMultiSubtarget_Injected_Private_Void_Il2CppStructArray_1_RenderTargetIdentifier_byref_RenderTargetIdentifier_Il2CppStructArray_1_RenderBufferLoadAction_Il2CppStructArray_1_RenderBufferStoreAction_RenderBufferLoadAction_RenderBufferStoreAction_Int32_CubemapFace_Int32_0;

		// Token: 0x04001B26 RID: 6950
		private static readonly CommandBuffer.WaitAllAsyncReadbackRequestsDelegate WaitAllAsyncReadbackRequestsDelegateField;

		// Token: 0x04001B27 RID: 6951
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_1Delegate Internal_RequestAsyncReadback_1DelegateField;

		// Token: 0x04001B28 RID: 6952
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_2Delegate Internal_RequestAsyncReadback_2DelegateField;

		// Token: 0x04001B29 RID: 6953
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_3Delegate Internal_RequestAsyncReadback_3DelegateField;

		// Token: 0x04001B2A RID: 6954
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_4Delegate Internal_RequestAsyncReadback_4DelegateField;

		// Token: 0x04001B2B RID: 6955
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_5Delegate Internal_RequestAsyncReadback_5DelegateField;

		// Token: 0x04001B2C RID: 6956
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_6Delegate Internal_RequestAsyncReadback_6DelegateField;

		// Token: 0x04001B2D RID: 6957
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_7Delegate Internal_RequestAsyncReadback_7DelegateField;

		// Token: 0x04001B2E RID: 6958
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_8Delegate Internal_RequestAsyncReadback_8DelegateField;

		// Token: 0x04001B2F RID: 6959
		private static readonly CommandBuffer.Internal_RequestAsyncReadback_9Delegate Internal_RequestAsyncReadback_9DelegateField;

		// Token: 0x04001B30 RID: 6960
		private static readonly CommandBuffer.SetInvertCullingDelegate SetInvertCullingDelegateField;

		// Token: 0x04001B31 RID: 6961
		private static readonly CommandBuffer.SetComputeVectorArrayParamDelegate SetComputeVectorArrayParamDelegateField;

		// Token: 0x04001B32 RID: 6962
		private static readonly CommandBuffer.SetComputeMatrixArrayParamDelegate SetComputeMatrixArrayParamDelegateField;

		// Token: 0x04001B33 RID: 6963
		private static readonly CommandBuffer.Internal_SetComputeBufferParamDelegate Internal_SetComputeBufferParamDelegateField;

		// Token: 0x04001B34 RID: 6964
		private static readonly CommandBuffer.Internal_SetComputeConstantGraphicsBufferParamDelegate Internal_SetComputeConstantGraphicsBufferParamDelegateField;

		// Token: 0x04001B35 RID: 6965
		private static readonly CommandBuffer.Internal_DispatchComputeIndirectDelegate Internal_DispatchComputeIndirectDelegateField;

		// Token: 0x04001B36 RID: 6966
		private static readonly CommandBuffer.Internal_DispatchComputeIndirectGraphicsBufferDelegate Internal_DispatchComputeIndirectGraphicsBufferDelegateField;

		// Token: 0x04001B37 RID: 6967
		private static readonly CommandBuffer.Internal_SetRayTracingBufferParamDelegate Internal_SetRayTracingBufferParamDelegateField;

		// Token: 0x04001B38 RID: 6968
		private static readonly CommandBuffer.Internal_SetRayTracingConstantComputeBufferParamDelegate Internal_SetRayTracingConstantComputeBufferParamDelegateField;

		// Token: 0x04001B39 RID: 6969
		private static readonly CommandBuffer.Internal_SetRayTracingConstantGraphicsBufferParamDelegate Internal_SetRayTracingConstantGraphicsBufferParamDelegateField;

		// Token: 0x04001B3A RID: 6970
		private static readonly CommandBuffer.Internal_SetRayTracingTextureParamDelegate Internal_SetRayTracingTextureParamDelegateField;

		// Token: 0x04001B3B RID: 6971
		private static readonly CommandBuffer.Internal_SetRayTracingFloatParamDelegate Internal_SetRayTracingFloatParamDelegateField;

		// Token: 0x04001B3C RID: 6972
		private static readonly CommandBuffer.Internal_SetRayTracingIntParamDelegate Internal_SetRayTracingIntParamDelegateField;

		// Token: 0x04001B3D RID: 6973
		private static readonly CommandBuffer.Internal_SetRayTracingVectorArrayParamDelegate Internal_SetRayTracingVectorArrayParamDelegateField;

		// Token: 0x04001B3E RID: 6974
		private static readonly CommandBuffer.Internal_SetRayTracingMatrixArrayParamDelegate Internal_SetRayTracingMatrixArrayParamDelegateField;

		// Token: 0x04001B3F RID: 6975
		private static readonly CommandBuffer.Internal_SetRayTracingFloatsDelegate Internal_SetRayTracingFloatsDelegateField;

		// Token: 0x04001B40 RID: 6976
		private static readonly CommandBuffer.Internal_SetRayTracingIntsDelegate Internal_SetRayTracingIntsDelegateField;

		// Token: 0x04001B41 RID: 6977
		private static readonly CommandBuffer.Internal_SetRayTracingAccelerationStructureDelegate Internal_SetRayTracingAccelerationStructureDelegateField;

		// Token: 0x04001B42 RID: 6978
		private static readonly CommandBuffer.SetRayTracingShaderPassDelegate SetRayTracingShaderPassDelegateField;

		// Token: 0x04001B43 RID: 6979
		private static readonly CommandBuffer.Internal_DispatchRaysDelegate Internal_DispatchRaysDelegateField;

		// Token: 0x04001B44 RID: 6980
		private static readonly CommandBuffer.Internal_ResolveAntiAliasedSurfaceDelegate Internal_ResolveAntiAliasedSurfaceDelegateField;

		// Token: 0x04001B45 RID: 6981
		private static readonly CommandBuffer.CopyCounterValueCCDelegate CopyCounterValueCCDelegateField;

		// Token: 0x04001B46 RID: 6982
		private static readonly CommandBuffer.CopyCounterValueGCDelegate CopyCounterValueGCDelegateField;

		// Token: 0x04001B47 RID: 6983
		private static readonly CommandBuffer.CopyCounterValueCGDelegate CopyCounterValueCGDelegateField;

		// Token: 0x04001B48 RID: 6984
		private static readonly CommandBuffer.CopyCounterValueGGDelegate CopyCounterValueGGDelegateField;

		// Token: 0x04001B49 RID: 6985
		private static readonly CommandBuffer.get_nameDelegate get_nameDelegateField;

		// Token: 0x04001B4A RID: 6986
		private static readonly CommandBuffer.get_sizeInBytesDelegate get_sizeInBytesDelegateField;

		// Token: 0x04001B4B RID: 6987
		private static readonly CommandBuffer.Internal_DrawMeshInstancedProceduralDelegate Internal_DrawMeshInstancedProceduralDelegateField;

		// Token: 0x04001B4C RID: 6988
		private static readonly CommandBuffer.Internal_DrawMeshInstancedIndirectDelegate Internal_DrawMeshInstancedIndirectDelegateField;

		// Token: 0x04001B4D RID: 6989
		private static readonly CommandBuffer.Internal_DrawMeshInstancedIndirectGraphicsBufferDelegate Internal_DrawMeshInstancedIndirectGraphicsBufferDelegateField;

		// Token: 0x04001B4E RID: 6990
		private static readonly CommandBuffer.SetRandomWriteTarget_TextureDelegate SetRandomWriteTarget_TextureDelegateField;

		// Token: 0x04001B4F RID: 6991
		private static readonly CommandBuffer.SetRandomWriteTarget_BufferDelegate SetRandomWriteTarget_BufferDelegateField;

		// Token: 0x04001B50 RID: 6992
		private static readonly CommandBuffer.CopyTexture_InternalDelegate CopyTexture_InternalDelegateField;

		// Token: 0x04001B51 RID: 6993
		private static readonly CommandBuffer.GetTemporaryRTDelegate GetTemporaryRTDelegateField;

		// Token: 0x04001B52 RID: 6994
		private static readonly CommandBuffer.GetTemporaryRTArrayDelegate GetTemporaryRTArrayDelegateField;

		// Token: 0x04001B53 RID: 6995
		private static readonly CommandBuffer.SetGlobalFloatArrayListImplDelegate SetGlobalFloatArrayListImplDelegateField;

		// Token: 0x04001B54 RID: 6996
		private static readonly CommandBuffer.SetGlobalVectorArrayListImplDelegate SetGlobalVectorArrayListImplDelegateField;

		// Token: 0x04001B55 RID: 6997
		private static readonly CommandBuffer.SetGlobalMatrixArrayListImplDelegate SetGlobalMatrixArrayListImplDelegateField;

		// Token: 0x04001B56 RID: 6998
		private static readonly CommandBuffer.SetGlobalGraphicsBufferInternalDelegate SetGlobalGraphicsBufferInternalDelegateField;

		// Token: 0x04001B57 RID: 6999
		private static readonly CommandBuffer.SetShadowSamplingMode_ImplDelegate SetShadowSamplingMode_ImplDelegateField;

		// Token: 0x04001B58 RID: 7000
		private static readonly CommandBuffer.IssuePluginEventInternalDelegate IssuePluginEventInternalDelegateField;

		// Token: 0x04001B59 RID: 7001
		private static readonly CommandBuffer.IssuePluginCustomBlitInternalDelegate IssuePluginCustomBlitInternalDelegateField;

		// Token: 0x04001B5A RID: 7002
		private static readonly CommandBuffer.IssuePluginCustomTextureUpdateInternalDelegate IssuePluginCustomTextureUpdateInternalDelegateField;

		// Token: 0x04001B5B RID: 7003
		private static readonly CommandBuffer.SetGlobalConstantGraphicsBufferInternalDelegate SetGlobalConstantGraphicsBufferInternalDelegateField;

		// Token: 0x04001B5C RID: 7004
		private static readonly CommandBuffer.InternalSetComputeBufferNativeDataDelegate InternalSetComputeBufferNativeDataDelegateField;

		// Token: 0x04001B5D RID: 7005
		private static readonly CommandBuffer.InternalSetComputeBufferCounterValueDelegate InternalSetComputeBufferCounterValueDelegateField;

		// Token: 0x04001B5E RID: 7006
		private static readonly CommandBuffer.InternalSetGraphicsBufferNativeDataDelegate InternalSetGraphicsBufferNativeDataDelegateField;

		// Token: 0x04001B5F RID: 7007
		private static readonly CommandBuffer.InternalSetGraphicsBufferDataDelegate InternalSetGraphicsBufferDataDelegateField;

		// Token: 0x04001B60 RID: 7008
		private static readonly CommandBuffer.InternalSetGraphicsBufferCounterValueDelegate InternalSetGraphicsBufferCounterValueDelegateField;

		// Token: 0x04001B61 RID: 7009
		private static readonly CommandBuffer.CopyBufferImplDelegate CopyBufferImplDelegateField;

		// Token: 0x04001B62 RID: 7010
		private static readonly CommandBuffer.ConvertTexture_Internal_InjectedDelegate ConvertTexture_Internal_InjectedDelegateField;

		// Token: 0x04001B63 RID: 7011
		private static readonly CommandBuffer.SetComputeVectorParam_InjectedDelegate SetComputeVectorParam_InjectedDelegateField;

		// Token: 0x04001B64 RID: 7012
		private static readonly CommandBuffer.Internal_SetRayTracingVectorParam_InjectedDelegate Internal_SetRayTracingVectorParam_InjectedDelegateField;

		// Token: 0x04001B65 RID: 7013
		private static readonly CommandBuffer.Internal_SetRayTracingMatrixParam_InjectedDelegate Internal_SetRayTracingMatrixParam_InjectedDelegateField;

		// Token: 0x04001B66 RID: 7014
		private static readonly CommandBuffer.Internal_BuildRayTracingAccelerationStructure_InjectedDelegate Internal_BuildRayTracingAccelerationStructure_InjectedDelegateField;

		// Token: 0x04001B67 RID: 7015
		private static readonly CommandBuffer.Internal_GenerateMips_InjectedDelegate Internal_GenerateMips_InjectedDelegateField;

		// Token: 0x04001B68 RID: 7016
		private static readonly CommandBuffer.Internal_DrawProceduralIndexed_InjectedDelegate Internal_DrawProceduralIndexed_InjectedDelegateField;

		// Token: 0x04001B69 RID: 7017
		private static readonly CommandBuffer.Internal_DrawProceduralIndirect_InjectedDelegate Internal_DrawProceduralIndirect_InjectedDelegateField;

		// Token: 0x04001B6A RID: 7018
		private static readonly CommandBuffer.Internal_DrawProceduralIndexedIndirect_InjectedDelegate Internal_DrawProceduralIndexedIndirect_InjectedDelegateField;

		// Token: 0x04001B6B RID: 7019
		private static readonly CommandBuffer.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField;

		// Token: 0x04001B6C RID: 7020
		private static readonly CommandBuffer.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField;

		// Token: 0x04001B6D RID: 7021
		private static readonly CommandBuffer.SetViewMatrix_InjectedDelegate SetViewMatrix_InjectedDelegateField;

		// Token: 0x04001B6E RID: 7022
		private static readonly CommandBuffer.SetProjectionMatrix_InjectedDelegate SetProjectionMatrix_InjectedDelegateField;

		// Token: 0x04001B6F RID: 7023
		private static readonly CommandBuffer.IncrementUpdateCount_InjectedDelegate IncrementUpdateCount_InjectedDelegateField;

		// Token: 0x04001B70 RID: 7024
		private static readonly CommandBuffer.SetRenderTargetMulti_Internal_InjectedDelegate SetRenderTargetMulti_Internal_InjectedDelegateField;

		// Token: 0x04001B71 RID: 7025
		private static readonly CommandBuffer.SetRenderTargetColorDepthSubtarget_InjectedDelegate SetRenderTargetColorDepthSubtarget_InjectedDelegateField;

		// Token: 0x04001B72 RID: 7026
		private static readonly CommandBuffer.Internal_ProcessVTFeedback_InjectedDelegate Internal_ProcessVTFeedback_InjectedDelegateField;

		// Token: 0x0200085E RID: 2142
		// (Invoke) Token: 0x06002CCB RID: 11467
		private delegate void WaitAllAsyncReadbackRequestsDelegate(IntPtr @this);

		// Token: 0x0200085F RID: 2143
		// (Invoke) Token: 0x06002CCD RID: 11469
		private delegate void Internal_RequestAsyncReadback_1Delegate(IntPtr @this, IntPtr src, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000860 RID: 2144
		// (Invoke) Token: 0x06002CCF RID: 11471
		private delegate void Internal_RequestAsyncReadback_2Delegate(IntPtr @this, IntPtr src, int size, int offset, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000861 RID: 2145
		// (Invoke) Token: 0x06002CD1 RID: 11473
		private delegate void Internal_RequestAsyncReadback_3Delegate(IntPtr @this, IntPtr src, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000862 RID: 2146
		// (Invoke) Token: 0x06002CD3 RID: 11475
		private delegate void Internal_RequestAsyncReadback_4Delegate(IntPtr @this, IntPtr src, int mipIndex, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000863 RID: 2147
		// (Invoke) Token: 0x06002CD5 RID: 11477
		private delegate void Internal_RequestAsyncReadback_5Delegate(IntPtr @this, IntPtr src, int mipIndex, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000864 RID: 2148
		// (Invoke) Token: 0x06002CD7 RID: 11479
		private delegate void Internal_RequestAsyncReadback_6Delegate(IntPtr @this, IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000865 RID: 2149
		// (Invoke) Token: 0x06002CD9 RID: 11481
		private delegate void Internal_RequestAsyncReadback_7Delegate(IntPtr @this, IntPtr src, int mipIndex, int x, int width, int y, int height, int z, int depth, UnityEngine.Experimental.Rendering.GraphicsFormat dstFormat, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000866 RID: 2150
		// (Invoke) Token: 0x06002CDB RID: 11483
		private delegate void Internal_RequestAsyncReadback_8Delegate(IntPtr @this, IntPtr src, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000867 RID: 2151
		// (Invoke) Token: 0x06002CDD RID: 11485
		private delegate void Internal_RequestAsyncReadback_9Delegate(IntPtr @this, IntPtr src, int size, int offset, IntPtr callback, IntPtr nativeArrayData);

		// Token: 0x02000868 RID: 2152
		// (Invoke) Token: 0x06002CDF RID: 11487
		private delegate void SetInvertCullingDelegate(IntPtr @this, bool invertCulling);

		// Token: 0x02000869 RID: 2153
		// (Invoke) Token: 0x06002CE1 RID: 11489
		private delegate void SetComputeVectorArrayParamDelegate(IntPtr @this, IntPtr computeShader, int nameID, IntPtr values);

		// Token: 0x0200086A RID: 2154
		// (Invoke) Token: 0x06002CE3 RID: 11491
		private delegate void SetComputeMatrixArrayParamDelegate(IntPtr @this, IntPtr computeShader, int nameID, IntPtr values);

		// Token: 0x0200086B RID: 2155
		// (Invoke) Token: 0x06002CE5 RID: 11493
		private delegate void Internal_SetComputeBufferParamDelegate(IntPtr @this, IntPtr computeShader, int kernelIndex, int nameID, IntPtr buffer);

		// Token: 0x0200086C RID: 2156
		// (Invoke) Token: 0x06002CE7 RID: 11495
		private delegate void Internal_SetComputeConstantGraphicsBufferParamDelegate(IntPtr @this, IntPtr computeShader, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x0200086D RID: 2157
		// (Invoke) Token: 0x06002CE9 RID: 11497
		private delegate void Internal_DispatchComputeIndirectDelegate(IntPtr @this, IntPtr computeShader, int kernelIndex, IntPtr indirectBuffer, uint argsOffset);

		// Token: 0x0200086E RID: 2158
		// (Invoke) Token: 0x06002CEB RID: 11499
		private delegate void Internal_DispatchComputeIndirectGraphicsBufferDelegate(IntPtr @this, IntPtr computeShader, int kernelIndex, IntPtr indirectBuffer, uint argsOffset);

		// Token: 0x0200086F RID: 2159
		// (Invoke) Token: 0x06002CED RID: 11501
		private delegate void Internal_SetRayTracingBufferParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr buffer);

		// Token: 0x02000870 RID: 2160
		// (Invoke) Token: 0x06002CEF RID: 11503
		private delegate void Internal_SetRayTracingConstantComputeBufferParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x02000871 RID: 2161
		// (Invoke) Token: 0x06002CF1 RID: 11505
		private delegate void Internal_SetRayTracingConstantGraphicsBufferParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr buffer, int offset, int size);

		// Token: 0x02000872 RID: 2162
		// (Invoke) Token: 0x06002CF3 RID: 11507
		private delegate void Internal_SetRayTracingTextureParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr rt);

		// Token: 0x02000873 RID: 2163
		// (Invoke) Token: 0x06002CF5 RID: 11509
		private delegate void Internal_SetRayTracingFloatParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, float val);

		// Token: 0x02000874 RID: 2164
		// (Invoke) Token: 0x06002CF7 RID: 11511
		private delegate void Internal_SetRayTracingIntParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, int val);

		// Token: 0x02000875 RID: 2165
		// (Invoke) Token: 0x06002CF9 RID: 11513
		private delegate void Internal_SetRayTracingVectorArrayParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr values);

		// Token: 0x02000876 RID: 2166
		// (Invoke) Token: 0x06002CFB RID: 11515
		private delegate void Internal_SetRayTracingMatrixArrayParamDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr values);

		// Token: 0x02000877 RID: 2167
		// (Invoke) Token: 0x06002CFD RID: 11517
		private delegate void Internal_SetRayTracingFloatsDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr values);

		// Token: 0x02000878 RID: 2168
		// (Invoke) Token: 0x06002CFF RID: 11519
		private delegate void Internal_SetRayTracingIntsDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr values);

		// Token: 0x02000879 RID: 2169
		// (Invoke) Token: 0x06002D01 RID: 11521
		private delegate void Internal_SetRayTracingAccelerationStructureDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr accelerationStructure);

		// Token: 0x0200087A RID: 2170
		// (Invoke) Token: 0x06002D03 RID: 11523
		private delegate void SetRayTracingShaderPassDelegate(IntPtr @this, IntPtr rayTracingShader, IntPtr passName);

		// Token: 0x0200087B RID: 2171
		// (Invoke) Token: 0x06002D05 RID: 11525
		private delegate void Internal_DispatchRaysDelegate(IntPtr @this, IntPtr rayTracingShader, IntPtr rayGenShaderName, uint width, uint height, uint depth, IntPtr camera);

		// Token: 0x0200087C RID: 2172
		// (Invoke) Token: 0x06002D07 RID: 11527
		private delegate void Internal_ResolveAntiAliasedSurfaceDelegate(IntPtr @this, IntPtr rt, IntPtr target);

		// Token: 0x0200087D RID: 2173
		// (Invoke) Token: 0x06002D09 RID: 11529
		private delegate void CopyCounterValueCCDelegate(IntPtr @this, IntPtr src, IntPtr dst, uint dstOffsetBytes);

		// Token: 0x0200087E RID: 2174
		// (Invoke) Token: 0x06002D0B RID: 11531
		private delegate void CopyCounterValueGCDelegate(IntPtr @this, IntPtr src, IntPtr dst, uint dstOffsetBytes);

		// Token: 0x0200087F RID: 2175
		// (Invoke) Token: 0x06002D0D RID: 11533
		private delegate void CopyCounterValueCGDelegate(IntPtr @this, IntPtr src, IntPtr dst, uint dstOffsetBytes);

		// Token: 0x02000880 RID: 2176
		// (Invoke) Token: 0x06002D0F RID: 11535
		private delegate void CopyCounterValueGGDelegate(IntPtr @this, IntPtr src, IntPtr dst, uint dstOffsetBytes);

		// Token: 0x02000881 RID: 2177
		// (Invoke) Token: 0x06002D11 RID: 11537
		private delegate IntPtr get_nameDelegate(IntPtr @this);

		// Token: 0x02000882 RID: 2178
		// (Invoke) Token: 0x06002D13 RID: 11539
		private delegate int get_sizeInBytesDelegate(IntPtr @this);

		// Token: 0x02000883 RID: 2179
		// (Invoke) Token: 0x06002D15 RID: 11541
		private delegate void Internal_DrawMeshInstancedProceduralDelegate(IntPtr @this, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, int count, IntPtr properties);

		// Token: 0x02000884 RID: 2180
		// (Invoke) Token: 0x06002D17 RID: 11543
		private delegate void Internal_DrawMeshInstancedIndirectDelegate(IntPtr @this, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x02000885 RID: 2181
		// (Invoke) Token: 0x06002D19 RID: 11545
		private delegate void Internal_DrawMeshInstancedIndirectGraphicsBufferDelegate(IntPtr @this, IntPtr mesh, int submeshIndex, IntPtr material, int shaderPass, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x02000886 RID: 2182
		// (Invoke) Token: 0x06002D1B RID: 11547
		private delegate void SetRandomWriteTarget_TextureDelegate(IntPtr @this, int index, IntPtr rt);

		// Token: 0x02000887 RID: 2183
		// (Invoke) Token: 0x06002D1D RID: 11549
		private delegate void SetRandomWriteTarget_BufferDelegate(IntPtr @this, int index, IntPtr uav, bool preserveCounterValue);

		// Token: 0x02000888 RID: 2184
		// (Invoke) Token: 0x06002D1F RID: 11551
		private delegate void CopyTexture_InternalDelegate(IntPtr @this, IntPtr src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, IntPtr dst, int dstElement, int dstMip, int dstX, int dstY, int mode);

		// Token: 0x02000889 RID: 2185
		// (Invoke) Token: 0x06002D21 RID: 11553
		private delegate void GetTemporaryRTDelegate(IntPtr @this, int nameID, int width, int height, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite, RenderTextureMemoryless memorylessMode, bool useDynamicScale);

		// Token: 0x0200088A RID: 2186
		// (Invoke) Token: 0x06002D23 RID: 11555
		private delegate void GetTemporaryRTArrayDelegate(IntPtr @this, int nameID, int width, int height, int slices, int depthBuffer, FilterMode filter, UnityEngine.Experimental.Rendering.GraphicsFormat format, int antiAliasing, bool enableRandomWrite, bool useDynamicScale);

		// Token: 0x0200088B RID: 2187
		// (Invoke) Token: 0x06002D25 RID: 11557
		private delegate void SetGlobalFloatArrayListImplDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x0200088C RID: 2188
		// (Invoke) Token: 0x06002D27 RID: 11559
		private delegate void SetGlobalVectorArrayListImplDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x0200088D RID: 2189
		// (Invoke) Token: 0x06002D29 RID: 11561
		private delegate void SetGlobalMatrixArrayListImplDelegate(IntPtr @this, int nameID, IntPtr values);

		// Token: 0x0200088E RID: 2190
		// (Invoke) Token: 0x06002D2B RID: 11563
		private delegate void SetGlobalGraphicsBufferInternalDelegate(IntPtr @this, int nameID, IntPtr value);

		// Token: 0x0200088F RID: 2191
		// (Invoke) Token: 0x06002D2D RID: 11565
		private delegate void SetShadowSamplingMode_ImplDelegate(IntPtr @this, IntPtr shadowmap, ShadowSamplingMode mode);

		// Token: 0x02000890 RID: 2192
		// (Invoke) Token: 0x06002D2F RID: 11567
		private delegate void IssuePluginEventInternalDelegate(IntPtr @this, IntPtr callback, int eventID);

		// Token: 0x02000891 RID: 2193
		// (Invoke) Token: 0x06002D31 RID: 11569
		private delegate void IssuePluginCustomBlitInternalDelegate(IntPtr @this, IntPtr callback, uint command, IntPtr source, IntPtr dest, uint commandParam, uint commandFlags);

		// Token: 0x02000892 RID: 2194
		// (Invoke) Token: 0x06002D33 RID: 11571
		private delegate void IssuePluginCustomTextureUpdateInternalDelegate(IntPtr @this, IntPtr callback, IntPtr targetTexture, uint userData, bool useNewUnityRenderingExtTextureUpdateParamsV2);

		// Token: 0x02000893 RID: 2195
		// (Invoke) Token: 0x06002D35 RID: 11573
		private delegate void SetGlobalConstantGraphicsBufferInternalDelegate(IntPtr @this, IntPtr buffer, int nameID, int offset, int size);

		// Token: 0x02000894 RID: 2196
		// (Invoke) Token: 0x06002D37 RID: 11575
		private delegate void InternalSetComputeBufferNativeDataDelegate(IntPtr @this, IntPtr buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		// Token: 0x02000895 RID: 2197
		// (Invoke) Token: 0x06002D39 RID: 11577
		private delegate void InternalSetComputeBufferCounterValueDelegate(IntPtr @this, IntPtr buffer, uint counterValue);

		// Token: 0x02000896 RID: 2198
		// (Invoke) Token: 0x06002D3B RID: 11579
		private delegate void InternalSetGraphicsBufferNativeDataDelegate(IntPtr @this, IntPtr buffer, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		// Token: 0x02000897 RID: 2199
		// (Invoke) Token: 0x06002D3D RID: 11581
		private delegate void InternalSetGraphicsBufferDataDelegate(IntPtr @this, IntPtr buffer, IntPtr data, int managedBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize);

		// Token: 0x02000898 RID: 2200
		// (Invoke) Token: 0x06002D3F RID: 11583
		private delegate void InternalSetGraphicsBufferCounterValueDelegate(IntPtr @this, IntPtr buffer, uint counterValue);

		// Token: 0x02000899 RID: 2201
		// (Invoke) Token: 0x06002D41 RID: 11585
		private delegate void CopyBufferImplDelegate(IntPtr @this, IntPtr source, IntPtr dest);

		// Token: 0x0200089A RID: 2202
		// (Invoke) Token: 0x06002D43 RID: 11587
		private delegate void ConvertTexture_Internal_InjectedDelegate(IntPtr @this, IntPtr src, int srcElement, IntPtr dst, int dstElement);

		// Token: 0x0200089B RID: 2203
		// (Invoke) Token: 0x06002D45 RID: 11589
		private delegate void SetComputeVectorParam_InjectedDelegate(IntPtr @this, IntPtr computeShader, int nameID, IntPtr val);

		// Token: 0x0200089C RID: 2204
		// (Invoke) Token: 0x06002D47 RID: 11591
		private delegate void Internal_SetRayTracingVectorParam_InjectedDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr val);

		// Token: 0x0200089D RID: 2205
		// (Invoke) Token: 0x06002D49 RID: 11593
		private delegate void Internal_SetRayTracingMatrixParam_InjectedDelegate(IntPtr @this, IntPtr rayTracingShader, int nameID, IntPtr val);

		// Token: 0x0200089E RID: 2206
		// (Invoke) Token: 0x06002D4B RID: 11595
		private delegate void Internal_BuildRayTracingAccelerationStructure_InjectedDelegate(IntPtr @this, IntPtr accelerationStructure, IntPtr relativeOrigin);

		// Token: 0x0200089F RID: 2207
		// (Invoke) Token: 0x06002D4D RID: 11597
		private delegate void Internal_GenerateMips_InjectedDelegate(IntPtr @this, IntPtr rt);

		// Token: 0x020008A0 RID: 2208
		// (Invoke) Token: 0x06002D4F RID: 11599
		private delegate void Internal_DrawProceduralIndexed_InjectedDelegate(IntPtr @this, IntPtr indexBuffer, IntPtr matrix, IntPtr material, int shaderPass, MeshTopology topology, int indexCount, int instanceCount, IntPtr properties);

		// Token: 0x020008A1 RID: 2209
		// (Invoke) Token: 0x06002D51 RID: 11601
		private delegate void Internal_DrawProceduralIndirect_InjectedDelegate(IntPtr @this, IntPtr matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x020008A2 RID: 2210
		// (Invoke) Token: 0x06002D53 RID: 11603
		private delegate void Internal_DrawProceduralIndexedIndirect_InjectedDelegate(IntPtr @this, IntPtr indexBuffer, IntPtr matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x020008A3 RID: 2211
		// (Invoke) Token: 0x06002D55 RID: 11605
		private delegate void Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate(IntPtr @this, IntPtr matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x020008A4 RID: 2212
		// (Invoke) Token: 0x06002D57 RID: 11607
		private delegate void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate(IntPtr @this, IntPtr indexBuffer, IntPtr matrix, IntPtr material, int shaderPass, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr properties);

		// Token: 0x020008A5 RID: 2213
		// (Invoke) Token: 0x06002D59 RID: 11609
		private delegate void SetViewMatrix_InjectedDelegate(IntPtr @this, IntPtr view);

		// Token: 0x020008A6 RID: 2214
		// (Invoke) Token: 0x06002D5B RID: 11611
		private delegate void SetProjectionMatrix_InjectedDelegate(IntPtr @this, IntPtr proj);

		// Token: 0x020008A7 RID: 2215
		// (Invoke) Token: 0x06002D5D RID: 11613
		private delegate void IncrementUpdateCount_InjectedDelegate(IntPtr @this, IntPtr dest);

		// Token: 0x020008A8 RID: 2216
		// (Invoke) Token: 0x06002D5F RID: 11615
		private delegate void SetRenderTargetMulti_Internal_InjectedDelegate(IntPtr @this, IntPtr colors, IntPtr depth, IntPtr colorLoadActions, IntPtr colorStoreActions, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, RenderTargetFlags flags);

		// Token: 0x020008A9 RID: 2217
		// (Invoke) Token: 0x06002D61 RID: 11617
		private delegate void SetRenderTargetColorDepthSubtarget_InjectedDelegate(IntPtr @this, IntPtr color, IntPtr depth, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int mipLevel, CubemapFace cubemapFace, int depthSlice);

		// Token: 0x020008AA RID: 2218
		// (Invoke) Token: 0x06002D63 RID: 11619
		private delegate void Internal_ProcessVTFeedback_InjectedDelegate(IntPtr @this, IntPtr rt, IntPtr resolver, int slice, int x, int width, int y, int height, int mip);
	}
}
