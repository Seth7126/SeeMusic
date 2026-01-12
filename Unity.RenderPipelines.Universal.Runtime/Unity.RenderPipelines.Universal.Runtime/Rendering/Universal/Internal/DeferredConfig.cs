using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001A1 RID: 417
	public static class DeferredConfig : Object
	{
		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001994 RID: 6548 RVA: 0x00070384 File Offset: 0x0006E584
		// (set) Token: 0x06001995 RID: 6549 RVA: 0x000703C8 File Offset: 0x0006E5C8
		public unsafe static bool IsOpenGL
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741443, XrefRangeEnd = 741445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_IsOpenGL_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741445, XrefRangeEnd = 741447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_set_IsOpenGL_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001996 RID: 6550 RVA: 0x00070410 File Offset: 0x0006E610
		// (set) Token: 0x06001997 RID: 6551 RVA: 0x00070454 File Offset: 0x0006E654
		public unsafe static bool IsDX10
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741447, XrefRangeEnd = 741449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_IsDX10_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741449, XrefRangeEnd = 741451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_set_IsDX10_Internal_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001998 RID: 6552 RVA: 0x0007049C File Offset: 0x0006E69C
		public unsafe static bool UseCBufferForDepthRange
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 741453, RefRangeEnd = 741458, XrefRangeStart = 741451, XrefRangeEnd = 741453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForDepthRange_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001999 RID: 6553 RVA: 0x000704E0 File Offset: 0x0006E6E0
		public unsafe static bool UseCBufferForTileList
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 741453, RefRangeEnd = 741458, XrefRangeStart = 741453, XrefRangeEnd = 741458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForTileList_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x00070524 File Offset: 0x0006E724
		public unsafe static bool UseCBufferForLightData
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForLightData_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x00070568 File Offset: 0x0006E768
		public unsafe static bool UseCBufferForLightList
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 741453, RefRangeEnd = 741458, XrefRangeStart = 741453, XrefRangeEnd = 741458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForLightList_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x000705AC File Offset: 0x0006E7AC
		// Note: this type is marked as 'beforefieldinit'.
		static DeferredConfig()
		{
			Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DeferredConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr);
			DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "<IsOpenGL>k__BackingField");
			DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "<IsDX10>k__BackingField");
			DeferredConfig.NativeFieldInfoPtr_kPreferredCBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kPreferredCBufferSize");
			DeferredConfig.NativeFieldInfoPtr_kPreferredStructuredBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kPreferredStructuredBufferSize");
			DeferredConfig.NativeFieldInfoPtr_kTilePixelWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kTilePixelWidth");
			DeferredConfig.NativeFieldInfoPtr_kTilePixelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kTilePixelHeight");
			DeferredConfig.NativeFieldInfoPtr_kTilerDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kTilerDepth");
			DeferredConfig.NativeFieldInfoPtr_kTilerSubdivisions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kTilerSubdivisions");
			DeferredConfig.NativeFieldInfoPtr_kAvgLightPerTile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kAvgLightPerTile");
			DeferredConfig.NativeFieldInfoPtr_kTileDepthInfoIntermediateLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kTileDepthInfoIntermediateLevel");
			DeferredConfig.NativeFieldInfoPtr_kHasNativeQuadSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, "kHasNativeQuadSupport");
			DeferredConfig.NativeMethodInfoPtr_get_IsOpenGL_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665567);
			DeferredConfig.NativeMethodInfoPtr_set_IsOpenGL_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665568);
			DeferredConfig.NativeMethodInfoPtr_get_IsDX10_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665569);
			DeferredConfig.NativeMethodInfoPtr_set_IsDX10_Internal_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665570);
			DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForDepthRange_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665571);
			DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForTileList_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665572);
			DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForLightData_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665573);
			DeferredConfig.NativeMethodInfoPtr_get_UseCBufferForLightList_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredConfig>.NativeClassPtr, 100665574);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DeferredConfig(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x00070758 File Offset: 0x0006E958
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x00070776 File Offset: 0x0006E976
		public unsafe static bool field_Private_Static_Boolean_0
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_0, (void*)(&value));
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x00070788 File Offset: 0x0006E988
		// (set) Token: 0x060019A1 RID: 6561 RVA: 0x000707A6 File Offset: 0x0006E9A6
		public unsafe static bool field_Private_Static_Boolean_1
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_1, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_field_Private_Static_Boolean_1, (void*)(&value));
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060019A2 RID: 6562 RVA: 0x000707B8 File Offset: 0x0006E9B8
		// (set) Token: 0x060019A3 RID: 6563 RVA: 0x000707D6 File Offset: 0x0006E9D6
		public unsafe static int kPreferredCBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kPreferredCBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kPreferredCBufferSize, (void*)(&value));
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x000707E8 File Offset: 0x0006E9E8
		// (set) Token: 0x060019A5 RID: 6565 RVA: 0x00070806 File Offset: 0x0006EA06
		public unsafe static int kPreferredStructuredBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kPreferredStructuredBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kPreferredStructuredBufferSize, (void*)(&value));
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x00070818 File Offset: 0x0006EA18
		// (set) Token: 0x060019A7 RID: 6567 RVA: 0x00070836 File Offset: 0x0006EA36
		public unsafe static int kTilePixelWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kTilePixelWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kTilePixelWidth, (void*)(&value));
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x00070848 File Offset: 0x0006EA48
		// (set) Token: 0x060019A9 RID: 6569 RVA: 0x00070866 File Offset: 0x0006EA66
		public unsafe static int kTilePixelHeight
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kTilePixelHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kTilePixelHeight, (void*)(&value));
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x00070878 File Offset: 0x0006EA78
		// (set) Token: 0x060019AB RID: 6571 RVA: 0x00070896 File Offset: 0x0006EA96
		public unsafe static int kTilerDepth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kTilerDepth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kTilerDepth, (void*)(&value));
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x000708A8 File Offset: 0x0006EAA8
		// (set) Token: 0x060019AD RID: 6573 RVA: 0x000708C6 File Offset: 0x0006EAC6
		public unsafe static int kTilerSubdivisions
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kTilerSubdivisions, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kTilerSubdivisions, (void*)(&value));
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x000708D8 File Offset: 0x0006EAD8
		// (set) Token: 0x060019AF RID: 6575 RVA: 0x000708F6 File Offset: 0x0006EAF6
		public unsafe static int kAvgLightPerTile
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kAvgLightPerTile, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kAvgLightPerTile, (void*)(&value));
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060019B0 RID: 6576 RVA: 0x00070908 File Offset: 0x0006EB08
		// (set) Token: 0x060019B1 RID: 6577 RVA: 0x00070926 File Offset: 0x0006EB26
		public unsafe static int kTileDepthInfoIntermediateLevel
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kTileDepthInfoIntermediateLevel, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kTileDepthInfoIntermediateLevel, (void*)(&value));
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x00070938 File Offset: 0x0006EB38
		// (set) Token: 0x060019B3 RID: 6579 RVA: 0x00070956 File Offset: 0x0006EB56
		public unsafe static bool kHasNativeQuadSupport
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DeferredConfig.NativeFieldInfoPtr_kHasNativeQuadSupport, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredConfig.NativeFieldInfoPtr_kHasNativeQuadSupport, (void*)(&value));
			}
		}

		// Token: 0x04001234 RID: 4660
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_0;

		// Token: 0x04001235 RID: 4661
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Boolean_1;

		// Token: 0x04001236 RID: 4662
		private static readonly IntPtr NativeFieldInfoPtr_kPreferredCBufferSize;

		// Token: 0x04001237 RID: 4663
		private static readonly IntPtr NativeFieldInfoPtr_kPreferredStructuredBufferSize;

		// Token: 0x04001238 RID: 4664
		private static readonly IntPtr NativeFieldInfoPtr_kTilePixelWidth;

		// Token: 0x04001239 RID: 4665
		private static readonly IntPtr NativeFieldInfoPtr_kTilePixelHeight;

		// Token: 0x0400123A RID: 4666
		private static readonly IntPtr NativeFieldInfoPtr_kTilerDepth;

		// Token: 0x0400123B RID: 4667
		private static readonly IntPtr NativeFieldInfoPtr_kTilerSubdivisions;

		// Token: 0x0400123C RID: 4668
		private static readonly IntPtr NativeFieldInfoPtr_kAvgLightPerTile;

		// Token: 0x0400123D RID: 4669
		private static readonly IntPtr NativeFieldInfoPtr_kTileDepthInfoIntermediateLevel;

		// Token: 0x0400123E RID: 4670
		private static readonly IntPtr NativeFieldInfoPtr_kHasNativeQuadSupport;

		// Token: 0x0400123F RID: 4671
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOpenGL_Internal_Static_get_Boolean_0;

		// Token: 0x04001240 RID: 4672
		private static readonly IntPtr NativeMethodInfoPtr_set_IsOpenGL_Internal_Static_set_Void_Boolean_0;

		// Token: 0x04001241 RID: 4673
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDX10_Internal_Static_get_Boolean_0;

		// Token: 0x04001242 RID: 4674
		private static readonly IntPtr NativeMethodInfoPtr_set_IsDX10_Internal_Static_set_Void_Boolean_0;

		// Token: 0x04001243 RID: 4675
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCBufferForDepthRange_Internal_Static_get_Boolean_0;

		// Token: 0x04001244 RID: 4676
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCBufferForTileList_Internal_Static_get_Boolean_0;

		// Token: 0x04001245 RID: 4677
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCBufferForLightData_Internal_Static_get_Boolean_0;

		// Token: 0x04001246 RID: 4678
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCBufferForLightList_Internal_Static_get_Boolean_0;
	}
}
