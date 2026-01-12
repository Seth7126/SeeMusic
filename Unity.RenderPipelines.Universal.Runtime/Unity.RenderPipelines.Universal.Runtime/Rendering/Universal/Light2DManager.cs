using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000038 RID: 56
	public static class Light2DManager : Object
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00011BC0 File Offset: 0x0000FDC0
		public unsafe static List<Light2D> lights
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723075, XrefRangeEnd = 723079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_get_lights_Public_Static_get_List_1_Light2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Light2D>>(intPtr3) : null;
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00011C08 File Offset: 0x0000FE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723079, XrefRangeEnd = 723102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterLight(Light2D light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_RegisterLight_Public_Static_Void_Light2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00011C54 File Offset: 0x0000FE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 723102, XrefRangeEnd = 723113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeregisterLight(Light2D light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_DeregisterLight_Public_Static_Void_Light2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 723129, RefRangeEnd = 723132, XrefRangeStart = 723113, XrefRangeEnd = 723129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ErrorIfDuplicateGlobalLight(Light2D light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_ErrorIfDuplicateGlobalLight_Public_Static_Void_Light2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00011CEC File Offset: 0x0000FEEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723150, RefRangeEnd = 723151, XrefRangeStart = 723132, XrefRangeEnd = 723150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetGlobalColor(int sortingLayerIndex, int blendStyleIndex, out Color color)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sortingLayerIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStyleIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_GetGlobalColor_Public_Static_Boolean_Int32_Int32_byref_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00011D68 File Offset: 0x0000FF68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 723170, RefRangeEnd = 723171, XrefRangeStart = 723151, XrefRangeEnd = 723170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ContainsDuplicateGlobalLight(int sortingLayerIndex, int blendStyleIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sortingLayerIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref blendStyleIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_ContainsDuplicateGlobalLight_Private_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00011DD0 File Offset: 0x0000FFD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 723184, RefRangeEnd = 723187, XrefRangeStart = 723171, XrefRangeEnd = 723184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<SortingLayer> GetCachedSortingLayer()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DManager.NativeMethodInfoPtr_GetCachedSortingLayer_Public_Static_Il2CppStructArray_1_SortingLayer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<SortingLayer>>(intPtr3) : null;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00011E18 File Offset: 0x00010018
		// Note: this type is marked as 'beforefieldinit'.
		static Light2DManager()
		{
			Il2CppClassPointerStore<Light2DManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Light2DManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr);
			Light2DManager.NativeFieldInfoPtr_s_SortingLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, "s_SortingLayers");
			Light2DManager.NativeFieldInfoPtr_field_Private_Static_List_1_Light2D_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, "<lights>k__BackingField");
			Light2DManager.NativeMethodInfoPtr_get_lights_Public_Static_get_List_1_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663670);
			Light2DManager.NativeMethodInfoPtr_RegisterLight_Public_Static_Void_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663671);
			Light2DManager.NativeMethodInfoPtr_DeregisterLight_Public_Static_Void_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663672);
			Light2DManager.NativeMethodInfoPtr_ErrorIfDuplicateGlobalLight_Public_Static_Void_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663673);
			Light2DManager.NativeMethodInfoPtr_GetGlobalColor_Public_Static_Boolean_Int32_Int32_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663674);
			Light2DManager.NativeMethodInfoPtr_ContainsDuplicateGlobalLight_Private_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663675);
			Light2DManager.NativeMethodInfoPtr_GetCachedSortingLayer_Public_Static_Il2CppStructArray_1_SortingLayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DManager>.NativeClassPtr, 100663676);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Light2DManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00011EFC File Offset: 0x000100FC
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00011F27 File Offset: 0x00010127
		public unsafe static Il2CppStructArray<SortingLayer> s_SortingLayers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Light2DManager.NativeFieldInfoPtr_s_SortingLayers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<SortingLayer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Light2DManager.NativeFieldInfoPtr_s_SortingLayers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00011F3C File Offset: 0x0001013C
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00011F67 File Offset: 0x00010167
		public unsafe static List<Light2D> field_Private_Static_List_1_Light2D_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Light2DManager.NativeFieldInfoPtr_field_Private_Static_List_1_Light2D_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Light2D>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Light2DManager.NativeFieldInfoPtr_field_Private_Static_List_1_Light2D_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_s_SortingLayers;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_List_1_Light2D_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_get_lights_Public_Static_get_List_1_Light2D_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_RegisterLight_Public_Static_Void_Light2D_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterLight_Public_Static_Void_Light2D_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_ErrorIfDuplicateGlobalLight_Public_Static_Void_Light2D_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_GetGlobalColor_Public_Static_Boolean_Int32_Int32_byref_Color_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_ContainsDuplicateGlobalLight_Private_Static_Boolean_Int32_Int32_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedSortingLayer_Public_Static_Il2CppStructArray_1_SortingLayer_0;
	}
}
