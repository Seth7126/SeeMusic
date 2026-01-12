using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000043 RID: 67
	public static class LayerUtility : Object
	{
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00013BE4 File Offset: 0x00011DE4
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00013C28 File Offset: 0x00011E28
		public unsafe static uint maxTextureCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724056, XrefRangeEnd = 724058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724058, XrefRangeEnd = 724060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00013C70 File Offset: 0x00011E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724060, XrefRangeEnd = 724062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeBudget(uint maxTextureCount)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxTextureCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00013CB8 File Offset: 0x00011EB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724081, RefRangeEnd = 724083, XrefRangeStart = 724062, XrefRangeEnd = 724081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanBatchLightsInLayer(int layerIndex1, int layerIndex2, Il2CppStructArray<SortingLayer> sortingLayers, ILight2DCullResult lightCullResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerIndex1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortingLayers);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightCullResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_CanBatchLightsInLayer_Private_Static_Boolean_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00013D50 File Offset: 0x00011F50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724083, XrefRangeEnd = 724085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindUpperBoundInBatch(int startLayerIndex, Il2CppStructArray<SortingLayer> sortingLayers, ILight2DCullResult lightCullResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startLayerIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortingLayers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lightCullResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_FindUpperBoundInBatch_Private_Static_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00013DD4 File Offset: 0x00011FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724085, XrefRangeEnd = 724097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeBatchInfos(Il2CppStructArray<SortingLayer> cachedSortingLayers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedSortingLayers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_InitializeBatchInfos_Private_Static_Void_Il2CppStructArray_1_SortingLayer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00013E20 File Offset: 0x00012020
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 724128, RefRangeEnd = 724129, XrefRangeStart = 724097, XrefRangeEnd = 724128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<LayerBatch> CalculateBatches(ILight2DCullResult lightCullResult, out int batchCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lightCullResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &batchCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerUtility.NativeMethodInfoPtr_CalculateBatches_Public_Static_Il2CppStructArray_1_LayerBatch_ILight2DCullResult_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<LayerBatch>>(intPtr3) : null;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00013E94 File Offset: 0x00012094
		// Note: this type is marked as 'beforefieldinit'.
		static LayerUtility()
		{
			Il2CppClassPointerStore<LayerUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LayerUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr);
			LayerUtility.NativeFieldInfoPtr_s_LayerBatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, "s_LayerBatches");
			LayerUtility.NativeFieldInfoPtr_field_Private_Static_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, "<maxTextureCount>k__BackingField");
			LayerUtility.NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663714);
			LayerUtility.NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663715);
			LayerUtility.NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663716);
			LayerUtility.NativeMethodInfoPtr_CanBatchLightsInLayer_Private_Static_Boolean_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663717);
			LayerUtility.NativeMethodInfoPtr_FindUpperBoundInBatch_Private_Static_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663718);
			LayerUtility.NativeMethodInfoPtr_InitializeBatchInfos_Private_Static_Void_Il2CppStructArray_1_SortingLayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663719);
			LayerUtility.NativeMethodInfoPtr_CalculateBatches_Public_Static_Il2CppStructArray_1_LayerBatch_ILight2DCullResult_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerUtility>.NativeClassPtr, 100663720);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public LayerUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00013F78 File Offset: 0x00012178
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00013FA3 File Offset: 0x000121A3
		public unsafe static Il2CppStructArray<LayerBatch> s_LayerBatches
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LayerUtility.NativeFieldInfoPtr_s_LayerBatches, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<LayerBatch>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LayerUtility.NativeFieldInfoPtr_s_LayerBatches, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00013FB8 File Offset: 0x000121B8
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00013FD6 File Offset: 0x000121D6
		public unsafe static uint field_Private_Static_UInt32_0
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(LayerUtility.NativeFieldInfoPtr_field_Private_Static_UInt32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LayerUtility.NativeFieldInfoPtr_field_Private_Static_UInt32_0, (void*)(&value));
			}
		}

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeFieldInfoPtr_s_LayerBatches;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_UInt32_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_get_maxTextureCount_Public_Static_get_UInt32_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_set_maxTextureCount_Private_Static_set_Void_UInt32_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_InitializeBudget_Public_Static_Void_UInt32_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_CanBatchLightsInLayer_Private_Static_Boolean_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_FindUpperBoundInBatch_Private_Static_Int32_Int32_Il2CppStructArray_1_SortingLayer_ILight2DCullResult_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_InitializeBatchInfos_Private_Static_Void_Il2CppStructArray_1_SortingLayer_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_CalculateBatches_Public_Static_Il2CppStructArray_1_LayerBatch_ILight2DCullResult_byref_Int32_0;
	}
}
