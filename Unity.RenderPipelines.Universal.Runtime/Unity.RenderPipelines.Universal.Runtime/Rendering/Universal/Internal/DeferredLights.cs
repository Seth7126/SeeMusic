using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001A3 RID: 419
	public class DeferredLights : Object
	{
		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x00070968 File Offset: 0x0006EB68
		public unsafe int GBufferAlbedoIndex
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferAlbedoIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x000709B8 File Offset: 0x0006EBB8
		public unsafe int GBufferSpecularMetallicIndex
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferSpecularMetallicIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x00070A08 File Offset: 0x0006EC08
		public unsafe int GBufferNormalSmoothnessIndex
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferNormalSmoothnessIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x00070A58 File Offset: 0x0006EC58
		public unsafe int GBufferLightingIndex
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 506384, RefRangeEnd = 506387, XrefRangeStart = 506384, XrefRangeEnd = 506387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferLightingIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x00070AA8 File Offset: 0x0006ECA8
		public unsafe int GbufferDepthIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 741462, RefRangeEnd = 741463, XrefRangeStart = 741462, XrefRangeEnd = 741462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GbufferDepthIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x00070AF8 File Offset: 0x0006ECF8
		public unsafe int GBufferShadowMask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 741463, RefRangeEnd = 741464, XrefRangeStart = 741463, XrefRangeEnd = 741463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferShadowMask_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x00070B48 File Offset: 0x0006ED48
		public unsafe int GBufferRenderingLayers
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 741468, RefRangeEnd = 741469, XrefRangeStart = 741464, XrefRangeEnd = 741468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferRenderingLayers_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x00070B98 File Offset: 0x0006ED98
		public unsafe int GBufferSliceCount
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 741473, RefRangeEnd = 741475, XrefRangeStart = 741469, XrefRangeEnd = 741473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GBufferSliceCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x00070BE8 File Offset: 0x0006EDE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741485, RefRangeEnd = 741486, XrefRangeStart = 741475, XrefRangeEnd = 741485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicsFormat GetGBufferFormat(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_GetGBufferFormat_Internal_GraphicsFormat_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00070C4C File Offset: 0x0006EE4C
		public unsafe bool UseShadowMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_UseShadowMask_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x00070C9C File Offset: 0x0006EE9C
		public unsafe bool UseRenderingLayers
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741486, XrefRangeEnd = 741490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_UseRenderingLayers_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x00070CEC File Offset: 0x0006EEEC
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x00070D3C File Offset: 0x0006EF3C
		public unsafe bool UseRenderPass
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_UseRenderPass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_UseRenderPass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x00070D90 File Offset: 0x0006EF90
		// (set) Token: 0x060019C2 RID: 6594 RVA: 0x00070DE0 File Offset: 0x0006EFE0
		public unsafe bool HasDepthPrepass
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_HasDepthPrepass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_HasDepthPrepass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x00070E34 File Offset: 0x0006F034
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x00070E84 File Offset: 0x0006F084
		public unsafe bool HasNormalPrepass
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_HasNormalPrepass_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_HasNormalPrepass_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060019C5 RID: 6597 RVA: 0x00070ED8 File Offset: 0x0006F0D8
		// (set) Token: 0x060019C6 RID: 6598 RVA: 0x00070F28 File Offset: 0x0006F128
		public unsafe bool IsOverlay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_IsOverlay_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_IsOverlay_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x00070F7C File Offset: 0x0006F17C
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x00070FCC File Offset: 0x0006F1CC
		public unsafe bool AccurateGbufferNormals
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_AccurateGbufferNormals_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 741495, RefRangeEnd = 741496, XrefRangeStart = 741490, XrefRangeEnd = 741495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_AccurateGbufferNormals_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x00071020 File Offset: 0x0006F220
		// (set) Token: 0x060019CA RID: 6602 RVA: 0x00071070 File Offset: 0x0006F270
		public unsafe bool TiledDeferredShading
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_TiledDeferredShading_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_TiledDeferredShading_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x060019CB RID: 6603 RVA: 0x000710C4 File Offset: 0x0006F2C4
		// (set) Token: 0x060019CC RID: 6604 RVA: 0x00071114 File Offset: 0x0006F314
		public unsafe MixedLightingSetup MixedLightingSetup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_MixedLightingSetup_Internal_get_MixedLightingSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_MixedLightingSetup_Internal_set_Void_MixedLightingSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x00071168 File Offset: 0x0006F368
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000711B8 File Offset: 0x0006F3B8
		public unsafe bool UseJobSystem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_UseJobSystem_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_UseJobSystem_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x060019CF RID: 6607 RVA: 0x0007120C File Offset: 0x0006F40C
		// (set) Token: 0x060019D0 RID: 6608 RVA: 0x0007125C File Offset: 0x0006F45C
		public unsafe int RenderWidth
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_RenderWidth_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_RenderWidth_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x060019D1 RID: 6609 RVA: 0x000712B0 File Offset: 0x0006F4B0
		// (set) Token: 0x060019D2 RID: 6610 RVA: 0x00071300 File Offset: 0x0006F500
		public unsafe int RenderHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_RenderHeight_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_RenderHeight_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x060019D3 RID: 6611 RVA: 0x00071354 File Offset: 0x0006F554
		// (set) Token: 0x060019D4 RID: 6612 RVA: 0x000713AC File Offset: 0x0006F5AC
		public unsafe Il2CppStructArray<RenderTargetHandle> GbufferAttachments
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GbufferAttachments_Internal_get_Il2CppStructArray_1_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetHandle>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_GbufferAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x00071408 File Offset: 0x0006F608
		// (set) Token: 0x060019D6 RID: 6614 RVA: 0x00071460 File Offset: 0x0006F660
		public unsafe Il2CppStructArray<RenderTargetIdentifier> DeferredInputAttachments
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DeferredInputAttachments_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DeferredInputAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060019D7 RID: 6615 RVA: 0x000714BC File Offset: 0x0006F6BC
		// (set) Token: 0x060019D8 RID: 6616 RVA: 0x00071514 File Offset: 0x0006F714
		public unsafe Il2CppStructArray<bool> DeferredInputIsTransient
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DeferredInputIsTransient_Internal_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DeferredInputIsTransient_Internal_set_Void_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060019D9 RID: 6617 RVA: 0x00071570 File Offset: 0x0006F770
		// (set) Token: 0x060019DA RID: 6618 RVA: 0x000715C0 File Offset: 0x0006F7C0
		public unsafe RenderTargetHandle DepthAttachment
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthAttachment_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthAttachment_Internal_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00071614 File Offset: 0x0006F814
		// (set) Token: 0x060019DC RID: 6620 RVA: 0x00071664 File Offset: 0x0006F864
		public unsafe RenderTargetHandle DepthCopyTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthCopyTexture_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthCopyTexture_Internal_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x000716B8 File Offset: 0x0006F8B8
		// (set) Token: 0x060019DE RID: 6622 RVA: 0x00071708 File Offset: 0x0006F908
		public unsafe RenderTargetHandle DepthInfoTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthInfoTexture_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthInfoTexture_Internal_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060019DF RID: 6623 RVA: 0x0007175C File Offset: 0x0006F95C
		// (set) Token: 0x060019E0 RID: 6624 RVA: 0x000717AC File Offset: 0x0006F9AC
		public unsafe RenderTargetHandle TileDepthInfoTexture
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_TileDepthInfoTexture_Internal_get_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_TileDepthInfoTexture_Internal_set_Void_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x00071800 File Offset: 0x0006FA00
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x00071858 File Offset: 0x0006FA58
		public unsafe Il2CppStructArray<RenderTargetIdentifier> GbufferAttachmentIdentifiers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GbufferAttachmentIdentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_GbufferAttachmentIdentifiers_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000718B4 File Offset: 0x0006FAB4
		// (set) Token: 0x060019E4 RID: 6628 RVA: 0x0007190C File Offset: 0x0006FB0C
		public unsafe Il2CppStructArray<GraphicsFormat> GbufferFormats
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_GbufferFormats_Internal_get_Il2CppStructArray_1_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_GbufferFormats_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x00071968 File Offset: 0x0006FB68
		// (set) Token: 0x060019E6 RID: 6630 RVA: 0x000719B8 File Offset: 0x0006FBB8
		public unsafe RenderTargetIdentifier DepthAttachmentIdentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthAttachmentIdentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthAttachmentIdentifier_Internal_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x00071A0C File Offset: 0x0006FC0C
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x00071A5C File Offset: 0x0006FC5C
		public unsafe RenderTargetIdentifier DepthCopyTextureIdentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthCopyTextureIdentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthCopyTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x00071AB0 File Offset: 0x0006FCB0
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x00071B00 File Offset: 0x0006FD00
		public unsafe RenderTargetIdentifier DepthInfoTextureIdentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_DepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_DepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x00071B54 File Offset: 0x0006FD54
		// (set) Token: 0x060019EC RID: 6636 RVA: 0x00071BA4 File Offset: 0x0006FDA4
		public unsafe RenderTargetIdentifier TileDepthInfoTextureIdentifier
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_get_TileDepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_set_TileDepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00071BF8 File Offset: 0x0006FDF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741588, RefRangeEnd = 741589, XrefRangeStart = 741496, XrefRangeEnd = 741588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeferredLights(DeferredLights.InitParams initParams, bool useNativeRenderPass = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(initParams));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useNativeRenderPass;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr__ctor_Internal_Void_InitParams_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x00071C74 File Offset: 0x0006FE74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741589, RefRangeEnd = 741591, XrefRangeStart = 741589, XrefRangeEnd = 741589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ref DeferredTiler GetTiler(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_GetTiler_Internal_byref_DeferredTiler_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref DeferredTiler>(intPtr3) : null;
			}
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00071CDC File Offset: 0x0006FEDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741717, RefRangeEnd = 741718, XrefRangeStart = 741591, XrefRangeEnd = 741717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_SetupLights_Internal_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00071D4C File Offset: 0x0006FF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 741718, XrefRangeEnd = 741728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResolveMixedLightingMode(ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_ResolveMixedLightingMode_Internal_Void_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00071DA8 File Offset: 0x0006FFA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741729, RefRangeEnd = 741730, XrefRangeStart = 741728, XrefRangeEnd = 741729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisableFramebufferFetchInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_DisableFramebufferFetchInput_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00071DEC File Offset: 0x0006FFEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741743, RefRangeEnd = 741745, XrefRangeStart = 741730, XrefRangeEnd = 741743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateGbufferAttachments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_CreateGbufferAttachments_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00071E30 File Offset: 0x00070030
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 741751, RefRangeEnd = 741756, XrefRangeStart = 741745, XrefRangeEnd = 741751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRuntimeSupportedThisFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_IsRuntimeSupportedThisFrame_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00071E80 File Offset: 0x00070080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741823, RefRangeEnd = 741824, XrefRangeStart = 741756, XrefRangeEnd = 741823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(ref RenderingData renderingData, AdditionalLightsShadowCasterPass additionalLightsShadowCasterPass, bool hasDepthPrepass, bool hasNormalPrepass, RenderTargetHandle depthCopyTexture, RenderTargetHandle depthInfoTexture, RenderTargetHandle tileDepthInfoTexture, RenderTargetHandle depthAttachment, RenderTargetHandle colorAttachment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additionalLightsShadowCasterPass);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasDepthPrepass;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasNormalPrepass;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthCopyTexture;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthInfoTexture;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileDepthInfoTexture;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depthAttachment;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorAttachment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderingData_AdditionalLightsShadowCasterPass_Boolean_Boolean_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00071F78 File Offset: 0x00070178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741839, RefRangeEnd = 741840, XrefRangeStart = 741824, XrefRangeEnd = 741839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraCleanup(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_OnCameraCleanup_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00071FD4 File Offset: 0x000701D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 741855, RefRangeEnd = 741856, XrefRangeStart = 741840, XrefRangeEnd = 741855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StencilState OverwriteStencil(StencilState s, int stencilWriteMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilWriteMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_OverwriteStencil_Internal_Static_StencilState_StencilState_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x0007203C File Offset: 0x0007023C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 741881, RefRangeEnd = 741884, XrefRangeStart = 741856, XrefRangeEnd = 741881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderStateBlock OverwriteStencil(RenderStateBlock block, int stencilWriteMask, int stencilRef)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref block;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilWriteMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stencilRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_OverwriteStencil_Internal_Static_RenderStateBlock_RenderStateBlock_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x000720B8 File Offset: 0x000702B8
		[CallerCount(0)]
		public unsafe bool HasTileLights()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_HasTileLights_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x00072108 File Offset: 0x00070308
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 741888, RefRangeEnd = 741890, XrefRangeStart = 741884, XrefRangeEnd = 741888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasTileDepthRangeExtraPass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_HasTileDepthRangeExtraPass_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x00072158 File Offset: 0x00070358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742002, RefRangeEnd = 742003, XrefRangeStart = 741890, XrefRangeEnd = 742002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteTileDepthInfoPass(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_ExecuteTileDepthInfoPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x000721C8 File Offset: 0x000703C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742060, RefRangeEnd = 742061, XrefRangeStart = 742003, XrefRangeEnd = 742060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteDownsampleBitmaskPass(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_ExecuteDownsampleBitmaskPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00072238 File Offset: 0x00070438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742077, RefRangeEnd = 742078, XrefRangeStart = 742061, XrefRangeEnd = 742077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearStencilPartial(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_ClearStencilPartial_Internal_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00072294 File Offset: 0x00070494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742139, RefRangeEnd = 742140, XrefRangeStart = 742078, XrefRangeEnd = 742139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteDeferredPass(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_ExecuteDeferredPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00072304 File Offset: 0x00070504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742155, RefRangeEnd = 742156, XrefRangeStart = 742140, XrefRangeEnd = 742155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupShaderLightConstants(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00072378 File Offset: 0x00070578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742156, XrefRangeEnd = 742171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMainLightConstants(CommandBuffer cmd, ref LightData lightData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x000723EC File Offset: 0x000705EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742191, RefRangeEnd = 742192, XrefRangeStart = 742171, XrefRangeEnd = 742191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMatrixConstants(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_SetupMatrixConstants_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00072460 File Offset: 0x00070660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742192, XrefRangeEnd = 742206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortLights(ref NativeArray<DeferredTiler.PrePunctualLight> prePunctualLights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(prePunctualLights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_SortLights_Private_Void_byref_NativeArray_1_PrePunctualLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x000724BC File Offset: 0x000706BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742206, XrefRangeEnd = 742207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckHasTileLights(ref NativeArray<VisibleLight> visibleLights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_CheckHasTileLights_Private_Boolean_byref_NativeArray_1_VisibleLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00072524 File Offset: 0x00070724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742262, RefRangeEnd = 742263, XrefRangeStart = 742207, XrefRangeEnd = 742262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrecomputeLights(out NativeArray<DeferredTiler.PrePunctualLight> prePunctualLights, out NativeArray<ushort> stencilVisLights, out NativeArray<ushort> stencilVisLightOffsets, ref NativeArray<VisibleLight> visibleLights, bool hasAdditionalLights, Matrix4x4 view, bool isOrthographic, float zNear)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasAdditionalLights;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOrthographic;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref zNear;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_PrecomputeLights_Private_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_byref_NativeArray_1_VisibleLight_Boolean_Matrix4x4_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			prePunctualLights = ((intPtr6 == 0) ? null : new NativeArray(intPtr6));
			IntPtr intPtr7 = intPtr2;
			stencilVisLights = ((intPtr7 == 0) ? null : new NativeArray(intPtr7));
			IntPtr intPtr8 = intPtr3;
			stencilVisLightOffsets = ((intPtr8 == 0) ? null : new NativeArray(intPtr8));
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x00072658 File Offset: 0x00070858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742439, RefRangeEnd = 742440, XrefRangeStart = 742263, XrefRangeEnd = 742439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderTileLights(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderTileLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x000726E0 File Offset: 0x000708E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 742444, RefRangeEnd = 742447, XrefRangeStart = 742440, XrefRangeEnd = 742444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasStencilLightsOfType(LightType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_HasStencilLightsOfType_Private_Boolean_LightType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00072744 File Offset: 0x00070944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742476, RefRangeEnd = 742477, XrefRangeStart = 742447, XrefRangeEnd = 742476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderStencilLights(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderStencilLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x000727CC File Offset: 0x000709CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742562, RefRangeEnd = 742563, XrefRangeStart = 742477, XrefRangeEnd = 742562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderStencilDirectionalLights(CommandBuffer cmd, ref RenderingData renderingData, NativeArray<VisibleLight> visibleLights, int mainLightIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainLightIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderStencilDirectionalLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00072870 File Offset: 0x00070A70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742639, RefRangeEnd = 742640, XrefRangeStart = 742563, XrefRangeEnd = 742639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderStencilPointLights(CommandBuffer cmd, ref RenderingData renderingData, NativeArray<VisibleLight> visibleLights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderStencilPointLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00072900 File Offset: 0x00070B00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742731, RefRangeEnd = 742732, XrefRangeStart = 742640, XrefRangeEnd = 742731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderStencilSpotLights(CommandBuffer cmd, ref RenderingData renderingData, NativeArray<VisibleLight> visibleLights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderStencilSpotLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x00072990 File Offset: 0x00070B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742732, XrefRangeEnd = 742744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderSSAOBeforeShading(CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderSSAOBeforeShading_Private_Void_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00072A04 File Offset: 0x00070C04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742762, RefRangeEnd = 742763, XrefRangeStart = 742744, XrefRangeEnd = 742762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderFog(ScriptableRenderContext context, CommandBuffer cmd, ref RenderingData renderingData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_RenderFog_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00072A8C File Offset: 0x00070C8C
		[CallerCount(0)]
		public unsafe int TrimLights(ref NativeArray<ushort> trimmedLights, ref NativeArray<ushort> tiles, int offset, int lightCount, ref BitArray usedLights)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(trimmedLights);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(tiles);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(usedLights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_TrimLights_Private_Int32_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_Int32_Int32_byref_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00072B4C File Offset: 0x00070D4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742794, RefRangeEnd = 742795, XrefRangeStart = 742763, XrefRangeEnd = 742794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StorePunctualLightData(ref NativeArray<uint4> punctualLightBuffer, int storeIndex, ref NativeArray<VisibleLight> visibleLights, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(punctualLightBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_StorePunctualLightData_Private_Void_byref_NativeArray_1_uint4_Int32_byref_NativeArray_1_VisibleLight_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x00072BE8 File Offset: 0x00070DE8
		[CallerCount(0)]
		public unsafe void StoreTileData(ref NativeArray<uint4> tileList, int storeIndex, uint tileID, uint listBitMask, ushort relLightOffset, ushort lightCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(tileList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref listBitMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref relLightOffset;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_StoreTileData_Private_Void_byref_NativeArray_1_uint4_Int32_UInt32_UInt32_UInt16_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x00072CA4 File Offset: 0x00070EA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742795, XrefRangeEnd = 742804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileLight(VisibleLight visibleLight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visibleLight;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_IsTileLight_Private_Boolean_VisibleLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x00072D08 File Offset: 0x00070F08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 742831, RefRangeEnd = 742833, XrefRangeStart = 742804, XrefRangeEnd = 742831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTileDeferredMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_InitTileDeferredMaterial_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x00072D4C File Offset: 0x00070F4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 742884, RefRangeEnd = 742886, XrefRangeStart = 742833, XrefRangeEnd = 742884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStencilDeferredMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_InitStencilDeferredMaterial_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x00072D90 File Offset: 0x00070F90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742902, RefRangeEnd = 742903, XrefRangeStart = 742886, XrefRangeEnd = 742902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Mesh CreateSphereMesh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_CreateSphereMesh_Private_Static_Mesh_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x00072DD8 File Offset: 0x00070FD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742919, RefRangeEnd = 742920, XrefRangeStart = 742903, XrefRangeEnd = 742919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Mesh CreateHemisphereMesh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_CreateHemisphereMesh_Private_Static_Mesh_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x00072E20 File Offset: 0x00071020
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 742933, RefRangeEnd = 742938, XrefRangeStart = 742920, XrefRangeEnd = 742933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Mesh CreateFullscreenMesh()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_CreateFullscreenMesh_Private_Static_Mesh_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x00072E68 File Offset: 0x00071068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731012, RefRangeEnd = 731013, XrefRangeStart = 731012, XrefRangeEnd = 731013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Align(int s, int alignment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x00072ED0 File Offset: 0x000710D0
		[CallerCount(0)]
		public unsafe static uint PackTileID(uint i, uint j)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_PackTileID_Private_Static_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x00072F38 File Offset: 0x00071138
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 742942, RefRangeEnd = 742960, XrefRangeStart = 742938, XrefRangeEnd = 742942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint FloatToUInt(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_FloatToUInt_Private_Static_UInt32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x00072F8C File Offset: 0x0007118C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742960, XrefRangeEnd = 742962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Half2ToUInt(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.NativeMethodInfoPtr_Half2ToUInt_Private_Static_UInt32_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x00072FF4 File Offset: 0x000711F4
		// Note: this type is marked as 'beforefieldinit'.
		static DeferredLights()
		{
			Il2CppClassPointerStore<DeferredLights>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DeferredLights");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr);
			DeferredLights.NativeFieldInfoPtr_k_GBufferNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_GBufferNames");
			DeferredLights.NativeFieldInfoPtr_k_TileDeferredPassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_TileDeferredPassNames");
			DeferredLights.NativeFieldInfoPtr_k_StencilDeferredPassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_StencilDeferredPassNames");
			DeferredLights.NativeFieldInfoPtr_k_InvalidLightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_InvalidLightOffset");
			DeferredLights.NativeFieldInfoPtr_k_SetupLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_SetupLights");
			DeferredLights.NativeFieldInfoPtr_k_DeferredPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_DeferredPass");
			DeferredLights.NativeFieldInfoPtr_k_TileDepthInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_TileDepthInfo");
			DeferredLights.NativeFieldInfoPtr_k_DeferredTiledPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_DeferredTiledPass");
			DeferredLights.NativeFieldInfoPtr_k_DeferredStencilPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_DeferredStencilPass");
			DeferredLights.NativeFieldInfoPtr_k_DeferredFogPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_DeferredFogPass");
			DeferredLights.NativeFieldInfoPtr_k_ClearStencilPartial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_ClearStencilPartial");
			DeferredLights.NativeFieldInfoPtr_k_SetupLightConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "k_SetupLightConstants");
			DeferredLights.NativeFieldInfoPtr_kStencilShapeGuard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "kStencilShapeGuard");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSetupLights");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingDeferredPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingDeferredPass");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingTileDepthInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingTileDepthInfo");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLightConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSetupLightConstants");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<UseRenderPass>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<HasDepthPrepass>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<HasNormalPrepass>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<IsOverlay>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_m_AccurateGbufferNormals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_AccurateGbufferNormals");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<TiledDeferredShading>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_MixedLightingSetup_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<MixedLightingSetup>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<UseJobSystem>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<RenderWidth>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<RenderHeight>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<GbufferAttachments>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DeferredInputAttachments>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DeferredInputIsTransient>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthAttachment>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthCopyTexture>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthInfoTexture>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<TileDepthInfoTexture>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<GbufferAttachmentIdentifiers>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<GbufferFormats>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthAttachmentIdentifier>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthCopyTextureIdentifier>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<DepthInfoTextureIdentifier>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "<TileDepthInfoTextureIdentifier>k__BackingField");
			DeferredLights.NativeFieldInfoPtr_m_CachedRenderWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_CachedRenderWidth");
			DeferredLights.NativeFieldInfoPtr_m_CachedRenderHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_CachedRenderHeight");
			DeferredLights.NativeFieldInfoPtr_m_CachedProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_CachedProjectionMatrix");
			DeferredLights.NativeFieldInfoPtr_m_Tilers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_Tilers");
			DeferredLights.NativeFieldInfoPtr_m_TileDataCapacities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_TileDataCapacities");
			DeferredLights.NativeFieldInfoPtr_m_HasTileVisLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_HasTileVisLights");
			DeferredLights.NativeFieldInfoPtr_m_stencilVisLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_stencilVisLights");
			DeferredLights.NativeFieldInfoPtr_m_stencilVisLightOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_stencilVisLightOffsets");
			DeferredLights.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_AdditionalLightsShadowCasterPass");
			DeferredLights.NativeFieldInfoPtr_m_SphereMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_SphereMesh");
			DeferredLights.NativeFieldInfoPtr_m_HemisphereMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_HemisphereMesh");
			DeferredLights.NativeFieldInfoPtr_m_FullscreenMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_FullscreenMesh");
			DeferredLights.NativeFieldInfoPtr_m_MaxDepthRangePerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_MaxDepthRangePerBatch");
			DeferredLights.NativeFieldInfoPtr_m_MaxTilesPerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_MaxTilesPerBatch");
			DeferredLights.NativeFieldInfoPtr_m_MaxPunctualLightPerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_MaxPunctualLightPerBatch");
			DeferredLights.NativeFieldInfoPtr_m_MaxRelLightIndicesPerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_MaxRelLightIndicesPerBatch");
			DeferredLights.NativeFieldInfoPtr_m_TileDepthInfoMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_TileDepthInfoMaterial");
			DeferredLights.NativeFieldInfoPtr_m_TileDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_TileDeferredMaterial");
			DeferredLights.NativeFieldInfoPtr_m_StencilDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_StencilDeferredMaterial");
			DeferredLights.NativeFieldInfoPtr_m_StencilDeferredPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_StencilDeferredPasses");
			DeferredLights.NativeFieldInfoPtr_m_TileDeferredPasses = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_TileDeferredPasses");
			DeferredLights.NativeFieldInfoPtr_m_ScreenToWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ScreenToWorld");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredTiledPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSamplerDeferredTiledPass");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredStencilPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSamplerDeferredStencilPass");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredFogPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSamplerDeferredFogPass");
			DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerClearStencilPartialPass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_ProfilingSamplerClearStencilPartialPass");
			DeferredLights.NativeFieldInfoPtr_m_LightCookieManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "m_LightCookieManager");
			DeferredLights.NativeMethodInfoPtr_get_GBufferAlbedoIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665575);
			DeferredLights.NativeMethodInfoPtr_get_GBufferSpecularMetallicIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665576);
			DeferredLights.NativeMethodInfoPtr_get_GBufferNormalSmoothnessIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665577);
			DeferredLights.NativeMethodInfoPtr_get_GBufferLightingIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665578);
			DeferredLights.NativeMethodInfoPtr_get_GbufferDepthIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665579);
			DeferredLights.NativeMethodInfoPtr_get_GBufferShadowMask_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665580);
			DeferredLights.NativeMethodInfoPtr_get_GBufferRenderingLayers_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665581);
			DeferredLights.NativeMethodInfoPtr_get_GBufferSliceCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665582);
			DeferredLights.NativeMethodInfoPtr_GetGBufferFormat_Internal_GraphicsFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665583);
			DeferredLights.NativeMethodInfoPtr_get_UseShadowMask_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665584);
			DeferredLights.NativeMethodInfoPtr_get_UseRenderingLayers_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665585);
			DeferredLights.NativeMethodInfoPtr_get_UseRenderPass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665586);
			DeferredLights.NativeMethodInfoPtr_set_UseRenderPass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665587);
			DeferredLights.NativeMethodInfoPtr_get_HasDepthPrepass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665588);
			DeferredLights.NativeMethodInfoPtr_set_HasDepthPrepass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665589);
			DeferredLights.NativeMethodInfoPtr_get_HasNormalPrepass_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665590);
			DeferredLights.NativeMethodInfoPtr_set_HasNormalPrepass_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665591);
			DeferredLights.NativeMethodInfoPtr_get_IsOverlay_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665592);
			DeferredLights.NativeMethodInfoPtr_set_IsOverlay_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665593);
			DeferredLights.NativeMethodInfoPtr_get_AccurateGbufferNormals_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665594);
			DeferredLights.NativeMethodInfoPtr_set_AccurateGbufferNormals_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665595);
			DeferredLights.NativeMethodInfoPtr_get_TiledDeferredShading_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665596);
			DeferredLights.NativeMethodInfoPtr_set_TiledDeferredShading_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665597);
			DeferredLights.NativeMethodInfoPtr_get_MixedLightingSetup_Internal_get_MixedLightingSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665598);
			DeferredLights.NativeMethodInfoPtr_set_MixedLightingSetup_Internal_set_Void_MixedLightingSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665599);
			DeferredLights.NativeMethodInfoPtr_get_UseJobSystem_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665600);
			DeferredLights.NativeMethodInfoPtr_set_UseJobSystem_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665601);
			DeferredLights.NativeMethodInfoPtr_get_RenderWidth_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665602);
			DeferredLights.NativeMethodInfoPtr_set_RenderWidth_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665603);
			DeferredLights.NativeMethodInfoPtr_get_RenderHeight_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665604);
			DeferredLights.NativeMethodInfoPtr_set_RenderHeight_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665605);
			DeferredLights.NativeMethodInfoPtr_get_GbufferAttachments_Internal_get_Il2CppStructArray_1_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665606);
			DeferredLights.NativeMethodInfoPtr_set_GbufferAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665607);
			DeferredLights.NativeMethodInfoPtr_get_DeferredInputAttachments_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665608);
			DeferredLights.NativeMethodInfoPtr_set_DeferredInputAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665609);
			DeferredLights.NativeMethodInfoPtr_get_DeferredInputIsTransient_Internal_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665610);
			DeferredLights.NativeMethodInfoPtr_set_DeferredInputIsTransient_Internal_set_Void_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665611);
			DeferredLights.NativeMethodInfoPtr_get_DepthAttachment_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665612);
			DeferredLights.NativeMethodInfoPtr_set_DepthAttachment_Internal_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665613);
			DeferredLights.NativeMethodInfoPtr_get_DepthCopyTexture_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665614);
			DeferredLights.NativeMethodInfoPtr_set_DepthCopyTexture_Internal_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665615);
			DeferredLights.NativeMethodInfoPtr_get_DepthInfoTexture_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665616);
			DeferredLights.NativeMethodInfoPtr_set_DepthInfoTexture_Internal_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665617);
			DeferredLights.NativeMethodInfoPtr_get_TileDepthInfoTexture_Internal_get_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665618);
			DeferredLights.NativeMethodInfoPtr_set_TileDepthInfoTexture_Internal_set_Void_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665619);
			DeferredLights.NativeMethodInfoPtr_get_GbufferAttachmentIdentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665620);
			DeferredLights.NativeMethodInfoPtr_set_GbufferAttachmentIdentifiers_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665621);
			DeferredLights.NativeMethodInfoPtr_get_GbufferFormats_Internal_get_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665622);
			DeferredLights.NativeMethodInfoPtr_set_GbufferFormats_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665623);
			DeferredLights.NativeMethodInfoPtr_get_DepthAttachmentIdentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665624);
			DeferredLights.NativeMethodInfoPtr_set_DepthAttachmentIdentifier_Internal_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665625);
			DeferredLights.NativeMethodInfoPtr_get_DepthCopyTextureIdentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665626);
			DeferredLights.NativeMethodInfoPtr_set_DepthCopyTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665627);
			DeferredLights.NativeMethodInfoPtr_get_DepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665628);
			DeferredLights.NativeMethodInfoPtr_set_DepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665629);
			DeferredLights.NativeMethodInfoPtr_get_TileDepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665630);
			DeferredLights.NativeMethodInfoPtr_set_TileDepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665631);
			DeferredLights.NativeMethodInfoPtr__ctor_Internal_Void_InitParams_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665632);
			DeferredLights.NativeMethodInfoPtr_GetTiler_Internal_byref_DeferredTiler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665633);
			DeferredLights.NativeMethodInfoPtr_SetupLights_Internal_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665634);
			DeferredLights.NativeMethodInfoPtr_ResolveMixedLightingMode_Internal_Void_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665635);
			DeferredLights.NativeMethodInfoPtr_DisableFramebufferFetchInput_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665636);
			DeferredLights.NativeMethodInfoPtr_CreateGbufferAttachments_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665637);
			DeferredLights.NativeMethodInfoPtr_IsRuntimeSupportedThisFrame_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665638);
			DeferredLights.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderingData_AdditionalLightsShadowCasterPass_Boolean_Boolean_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665639);
			DeferredLights.NativeMethodInfoPtr_OnCameraCleanup_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665640);
			DeferredLights.NativeMethodInfoPtr_OverwriteStencil_Internal_Static_StencilState_StencilState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665641);
			DeferredLights.NativeMethodInfoPtr_OverwriteStencil_Internal_Static_RenderStateBlock_RenderStateBlock_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665642);
			DeferredLights.NativeMethodInfoPtr_HasTileLights_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665643);
			DeferredLights.NativeMethodInfoPtr_HasTileDepthRangeExtraPass_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665644);
			DeferredLights.NativeMethodInfoPtr_ExecuteTileDepthInfoPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665645);
			DeferredLights.NativeMethodInfoPtr_ExecuteDownsampleBitmaskPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665646);
			DeferredLights.NativeMethodInfoPtr_ClearStencilPartial_Internal_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665647);
			DeferredLights.NativeMethodInfoPtr_ExecuteDeferredPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665648);
			DeferredLights.NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665649);
			DeferredLights.NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665650);
			DeferredLights.NativeMethodInfoPtr_SetupMatrixConstants_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665651);
			DeferredLights.NativeMethodInfoPtr_SortLights_Private_Void_byref_NativeArray_1_PrePunctualLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665652);
			DeferredLights.NativeMethodInfoPtr_CheckHasTileLights_Private_Boolean_byref_NativeArray_1_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665653);
			DeferredLights.NativeMethodInfoPtr_PrecomputeLights_Private_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_byref_NativeArray_1_VisibleLight_Boolean_Matrix4x4_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665654);
			DeferredLights.NativeMethodInfoPtr_RenderTileLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665655);
			DeferredLights.NativeMethodInfoPtr_HasStencilLightsOfType_Private_Boolean_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665656);
			DeferredLights.NativeMethodInfoPtr_RenderStencilLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665657);
			DeferredLights.NativeMethodInfoPtr_RenderStencilDirectionalLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665658);
			DeferredLights.NativeMethodInfoPtr_RenderStencilPointLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665659);
			DeferredLights.NativeMethodInfoPtr_RenderStencilSpotLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665660);
			DeferredLights.NativeMethodInfoPtr_RenderSSAOBeforeShading_Private_Void_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665661);
			DeferredLights.NativeMethodInfoPtr_RenderFog_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665662);
			DeferredLights.NativeMethodInfoPtr_TrimLights_Private_Int32_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_Int32_Int32_byref_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665663);
			DeferredLights.NativeMethodInfoPtr_StorePunctualLightData_Private_Void_byref_NativeArray_1_uint4_Int32_byref_NativeArray_1_VisibleLight_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665664);
			DeferredLights.NativeMethodInfoPtr_StoreTileData_Private_Void_byref_NativeArray_1_uint4_Int32_UInt32_UInt32_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665665);
			DeferredLights.NativeMethodInfoPtr_IsTileLight_Private_Boolean_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665666);
			DeferredLights.NativeMethodInfoPtr_InitTileDeferredMaterial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665667);
			DeferredLights.NativeMethodInfoPtr_InitStencilDeferredMaterial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665668);
			DeferredLights.NativeMethodInfoPtr_CreateSphereMesh_Private_Static_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665669);
			DeferredLights.NativeMethodInfoPtr_CreateHemisphereMesh_Private_Static_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665670);
			DeferredLights.NativeMethodInfoPtr_CreateFullscreenMesh_Private_Static_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665671);
			DeferredLights.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665672);
			DeferredLights.NativeMethodInfoPtr_PackTileID_Private_Static_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665673);
			DeferredLights.NativeMethodInfoPtr_FloatToUInt_Private_Static_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665674);
			DeferredLights.NativeMethodInfoPtr_Half2ToUInt_Private_Static_UInt32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, 100665675);
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DeferredLights(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001A1B RID: 6683 RVA: 0x00073D44 File Offset: 0x00071F44
		// (set) Token: 0x06001A1C RID: 6684 RVA: 0x00073D6F File Offset: 0x00071F6F
		public unsafe static Il2CppStringArray k_GBufferNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_GBufferNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_GBufferNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001A1D RID: 6685 RVA: 0x00073D84 File Offset: 0x00071F84
		// (set) Token: 0x06001A1E RID: 6686 RVA: 0x00073DAF File Offset: 0x00071FAF
		public unsafe static Il2CppStringArray k_TileDeferredPassNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_TileDeferredPassNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_TileDeferredPassNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x00073DC4 File Offset: 0x00071FC4
		// (set) Token: 0x06001A20 RID: 6688 RVA: 0x00073DEF File Offset: 0x00071FEF
		public unsafe static Il2CppStringArray k_StencilDeferredPassNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_StencilDeferredPassNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_StencilDeferredPassNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x00073E04 File Offset: 0x00072004
		// (set) Token: 0x06001A22 RID: 6690 RVA: 0x00073E22 File Offset: 0x00072022
		public unsafe static ushort k_InvalidLightOffset
		{
			get
			{
				ushort num;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_InvalidLightOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_InvalidLightOffset, (void*)(&value));
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x00073E34 File Offset: 0x00072034
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x00073E54 File Offset: 0x00072054
		public unsafe static string k_SetupLights
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_SetupLights, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_SetupLights, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x00073E6C File Offset: 0x0007206C
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x00073E8C File Offset: 0x0007208C
		public unsafe static string k_DeferredPass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_DeferredPass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_DeferredPass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x00073EA4 File Offset: 0x000720A4
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x00073EC4 File Offset: 0x000720C4
		public unsafe static string k_TileDepthInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_TileDepthInfo, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_TileDepthInfo, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x00073EDC File Offset: 0x000720DC
		// (set) Token: 0x06001A2A RID: 6698 RVA: 0x00073EFC File Offset: 0x000720FC
		public unsafe static string k_DeferredTiledPass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_DeferredTiledPass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_DeferredTiledPass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x00073F14 File Offset: 0x00072114
		// (set) Token: 0x06001A2C RID: 6700 RVA: 0x00073F34 File Offset: 0x00072134
		public unsafe static string k_DeferredStencilPass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_DeferredStencilPass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_DeferredStencilPass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x00073F4C File Offset: 0x0007214C
		// (set) Token: 0x06001A2E RID: 6702 RVA: 0x00073F6C File Offset: 0x0007216C
		public unsafe static string k_DeferredFogPass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_DeferredFogPass, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_DeferredFogPass, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x00073F84 File Offset: 0x00072184
		// (set) Token: 0x06001A30 RID: 6704 RVA: 0x00073FA4 File Offset: 0x000721A4
		public unsafe static string k_ClearStencilPartial
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_ClearStencilPartial, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_ClearStencilPartial, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00073FBC File Offset: 0x000721BC
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x00073FDC File Offset: 0x000721DC
		public unsafe static string k_SetupLightConstants
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_k_SetupLightConstants, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_k_SetupLightConstants, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x00073FF4 File Offset: 0x000721F4
		// (set) Token: 0x06001A34 RID: 6708 RVA: 0x00074012 File Offset: 0x00072212
		public unsafe static float kStencilShapeGuard
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_kStencilShapeGuard, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_kStencilShapeGuard, (void*)(&value));
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x00074024 File Offset: 0x00072224
		// (set) Token: 0x06001A36 RID: 6710 RVA: 0x0007404F File Offset: 0x0007224F
		public unsafe static ProfilingSampler m_ProfilingSetupLights
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLights, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLights, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x00074064 File Offset: 0x00072264
		// (set) Token: 0x06001A38 RID: 6712 RVA: 0x0007408F File Offset: 0x0007228F
		public unsafe static ProfilingSampler m_ProfilingDeferredPass
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingDeferredPass, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingDeferredPass, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x000740A4 File Offset: 0x000722A4
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x000740CF File Offset: 0x000722CF
		public unsafe static ProfilingSampler m_ProfilingTileDepthInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingTileDepthInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingTileDepthInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000740E4 File Offset: 0x000722E4
		// (set) Token: 0x06001A3C RID: 6716 RVA: 0x0007410F File Offset: 0x0007230F
		public unsafe static ProfilingSampler m_ProfilingSetupLightConstants
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLightConstants, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeferredLights.NativeFieldInfoPtr_m_ProfilingSetupLightConstants, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x00074124 File Offset: 0x00072324
		// (set) Token: 0x06001A3E RID: 6718 RVA: 0x0007414C File Offset: 0x0007234C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x00074170 File Offset: 0x00072370
		// (set) Token: 0x06001A40 RID: 6720 RVA: 0x00074198 File Offset: 0x00072398
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001A41 RID: 6721 RVA: 0x000741BC File Offset: 0x000723BC
		// (set) Token: 0x06001A42 RID: 6722 RVA: 0x000741E4 File Offset: 0x000723E4
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00074208 File Offset: 0x00072408
		// (set) Token: 0x06001A44 RID: 6724 RVA: 0x00074230 File Offset: 0x00072430
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x00074254 File Offset: 0x00072454
		// (set) Token: 0x06001A46 RID: 6726 RVA: 0x0007427C File Offset: 0x0007247C
		public unsafe bool m_AccurateGbufferNormals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_AccurateGbufferNormals);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_AccurateGbufferNormals)) = value;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x000742A0 File Offset: 0x000724A0
		// (set) Token: 0x06001A48 RID: 6728 RVA: 0x000742C8 File Offset: 0x000724C8
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x000742EC File Offset: 0x000724EC
		// (set) Token: 0x06001A4A RID: 6730 RVA: 0x00074314 File Offset: 0x00072514
		public unsafe MixedLightingSetup field_Private_MixedLightingSetup_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_MixedLightingSetup_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_MixedLightingSetup_0)) = value;
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x00074338 File Offset: 0x00072538
		// (set) Token: 0x06001A4C RID: 6732 RVA: 0x00074360 File Offset: 0x00072560
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x00074384 File Offset: 0x00072584
		// (set) Token: 0x06001A4E RID: 6734 RVA: 0x000743AC File Offset: 0x000725AC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x000743D0 File Offset: 0x000725D0
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x000743F8 File Offset: 0x000725F8
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0007441C File Offset: 0x0007261C
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x00074450 File Offset: 0x00072650
		public unsafe Il2CppStructArray<RenderTargetHandle> field_Private_Il2CppStructArray_1_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetHandle_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetHandle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetHandle_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001A53 RID: 6739 RVA: 0x00074478 File Offset: 0x00072678
		// (set) Token: 0x06001A54 RID: 6740 RVA: 0x000744AC File Offset: 0x000726AC
		public unsafe Il2CppStructArray<RenderTargetIdentifier> field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x000744D4 File Offset: 0x000726D4
		// (set) Token: 0x06001A56 RID: 6742 RVA: 0x00074508 File Offset: 0x00072708
		public unsafe Il2CppStructArray<bool> field_Private_Il2CppStructArray_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x00074530 File Offset: 0x00072730
		// (set) Token: 0x06001A58 RID: 6744 RVA: 0x00074558 File Offset: 0x00072758
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_0)) = value;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x0007457C File Offset: 0x0007277C
		// (set) Token: 0x06001A5A RID: 6746 RVA: 0x000745A4 File Offset: 0x000727A4
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_1)) = value;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001A5B RID: 6747 RVA: 0x000745C8 File Offset: 0x000727C8
		// (set) Token: 0x06001A5C RID: 6748 RVA: 0x000745F0 File Offset: 0x000727F0
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_2)) = value;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x00074614 File Offset: 0x00072814
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x0007463C File Offset: 0x0007283C
		public unsafe RenderTargetHandle field_Private_RenderTargetHandle_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetHandle_3)) = value;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001A5F RID: 6751 RVA: 0x00074660 File Offset: 0x00072860
		// (set) Token: 0x06001A60 RID: 6752 RVA: 0x00074694 File Offset: 0x00072894
		public unsafe Il2CppStructArray<RenderTargetIdentifier> field_Private_Il2CppStructArray_1_RenderTargetIdentifier_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RenderTargetIdentifier>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x000746BC File Offset: 0x000728BC
		// (set) Token: 0x06001A62 RID: 6754 RVA: 0x000746F0 File Offset: 0x000728F0
		public unsafe Il2CppStructArray<GraphicsFormat> field_Private_Il2CppStructArray_1_GraphicsFormat_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x00074718 File Offset: 0x00072918
		// (set) Token: 0x06001A64 RID: 6756 RVA: 0x00074740 File Offset: 0x00072940
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0)) = value;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001A65 RID: 6757 RVA: 0x00074764 File Offset: 0x00072964
		// (set) Token: 0x06001A66 RID: 6758 RVA: 0x0007478C File Offset: 0x0007298C
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1)) = value;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001A67 RID: 6759 RVA: 0x000747B0 File Offset: 0x000729B0
		// (set) Token: 0x06001A68 RID: 6760 RVA: 0x000747D8 File Offset: 0x000729D8
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2)) = value;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001A69 RID: 6761 RVA: 0x000747FC File Offset: 0x000729FC
		// (set) Token: 0x06001A6A RID: 6762 RVA: 0x00074824 File Offset: 0x00072A24
		public unsafe RenderTargetIdentifier field_Private_RenderTargetIdentifier_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_3)) = value;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x00074848 File Offset: 0x00072A48
		// (set) Token: 0x06001A6C RID: 6764 RVA: 0x00074870 File Offset: 0x00072A70
		public unsafe int m_CachedRenderWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedRenderWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedRenderWidth)) = value;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x00074894 File Offset: 0x00072A94
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x000748BC File Offset: 0x00072ABC
		public unsafe int m_CachedRenderHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedRenderHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedRenderHeight)) = value;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x000748E0 File Offset: 0x00072AE0
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x00074908 File Offset: 0x00072B08
		public unsafe Matrix4x4 m_CachedProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedProjectionMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_CachedProjectionMatrix)) = value;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0007492C File Offset: 0x00072B2C
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x00074960 File Offset: 0x00072B60
		public unsafe Il2CppReferenceArray<DeferredTiler> m_Tilers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_Tilers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DeferredTiler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_Tilers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00074988 File Offset: 0x00072B88
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x000749BC File Offset: 0x00072BBC
		public unsafe Il2CppStructArray<int> m_TileDataCapacities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDataCapacities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDataCapacities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x000749E4 File Offset: 0x00072BE4
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x00074A0C File Offset: 0x00072C0C
		public unsafe bool m_HasTileVisLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_HasTileVisLights);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_HasTileVisLights)) = value;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x00074A30 File Offset: 0x00072C30
		// (set) Token: 0x06001A78 RID: 6776 RVA: 0x00074A62 File Offset: 0x00072C62
		public NativeArray<ushort> m_stencilVisLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_stencilVisLights);
				return new NativeArray<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_stencilVisLights), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x00074A98 File Offset: 0x00072C98
		// (set) Token: 0x06001A7A RID: 6778 RVA: 0x00074ACA File Offset: 0x00072CCA
		public NativeArray<ushort> m_stencilVisLightOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_stencilVisLightOffsets);
				return new NativeArray<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_stencilVisLightOffsets), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x00074B00 File Offset: 0x00072D00
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x00074B34 File Offset: 0x00072D34
		public unsafe AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AdditionalLightsShadowCasterPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x00074B5C File Offset: 0x00072D5C
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x00074B90 File Offset: 0x00072D90
		public unsafe Mesh m_SphereMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_SphereMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_SphereMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x00074BB8 File Offset: 0x00072DB8
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x00074BEC File Offset: 0x00072DEC
		public unsafe Mesh m_HemisphereMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_HemisphereMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_HemisphereMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001A81 RID: 6785 RVA: 0x00074C14 File Offset: 0x00072E14
		// (set) Token: 0x06001A82 RID: 6786 RVA: 0x00074C48 File Offset: 0x00072E48
		public unsafe Mesh m_FullscreenMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_FullscreenMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_FullscreenMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x00074C70 File Offset: 0x00072E70
		// (set) Token: 0x06001A84 RID: 6788 RVA: 0x00074C98 File Offset: 0x00072E98
		public unsafe int m_MaxDepthRangePerBatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxDepthRangePerBatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxDepthRangePerBatch)) = value;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x00074CBC File Offset: 0x00072EBC
		// (set) Token: 0x06001A86 RID: 6790 RVA: 0x00074CE4 File Offset: 0x00072EE4
		public unsafe int m_MaxTilesPerBatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxTilesPerBatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxTilesPerBatch)) = value;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x00074D08 File Offset: 0x00072F08
		// (set) Token: 0x06001A88 RID: 6792 RVA: 0x00074D30 File Offset: 0x00072F30
		public unsafe int m_MaxPunctualLightPerBatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxPunctualLightPerBatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxPunctualLightPerBatch)) = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001A89 RID: 6793 RVA: 0x00074D54 File Offset: 0x00072F54
		// (set) Token: 0x06001A8A RID: 6794 RVA: 0x00074D7C File Offset: 0x00072F7C
		public unsafe int m_MaxRelLightIndicesPerBatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxRelLightIndicesPerBatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_MaxRelLightIndicesPerBatch)) = value;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x00074DA0 File Offset: 0x00072FA0
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x00074DD4 File Offset: 0x00072FD4
		public unsafe Material m_TileDepthInfoMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDepthInfoMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDepthInfoMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x00074DFC File Offset: 0x00072FFC
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x00074E30 File Offset: 0x00073030
		public unsafe Material m_TileDeferredMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDeferredMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x00074E58 File Offset: 0x00073058
		// (set) Token: 0x06001A90 RID: 6800 RVA: 0x00074E8C File Offset: 0x0007308C
		public unsafe Material m_StencilDeferredMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_StencilDeferredMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_StencilDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x00074EB4 File Offset: 0x000730B4
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x00074EE8 File Offset: 0x000730E8
		public unsafe Il2CppStructArray<int> m_StencilDeferredPasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_StencilDeferredPasses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_StencilDeferredPasses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x00074F10 File Offset: 0x00073110
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x00074F44 File Offset: 0x00073144
		public unsafe Il2CppStructArray<int> m_TileDeferredPasses
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDeferredPasses);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_TileDeferredPasses), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x00074F6C File Offset: 0x0007316C
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x00074FA0 File Offset: 0x000731A0
		public unsafe Il2CppStructArray<Matrix4x4> m_ScreenToWorld
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ScreenToWorld);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ScreenToWorld), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x00074FC8 File Offset: 0x000731C8
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x00074FFC File Offset: 0x000731FC
		public unsafe ProfilingSampler m_ProfilingSamplerDeferredTiledPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredTiledPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredTiledPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x00075024 File Offset: 0x00073224
		// (set) Token: 0x06001A9A RID: 6810 RVA: 0x00075058 File Offset: 0x00073258
		public unsafe ProfilingSampler m_ProfilingSamplerDeferredStencilPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredStencilPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredStencilPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x00075080 File Offset: 0x00073280
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x000750B4 File Offset: 0x000732B4
		public unsafe ProfilingSampler m_ProfilingSamplerDeferredFogPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredFogPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerDeferredFogPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000750DC File Offset: 0x000732DC
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x00075110 File Offset: 0x00073310
		public unsafe ProfilingSampler m_ProfilingSamplerClearStencilPartialPass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerClearStencilPartialPass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_ProfilingSamplerClearStencilPartialPass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x00075138 File Offset: 0x00073338
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x0007516C File Offset: 0x0007336C
		public unsafe LightCookieManager m_LightCookieManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_LightCookieManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.NativeFieldInfoPtr_m_LightCookieManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001249 RID: 4681
		private static readonly IntPtr NativeFieldInfoPtr_k_GBufferNames;

		// Token: 0x0400124A RID: 4682
		private static readonly IntPtr NativeFieldInfoPtr_k_TileDeferredPassNames;

		// Token: 0x0400124B RID: 4683
		private static readonly IntPtr NativeFieldInfoPtr_k_StencilDeferredPassNames;

		// Token: 0x0400124C RID: 4684
		private static readonly IntPtr NativeFieldInfoPtr_k_InvalidLightOffset;

		// Token: 0x0400124D RID: 4685
		private static readonly IntPtr NativeFieldInfoPtr_k_SetupLights;

		// Token: 0x0400124E RID: 4686
		private static readonly IntPtr NativeFieldInfoPtr_k_DeferredPass;

		// Token: 0x0400124F RID: 4687
		private static readonly IntPtr NativeFieldInfoPtr_k_TileDepthInfo;

		// Token: 0x04001250 RID: 4688
		private static readonly IntPtr NativeFieldInfoPtr_k_DeferredTiledPass;

		// Token: 0x04001251 RID: 4689
		private static readonly IntPtr NativeFieldInfoPtr_k_DeferredStencilPass;

		// Token: 0x04001252 RID: 4690
		private static readonly IntPtr NativeFieldInfoPtr_k_DeferredFogPass;

		// Token: 0x04001253 RID: 4691
		private static readonly IntPtr NativeFieldInfoPtr_k_ClearStencilPartial;

		// Token: 0x04001254 RID: 4692
		private static readonly IntPtr NativeFieldInfoPtr_k_SetupLightConstants;

		// Token: 0x04001255 RID: 4693
		private static readonly IntPtr NativeFieldInfoPtr_kStencilShapeGuard;

		// Token: 0x04001256 RID: 4694
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSetupLights;

		// Token: 0x04001257 RID: 4695
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingDeferredPass;

		// Token: 0x04001258 RID: 4696
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingTileDepthInfo;

		// Token: 0x04001259 RID: 4697
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSetupLightConstants;

		// Token: 0x0400125A RID: 4698
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400125B RID: 4699
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400125C RID: 4700
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400125D RID: 4701
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x0400125E RID: 4702
		private static readonly IntPtr NativeFieldInfoPtr_m_AccurateGbufferNormals;

		// Token: 0x0400125F RID: 4703
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04001260 RID: 4704
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MixedLightingSetup_0;

		// Token: 0x04001261 RID: 4705
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x04001262 RID: 4706
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001263 RID: 4707
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04001264 RID: 4708
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetHandle_0;

		// Token: 0x04001265 RID: 4709
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x04001266 RID: 4710
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0;

		// Token: 0x04001267 RID: 4711
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_0;

		// Token: 0x04001268 RID: 4712
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_1;

		// Token: 0x04001269 RID: 4713
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_2;

		// Token: 0x0400126A RID: 4714
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetHandle_3;

		// Token: 0x0400126B RID: 4715
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_RenderTargetIdentifier_1;

		// Token: 0x0400126C RID: 4716
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x0400126D RID: 4717
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_0;

		// Token: 0x0400126E RID: 4718
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_1;

		// Token: 0x0400126F RID: 4719
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_2;

		// Token: 0x04001270 RID: 4720
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RenderTargetIdentifier_3;

		// Token: 0x04001271 RID: 4721
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedRenderWidth;

		// Token: 0x04001272 RID: 4722
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedRenderHeight;

		// Token: 0x04001273 RID: 4723
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedProjectionMatrix;

		// Token: 0x04001274 RID: 4724
		private static readonly IntPtr NativeFieldInfoPtr_m_Tilers;

		// Token: 0x04001275 RID: 4725
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDataCapacities;

		// Token: 0x04001276 RID: 4726
		private static readonly IntPtr NativeFieldInfoPtr_m_HasTileVisLights;

		// Token: 0x04001277 RID: 4727
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilVisLights;

		// Token: 0x04001278 RID: 4728
		private static readonly IntPtr NativeFieldInfoPtr_m_stencilVisLightOffsets;

		// Token: 0x04001279 RID: 4729
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowCasterPass;

		// Token: 0x0400127A RID: 4730
		private static readonly IntPtr NativeFieldInfoPtr_m_SphereMesh;

		// Token: 0x0400127B RID: 4731
		private static readonly IntPtr NativeFieldInfoPtr_m_HemisphereMesh;

		// Token: 0x0400127C RID: 4732
		private static readonly IntPtr NativeFieldInfoPtr_m_FullscreenMesh;

		// Token: 0x0400127D RID: 4733
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxDepthRangePerBatch;

		// Token: 0x0400127E RID: 4734
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxTilesPerBatch;

		// Token: 0x0400127F RID: 4735
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxPunctualLightPerBatch;

		// Token: 0x04001280 RID: 4736
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxRelLightIndicesPerBatch;

		// Token: 0x04001281 RID: 4737
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDepthInfoMaterial;

		// Token: 0x04001282 RID: 4738
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDeferredMaterial;

		// Token: 0x04001283 RID: 4739
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilDeferredMaterial;

		// Token: 0x04001284 RID: 4740
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilDeferredPasses;

		// Token: 0x04001285 RID: 4741
		private static readonly IntPtr NativeFieldInfoPtr_m_TileDeferredPasses;

		// Token: 0x04001286 RID: 4742
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenToWorld;

		// Token: 0x04001287 RID: 4743
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerDeferredTiledPass;

		// Token: 0x04001288 RID: 4744
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerDeferredStencilPass;

		// Token: 0x04001289 RID: 4745
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerDeferredFogPass;

		// Token: 0x0400128A RID: 4746
		private static readonly IntPtr NativeFieldInfoPtr_m_ProfilingSamplerClearStencilPartialPass;

		// Token: 0x0400128B RID: 4747
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCookieManager;

		// Token: 0x0400128C RID: 4748
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferAlbedoIndex_Internal_get_Int32_0;

		// Token: 0x0400128D RID: 4749
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferSpecularMetallicIndex_Internal_get_Int32_0;

		// Token: 0x0400128E RID: 4750
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferNormalSmoothnessIndex_Internal_get_Int32_0;

		// Token: 0x0400128F RID: 4751
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferLightingIndex_Internal_get_Int32_0;

		// Token: 0x04001290 RID: 4752
		private static readonly IntPtr NativeMethodInfoPtr_get_GbufferDepthIndex_Internal_get_Int32_0;

		// Token: 0x04001291 RID: 4753
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferShadowMask_Internal_get_Int32_0;

		// Token: 0x04001292 RID: 4754
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferRenderingLayers_Internal_get_Int32_0;

		// Token: 0x04001293 RID: 4755
		private static readonly IntPtr NativeMethodInfoPtr_get_GBufferSliceCount_Internal_get_Int32_0;

		// Token: 0x04001294 RID: 4756
		private static readonly IntPtr NativeMethodInfoPtr_GetGBufferFormat_Internal_GraphicsFormat_Int32_0;

		// Token: 0x04001295 RID: 4757
		private static readonly IntPtr NativeMethodInfoPtr_get_UseShadowMask_Internal_get_Boolean_0;

		// Token: 0x04001296 RID: 4758
		private static readonly IntPtr NativeMethodInfoPtr_get_UseRenderingLayers_Internal_get_Boolean_0;

		// Token: 0x04001297 RID: 4759
		private static readonly IntPtr NativeMethodInfoPtr_get_UseRenderPass_Internal_get_Boolean_0;

		// Token: 0x04001298 RID: 4760
		private static readonly IntPtr NativeMethodInfoPtr_set_UseRenderPass_Internal_set_Void_Boolean_0;

		// Token: 0x04001299 RID: 4761
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDepthPrepass_Internal_get_Boolean_0;

		// Token: 0x0400129A RID: 4762
		private static readonly IntPtr NativeMethodInfoPtr_set_HasDepthPrepass_Internal_set_Void_Boolean_0;

		// Token: 0x0400129B RID: 4763
		private static readonly IntPtr NativeMethodInfoPtr_get_HasNormalPrepass_Internal_get_Boolean_0;

		// Token: 0x0400129C RID: 4764
		private static readonly IntPtr NativeMethodInfoPtr_set_HasNormalPrepass_Internal_set_Void_Boolean_0;

		// Token: 0x0400129D RID: 4765
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOverlay_Internal_get_Boolean_0;

		// Token: 0x0400129E RID: 4766
		private static readonly IntPtr NativeMethodInfoPtr_set_IsOverlay_Internal_set_Void_Boolean_0;

		// Token: 0x0400129F RID: 4767
		private static readonly IntPtr NativeMethodInfoPtr_get_AccurateGbufferNormals_Internal_get_Boolean_0;

		// Token: 0x040012A0 RID: 4768
		private static readonly IntPtr NativeMethodInfoPtr_set_AccurateGbufferNormals_Internal_set_Void_Boolean_0;

		// Token: 0x040012A1 RID: 4769
		private static readonly IntPtr NativeMethodInfoPtr_get_TiledDeferredShading_Internal_get_Boolean_0;

		// Token: 0x040012A2 RID: 4770
		private static readonly IntPtr NativeMethodInfoPtr_set_TiledDeferredShading_Internal_set_Void_Boolean_0;

		// Token: 0x040012A3 RID: 4771
		private static readonly IntPtr NativeMethodInfoPtr_get_MixedLightingSetup_Internal_get_MixedLightingSetup_0;

		// Token: 0x040012A4 RID: 4772
		private static readonly IntPtr NativeMethodInfoPtr_set_MixedLightingSetup_Internal_set_Void_MixedLightingSetup_0;

		// Token: 0x040012A5 RID: 4773
		private static readonly IntPtr NativeMethodInfoPtr_get_UseJobSystem_Internal_get_Boolean_0;

		// Token: 0x040012A6 RID: 4774
		private static readonly IntPtr NativeMethodInfoPtr_set_UseJobSystem_Internal_set_Void_Boolean_0;

		// Token: 0x040012A7 RID: 4775
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderWidth_Internal_get_Int32_0;

		// Token: 0x040012A8 RID: 4776
		private static readonly IntPtr NativeMethodInfoPtr_set_RenderWidth_Internal_set_Void_Int32_0;

		// Token: 0x040012A9 RID: 4777
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderHeight_Internal_get_Int32_0;

		// Token: 0x040012AA RID: 4778
		private static readonly IntPtr NativeMethodInfoPtr_set_RenderHeight_Internal_set_Void_Int32_0;

		// Token: 0x040012AB RID: 4779
		private static readonly IntPtr NativeMethodInfoPtr_get_GbufferAttachments_Internal_get_Il2CppStructArray_1_RenderTargetHandle_0;

		// Token: 0x040012AC RID: 4780
		private static readonly IntPtr NativeMethodInfoPtr_set_GbufferAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetHandle_0;

		// Token: 0x040012AD RID: 4781
		private static readonly IntPtr NativeMethodInfoPtr_get_DeferredInputAttachments_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040012AE RID: 4782
		private static readonly IntPtr NativeMethodInfoPtr_set_DeferredInputAttachments_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040012AF RID: 4783
		private static readonly IntPtr NativeMethodInfoPtr_get_DeferredInputIsTransient_Internal_get_Il2CppStructArray_1_Boolean_0;

		// Token: 0x040012B0 RID: 4784
		private static readonly IntPtr NativeMethodInfoPtr_set_DeferredInputIsTransient_Internal_set_Void_Il2CppStructArray_1_Boolean_0;

		// Token: 0x040012B1 RID: 4785
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthAttachment_Internal_get_RenderTargetHandle_0;

		// Token: 0x040012B2 RID: 4786
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthAttachment_Internal_set_Void_RenderTargetHandle_0;

		// Token: 0x040012B3 RID: 4787
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthCopyTexture_Internal_get_RenderTargetHandle_0;

		// Token: 0x040012B4 RID: 4788
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthCopyTexture_Internal_set_Void_RenderTargetHandle_0;

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthInfoTexture_Internal_get_RenderTargetHandle_0;

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthInfoTexture_Internal_set_Void_RenderTargetHandle_0;

		// Token: 0x040012B7 RID: 4791
		private static readonly IntPtr NativeMethodInfoPtr_get_TileDepthInfoTexture_Internal_get_RenderTargetHandle_0;

		// Token: 0x040012B8 RID: 4792
		private static readonly IntPtr NativeMethodInfoPtr_set_TileDepthInfoTexture_Internal_set_Void_RenderTargetHandle_0;

		// Token: 0x040012B9 RID: 4793
		private static readonly IntPtr NativeMethodInfoPtr_get_GbufferAttachmentIdentifiers_Internal_get_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040012BA RID: 4794
		private static readonly IntPtr NativeMethodInfoPtr_set_GbufferAttachmentIdentifiers_Internal_set_Void_Il2CppStructArray_1_RenderTargetIdentifier_0;

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeMethodInfoPtr_get_GbufferFormats_Internal_get_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeMethodInfoPtr_set_GbufferFormats_Internal_set_Void_Il2CppStructArray_1_GraphicsFormat_0;

		// Token: 0x040012BD RID: 4797
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthAttachmentIdentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040012BE RID: 4798
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthAttachmentIdentifier_Internal_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040012BF RID: 4799
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthCopyTextureIdentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040012C0 RID: 4800
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthCopyTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040012C1 RID: 4801
		private static readonly IntPtr NativeMethodInfoPtr_get_DepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040012C2 RID: 4802
		private static readonly IntPtr NativeMethodInfoPtr_set_DepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040012C3 RID: 4803
		private static readonly IntPtr NativeMethodInfoPtr_get_TileDepthInfoTextureIdentifier_Internal_get_RenderTargetIdentifier_0;

		// Token: 0x040012C4 RID: 4804
		private static readonly IntPtr NativeMethodInfoPtr_set_TileDepthInfoTextureIdentifier_Internal_set_Void_RenderTargetIdentifier_0;

		// Token: 0x040012C5 RID: 4805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_InitParams_Boolean_0;

		// Token: 0x040012C6 RID: 4806
		private static readonly IntPtr NativeMethodInfoPtr_GetTiler_Internal_byref_DeferredTiler_Int32_0;

		// Token: 0x040012C7 RID: 4807
		private static readonly IntPtr NativeMethodInfoPtr_SetupLights_Internal_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040012C8 RID: 4808
		private static readonly IntPtr NativeMethodInfoPtr_ResolveMixedLightingMode_Internal_Void_byref_RenderingData_0;

		// Token: 0x040012C9 RID: 4809
		private static readonly IntPtr NativeMethodInfoPtr_DisableFramebufferFetchInput_Internal_Void_0;

		// Token: 0x040012CA RID: 4810
		private static readonly IntPtr NativeMethodInfoPtr_CreateGbufferAttachments_Internal_Void_0;

		// Token: 0x040012CB RID: 4811
		private static readonly IntPtr NativeMethodInfoPtr_IsRuntimeSupportedThisFrame_Internal_Boolean_0;

		// Token: 0x040012CC RID: 4812
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_byref_RenderingData_AdditionalLightsShadowCasterPass_Boolean_Boolean_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_RenderTargetHandle_0;

		// Token: 0x040012CD RID: 4813
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Void_CommandBuffer_0;

		// Token: 0x040012CE RID: 4814
		private static readonly IntPtr NativeMethodInfoPtr_OverwriteStencil_Internal_Static_StencilState_StencilState_Int32_0;

		// Token: 0x040012CF RID: 4815
		private static readonly IntPtr NativeMethodInfoPtr_OverwriteStencil_Internal_Static_RenderStateBlock_RenderStateBlock_Int32_Int32_0;

		// Token: 0x040012D0 RID: 4816
		private static readonly IntPtr NativeMethodInfoPtr_HasTileLights_Internal_Boolean_0;

		// Token: 0x040012D1 RID: 4817
		private static readonly IntPtr NativeMethodInfoPtr_HasTileDepthRangeExtraPass_Internal_Boolean_0;

		// Token: 0x040012D2 RID: 4818
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteTileDepthInfoPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040012D3 RID: 4819
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDownsampleBitmaskPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040012D4 RID: 4820
		private static readonly IntPtr NativeMethodInfoPtr_ClearStencilPartial_Internal_Void_CommandBuffer_0;

		// Token: 0x040012D5 RID: 4821
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDeferredPass_Internal_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x040012D6 RID: 4822
		private static readonly IntPtr NativeMethodInfoPtr_SetupShaderLightConstants_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012D7 RID: 4823
		private static readonly IntPtr NativeMethodInfoPtr_SetupMainLightConstants_Private_Void_CommandBuffer_byref_LightData_0;

		// Token: 0x040012D8 RID: 4824
		private static readonly IntPtr NativeMethodInfoPtr_SetupMatrixConstants_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012D9 RID: 4825
		private static readonly IntPtr NativeMethodInfoPtr_SortLights_Private_Void_byref_NativeArray_1_PrePunctualLight_0;

		// Token: 0x040012DA RID: 4826
		private static readonly IntPtr NativeMethodInfoPtr_CheckHasTileLights_Private_Boolean_byref_NativeArray_1_VisibleLight_0;

		// Token: 0x040012DB RID: 4827
		private static readonly IntPtr NativeMethodInfoPtr_PrecomputeLights_Private_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_byref_NativeArray_1_VisibleLight_Boolean_Matrix4x4_Boolean_Single_0;

		// Token: 0x040012DC RID: 4828
		private static readonly IntPtr NativeMethodInfoPtr_RenderTileLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012DD RID: 4829
		private static readonly IntPtr NativeMethodInfoPtr_HasStencilLightsOfType_Private_Boolean_LightType_0;

		// Token: 0x040012DE RID: 4830
		private static readonly IntPtr NativeMethodInfoPtr_RenderStencilLights_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012DF RID: 4831
		private static readonly IntPtr NativeMethodInfoPtr_RenderStencilDirectionalLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_Int32_0;

		// Token: 0x040012E0 RID: 4832
		private static readonly IntPtr NativeMethodInfoPtr_RenderStencilPointLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0;

		// Token: 0x040012E1 RID: 4833
		private static readonly IntPtr NativeMethodInfoPtr_RenderStencilSpotLights_Private_Void_CommandBuffer_byref_RenderingData_NativeArray_1_VisibleLight_0;

		// Token: 0x040012E2 RID: 4834
		private static readonly IntPtr NativeMethodInfoPtr_RenderSSAOBeforeShading_Private_Void_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012E3 RID: 4835
		private static readonly IntPtr NativeMethodInfoPtr_RenderFog_Private_Void_ScriptableRenderContext_CommandBuffer_byref_RenderingData_0;

		// Token: 0x040012E4 RID: 4836
		private static readonly IntPtr NativeMethodInfoPtr_TrimLights_Private_Int32_byref_NativeArray_1_UInt16_byref_NativeArray_1_UInt16_Int32_Int32_byref_BitArray_0;

		// Token: 0x040012E5 RID: 4837
		private static readonly IntPtr NativeMethodInfoPtr_StorePunctualLightData_Private_Void_byref_NativeArray_1_uint4_Int32_byref_NativeArray_1_VisibleLight_Int32_0;

		// Token: 0x040012E6 RID: 4838
		private static readonly IntPtr NativeMethodInfoPtr_StoreTileData_Private_Void_byref_NativeArray_1_uint4_Int32_UInt32_UInt32_UInt16_UInt16_0;

		// Token: 0x040012E7 RID: 4839
		private static readonly IntPtr NativeMethodInfoPtr_IsTileLight_Private_Boolean_VisibleLight_0;

		// Token: 0x040012E8 RID: 4840
		private static readonly IntPtr NativeMethodInfoPtr_InitTileDeferredMaterial_Private_Void_0;

		// Token: 0x040012E9 RID: 4841
		private static readonly IntPtr NativeMethodInfoPtr_InitStencilDeferredMaterial_Private_Void_0;

		// Token: 0x040012EA RID: 4842
		private static readonly IntPtr NativeMethodInfoPtr_CreateSphereMesh_Private_Static_Mesh_0;

		// Token: 0x040012EB RID: 4843
		private static readonly IntPtr NativeMethodInfoPtr_CreateHemisphereMesh_Private_Static_Mesh_0;

		// Token: 0x040012EC RID: 4844
		private static readonly IntPtr NativeMethodInfoPtr_CreateFullscreenMesh_Private_Static_Mesh_0;

		// Token: 0x040012ED RID: 4845
		private static readonly IntPtr NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x040012EE RID: 4846
		private static readonly IntPtr NativeMethodInfoPtr_PackTileID_Private_Static_UInt32_UInt32_UInt32_0;

		// Token: 0x040012EF RID: 4847
		private static readonly IntPtr NativeMethodInfoPtr_FloatToUInt_Private_Static_UInt32_Single_0;

		// Token: 0x040012F0 RID: 4848
		private static readonly IntPtr NativeMethodInfoPtr_Half2ToUInt_Private_Static_UInt32_Single_Single_0;

		// Token: 0x020001A4 RID: 420
		public static class ShaderConstants : Object
		{
			// Token: 0x06001AA1 RID: 6817 RVA: 0x00075194 File Offset: 0x00073394
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderConstants()
			{
				Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "ShaderConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr);
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_StencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_StencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_StencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitPunctualStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitPunctualStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitPunctualStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitPunctualStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitPunctualStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitPunctualStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitDirStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitDirStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LitDirStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitDirStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitDirStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SimpleLitDirStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_ClearStencilRef");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_ClearStencilReadMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_ClearStencilWriteMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr_UDepthRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "UDepthRanges");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRanges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DepthRanges");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DownsamplingWidth");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DownsamplingHeight");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SourceShiftX");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SourceShiftY");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_TileShiftX");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_TileShiftY");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__tileXCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_tileXCount");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRangeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DepthRangeOffset");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__BitmaskTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_BitmaskTex");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr_UTileList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "UTileList");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_TileList");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr_UPunctualLightBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "UPunctualLightBuffer");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__PunctualLightBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_PunctualLightBuffer");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr_URelLightList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "URelLightList");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__RelLightList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_RelLightList");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_TilePixelWidth");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_TilePixelHeight");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__InstanceOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_InstanceOffset");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DepthTex");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTexSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_DepthTexSize");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__ScreenToWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_ScreenToWorld");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_unproject0");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_unproject1");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_MainLightPosition");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_MainLightColor");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_MainLightLayerMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SpotLightScale");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SpotLightBias");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightGuard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_SpotLightGuard");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightPosWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightPosWS");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightColor");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightAttenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightAttenuation");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightOcclusionProbInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightOcclusionProbInfo");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightDirection");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightFlags");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__ShadowLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_ShadowLightIndex");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_LightLayerMask");
				DeferredLights.ShaderConstants.NativeFieldInfoPtr__CookieLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.ShaderConstants>.NativeClassPtr, "_CookieLightIndex");
			}

			// Token: 0x06001AA2 RID: 6818 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000985 RID: 2437
			// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000756C0 File Offset: 0x000738C0
			// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000756DE File Offset: 0x000738DE
			public unsafe static int _LitStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000986 RID: 2438
			// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000756F0 File Offset: 0x000738F0
			// (set) Token: 0x06001AA6 RID: 6822 RVA: 0x0007570E File Offset: 0x0007390E
			public unsafe static int _LitStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x17000987 RID: 2439
			// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x00075720 File Offset: 0x00073920
			// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x0007573E File Offset: 0x0007393E
			public unsafe static int _LitStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x17000988 RID: 2440
			// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x00075750 File Offset: 0x00073950
			// (set) Token: 0x06001AAA RID: 6826 RVA: 0x0007576E File Offset: 0x0007396E
			public unsafe static int _SimpleLitStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000989 RID: 2441
			// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00075780 File Offset: 0x00073980
			// (set) Token: 0x06001AAC RID: 6828 RVA: 0x0007579E File Offset: 0x0007399E
			public unsafe static int _SimpleLitStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x1700098A RID: 2442
			// (get) Token: 0x06001AAD RID: 6829 RVA: 0x000757B0 File Offset: 0x000739B0
			// (set) Token: 0x06001AAE RID: 6830 RVA: 0x000757CE File Offset: 0x000739CE
			public unsafe static int _SimpleLitStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x1700098B RID: 2443
			// (get) Token: 0x06001AAF RID: 6831 RVA: 0x000757E0 File Offset: 0x000739E0
			// (set) Token: 0x06001AB0 RID: 6832 RVA: 0x000757FE File Offset: 0x000739FE
			public unsafe static int _StencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilRef, (void*)(&value));
				}
			}

			// Token: 0x1700098C RID: 2444
			// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x00075810 File Offset: 0x00073A10
			// (set) Token: 0x06001AB2 RID: 6834 RVA: 0x0007582E File Offset: 0x00073A2E
			public unsafe static int _StencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x1700098D RID: 2445
			// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x00075840 File Offset: 0x00073A40
			// (set) Token: 0x06001AB4 RID: 6836 RVA: 0x0007585E File Offset: 0x00073A5E
			public unsafe static int _StencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__StencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x1700098E RID: 2446
			// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x00075870 File Offset: 0x00073A70
			// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x0007588E File Offset: 0x00073A8E
			public unsafe static int _LitPunctualStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilRef, (void*)(&value));
				}
			}

			// Token: 0x1700098F RID: 2447
			// (get) Token: 0x06001AB7 RID: 6839 RVA: 0x000758A0 File Offset: 0x00073AA0
			// (set) Token: 0x06001AB8 RID: 6840 RVA: 0x000758BE File Offset: 0x00073ABE
			public unsafe static int _LitPunctualStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x17000990 RID: 2448
			// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x000758D0 File Offset: 0x00073AD0
			// (set) Token: 0x06001ABA RID: 6842 RVA: 0x000758EE File Offset: 0x00073AEE
			public unsafe static int _LitPunctualStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitPunctualStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x17000991 RID: 2449
			// (get) Token: 0x06001ABB RID: 6843 RVA: 0x00075900 File Offset: 0x00073B00
			// (set) Token: 0x06001ABC RID: 6844 RVA: 0x0007591E File Offset: 0x00073B1E
			public unsafe static int _SimpleLitPunctualStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000992 RID: 2450
			// (get) Token: 0x06001ABD RID: 6845 RVA: 0x00075930 File Offset: 0x00073B30
			// (set) Token: 0x06001ABE RID: 6846 RVA: 0x0007594E File Offset: 0x00073B4E
			public unsafe static int _SimpleLitPunctualStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x17000993 RID: 2451
			// (get) Token: 0x06001ABF RID: 6847 RVA: 0x00075960 File Offset: 0x00073B60
			// (set) Token: 0x06001AC0 RID: 6848 RVA: 0x0007597E File Offset: 0x00073B7E
			public unsafe static int _SimpleLitPunctualStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitPunctualStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x17000994 RID: 2452
			// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00075990 File Offset: 0x00073B90
			// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x000759AE File Offset: 0x00073BAE
			public unsafe static int _LitDirStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000995 RID: 2453
			// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x000759C0 File Offset: 0x00073BC0
			// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x000759DE File Offset: 0x00073BDE
			public unsafe static int _LitDirStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x17000996 RID: 2454
			// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x000759F0 File Offset: 0x00073BF0
			// (set) Token: 0x06001AC6 RID: 6854 RVA: 0x00075A0E File Offset: 0x00073C0E
			public unsafe static int _LitDirStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LitDirStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x17000997 RID: 2455
			// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x00075A20 File Offset: 0x00073C20
			// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x00075A3E File Offset: 0x00073C3E
			public unsafe static int _SimpleLitDirStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilRef, (void*)(&value));
				}
			}

			// Token: 0x17000998 RID: 2456
			// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00075A50 File Offset: 0x00073C50
			// (set) Token: 0x06001ACA RID: 6858 RVA: 0x00075A6E File Offset: 0x00073C6E
			public unsafe static int _SimpleLitDirStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x17000999 RID: 2457
			// (get) Token: 0x06001ACB RID: 6859 RVA: 0x00075A80 File Offset: 0x00073C80
			// (set) Token: 0x06001ACC RID: 6860 RVA: 0x00075A9E File Offset: 0x00073C9E
			public unsafe static int _SimpleLitDirStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SimpleLitDirStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x1700099A RID: 2458
			// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00075AB0 File Offset: 0x00073CB0
			// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00075ACE File Offset: 0x00073CCE
			public unsafe static int _ClearStencilRef
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilRef, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilRef, (void*)(&value));
				}
			}

			// Token: 0x1700099B RID: 2459
			// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00075AE0 File Offset: 0x00073CE0
			// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x00075AFE File Offset: 0x00073CFE
			public unsafe static int _ClearStencilReadMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilReadMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilReadMask, (void*)(&value));
				}
			}

			// Token: 0x1700099C RID: 2460
			// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x00075B10 File Offset: 0x00073D10
			// (set) Token: 0x06001AD2 RID: 6866 RVA: 0x00075B2E File Offset: 0x00073D2E
			public unsafe static int _ClearStencilWriteMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilWriteMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ClearStencilWriteMask, (void*)(&value));
				}
			}

			// Token: 0x1700099D RID: 2461
			// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x00075B40 File Offset: 0x00073D40
			// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x00075B5E File Offset: 0x00073D5E
			public unsafe static int UDepthRanges
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UDepthRanges, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UDepthRanges, (void*)(&value));
				}
			}

			// Token: 0x1700099E RID: 2462
			// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x00075B70 File Offset: 0x00073D70
			// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x00075B8E File Offset: 0x00073D8E
			public unsafe static int _DepthRanges
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRanges, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRanges, (void*)(&value));
				}
			}

			// Token: 0x1700099F RID: 2463
			// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x00075BA0 File Offset: 0x00073DA0
			// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x00075BBE File Offset: 0x00073DBE
			public unsafe static int _DownsamplingWidth
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingWidth, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingWidth, (void*)(&value));
				}
			}

			// Token: 0x170009A0 RID: 2464
			// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x00075BD0 File Offset: 0x00073DD0
			// (set) Token: 0x06001ADA RID: 6874 RVA: 0x00075BEE File Offset: 0x00073DEE
			public unsafe static int _DownsamplingHeight
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingHeight, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DownsamplingHeight, (void*)(&value));
				}
			}

			// Token: 0x170009A1 RID: 2465
			// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00075C00 File Offset: 0x00073E00
			// (set) Token: 0x06001ADC RID: 6876 RVA: 0x00075C1E File Offset: 0x00073E1E
			public unsafe static int _SourceShiftX
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftX, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftX, (void*)(&value));
				}
			}

			// Token: 0x170009A2 RID: 2466
			// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00075C30 File Offset: 0x00073E30
			// (set) Token: 0x06001ADE RID: 6878 RVA: 0x00075C4E File Offset: 0x00073E4E
			public unsafe static int _SourceShiftY
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftY, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SourceShiftY, (void*)(&value));
				}
			}

			// Token: 0x170009A3 RID: 2467
			// (get) Token: 0x06001ADF RID: 6879 RVA: 0x00075C60 File Offset: 0x00073E60
			// (set) Token: 0x06001AE0 RID: 6880 RVA: 0x00075C7E File Offset: 0x00073E7E
			public unsafe static int _TileShiftX
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftX, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftX, (void*)(&value));
				}
			}

			// Token: 0x170009A4 RID: 2468
			// (get) Token: 0x06001AE1 RID: 6881 RVA: 0x00075C90 File Offset: 0x00073E90
			// (set) Token: 0x06001AE2 RID: 6882 RVA: 0x00075CAE File Offset: 0x00073EAE
			public unsafe static int _TileShiftY
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftY, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileShiftY, (void*)(&value));
				}
			}

			// Token: 0x170009A5 RID: 2469
			// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00075CC0 File Offset: 0x00073EC0
			// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x00075CDE File Offset: 0x00073EDE
			public unsafe static int _tileXCount
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__tileXCount, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__tileXCount, (void*)(&value));
				}
			}

			// Token: 0x170009A6 RID: 2470
			// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x00075CF0 File Offset: 0x00073EF0
			// (set) Token: 0x06001AE6 RID: 6886 RVA: 0x00075D0E File Offset: 0x00073F0E
			public unsafe static int _DepthRangeOffset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRangeOffset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthRangeOffset, (void*)(&value));
				}
			}

			// Token: 0x170009A7 RID: 2471
			// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x00075D20 File Offset: 0x00073F20
			// (set) Token: 0x06001AE8 RID: 6888 RVA: 0x00075D3E File Offset: 0x00073F3E
			public unsafe static int _BitmaskTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__BitmaskTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__BitmaskTex, (void*)(&value));
				}
			}

			// Token: 0x170009A8 RID: 2472
			// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x00075D50 File Offset: 0x00073F50
			// (set) Token: 0x06001AEA RID: 6890 RVA: 0x00075D6E File Offset: 0x00073F6E
			public unsafe static int UTileList
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UTileList, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UTileList, (void*)(&value));
				}
			}

			// Token: 0x170009A9 RID: 2473
			// (get) Token: 0x06001AEB RID: 6891 RVA: 0x00075D80 File Offset: 0x00073F80
			// (set) Token: 0x06001AEC RID: 6892 RVA: 0x00075D9E File Offset: 0x00073F9E
			public unsafe static int _TileList
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileList, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TileList, (void*)(&value));
				}
			}

			// Token: 0x170009AA RID: 2474
			// (get) Token: 0x06001AED RID: 6893 RVA: 0x00075DB0 File Offset: 0x00073FB0
			// (set) Token: 0x06001AEE RID: 6894 RVA: 0x00075DCE File Offset: 0x00073FCE
			public unsafe static int UPunctualLightBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UPunctualLightBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_UPunctualLightBuffer, (void*)(&value));
				}
			}

			// Token: 0x170009AB RID: 2475
			// (get) Token: 0x06001AEF RID: 6895 RVA: 0x00075DE0 File Offset: 0x00073FE0
			// (set) Token: 0x06001AF0 RID: 6896 RVA: 0x00075DFE File Offset: 0x00073FFE
			public unsafe static int _PunctualLightBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__PunctualLightBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__PunctualLightBuffer, (void*)(&value));
				}
			}

			// Token: 0x170009AC RID: 2476
			// (get) Token: 0x06001AF1 RID: 6897 RVA: 0x00075E10 File Offset: 0x00074010
			// (set) Token: 0x06001AF2 RID: 6898 RVA: 0x00075E2E File Offset: 0x0007402E
			public unsafe static int URelLightList
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_URelLightList, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr_URelLightList, (void*)(&value));
				}
			}

			// Token: 0x170009AD RID: 2477
			// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00075E40 File Offset: 0x00074040
			// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x00075E5E File Offset: 0x0007405E
			public unsafe static int _RelLightList
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__RelLightList, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__RelLightList, (void*)(&value));
				}
			}

			// Token: 0x170009AE RID: 2478
			// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x00075E70 File Offset: 0x00074070
			// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x00075E8E File Offset: 0x0007408E
			public unsafe static int _TilePixelWidth
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelWidth, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelWidth, (void*)(&value));
				}
			}

			// Token: 0x170009AF RID: 2479
			// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x00075EA0 File Offset: 0x000740A0
			// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x00075EBE File Offset: 0x000740BE
			public unsafe static int _TilePixelHeight
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelHeight, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__TilePixelHeight, (void*)(&value));
				}
			}

			// Token: 0x170009B0 RID: 2480
			// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x00075ED0 File Offset: 0x000740D0
			// (set) Token: 0x06001AFA RID: 6906 RVA: 0x00075EEE File Offset: 0x000740EE
			public unsafe static int _InstanceOffset
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__InstanceOffset, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__InstanceOffset, (void*)(&value));
				}
			}

			// Token: 0x170009B1 RID: 2481
			// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00075F00 File Offset: 0x00074100
			// (set) Token: 0x06001AFC RID: 6908 RVA: 0x00075F1E File Offset: 0x0007411E
			public unsafe static int _DepthTex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTex, (void*)(&value));
				}
			}

			// Token: 0x170009B2 RID: 2482
			// (get) Token: 0x06001AFD RID: 6909 RVA: 0x00075F30 File Offset: 0x00074130
			// (set) Token: 0x06001AFE RID: 6910 RVA: 0x00075F4E File Offset: 0x0007414E
			public unsafe static int _DepthTexSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTexSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__DepthTexSize, (void*)(&value));
				}
			}

			// Token: 0x170009B3 RID: 2483
			// (get) Token: 0x06001AFF RID: 6911 RVA: 0x00075F60 File Offset: 0x00074160
			// (set) Token: 0x06001B00 RID: 6912 RVA: 0x00075F7E File Offset: 0x0007417E
			public unsafe static int _ScreenToWorld
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ScreenToWorld, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ScreenToWorld, (void*)(&value));
				}
			}

			// Token: 0x170009B4 RID: 2484
			// (get) Token: 0x06001B01 RID: 6913 RVA: 0x00075F90 File Offset: 0x00074190
			// (set) Token: 0x06001B02 RID: 6914 RVA: 0x00075FAE File Offset: 0x000741AE
			public unsafe static int _unproject0
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject0, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject0, (void*)(&value));
				}
			}

			// Token: 0x170009B5 RID: 2485
			// (get) Token: 0x06001B03 RID: 6915 RVA: 0x00075FC0 File Offset: 0x000741C0
			// (set) Token: 0x06001B04 RID: 6916 RVA: 0x00075FDE File Offset: 0x000741DE
			public unsafe static int _unproject1
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject1, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__unproject1, (void*)(&value));
				}
			}

			// Token: 0x170009B6 RID: 2486
			// (get) Token: 0x06001B05 RID: 6917 RVA: 0x00075FF0 File Offset: 0x000741F0
			// (set) Token: 0x06001B06 RID: 6918 RVA: 0x0007600E File Offset: 0x0007420E
			public unsafe static int _MainLightPosition
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightPosition, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightPosition, (void*)(&value));
				}
			}

			// Token: 0x170009B7 RID: 2487
			// (get) Token: 0x06001B07 RID: 6919 RVA: 0x00076020 File Offset: 0x00074220
			// (set) Token: 0x06001B08 RID: 6920 RVA: 0x0007603E File Offset: 0x0007423E
			public unsafe static int _MainLightColor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightColor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightColor, (void*)(&value));
				}
			}

			// Token: 0x170009B8 RID: 2488
			// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00076050 File Offset: 0x00074250
			// (set) Token: 0x06001B0A RID: 6922 RVA: 0x0007606E File Offset: 0x0007426E
			public unsafe static int _MainLightLayerMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightLayerMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__MainLightLayerMask, (void*)(&value));
				}
			}

			// Token: 0x170009B9 RID: 2489
			// (get) Token: 0x06001B0B RID: 6923 RVA: 0x00076080 File Offset: 0x00074280
			// (set) Token: 0x06001B0C RID: 6924 RVA: 0x0007609E File Offset: 0x0007429E
			public unsafe static int _SpotLightScale
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightScale, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightScale, (void*)(&value));
				}
			}

			// Token: 0x170009BA RID: 2490
			// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000760B0 File Offset: 0x000742B0
			// (set) Token: 0x06001B0E RID: 6926 RVA: 0x000760CE File Offset: 0x000742CE
			public unsafe static int _SpotLightBias
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightBias, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightBias, (void*)(&value));
				}
			}

			// Token: 0x170009BB RID: 2491
			// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000760E0 File Offset: 0x000742E0
			// (set) Token: 0x06001B10 RID: 6928 RVA: 0x000760FE File Offset: 0x000742FE
			public unsafe static int _SpotLightGuard
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightGuard, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__SpotLightGuard, (void*)(&value));
				}
			}

			// Token: 0x170009BC RID: 2492
			// (get) Token: 0x06001B11 RID: 6929 RVA: 0x00076110 File Offset: 0x00074310
			// (set) Token: 0x06001B12 RID: 6930 RVA: 0x0007612E File Offset: 0x0007432E
			public unsafe static int _LightPosWS
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightPosWS, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightPosWS, (void*)(&value));
				}
			}

			// Token: 0x170009BD RID: 2493
			// (get) Token: 0x06001B13 RID: 6931 RVA: 0x00076140 File Offset: 0x00074340
			// (set) Token: 0x06001B14 RID: 6932 RVA: 0x0007615E File Offset: 0x0007435E
			public unsafe static int _LightColor
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightColor, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightColor, (void*)(&value));
				}
			}

			// Token: 0x170009BE RID: 2494
			// (get) Token: 0x06001B15 RID: 6933 RVA: 0x00076170 File Offset: 0x00074370
			// (set) Token: 0x06001B16 RID: 6934 RVA: 0x0007618E File Offset: 0x0007438E
			public unsafe static int _LightAttenuation
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightAttenuation, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightAttenuation, (void*)(&value));
				}
			}

			// Token: 0x170009BF RID: 2495
			// (get) Token: 0x06001B17 RID: 6935 RVA: 0x000761A0 File Offset: 0x000743A0
			// (set) Token: 0x06001B18 RID: 6936 RVA: 0x000761BE File Offset: 0x000743BE
			public unsafe static int _LightOcclusionProbInfo
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightOcclusionProbInfo, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightOcclusionProbInfo, (void*)(&value));
				}
			}

			// Token: 0x170009C0 RID: 2496
			// (get) Token: 0x06001B19 RID: 6937 RVA: 0x000761D0 File Offset: 0x000743D0
			// (set) Token: 0x06001B1A RID: 6938 RVA: 0x000761EE File Offset: 0x000743EE
			public unsafe static int _LightDirection
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightDirection, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightDirection, (void*)(&value));
				}
			}

			// Token: 0x170009C1 RID: 2497
			// (get) Token: 0x06001B1B RID: 6939 RVA: 0x00076200 File Offset: 0x00074400
			// (set) Token: 0x06001B1C RID: 6940 RVA: 0x0007621E File Offset: 0x0007441E
			public unsafe static int _LightFlags
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightFlags, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightFlags, (void*)(&value));
				}
			}

			// Token: 0x170009C2 RID: 2498
			// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00076230 File Offset: 0x00074430
			// (set) Token: 0x06001B1E RID: 6942 RVA: 0x0007624E File Offset: 0x0007444E
			public unsafe static int _ShadowLightIndex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ShadowLightIndex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__ShadowLightIndex, (void*)(&value));
				}
			}

			// Token: 0x170009C3 RID: 2499
			// (get) Token: 0x06001B1F RID: 6943 RVA: 0x00076260 File Offset: 0x00074460
			// (set) Token: 0x06001B20 RID: 6944 RVA: 0x0007627E File Offset: 0x0007447E
			public unsafe static int _LightLayerMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightLayerMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__LightLayerMask, (void*)(&value));
				}
			}

			// Token: 0x170009C4 RID: 2500
			// (get) Token: 0x06001B21 RID: 6945 RVA: 0x00076290 File Offset: 0x00074490
			// (set) Token: 0x06001B22 RID: 6946 RVA: 0x000762AE File Offset: 0x000744AE
			public unsafe static int _CookieLightIndex
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__CookieLightIndex, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DeferredLights.ShaderConstants.NativeFieldInfoPtr__CookieLightIndex, (void*)(&value));
				}
			}

			// Token: 0x040012F1 RID: 4849
			private static readonly IntPtr NativeFieldInfoPtr__LitStencilRef;

			// Token: 0x040012F2 RID: 4850
			private static readonly IntPtr NativeFieldInfoPtr__LitStencilReadMask;

			// Token: 0x040012F3 RID: 4851
			private static readonly IntPtr NativeFieldInfoPtr__LitStencilWriteMask;

			// Token: 0x040012F4 RID: 4852
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitStencilRef;

			// Token: 0x040012F5 RID: 4853
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitStencilReadMask;

			// Token: 0x040012F6 RID: 4854
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitStencilWriteMask;

			// Token: 0x040012F7 RID: 4855
			private static readonly IntPtr NativeFieldInfoPtr__StencilRef;

			// Token: 0x040012F8 RID: 4856
			private static readonly IntPtr NativeFieldInfoPtr__StencilReadMask;

			// Token: 0x040012F9 RID: 4857
			private static readonly IntPtr NativeFieldInfoPtr__StencilWriteMask;

			// Token: 0x040012FA RID: 4858
			private static readonly IntPtr NativeFieldInfoPtr__LitPunctualStencilRef;

			// Token: 0x040012FB RID: 4859
			private static readonly IntPtr NativeFieldInfoPtr__LitPunctualStencilReadMask;

			// Token: 0x040012FC RID: 4860
			private static readonly IntPtr NativeFieldInfoPtr__LitPunctualStencilWriteMask;

			// Token: 0x040012FD RID: 4861
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitPunctualStencilRef;

			// Token: 0x040012FE RID: 4862
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitPunctualStencilReadMask;

			// Token: 0x040012FF RID: 4863
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitPunctualStencilWriteMask;

			// Token: 0x04001300 RID: 4864
			private static readonly IntPtr NativeFieldInfoPtr__LitDirStencilRef;

			// Token: 0x04001301 RID: 4865
			private static readonly IntPtr NativeFieldInfoPtr__LitDirStencilReadMask;

			// Token: 0x04001302 RID: 4866
			private static readonly IntPtr NativeFieldInfoPtr__LitDirStencilWriteMask;

			// Token: 0x04001303 RID: 4867
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitDirStencilRef;

			// Token: 0x04001304 RID: 4868
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitDirStencilReadMask;

			// Token: 0x04001305 RID: 4869
			private static readonly IntPtr NativeFieldInfoPtr__SimpleLitDirStencilWriteMask;

			// Token: 0x04001306 RID: 4870
			private static readonly IntPtr NativeFieldInfoPtr__ClearStencilRef;

			// Token: 0x04001307 RID: 4871
			private static readonly IntPtr NativeFieldInfoPtr__ClearStencilReadMask;

			// Token: 0x04001308 RID: 4872
			private static readonly IntPtr NativeFieldInfoPtr__ClearStencilWriteMask;

			// Token: 0x04001309 RID: 4873
			private static readonly IntPtr NativeFieldInfoPtr_UDepthRanges;

			// Token: 0x0400130A RID: 4874
			private static readonly IntPtr NativeFieldInfoPtr__DepthRanges;

			// Token: 0x0400130B RID: 4875
			private static readonly IntPtr NativeFieldInfoPtr__DownsamplingWidth;

			// Token: 0x0400130C RID: 4876
			private static readonly IntPtr NativeFieldInfoPtr__DownsamplingHeight;

			// Token: 0x0400130D RID: 4877
			private static readonly IntPtr NativeFieldInfoPtr__SourceShiftX;

			// Token: 0x0400130E RID: 4878
			private static readonly IntPtr NativeFieldInfoPtr__SourceShiftY;

			// Token: 0x0400130F RID: 4879
			private static readonly IntPtr NativeFieldInfoPtr__TileShiftX;

			// Token: 0x04001310 RID: 4880
			private static readonly IntPtr NativeFieldInfoPtr__TileShiftY;

			// Token: 0x04001311 RID: 4881
			private static readonly IntPtr NativeFieldInfoPtr__tileXCount;

			// Token: 0x04001312 RID: 4882
			private static readonly IntPtr NativeFieldInfoPtr__DepthRangeOffset;

			// Token: 0x04001313 RID: 4883
			private static readonly IntPtr NativeFieldInfoPtr__BitmaskTex;

			// Token: 0x04001314 RID: 4884
			private static readonly IntPtr NativeFieldInfoPtr_UTileList;

			// Token: 0x04001315 RID: 4885
			private static readonly IntPtr NativeFieldInfoPtr__TileList;

			// Token: 0x04001316 RID: 4886
			private static readonly IntPtr NativeFieldInfoPtr_UPunctualLightBuffer;

			// Token: 0x04001317 RID: 4887
			private static readonly IntPtr NativeFieldInfoPtr__PunctualLightBuffer;

			// Token: 0x04001318 RID: 4888
			private static readonly IntPtr NativeFieldInfoPtr_URelLightList;

			// Token: 0x04001319 RID: 4889
			private static readonly IntPtr NativeFieldInfoPtr__RelLightList;

			// Token: 0x0400131A RID: 4890
			private static readonly IntPtr NativeFieldInfoPtr__TilePixelWidth;

			// Token: 0x0400131B RID: 4891
			private static readonly IntPtr NativeFieldInfoPtr__TilePixelHeight;

			// Token: 0x0400131C RID: 4892
			private static readonly IntPtr NativeFieldInfoPtr__InstanceOffset;

			// Token: 0x0400131D RID: 4893
			private static readonly IntPtr NativeFieldInfoPtr__DepthTex;

			// Token: 0x0400131E RID: 4894
			private static readonly IntPtr NativeFieldInfoPtr__DepthTexSize;

			// Token: 0x0400131F RID: 4895
			private static readonly IntPtr NativeFieldInfoPtr__ScreenToWorld;

			// Token: 0x04001320 RID: 4896
			private static readonly IntPtr NativeFieldInfoPtr__unproject0;

			// Token: 0x04001321 RID: 4897
			private static readonly IntPtr NativeFieldInfoPtr__unproject1;

			// Token: 0x04001322 RID: 4898
			private static readonly IntPtr NativeFieldInfoPtr__MainLightPosition;

			// Token: 0x04001323 RID: 4899
			private static readonly IntPtr NativeFieldInfoPtr__MainLightColor;

			// Token: 0x04001324 RID: 4900
			private static readonly IntPtr NativeFieldInfoPtr__MainLightLayerMask;

			// Token: 0x04001325 RID: 4901
			private static readonly IntPtr NativeFieldInfoPtr__SpotLightScale;

			// Token: 0x04001326 RID: 4902
			private static readonly IntPtr NativeFieldInfoPtr__SpotLightBias;

			// Token: 0x04001327 RID: 4903
			private static readonly IntPtr NativeFieldInfoPtr__SpotLightGuard;

			// Token: 0x04001328 RID: 4904
			private static readonly IntPtr NativeFieldInfoPtr__LightPosWS;

			// Token: 0x04001329 RID: 4905
			private static readonly IntPtr NativeFieldInfoPtr__LightColor;

			// Token: 0x0400132A RID: 4906
			private static readonly IntPtr NativeFieldInfoPtr__LightAttenuation;

			// Token: 0x0400132B RID: 4907
			private static readonly IntPtr NativeFieldInfoPtr__LightOcclusionProbInfo;

			// Token: 0x0400132C RID: 4908
			private static readonly IntPtr NativeFieldInfoPtr__LightDirection;

			// Token: 0x0400132D RID: 4909
			private static readonly IntPtr NativeFieldInfoPtr__LightFlags;

			// Token: 0x0400132E RID: 4910
			private static readonly IntPtr NativeFieldInfoPtr__ShadowLightIndex;

			// Token: 0x0400132F RID: 4911
			private static readonly IntPtr NativeFieldInfoPtr__LightLayerMask;

			// Token: 0x04001330 RID: 4912
			private static readonly IntPtr NativeFieldInfoPtr__CookieLightIndex;
		}

		// Token: 0x020001A5 RID: 421
		public sealed class CullLightsJob : ValueType
		{
			// Token: 0x06001B23 RID: 6947 RVA: 0x000762C0 File Offset: 0x000744C0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 741459, RefRangeEnd = 741462, XrefRangeStart = 741458, XrefRangeEnd = 741459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Execute()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredLights.CullLightsJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B24 RID: 6948 RVA: 0x00076308 File Offset: 0x00074508
			// Note: this type is marked as 'beforefieldinit'.
			static CullLightsJob()
			{
				Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "CullLightsJob");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr);
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_tiler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "tiler");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_prePunctualLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "prePunctualLights");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "coarseTiles");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTileHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "coarseTileHeaders");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseHeaderOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "coarseHeaderOffset");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_istart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "istart");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_iend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "iend");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_jstart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "jstart");
				DeferredLights.CullLightsJob.NativeFieldInfoPtr_jend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, "jend");
				DeferredLights.CullLightsJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr, 100665678);
			}

			// Token: 0x06001B25 RID: 6949 RVA: 0x0001105C File Offset: 0x0000F25C
			public CullLightsJob(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001B26 RID: 6950 RVA: 0x000763FB File Offset: 0x000745FB
			public CullLightsJob()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredLights.CullLightsJob>.NativeClassPtr))
			{
			}

			// Token: 0x170009C5 RID: 2501
			// (get) Token: 0x06001B27 RID: 6951 RVA: 0x00076410 File Offset: 0x00074610
			// (set) Token: 0x06001B28 RID: 6952 RVA: 0x00076442 File Offset: 0x00074642
			public DeferredTiler tiler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_tiler);
					return new DeferredTiler(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_tiler), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009C6 RID: 2502
			// (get) Token: 0x06001B29 RID: 6953 RVA: 0x00076478 File Offset: 0x00074678
			// (set) Token: 0x06001B2A RID: 6954 RVA: 0x000764AA File Offset: 0x000746AA
			public NativeArray<DeferredTiler.PrePunctualLight> prePunctualLights
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_prePunctualLights);
					return new NativeArray<DeferredTiler.PrePunctualLight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<DeferredTiler.PrePunctualLight>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_prePunctualLights), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<DeferredTiler.PrePunctualLight>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009C7 RID: 2503
			// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000764E0 File Offset: 0x000746E0
			// (set) Token: 0x06001B2C RID: 6956 RVA: 0x00076512 File Offset: 0x00074712
			public NativeArray<ushort> coarseTiles
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTiles);
					return new NativeArray<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTiles), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009C8 RID: 2504
			// (get) Token: 0x06001B2D RID: 6957 RVA: 0x00076548 File Offset: 0x00074748
			// (set) Token: 0x06001B2E RID: 6958 RVA: 0x0007657A File Offset: 0x0007477A
			public NativeArray<uint> coarseTileHeaders
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTileHeaders);
					return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseTileHeaders), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009C9 RID: 2505
			// (get) Token: 0x06001B2F RID: 6959 RVA: 0x000765B0 File Offset: 0x000747B0
			// (set) Token: 0x06001B30 RID: 6960 RVA: 0x000765D8 File Offset: 0x000747D8
			public unsafe int coarseHeaderOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseHeaderOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_coarseHeaderOffset)) = value;
				}
			}

			// Token: 0x170009CA RID: 2506
			// (get) Token: 0x06001B31 RID: 6961 RVA: 0x000765FC File Offset: 0x000747FC
			// (set) Token: 0x06001B32 RID: 6962 RVA: 0x00076624 File Offset: 0x00074824
			public unsafe int istart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_istart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_istart)) = value;
				}
			}

			// Token: 0x170009CB RID: 2507
			// (get) Token: 0x06001B33 RID: 6963 RVA: 0x00076648 File Offset: 0x00074848
			// (set) Token: 0x06001B34 RID: 6964 RVA: 0x00076670 File Offset: 0x00074870
			public unsafe int iend
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_iend);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_iend)) = value;
				}
			}

			// Token: 0x170009CC RID: 2508
			// (get) Token: 0x06001B35 RID: 6965 RVA: 0x00076694 File Offset: 0x00074894
			// (set) Token: 0x06001B36 RID: 6966 RVA: 0x000766BC File Offset: 0x000748BC
			public unsafe int jstart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_jstart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_jstart)) = value;
				}
			}

			// Token: 0x170009CD RID: 2509
			// (get) Token: 0x06001B37 RID: 6967 RVA: 0x000766E0 File Offset: 0x000748E0
			// (set) Token: 0x06001B38 RID: 6968 RVA: 0x00076708 File Offset: 0x00074908
			public unsafe int jend
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_jend);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.CullLightsJob.NativeFieldInfoPtr_jend)) = value;
				}
			}

			// Token: 0x04001331 RID: 4913
			private static readonly IntPtr NativeFieldInfoPtr_tiler;

			// Token: 0x04001332 RID: 4914
			private static readonly IntPtr NativeFieldInfoPtr_prePunctualLights;

			// Token: 0x04001333 RID: 4915
			private static readonly IntPtr NativeFieldInfoPtr_coarseTiles;

			// Token: 0x04001334 RID: 4916
			private static readonly IntPtr NativeFieldInfoPtr_coarseTileHeaders;

			// Token: 0x04001335 RID: 4917
			private static readonly IntPtr NativeFieldInfoPtr_coarseHeaderOffset;

			// Token: 0x04001336 RID: 4918
			private static readonly IntPtr NativeFieldInfoPtr_istart;

			// Token: 0x04001337 RID: 4919
			private static readonly IntPtr NativeFieldInfoPtr_iend;

			// Token: 0x04001338 RID: 4920
			private static readonly IntPtr NativeFieldInfoPtr_jstart;

			// Token: 0x04001339 RID: 4921
			private static readonly IntPtr NativeFieldInfoPtr_jend;

			// Token: 0x0400133A RID: 4922
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0;
		}

		// Token: 0x020001A6 RID: 422
		public sealed class DrawCall : ValueType
		{
			// Token: 0x06001B39 RID: 6969 RVA: 0x0007672C File Offset: 0x0007492C
			// Note: this type is marked as 'beforefieldinit'.
			static DrawCall()
			{
				Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "DrawCall");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr);
				DeferredLights.DrawCall.NativeFieldInfoPtr_tileList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "tileList");
				DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "punctualLightBuffer");
				DeferredLights.DrawCall.NativeFieldInfoPtr_relLightList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "relLightList");
				DeferredLights.DrawCall.NativeFieldInfoPtr_tileListSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "tileListSize");
				DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "punctualLightBufferSize");
				DeferredLights.DrawCall.NativeFieldInfoPtr_relLightListSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "relLightListSize");
				DeferredLights.DrawCall.NativeFieldInfoPtr_instanceOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "instanceOffset");
				DeferredLights.DrawCall.NativeFieldInfoPtr_instanceCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr, "instanceCount");
			}

			// Token: 0x06001B3A RID: 6970 RVA: 0x0001105C File Offset: 0x0000F25C
			public DrawCall(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001B3B RID: 6971 RVA: 0x000767F7 File Offset: 0x000749F7
			public DrawCall()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredLights.DrawCall>.NativeClassPtr))
			{
			}

			// Token: 0x170009CE RID: 2510
			// (get) Token: 0x06001B3C RID: 6972 RVA: 0x0007680C File Offset: 0x00074A0C
			// (set) Token: 0x06001B3D RID: 6973 RVA: 0x00076840 File Offset: 0x00074A40
			public unsafe ComputeBuffer tileList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_tileList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_tileList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009CF RID: 2511
			// (get) Token: 0x06001B3E RID: 6974 RVA: 0x00076868 File Offset: 0x00074A68
			// (set) Token: 0x06001B3F RID: 6975 RVA: 0x0007689C File Offset: 0x00074A9C
			public unsafe ComputeBuffer punctualLightBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D0 RID: 2512
			// (get) Token: 0x06001B40 RID: 6976 RVA: 0x000768C4 File Offset: 0x00074AC4
			// (set) Token: 0x06001B41 RID: 6977 RVA: 0x000768F8 File Offset: 0x00074AF8
			public unsafe ComputeBuffer relLightList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_relLightList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_relLightList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D1 RID: 2513
			// (get) Token: 0x06001B42 RID: 6978 RVA: 0x00076920 File Offset: 0x00074B20
			// (set) Token: 0x06001B43 RID: 6979 RVA: 0x00076948 File Offset: 0x00074B48
			public unsafe int tileListSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_tileListSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_tileListSize)) = value;
				}
			}

			// Token: 0x170009D2 RID: 2514
			// (get) Token: 0x06001B44 RID: 6980 RVA: 0x0007696C File Offset: 0x00074B6C
			// (set) Token: 0x06001B45 RID: 6981 RVA: 0x00076994 File Offset: 0x00074B94
			public unsafe int punctualLightBufferSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBufferSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_punctualLightBufferSize)) = value;
				}
			}

			// Token: 0x170009D3 RID: 2515
			// (get) Token: 0x06001B46 RID: 6982 RVA: 0x000769B8 File Offset: 0x00074BB8
			// (set) Token: 0x06001B47 RID: 6983 RVA: 0x000769E0 File Offset: 0x00074BE0
			public unsafe int relLightListSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_relLightListSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_relLightListSize)) = value;
				}
			}

			// Token: 0x170009D4 RID: 2516
			// (get) Token: 0x06001B48 RID: 6984 RVA: 0x00076A04 File Offset: 0x00074C04
			// (set) Token: 0x06001B49 RID: 6985 RVA: 0x00076A2C File Offset: 0x00074C2C
			public unsafe int instanceOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_instanceOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_instanceOffset)) = value;
				}
			}

			// Token: 0x170009D5 RID: 2517
			// (get) Token: 0x06001B4A RID: 6986 RVA: 0x00076A50 File Offset: 0x00074C50
			// (set) Token: 0x06001B4B RID: 6987 RVA: 0x00076A78 File Offset: 0x00074C78
			public unsafe int instanceCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_instanceCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.DrawCall.NativeFieldInfoPtr_instanceCount)) = value;
				}
			}

			// Token: 0x0400133B RID: 4923
			private static readonly IntPtr NativeFieldInfoPtr_tileList;

			// Token: 0x0400133C RID: 4924
			private static readonly IntPtr NativeFieldInfoPtr_punctualLightBuffer;

			// Token: 0x0400133D RID: 4925
			private static readonly IntPtr NativeFieldInfoPtr_relLightList;

			// Token: 0x0400133E RID: 4926
			private static readonly IntPtr NativeFieldInfoPtr_tileListSize;

			// Token: 0x0400133F RID: 4927
			private static readonly IntPtr NativeFieldInfoPtr_punctualLightBufferSize;

			// Token: 0x04001340 RID: 4928
			private static readonly IntPtr NativeFieldInfoPtr_relLightListSize;

			// Token: 0x04001341 RID: 4929
			private static readonly IntPtr NativeFieldInfoPtr_instanceOffset;

			// Token: 0x04001342 RID: 4930
			private static readonly IntPtr NativeFieldInfoPtr_instanceCount;
		}

		// Token: 0x020001A7 RID: 423
		public enum TileDeferredPasses
		{
			// Token: 0x04001344 RID: 4932
			PunctualLit,
			// Token: 0x04001345 RID: 4933
			PunctualSimpleLit
		}

		// Token: 0x020001A8 RID: 424
		public enum StencilDeferredPasses
		{
			// Token: 0x04001347 RID: 4935
			StencilVolume,
			// Token: 0x04001348 RID: 4936
			PunctualLit,
			// Token: 0x04001349 RID: 4937
			PunctualSimpleLit,
			// Token: 0x0400134A RID: 4938
			DirectionalLit,
			// Token: 0x0400134B RID: 4939
			DirectionalSimpleLit,
			// Token: 0x0400134C RID: 4940
			ClearStencilPartial,
			// Token: 0x0400134D RID: 4941
			Fog,
			// Token: 0x0400134E RID: 4942
			SSAOOnly
		}

		// Token: 0x020001A9 RID: 425
		public sealed class InitParams : ValueType
		{
			// Token: 0x06001B4C RID: 6988 RVA: 0x00076A9C File Offset: 0x00074C9C
			// Note: this type is marked as 'beforefieldinit'.
			static InitParams()
			{
				Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredLights>.NativeClassPtr, "InitParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr);
				DeferredLights.InitParams.NativeFieldInfoPtr_tileDepthInfoMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr, "tileDepthInfoMaterial");
				DeferredLights.InitParams.NativeFieldInfoPtr_tileDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr, "tileDeferredMaterial");
				DeferredLights.InitParams.NativeFieldInfoPtr_stencilDeferredMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr, "stencilDeferredMaterial");
				DeferredLights.InitParams.NativeFieldInfoPtr_lightCookieManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr, "lightCookieManager");
			}

			// Token: 0x06001B4D RID: 6989 RVA: 0x0001105C File Offset: 0x0000F25C
			public InitParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001B4E RID: 6990 RVA: 0x00076B17 File Offset: 0x00074D17
			public InitParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredLights.InitParams>.NativeClassPtr))
			{
			}

			// Token: 0x170009D6 RID: 2518
			// (get) Token: 0x06001B4F RID: 6991 RVA: 0x00076B2C File Offset: 0x00074D2C
			// (set) Token: 0x06001B50 RID: 6992 RVA: 0x00076B60 File Offset: 0x00074D60
			public unsafe Material tileDepthInfoMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_tileDepthInfoMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_tileDepthInfoMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D7 RID: 2519
			// (get) Token: 0x06001B51 RID: 6993 RVA: 0x00076B88 File Offset: 0x00074D88
			// (set) Token: 0x06001B52 RID: 6994 RVA: 0x00076BBC File Offset: 0x00074DBC
			public unsafe Material tileDeferredMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_tileDeferredMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_tileDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D8 RID: 2520
			// (get) Token: 0x06001B53 RID: 6995 RVA: 0x00076BE4 File Offset: 0x00074DE4
			// (set) Token: 0x06001B54 RID: 6996 RVA: 0x00076C18 File Offset: 0x00074E18
			public unsafe Material stencilDeferredMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_stencilDeferredMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_stencilDeferredMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009D9 RID: 2521
			// (get) Token: 0x06001B55 RID: 6997 RVA: 0x00076C40 File Offset: 0x00074E40
			// (set) Token: 0x06001B56 RID: 6998 RVA: 0x00076C74 File Offset: 0x00074E74
			public unsafe LightCookieManager lightCookieManager
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_lightCookieManager);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredLights.InitParams.NativeFieldInfoPtr_lightCookieManager), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400134F RID: 4943
			private static readonly IntPtr NativeFieldInfoPtr_tileDepthInfoMaterial;

			// Token: 0x04001350 RID: 4944
			private static readonly IntPtr NativeFieldInfoPtr_tileDeferredMaterial;

			// Token: 0x04001351 RID: 4945
			private static readonly IntPtr NativeFieldInfoPtr_stencilDeferredMaterial;

			// Token: 0x04001352 RID: 4946
			private static readonly IntPtr NativeFieldInfoPtr_lightCookieManager;
		}
	}
}
