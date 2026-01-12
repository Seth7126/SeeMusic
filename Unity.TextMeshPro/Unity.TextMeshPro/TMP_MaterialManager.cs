using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200006C RID: 108
	public static class TMP_MaterialManager : global::Il2CppSystem.Object
	{
		// Token: 0x060008B7 RID: 2231 RVA: 0x00029794 File Offset: 0x00027994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913413, XrefRangeEnd = 913420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnPreRender()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_OnPreRender_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000297C8 File Offset: 0x000279C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913420, XrefRangeEnd = 913456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetStencilMaterial(Material baseMaterial, int stencilID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetStencilMaterial_Public_Static_Material_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002983C File Offset: 0x00027A3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 913487, RefRangeEnd = 913489, XrefRangeStart = 913456, XrefRangeEnd = 913487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseStencilMaterial(Material stencilMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stencilMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_ReleaseStencilMaterial_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00029888 File Offset: 0x00027A88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913489, XrefRangeEnd = 913513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetBaseMaterial(Material stencilMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stencilMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetBaseMaterial_Public_Static_Material_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x000298E8 File Offset: 0x00027AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913513, XrefRangeEnd = 913525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material SetStencil(Material material, int stencilID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_SetStencil_Public_Static_Material_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0002995C File Offset: 0x00027B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913525, XrefRangeEnd = 913555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddMaskingMaterial(Material baseMaterial, Material stencilMaterial, int stencilID)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stencilMaterial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_AddMaskingMaterial_Public_Static_Void_Material_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000299D4 File Offset: 0x00027BD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913555, XrefRangeEnd = 913579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveStencilMaterial(Material stencilMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stencilMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_RemoveStencilMaterial_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00029A20 File Offset: 0x00027C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913579, XrefRangeEnd = 913639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseBaseMaterial(Material baseMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_ReleaseBaseMaterial_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00029A6C File Offset: 0x00027C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913639, XrefRangeEnd = 913663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearMaterials()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_ClearMaterials_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00029AA0 File Offset: 0x00027CA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913663, XrefRangeEnd = 913729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetStencilID(GameObject obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetStencilID_Public_Static_Int32_GameObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00029AF8 File Offset: 0x00027CF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 913756, RefRangeEnd = 913758, XrefRangeStart = 913729, XrefRangeEnd = 913756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetMaterialForRendering(MaskableGraphic graphic, Material baseMaterial)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(graphic);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetMaterialForRendering_Public_Static_Material_MaskableGraphic_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00029B70 File Offset: 0x00027D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913758, XrefRangeEnd = 913783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform FindRootSortOverrideCanvas(Transform start)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_FindRootSortOverrideCanvas_Private_Static_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00029BD0 File Offset: 0x00027DD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 913821, RefRangeEnd = 913823, XrefRangeStart = 913783, XrefRangeEnd = 913821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetFallbackMaterial(TMP_FontAsset fontAsset, Material sourceMaterial, int atlasIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceMaterial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetFallbackMaterial_Internal_Static_Material_TMP_FontAsset_Material_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00029C5C File Offset: 0x00027E5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 913891, RefRangeEnd = 913895, XrefRangeStart = 913823, XrefRangeEnd = 913891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetFallbackMaterial(Material sourceMaterial, Material targetMaterial)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceMaterial);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_GetFallbackMaterial_Public_Static_Material_Material_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00029CD4 File Offset: 0x00027ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 913913, RefRangeEnd = 913915, XrefRangeStart = 913895, XrefRangeEnd = 913913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddFallbackMaterialReference(Material targetMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_AddFallbackMaterialReference_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00029D20 File Offset: 0x00027F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913915, XrefRangeEnd = 913938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveFallbackMaterialReference(Material targetMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_RemoveFallbackMaterialReference_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00029D6C File Offset: 0x00027F6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 913971, RefRangeEnd = 913972, XrefRangeStart = 913938, XrefRangeEnd = 913971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CleanupFallbackMaterials()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_CleanupFallbackMaterials_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00029DA0 File Offset: 0x00027FA0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 914000, RefRangeEnd = 914006, XrefRangeStart = 913972, XrefRangeEnd = 914000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseFallbackMaterial(Material fallbackMaterial)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fallbackMaterial);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_ReleaseFallbackMaterial_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00029DEC File Offset: 0x00027FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914006, XrefRangeEnd = 914044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyMaterialPresetProperties(Material source, Material destination)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.NativeMethodInfoPtr_CopyMaterialPresetProperties_Public_Static_Void_Material_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x00029E50 File Offset: 0x00028050
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_MaterialManager()
		{
			Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_MaterialManager");
			TMP_MaterialManager.NativeFieldInfoPtr_m_materialList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "m_materialList");
			TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "m_fallbackMaterials");
			TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterialLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "m_fallbackMaterialLookup");
			TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackCleanupList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "m_fallbackCleanupList");
			TMP_MaterialManager.NativeFieldInfoPtr_isFallbackListDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "isFallbackListDirty");
			TMP_MaterialManager.NativeMethodInfoPtr_OnPreRender_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664205);
			TMP_MaterialManager.NativeMethodInfoPtr_GetStencilMaterial_Public_Static_Material_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664206);
			TMP_MaterialManager.NativeMethodInfoPtr_ReleaseStencilMaterial_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664207);
			TMP_MaterialManager.NativeMethodInfoPtr_GetBaseMaterial_Public_Static_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664208);
			TMP_MaterialManager.NativeMethodInfoPtr_SetStencil_Public_Static_Material_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664209);
			TMP_MaterialManager.NativeMethodInfoPtr_AddMaskingMaterial_Public_Static_Void_Material_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664210);
			TMP_MaterialManager.NativeMethodInfoPtr_RemoveStencilMaterial_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664211);
			TMP_MaterialManager.NativeMethodInfoPtr_ReleaseBaseMaterial_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664212);
			TMP_MaterialManager.NativeMethodInfoPtr_ClearMaterials_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664213);
			TMP_MaterialManager.NativeMethodInfoPtr_GetStencilID_Public_Static_Int32_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664214);
			TMP_MaterialManager.NativeMethodInfoPtr_GetMaterialForRendering_Public_Static_Material_MaskableGraphic_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664215);
			TMP_MaterialManager.NativeMethodInfoPtr_FindRootSortOverrideCanvas_Private_Static_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664216);
			TMP_MaterialManager.NativeMethodInfoPtr_GetFallbackMaterial_Internal_Static_Material_TMP_FontAsset_Material_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664217);
			TMP_MaterialManager.NativeMethodInfoPtr_GetFallbackMaterial_Public_Static_Material_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664218);
			TMP_MaterialManager.NativeMethodInfoPtr_AddFallbackMaterialReference_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664219);
			TMP_MaterialManager.NativeMethodInfoPtr_RemoveFallbackMaterialReference_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664220);
			TMP_MaterialManager.NativeMethodInfoPtr_CleanupFallbackMaterials_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664221);
			TMP_MaterialManager.NativeMethodInfoPtr_ReleaseFallbackMaterial_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664222);
			TMP_MaterialManager.NativeMethodInfoPtr_CopyMaterialPresetProperties_Public_Static_Void_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, 100664223);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_MaterialManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x0002A058 File Offset: 0x00028258
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0002A083 File Offset: 0x00028283
		public unsafe static List<TMP_MaterialManager.MaskingMaterial> m_materialList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_MaterialManager.NativeFieldInfoPtr_m_materialList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_MaterialManager.MaskingMaterial>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MaterialManager.NativeFieldInfoPtr_m_materialList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x0002A098 File Offset: 0x00028298
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x0002A0C3 File Offset: 0x000282C3
		public unsafe static Dictionary<long, TMP_MaterialManager.FallbackMaterial> m_fallbackMaterials
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterials, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<long, TMP_MaterialManager.FallbackMaterial>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterials, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0002A0D8 File Offset: 0x000282D8
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x0002A103 File Offset: 0x00028303
		public unsafe static Dictionary<int, long> m_fallbackMaterialLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterialLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, long>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackMaterialLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0002A118 File Offset: 0x00028318
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x0002A143 File Offset: 0x00028343
		public unsafe static List<TMP_MaterialManager.FallbackMaterial> m_fallbackCleanupList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackCleanupList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_MaterialManager.FallbackMaterial>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MaterialManager.NativeFieldInfoPtr_m_fallbackCleanupList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0002A158 File Offset: 0x00028358
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x0002A176 File Offset: 0x00028376
		public unsafe static bool isFallbackListDirty
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TMP_MaterialManager.NativeFieldInfoPtr_isFallbackListDirty, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_MaterialManager.NativeFieldInfoPtr_isFallbackListDirty, (void*)(&value));
			}
		}

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeFieldInfoPtr_m_materialList;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeFieldInfoPtr_m_fallbackMaterials;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeFieldInfoPtr_m_fallbackMaterialLookup;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeFieldInfoPtr_m_fallbackCleanupList;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeFieldInfoPtr_isFallbackListDirty;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_OnPreRender_Private_Static_Void_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_GetStencilMaterial_Public_Static_Material_Material_Int32_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseStencilMaterial_Public_Static_Void_Material_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseMaterial_Public_Static_Material_Material_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_SetStencil_Public_Static_Material_Material_Int32_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_AddMaskingMaterial_Public_Static_Void_Material_Material_Int32_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_RemoveStencilMaterial_Public_Static_Void_Material_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseBaseMaterial_Public_Static_Void_Material_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_ClearMaterials_Public_Static_Void_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_GetStencilID_Public_Static_Int32_GameObject_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_GetMaterialForRendering_Public_Static_Material_MaskableGraphic_Material_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_FindRootSortOverrideCanvas_Private_Static_Transform_Transform_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_GetFallbackMaterial_Internal_Static_Material_TMP_FontAsset_Material_Int32_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_GetFallbackMaterial_Public_Static_Material_Material_Material_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_AddFallbackMaterialReference_Public_Static_Void_Material_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFallbackMaterialReference_Public_Static_Void_Material_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_CleanupFallbackMaterials_Public_Static_Void_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFallbackMaterial_Public_Static_Void_Material_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_CopyMaterialPresetProperties_Public_Static_Void_Material_Material_0;

		// Token: 0x0200006D RID: 109
		public class FallbackMaterial : global::Il2CppSystem.Object
		{
			// Token: 0x060008D6 RID: 2262 RVA: 0x0002A188 File Offset: 0x00028388
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FallbackMaterial()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.FallbackMaterial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x0002A1D4 File Offset: 0x000283D4
			// Note: this type is marked as 'beforefieldinit'.
			static FallbackMaterial()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "FallbackMaterial");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr);
				TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, "fallbackID");
				TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, "sourceMaterial");
				TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterialCRC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, "sourceMaterialCRC");
				TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, "fallbackMaterial");
				TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, "count");
				TMP_MaterialManager.FallbackMaterial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.FallbackMaterial>.NativeClassPtr, 100664224);
			}

			// Token: 0x060008D8 RID: 2264 RVA: 0x00002240 File Offset: 0x00000440
			public FallbackMaterial(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002FD RID: 765
			// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0002A278 File Offset: 0x00028478
			// (set) Token: 0x060008DA RID: 2266 RVA: 0x0002A2A0 File Offset: 0x000284A0
			public unsafe long fallbackID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackID)) = value;
				}
			}

			// Token: 0x170002FE RID: 766
			// (get) Token: 0x060008DB RID: 2267 RVA: 0x0002A2C4 File Offset: 0x000284C4
			// (set) Token: 0x060008DC RID: 2268 RVA: 0x0002A2F8 File Offset: 0x000284F8
			public unsafe Material sourceMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FF RID: 767
			// (get) Token: 0x060008DD RID: 2269 RVA: 0x0002A320 File Offset: 0x00028520
			// (set) Token: 0x060008DE RID: 2270 RVA: 0x0002A348 File Offset: 0x00028548
			public unsafe int sourceMaterialCRC
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterialCRC);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_sourceMaterialCRC)) = value;
				}
			}

			// Token: 0x17000300 RID: 768
			// (get) Token: 0x060008DF RID: 2271 RVA: 0x0002A36C File Offset: 0x0002856C
			// (set) Token: 0x060008E0 RID: 2272 RVA: 0x0002A3A0 File Offset: 0x000285A0
			public unsafe Material fallbackMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_fallbackMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000301 RID: 769
			// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0002A3C8 File Offset: 0x000285C8
			// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0002A3F0 File Offset: 0x000285F0
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.FallbackMaterial.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x040006B6 RID: 1718
			private static readonly IntPtr NativeFieldInfoPtr_fallbackID;

			// Token: 0x040006B7 RID: 1719
			private static readonly IntPtr NativeFieldInfoPtr_sourceMaterial;

			// Token: 0x040006B8 RID: 1720
			private static readonly IntPtr NativeFieldInfoPtr_sourceMaterialCRC;

			// Token: 0x040006B9 RID: 1721
			private static readonly IntPtr NativeFieldInfoPtr_fallbackMaterial;

			// Token: 0x040006BA RID: 1722
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x040006BB RID: 1723
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200006E RID: 110
		public class MaskingMaterial : global::Il2CppSystem.Object
		{
			// Token: 0x060008E3 RID: 2275 RVA: 0x0002A414 File Offset: 0x00028614
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaskingMaterial()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.MaskingMaterial.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008E4 RID: 2276 RVA: 0x0002A460 File Offset: 0x00028660
			// Note: this type is marked as 'beforefieldinit'.
			static MaskingMaterial()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "MaskingMaterial");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr);
				TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_baseMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr, "baseMaterial");
				TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr, "stencilMaterial");
				TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr, "count");
				TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr, "stencilID");
				TMP_MaterialManager.MaskingMaterial.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.MaskingMaterial>.NativeClassPtr, 100664225);
			}

			// Token: 0x060008E5 RID: 2277 RVA: 0x00002240 File Offset: 0x00000440
			public MaskingMaterial(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000302 RID: 770
			// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0002A4F0 File Offset: 0x000286F0
			// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0002A524 File Offset: 0x00028724
			public unsafe Material baseMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_baseMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_baseMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000303 RID: 771
			// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0002A54C File Offset: 0x0002874C
			// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0002A580 File Offset: 0x00028780
			public unsafe Material stencilMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000304 RID: 772
			// (get) Token: 0x060008EA RID: 2282 RVA: 0x0002A5A8 File Offset: 0x000287A8
			// (set) Token: 0x060008EB RID: 2283 RVA: 0x0002A5D0 File Offset: 0x000287D0
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17000305 RID: 773
			// (get) Token: 0x060008EC RID: 2284 RVA: 0x0002A5F4 File Offset: 0x000287F4
			// (set) Token: 0x060008ED RID: 2285 RVA: 0x0002A61C File Offset: 0x0002881C
			public unsafe int stencilID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.MaskingMaterial.NativeFieldInfoPtr_stencilID)) = value;
				}
			}

			// Token: 0x040006BC RID: 1724
			private static readonly IntPtr NativeFieldInfoPtr_baseMaterial;

			// Token: 0x040006BD RID: 1725
			private static readonly IntPtr NativeFieldInfoPtr_stencilMaterial;

			// Token: 0x040006BE RID: 1726
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x040006BF RID: 1727
			private static readonly IntPtr NativeFieldInfoPtr_stencilID;

			// Token: 0x040006C0 RID: 1728
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200006F RID: 111
		[ObfuscatedName("TMPro.TMP_MaterialManager/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0 : global::Il2CppSystem.Object
		{
			// Token: 0x060008EE RID: 2286 RVA: 0x0002A640 File Offset: 0x00028840
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008EF RID: 2287 RVA: 0x0002A68C File Offset: 0x0002888C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913377, XrefRangeEnd = 913398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetBaseMaterial_b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeMethodInfoPtr__GetBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008F0 RID: 2288 RVA: 0x0002A6F4 File Offset: 0x000288F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeFieldInfoPtr_stencilMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr, "stencilMaterial");
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr, 100664226);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeMethodInfoPtr__GetBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0>.NativeClassPtr, 100664227);
			}

			// Token: 0x060008F1 RID: 2289 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000306 RID: 774
			// (get) Token: 0x060008F2 RID: 2290 RVA: 0x0002A75C File Offset: 0x0002895C
			// (set) Token: 0x060008F3 RID: 2291 RVA: 0x0002A790 File Offset: 0x00028990
			public unsafe Material stencilMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeFieldInfoPtr_stencilMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa0.NativeFieldInfoPtr_stencilMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006C1 RID: 1729
			private static readonly IntPtr NativeFieldInfoPtr_stencilMaterial;

			// Token: 0x040006C2 RID: 1730
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006C3 RID: 1731
			private static readonly IntPtr NativeMethodInfoPtr__GetBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0;
		}

		// Token: 0x02000070 RID: 112
		[ObfuscatedName("TMPro.TMP_MaterialManager/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1 : global::Il2CppSystem.Object
		{
			// Token: 0x060008F4 RID: 2292 RVA: 0x0002A7B8 File Offset: 0x000289B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F5 RID: 2293 RVA: 0x0002A804 File Offset: 0x00028A04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913398, XrefRangeEnd = 913403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddMaskingMaterial_b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeMethodInfoPtr__AddMaskingMaterial_b__0_Internal_Boolean_MaskingMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008F6 RID: 2294 RVA: 0x0002A86C File Offset: 0x00028A6C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeFieldInfoPtr_stencilMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr, "stencilMaterial");
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr, 100664228);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeMethodInfoPtr__AddMaskingMaterial_b__0_Internal_Boolean_MaskingMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1>.NativeClassPtr, 100664229);
			}

			// Token: 0x060008F7 RID: 2295 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000307 RID: 775
			// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0002A8D4 File Offset: 0x00028AD4
			// (set) Token: 0x060008F9 RID: 2297 RVA: 0x0002A908 File Offset: 0x00028B08
			public unsafe Material stencilMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeFieldInfoPtr_stencilMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa1.NativeFieldInfoPtr_stencilMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006C4 RID: 1732
			private static readonly IntPtr NativeFieldInfoPtr_stencilMaterial;

			// Token: 0x040006C5 RID: 1733
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006C6 RID: 1734
			private static readonly IntPtr NativeMethodInfoPtr__AddMaskingMaterial_b__0_Internal_Boolean_MaskingMaterial_0;
		}

		// Token: 0x02000071 RID: 113
		[ObfuscatedName("TMPro.TMP_MaterialManager/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2 : global::Il2CppSystem.Object
		{
			// Token: 0x060008FA RID: 2298 RVA: 0x0002A930 File Offset: 0x00028B30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008FB RID: 2299 RVA: 0x0002A97C File Offset: 0x00028B7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913403, XrefRangeEnd = 913408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RemoveStencilMaterial_b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeMethodInfoPtr__RemoveStencilMaterial_b__0_Internal_Boolean_MaskingMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008FC RID: 2300 RVA: 0x0002A9E4 File Offset: 0x00028BE4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeFieldInfoPtr_stencilMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr, "stencilMaterial");
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr, 100664230);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeMethodInfoPtr__RemoveStencilMaterial_b__0_Internal_Boolean_MaskingMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2>.NativeClassPtr, 100664231);
			}

			// Token: 0x060008FD RID: 2301 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000308 RID: 776
			// (get) Token: 0x060008FE RID: 2302 RVA: 0x0002AA4C File Offset: 0x00028C4C
			// (set) Token: 0x060008FF RID: 2303 RVA: 0x0002AA80 File Offset: 0x00028C80
			public unsafe Material stencilMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeFieldInfoPtr_stencilMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMastVoBoitMa2.NativeFieldInfoPtr_stencilMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006C7 RID: 1735
			private static readonly IntPtr NativeFieldInfoPtr_stencilMaterial;

			// Token: 0x040006C8 RID: 1736
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006C9 RID: 1737
			private static readonly IntPtr NativeMethodInfoPtr__RemoveStencilMaterial_b__0_Internal_Boolean_MaskingMaterial_0;
		}

		// Token: 0x02000072 RID: 114
		[ObfuscatedName("TMPro.TMP_MaterialManager/<>c__DisplayClass13_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMabaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000900 RID: 2304 RVA: 0x0002AAA8 File Offset: 0x00028CA8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMabaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000901 RID: 2305 RVA: 0x0002AAF4 File Offset: 0x00028CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 913408, XrefRangeEnd = 913413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ReleaseBaseMaterial_b__0(TMP_MaterialManager.MaskingMaterial item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeMethodInfoPtr__ReleaseBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000902 RID: 2306 RVA: 0x0002AB5C File Offset: 0x00028D5C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMabaUnique()
			{
				Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_MaterialManager>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeFieldInfoPtr_baseMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr, "baseMaterial");
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr, 100664232);
				TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeMethodInfoPtr__ReleaseBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique>.NativeClassPtr, 100664233);
			}

			// Token: 0x06000903 RID: 2307 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedMabaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000309 RID: 777
			// (get) Token: 0x06000904 RID: 2308 RVA: 0x0002ABC4 File Offset: 0x00028DC4
			// (set) Token: 0x06000905 RID: 2309 RVA: 0x0002ABF8 File Offset: 0x00028DF8
			public unsafe Material baseMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeFieldInfoPtr_baseMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_MaterialManager.ObjectCompilerGeneratedNPrivateSealedMabaUnique.NativeFieldInfoPtr_baseMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006CA RID: 1738
			private static readonly IntPtr NativeFieldInfoPtr_baseMaterial;

			// Token: 0x040006CB RID: 1739
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006CC RID: 1740
			private static readonly IntPtr NativeMethodInfoPtr__ReleaseBaseMaterial_b__0_Internal_Boolean_MaskingMaterial_0;
		}
	}
}
