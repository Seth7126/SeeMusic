using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x020001E2 RID: 482
	public class Graphics : Object
	{
		// Token: 0x06000983 RID: 2435 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762249, XrefRangeEnd = 762251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_GetMaxDrawMeshInstanceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_GetMaxDrawMeshInstanceCount_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0001E13C File Offset: 0x0001C33C
		// (set) Token: 0x06000A1D RID: 2589 RVA: 0x00021917 File Offset: 0x0001FB17
		public unsafe static UnityEngine.Rendering.GraphicsTier activeTier
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762253, RefRangeEnd = 762255, XrefRangeStart = 762251, XrefRangeEnd = 762253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_get_activeTier_Public_Static_get_GraphicsTier_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Graphics.set_activeTierDelegateField(value);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001E180 File Offset: 0x0001C380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762255, XrefRangeEnd = 762257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetPreserveFramebufferAlpha()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_GetPreserveFramebufferAlpha_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0001E1C4 File Offset: 0x0001C3C4
		public unsafe static bool preserveFramebufferAlpha
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762262, RefRangeEnd = 762264, XrefRangeStart = 762257, XrefRangeEnd = 762262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_get_preserveFramebufferAlpha_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0001E208 File Offset: 0x0001C408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762264, XrefRangeEnd = 762266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.OpenGLESVersion GetMinOpenGLESVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_GetMinOpenGLESVersion_Internal_Static_OpenGLESVersion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0001E24C File Offset: 0x0001C44C
		public unsafe static UnityEngine.Rendering.OpenGLESVersion minOpenGLESVersion
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762271, RefRangeEnd = 762273, XrefRangeStart = 762266, XrefRangeEnd = 762271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_get_minOpenGLESVersion_Public_Static_get_OpenGLESVersion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x0001E290 File Offset: 0x0001C490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762273, XrefRangeEnd = 762275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SetNullRT()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_SetNullRT_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0001E2C4 File Offset: 0x0001C4C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762275, XrefRangeEnd = 762280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SetRTSimple(RenderBuffer color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_SetRTSimple_Private_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0001E358 File Offset: 0x0001C558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762280, XrefRangeEnd = 762282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTexture_Slice(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcElement;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcMip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstElement;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstMip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_CopyTexture_Slice_Private_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0001E408 File Offset: 0x0001C608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762282, XrefRangeEnd = 762284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTexture_Region(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcElement;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcMip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcX;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcY;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcHeight;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstElement;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstMip;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstX;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstY;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_CopyTexture_Region_Private_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0001E52C File Offset: 0x0001C72C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762284, XrefRangeEnd = 762289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subsetIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawMeshNow2_Private_Static_Void_Mesh_Int32_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0001E59C File Offset: 0x0001C79C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762291, RefRangeEnd = 762292, XrefRangeStart = 762289, XrefRangeEnd = 762291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawTexture(ref Internal_DrawTextureArguments args)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawTexture_Internal_Static_Void_byref_Internal_DrawTextureArguments_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0001E5E8 File Offset: 0x0001C7E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762292, XrefRangeEnd = 762297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawMesh(Mesh mesh, int submeshIndex, Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(probeAnchor);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProbeUsage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawMesh_Private_Static_Void_Mesh_Int32_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0001E720 File Offset: 0x0001C920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762297, XrefRangeEnd = 762299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matrices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProbeUsage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0001E858 File Offset: 0x0001CA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762299, XrefRangeEnd = 762301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_BlitMaterial5(Texture source, RenderTexture dest, Material mat, int pass, bool setRT)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setRT;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_BlitMaterial5_Private_Static_Void_Texture_RenderTexture_Material_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0001E8F8 File Offset: 0x0001CAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762301, XrefRangeEnd = 762303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit2(Texture source, RenderTexture dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit2_Private_Static_Void_Texture_RenderTexture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0001E95C File Offset: 0x0001CB5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762303, XrefRangeEnd = 762308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit4(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit4_Private_Static_Void_Texture_RenderTexture_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0001E9E4 File Offset: 0x0001CBE4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762310, RefRangeEnd = 762315, XrefRangeStart = 762308, XrefRangeEnd = 762310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecuteCommandBuffer(UnityEngine.Rendering.CommandBuffer buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Static_Void_CommandBuffer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0001EA30 File Offset: 0x0001CC30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762315, XrefRangeEnd = 762323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTargetImpl(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref colorBuffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthBuffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762323, XrefRangeEnd = 762332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTargetImpl(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0001EB48 File Offset: 0x0001CD48
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 762344, RefRangeEnd = 762347, XrefRangeStart = 762332, XrefRangeEnd = 762344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0001EBCC File Offset: 0x0001CDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762352, RefRangeEnd = 762353, XrefRangeStart = 762347, XrefRangeEnd = 762352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTexture(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcElement;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcMip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstElement;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstMip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0001EC7C File Offset: 0x0001CE7C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 762358, RefRangeEnd = 762365, XrefRangeStart = 762353, XrefRangeEnd = 762358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyTexture(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcElement;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcMip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcX;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcY;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcHeight;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstElement;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstMip;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstX;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstY;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001EDA0 File Offset: 0x0001CFA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 762372, RefRangeEnd = 762375, XrefRangeStart = 762365, XrefRangeEnd = 762372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTextureImpl(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Color color, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTextureImpl_Private_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0001EE9C File Offset: 0x0001D09C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762375, XrefRangeEnd = 762379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Color color, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0001EF98 File Offset: 0x0001D198
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 762383, RefRangeEnd = 762387, XrefRangeStart = 762379, XrefRangeEnd = 762383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0001F080 File Offset: 0x0001D280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762387, XrefRangeEnd = 762391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Int32_Int32_Int32_Int32_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0001F154 File Offset: 0x0001D354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762391, XrefRangeEnd = 762398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762398, XrefRangeEnd = 762410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref materialIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0001F24C File Offset: 0x0001D44C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762425, RefRangeEnd = 762426, XrefRangeStart = 762410, XrefRangeEnd = 762425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0001F2AC File Offset: 0x0001D4AC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 762433, RefRangeEnd = 762454, XrefRangeStart = 762426, XrefRangeEnd = 762433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows, bool useLightProbes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useLightProbes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Vector3_Quaternion_Material_Int32_Camera_Int32_MaterialPropertyBlock_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762466, RefRangeEnd = 762467, XrefRangeStart = 762454, XrefRangeEnd = 762466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(probeAnchor);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProbeUsage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0001F500 File Offset: 0x0001D700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 762490, RefRangeEnd = 762492, XrefRangeStart = 762467, XrefRangeEnd = 762490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matrices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProbeUsage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0001F638 File Offset: 0x0001D838
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 762497, RefRangeEnd = 762523, XrefRangeStart = 762492, XrefRangeEnd = 762497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, RenderTexture dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0001F69C File Offset: 0x0001D89C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762531, RefRangeEnd = 762532, XrefRangeStart = 762523, XrefRangeEnd = 762531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0001F724 File Offset: 0x0001D924
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 762537, RefRangeEnd = 762542, XrefRangeStart = 762532, XrefRangeEnd = 762537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, RenderTexture dest, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0001F7B4 File Offset: 0x0001D9B4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 762550, RefRangeEnd = 762560, XrefRangeStart = 762542, XrefRangeEnd = 762550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, RenderTexture dest, Material mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0001F830 File Offset: 0x0001DA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762560, XrefRangeEnd = 762565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, Material mat, int pass)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 762573, RefRangeEnd = 762579, XrefRangeStart = 762565, XrefRangeEnd = 762573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit(Texture source, Material mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0001F90C File Offset: 0x0001DB0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762591, RefRangeEnd = 762592, XrefRangeStart = 762579, XrefRangeEnd = 762591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0001F9D8 File Offset: 0x0001DBD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762596, RefRangeEnd = 762597, XrefRangeStart = 762592, XrefRangeEnd = 762596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matrices);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0001FAE4 File Offset: 0x0001DCE4
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 762604, RefRangeEnd = 762639, XrefRangeStart = 762597, XrefRangeEnd = 762604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Color color, Material mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0001FBCC File Offset: 0x0001DDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762643, RefRangeEnd = 762644, XrefRangeStart = 762639, XrefRangeEnd = 762643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftBorder;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightBorder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topBorder;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bottomBorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0001FC88 File Offset: 0x0001DE88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 762654, RefRangeEnd = 762656, XrefRangeStart = 762644, XrefRangeEnd = 762654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DrawTexture(Rect screenRect, Texture texture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 762660, RefRangeEnd = 762664, XrefRangeStart = 762656, XrefRangeEnd = 762660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(RenderTexture rt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0001FD34 File Offset: 0x0001DF34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 762668, RefRangeEnd = 762669, XrefRangeStart = 762664, XrefRangeEnd = 762668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(RenderTexture rt, int mipLevel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0001FD94 File Offset: 0x0001DF94
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 762673, RefRangeEnd = 762685, XrefRangeStart = 762669, XrefRangeEnd = 762673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRenderTarget(RenderTexture rt, int mipLevel, CubemapFace face)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mipLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0001FE04 File Offset: 0x0001E004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762685, XrefRangeEnd = 762687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_SetRTSimple_Injected(ref RenderBuffer color, ref RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref face;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthSlice;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_SetRTSimple_Injected_Private_Static_Void_byref_RenderBuffer_byref_RenderBuffer_Int32_CubemapFace_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0001FE98 File Offset: 0x0001E098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762687, XrefRangeEnd = 762689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawMeshNow2_Injected(Mesh mesh, int subsetIndex, ref Matrix4x4 matrix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subsetIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawMeshNow2_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0001FF0C File Offset: 0x0001E10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762689, XrefRangeEnd = 762691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_DrawMesh_Injected(Mesh mesh, int submeshIndex, ref Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref submeshIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &matrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(properties);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref castShadows;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiveShadows;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(probeAnchor);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProbeUsage;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00020048 File Offset: 0x0001E248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 762691, XrefRangeEnd = 762693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Blit4_Injected(Texture source, RenderTexture dest, ref Vector2 scale, ref Vector2 offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Graphics.NativeMethodInfoPtr_Blit4_Injected_Private_Static_Void_Texture_RenderTexture_byref_Vector2_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x000200D4 File Offset: 0x0001E2D4
		// Note: this type is marked as 'beforefieldinit'.
		static Graphics()
		{
			Il2CppClassPointerStore<Graphics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Graphics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Graphics>.NativeClassPtr);
			Graphics.NativeFieldInfoPtr_kMaxDrawMeshInstanceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graphics>.NativeClassPtr, "kMaxDrawMeshInstanceCount");
			Graphics.NativeFieldInfoPtr_s_RenderInstancedDataLayouts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Graphics>.NativeClassPtr, "s_RenderInstancedDataLayouts");
			Graphics.NativeMethodInfoPtr_Internal_GetMaxDrawMeshInstanceCount_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663965);
			Graphics.NativeMethodInfoPtr_get_activeTier_Public_Static_get_GraphicsTier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663966);
			Graphics.NativeMethodInfoPtr_GetPreserveFramebufferAlpha_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663967);
			Graphics.NativeMethodInfoPtr_get_preserveFramebufferAlpha_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663968);
			Graphics.NativeMethodInfoPtr_GetMinOpenGLESVersion_Internal_Static_OpenGLESVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663969);
			Graphics.NativeMethodInfoPtr_get_minOpenGLESVersion_Public_Static_get_OpenGLESVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663970);
			Graphics.NativeMethodInfoPtr_Internal_SetNullRT_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663971);
			Graphics.NativeMethodInfoPtr_Internal_SetRTSimple_Private_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663972);
			Graphics.NativeMethodInfoPtr_CopyTexture_Slice_Private_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663973);
			Graphics.NativeMethodInfoPtr_CopyTexture_Region_Private_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663974);
			Graphics.NativeMethodInfoPtr_Internal_DrawMeshNow2_Private_Static_Void_Mesh_Int32_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663975);
			Graphics.NativeMethodInfoPtr_Internal_DrawTexture_Internal_Static_Void_byref_Internal_DrawTextureArguments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663976);
			Graphics.NativeMethodInfoPtr_Internal_DrawMesh_Private_Static_Void_Mesh_Int32_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663977);
			Graphics.NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663978);
			Graphics.NativeMethodInfoPtr_Internal_BlitMaterial5_Private_Static_Void_Texture_RenderTexture_Material_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663979);
			Graphics.NativeMethodInfoPtr_Blit2_Private_Static_Void_Texture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663980);
			Graphics.NativeMethodInfoPtr_Blit4_Private_Static_Void_Texture_RenderTexture_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663981);
			Graphics.NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Static_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663982);
			Graphics.NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663983);
			Graphics.NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663984);
			Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663985);
			Graphics.NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663986);
			Graphics.NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663987);
			Graphics.NativeMethodInfoPtr_DrawTextureImpl_Private_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663988);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663989);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663990);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Int32_Int32_Int32_Int32_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663991);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663992);
			Graphics.NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663993);
			Graphics.NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663994);
			Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Vector3_Quaternion_Material_Int32_Camera_Int32_MaterialPropertyBlock_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663995);
			Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663996);
			Graphics.NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663997);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663998);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100663999);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664000);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664001);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664002);
			Graphics.NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664003);
			Graphics.NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664004);
			Graphics.NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664005);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664006);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664007);
			Graphics.NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664008);
			Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664009);
			Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664010);
			Graphics.NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664011);
			Graphics.NativeMethodInfoPtr_Internal_SetRTSimple_Injected_Private_Static_Void_byref_RenderBuffer_byref_RenderBuffer_Int32_CubemapFace_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664013);
			Graphics.NativeMethodInfoPtr_Internal_DrawMeshNow2_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664014);
			Graphics.NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664015);
			Graphics.NativeMethodInfoPtr_Blit4_Injected_Private_Static_Void_Texture_RenderTexture_byref_Vector2_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Graphics>.NativeClassPtr, 100664016);
			Graphics.GetActiveColorGamutDelegateField = IL2CPP.ResolveICall<Graphics.GetActiveColorGamutDelegate>("UnityEngine.Graphics::GetActiveColorGamut");
			Graphics.set_activeTierDelegateField = IL2CPP.ResolveICall<Graphics.set_activeTierDelegate>("UnityEngine.Graphics::set_activeTier");
			Graphics.Internal_SetRandomWriteTargetRTDelegateField = IL2CPP.ResolveICall<Graphics.Internal_SetRandomWriteTargetRTDelegate>("UnityEngine.Graphics::Internal_SetRandomWriteTargetRT");
			Graphics.Internal_SetRandomWriteTargetBufferDelegateField = IL2CPP.ResolveICall<Graphics.Internal_SetRandomWriteTargetBufferDelegate>("UnityEngine.Graphics::Internal_SetRandomWriteTargetBuffer");
			Graphics.Internal_SetRandomWriteTargetGraphicsBufferDelegateField = IL2CPP.ResolveICall<Graphics.Internal_SetRandomWriteTargetGraphicsBufferDelegate>("UnityEngine.Graphics::Internal_SetRandomWriteTargetGraphicsBuffer");
			Graphics.ClearRandomWriteTargetsDelegateField = IL2CPP.ResolveICall<Graphics.ClearRandomWriteTargetsDelegate>("UnityEngine.Graphics::ClearRandomWriteTargets");
			Graphics.CopyTexture_FullDelegateField = IL2CPP.ResolveICall<Graphics.CopyTexture_FullDelegate>("UnityEngine.Graphics::CopyTexture_Full");
			Graphics.CopyTexture_Slice_AllMipsDelegateField = IL2CPP.ResolveICall<Graphics.CopyTexture_Slice_AllMipsDelegate>("UnityEngine.Graphics::CopyTexture_Slice_AllMips");
			Graphics.ConvertTexture_FullDelegateField = IL2CPP.ResolveICall<Graphics.ConvertTexture_FullDelegate>("UnityEngine.Graphics::ConvertTexture_Full");
			Graphics.ConvertTexture_SliceDelegateField = IL2CPP.ResolveICall<Graphics.ConvertTexture_SliceDelegate>("UnityEngine.Graphics::ConvertTexture_Slice");
			Graphics.CopyBufferImplDelegateField = IL2CPP.ResolveICall<Graphics.CopyBufferImplDelegate>("UnityEngine.Graphics::CopyBufferImpl");
			Graphics.Internal_DrawProceduralNowDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralNowDelegate>("UnityEngine.Graphics::Internal_DrawProceduralNow");
			Graphics.Internal_DrawProceduralIndexedNowDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexedNowDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexedNow");
			Graphics.Internal_DrawProceduralIndirectNowDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndirectNowDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndirectNow");
			Graphics.Internal_DrawProceduralIndexedIndirectNowDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexedIndirectNowDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexedIndirectNow");
			Graphics.Internal_DrawProceduralIndirectNowGraphicsBufferDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndirectNowGraphicsBufferDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndirectNowGraphicsBuffer");
			Graphics.Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexedIndirectNowGraphicsBuffer");
			Graphics.Internal_BlitMaterial6DelegateField = IL2CPP.ResolveICall<Graphics.Internal_BlitMaterial6Delegate>("UnityEngine.Graphics::Internal_BlitMaterial6");
			Graphics.Internal_BlitMultiTap4DelegateField = IL2CPP.ResolveICall<Graphics.Internal_BlitMultiTap4Delegate>("UnityEngine.Graphics::Internal_BlitMultiTap4");
			Graphics.Internal_BlitMultiTap5DelegateField = IL2CPP.ResolveICall<Graphics.Internal_BlitMultiTap5Delegate>("UnityEngine.Graphics::Internal_BlitMultiTap5");
			Graphics.Blit3DelegateField = IL2CPP.ResolveICall<Graphics.Blit3Delegate>("UnityEngine.Graphics::Blit3");
			Graphics.CreateGPUFenceImplDelegateField = IL2CPP.ResolveICall<Graphics.CreateGPUFenceImplDelegate>("UnityEngine.Graphics::CreateGPUFenceImpl");
			Graphics.WaitOnGPUFenceImplDelegateField = IL2CPP.ResolveICall<Graphics.WaitOnGPUFenceImplDelegate>("UnityEngine.Graphics::WaitOnGPUFenceImpl");
			Graphics.ExecuteCommandBufferAsyncDelegateField = IL2CPP.ResolveICall<Graphics.ExecuteCommandBufferAsyncDelegate>("UnityEngine.Graphics::ExecuteCommandBufferAsync");
			Graphics.GetActiveColorBuffer_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.GetActiveColorBuffer_InjectedDelegate>("UnityEngine.Graphics::GetActiveColorBuffer_Injected");
			Graphics.GetActiveDepthBuffer_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.GetActiveDepthBuffer_InjectedDelegate>("UnityEngine.Graphics::GetActiveDepthBuffer_Injected");
			Graphics.Internal_SetMRTSimple_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_SetMRTSimple_InjectedDelegate>("UnityEngine.Graphics::Internal_SetMRTSimple_Injected");
			Graphics.Internal_SetMRTFullSetup_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_SetMRTFullSetup_InjectedDelegate>("UnityEngine.Graphics::Internal_SetMRTFullSetup_Injected");
			Graphics.Internal_DrawMeshNow1_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawMeshNow1_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawMeshNow1_Injected");
			Graphics.Internal_DrawMeshInstancedProcedural_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawMeshInstancedProcedural_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawMeshInstancedProcedural_Injected");
			Graphics.Internal_DrawMeshInstancedIndirect_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawMeshInstancedIndirect_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawMeshInstancedIndirect_Injected");
			Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawMeshInstancedIndirectGraphicsBuffer_Injected");
			Graphics.Internal_DrawProcedural_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProcedural_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProcedural_Injected");
			Graphics.Internal_DrawProceduralIndexed_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexed_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexed_Injected");
			Graphics.Internal_DrawProceduralIndirect_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndirect_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndirect_Injected");
			Graphics.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndirectGraphicsBuffer_Injected");
			Graphics.Internal_DrawProceduralIndexedIndirect_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexedIndirect_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexedIndirect_Injected");
			Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate>("UnityEngine.Graphics::Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected");
			Graphics.Blit5_InjectedDelegateField = IL2CPP.ResolveICall<Graphics.Blit5_InjectedDelegate>("UnityEngine.Graphics::Blit5_Injected");
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Graphics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00020774 File Offset: 0x0001E974
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00020792 File Offset: 0x0001E992
		public unsafe static int kMaxDrawMeshInstanceCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Graphics.NativeFieldInfoPtr_kMaxDrawMeshInstanceCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Graphics.NativeFieldInfoPtr_kMaxDrawMeshInstanceCount, (void*)(&value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x000207A4 File Offset: 0x0001E9A4
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000207CF File Offset: 0x0001E9CF
		public unsafe static Dictionary<int, RenderInstancedDataLayout> s_RenderInstancedDataLayouts
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Graphics.NativeFieldInfoPtr_s_RenderInstancedDataLayouts, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, RenderInstancedDataLayout>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Graphics.NativeFieldInfoPtr_s_RenderInstancedDataLayouts, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x000207E4 File Offset: 0x0001E9E4
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, null, 0, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00020810 File Offset: 0x0001EA10
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, 0, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00020840 File Offset: 0x0001EA40
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00020870 File Offset: 0x0001EA70
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x000208A0 File Offset: 0x0001EAA0
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x000208D8 File Offset: 0x0001EAD8
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00020910 File Offset: 0x0001EB10
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00020940 File Offset: 0x0001EB40
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00020974 File Offset: 0x0001EB74
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, probeAnchor, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000209A8 File Offset: 0x0001EBA8
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, null, 0, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000209C8 File Offset: 0x0001EBC8
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, 0, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x000209EC File Offset: 0x0001EBEC
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, null, UnityEngine.Rendering.ShadowCastingMode.On, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00020A10 File Offset: 0x0001EC10
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00020A3C File Offset: 0x0001EC3C
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00020A68 File Offset: 0x0001EC68
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows, true, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00020A8C File Offset: 0x0001EC8C
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00020AB4 File Offset: 0x0001ECB4
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, probeAnchor, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00020ADC File Offset: 0x0001ECDC
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, bool useLightProbes)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, probeAnchor, useLightProbes ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off, null);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00020B0C File Offset: 0x0001ED0C
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, UnityEngine.Rendering.LightProbeUsage lightProbeUsage)
		{
			Graphics.Internal_DrawMesh(mesh, submeshIndex, matrix, material, layer, camera, properties, castShadows, receiveShadows, probeAnchor, lightProbeUsage, null);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00020B34 File Offset: 0x0001ED34
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, matrices.Length, null, UnityEngine.Rendering.ShadowCastingMode.On, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00020B58 File Offset: 0x0001ED58
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, null, UnityEngine.Rendering.ShadowCastingMode.On, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00020B7C File Offset: 0x0001ED7C
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, properties, UnityEngine.Rendering.ShadowCastingMode.On, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00020BA0 File Offset: 0x0001EDA0
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, properties, castShadows, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, properties, castShadows, receiveShadows, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00020BE8 File Offset: 0x0001EDE8
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, properties, castShadows, receiveShadows, layer, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00020C10 File Offset: 0x0001EE10
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Il2CppStructArray<Matrix4x4> matrices, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, count, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, null);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00020C38 File Offset: 0x0001EE38
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, null, UnityEngine.Rendering.ShadowCastingMode.On, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00020C58 File Offset: 0x0001EE58
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, UnityEngine.Rendering.ShadowCastingMode.On, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00020C78 File Offset: 0x0001EE78
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, castShadows, true, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00020C9C File Offset: 0x0001EE9C
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, castShadows, receiveShadows, 0, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00020CC0 File Offset: 0x0001EEC0
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, castShadows, receiveShadows, layer, null, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00020CE4 File Offset: 0x0001EEE4
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, castShadows, receiveShadows, layer, camera, UnityEngine.Rendering.LightProbeUsage.BlendProbes, null);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00020D08 File Offset: 0x0001EF08
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage)
		{
			Graphics.DrawMeshInstanced(mesh, submeshIndex, material, matrices, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, null);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00020D30 File Offset: 0x0001EF30
		public static void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, Bounds bounds, ComputeBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer, [Optional] Camera camera, [Optional] UnityEngine.Rendering.LightProbeUsage lightProbeUsage)
		{
			Graphics.DrawMeshInstancedIndirect(mesh, submeshIndex, material, bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, null);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00020D5C File Offset: 0x0001EF5C
		public static void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, Bounds bounds, GraphicsBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer, [Optional] Camera camera, [Optional] UnityEngine.Rendering.LightProbeUsage lightProbeUsage)
		{
			Graphics.DrawMeshInstancedIndirect(mesh, submeshIndex, material, bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, null);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00020D88 File Offset: 0x0001EF88
		public static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Color color)
		{
			Graphics.DrawTexture(screenRect, texture, sourceRect, leftBorder, rightBorder, topBorder, bottomBorder, color, null, -1);
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00020DAC File Offset: 0x0001EFAC
		public static void DrawTexture(Rect screenRect, Texture texture, Rect sourceRect, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat)
		{
			Graphics.DrawTexture(screenRect, texture, sourceRect, leftBorder, rightBorder, topBorder, bottomBorder, mat, -1);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00020DCD File Offset: 0x0001EFCD
		public static void DrawTexture(Rect screenRect, Texture texture, int leftBorder, int rightBorder, int topBorder, int bottomBorder, Material mat)
		{
			Graphics.DrawTexture(screenRect, texture, leftBorder, rightBorder, topBorder, bottomBorder, mat, -1);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00020DE1 File Offset: 0x0001EFE1
		public static void DrawTexture(Rect screenRect, Texture texture, int leftBorder, int rightBorder, int topBorder, int bottomBorder)
		{
			Graphics.DrawTexture(screenRect, texture, leftBorder, rightBorder, topBorder, bottomBorder, null, -1);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00020DF4 File Offset: 0x0001EFF4
		public static void DrawTexture(Rect screenRect, Texture texture, Material mat)
		{
			Graphics.DrawTexture(screenRect, texture, mat, -1);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00020E01 File Offset: 0x0001F001
		public static void SetRenderTarget(RenderBuffer colorBuffer, RenderBuffer depthBuffer)
		{
			Graphics.SetRenderTarget(colorBuffer, depthBuffer, 0, CubemapFace.Unknown, 0);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00020E0F File Offset: 0x0001F00F
		public static void SetRenderTarget(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel)
		{
			Graphics.SetRenderTarget(colorBuffer, depthBuffer, mipLevel, CubemapFace.Unknown, 0);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00020E1D File Offset: 0x0001F01D
		public static void SetRenderTarget(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face)
		{
			Graphics.SetRenderTarget(colorBuffer, depthBuffer, mipLevel, face, 0);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00020E2B File Offset: 0x0001F02B
		public static void SetRandomWriteTarget(int index, ComputeBuffer uav)
		{
			Graphics.SetRandomWriteTarget(index, uav, false);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00020E37 File Offset: 0x0001F037
		public static void SetRandomWriteTarget(int index, GraphicsBuffer uav)
		{
			Graphics.SetRandomWriteTarget(index, uav, false);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00020E44 File Offset: 0x0001F044
		public static void CheckLoadActionValid(UnityEngine.Rendering.RenderBufferLoadAction load, string bufferType)
		{
			bool flag = load != UnityEngine.Rendering.RenderBufferLoadAction.Load && load != UnityEngine.Rendering.RenderBufferLoadAction.DontCare;
			if (flag)
			{
				string text = "Bad {0} LoadAction provided.";
				Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(1L);
				il2CppReferenceArray[0] = bufferType;
				throw new ArgumentException(UnityString.Format(text, il2CppReferenceArray));
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00020E80 File Offset: 0x0001F080
		public static void CheckStoreActionValid(UnityEngine.Rendering.RenderBufferStoreAction store, string bufferType)
		{
			bool flag = store != UnityEngine.Rendering.RenderBufferStoreAction.Store && store != UnityEngine.Rendering.RenderBufferStoreAction.DontCare;
			if (flag)
			{
				string text = "Bad {0} StoreAction provided.";
				Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(1L);
				il2CppReferenceArray[0] = bufferType;
				throw new ArgumentException(UnityString.Format(text, il2CppReferenceArray));
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00020EBC File Offset: 0x0001F0BC
		public static void SetRenderTargetImpl(Il2CppStructArray<RenderBuffer> colorBuffers, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice)
		{
			Graphics.Internal_SetMRTSimple(colorBuffers, depthBuffer, mipLevel, face, depthSlice);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		public static void SetRenderTarget(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice)
		{
			Graphics.SetRenderTargetImpl(colorBuffer, depthBuffer, mipLevel, face, depthSlice);
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00020EE7 File Offset: 0x0001F0E7
		public static void SetRenderTarget(Il2CppStructArray<RenderBuffer> colorBuffers, RenderBuffer depthBuffer)
		{
			Graphics.SetRenderTargetImpl(colorBuffers, depthBuffer, 0, CubemapFace.Unknown, 0);
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00020EF8 File Offset: 0x0001F0F8
		public static RenderBuffer activeColorBuffer
		{
			get
			{
				return Graphics.GetActiveColorBuffer();
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00020F10 File Offset: 0x0001F110
		public static RenderBuffer activeDepthBuffer
		{
			get
			{
				return Graphics.GetActiveDepthBuffer();
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00020F28 File Offset: 0x0001F128
		public static void SetRandomWriteTarget(int index, RenderTexture uav)
		{
			bool flag = index < 0 || index >= SystemInfo.supportedRandomWriteTargetCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("must be non-negative less than {0}.", SystemInfo.supportedRandomWriteTargetCount));
			}
			Graphics.Internal_SetRandomWriteTargetRT(index, uav);
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00020F74 File Offset: 0x0001F174
		public static void SetRandomWriteTarget(int index, ComputeBuffer uav, bool preserveCounterValue)
		{
			bool flag = uav == null;
			if (flag)
			{
				throw new ArgumentNullException("uav");
			}
			bool flag2 = uav.m_Ptr == IntPtr.Zero;
			if (flag2)
			{
				throw new ObjectDisposedException("uav");
			}
			bool flag3 = index < 0 || index >= SystemInfo.supportedRandomWriteTargetCount;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("must be non-negative less than {0}.", SystemInfo.supportedRandomWriteTargetCount));
			}
			Graphics.Internal_SetRandomWriteTargetBuffer(index, uav, preserveCounterValue);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00020FF4 File Offset: 0x0001F1F4
		public static void SetRandomWriteTarget(int index, GraphicsBuffer uav, bool preserveCounterValue)
		{
			bool flag = uav == null;
			if (flag)
			{
				throw new ArgumentNullException("uav");
			}
			bool flag2 = uav.m_Ptr == IntPtr.Zero;
			if (flag2)
			{
				throw new ObjectDisposedException("uav");
			}
			bool flag3 = index < 0 || index >= SystemInfo.supportedRandomWriteTargetCount;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("index", string.Format("must be non-negative less than {0}.", SystemInfo.supportedRandomWriteTargetCount));
			}
			Graphics.Internal_SetRandomWriteTargetGraphicsBuffer(index, uav, preserveCounterValue);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00021072 File Offset: 0x0001F272
		public static void CopyTexture(Texture src, Texture dst)
		{
			Graphics.CopyTexture_Full(src, dst);
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0002107D File Offset: 0x0001F27D
		public static void CopyTexture(Texture src, int srcElement, Texture dst, int dstElement)
		{
			Graphics.CopyTexture_Slice_AllMips(src, srcElement, dst, dstElement);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002108C File Offset: 0x0001F28C
		public static bool ConvertTexture(Texture src, Texture dst)
		{
			return Graphics.ConvertTexture_Full(src, dst);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000210A8 File Offset: 0x0001F2A8
		public static bool ConvertTexture(Texture src, int srcElement, Texture dst, int dstElement)
		{
			return Graphics.ConvertTexture_Slice(src, srcElement, dst, dstElement);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000210C4 File Offset: 0x0001F2C4
		public static UnityEngine.Rendering.GraphicsFence CreateAsyncGraphicsFence(UnityEngine.Rendering.SynchronisationStage stage)
		{
			return Graphics.CreateGraphicsFence(UnityEngine.Rendering.GraphicsFenceType.AsyncQueueSynchronisation, UnityEngine.Rendering.GraphicsFence.TranslateSynchronizationStageToFlags(stage));
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000210E4 File Offset: 0x0001F2E4
		public static UnityEngine.Rendering.GraphicsFence CreateAsyncGraphicsFence()
		{
			return Graphics.CreateGraphicsFence(UnityEngine.Rendering.GraphicsFenceType.AsyncQueueSynchronisation, UnityEngine.Rendering.SynchronisationStageFlags.PixelProcessing);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00021100 File Offset: 0x0001F300
		public static UnityEngine.Rendering.GraphicsFence CreateGraphicsFence(UnityEngine.Rendering.GraphicsFenceType fenceType, UnityEngine.Rendering.SynchronisationStageFlags stage)
		{
			UnityEngine.Rendering.GraphicsFence graphicsFence = default(UnityEngine.Rendering.GraphicsFence);
			graphicsFence.m_FenceType = fenceType;
			graphicsFence.m_Ptr = Graphics.CreateGPUFenceImpl(fenceType, stage);
			graphicsFence.InitPostAllocation();
			graphicsFence.Validate();
			return graphicsFence;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00021141 File Offset: 0x0001F341
		public static void WaitOnAsyncGraphicsFence(UnityEngine.Rendering.GraphicsFence fence)
		{
			Graphics.WaitOnAsyncGraphicsFence(fence, UnityEngine.Rendering.SynchronisationStage.PixelProcessing);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002114C File Offset: 0x0001F34C
		public static void WaitOnAsyncGraphicsFence(UnityEngine.Rendering.GraphicsFence fence, UnityEngine.Rendering.SynchronisationStage stage)
		{
			bool flag = fence.m_FenceType > UnityEngine.Rendering.GraphicsFenceType.AsyncQueueSynchronisation;
			if (flag)
			{
				throw new ArgumentException("Graphics.WaitOnGraphicsFence can only be called with fences created with GraphicsFenceType.AsyncQueueSynchronization.");
			}
			fence.Validate();
			bool flag2 = fence.IsFencePending();
			if (flag2)
			{
				Graphics.WaitOnGPUFenceImpl(fence.m_Ptr, UnityEngine.Rendering.GraphicsFence.TranslateSynchronizationStageToFlags(stage));
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00021198 File Offset: 0x0001F398
		public static void ValidateCopyBuffer(GraphicsBuffer source, GraphicsBuffer dest)
		{
			bool flag = source == null;
			if (flag)
			{
				throw new ArgumentNullException("source");
			}
			bool flag2 = dest == null;
			if (flag2)
			{
				throw new ArgumentNullException("dest");
			}
			long num = (long)source.count * (long)source.stride;
			long num2 = (long)dest.count * (long)dest.stride;
			bool flag3 = num != num2;
			if (flag3)
			{
				throw new ArgumentException(string.Format("CopyBuffer source and destination buffers must be the same size, source was {0} bytes, dest was {1} bytes", num, num2));
			}
			bool flag4 = (source.target & GraphicsBuffer.Target.CopySource) == (GraphicsBuffer.Target)0;
			if (flag4)
			{
				throw new ArgumentException("CopyBuffer source must have CopySource target", "source");
			}
			bool flag5 = (dest.target & GraphicsBuffer.Target.CopyDestination) == (GraphicsBuffer.Target)0;
			if (flag5)
			{
				throw new ArgumentException("CopyBuffer destination must have CopyDestination target", "dest");
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00021257 File Offset: 0x0001F457
		public static void CopyBuffer(GraphicsBuffer source, GraphicsBuffer dest)
		{
			Graphics.ValidateCopyBuffer(source, dest);
			Graphics.CopyBufferImpl(source, dest);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0000386C File Offset: 0x00001A6C
		public static RenderInstancedDataLayout GetCachedRenderInstancedDataLayout(Type type)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0002126C File Offset: 0x0001F46C
		public static void DrawMeshNow(Mesh mesh, Vector3 position, Quaternion rotation, int materialIndex)
		{
			bool flag = mesh == null;
			if (flag)
			{
				throw new ArgumentNullException("mesh");
			}
			Graphics.Internal_DrawMeshNow1(mesh, materialIndex, position, rotation);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0002129A File Offset: 0x0001F49A
		public static void DrawMeshNow(Mesh mesh, Vector3 position, Quaternion rotation)
		{
			Graphics.DrawMeshNow(mesh, position, rotation, -1);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x000212A8 File Offset: 0x0001F4A8
		public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, bool useLightProbes)
		{
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(position, rotation, Vector3.one), material, layer, camera, submeshIndex, properties, castShadows, receiveShadows, probeAnchor, useLightProbes ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off, null);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x000212E4 File Offset: 0x0001F4E4
		public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, bool castShadows, bool receiveShadows, bool useLightProbes)
		{
			Graphics.DrawMesh(mesh, matrix, material, layer, camera, submeshIndex, properties, castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows, null, useLightProbes ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off, null);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, List<Matrix4x4> matrices, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00021318 File Offset: 0x0001F518
		public static void DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, Bounds bounds, int count, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer, [Optional] Camera camera, [Optional] UnityEngine.Rendering.LightProbeUsage lightProbeUsage, [Optional] LightProbeProxyVolume lightProbeProxyVolume)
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
			bool flag5 = count <= 0;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			bool flag6 = lightProbeUsage == UnityEngine.Rendering.LightProbeUsage.UseProxyVolume && lightProbeProxyVolume == null;
			if (flag6)
			{
				throw new ArgumentException("Argument lightProbeProxyVolume must not be null if lightProbeUsage is set to UseProxyVolume.", "lightProbeProxyVolume");
			}
			bool flag7 = count > 0;
			if (flag7)
			{
				Graphics.Internal_DrawMeshInstancedProcedural(mesh, submeshIndex, material, bounds, count, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000213F4 File Offset: 0x0001F5F4
		public static void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, Bounds bounds, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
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
			bool flag6 = lightProbeUsage == UnityEngine.Rendering.LightProbeUsage.UseProxyVolume && lightProbeProxyVolume == null;
			if (flag6)
			{
				throw new ArgumentException("Argument lightProbeProxyVolume must not be null if lightProbeUsage is set to UseProxyVolume.", "lightProbeProxyVolume");
			}
			Graphics.Internal_DrawMeshInstancedIndirect(mesh, submeshIndex, material, bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000214C4 File Offset: 0x0001F6C4
		public static void DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, Bounds bounds, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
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
			bool flag6 = lightProbeUsage == UnityEngine.Rendering.LightProbeUsage.UseProxyVolume && lightProbeProxyVolume == null;
			if (flag6)
			{
				throw new ArgumentException("Argument lightProbeProxyVolume must not be null if lightProbeUsage is set to UseProxyVolume.", "lightProbeProxyVolume");
			}
			Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer(mesh, submeshIndex, material, bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00021594 File Offset: 0x0001F794
		public static void DrawProceduralNow(MeshTopology topology, int vertexCount, [Optional] int instanceCount)
		{
			Graphics.Internal_DrawProceduralNow(topology, vertexCount, instanceCount);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000215A0 File Offset: 0x0001F7A0
		public static void DrawProceduralNow(MeshTopology topology, GraphicsBuffer indexBuffer, int indexCount, [Optional] int instanceCount)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			Graphics.Internal_DrawProceduralIndexedNow(topology, indexBuffer, indexCount, instanceCount);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000215CC File Offset: 0x0001F7CC
		public static void DrawProceduralIndirectNow(MeshTopology topology, ComputeBuffer bufferWithArgs, [Optional] int argsOffset)
		{
			bool flag = bufferWithArgs == null;
			if (flag)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndirectNow(topology, bufferWithArgs, argsOffset);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000215F8 File Offset: 0x0001F7F8
		public static void DrawProceduralIndirectNow(MeshTopology topology, GraphicsBuffer indexBuffer, ComputeBuffer bufferWithArgs, [Optional] int argsOffset)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndexedIndirectNow(topology, indexBuffer, bufferWithArgs, argsOffset);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00021638 File Offset: 0x0001F838
		public static void DrawProceduralIndirectNow(MeshTopology topology, GraphicsBuffer bufferWithArgs, [Optional] int argsOffset)
		{
			bool flag = bufferWithArgs == null;
			if (flag)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndirectNowGraphicsBuffer(topology, bufferWithArgs, argsOffset);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00021664 File Offset: 0x0001F864
		public static void DrawProceduralIndirectNow(MeshTopology topology, GraphicsBuffer indexBuffer, GraphicsBuffer bufferWithArgs, [Optional] int argsOffset)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndexedIndirectNowGraphicsBuffer(topology, indexBuffer, bufferWithArgs, argsOffset);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000216A4 File Offset: 0x0001F8A4
		public static void DrawProcedural(Material material, Bounds bounds, MeshTopology topology, int vertexCount, [Optional] int instanceCount, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			Graphics.Internal_DrawProcedural(material, bounds, topology, vertexCount, instanceCount, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000216C8 File Offset: 0x0001F8C8
		public static void DrawProcedural(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, int indexCount, [Optional] int instanceCount, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			Graphics.Internal_DrawProceduralIndexed(material, bounds, topology, indexBuffer, indexCount, instanceCount, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00021704 File Offset: 0x0001F904
		public static void DrawProceduralIndirect(Material material, Bounds bounds, MeshTopology topology, ComputeBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			bool flag = bufferWithArgs == null;
			if (flag)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndirect(material, bounds, topology, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0002173C File Offset: 0x0001F93C
		public static void DrawProceduralIndirect(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			bool flag = bufferWithArgs == null;
			if (flag)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndirectGraphicsBuffer(material, bounds, topology, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00021774 File Offset: 0x0001F974
		public static void DrawProceduralIndirect(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, ComputeBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndexedIndirect(material, bounds, topology, indexBuffer, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x000217C4 File Offset: 0x0001F9C4
		public static void DrawProceduralIndirect(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, GraphicsBuffer bufferWithArgs, [Optional] int argsOffset, [Optional] Camera camera, [Optional] MaterialPropertyBlock properties, [Optional] UnityEngine.Rendering.ShadowCastingMode castShadows, [Optional] bool receiveShadows, [Optional] int layer)
		{
			bool flag = indexBuffer == null;
			if (flag)
			{
				throw new ArgumentNullException("indexBuffer");
			}
			bool flag2 = bufferWithArgs == null;
			if (flag2)
			{
				throw new ArgumentNullException("bufferWithArgs");
			}
			Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer(material, bounds, topology, indexBuffer, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00021811 File Offset: 0x0001FA11
		public static void Blit(Texture source, RenderTexture dest, int sourceDepthSlice, int destDepthSlice)
		{
			Graphics.Blit3(source, dest, sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002181E File Offset: 0x0001FA1E
		public static void Blit(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			Graphics.Blit5(source, dest, scale, offset, sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002182F File Offset: 0x0001FA2F
		public static void Blit(Texture source, RenderTexture dest, Material mat, int pass, int destDepthSlice)
		{
			Graphics.Internal_BlitMaterial6(source, dest, mat, pass, true, destDepthSlice);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002183F File Offset: 0x0001FA3F
		public static void Blit(Texture source, Material mat, int pass, int destDepthSlice)
		{
			Graphics.Internal_BlitMaterial6(source, null, mat, pass, false, destDepthSlice);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00021850 File Offset: 0x0001FA50
		public static void BlitMultiTap(Texture source, RenderTexture dest, Material mat, Il2CppStructArray<Vector2> offsets)
		{
			bool flag = offsets.Length == 0;
			if (flag)
			{
				throw new ArgumentException("empty offsets list passed.", "offsets");
			}
			Graphics.Internal_BlitMultiTap4(source, dest, mat, offsets);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00021881 File Offset: 0x0001FA81
		public static void BlitMultiTap(Texture source, RenderTexture dest, Material mat, params Vector2[] offsets)
		{
			Graphics.BlitMultiTap(source, dest, mat, new Il2CppStructArray<Vector2>(offsets));
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x000218A0 File Offset: 0x0001FAA0
		public static void BlitMultiTap(Texture source, RenderTexture dest, Material mat, int destDepthSlice, Il2CppStructArray<Vector2> offsets)
		{
			bool flag = offsets.Length == 0;
			if (flag)
			{
				throw new ArgumentException("empty offsets list passed.", "offsets");
			}
			Graphics.Internal_BlitMultiTap5(source, dest, mat, offsets, destDepthSlice);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000218D4 File Offset: 0x0001FAD4
		public static void BlitMultiTap(Texture source, RenderTexture dest, Material mat, int destDepthSlice, params Vector2[] offsets)
		{
			Graphics.BlitMultiTap(source, dest, mat, destDepthSlice, new Il2CppStructArray<Vector2>(offsets));
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000218F4 File Offset: 0x0001FAF4
		public static ColorGamut GetActiveColorGamut()
		{
			return Graphics.GetActiveColorGamutDelegateField();
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00021900 File Offset: 0x0001FB00
		public static ColorGamut activeColorGamut
		{
			get
			{
				return Graphics.GetActiveColorGamut();
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00021928 File Offset: 0x0001FB28
		public static RenderBuffer GetActiveColorBuffer()
		{
			RenderBuffer renderBuffer;
			Graphics.GetActiveColorBuffer_Injected(out renderBuffer);
			return renderBuffer;
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00021940 File Offset: 0x0001FB40
		public static RenderBuffer GetActiveDepthBuffer()
		{
			RenderBuffer renderBuffer;
			Graphics.GetActiveDepthBuffer_Injected(out renderBuffer);
			return renderBuffer;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00021955 File Offset: 0x0001FB55
		public static void Internal_SetMRTSimple(Il2CppStructArray<RenderBuffer> color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
			Graphics.Internal_SetMRTSimple_Injected(color, ref depth, mip, face, depthSlice);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00021964 File Offset: 0x0001FB64
		public static void Internal_SetMRTFullSetup(Il2CppStructArray<RenderBuffer> color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice, Il2CppStructArray<UnityEngine.Rendering.RenderBufferLoadAction> colorLA, Il2CppStructArray<UnityEngine.Rendering.RenderBufferStoreAction> colorSA, UnityEngine.Rendering.RenderBufferLoadAction depthLA, UnityEngine.Rendering.RenderBufferStoreAction depthSA)
		{
			Graphics.Internal_SetMRTFullSetup_Injected(color, ref depth, mip, face, depthSlice, colorLA, colorSA, depthLA, depthSA);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00021985 File Offset: 0x0001FB85
		public static void Internal_SetRandomWriteTargetRT(int index, RenderTexture uav)
		{
			Graphics.Internal_SetRandomWriteTargetRTDelegateField(index, IL2CPP.Il2CppObjectBaseToPtr(uav));
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002199E File Offset: 0x0001FB9E
		public static void Internal_SetRandomWriteTargetBuffer(int index, ComputeBuffer uav, bool preserveCounterValue)
		{
			Graphics.Internal_SetRandomWriteTargetBufferDelegateField(index, IL2CPP.Il2CppObjectBaseToPtr(uav), preserveCounterValue);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000219BB File Offset: 0x0001FBBB
		public static void Internal_SetRandomWriteTargetGraphicsBuffer(int index, GraphicsBuffer uav, bool preserveCounterValue)
		{
			Graphics.Internal_SetRandomWriteTargetGraphicsBufferDelegateField(index, IL2CPP.Il2CppObjectBaseToPtr(uav), preserveCounterValue);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000219D8 File Offset: 0x0001FBD8
		public static void ClearRandomWriteTargets()
		{
			Graphics.ClearRandomWriteTargetsDelegateField();
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x000219E4 File Offset: 0x0001FBE4
		public static void CopyTexture_Full(Texture src, Texture dst)
		{
			Graphics.CopyTexture_FullDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst));
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00021A02 File Offset: 0x0001FC02
		public static void CopyTexture_Slice_AllMips(Texture src, int srcElement, Texture dst, int dstElement)
		{
			Graphics.CopyTexture_Slice_AllMipsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), srcElement, IL2CPP.Il2CppObjectBaseToPtr(dst), dstElement);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00021A28 File Offset: 0x0001FC28
		public static bool ConvertTexture_Full(Texture src, Texture dst)
		{
			return Graphics.ConvertTexture_FullDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), IL2CPP.Il2CppObjectBaseToPtr(dst));
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00021A46 File Offset: 0x0001FC46
		public static bool ConvertTexture_Slice(Texture src, int srcElement, Texture dst, int dstElement)
		{
			return Graphics.ConvertTexture_SliceDelegateField(IL2CPP.Il2CppObjectBaseToPtr(src), srcElement, IL2CPP.Il2CppObjectBaseToPtr(dst), dstElement);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x00021A6C File Offset: 0x0001FC6C
		public static void CopyBufferImpl(GraphicsBuffer source, GraphicsBuffer dest)
		{
			Graphics.CopyBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest));
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x00021A8A File Offset: 0x0001FC8A
		public static void Internal_DrawMeshNow1(Mesh mesh, int subsetIndex, Vector3 position, Quaternion rotation)
		{
			Graphics.Internal_DrawMeshNow1_Injected(mesh, subsetIndex, ref position, ref rotation);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x00021A98 File Offset: 0x0001FC98
		public static void Internal_DrawMeshInstancedProcedural(Mesh mesh, int submeshIndex, Material material, Bounds bounds, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedProcedural_Injected(mesh, submeshIndex, material, ref bounds, count, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		public static void Internal_DrawMeshInstancedIndirect(Mesh mesh, int submeshIndex, Material material, Bounds bounds, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedIndirect_Injected(mesh, submeshIndex, material, ref bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00021AEC File Offset: 0x0001FCEC
		public static void Internal_DrawMeshInstancedIndirectGraphicsBuffer(Mesh mesh, int submeshIndex, Material material, Bounds bounds, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer_Injected(mesh, submeshIndex, material, ref bounds, bufferWithArgs, argsOffset, properties, castShadows, receiveShadows, layer, camera, lightProbeUsage, lightProbeProxyVolume);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00021B15 File Offset: 0x0001FD15
		public static void Internal_DrawProceduralNow(MeshTopology topology, int vertexCount, int instanceCount)
		{
			Graphics.Internal_DrawProceduralNowDelegateField(topology, vertexCount, instanceCount);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00021B2D File Offset: 0x0001FD2D
		public static void Internal_DrawProceduralIndexedNow(MeshTopology topology, GraphicsBuffer indexBuffer, int indexCount, int instanceCount)
		{
			Graphics.Internal_DrawProceduralIndexedNowDelegateField(topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), indexCount, instanceCount);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00021B4E File Offset: 0x0001FD4E
		public static void Internal_DrawProceduralIndirectNow(MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset)
		{
			Graphics.Internal_DrawProceduralIndirectNowDelegateField(topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00021B6B File Offset: 0x0001FD6B
		public static void Internal_DrawProceduralIndexedIndirectNow(MeshTopology topology, GraphicsBuffer indexBuffer, ComputeBuffer bufferWithArgs, int argsOffset)
		{
			Graphics.Internal_DrawProceduralIndexedIndirectNowDelegateField(topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00021B91 File Offset: 0x0001FD91
		public static void Internal_DrawProceduralIndirectNowGraphicsBuffer(MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset)
		{
			Graphics.Internal_DrawProceduralIndirectNowGraphicsBufferDelegateField(topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00021BAE File Offset: 0x0001FDAE
		public static void Internal_DrawProceduralIndexedIndirectNowGraphicsBuffer(MeshTopology topology, GraphicsBuffer indexBuffer, GraphicsBuffer bufferWithArgs, int argsOffset)
		{
			Graphics.Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegateField(topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		public static void Internal_DrawProcedural(Material material, Bounds bounds, MeshTopology topology, int vertexCount, int instanceCount, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProcedural_Injected(material, ref bounds, topology, vertexCount, instanceCount, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00021BF8 File Offset: 0x0001FDF8
		public static void Internal_DrawProceduralIndexed(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, int indexCount, int instanceCount, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexed_Injected(material, ref bounds, topology, indexBuffer, indexCount, instanceCount, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00021C20 File Offset: 0x0001FE20
		public static void Internal_DrawProceduralIndirect(Material material, Bounds bounds, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndirect_Injected(material, ref bounds, topology, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00021C44 File Offset: 0x0001FE44
		public static void Internal_DrawProceduralIndirectGraphicsBuffer(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndirectGraphicsBuffer_Injected(material, ref bounds, topology, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00021C68 File Offset: 0x0001FE68
		public static void Internal_DrawProceduralIndexedIndirect(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, ComputeBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexedIndirect_Injected(material, ref bounds, topology, indexBuffer, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00021C90 File Offset: 0x0001FE90
		public static void Internal_DrawProceduralIndexedIndirectGraphicsBuffer(Material material, Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, GraphicsBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(material, ref bounds, topology, indexBuffer, bufferWithArgs, argsOffset, camera, properties, castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00021CB5 File Offset: 0x0001FEB5
		public static void Internal_BlitMaterial6(Texture source, RenderTexture dest, Material mat, int pass, bool setRT, int destDepthSlice)
		{
			Graphics.Internal_BlitMaterial6DelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest), IL2CPP.Il2CppObjectBaseToPtr(mat), pass, setRT, destDepthSlice);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00021CE8 File Offset: 0x0001FEE8
		public static void Internal_BlitMultiTap4(Texture source, RenderTexture dest, Material mat, Il2CppStructArray<Vector2> offsets)
		{
			Graphics.Internal_BlitMultiTap4DelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest), IL2CPP.Il2CppObjectBaseToPtr(mat), IL2CPP.Il2CppObjectBaseToPtr(offsets));
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00021D18 File Offset: 0x0001FF18
		public static void Internal_BlitMultiTap5(Texture source, RenderTexture dest, Material mat, Il2CppStructArray<Vector2> offsets, int destDepthSlice)
		{
			Graphics.Internal_BlitMultiTap5DelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest), IL2CPP.Il2CppObjectBaseToPtr(mat), IL2CPP.Il2CppObjectBaseToPtr(offsets), destDepthSlice);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00021D4C File Offset: 0x0001FF4C
		public static void Blit3(Texture source, RenderTexture dest, int sourceDepthSlice, int destDepthSlice)
		{
			Graphics.Blit3DelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest), sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00021D72 File Offset: 0x0001FF72
		public static void Blit5(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			Graphics.Blit5_Injected(source, dest, ref scale, ref offset, sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00021D83 File Offset: 0x0001FF83
		public static IntPtr CreateGPUFenceImpl(UnityEngine.Rendering.GraphicsFenceType fenceType, UnityEngine.Rendering.SynchronisationStageFlags stage)
		{
			return Graphics.CreateGPUFenceImplDelegateField(fenceType, stage);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00021D97 File Offset: 0x0001FF97
		public static void WaitOnGPUFenceImpl(IntPtr fencePtr, UnityEngine.Rendering.SynchronisationStageFlags stage)
		{
			Graphics.WaitOnGPUFenceImplDelegateField(fencePtr, stage);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00021DAB File Offset: 0x0001FFAB
		public static void ExecuteCommandBufferAsync(UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType)
		{
			Graphics.ExecuteCommandBufferAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), queueType);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x00021DC4 File Offset: 0x0001FFC4
		public static void GetActiveColorBuffer_Injected(out RenderBuffer ret)
		{
			Graphics.GetActiveColorBuffer_InjectedDelegateField(out ret);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x00021DD4 File Offset: 0x0001FFD4
		public static void GetActiveDepthBuffer_Injected(out RenderBuffer ret)
		{
			Graphics.GetActiveDepthBuffer_InjectedDelegateField(out ret);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00021DE4 File Offset: 0x0001FFE4
		public static void Internal_SetMRTSimple_Injected(Il2CppStructArray<RenderBuffer> color, ref RenderBuffer depth, int mip, CubemapFace face, int depthSlice)
		{
			Graphics.Internal_SetMRTSimple_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(color), ref depth, mip, face, depthSlice);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00021E0C File Offset: 0x0002000C
		public static void Internal_SetMRTFullSetup_Injected(Il2CppStructArray<RenderBuffer> color, ref RenderBuffer depth, int mip, CubemapFace face, int depthSlice, Il2CppStructArray<UnityEngine.Rendering.RenderBufferLoadAction> colorLA, Il2CppStructArray<UnityEngine.Rendering.RenderBufferStoreAction> colorSA, UnityEngine.Rendering.RenderBufferLoadAction depthLA, UnityEngine.Rendering.RenderBufferStoreAction depthSA)
		{
			Graphics.Internal_SetMRTFullSetup_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(color), ref depth, mip, face, depthSlice, IL2CPP.Il2CppObjectBaseToPtr(colorLA), IL2CPP.Il2CppObjectBaseToPtr(colorSA), depthLA, depthSA);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x00021E56 File Offset: 0x00020056
		public static void Internal_DrawMeshNow1_Injected(Mesh mesh, int subsetIndex, ref Vector3 position, ref Quaternion rotation)
		{
			Graphics.Internal_DrawMeshNow1_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mesh), subsetIndex, ref position, ref rotation);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00021E78 File Offset: 0x00020078
		public static void Internal_DrawMeshInstancedProcedural_Injected(Mesh mesh, int submeshIndex, Material material, ref Bounds bounds, int count, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedProcedural_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, count, IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer, IL2CPP.Il2CppObjectBaseToPtr(camera), lightProbeUsage, IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume));
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x00021ED8 File Offset: 0x000200D8
		public static void Internal_DrawMeshInstancedIndirect_Injected(Mesh mesh, int submeshIndex, Material material, ref Bounds bounds, ComputeBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedIndirect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer, IL2CPP.Il2CppObjectBaseToPtr(camera), lightProbeUsage, IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume));
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00021F44 File Offset: 0x00020144
		public static void Internal_DrawMeshInstancedIndirectGraphicsBuffer_Injected(Mesh mesh, int submeshIndex, Material material, ref Bounds bounds, GraphicsBuffer bufferWithArgs, int argsOffset, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume)
		{
			Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(mesh), submeshIndex, IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer, IL2CPP.Il2CppObjectBaseToPtr(camera), lightProbeUsage, IL2CPP.Il2CppObjectBaseToPtr(lightProbeProxyVolume));
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00021FB0 File Offset: 0x000201B0
		public static void Internal_DrawProcedural_Injected(Material material, ref Bounds bounds, MeshTopology topology, int vertexCount, int instanceCount, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProcedural_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, vertexCount, instanceCount, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x00022000 File Offset: 0x00020200
		public static void Internal_DrawProceduralIndexed_Injected(Material material, ref Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, int indexCount, int instanceCount, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexed_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), indexCount, instanceCount, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00022058 File Offset: 0x00020258
		public static void Internal_DrawProceduralIndirect_Injected(Material material, ref Bounds bounds, MeshTopology topology, ComputeBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndirect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000220AC File Offset: 0x000202AC
		public static void Internal_DrawProceduralIndirectGraphicsBuffer_Injected(Material material, ref Bounds bounds, MeshTopology topology, GraphicsBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00022100 File Offset: 0x00020300
		public static void Internal_DrawProceduralIndexedIndirect_Injected(Material material, ref Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, ComputeBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexedIndirect_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002215C File Offset: 0x0002035C
		public static void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_Injected(Material material, ref Bounds bounds, MeshTopology topology, GraphicsBuffer indexBuffer, GraphicsBuffer bufferWithArgs, int argsOffset, Camera camera, MaterialPropertyBlock properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer)
		{
			Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(material), ref bounds, topology, IL2CPP.Il2CppObjectBaseToPtr(indexBuffer), IL2CPP.Il2CppObjectBaseToPtr(bufferWithArgs), argsOffset, IL2CPP.Il2CppObjectBaseToPtr(camera), IL2CPP.Il2CppObjectBaseToPtr(properties), castShadows, receiveShadows, layer);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000221B8 File Offset: 0x000203B8
		public static void Blit5_Injected(Texture source, RenderTexture dest, ref Vector2 scale, ref Vector2 offset, int sourceDepthSlice, int destDepthSlice)
		{
			Graphics.Blit5_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(dest), ref scale, ref offset, sourceDepthSlice, destDepthSlice);
		}

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeFieldInfoPtr_kMaxDrawMeshInstanceCount;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeFieldInfoPtr_s_RenderInstancedDataLayouts;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_Internal_GetMaxDrawMeshInstanceCount_Private_Static_Int32_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_get_activeTier_Public_Static_get_GraphicsTier_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_GetPreserveFramebufferAlpha_Internal_Static_Boolean_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_get_preserveFramebufferAlpha_Public_Static_get_Boolean_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_GetMinOpenGLESVersion_Internal_Static_OpenGLESVersion_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_get_minOpenGLESVersion_Public_Static_get_OpenGLESVersion_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetNullRT_Private_Static_Void_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetRTSimple_Private_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_CopyTexture_Slice_Private_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_CopyTexture_Region_Private_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMeshNow2_Private_Static_Void_Mesh_Int32_Matrix4x4_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawTexture_Internal_Static_Void_byref_Internal_DrawTextureArguments_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMesh_Private_Static_Void_Mesh_Int32_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMeshInstanced_Private_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_Internal_BlitMaterial5_Private_Static_Void_Texture_RenderTexture_Material_Int32_Boolean_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_Blit2_Private_Static_Void_Texture_RenderTexture_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_Blit4_Private_Static_Void_Texture_RenderTexture_Vector2_Vector2_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCommandBuffer_Public_Static_Void_CommandBuffer_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderBuffer_RenderBuffer_Int32_CubemapFace_Int32_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTargetImpl_Internal_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_Int32_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Texture_Int32_Int32_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_CopyTexture_Public_Static_Void_Texture_Int32_Int32_Int32_Int32_Int32_Int32_Texture_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_DrawTextureImpl_Private_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_Int32_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Material_Int32_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Int32_Int32_Int32_Int32_Material_Int32_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Material_Int32_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_Int32_0;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeMethodInfoPtr_DrawMeshNow_Public_Static_Void_Mesh_Matrix4x4_0;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Vector3_Quaternion_Material_Int32_Camera_Int32_MaterialPropertyBlock_Boolean_Boolean_Boolean_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_LightProbeUsage_LightProbeProxyVolume_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Vector2_Vector2_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_Int32_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_RenderTexture_Material_0;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_Int32_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr_Blit_Public_Static_Void_Texture_Material_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr_DrawMesh_Public_Static_Void_Mesh_Matrix4x4_Material_Int32_Camera_Int32_MaterialPropertyBlock_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_DrawMeshInstanced_Public_Static_Void_Mesh_Int32_Material_Il2CppStructArray_1_Matrix4x4_Int32_MaterialPropertyBlock_ShadowCastingMode_Boolean_Int32_Camera_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_Color_Material_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_Rect_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_DrawTexture_Public_Static_Void_Rect_Texture_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderTarget_Public_Static_Void_RenderTexture_Int32_CubemapFace_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_Internal_SetRTSimple_Injected_Private_Static_Void_byref_RenderBuffer_byref_RenderBuffer_Int32_CubemapFace_Int32_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMeshNow2_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_Internal_DrawMesh_Injected_Private_Static_Void_Mesh_Int32_byref_Matrix4x4_Material_Int32_Camera_MaterialPropertyBlock_ShadowCastingMode_Boolean_Transform_LightProbeUsage_LightProbeProxyVolume_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_Blit4_Injected_Private_Static_Void_Texture_RenderTexture_byref_Vector2_byref_Vector2_0;

		// Token: 0x0400061F RID: 1567
		private static readonly Graphics.GetActiveColorGamutDelegate GetActiveColorGamutDelegateField;

		// Token: 0x04000620 RID: 1568
		private static readonly Graphics.set_activeTierDelegate set_activeTierDelegateField;

		// Token: 0x04000621 RID: 1569
		private static readonly Graphics.Internal_SetRandomWriteTargetRTDelegate Internal_SetRandomWriteTargetRTDelegateField;

		// Token: 0x04000622 RID: 1570
		private static readonly Graphics.Internal_SetRandomWriteTargetBufferDelegate Internal_SetRandomWriteTargetBufferDelegateField;

		// Token: 0x04000623 RID: 1571
		private static readonly Graphics.Internal_SetRandomWriteTargetGraphicsBufferDelegate Internal_SetRandomWriteTargetGraphicsBufferDelegateField;

		// Token: 0x04000624 RID: 1572
		private static readonly Graphics.ClearRandomWriteTargetsDelegate ClearRandomWriteTargetsDelegateField;

		// Token: 0x04000625 RID: 1573
		private static readonly Graphics.CopyTexture_FullDelegate CopyTexture_FullDelegateField;

		// Token: 0x04000626 RID: 1574
		private static readonly Graphics.CopyTexture_Slice_AllMipsDelegate CopyTexture_Slice_AllMipsDelegateField;

		// Token: 0x04000627 RID: 1575
		private static readonly Graphics.ConvertTexture_FullDelegate ConvertTexture_FullDelegateField;

		// Token: 0x04000628 RID: 1576
		private static readonly Graphics.ConvertTexture_SliceDelegate ConvertTexture_SliceDelegateField;

		// Token: 0x04000629 RID: 1577
		private static readonly Graphics.CopyBufferImplDelegate CopyBufferImplDelegateField;

		// Token: 0x0400062A RID: 1578
		private static readonly Graphics.Internal_DrawProceduralNowDelegate Internal_DrawProceduralNowDelegateField;

		// Token: 0x0400062B RID: 1579
		private static readonly Graphics.Internal_DrawProceduralIndexedNowDelegate Internal_DrawProceduralIndexedNowDelegateField;

		// Token: 0x0400062C RID: 1580
		private static readonly Graphics.Internal_DrawProceduralIndirectNowDelegate Internal_DrawProceduralIndirectNowDelegateField;

		// Token: 0x0400062D RID: 1581
		private static readonly Graphics.Internal_DrawProceduralIndexedIndirectNowDelegate Internal_DrawProceduralIndexedIndirectNowDelegateField;

		// Token: 0x0400062E RID: 1582
		private static readonly Graphics.Internal_DrawProceduralIndirectNowGraphicsBufferDelegate Internal_DrawProceduralIndirectNowGraphicsBufferDelegateField;

		// Token: 0x0400062F RID: 1583
		private static readonly Graphics.Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegate Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegateField;

		// Token: 0x04000630 RID: 1584
		private static readonly Graphics.Internal_BlitMaterial6Delegate Internal_BlitMaterial6DelegateField;

		// Token: 0x04000631 RID: 1585
		private static readonly Graphics.Internal_BlitMultiTap4Delegate Internal_BlitMultiTap4DelegateField;

		// Token: 0x04000632 RID: 1586
		private static readonly Graphics.Internal_BlitMultiTap5Delegate Internal_BlitMultiTap5DelegateField;

		// Token: 0x04000633 RID: 1587
		private static readonly Graphics.Blit3Delegate Blit3DelegateField;

		// Token: 0x04000634 RID: 1588
		private static readonly Graphics.CreateGPUFenceImplDelegate CreateGPUFenceImplDelegateField;

		// Token: 0x04000635 RID: 1589
		private static readonly Graphics.WaitOnGPUFenceImplDelegate WaitOnGPUFenceImplDelegateField;

		// Token: 0x04000636 RID: 1590
		private static readonly Graphics.ExecuteCommandBufferAsyncDelegate ExecuteCommandBufferAsyncDelegateField;

		// Token: 0x04000637 RID: 1591
		private static readonly Graphics.GetActiveColorBuffer_InjectedDelegate GetActiveColorBuffer_InjectedDelegateField;

		// Token: 0x04000638 RID: 1592
		private static readonly Graphics.GetActiveDepthBuffer_InjectedDelegate GetActiveDepthBuffer_InjectedDelegateField;

		// Token: 0x04000639 RID: 1593
		private static readonly Graphics.Internal_SetMRTSimple_InjectedDelegate Internal_SetMRTSimple_InjectedDelegateField;

		// Token: 0x0400063A RID: 1594
		private static readonly Graphics.Internal_SetMRTFullSetup_InjectedDelegate Internal_SetMRTFullSetup_InjectedDelegateField;

		// Token: 0x0400063B RID: 1595
		private static readonly Graphics.Internal_DrawMeshNow1_InjectedDelegate Internal_DrawMeshNow1_InjectedDelegateField;

		// Token: 0x0400063C RID: 1596
		private static readonly Graphics.Internal_DrawMeshInstancedProcedural_InjectedDelegate Internal_DrawMeshInstancedProcedural_InjectedDelegateField;

		// Token: 0x0400063D RID: 1597
		private static readonly Graphics.Internal_DrawMeshInstancedIndirect_InjectedDelegate Internal_DrawMeshInstancedIndirect_InjectedDelegateField;

		// Token: 0x0400063E RID: 1598
		private static readonly Graphics.Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegate Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegateField;

		// Token: 0x0400063F RID: 1599
		private static readonly Graphics.Internal_DrawProcedural_InjectedDelegate Internal_DrawProcedural_InjectedDelegateField;

		// Token: 0x04000640 RID: 1600
		private static readonly Graphics.Internal_DrawProceduralIndexed_InjectedDelegate Internal_DrawProceduralIndexed_InjectedDelegateField;

		// Token: 0x04000641 RID: 1601
		private static readonly Graphics.Internal_DrawProceduralIndirect_InjectedDelegate Internal_DrawProceduralIndirect_InjectedDelegateField;

		// Token: 0x04000642 RID: 1602
		private static readonly Graphics.Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegateField;

		// Token: 0x04000643 RID: 1603
		private static readonly Graphics.Internal_DrawProceduralIndexedIndirect_InjectedDelegate Internal_DrawProceduralIndexedIndirect_InjectedDelegateField;

		// Token: 0x04000644 RID: 1604
		private static readonly Graphics.Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegateField;

		// Token: 0x04000645 RID: 1605
		private static readonly Graphics.Blit5_InjectedDelegate Blit5_InjectedDelegateField;

		// Token: 0x020001E3 RID: 483
		// (Invoke) Token: 0x06000A53 RID: 2643
		private delegate ColorGamut GetActiveColorGamutDelegate();

		// Token: 0x020001E4 RID: 484
		// (Invoke) Token: 0x06000A55 RID: 2645
		private delegate void set_activeTierDelegate(UnityEngine.Rendering.GraphicsTier value);

		// Token: 0x020001E5 RID: 485
		// (Invoke) Token: 0x06000A57 RID: 2647
		private delegate void Internal_SetRandomWriteTargetRTDelegate(int index, IntPtr uav);

		// Token: 0x020001E6 RID: 486
		// (Invoke) Token: 0x06000A59 RID: 2649
		private delegate void Internal_SetRandomWriteTargetBufferDelegate(int index, IntPtr uav, bool preserveCounterValue);

		// Token: 0x020001E7 RID: 487
		// (Invoke) Token: 0x06000A5B RID: 2651
		private delegate void Internal_SetRandomWriteTargetGraphicsBufferDelegate(int index, IntPtr uav, bool preserveCounterValue);

		// Token: 0x020001E8 RID: 488
		// (Invoke) Token: 0x06000A5D RID: 2653
		private delegate void ClearRandomWriteTargetsDelegate();

		// Token: 0x020001E9 RID: 489
		// (Invoke) Token: 0x06000A5F RID: 2655
		private delegate void CopyTexture_FullDelegate(IntPtr src, IntPtr dst);

		// Token: 0x020001EA RID: 490
		// (Invoke) Token: 0x06000A61 RID: 2657
		private delegate void CopyTexture_Slice_AllMipsDelegate(IntPtr src, int srcElement, IntPtr dst, int dstElement);

		// Token: 0x020001EB RID: 491
		// (Invoke) Token: 0x06000A63 RID: 2659
		private delegate bool ConvertTexture_FullDelegate(IntPtr src, IntPtr dst);

		// Token: 0x020001EC RID: 492
		// (Invoke) Token: 0x06000A65 RID: 2661
		private delegate bool ConvertTexture_SliceDelegate(IntPtr src, int srcElement, IntPtr dst, int dstElement);

		// Token: 0x020001ED RID: 493
		// (Invoke) Token: 0x06000A67 RID: 2663
		private delegate void CopyBufferImplDelegate(IntPtr source, IntPtr dest);

		// Token: 0x020001EE RID: 494
		// (Invoke) Token: 0x06000A69 RID: 2665
		private delegate void Internal_DrawProceduralNowDelegate(MeshTopology topology, int vertexCount, int instanceCount);

		// Token: 0x020001EF RID: 495
		// (Invoke) Token: 0x06000A6B RID: 2667
		private delegate void Internal_DrawProceduralIndexedNowDelegate(MeshTopology topology, IntPtr indexBuffer, int indexCount, int instanceCount);

		// Token: 0x020001F0 RID: 496
		// (Invoke) Token: 0x06000A6D RID: 2669
		private delegate void Internal_DrawProceduralIndirectNowDelegate(MeshTopology topology, IntPtr bufferWithArgs, int argsOffset);

		// Token: 0x020001F1 RID: 497
		// (Invoke) Token: 0x06000A6F RID: 2671
		private delegate void Internal_DrawProceduralIndexedIndirectNowDelegate(MeshTopology topology, IntPtr indexBuffer, IntPtr bufferWithArgs, int argsOffset);

		// Token: 0x020001F2 RID: 498
		// (Invoke) Token: 0x06000A71 RID: 2673
		private delegate void Internal_DrawProceduralIndirectNowGraphicsBufferDelegate(MeshTopology topology, IntPtr bufferWithArgs, int argsOffset);

		// Token: 0x020001F3 RID: 499
		// (Invoke) Token: 0x06000A73 RID: 2675
		private delegate void Internal_DrawProceduralIndexedIndirectNowGraphicsBufferDelegate(MeshTopology topology, IntPtr indexBuffer, IntPtr bufferWithArgs, int argsOffset);

		// Token: 0x020001F4 RID: 500
		// (Invoke) Token: 0x06000A75 RID: 2677
		private delegate void Internal_BlitMaterial6Delegate(IntPtr source, IntPtr dest, IntPtr mat, int pass, bool setRT, int destDepthSlice);

		// Token: 0x020001F5 RID: 501
		// (Invoke) Token: 0x06000A77 RID: 2679
		private delegate void Internal_BlitMultiTap4Delegate(IntPtr source, IntPtr dest, IntPtr mat, IntPtr offsets);

		// Token: 0x020001F6 RID: 502
		// (Invoke) Token: 0x06000A79 RID: 2681
		private delegate void Internal_BlitMultiTap5Delegate(IntPtr source, IntPtr dest, IntPtr mat, IntPtr offsets, int destDepthSlice);

		// Token: 0x020001F7 RID: 503
		// (Invoke) Token: 0x06000A7B RID: 2683
		private delegate void Blit3Delegate(IntPtr source, IntPtr dest, int sourceDepthSlice, int destDepthSlice);

		// Token: 0x020001F8 RID: 504
		// (Invoke) Token: 0x06000A7D RID: 2685
		private delegate IntPtr CreateGPUFenceImplDelegate(UnityEngine.Rendering.GraphicsFenceType fenceType, UnityEngine.Rendering.SynchronisationStageFlags stage);

		// Token: 0x020001F9 RID: 505
		// (Invoke) Token: 0x06000A7F RID: 2687
		private delegate void WaitOnGPUFenceImplDelegate(IntPtr fencePtr, UnityEngine.Rendering.SynchronisationStageFlags stage);

		// Token: 0x020001FA RID: 506
		// (Invoke) Token: 0x06000A81 RID: 2689
		private delegate void ExecuteCommandBufferAsyncDelegate(IntPtr buffer, UnityEngine.Rendering.ComputeQueueType queueType);

		// Token: 0x020001FB RID: 507
		// (Invoke) Token: 0x06000A83 RID: 2691
		private delegate void GetActiveColorBuffer_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020001FC RID: 508
		// (Invoke) Token: 0x06000A85 RID: 2693
		private delegate void GetActiveDepthBuffer_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x020001FD RID: 509
		// (Invoke) Token: 0x06000A87 RID: 2695
		private delegate void Internal_SetMRTSimple_InjectedDelegate(IntPtr color, IntPtr depth, int mip, CubemapFace face, int depthSlice);

		// Token: 0x020001FE RID: 510
		// (Invoke) Token: 0x06000A89 RID: 2697
		private delegate void Internal_SetMRTFullSetup_InjectedDelegate(IntPtr color, IntPtr depth, int mip, CubemapFace face, int depthSlice, IntPtr colorLA, IntPtr colorSA, UnityEngine.Rendering.RenderBufferLoadAction depthLA, UnityEngine.Rendering.RenderBufferStoreAction depthSA);

		// Token: 0x020001FF RID: 511
		// (Invoke) Token: 0x06000A8B RID: 2699
		private delegate void Internal_DrawMeshNow1_InjectedDelegate(IntPtr mesh, int subsetIndex, IntPtr position, IntPtr rotation);

		// Token: 0x02000200 RID: 512
		// (Invoke) Token: 0x06000A8D RID: 2701
		private delegate void Internal_DrawMeshInstancedProcedural_InjectedDelegate(IntPtr mesh, int submeshIndex, IntPtr material, IntPtr bounds, int count, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, IntPtr camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, IntPtr lightProbeProxyVolume);

		// Token: 0x02000201 RID: 513
		// (Invoke) Token: 0x06000A8F RID: 2703
		private delegate void Internal_DrawMeshInstancedIndirect_InjectedDelegate(IntPtr mesh, int submeshIndex, IntPtr material, IntPtr bounds, IntPtr bufferWithArgs, int argsOffset, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, IntPtr camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, IntPtr lightProbeProxyVolume);

		// Token: 0x02000202 RID: 514
		// (Invoke) Token: 0x06000A91 RID: 2705
		private delegate void Internal_DrawMeshInstancedIndirectGraphicsBuffer_InjectedDelegate(IntPtr mesh, int submeshIndex, IntPtr material, IntPtr bounds, IntPtr bufferWithArgs, int argsOffset, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer, IntPtr camera, UnityEngine.Rendering.LightProbeUsage lightProbeUsage, IntPtr lightProbeProxyVolume);

		// Token: 0x02000203 RID: 515
		// (Invoke) Token: 0x06000A93 RID: 2707
		private delegate void Internal_DrawProcedural_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, int vertexCount, int instanceCount, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000204 RID: 516
		// (Invoke) Token: 0x06000A95 RID: 2709
		private delegate void Internal_DrawProceduralIndexed_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, IntPtr indexBuffer, int indexCount, int instanceCount, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000205 RID: 517
		// (Invoke) Token: 0x06000A97 RID: 2711
		private delegate void Internal_DrawProceduralIndirect_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000206 RID: 518
		// (Invoke) Token: 0x06000A99 RID: 2713
		private delegate void Internal_DrawProceduralIndirectGraphicsBuffer_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, IntPtr bufferWithArgs, int argsOffset, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000207 RID: 519
		// (Invoke) Token: 0x06000A9B RID: 2715
		private delegate void Internal_DrawProceduralIndexedIndirect_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, IntPtr indexBuffer, IntPtr bufferWithArgs, int argsOffset, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000208 RID: 520
		// (Invoke) Token: 0x06000A9D RID: 2717
		private delegate void Internal_DrawProceduralIndexedIndirectGraphicsBuffer_InjectedDelegate(IntPtr material, IntPtr bounds, MeshTopology topology, IntPtr indexBuffer, IntPtr bufferWithArgs, int argsOffset, IntPtr camera, IntPtr properties, UnityEngine.Rendering.ShadowCastingMode castShadows, bool receiveShadows, int layer);

		// Token: 0x02000209 RID: 521
		// (Invoke) Token: 0x06000A9F RID: 2719
		private delegate void Blit5_InjectedDelegate(IntPtr source, IntPtr dest, IntPtr scale, IntPtr offset, int sourceDepthSlice, int destDepthSlice);
	}
}
