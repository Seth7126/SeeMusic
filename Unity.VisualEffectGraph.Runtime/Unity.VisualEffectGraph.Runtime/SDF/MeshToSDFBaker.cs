using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.VFX.SDF
{
	// Token: 0x02000012 RID: 18
	public class MeshToSDFBaker : Object
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004794 File Offset: 0x00002994
		public unsafe RenderTexture SdfTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_get_SdfTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000047EC File Offset: 0x000029EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1137050, RefRangeEnd = 1137052, XrefRangeStart = 1137016, XrefRangeEnd = 1137050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMeshFromList(List<Mesh> meshes, List<Matrix4x4> transforms)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meshes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transforms);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitMeshFromList_Private_Void_List_1_Mesh_List_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004860 File Offset: 0x00002A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137052, XrefRangeEnd = 1137060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitCommandBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitCommandBuffer_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000048A4 File Offset: 0x00002AA4
		[CallerCount(0)]
		public unsafe int GetTotalVoxelCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetTotalVoxelCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000048F4 File Offset: 0x00002AF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137088, RefRangeEnd = 1137089, XrefRangeStart = 1137060, XrefRangeEnd = 1137088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSizeBox()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitSizeBox_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004938 File Offset: 0x00002B38
		[CallerCount(0)]
		public unsafe Vector3Int GetGridSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetGridSize_Public_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004988 File Offset: 0x00002B88
		[CallerCount(0)]
		public unsafe Vector3 GetActualBoxSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetActualBoxSize_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000049D8 File Offset: 0x00002BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137089, XrefRangeEnd = 1137127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshToSDFBaker(Vector3 sizeBox, Vector3 center, int maxRes, Mesh mesh, int signPassesCount = 1, float threshold = 0.5f, float sdfOffset = 0f, CommandBuffer cmd = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sizeBox;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref center;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxRes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signPassesCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004AC4 File Offset: 0x00002CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137127, XrefRangeEnd = 1137158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MeshToSDFBaker(Vector3 sizeBox, Vector3 center, int maxRes, List<Mesh> meshes, List<Matrix4x4> transforms, int signPassesCount = 1, float threshold = 0.5f, float sdfOffset = 0f, CommandBuffer cmd = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sizeBox;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref center;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxRes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meshes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transforms);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signPassesCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfOffset;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004BCC File Offset: 0x00002DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137158, XrefRangeEnd = 1137167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MeshToSDFBaker.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004C1C File Offset: 0x00002E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137167, XrefRangeEnd = 1137169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reinit(Vector3 sizeBox, Vector3 center, int maxRes, Mesh mesh, int signPassesCount = 1, float threshold = 0.5f, float sdfOffset = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sizeBox;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref center;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxRes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signPassesCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004CE8 File Offset: 0x00002EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137169, XrefRangeEnd = 1137171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reinit(Vector3 sizeBox, Vector3 center, int maxRes, List<Mesh> meshes, List<Matrix4x4> transforms, int signPassesCount = 1, float threshold = 0.5f, float sdfOffset = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sizeBox;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref center;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxRes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meshes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transforms);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signPassesCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sdfOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004DCC File Offset: 0x00002FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137185, RefRangeEnd = 1137186, XrefRangeStart = 1137171, XrefRangeEnd = 1137185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTextures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitTextures_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004E10 File Offset: 0x00003010
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1137249, RefRangeEnd = 1137253, XrefRangeStart = 1137186, XrefRangeEnd = 1137249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_Init_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004E54 File Offset: 0x00003054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1137266, RefRangeEnd = 1137268, XrefRangeStart = 1137253, XrefRangeEnd = 1137266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameras()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_UpdateCameras_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004E98 File Offset: 0x00003098
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1137273, RefRangeEnd = 1137276, XrefRangeStart = 1137268, XrefRangeEnd = 1137273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 ComputeOrthographicWorldToClip(Vector3 pos, Quaternion rot, float width, float height, float near, float far, out Matrix4x4 proj, out Matrix4x4 view)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref near;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref far;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &proj;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_ComputeOrthographicWorldToClip_Private_Matrix4x4_Vector3_Quaternion_Single_Single_Single_Single_byref_Matrix4x4_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004F84 File Offset: 0x00003184
		[CallerCount(0)]
		public unsafe int iDivUp(int a, int b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_iDivUp_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004FFC File Offset: 0x000031FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137276, XrefRangeEnd = 1137278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetThreadGroupsCount(int nbThreads, int threadCountPerGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nbThreads;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threadCountPerGroup;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetThreadGroupsCount_Private_Vector2Int_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005074 File Offset: 0x00003274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137372, RefRangeEnd = 1137373, XrefRangeStart = 1137278, XrefRangeEnd = 1137372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrefixSumCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_PrefixSumCount_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000050B8 File Offset: 0x000032B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137393, RefRangeEnd = 1137394, XrefRangeStart = 1137373, XrefRangeEnd = 1137393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SurfaceClosing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_SurfaceClosing_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000050FC File Offset: 0x000032FC
		[CallerCount(0)]
		public unsafe RenderTexture GetTextureVoxelPrincipal(int step)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref step;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetTextureVoxelPrincipal_Private_RenderTexture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005164 File Offset: 0x00003364
		[CallerCount(0)]
		public unsafe RenderTexture GetTextureVoxelBis(int step)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref step;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetTextureVoxelBis_Private_RenderTexture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000051CC File Offset: 0x000033CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137500, RefRangeEnd = 1137501, XrefRangeStart = 1137394, XrefRangeEnd = 1137500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005210 File Offset: 0x00003410
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137586, RefRangeEnd = 1137587, XrefRangeStart = 1137501, XrefRangeEnd = 1137586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateRayMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GenerateRayMap_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005254 File Offset: 0x00003454
		[CallerCount(0)]
		public unsafe RenderTexture GetSignMapPrincipal(int step)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref step;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetSignMapPrincipal_Private_RenderTexture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000052BC File Offset: 0x000034BC
		[CallerCount(0)]
		public unsafe RenderTexture GetSignMapBis(int step)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref step;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_GetSignMapBis_Private_RenderTexture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005324 File Offset: 0x00003524
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137643, RefRangeEnd = 1137644, XrefRangeStart = 1137587, XrefRangeEnd = 1137643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SignPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_SignPass_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005368 File Offset: 0x00003568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137644, XrefRangeEnd = 1137683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BakeSDF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_BakeSDF_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000053AC File Offset: 0x000035AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137695, RefRangeEnd = 1137696, XrefRangeStart = 1137683, XrefRangeEnd = 1137695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMeshBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitMeshBuffers_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000053F0 File Offset: 0x000035F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137736, RefRangeEnd = 1137737, XrefRangeStart = 1137696, XrefRangeEnd = 1137736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FirstDraw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_FirstDraw_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005434 File Offset: 0x00003634
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137762, RefRangeEnd = 1137763, XrefRangeStart = 1137737, XrefRangeEnd = 1137762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SecondDraw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_SecondDraw_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005478 File Offset: 0x00003678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137850, RefRangeEnd = 1137851, XrefRangeStart = 1137763, XrefRangeEnd = 1137850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildGeometry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_BuildGeometry_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000054BC File Offset: 0x000036BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1137851, XrefRangeEnd = 1137856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitGeometryBuffers(int upperBoundCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref upperBoundCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitGeometryBuffers_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005510 File Offset: 0x00003710
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1137879, RefRangeEnd = 1137881, XrefRangeStart = 1137856, XrefRangeEnd = 1137879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitPrefixSumBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_InitPrefixSumBuffers_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005554 File Offset: 0x00003754
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137925, RefRangeEnd = 1137926, XrefRangeStart = 1137881, XrefRangeEnd = 1137925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRenderTexturesAndBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_ClearRenderTexturesAndBuffers_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005598 File Offset: 0x00003798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1137970, RefRangeEnd = 1137971, XrefRangeStart = 1137926, XrefRangeEnd = 1137970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformDistanceTransformWinding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_PerformDistanceTransformWinding_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000055DC File Offset: 0x000037DC
		public unsafe RenderTexture RayMap
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_get_RayMap_Private_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005634 File Offset: 0x00003834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1138014, RefRangeEnd = 1138015, XrefRangeStart = 1137971, XrefRangeEnd = 1138014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseBuffersAndTextures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_ReleaseBuffersAndTextures_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005678 File Offset: 0x00003878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138015, XrefRangeEnd = 1138020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000056BC File Offset: 0x000038BC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1138029, RefRangeEnd = 1138048, XrefRangeStart = 1138020, XrefRangeEnd = 1138029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateGraphicsBufferIfNeeded(ref GraphicsBuffer gb, int length, int stride)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(gb);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stride;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_CreateGraphicsBufferIfNeeded_Private_Void_byref_GraphicsBuffer_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			gb = ((intPtr4 == 0) ? null : new GraphicsBuffer(intPtr4));
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000575C File Offset: 0x0000395C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138048, XrefRangeEnd = 1138050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseGraphicsBuffer(ref GraphicsBuffer gb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(gb);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_ReleaseGraphicsBuffer_Private_Void_byref_GraphicsBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				gb = ((intPtr4 == 0) ? null : new GraphicsBuffer(intPtr4));
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000057D8 File Offset: 0x000039D8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1138065, RefRangeEnd = 1138072, XrefRangeStart = 1138050, XrefRangeEnd = 1138065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateRenderTextureIfNeeded(ref RenderTexture rt, RenderTextureDescriptor rtDesc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rtDesc;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_CreateRenderTextureIfNeeded_Private_Void_byref_RenderTexture_RenderTextureDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			rt = ((intPtr4 == 0) ? null : new RenderTexture(intPtr4));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005864 File Offset: 0x00003A64
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1138082, RefRangeEnd = 1138090, XrefRangeStart = 1138072, XrefRangeEnd = 1138082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseRenderTexture(ref RenderTexture rt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.NativeMethodInfoPtr_ReleaseRenderTexture_Private_Void_byref_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				rt = ((intPtr4 == 0) ? null : new RenderTexture(intPtr4));
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000058E0 File Offset: 0x00003AE0
		// Note: this type is marked as 'beforefieldinit'.
		static MeshToSDFBaker()
		{
			Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.SDF", "MeshToSDFBaker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr);
			MeshToSDFBaker.NativeFieldInfoPtr_m_RayMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_RayMap");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SignMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SignMap");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SignMapBis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SignMapBis");
			MeshToSDFBaker.NativeFieldInfoPtr_m_RenderTextureViews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_RenderTextureViews");
			MeshToSDFBaker.NativeFieldInfoPtr_m_CounterBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_CounterBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_AccumCounterBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_AccumCounterBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesInVoxels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_TrianglesInVoxels");
			MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_TrianglesUV");
			MeshToSDFBaker.NativeFieldInfoPtr_m_TmpBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_TmpBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_AccumSumBlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_AccumSumBlocks");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SumBlocksBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_InSumBlocksBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_InSumBlocksBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksAdditional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SumBlocksAdditional");
			MeshToSDFBaker.NativeFieldInfoPtr_m_IndicesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_IndicesBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_VerticesBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesOutBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_VerticesOutBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_CoordFlipBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_CoordFlipBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_AabbBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_AabbBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_VertexBufferOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_VertexBufferOffset");
			MeshToSDFBaker.NativeFieldInfoPtr_m_ThreadGroupSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_ThreadGroupSize");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SignPassesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SignPassesCount");
			MeshToSDFBaker.NativeFieldInfoPtr_m_InOutThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_InOutThreshold");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Material");
			MeshToSDFBaker.NativeFieldInfoPtr_m_WorldToClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_WorldToClip");
			MeshToSDFBaker.NativeFieldInfoPtr_m_ProjMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_ProjMat");
			MeshToSDFBaker.NativeFieldInfoPtr_m_ViewMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_ViewMat");
			MeshToSDFBaker.NativeFieldInfoPtr_m_nStepsJFA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_nStepsJFA");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Kernels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Kernels");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Mesh");
			MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_textureVoxel");
			MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxelBis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_textureVoxelBis");
			MeshToSDFBaker.NativeFieldInfoPtr_m_DistanceTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_DistanceTexture");
			MeshToSDFBaker.NativeFieldInfoPtr_m_bufferVoxel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_bufferVoxel");
			MeshToSDFBaker.NativeFieldInfoPtr_m_computeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_computeShader");
			MeshToSDFBaker.NativeFieldInfoPtr_m_maxResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_maxResolution");
			MeshToSDFBaker.NativeFieldInfoPtr_m_MaxExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_MaxExtent");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SdfOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SdfOffset");
			MeshToSDFBaker.NativeFieldInfoPtr_nTriangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "nTriangles");
			MeshToSDFBaker.NativeFieldInfoPtr_m_SizeBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_SizeBox");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Center");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Cmd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Cmd");
			MeshToSDFBaker.NativeFieldInfoPtr_m_OwnsCommandBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_OwnsCommandBuffer");
			MeshToSDFBaker.NativeFieldInfoPtr_m_IsDisposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_IsDisposed");
			MeshToSDFBaker.NativeFieldInfoPtr_m_Dimensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_Dimensions");
			MeshToSDFBaker.NativeFieldInfoPtr_m_OffsetRayMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_OffsetRayMap");
			MeshToSDFBaker.NativeFieldInfoPtr_m_MinBoundsExtended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_MinBoundsExtended");
			MeshToSDFBaker.NativeFieldInfoPtr_m_MaxBoundsExtended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_MaxBoundsExtended");
			MeshToSDFBaker.NativeFieldInfoPtr_kMaxRecommandedGridSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "kMaxRecommandedGridSize");
			MeshToSDFBaker.NativeFieldInfoPtr_kMaxAbsoluteGridSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "kMaxAbsoluteGridSize");
			MeshToSDFBaker.NativeFieldInfoPtr_kNbActualRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "kNbActualRT");
			MeshToSDFBaker.NativeFieldInfoPtr_m_RuntimeResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "m_RuntimeResources");
			MeshToSDFBaker.NativeMethodInfoPtr_get_SdfTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663347);
			MeshToSDFBaker.NativeMethodInfoPtr_InitMeshFromList_Private_Void_List_1_Mesh_List_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663348);
			MeshToSDFBaker.NativeMethodInfoPtr_InitCommandBuffer_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663349);
			MeshToSDFBaker.NativeMethodInfoPtr_GetTotalVoxelCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663350);
			MeshToSDFBaker.NativeMethodInfoPtr_InitSizeBox_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663351);
			MeshToSDFBaker.NativeMethodInfoPtr_GetGridSize_Public_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663352);
			MeshToSDFBaker.NativeMethodInfoPtr_GetActualBoxSize_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663353);
			MeshToSDFBaker.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663354);
			MeshToSDFBaker.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663355);
			MeshToSDFBaker.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663356);
			MeshToSDFBaker.NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663357);
			MeshToSDFBaker.NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663358);
			MeshToSDFBaker.NativeMethodInfoPtr_InitTextures_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663359);
			MeshToSDFBaker.NativeMethodInfoPtr_Init_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663360);
			MeshToSDFBaker.NativeMethodInfoPtr_UpdateCameras_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663361);
			MeshToSDFBaker.NativeMethodInfoPtr_ComputeOrthographicWorldToClip_Private_Matrix4x4_Vector3_Quaternion_Single_Single_Single_Single_byref_Matrix4x4_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663362);
			MeshToSDFBaker.NativeMethodInfoPtr_iDivUp_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663363);
			MeshToSDFBaker.NativeMethodInfoPtr_GetThreadGroupsCount_Private_Vector2Int_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663364);
			MeshToSDFBaker.NativeMethodInfoPtr_PrefixSumCount_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663365);
			MeshToSDFBaker.NativeMethodInfoPtr_SurfaceClosing_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663366);
			MeshToSDFBaker.NativeMethodInfoPtr_GetTextureVoxelPrincipal_Private_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663367);
			MeshToSDFBaker.NativeMethodInfoPtr_GetTextureVoxelBis_Private_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663368);
			MeshToSDFBaker.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663369);
			MeshToSDFBaker.NativeMethodInfoPtr_GenerateRayMap_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663370);
			MeshToSDFBaker.NativeMethodInfoPtr_GetSignMapPrincipal_Private_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663371);
			MeshToSDFBaker.NativeMethodInfoPtr_GetSignMapBis_Private_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663372);
			MeshToSDFBaker.NativeMethodInfoPtr_SignPass_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663373);
			MeshToSDFBaker.NativeMethodInfoPtr_BakeSDF_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663374);
			MeshToSDFBaker.NativeMethodInfoPtr_InitMeshBuffers_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663375);
			MeshToSDFBaker.NativeMethodInfoPtr_FirstDraw_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663376);
			MeshToSDFBaker.NativeMethodInfoPtr_SecondDraw_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663377);
			MeshToSDFBaker.NativeMethodInfoPtr_BuildGeometry_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663378);
			MeshToSDFBaker.NativeMethodInfoPtr_InitGeometryBuffers_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663379);
			MeshToSDFBaker.NativeMethodInfoPtr_InitPrefixSumBuffers_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663380);
			MeshToSDFBaker.NativeMethodInfoPtr_ClearRenderTexturesAndBuffers_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663381);
			MeshToSDFBaker.NativeMethodInfoPtr_PerformDistanceTransformWinding_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663382);
			MeshToSDFBaker.NativeMethodInfoPtr_get_RayMap_Private_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663383);
			MeshToSDFBaker.NativeMethodInfoPtr_ReleaseBuffersAndTextures_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663384);
			MeshToSDFBaker.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663385);
			MeshToSDFBaker.NativeMethodInfoPtr_CreateGraphicsBufferIfNeeded_Private_Void_byref_GraphicsBuffer_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663386);
			MeshToSDFBaker.NativeMethodInfoPtr_ReleaseGraphicsBuffer_Private_Void_byref_GraphicsBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663387);
			MeshToSDFBaker.NativeMethodInfoPtr_CreateRenderTextureIfNeeded_Private_Void_byref_RenderTexture_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663388);
			MeshToSDFBaker.NativeMethodInfoPtr_ReleaseRenderTexture_Private_Void_byref_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, 100663389);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000300B File Offset: 0x0000120B
		public MeshToSDFBaker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00006068 File Offset: 0x00004268
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000609C File Offset: 0x0000429C
		public unsafe RenderTexture m_RayMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RayMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RayMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000060C4 File Offset: 0x000042C4
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000060F8 File Offset: 0x000042F8
		public unsafe RenderTexture m_SignMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00006120 File Offset: 0x00004320
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00006154 File Offset: 0x00004354
		public unsafe RenderTexture m_SignMapBis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignMapBis);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignMapBis), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000617C File Offset: 0x0000437C
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000061B0 File Offset: 0x000043B0
		public unsafe Il2CppReferenceArray<RenderTexture> m_RenderTextureViews
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RenderTextureViews);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RenderTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RenderTextureViews), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000061D8 File Offset: 0x000043D8
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x0000620C File Offset: 0x0000440C
		public unsafe GraphicsBuffer m_CounterBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_CounterBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_CounterBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00006234 File Offset: 0x00004434
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00006268 File Offset: 0x00004468
		public unsafe GraphicsBuffer m_AccumCounterBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AccumCounterBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AccumCounterBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00006290 File Offset: 0x00004490
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000062C4 File Offset: 0x000044C4
		public unsafe GraphicsBuffer m_TrianglesInVoxels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesInVoxels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesInVoxels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000062EC File Offset: 0x000044EC
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006320 File Offset: 0x00004520
		public unsafe GraphicsBuffer m_TrianglesUV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesUV);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TrianglesUV), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006348 File Offset: 0x00004548
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000637C File Offset: 0x0000457C
		public unsafe GraphicsBuffer m_TmpBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TmpBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_TmpBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000063A4 File Offset: 0x000045A4
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000063D8 File Offset: 0x000045D8
		public unsafe GraphicsBuffer m_AccumSumBlocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AccumSumBlocks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AccumSumBlocks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006400 File Offset: 0x00004600
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00006434 File Offset: 0x00004634
		public unsafe GraphicsBuffer m_SumBlocksBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000645C File Offset: 0x0000465C
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006490 File Offset: 0x00004690
		public unsafe GraphicsBuffer m_InSumBlocksBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_InSumBlocksBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_InSumBlocksBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000064B8 File Offset: 0x000046B8
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000064EC File Offset: 0x000046EC
		public unsafe GraphicsBuffer m_SumBlocksAdditional
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksAdditional);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SumBlocksAdditional), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006514 File Offset: 0x00004714
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00006548 File Offset: 0x00004748
		public unsafe GraphicsBuffer m_IndicesBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_IndicesBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_IndicesBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006570 File Offset: 0x00004770
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000065A4 File Offset: 0x000047A4
		public unsafe GraphicsBuffer m_VerticesBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000065CC File Offset: 0x000047CC
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006600 File Offset: 0x00004800
		public unsafe GraphicsBuffer m_VerticesOutBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesOutBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VerticesOutBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006628 File Offset: 0x00004828
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000665C File Offset: 0x0000485C
		public unsafe GraphicsBuffer m_CoordFlipBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_CoordFlipBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_CoordFlipBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006684 File Offset: 0x00004884
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000066B8 File Offset: 0x000048B8
		public unsafe GraphicsBuffer m_AabbBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AabbBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_AabbBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000066E0 File Offset: 0x000048E0
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006708 File Offset: 0x00004908
		public unsafe int m_VertexBufferOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VertexBufferOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_VertexBufferOffset)) = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000672C File Offset: 0x0000492C
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00006754 File Offset: 0x00004954
		public unsafe int m_ThreadGroupSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ThreadGroupSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ThreadGroupSize)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006778 File Offset: 0x00004978
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000067A0 File Offset: 0x000049A0
		public unsafe int m_SignPassesCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignPassesCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SignPassesCount)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000067C4 File Offset: 0x000049C4
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000067EC File Offset: 0x000049EC
		public unsafe float m_InOutThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_InOutThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_InOutThreshold)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006810 File Offset: 0x00004A10
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00006844 File Offset: 0x00004A44
		public unsafe Il2CppReferenceArray<Material> m_Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000686C File Offset: 0x00004A6C
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000068A0 File Offset: 0x00004AA0
		public unsafe Il2CppStructArray<Matrix4x4> m_WorldToClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_WorldToClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_WorldToClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000068C8 File Offset: 0x00004AC8
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000068FC File Offset: 0x00004AFC
		public unsafe Il2CppStructArray<Matrix4x4> m_ProjMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ProjMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ProjMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006924 File Offset: 0x00004B24
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00006958 File Offset: 0x00004B58
		public unsafe Il2CppStructArray<Matrix4x4> m_ViewMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ViewMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_ViewMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006980 File Offset: 0x00004B80
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000069A8 File Offset: 0x00004BA8
		public unsafe int m_nStepsJFA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_nStepsJFA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_nStepsJFA)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000069CC File Offset: 0x00004BCC
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00006A00 File Offset: 0x00004C00
		public unsafe MeshToSDFBaker.Kernels m_Kernels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Kernels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshToSDFBaker.Kernels>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Kernels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006A28 File Offset: 0x00004C28
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00006A5C File Offset: 0x00004C5C
		public unsafe Mesh m_Mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006A84 File Offset: 0x00004C84
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006AB8 File Offset: 0x00004CB8
		public unsafe RenderTexture m_textureVoxel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006AE0 File Offset: 0x00004CE0
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00006B14 File Offset: 0x00004D14
		public unsafe RenderTexture m_textureVoxelBis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxelBis);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_textureVoxelBis), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006B3C File Offset: 0x00004D3C
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00006B70 File Offset: 0x00004D70
		public unsafe RenderTexture m_DistanceTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_DistanceTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_DistanceTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00006B98 File Offset: 0x00004D98
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00006BCC File Offset: 0x00004DCC
		public unsafe GraphicsBuffer m_bufferVoxel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_bufferVoxel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_bufferVoxel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00006BF4 File Offset: 0x00004DF4
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00006C28 File Offset: 0x00004E28
		public unsafe ComputeShader m_computeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_computeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeShader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_computeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006C50 File Offset: 0x00004E50
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00006C78 File Offset: 0x00004E78
		public unsafe int m_maxResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_maxResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_maxResolution)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00006C9C File Offset: 0x00004E9C
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00006CC4 File Offset: 0x00004EC4
		public unsafe float m_MaxExtent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MaxExtent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MaxExtent)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00006CE8 File Offset: 0x00004EE8
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00006D10 File Offset: 0x00004F10
		public unsafe float m_SdfOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SdfOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SdfOffset)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006D34 File Offset: 0x00004F34
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00006D5C File Offset: 0x00004F5C
		public unsafe int nTriangles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_nTriangles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_nTriangles)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006D80 File Offset: 0x00004F80
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00006DA8 File Offset: 0x00004FA8
		public unsafe Vector3 m_SizeBox
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SizeBox);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_SizeBox)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006DCC File Offset: 0x00004FCC
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00006DF4 File Offset: 0x00004FF4
		public unsafe Vector3 m_Center
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Center);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Center)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006E18 File Offset: 0x00005018
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00006E4C File Offset: 0x0000504C
		public unsafe CommandBuffer m_Cmd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Cmd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Cmd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00006E74 File Offset: 0x00005074
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00006E9C File Offset: 0x0000509C
		public unsafe bool m_OwnsCommandBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_OwnsCommandBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_OwnsCommandBuffer)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00006EC0 File Offset: 0x000050C0
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00006EE8 File Offset: 0x000050E8
		public unsafe bool m_IsDisposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_IsDisposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_IsDisposed)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006F0C File Offset: 0x0000510C
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00006F40 File Offset: 0x00005140
		public unsafe Il2CppStructArray<int> m_Dimensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Dimensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_Dimensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006F68 File Offset: 0x00005168
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00006F9C File Offset: 0x0000519C
		public unsafe Il2CppStructArray<int> m_OffsetRayMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_OffsetRayMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_OffsetRayMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006FC4 File Offset: 0x000051C4
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00006FF8 File Offset: 0x000051F8
		public unsafe Il2CppStructArray<float> m_MinBoundsExtended
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MinBoundsExtended);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MinBoundsExtended), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00007020 File Offset: 0x00005220
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00007054 File Offset: 0x00005254
		public unsafe Il2CppStructArray<float> m_MaxBoundsExtended
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MaxBoundsExtended);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_MaxBoundsExtended), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000707C File Offset: 0x0000527C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000709A File Offset: 0x0000529A
		public unsafe static uint kMaxRecommandedGridSize
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.NativeFieldInfoPtr_kMaxRecommandedGridSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.NativeFieldInfoPtr_kMaxRecommandedGridSize, (void*)(&value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000070AC File Offset: 0x000052AC
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000070CA File Offset: 0x000052CA
		public unsafe static uint kMaxAbsoluteGridSize
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.NativeFieldInfoPtr_kMaxAbsoluteGridSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.NativeFieldInfoPtr_kMaxAbsoluteGridSize, (void*)(&value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000070DC File Offset: 0x000052DC
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000070FA File Offset: 0x000052FA
		public unsafe static int kNbActualRT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.NativeFieldInfoPtr_kNbActualRT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.NativeFieldInfoPtr_kNbActualRT, (void*)(&value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000710C File Offset: 0x0000530C
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007140 File Offset: 0x00005340
		public unsafe VFXRuntimeResources m_RuntimeResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RuntimeResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXRuntimeResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.NativeFieldInfoPtr_m_RuntimeResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_m_RayMap;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_m_SignMap;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_m_SignMapBis;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderTextureViews;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_m_CounterBuffer;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_m_AccumCounterBuffer;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_m_TrianglesInVoxels;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_m_TrianglesUV;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_m_TmpBuffer;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_m_AccumSumBlocks;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_m_SumBlocksBuffer;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_m_InSumBlocksBuffer;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_m_SumBlocksAdditional;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_m_IndicesBuffer;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticesBuffer;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticesOutBuffer;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_m_CoordFlipBuffer;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_m_AabbBuffer;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_m_VertexBufferOffset;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_m_ThreadGroupSize;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_m_SignPassesCount;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_InOutThreshold;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_m_Material;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldToClip;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_m_ProjMat;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewMat;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_m_nStepsJFA;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_m_Kernels;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_m_Mesh;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_m_textureVoxel;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_m_textureVoxelBis;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeFieldInfoPtr_m_DistanceTexture;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeFieldInfoPtr_m_bufferVoxel;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_m_computeShader;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_m_maxResolution;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxExtent;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_m_SdfOffset;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeFieldInfoPtr_nTriangles;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeFieldInfoPtr_m_SizeBox;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_m_Center;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_m_Cmd;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_m_OwnsCommandBuffer;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr_m_IsDisposed;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_m_Dimensions;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_m_OffsetRayMap;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_m_MinBoundsExtended;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxBoundsExtended;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_kMaxRecommandedGridSize;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_kMaxAbsoluteGridSize;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_kNbActualRT;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimeResources;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_get_SdfTexture_Public_get_RenderTexture_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_InitMeshFromList_Private_Void_List_1_Mesh_List_1_Matrix4x4_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_InitCommandBuffer_Private_Void_1;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalVoxelCount_Private_Int32_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_InitSizeBox_Private_Void_1;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_GetGridSize_Public_Vector3Int_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_GetActualBoxSize_Public_Vector3_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_CommandBuffer_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_CommandBuffer_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_Mesh_Int32_Single_Single_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_Reinit_Public_Void_Vector3_Vector3_Int32_List_1_Mesh_List_1_Matrix4x4_Int32_Single_Single_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_InitTextures_Private_Void_1;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_1;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameras_Private_Void_1;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_ComputeOrthographicWorldToClip_Private_Matrix4x4_Vector3_Quaternion_Single_Single_Single_Single_byref_Matrix4x4_byref_Matrix4x4_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_iDivUp_Private_Int32_Int32_Int32_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_GetThreadGroupsCount_Private_Vector2Int_Int32_Int32_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_PrefixSumCount_Private_Void_1;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_SurfaceClosing_Private_Void_1;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureVoxelPrincipal_Private_RenderTexture_Int32_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureVoxelBis_Private_RenderTexture_Int32_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_GenerateRayMap_Private_Void_1;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_GetSignMapPrincipal_Private_RenderTexture_Int32_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_GetSignMapBis_Private_RenderTexture_Int32_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_SignPass_Private_Void_1;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_BakeSDF_Public_Void_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_InitMeshBuffers_Private_Void_1;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_FirstDraw_Private_Void_1;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_SecondDraw_Private_Void_1;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_BuildGeometry_Private_Void_1;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_InitGeometryBuffers_Private_Void_Int32_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_InitPrefixSumBuffers_Private_Void_1;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_ClearRenderTexturesAndBuffers_Private_Void_1;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_PerformDistanceTransformWinding_Private_Void_1;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_get_RayMap_Private_get_RenderTexture_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseBuffersAndTextures_Private_Void_1;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_CreateGraphicsBufferIfNeeded_Private_Void_byref_GraphicsBuffer_Int32_Int32_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseGraphicsBuffer_Private_Void_byref_GraphicsBuffer_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderTextureIfNeeded_Private_Void_byref_RenderTexture_RenderTextureDescriptor_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseRenderTexture_Private_Void_byref_RenderTexture_0;

		// Token: 0x02000013 RID: 19
		[StructLayout(2)]
		public struct Triangle
		{
			// Token: 0x0600012D RID: 301 RVA: 0x00007168 File Offset: 0x00005368
			// Note: this type is marked as 'beforefieldinit'.
			static Triangle()
			{
				Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "Triangle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr);
				MeshToSDFBaker.Triangle.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr, "a");
				MeshToSDFBaker.Triangle.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr, "b");
				MeshToSDFBaker.Triangle.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr, "c");
			}

			// Token: 0x0600012E RID: 302 RVA: 0x000071CF File Offset: 0x000053CF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MeshToSDFBaker.Triangle>.NativeClassPtr, ref this));
			}

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr_a;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr_b;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr_c;

			// Token: 0x040000C3 RID: 195
			[FieldOffset(0)]
			public Vector3 a;

			// Token: 0x040000C4 RID: 196
			[FieldOffset(12)]
			public Vector3 b;

			// Token: 0x040000C5 RID: 197
			[FieldOffset(24)]
			public Vector3 c;
		}

		// Token: 0x02000014 RID: 20
		public static class ShaderProperties : Object
		{
			// Token: 0x0600012F RID: 303 RVA: 0x000071E4 File Offset: 0x000053E4
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderProperties()
			{
				Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "ShaderProperties");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr);
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indicesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "indicesBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "verticesBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexPositionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "vertexPositionOffset");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "vertexStride");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indexStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "indexStride");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_coordFlipBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "coordFlipBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesOutBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "verticesOutBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_aabbBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "aabbBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_worldToClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "worldToClip");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_currentAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "currentAxis");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "voxelsBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rw_trianglesUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "rw_trianglesUV");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_trianglesUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "trianglesUV");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "voxelsTexture");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTmpTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "voxelsTmpTexture");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rayMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "rayMap");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_nTriangles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "nTriangles");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_minBoundsExtended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "minBoundsExtended");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxBoundsExtended = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "maxBoundsExtended");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxExtent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "maxExtent");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_upperBoundCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "upperBoundCount");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_counter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "counter");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "dimX");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "dimY");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "dimZ");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "size");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "inputBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "inputCounter");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_auxBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "auxBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_resultBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "resultBuffer");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numElem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "numElem");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_exclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "exclusive");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dispatchWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "dispatchWidth");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_src = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "src");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "dest");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "signMap");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "threshold");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMapTmp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "signMapTmp");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_normalizeFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "normalizeFactor");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numNeighbours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "numNeighbours");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_passId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "passId");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_needNormalize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "needNormalize");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "offset");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offsetRayMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "offsetRayMap");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_triangleIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "triangleIDs");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_accumCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "accumCounter");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_distanceTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "distanceTexture");
				MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_sdfOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.ShaderProperties>.NativeClassPtr, "sdfOffset");
			}

			// Token: 0x06000130 RID: 304 RVA: 0x0000300B File Offset: 0x0000120B
			public ShaderProperties(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000131 RID: 305 RVA: 0x000075D0 File Offset: 0x000057D0
			// (set) Token: 0x06000132 RID: 306 RVA: 0x000075EE File Offset: 0x000057EE
			public unsafe static int indicesBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indicesBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indicesBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000133 RID: 307 RVA: 0x00007600 File Offset: 0x00005800
			// (set) Token: 0x06000134 RID: 308 RVA: 0x0000761E File Offset: 0x0000581E
			public unsafe static int verticesBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000135 RID: 309 RVA: 0x00007630 File Offset: 0x00005830
			// (set) Token: 0x06000136 RID: 310 RVA: 0x0000764E File Offset: 0x0000584E
			public unsafe static int vertexPositionOffset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexPositionOffset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexPositionOffset, (void*)(&value));
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000137 RID: 311 RVA: 0x00007660 File Offset: 0x00005860
			// (set) Token: 0x06000138 RID: 312 RVA: 0x0000767E File Offset: 0x0000587E
			public unsafe static int vertexStride
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexStride, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_vertexStride, (void*)(&value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x06000139 RID: 313 RVA: 0x00007690 File Offset: 0x00005890
			// (set) Token: 0x0600013A RID: 314 RVA: 0x000076AE File Offset: 0x000058AE
			public unsafe static int indexStride
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indexStride, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_indexStride, (void*)(&value));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600013B RID: 315 RVA: 0x000076C0 File Offset: 0x000058C0
			// (set) Token: 0x0600013C RID: 316 RVA: 0x000076DE File Offset: 0x000058DE
			public unsafe static int coordFlipBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_coordFlipBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_coordFlipBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x0600013D RID: 317 RVA: 0x000076F0 File Offset: 0x000058F0
			// (set) Token: 0x0600013E RID: 318 RVA: 0x0000770E File Offset: 0x0000590E
			public unsafe static int verticesOutBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesOutBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_verticesOutBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x0600013F RID: 319 RVA: 0x00007720 File Offset: 0x00005920
			// (set) Token: 0x06000140 RID: 320 RVA: 0x0000773E File Offset: 0x0000593E
			public unsafe static int aabbBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_aabbBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_aabbBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000141 RID: 321 RVA: 0x00007750 File Offset: 0x00005950
			// (set) Token: 0x06000142 RID: 322 RVA: 0x0000776E File Offset: 0x0000596E
			public unsafe static int worldToClip
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_worldToClip, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_worldToClip, (void*)(&value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000143 RID: 323 RVA: 0x00007780 File Offset: 0x00005980
			// (set) Token: 0x06000144 RID: 324 RVA: 0x0000779E File Offset: 0x0000599E
			public unsafe static int currentAxis
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_currentAxis, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_currentAxis, (void*)(&value));
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000145 RID: 325 RVA: 0x000077B0 File Offset: 0x000059B0
			// (set) Token: 0x06000146 RID: 326 RVA: 0x000077CE File Offset: 0x000059CE
			public unsafe static int voxelsBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000147 RID: 327 RVA: 0x000077E0 File Offset: 0x000059E0
			// (set) Token: 0x06000148 RID: 328 RVA: 0x000077FE File Offset: 0x000059FE
			public unsafe static int rw_trianglesUV
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rw_trianglesUV, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rw_trianglesUV, (void*)(&value));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00007810 File Offset: 0x00005A10
			// (set) Token: 0x0600014A RID: 330 RVA: 0x0000782E File Offset: 0x00005A2E
			public unsafe static int trianglesUV
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_trianglesUV, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_trianglesUV, (void*)(&value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x0600014B RID: 331 RVA: 0x00007840 File Offset: 0x00005A40
			// (set) Token: 0x0600014C RID: 332 RVA: 0x0000785E File Offset: 0x00005A5E
			public unsafe static int voxelsTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTexture, (void*)(&value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600014D RID: 333 RVA: 0x00007870 File Offset: 0x00005A70
			// (set) Token: 0x0600014E RID: 334 RVA: 0x0000788E File Offset: 0x00005A8E
			public unsafe static int voxelsTmpTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTmpTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_voxelsTmpTexture, (void*)(&value));
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600014F RID: 335 RVA: 0x000078A0 File Offset: 0x00005AA0
			// (set) Token: 0x06000150 RID: 336 RVA: 0x000078BE File Offset: 0x00005ABE
			public unsafe static int rayMap
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rayMap, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_rayMap, (void*)(&value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000151 RID: 337 RVA: 0x000078D0 File Offset: 0x00005AD0
			// (set) Token: 0x06000152 RID: 338 RVA: 0x000078EE File Offset: 0x00005AEE
			public unsafe static int nTriangles
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_nTriangles, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_nTriangles, (void*)(&value));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000153 RID: 339 RVA: 0x00007900 File Offset: 0x00005B00
			// (set) Token: 0x06000154 RID: 340 RVA: 0x0000791E File Offset: 0x00005B1E
			public unsafe static int minBoundsExtended
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_minBoundsExtended, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_minBoundsExtended, (void*)(&value));
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00007930 File Offset: 0x00005B30
			// (set) Token: 0x06000156 RID: 342 RVA: 0x0000794E File Offset: 0x00005B4E
			public unsafe static int maxBoundsExtended
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxBoundsExtended, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxBoundsExtended, (void*)(&value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00007960 File Offset: 0x00005B60
			// (set) Token: 0x06000158 RID: 344 RVA: 0x0000797E File Offset: 0x00005B7E
			public unsafe static int maxExtent
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxExtent, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_maxExtent, (void*)(&value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00007990 File Offset: 0x00005B90
			// (set) Token: 0x0600015A RID: 346 RVA: 0x000079AE File Offset: 0x00005BAE
			public unsafe static int upperBoundCount
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_upperBoundCount, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_upperBoundCount, (void*)(&value));
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600015B RID: 347 RVA: 0x000079C0 File Offset: 0x00005BC0
			// (set) Token: 0x0600015C RID: 348 RVA: 0x000079DE File Offset: 0x00005BDE
			public unsafe static int counter
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_counter, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_counter, (void*)(&value));
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x0600015D RID: 349 RVA: 0x000079F0 File Offset: 0x00005BF0
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00007A0E File Offset: 0x00005C0E
			public unsafe static int dimX
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimX, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimX, (void*)(&value));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x0600015F RID: 351 RVA: 0x00007A20 File Offset: 0x00005C20
			// (set) Token: 0x06000160 RID: 352 RVA: 0x00007A3E File Offset: 0x00005C3E
			public unsafe static int dimY
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimY, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimY, (void*)(&value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000161 RID: 353 RVA: 0x00007A50 File Offset: 0x00005C50
			// (set) Token: 0x06000162 RID: 354 RVA: 0x00007A6E File Offset: 0x00005C6E
			public unsafe static int dimZ
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimZ, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dimZ, (void*)(&value));
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000163 RID: 355 RVA: 0x00007A80 File Offset: 0x00005C80
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00007A9E File Offset: 0x00005C9E
			public unsafe static int size
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_size, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_size, (void*)(&value));
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000165 RID: 357 RVA: 0x00007AB0 File Offset: 0x00005CB0
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00007ACE File Offset: 0x00005CCE
			public unsafe static int inputBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000167 RID: 359 RVA: 0x00007AE0 File Offset: 0x00005CE0
			// (set) Token: 0x06000168 RID: 360 RVA: 0x00007AFE File Offset: 0x00005CFE
			public unsafe static int inputCounter
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputCounter, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_inputCounter, (void*)(&value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000169 RID: 361 RVA: 0x00007B10 File Offset: 0x00005D10
			// (set) Token: 0x0600016A RID: 362 RVA: 0x00007B2E File Offset: 0x00005D2E
			public unsafe static int auxBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_auxBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_auxBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x0600016B RID: 363 RVA: 0x00007B40 File Offset: 0x00005D40
			// (set) Token: 0x0600016C RID: 364 RVA: 0x00007B5E File Offset: 0x00005D5E
			public unsafe static int resultBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_resultBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_resultBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x0600016D RID: 365 RVA: 0x00007B70 File Offset: 0x00005D70
			// (set) Token: 0x0600016E RID: 366 RVA: 0x00007B8E File Offset: 0x00005D8E
			public unsafe static int numElem
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numElem, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numElem, (void*)(&value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x0600016F RID: 367 RVA: 0x00007BA0 File Offset: 0x00005DA0
			// (set) Token: 0x06000170 RID: 368 RVA: 0x00007BBE File Offset: 0x00005DBE
			public unsafe static int exclusive
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_exclusive, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_exclusive, (void*)(&value));
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000171 RID: 369 RVA: 0x00007BD0 File Offset: 0x00005DD0
			// (set) Token: 0x06000172 RID: 370 RVA: 0x00007BEE File Offset: 0x00005DEE
			public unsafe static int dispatchWidth
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dispatchWidth, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dispatchWidth, (void*)(&value));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x06000173 RID: 371 RVA: 0x00007C00 File Offset: 0x00005E00
			// (set) Token: 0x06000174 RID: 372 RVA: 0x00007C1E File Offset: 0x00005E1E
			public unsafe static int src
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_src, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_src, (void*)(&value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x06000175 RID: 373 RVA: 0x00007C30 File Offset: 0x00005E30
			// (set) Token: 0x06000176 RID: 374 RVA: 0x00007C4E File Offset: 0x00005E4E
			public unsafe static int dest
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dest, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_dest, (void*)(&value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x06000177 RID: 375 RVA: 0x00007C60 File Offset: 0x00005E60
			// (set) Token: 0x06000178 RID: 376 RVA: 0x00007C7E File Offset: 0x00005E7E
			public unsafe static int signMap
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMap, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMap, (void*)(&value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000179 RID: 377 RVA: 0x00007C90 File Offset: 0x00005E90
			// (set) Token: 0x0600017A RID: 378 RVA: 0x00007CAE File Offset: 0x00005EAE
			public unsafe static int threshold
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_threshold, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_threshold, (void*)(&value));
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x0600017B RID: 379 RVA: 0x00007CC0 File Offset: 0x00005EC0
			// (set) Token: 0x0600017C RID: 380 RVA: 0x00007CDE File Offset: 0x00005EDE
			public unsafe static int signMapTmp
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMapTmp, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_signMapTmp, (void*)(&value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x0600017D RID: 381 RVA: 0x00007CF0 File Offset: 0x00005EF0
			// (set) Token: 0x0600017E RID: 382 RVA: 0x00007D0E File Offset: 0x00005F0E
			public unsafe static int normalizeFactor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_normalizeFactor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_normalizeFactor, (void*)(&value));
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x0600017F RID: 383 RVA: 0x00007D20 File Offset: 0x00005F20
			// (set) Token: 0x06000180 RID: 384 RVA: 0x00007D3E File Offset: 0x00005F3E
			public unsafe static int numNeighbours
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numNeighbours, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_numNeighbours, (void*)(&value));
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000181 RID: 385 RVA: 0x00007D50 File Offset: 0x00005F50
			// (set) Token: 0x06000182 RID: 386 RVA: 0x00007D6E File Offset: 0x00005F6E
			public unsafe static int passId
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_passId, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_passId, (void*)(&value));
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06000183 RID: 387 RVA: 0x00007D80 File Offset: 0x00005F80
			// (set) Token: 0x06000184 RID: 388 RVA: 0x00007D9E File Offset: 0x00005F9E
			public unsafe static int needNormalize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_needNormalize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_needNormalize, (void*)(&value));
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x06000185 RID: 389 RVA: 0x00007DB0 File Offset: 0x00005FB0
			// (set) Token: 0x06000186 RID: 390 RVA: 0x00007DCE File Offset: 0x00005FCE
			public unsafe static int offset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offset, (void*)(&value));
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x06000187 RID: 391 RVA: 0x00007DE0 File Offset: 0x00005FE0
			// (set) Token: 0x06000188 RID: 392 RVA: 0x00007DFE File Offset: 0x00005FFE
			public unsafe static int offsetRayMap
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offsetRayMap, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_offsetRayMap, (void*)(&value));
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00007E10 File Offset: 0x00006010
			// (set) Token: 0x0600018A RID: 394 RVA: 0x00007E2E File Offset: 0x0000602E
			public unsafe static int triangleIDs
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_triangleIDs, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_triangleIDs, (void*)(&value));
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x0600018B RID: 395 RVA: 0x00007E40 File Offset: 0x00006040
			// (set) Token: 0x0600018C RID: 396 RVA: 0x00007E5E File Offset: 0x0000605E
			public unsafe static int accumCounter
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_accumCounter, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_accumCounter, (void*)(&value));
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x0600018D RID: 397 RVA: 0x00007E70 File Offset: 0x00006070
			// (set) Token: 0x0600018E RID: 398 RVA: 0x00007E8E File Offset: 0x0000608E
			public unsafe static int distanceTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_distanceTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_distanceTexture, (void*)(&value));
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x0600018F RID: 399 RVA: 0x00007EA0 File Offset: 0x000060A0
			// (set) Token: 0x06000190 RID: 400 RVA: 0x00007EBE File Offset: 0x000060BE
			public unsafe static int sdfOffset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_sdfOffset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MeshToSDFBaker.ShaderProperties.NativeFieldInfoPtr_sdfOffset, (void*)(&value));
				}
			}

			// Token: 0x040000C6 RID: 198
			private static readonly IntPtr NativeFieldInfoPtr_indicesBuffer;

			// Token: 0x040000C7 RID: 199
			private static readonly IntPtr NativeFieldInfoPtr_verticesBuffer;

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr_vertexPositionOffset;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeFieldInfoPtr_vertexStride;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeFieldInfoPtr_indexStride;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeFieldInfoPtr_coordFlipBuffer;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeFieldInfoPtr_verticesOutBuffer;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeFieldInfoPtr_aabbBuffer;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeFieldInfoPtr_worldToClip;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeFieldInfoPtr_currentAxis;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeFieldInfoPtr_voxelsBuffer;

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeFieldInfoPtr_rw_trianglesUV;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeFieldInfoPtr_trianglesUV;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeFieldInfoPtr_voxelsTexture;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeFieldInfoPtr_voxelsTmpTexture;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeFieldInfoPtr_rayMap;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeFieldInfoPtr_nTriangles;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeFieldInfoPtr_minBoundsExtended;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeFieldInfoPtr_maxBoundsExtended;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeFieldInfoPtr_maxExtent;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeFieldInfoPtr_upperBoundCount;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeFieldInfoPtr_counter;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeFieldInfoPtr_dimX;

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeFieldInfoPtr_dimY;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeFieldInfoPtr_dimZ;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeFieldInfoPtr_inputBuffer;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeFieldInfoPtr_inputCounter;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeFieldInfoPtr_auxBuffer;

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr_resultBuffer;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeFieldInfoPtr_numElem;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeFieldInfoPtr_exclusive;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeFieldInfoPtr_dispatchWidth;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeFieldInfoPtr_src;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeFieldInfoPtr_dest;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr_signMap;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_threshold;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr_signMapTmp;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr_normalizeFactor;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeFieldInfoPtr_numNeighbours;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeFieldInfoPtr_passId;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeFieldInfoPtr_needNormalize;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeFieldInfoPtr_offsetRayMap;

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeFieldInfoPtr_triangleIDs;

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr_accumCounter;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeFieldInfoPtr_distanceTexture;

			// Token: 0x040000F5 RID: 245
			private static readonly IntPtr NativeFieldInfoPtr_sdfOffset;
		}

		// Token: 0x02000015 RID: 21
		public class Kernels : Object
		{
			// Token: 0x06000191 RID: 401 RVA: 0x00007ED0 File Offset: 0x000060D0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1137015, RefRangeEnd = 1137016, XrefRangeStart = 1136951, XrefRangeEnd = 1137015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Kernels(ComputeShader computeShader)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeShader);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshToSDFBaker.Kernels.NativeMethodInfoPtr__ctor_Internal_Void_ComputeShader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000192 RID: 402 RVA: 0x00007F34 File Offset: 0x00006134
			// Note: this type is marked as 'beforefieldinit'.
			static Kernels()
			{
				Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshToSDFBaker>.NativeClassPtr, "Kernels");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr);
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_inBucketSum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "inBucketSum");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_blockSums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "blockSums");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_finalSum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "finalSum");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toTextureNormalized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "toTextureNormalized");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "copyTextures");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_jfa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "jfa");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_distanceTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "distanceTransform");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "copyBuffers");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateRayMapLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "generateRayMapLocal");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "rayMapScanX");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "rayMapScanY");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "rayMapScanZ");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPass6Rays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "signPass6Rays");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPassNeighbors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "signPassNeighbors");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toBlockSumBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "toBlockSumBuffer");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_clearTexturesAndBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "clearTexturesAndBuffers");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyToBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "copyToBuffer");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateTrianglesUV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "generateTrianglesUV");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_conservativeRasterization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "conservativeRasterization");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_chooseDirectionTriangleOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "chooseDirectionTriangleOnly");
				MeshToSDFBaker.Kernels.NativeFieldInfoPtr_surfaceClosing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, "surfaceClosing");
				MeshToSDFBaker.Kernels.NativeMethodInfoPtr__ctor_Internal_Void_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshToSDFBaker.Kernels>.NativeClassPtr, 100663392);
			}

			// Token: 0x06000193 RID: 403 RVA: 0x0000300B File Offset: 0x0000120B
			public Kernels(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000194 RID: 404 RVA: 0x00008118 File Offset: 0x00006318
			// (set) Token: 0x06000195 RID: 405 RVA: 0x00008140 File Offset: 0x00006340
			public unsafe int inBucketSum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_inBucketSum);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_inBucketSum)) = value;
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000196 RID: 406 RVA: 0x00008164 File Offset: 0x00006364
			// (set) Token: 0x06000197 RID: 407 RVA: 0x0000818C File Offset: 0x0000638C
			public unsafe int blockSums
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_blockSums);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_blockSums)) = value;
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000198 RID: 408 RVA: 0x000081B0 File Offset: 0x000063B0
			// (set) Token: 0x06000199 RID: 409 RVA: 0x000081D8 File Offset: 0x000063D8
			public unsafe int finalSum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_finalSum);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_finalSum)) = value;
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x0600019A RID: 410 RVA: 0x000081FC File Offset: 0x000063FC
			// (set) Token: 0x0600019B RID: 411 RVA: 0x00008224 File Offset: 0x00006424
			public unsafe int toTextureNormalized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toTextureNormalized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toTextureNormalized)) = value;
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x0600019C RID: 412 RVA: 0x00008248 File Offset: 0x00006448
			// (set) Token: 0x0600019D RID: 413 RVA: 0x00008270 File Offset: 0x00006470
			public unsafe int copyTextures
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyTextures);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyTextures)) = value;
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600019E RID: 414 RVA: 0x00008294 File Offset: 0x00006494
			// (set) Token: 0x0600019F RID: 415 RVA: 0x000082BC File Offset: 0x000064BC
			public unsafe int jfa
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_jfa);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_jfa)) = value;
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060001A0 RID: 416 RVA: 0x000082E0 File Offset: 0x000064E0
			// (set) Token: 0x060001A1 RID: 417 RVA: 0x00008308 File Offset: 0x00006508
			public unsafe int distanceTransform
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_distanceTransform);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_distanceTransform)) = value;
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000832C File Offset: 0x0000652C
			// (set) Token: 0x060001A3 RID: 419 RVA: 0x00008354 File Offset: 0x00006554
			public unsafe int copyBuffers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyBuffers);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyBuffers)) = value;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060001A4 RID: 420 RVA: 0x00008378 File Offset: 0x00006578
			// (set) Token: 0x060001A5 RID: 421 RVA: 0x000083A0 File Offset: 0x000065A0
			public unsafe int generateRayMapLocal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateRayMapLocal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateRayMapLocal)) = value;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060001A6 RID: 422 RVA: 0x000083C4 File Offset: 0x000065C4
			// (set) Token: 0x060001A7 RID: 423 RVA: 0x000083EC File Offset: 0x000065EC
			public unsafe int rayMapScanX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanX);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanX)) = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060001A8 RID: 424 RVA: 0x00008410 File Offset: 0x00006610
			// (set) Token: 0x060001A9 RID: 425 RVA: 0x00008438 File Offset: 0x00006638
			public unsafe int rayMapScanY
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanY);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanY)) = value;
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060001AA RID: 426 RVA: 0x0000845C File Offset: 0x0000665C
			// (set) Token: 0x060001AB RID: 427 RVA: 0x00008484 File Offset: 0x00006684
			public unsafe int rayMapScanZ
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanZ);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_rayMapScanZ)) = value;
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060001AC RID: 428 RVA: 0x000084A8 File Offset: 0x000066A8
			// (set) Token: 0x060001AD RID: 429 RVA: 0x000084D0 File Offset: 0x000066D0
			public unsafe int signPass6Rays
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPass6Rays);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPass6Rays)) = value;
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060001AE RID: 430 RVA: 0x000084F4 File Offset: 0x000066F4
			// (set) Token: 0x060001AF RID: 431 RVA: 0x0000851C File Offset: 0x0000671C
			public unsafe int signPassNeighbors
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPassNeighbors);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_signPassNeighbors)) = value;
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x00008540 File Offset: 0x00006740
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x00008568 File Offset: 0x00006768
			public unsafe int toBlockSumBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toBlockSumBuffer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_toBlockSumBuffer)) = value;
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000858C File Offset: 0x0000678C
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x000085B4 File Offset: 0x000067B4
			public unsafe int clearTexturesAndBuffers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_clearTexturesAndBuffers);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_clearTexturesAndBuffers)) = value;
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x000085D8 File Offset: 0x000067D8
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00008600 File Offset: 0x00006800
			public unsafe int copyToBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyToBuffer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_copyToBuffer)) = value;
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00008624 File Offset: 0x00006824
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x0000864C File Offset: 0x0000684C
			public unsafe int generateTrianglesUV
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateTrianglesUV);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_generateTrianglesUV)) = value;
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00008670 File Offset: 0x00006870
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00008698 File Offset: 0x00006898
			public unsafe int conservativeRasterization
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_conservativeRasterization);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_conservativeRasterization)) = value;
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060001BA RID: 442 RVA: 0x000086BC File Offset: 0x000068BC
			// (set) Token: 0x060001BB RID: 443 RVA: 0x000086E4 File Offset: 0x000068E4
			public unsafe int chooseDirectionTriangleOnly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_chooseDirectionTriangleOnly);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_chooseDirectionTriangleOnly)) = value;
				}
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060001BC RID: 444 RVA: 0x00008708 File Offset: 0x00006908
			// (set) Token: 0x060001BD RID: 445 RVA: 0x00008730 File Offset: 0x00006930
			public unsafe int surfaceClosing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_surfaceClosing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshToSDFBaker.Kernels.NativeFieldInfoPtr_surfaceClosing)) = value;
				}
			}

			// Token: 0x040000F6 RID: 246
			private static readonly IntPtr NativeFieldInfoPtr_inBucketSum;

			// Token: 0x040000F7 RID: 247
			private static readonly IntPtr NativeFieldInfoPtr_blockSums;

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeFieldInfoPtr_finalSum;

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeFieldInfoPtr_toTextureNormalized;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeFieldInfoPtr_copyTextures;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeFieldInfoPtr_jfa;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeFieldInfoPtr_distanceTransform;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeFieldInfoPtr_copyBuffers;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeFieldInfoPtr_generateRayMapLocal;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeFieldInfoPtr_rayMapScanX;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr_rayMapScanY;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr_rayMapScanZ;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeFieldInfoPtr_signPass6Rays;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeFieldInfoPtr_signPassNeighbors;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeFieldInfoPtr_toBlockSumBuffer;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeFieldInfoPtr_clearTexturesAndBuffers;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeFieldInfoPtr_copyToBuffer;

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_generateTrianglesUV;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr_conservativeRasterization;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr_chooseDirectionTriangleOnly;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeFieldInfoPtr_surfaceClosing;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ComputeShader_0;
		}
	}
}
