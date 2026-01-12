using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000902 RID: 2306
	public class SupportedRenderingFeatures : Object
	{
		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x0009DF28 File Offset: 0x0009C128
		// (set) Token: 0x0600309C RID: 12444 RVA: 0x0009DF70 File Offset: 0x0009C170
		public unsafe static SupportedRenderingFeatures active
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 844882, RefRangeEnd = 844903, XrefRangeStart = 844868, XrefRangeEnd = 844882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_active_Public_Static_get_SupportedRenderingFeatures_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SupportedRenderingFeatures>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844909, RefRangeEnd = 844910, XrefRangeStart = 844903, XrefRangeEnd = 844909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_set_active_Public_Static_set_Void_SupportedRenderingFeatures_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x0009DFBC File Offset: 0x0009C1BC
		// (set) Token: 0x060030EF RID: 12527 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe SupportedRenderingFeatures.LightmapMixedBakeModes defaultMixedLightingModes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_defaultMixedLightingModes_Public_get_LightmapMixedBakeModes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x0600309E RID: 12446 RVA: 0x0009E00C File Offset: 0x0009C20C
		// (set) Token: 0x060030F0 RID: 12528 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe SupportedRenderingFeatures.LightmapMixedBakeModes mixedLightingModes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_mixedLightingModes_Public_get_LightmapMixedBakeModes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x0009E05C File Offset: 0x0009C25C
		// (set) Token: 0x060030F1 RID: 12529 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe LightmapBakeType lightmapBakeTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_lightmapBakeTypes_Public_get_LightmapBakeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060030A0 RID: 12448 RVA: 0x0009E0AC File Offset: 0x0009C2AC
		// (set) Token: 0x060030F2 RID: 12530 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe LightmapsMode lightmapsModes
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_lightmapsModes_Public_get_LightmapsMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x0009E0FC File Offset: 0x0009C2FC
		// (set) Token: 0x060030F3 RID: 12531 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe bool enlightenLightmapper
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_enlightenLightmapper_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060030A2 RID: 12450 RVA: 0x0009E14C File Offset: 0x0009C34C
		// (set) Token: 0x060030F4 RID: 12532 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe bool enlighten
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_enlighten_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030A3 RID: 12451 RVA: 0x0009E19C File Offset: 0x0009C39C
		public unsafe bool motionVectors
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_set_motionVectors_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060030A4 RID: 12452 RVA: 0x0009E1F0 File Offset: 0x0009C3F0
		// (set) Token: 0x06003100 RID: 12544 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe bool rendersUIOverlay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_rendersUIOverlay_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x0009E240 File Offset: 0x0009C440
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe bool autoAmbientProbeBaking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_autoAmbientProbeBaking_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060030A6 RID: 12454 RVA: 0x0009E290 File Offset: 0x0009C490
		// (set) Token: 0x06003114 RID: 12564 RVA: 0x0000386C File Offset: 0x00001A6C
		public unsafe bool autoDefaultReflectionProbeBaking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_get_autoDefaultReflectionProbeBaking_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x0009E2E0 File Offset: 0x0009C4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844910, XrefRangeEnd = 844923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fallbackModePtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_FallbackMixedLightingModeByRef_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x0009E328 File Offset: 0x0009C528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844923, XrefRangeEnd = 844944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mixedMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsMixedLightingModeSupported_Internal_Static_Boolean_MixedLightingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x0009E37C File Offset: 0x0009C57C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844944, XrefRangeEnd = 844952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mixedMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSupportedPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsMixedLightingModeSupportedByRef_Internal_Static_Void_MixedLightingMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x0009E3D4 File Offset: 0x0009C5D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 844969, RefRangeEnd = 844973, XrefRangeStart = 844952, XrefRangeEnd = 844969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bakeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapBakeTypeSupported_Internal_Static_Boolean_LightmapBakeType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x0009E428 File Offset: 0x0009C628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844973, XrefRangeEnd = 844987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bakeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSupportedPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapBakeTypeSupportedByRef_Internal_Static_Void_LightmapBakeType_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x0009E480 File Offset: 0x0009C680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844987, XrefRangeEnd = 844992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSupportedPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapsModeSupportedByRef_Internal_Static_Void_LightmapsMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x0009E4D8 File Offset: 0x0009C6D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844992, XrefRangeEnd = 844994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightmapper;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSupportedPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapperSupportedByRef_Internal_Static_Void_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x0009E530 File Offset: 0x0009C730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844994, XrefRangeEnd = 844999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsUIOverlayRenderedBySRP(IntPtr isSupportedPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isSupportedPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsUIOverlayRenderedBySRP_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x0009E578 File Offset: 0x0009C778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844999, XrefRangeEnd = 845004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsAutoAmbientProbeBakingSupported(IntPtr isSupportedPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isSupportedPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsAutoAmbientProbeBakingSupported_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x0009E5C0 File Offset: 0x0009C7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845004, XrefRangeEnd = 845009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsAutoDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isSupportedPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_IsAutoDefaultReflectionProbeBakingSupported_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x0009E608 File Offset: 0x0009C808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845009, XrefRangeEnd = 845010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FallbackLightmapperByRef(IntPtr lightmapperPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightmapperPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr_FallbackLightmapperByRef_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x0009E650 File Offset: 0x0009C850
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 845015, RefRangeEnd = 845018, XrefRangeStart = 845010, XrefRangeEnd = 845015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SupportedRenderingFeatures()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SupportedRenderingFeatures.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x0009E69C File Offset: 0x0009C89C
		// Note: this type is marked as 'beforefieldinit'.
		static SupportedRenderingFeatures()
		{
			Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SupportedRenderingFeatures");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr);
			SupportedRenderingFeatures.NativeFieldInfoPtr_s_Active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "s_Active");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_ReflectionProbeModes_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<reflectionProbeModes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<defaultMixedLightingModes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<mixedLightingModes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapBakeType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<lightmapBakeTypes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapsMode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<lightmapsModes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<enlightenLightmapper>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<enlighten>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<lightProbeProxyVolumes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<motionVectors>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<receiveShadows>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<reflectionProbes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<reflectionProbesBlendDistance>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<rendererPriority>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<rendersUIOverlay>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesEnvironmentLighting>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesFog>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesRealtimeReflectionProbes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesOtherLightingSettings>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<editableMaterialRenderQueue>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesLODBias>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesMaximumLODLevel>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<rendererProbes>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<particleSystemInstancing>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<autoAmbientProbeBaking>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<autoDefaultReflectionProbeBaking>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overridesShadowmask>k__BackingField");
			SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, "<overrideShadowmaskMessage>k__BackingField");
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_active_Public_Static_get_SupportedRenderingFeatures_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666920);
			SupportedRenderingFeatures.NativeMethodInfoPtr_set_active_Public_Static_set_Void_SupportedRenderingFeatures_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666921);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_defaultMixedLightingModes_Public_get_LightmapMixedBakeModes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666922);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_mixedLightingModes_Public_get_LightmapMixedBakeModes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666923);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_lightmapBakeTypes_Public_get_LightmapBakeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666924);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_lightmapsModes_Public_get_LightmapsMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666925);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_enlightenLightmapper_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666926);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_enlighten_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666927);
			SupportedRenderingFeatures.NativeMethodInfoPtr_set_motionVectors_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666928);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_rendersUIOverlay_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666929);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_autoAmbientProbeBaking_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666930);
			SupportedRenderingFeatures.NativeMethodInfoPtr_get_autoDefaultReflectionProbeBaking_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666931);
			SupportedRenderingFeatures.NativeMethodInfoPtr_FallbackMixedLightingModeByRef_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666932);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsMixedLightingModeSupported_Internal_Static_Boolean_MixedLightingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666933);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsMixedLightingModeSupportedByRef_Internal_Static_Void_MixedLightingMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666934);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapBakeTypeSupported_Internal_Static_Boolean_LightmapBakeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666935);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapBakeTypeSupportedByRef_Internal_Static_Void_LightmapBakeType_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666936);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapsModeSupportedByRef_Internal_Static_Void_LightmapsMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666937);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsLightmapperSupportedByRef_Internal_Static_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666938);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsUIOverlayRenderedBySRP_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666939);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsAutoAmbientProbeBakingSupported_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666940);
			SupportedRenderingFeatures.NativeMethodInfoPtr_IsAutoDefaultReflectionProbeBakingSupported_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666941);
			SupportedRenderingFeatures.NativeMethodInfoPtr_FallbackLightmapperByRef_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666942);
			SupportedRenderingFeatures.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SupportedRenderingFeatures>.NativeClassPtr, 100666943);
		}

		// Token: 0x060030B4 RID: 12468 RVA: 0x000039F2 File Offset: 0x00001BF2
		public SupportedRenderingFeatures(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x0009EADC File Offset: 0x0009CCDC
		// (set) Token: 0x060030B6 RID: 12470 RVA: 0x0009EB07 File Offset: 0x0009CD07
		public unsafe static SupportedRenderingFeatures s_Active
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SupportedRenderingFeatures.NativeFieldInfoPtr_s_Active, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SupportedRenderingFeatures>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SupportedRenderingFeatures.NativeFieldInfoPtr_s_Active, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x0009EB1C File Offset: 0x0009CD1C
		// (set) Token: 0x060030B8 RID: 12472 RVA: 0x0009EB44 File Offset: 0x0009CD44
		public unsafe SupportedRenderingFeatures.ReflectionProbeModes field_Private_ReflectionProbeModes_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_ReflectionProbeModes_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_ReflectionProbeModes_0)) = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x0009EB68 File Offset: 0x0009CD68
		// (set) Token: 0x060030BA RID: 12474 RVA: 0x0009EB90 File Offset: 0x0009CD90
		public unsafe SupportedRenderingFeatures.LightmapMixedBakeModes field_Private_LightmapMixedBakeModes_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_0)) = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x0009EBB4 File Offset: 0x0009CDB4
		// (set) Token: 0x060030BC RID: 12476 RVA: 0x0009EBDC File Offset: 0x0009CDDC
		public unsafe SupportedRenderingFeatures.LightmapMixedBakeModes field_Private_LightmapMixedBakeModes_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_1)) = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060030BD RID: 12477 RVA: 0x0009EC00 File Offset: 0x0009CE00
		// (set) Token: 0x060030BE RID: 12478 RVA: 0x0009EC28 File Offset: 0x0009CE28
		public unsafe LightmapBakeType field_Private_LightmapBakeType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapBakeType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapBakeType_0)) = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060030BF RID: 12479 RVA: 0x0009EC4C File Offset: 0x0009CE4C
		// (set) Token: 0x060030C0 RID: 12480 RVA: 0x0009EC74 File Offset: 0x0009CE74
		public unsafe LightmapsMode field_Private_LightmapsMode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapsMode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_LightmapsMode_0)) = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060030C1 RID: 12481 RVA: 0x0009EC98 File Offset: 0x0009CE98
		// (set) Token: 0x060030C2 RID: 12482 RVA: 0x0009ECC0 File Offset: 0x0009CEC0
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x0009ECE4 File Offset: 0x0009CEE4
		// (set) Token: 0x060030C4 RID: 12484 RVA: 0x0009ED0C File Offset: 0x0009CF0C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x0009ED30 File Offset: 0x0009CF30
		// (set) Token: 0x060030C6 RID: 12486 RVA: 0x0009ED58 File Offset: 0x0009CF58
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060030C7 RID: 12487 RVA: 0x0009ED7C File Offset: 0x0009CF7C
		// (set) Token: 0x060030C8 RID: 12488 RVA: 0x0009EDA4 File Offset: 0x0009CFA4
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x0009EDC8 File Offset: 0x0009CFC8
		// (set) Token: 0x060030CA RID: 12490 RVA: 0x0009EDF0 File Offset: 0x0009CFF0
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x0009EE14 File Offset: 0x0009D014
		// (set) Token: 0x060030CC RID: 12492 RVA: 0x0009EE3C File Offset: 0x0009D03C
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x0009EE60 File Offset: 0x0009D060
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x0009EE88 File Offset: 0x0009D088
		public unsafe bool field_Private_Boolean_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		// (set) Token: 0x060030D0 RID: 12496 RVA: 0x0009EED4 File Offset: 0x0009D0D4
		public unsafe bool field_Private_Boolean_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x0009EEF8 File Offset: 0x0009D0F8
		// (set) Token: 0x060030D2 RID: 12498 RVA: 0x0009EF20 File Offset: 0x0009D120
		public unsafe bool field_Private_Boolean_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060030D3 RID: 12499 RVA: 0x0009EF44 File Offset: 0x0009D144
		// (set) Token: 0x060030D4 RID: 12500 RVA: 0x0009EF6C File Offset: 0x0009D16C
		public unsafe bool field_Private_Boolean_9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_9);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_9)) = value;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x0009EF90 File Offset: 0x0009D190
		// (set) Token: 0x060030D6 RID: 12502 RVA: 0x0009EFB8 File Offset: 0x0009D1B8
		public unsafe bool field_Private_Boolean_10
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_10);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_10)) = value;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060030D7 RID: 12503 RVA: 0x0009EFDC File Offset: 0x0009D1DC
		// (set) Token: 0x060030D8 RID: 12504 RVA: 0x0009F004 File Offset: 0x0009D204
		public unsafe bool field_Private_Boolean_11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_11);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_11)) = value;
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060030D9 RID: 12505 RVA: 0x0009F028 File Offset: 0x0009D228
		// (set) Token: 0x060030DA RID: 12506 RVA: 0x0009F050 File Offset: 0x0009D250
		public unsafe bool field_Private_Boolean_12
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_12);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_12)) = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060030DB RID: 12507 RVA: 0x0009F074 File Offset: 0x0009D274
		// (set) Token: 0x060030DC RID: 12508 RVA: 0x0009F09C File Offset: 0x0009D29C
		public unsafe bool field_Private_Boolean_13
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_13);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_13)) = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060030DD RID: 12509 RVA: 0x0009F0C0 File Offset: 0x0009D2C0
		// (set) Token: 0x060030DE RID: 12510 RVA: 0x0009F0E8 File Offset: 0x0009D2E8
		public unsafe bool field_Private_Boolean_14
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_14);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_14)) = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060030DF RID: 12511 RVA: 0x0009F10C File Offset: 0x0009D30C
		// (set) Token: 0x060030E0 RID: 12512 RVA: 0x0009F134 File Offset: 0x0009D334
		public unsafe bool field_Private_Boolean_15
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_15);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_15)) = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060030E1 RID: 12513 RVA: 0x0009F158 File Offset: 0x0009D358
		// (set) Token: 0x060030E2 RID: 12514 RVA: 0x0009F180 File Offset: 0x0009D380
		public unsafe bool field_Private_Boolean_16
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_16);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_16)) = value;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060030E3 RID: 12515 RVA: 0x0009F1A4 File Offset: 0x0009D3A4
		// (set) Token: 0x060030E4 RID: 12516 RVA: 0x0009F1CC File Offset: 0x0009D3CC
		public unsafe bool field_Private_Boolean_17
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_17);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_17)) = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x0009F1F0 File Offset: 0x0009D3F0
		// (set) Token: 0x060030E6 RID: 12518 RVA: 0x0009F218 File Offset: 0x0009D418
		public unsafe bool field_Private_Boolean_18
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_18);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_18)) = value;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060030E7 RID: 12519 RVA: 0x0009F23C File Offset: 0x0009D43C
		// (set) Token: 0x060030E8 RID: 12520 RVA: 0x0009F264 File Offset: 0x0009D464
		public unsafe bool field_Private_Boolean_19
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_19);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_19)) = value;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060030E9 RID: 12521 RVA: 0x0009F288 File Offset: 0x0009D488
		// (set) Token: 0x060030EA RID: 12522 RVA: 0x0009F2B0 File Offset: 0x0009D4B0
		public unsafe bool field_Private_Boolean_20
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_20);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_Boolean_20)) = value;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060030EB RID: 12523 RVA: 0x0009F2D4 File Offset: 0x0009D4D4
		// (set) Token: 0x060030EC RID: 12524 RVA: 0x0009F2FD File Offset: 0x0009D4FD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SupportedRenderingFeatures.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060030ED RID: 12525 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030EE RID: 12526 RVA: 0x0000386C File Offset: 0x00001A6C
		public SupportedRenderingFeatures.ReflectionProbeModes reflectionProbeModes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060030F5 RID: 12533 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030F6 RID: 12534 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool lightProbeProxyVolumes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030F9 RID: 12537 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool receiveShadows
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030FB RID: 12539 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool reflectionProbes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030FD RID: 12541 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool reflectionProbesBlendDistance
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060030FE RID: 12542 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060030FF RID: 12543 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool rendererPriority
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003102 RID: 12546 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesEnvironmentLighting
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06003103 RID: 12547 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003104 RID: 12548 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesFog
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003106 RID: 12550 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesRealtimeReflectionProbes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003108 RID: 12552 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesOtherLightingSettings
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06003109 RID: 12553 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x0600310A RID: 12554 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool editableMaterialRenderQueue
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600310B RID: 12555 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x0600310C RID: 12556 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesLODBias
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x0600310D RID: 12557 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x0600310E RID: 12558 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesMaximumLODLevel
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003110 RID: 12560 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool rendererProbes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003112 RID: 12562 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool particleSystemInstancing
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06003115 RID: 12565 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003116 RID: 12566 RVA: 0x0000386C File Offset: 0x00001A6C
		public bool overridesShadowmask
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x06003118 RID: 12568 RVA: 0x0000386C File Offset: 0x00001A6C
		public string overrideShadowmaskMessage
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06003119 RID: 12569 RVA: 0x0009F324 File Offset: 0x0009D524
		public string shadowmaskMessage
		{
			get
			{
				bool flag = !this.overridesShadowmask;
				string text;
				if (flag)
				{
					text = "The Shadowmask Mode used at run time can be set in the Quality Settings panel.";
				}
				else
				{
					text = this.overrideShadowmaskMessage;
				}
				return text;
			}
		}

		// Token: 0x0600311A RID: 12570 RVA: 0x0009F354 File Offset: 0x0009D554
		public unsafe static MixedLightingMode FallbackMixedLightingMode()
		{
			MixedLightingMode mixedLightingMode;
			SupportedRenderingFeatures.FallbackMixedLightingModeByRef(new IntPtr((void*)(&mixedLightingMode)));
			return mixedLightingMode;
		}

		// Token: 0x0600311B RID: 12571 RVA: 0x0009F378 File Offset: 0x0009D578
		public unsafe static bool IsLightmapsModeSupported(LightmapsMode mode)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapsModeSupportedByRef(mode, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x0009F39C File Offset: 0x0009D59C
		public unsafe static bool IsLightmapperSupported(int lightmapper)
		{
			bool flag;
			SupportedRenderingFeatures.IsLightmapperSupportedByRef(lightmapper, new IntPtr((void*)(&flag)));
			return flag;
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x0009F3C0 File Offset: 0x0009D5C0
		public unsafe static int FallbackLightmapper()
		{
			int num;
			SupportedRenderingFeatures.FallbackLightmapperByRef(new IntPtr((void*)(&num)));
			return num;
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600311E RID: 12574 RVA: 0x0009F3E4 File Offset: 0x0009D5E4
		// (set) Token: 0x0600311F RID: 12575 RVA: 0x0000854F File Offset: 0x0000674F
		public bool terrainDetailUnsupported
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x04001EE2 RID: 7906
		private static readonly IntPtr NativeFieldInfoPtr_s_Active;

		// Token: 0x04001EE3 RID: 7907
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReflectionProbeModes_0;

		// Token: 0x04001EE4 RID: 7908
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_0;

		// Token: 0x04001EE5 RID: 7909
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LightmapMixedBakeModes_1;

		// Token: 0x04001EE6 RID: 7910
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LightmapBakeType_0;

		// Token: 0x04001EE7 RID: 7911
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LightmapsMode_0;

		// Token: 0x04001EE8 RID: 7912
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001EE9 RID: 7913
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001EEA RID: 7914
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04001EEB RID: 7915
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04001EEC RID: 7916
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04001EED RID: 7917
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x04001EEE RID: 7918
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

		// Token: 0x04001EEF RID: 7919
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

		// Token: 0x04001EF0 RID: 7920
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

		// Token: 0x04001EF1 RID: 7921
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_9;

		// Token: 0x04001EF2 RID: 7922
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_10;

		// Token: 0x04001EF3 RID: 7923
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_11;

		// Token: 0x04001EF4 RID: 7924
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_12;

		// Token: 0x04001EF5 RID: 7925
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_13;

		// Token: 0x04001EF6 RID: 7926
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_14;

		// Token: 0x04001EF7 RID: 7927
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_15;

		// Token: 0x04001EF8 RID: 7928
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_16;

		// Token: 0x04001EF9 RID: 7929
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_17;

		// Token: 0x04001EFA RID: 7930
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_18;

		// Token: 0x04001EFB RID: 7931
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_19;

		// Token: 0x04001EFC RID: 7932
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_20;

		// Token: 0x04001EFD RID: 7933
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001EFE RID: 7934
		private static readonly IntPtr NativeMethodInfoPtr_get_active_Public_Static_get_SupportedRenderingFeatures_0;

		// Token: 0x04001EFF RID: 7935
		private static readonly IntPtr NativeMethodInfoPtr_set_active_Public_Static_set_Void_SupportedRenderingFeatures_0;

		// Token: 0x04001F00 RID: 7936
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultMixedLightingModes_Public_get_LightmapMixedBakeModes_0;

		// Token: 0x04001F01 RID: 7937
		private static readonly IntPtr NativeMethodInfoPtr_get_mixedLightingModes_Public_get_LightmapMixedBakeModes_0;

		// Token: 0x04001F02 RID: 7938
		private static readonly IntPtr NativeMethodInfoPtr_get_lightmapBakeTypes_Public_get_LightmapBakeType_0;

		// Token: 0x04001F03 RID: 7939
		private static readonly IntPtr NativeMethodInfoPtr_get_lightmapsModes_Public_get_LightmapsMode_0;

		// Token: 0x04001F04 RID: 7940
		private static readonly IntPtr NativeMethodInfoPtr_get_enlightenLightmapper_Public_get_Boolean_0;

		// Token: 0x04001F05 RID: 7941
		private static readonly IntPtr NativeMethodInfoPtr_get_enlighten_Public_get_Boolean_0;

		// Token: 0x04001F06 RID: 7942
		private static readonly IntPtr NativeMethodInfoPtr_set_motionVectors_Public_set_Void_Boolean_0;

		// Token: 0x04001F07 RID: 7943
		private static readonly IntPtr NativeMethodInfoPtr_get_rendersUIOverlay_Public_get_Boolean_0;

		// Token: 0x04001F08 RID: 7944
		private static readonly IntPtr NativeMethodInfoPtr_get_autoAmbientProbeBaking_Public_get_Boolean_0;

		// Token: 0x04001F09 RID: 7945
		private static readonly IntPtr NativeMethodInfoPtr_get_autoDefaultReflectionProbeBaking_Public_get_Boolean_0;

		// Token: 0x04001F0A RID: 7946
		private static readonly IntPtr NativeMethodInfoPtr_FallbackMixedLightingModeByRef_Internal_Static_Void_IntPtr_0;

		// Token: 0x04001F0B RID: 7947
		private static readonly IntPtr NativeMethodInfoPtr_IsMixedLightingModeSupported_Internal_Static_Boolean_MixedLightingMode_0;

		// Token: 0x04001F0C RID: 7948
		private static readonly IntPtr NativeMethodInfoPtr_IsMixedLightingModeSupportedByRef_Internal_Static_Void_MixedLightingMode_IntPtr_0;

		// Token: 0x04001F0D RID: 7949
		private static readonly IntPtr NativeMethodInfoPtr_IsLightmapBakeTypeSupported_Internal_Static_Boolean_LightmapBakeType_0;

		// Token: 0x04001F0E RID: 7950
		private static readonly IntPtr NativeMethodInfoPtr_IsLightmapBakeTypeSupportedByRef_Internal_Static_Void_LightmapBakeType_IntPtr_0;

		// Token: 0x04001F0F RID: 7951
		private static readonly IntPtr NativeMethodInfoPtr_IsLightmapsModeSupportedByRef_Internal_Static_Void_LightmapsMode_IntPtr_0;

		// Token: 0x04001F10 RID: 7952
		private static readonly IntPtr NativeMethodInfoPtr_IsLightmapperSupportedByRef_Internal_Static_Void_Int32_IntPtr_0;

		// Token: 0x04001F11 RID: 7953
		private static readonly IntPtr NativeMethodInfoPtr_IsUIOverlayRenderedBySRP_Internal_Static_Void_IntPtr_0;

		// Token: 0x04001F12 RID: 7954
		private static readonly IntPtr NativeMethodInfoPtr_IsAutoAmbientProbeBakingSupported_Internal_Static_Void_IntPtr_0;

		// Token: 0x04001F13 RID: 7955
		private static readonly IntPtr NativeMethodInfoPtr_IsAutoDefaultReflectionProbeBakingSupported_Internal_Static_Void_IntPtr_0;

		// Token: 0x04001F14 RID: 7956
		private static readonly IntPtr NativeMethodInfoPtr_FallbackLightmapperByRef_Internal_Static_Void_IntPtr_0;

		// Token: 0x04001F15 RID: 7957
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000903 RID: 2307
		[Flags]
		public enum ReflectionProbeModes
		{
			// Token: 0x04001F17 RID: 7959
			None = 0,
			// Token: 0x04001F18 RID: 7960
			Rotation = 1
		}

		// Token: 0x02000904 RID: 2308
		[Flags]
		public enum LightmapMixedBakeModes
		{
			// Token: 0x04001F1A RID: 7962
			None = 0,
			// Token: 0x04001F1B RID: 7963
			IndirectOnly = 1,
			// Token: 0x04001F1C RID: 7964
			Subtractive = 2,
			// Token: 0x04001F1D RID: 7965
			Shadowmask = 4
		}
	}
}
