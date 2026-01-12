using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000247 RID: 583
	public class PanelSettings : ScriptableObject
	{
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001D07 RID: 7431 RVA: 0x0008920C File Offset: 0x0008740C
		// (set) Token: 0x06001D08 RID: 7432 RVA: 0x00089264 File Offset: 0x00087464
		public unsafe ThemeStyleSheet themeStyleSheet
		{
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 635087, RefRangeEnd = 635193, XrefRangeStart = 635087, XrefRangeEnd = 635193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_themeStyleSheet_Public_get_ThemeStyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThemeStyleSheet>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652548, XrefRangeEnd = 652550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_themeStyleSheet_Public_set_Void_ThemeStyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x000892C0 File Offset: 0x000874C0
		// (set) Token: 0x06001D0A RID: 7434 RVA: 0x00089318 File Offset: 0x00087518
		public unsafe RenderTexture targetTexture
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652550, XrefRangeEnd = 652552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001D0B RID: 7435 RVA: 0x00089374 File Offset: 0x00087574
		// (set) Token: 0x06001D0C RID: 7436 RVA: 0x000893C4 File Offset: 0x000875C4
		public unsafe PanelScaleMode scaleMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_scaleMode_Public_get_PanelScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_scaleMode_Public_set_Void_PanelScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001D0D RID: 7437 RVA: 0x00089418 File Offset: 0x00087618
		// (set) Token: 0x06001D0E RID: 7438 RVA: 0x00089468 File Offset: 0x00087668
		public unsafe float scale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_scale_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 652552, RefRangeEnd = 652555, XrefRangeStart = 652552, XrefRangeEnd = 652552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001D0F RID: 7439 RVA: 0x000894BC File Offset: 0x000876BC
		// (set) Token: 0x06001D10 RID: 7440 RVA: 0x0008950C File Offset: 0x0008770C
		public unsafe float referenceDpi
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_referenceDpi_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_referenceDpi_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x00089560 File Offset: 0x00087760
		// (set) Token: 0x06001D12 RID: 7442 RVA: 0x000895B0 File Offset: 0x000877B0
		public unsafe float fallbackDpi
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_fallbackDpi_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_fallbackDpi_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x00089604 File Offset: 0x00087804
		// (set) Token: 0x06001D14 RID: 7444 RVA: 0x00089654 File Offset: 0x00087854
		public unsafe Vector2Int referenceResolution
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000896A8 File Offset: 0x000878A8
		// (set) Token: 0x06001D16 RID: 7446 RVA: 0x000896F8 File Offset: 0x000878F8
		public unsafe PanelScreenMatchMode screenMatchMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_screenMatchMode_Public_get_PanelScreenMatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_PanelScreenMatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0008974C File Offset: 0x0008794C
		// (set) Token: 0x06001D18 RID: 7448 RVA: 0x0008979C File Offset: 0x0008799C
		public unsafe float match
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_match_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652555, RefRangeEnd = 652556, XrefRangeStart = 652555, XrefRangeEnd = 652555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_match_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001D19 RID: 7449 RVA: 0x000897F0 File Offset: 0x000879F0
		// (set) Token: 0x06001D1A RID: 7450 RVA: 0x00089840 File Offset: 0x00087A40
		public unsafe float sortingOrder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652556, XrefRangeEnd = 652557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D1B RID: 7451 RVA: 0x00089894 File Offset: 0x00087A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652557, XrefRangeEnd = 652558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySortingOrder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000898D8 File Offset: 0x00087AD8
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x00089928 File Offset: 0x00087B28
		public unsafe int targetDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_targetDisplay_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x0008997C File Offset: 0x00087B7C
		// (set) Token: 0x06001D1F RID: 7455 RVA: 0x000899CC File Offset: 0x00087BCC
		public unsafe bool clearDepthStencil
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_clearDepthStencil_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_clearDepthStencil_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x00089A20 File Offset: 0x00087C20
		public unsafe float depthClearValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_depthClearValue_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x00089A70 File Offset: 0x00087C70
		// (set) Token: 0x06001D22 RID: 7458 RVA: 0x00089AC0 File Offset: 0x00087CC0
		public unsafe bool clearColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_clearColor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_clearColor_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x00089B14 File Offset: 0x00087D14
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x00089B64 File Offset: 0x00087D64
		public unsafe Color colorClearValue
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_colorClearValue_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_colorClearValue_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x00089BB8 File Offset: 0x00087DB8
		public unsafe BaseRuntimePanel panel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652558, XrefRangeEnd = 652560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x00089C10 File Offset: 0x00087E10
		public unsafe VisualElement visualTree
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652562, RefRangeEnd = 652563, XrefRangeStart = 652560, XrefRangeEnd = 652562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_visualTree_Internal_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x00089C68 File Offset: 0x00087E68
		// (set) Token: 0x06001D28 RID: 7464 RVA: 0x00089CC0 File Offset: 0x00087EC0
		public unsafe DynamicAtlasSettings dynamicAtlasSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_dynamicAtlasSettings_Public_get_DynamicAtlasSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicAtlasSettings>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_dynamicAtlasSettings_Public_set_Void_DynamicAtlasSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x00089D1C File Offset: 0x00087F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652563, XrefRangeEnd = 652578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PanelSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00089D68 File Offset: 0x00087F68
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00089DAC File Offset: 0x00087FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652578, XrefRangeEnd = 652594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x00089DF0 File Offset: 0x00087FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652596, RefRangeEnd = 652597, XrefRangeStart = 652594, XrefRangeEnd = 652596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00089E34 File Offset: 0x00088034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652596, RefRangeEnd = 652597, XrefRangeStart = 652596, XrefRangeEnd = 652597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_DisposePanel_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x00089E78 File Offset: 0x00088078
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x00089EC8 File Offset: 0x000880C8
		public unsafe float ScreenDPI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_get_ScreenDPI_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_set_ScreenDPI_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x00089F1C File Offset: 0x0008811C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652597, XrefRangeEnd = 652598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScreenDPI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_UpdateScreenDPI_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00089F60 File Offset: 0x00088160
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 652615, RefRangeEnd = 652617, XrefRangeStart = 652598, XrefRangeEnd = 652615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyThemeStyleSheet(VisualElement root = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_ApplyThemeStyleSheet_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00089FBC File Offset: 0x000881BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652644, RefRangeEnd = 652645, XrefRangeStart = 652617, XrefRangeEnd = 652644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeShaders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_InitializeShaders_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x0008A000 File Offset: 0x00088200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652700, RefRangeEnd = 652701, XrefRangeStart = 652645, XrefRangeEnd = 652700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPanelSettings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_ApplyPanelSettings_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0008A044 File Offset: 0x00088244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652701, XrefRangeEnd = 652705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScreenToPanelSpaceFunction(Func<Vector2, Vector2> screentoPanelSpaceFunction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(screentoPanelSpaceFunction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_SetScreenToPanelSpaceFunction_Public_Void_Func_2_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0008A0A0 File Offset: 0x000882A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652712, RefRangeEnd = 652713, XrefRangeStart = 652705, XrefRangeEnd = 652712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float ResolveScale(Rect targetRect, float screenDpi)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenDpi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_ResolveScale_Internal_Single_Rect_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0008A118 File Offset: 0x00088318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652731, RefRangeEnd = 652732, XrefRangeStart = 652713, XrefRangeEnd = 652731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetDisplayRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_GetDisplayRect_Internal_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x0008A168 File Offset: 0x00088368
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 652744, RefRangeEnd = 652746, XrefRangeStart = 652732, XrefRangeEnd = 652744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachAndInsertUIDocumentToVisualTree(UIDocument uiDocument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uiDocument);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_AttachAndInsertUIDocumentToVisualTree_Internal_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0008A1C4 File Offset: 0x000883C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 652755, RefRangeEnd = 652758, XrefRangeStart = 652746, XrefRangeEnd = 652755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetachUIDocument(UIDocument uiDocument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uiDocument);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.NativeMethodInfoPtr_DetachUIDocument_Internal_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0008A220 File Offset: 0x00088420
		// Note: this type is marked as 'beforefieldinit'.
		static PanelSettings()
		{
			Il2CppClassPointerStore<PanelSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PanelSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr);
			PanelSettings.NativeFieldInfoPtr_k_DefaultSortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "k_DefaultSortingOrder");
			PanelSettings.NativeFieldInfoPtr_k_DefaultScaleValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "k_DefaultScaleValue");
			PanelSettings.NativeFieldInfoPtr_k_DefaultStyleSheetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "k_DefaultStyleSheetPath");
			PanelSettings.NativeFieldInfoPtr_themeUss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "themeUss");
			PanelSettings.NativeFieldInfoPtr_m_TargetTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_TargetTexture");
			PanelSettings.NativeFieldInfoPtr_m_ScaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ScaleMode");
			PanelSettings.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_Scale");
			PanelSettings.NativeFieldInfoPtr_DefaultDpi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "DefaultDpi");
			PanelSettings.NativeFieldInfoPtr_m_ReferenceDpi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ReferenceDpi");
			PanelSettings.NativeFieldInfoPtr_m_FallbackDpi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_FallbackDpi");
			PanelSettings.NativeFieldInfoPtr_m_ReferenceResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ReferenceResolution");
			PanelSettings.NativeFieldInfoPtr_m_ScreenMatchMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ScreenMatchMode");
			PanelSettings.NativeFieldInfoPtr_m_Match = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_Match");
			PanelSettings.NativeFieldInfoPtr_m_SortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_SortingOrder");
			PanelSettings.NativeFieldInfoPtr_m_TargetDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_TargetDisplay");
			PanelSettings.NativeFieldInfoPtr_m_ClearDepthStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ClearDepthStencil");
			PanelSettings.NativeFieldInfoPtr_m_ClearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ClearColor");
			PanelSettings.NativeFieldInfoPtr_m_ColorClearValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ColorClearValue");
			PanelSettings.NativeFieldInfoPtr_m_PanelAccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_PanelAccess");
			PanelSettings.NativeFieldInfoPtr_m_AttachedUIDocumentsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_AttachedUIDocumentsList");
			PanelSettings.NativeFieldInfoPtr_m_DynamicAtlasSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_DynamicAtlasSettings");
			PanelSettings.NativeFieldInfoPtr_m_AtlasBlitShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_AtlasBlitShader");
			PanelSettings.NativeFieldInfoPtr_m_RuntimeShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_RuntimeShader");
			PanelSettings.NativeFieldInfoPtr_m_RuntimeWorldShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_RuntimeWorldShader");
			PanelSettings.NativeFieldInfoPtr_textSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "textSettings");
			PanelSettings.NativeFieldInfoPtr_m_TargetRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_TargetRect");
			PanelSettings.NativeFieldInfoPtr_m_ResolvedScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_ResolvedScale");
			PanelSettings.NativeFieldInfoPtr_m_OldThemeUss = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_OldThemeUss");
			PanelSettings.NativeFieldInfoPtr_m_EmptyPanelCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_EmptyPanelCounter");
			PanelSettings.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "<ScreenDPI>k__BackingField");
			PanelSettings.NativeFieldInfoPtr_m_AssignedScreenToPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "m_AssignedScreenToPanel");
			PanelSettings.NativeMethodInfoPtr_get_themeStyleSheet_Public_get_ThemeStyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666680);
			PanelSettings.NativeMethodInfoPtr_set_themeStyleSheet_Public_set_Void_ThemeStyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666681);
			PanelSettings.NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666682);
			PanelSettings.NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666683);
			PanelSettings.NativeMethodInfoPtr_get_scaleMode_Public_get_PanelScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666684);
			PanelSettings.NativeMethodInfoPtr_set_scaleMode_Public_set_Void_PanelScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666685);
			PanelSettings.NativeMethodInfoPtr_get_scale_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666686);
			PanelSettings.NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666687);
			PanelSettings.NativeMethodInfoPtr_get_referenceDpi_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666688);
			PanelSettings.NativeMethodInfoPtr_set_referenceDpi_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666689);
			PanelSettings.NativeMethodInfoPtr_get_fallbackDpi_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666690);
			PanelSettings.NativeMethodInfoPtr_set_fallbackDpi_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666691);
			PanelSettings.NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666692);
			PanelSettings.NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666693);
			PanelSettings.NativeMethodInfoPtr_get_screenMatchMode_Public_get_PanelScreenMatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666694);
			PanelSettings.NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_PanelScreenMatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666695);
			PanelSettings.NativeMethodInfoPtr_get_match_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666696);
			PanelSettings.NativeMethodInfoPtr_set_match_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666697);
			PanelSettings.NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666698);
			PanelSettings.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666699);
			PanelSettings.NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666700);
			PanelSettings.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666701);
			PanelSettings.NativeMethodInfoPtr_set_targetDisplay_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666702);
			PanelSettings.NativeMethodInfoPtr_get_clearDepthStencil_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666703);
			PanelSettings.NativeMethodInfoPtr_set_clearDepthStencil_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666704);
			PanelSettings.NativeMethodInfoPtr_get_depthClearValue_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666705);
			PanelSettings.NativeMethodInfoPtr_get_clearColor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666706);
			PanelSettings.NativeMethodInfoPtr_set_clearColor_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666707);
			PanelSettings.NativeMethodInfoPtr_get_colorClearValue_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666708);
			PanelSettings.NativeMethodInfoPtr_set_colorClearValue_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666709);
			PanelSettings.NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666710);
			PanelSettings.NativeMethodInfoPtr_get_visualTree_Internal_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666711);
			PanelSettings.NativeMethodInfoPtr_get_dynamicAtlasSettings_Public_get_DynamicAtlasSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666712);
			PanelSettings.NativeMethodInfoPtr_set_dynamicAtlasSettings_Public_set_Void_DynamicAtlasSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666713);
			PanelSettings.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666714);
			PanelSettings.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666715);
			PanelSettings.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666716);
			PanelSettings.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666717);
			PanelSettings.NativeMethodInfoPtr_DisposePanel_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666718);
			PanelSettings.NativeMethodInfoPtr_get_ScreenDPI_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666719);
			PanelSettings.NativeMethodInfoPtr_set_ScreenDPI_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666720);
			PanelSettings.NativeMethodInfoPtr_UpdateScreenDPI_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666721);
			PanelSettings.NativeMethodInfoPtr_ApplyThemeStyleSheet_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666722);
			PanelSettings.NativeMethodInfoPtr_InitializeShaders_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666723);
			PanelSettings.NativeMethodInfoPtr_ApplyPanelSettings_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666724);
			PanelSettings.NativeMethodInfoPtr_SetScreenToPanelSpaceFunction_Public_Void_Func_2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666725);
			PanelSettings.NativeMethodInfoPtr_ResolveScale_Internal_Single_Rect_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666726);
			PanelSettings.NativeMethodInfoPtr_GetDisplayRect_Internal_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666727);
			PanelSettings.NativeMethodInfoPtr_AttachAndInsertUIDocumentToVisualTree_Internal_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666728);
			PanelSettings.NativeMethodInfoPtr_DetachUIDocument_Internal_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, 100666729);
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00038548 File Offset: 0x00036748
		public PanelSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0008A8A4 File Offset: 0x00088AA4
		// (set) Token: 0x06001D3C RID: 7484 RVA: 0x0008A8C2 File Offset: 0x00088AC2
		public unsafe static int k_DefaultSortingOrder
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PanelSettings.NativeFieldInfoPtr_k_DefaultSortingOrder, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelSettings.NativeFieldInfoPtr_k_DefaultSortingOrder, (void*)(&value));
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0008A8D4 File Offset: 0x00088AD4
		// (set) Token: 0x06001D3E RID: 7486 RVA: 0x0008A8F2 File Offset: 0x00088AF2
		public unsafe static float k_DefaultScaleValue
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(PanelSettings.NativeFieldInfoPtr_k_DefaultScaleValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelSettings.NativeFieldInfoPtr_k_DefaultScaleValue, (void*)(&value));
			}
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0008A904 File Offset: 0x00088B04
		// (set) Token: 0x06001D40 RID: 7488 RVA: 0x0008A924 File Offset: 0x00088B24
		public unsafe static string k_DefaultStyleSheetPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PanelSettings.NativeFieldInfoPtr_k_DefaultStyleSheetPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelSettings.NativeFieldInfoPtr_k_DefaultStyleSheetPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0008A93C File Offset: 0x00088B3C
		// (set) Token: 0x06001D42 RID: 7490 RVA: 0x0008A970 File Offset: 0x00088B70
		public unsafe ThemeStyleSheet themeUss
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_themeUss);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThemeStyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_themeUss), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001D43 RID: 7491 RVA: 0x0008A998 File Offset: 0x00088B98
		// (set) Token: 0x06001D44 RID: 7492 RVA: 0x0008A9CC File Offset: 0x00088BCC
		public unsafe RenderTexture m_TargetTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x0008A9F4 File Offset: 0x00088BF4
		// (set) Token: 0x06001D46 RID: 7494 RVA: 0x0008AA1C File Offset: 0x00088C1C
		public unsafe PanelScaleMode m_ScaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ScaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ScaleMode)) = value;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x0008AA40 File Offset: 0x00088C40
		// (set) Token: 0x06001D48 RID: 7496 RVA: 0x0008AA68 File Offset: 0x00088C68
		public unsafe float m_Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_Scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_Scale)) = value;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x0008AA8C File Offset: 0x00088C8C
		// (set) Token: 0x06001D4A RID: 7498 RVA: 0x0008AAAA File Offset: 0x00088CAA
		public unsafe static float DefaultDpi
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(PanelSettings.NativeFieldInfoPtr_DefaultDpi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PanelSettings.NativeFieldInfoPtr_DefaultDpi, (void*)(&value));
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x0008AABC File Offset: 0x00088CBC
		// (set) Token: 0x06001D4C RID: 7500 RVA: 0x0008AAE4 File Offset: 0x00088CE4
		public unsafe float m_ReferenceDpi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ReferenceDpi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ReferenceDpi)) = value;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001D4D RID: 7501 RVA: 0x0008AB08 File Offset: 0x00088D08
		// (set) Token: 0x06001D4E RID: 7502 RVA: 0x0008AB30 File Offset: 0x00088D30
		public unsafe float m_FallbackDpi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_FallbackDpi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_FallbackDpi)) = value;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x0008AB54 File Offset: 0x00088D54
		// (set) Token: 0x06001D50 RID: 7504 RVA: 0x0008AB7C File Offset: 0x00088D7C
		public unsafe Vector2Int m_ReferenceResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ReferenceResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ReferenceResolution)) = value;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x0008ABA0 File Offset: 0x00088DA0
		// (set) Token: 0x06001D52 RID: 7506 RVA: 0x0008ABC8 File Offset: 0x00088DC8
		public unsafe PanelScreenMatchMode m_ScreenMatchMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ScreenMatchMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ScreenMatchMode)) = value;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x0008ABEC File Offset: 0x00088DEC
		// (set) Token: 0x06001D54 RID: 7508 RVA: 0x0008AC14 File Offset: 0x00088E14
		public unsafe float m_Match
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_Match);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_Match)) = value;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x0008AC38 File Offset: 0x00088E38
		// (set) Token: 0x06001D56 RID: 7510 RVA: 0x0008AC60 File Offset: 0x00088E60
		public unsafe float m_SortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_SortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_SortingOrder)) = value;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x0008AC84 File Offset: 0x00088E84
		// (set) Token: 0x06001D58 RID: 7512 RVA: 0x0008ACAC File Offset: 0x00088EAC
		public unsafe int m_TargetDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetDisplay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetDisplay)) = value;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x0008ACD0 File Offset: 0x00088ED0
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x0008ACF8 File Offset: 0x00088EF8
		public unsafe bool m_ClearDepthStencil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ClearDepthStencil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ClearDepthStencil)) = value;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x0008AD1C File Offset: 0x00088F1C
		// (set) Token: 0x06001D5C RID: 7516 RVA: 0x0008AD44 File Offset: 0x00088F44
		public unsafe bool m_ClearColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ClearColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ClearColor)) = value;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0008AD68 File Offset: 0x00088F68
		// (set) Token: 0x06001D5E RID: 7518 RVA: 0x0008AD90 File Offset: 0x00088F90
		public unsafe Color m_ColorClearValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ColorClearValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ColorClearValue)) = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001D5F RID: 7519 RVA: 0x0008ADB4 File Offset: 0x00088FB4
		// (set) Token: 0x06001D60 RID: 7520 RVA: 0x0008ADE8 File Offset: 0x00088FE8
		public unsafe PanelSettings.RuntimePanelAccess m_PanelAccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_PanelAccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelSettings.RuntimePanelAccess>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_PanelAccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001D61 RID: 7521 RVA: 0x0008AE10 File Offset: 0x00089010
		// (set) Token: 0x06001D62 RID: 7522 RVA: 0x0008AE44 File Offset: 0x00089044
		public unsafe UIDocumentList m_AttachedUIDocumentsList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AttachedUIDocumentsList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIDocumentList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AttachedUIDocumentsList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x0008AE6C File Offset: 0x0008906C
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x0008AEA0 File Offset: 0x000890A0
		public unsafe DynamicAtlasSettings m_DynamicAtlasSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_DynamicAtlasSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicAtlasSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_DynamicAtlasSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x0008AEC8 File Offset: 0x000890C8
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x0008AEFC File Offset: 0x000890FC
		public unsafe Shader m_AtlasBlitShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AtlasBlitShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AtlasBlitShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0008AF24 File Offset: 0x00089124
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x0008AF58 File Offset: 0x00089158
		public unsafe Shader m_RuntimeShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_RuntimeShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_RuntimeShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x0008AF80 File Offset: 0x00089180
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x0008AFB4 File Offset: 0x000891B4
		public unsafe Shader m_RuntimeWorldShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_RuntimeWorldShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_RuntimeWorldShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x0008AFDC File Offset: 0x000891DC
		// (set) Token: 0x06001D6C RID: 7532 RVA: 0x0008B010 File Offset: 0x00089210
		public unsafe PanelTextSettings textSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_textSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelTextSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_textSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x0008B038 File Offset: 0x00089238
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x0008B060 File Offset: 0x00089260
		public unsafe Rect m_TargetRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_TargetRect)) = value;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x0008B084 File Offset: 0x00089284
		// (set) Token: 0x06001D70 RID: 7536 RVA: 0x0008B0AC File Offset: 0x000892AC
		public unsafe float m_ResolvedScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ResolvedScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_ResolvedScale)) = value;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x0008B0D0 File Offset: 0x000892D0
		// (set) Token: 0x06001D72 RID: 7538 RVA: 0x0008B104 File Offset: 0x00089304
		public unsafe StyleSheet m_OldThemeUss
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_OldThemeUss);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_OldThemeUss), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x0008B12C File Offset: 0x0008932C
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x0008B154 File Offset: 0x00089354
		public unsafe int m_EmptyPanelCounter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_EmptyPanelCounter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_EmptyPanelCounter)) = value;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x0008B178 File Offset: 0x00089378
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x0008B1A0 File Offset: 0x000893A0
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x0008B1C4 File Offset: 0x000893C4
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x0008B1F8 File Offset: 0x000893F8
		public unsafe Func<Vector2, Vector2> m_AssignedScreenToPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AssignedScreenToPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector2, Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.NativeFieldInfoPtr_m_AssignedScreenToPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013EC RID: 5100
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultSortingOrder;

		// Token: 0x040013ED RID: 5101
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultScaleValue;

		// Token: 0x040013EE RID: 5102
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultStyleSheetPath;

		// Token: 0x040013EF RID: 5103
		private static readonly IntPtr NativeFieldInfoPtr_themeUss;

		// Token: 0x040013F0 RID: 5104
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetTexture;

		// Token: 0x040013F1 RID: 5105
		private static readonly IntPtr NativeFieldInfoPtr_m_ScaleMode;

		// Token: 0x040013F2 RID: 5106
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x040013F3 RID: 5107
		private static readonly IntPtr NativeFieldInfoPtr_DefaultDpi;

		// Token: 0x040013F4 RID: 5108
		private static readonly IntPtr NativeFieldInfoPtr_m_ReferenceDpi;

		// Token: 0x040013F5 RID: 5109
		private static readonly IntPtr NativeFieldInfoPtr_m_FallbackDpi;

		// Token: 0x040013F6 RID: 5110
		private static readonly IntPtr NativeFieldInfoPtr_m_ReferenceResolution;

		// Token: 0x040013F7 RID: 5111
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenMatchMode;

		// Token: 0x040013F8 RID: 5112
		private static readonly IntPtr NativeFieldInfoPtr_m_Match;

		// Token: 0x040013F9 RID: 5113
		private static readonly IntPtr NativeFieldInfoPtr_m_SortingOrder;

		// Token: 0x040013FA RID: 5114
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetDisplay;

		// Token: 0x040013FB RID: 5115
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearDepthStencil;

		// Token: 0x040013FC RID: 5116
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearColor;

		// Token: 0x040013FD RID: 5117
		private static readonly IntPtr NativeFieldInfoPtr_m_ColorClearValue;

		// Token: 0x040013FE RID: 5118
		private static readonly IntPtr NativeFieldInfoPtr_m_PanelAccess;

		// Token: 0x040013FF RID: 5119
		private static readonly IntPtr NativeFieldInfoPtr_m_AttachedUIDocumentsList;

		// Token: 0x04001400 RID: 5120
		private static readonly IntPtr NativeFieldInfoPtr_m_DynamicAtlasSettings;

		// Token: 0x04001401 RID: 5121
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasBlitShader;

		// Token: 0x04001402 RID: 5122
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimeShader;

		// Token: 0x04001403 RID: 5123
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimeWorldShader;

		// Token: 0x04001404 RID: 5124
		private static readonly IntPtr NativeFieldInfoPtr_textSettings;

		// Token: 0x04001405 RID: 5125
		private static readonly IntPtr NativeFieldInfoPtr_m_TargetRect;

		// Token: 0x04001406 RID: 5126
		private static readonly IntPtr NativeFieldInfoPtr_m_ResolvedScale;

		// Token: 0x04001407 RID: 5127
		private static readonly IntPtr NativeFieldInfoPtr_m_OldThemeUss;

		// Token: 0x04001408 RID: 5128
		private static readonly IntPtr NativeFieldInfoPtr_m_EmptyPanelCounter;

		// Token: 0x04001409 RID: 5129
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x0400140A RID: 5130
		private static readonly IntPtr NativeFieldInfoPtr_m_AssignedScreenToPanel;

		// Token: 0x0400140B RID: 5131
		private static readonly IntPtr NativeMethodInfoPtr_get_themeStyleSheet_Public_get_ThemeStyleSheet_0;

		// Token: 0x0400140C RID: 5132
		private static readonly IntPtr NativeMethodInfoPtr_set_themeStyleSheet_Public_set_Void_ThemeStyleSheet_0;

		// Token: 0x0400140D RID: 5133
		private static readonly IntPtr NativeMethodInfoPtr_get_targetTexture_Public_get_RenderTexture_0;

		// Token: 0x0400140E RID: 5134
		private static readonly IntPtr NativeMethodInfoPtr_set_targetTexture_Public_set_Void_RenderTexture_0;

		// Token: 0x0400140F RID: 5135
		private static readonly IntPtr NativeMethodInfoPtr_get_scaleMode_Public_get_PanelScaleMode_0;

		// Token: 0x04001410 RID: 5136
		private static readonly IntPtr NativeMethodInfoPtr_set_scaleMode_Public_set_Void_PanelScaleMode_0;

		// Token: 0x04001411 RID: 5137
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_get_Single_0;

		// Token: 0x04001412 RID: 5138
		private static readonly IntPtr NativeMethodInfoPtr_set_scale_Public_set_Void_Single_0;

		// Token: 0x04001413 RID: 5139
		private static readonly IntPtr NativeMethodInfoPtr_get_referenceDpi_Public_get_Single_0;

		// Token: 0x04001414 RID: 5140
		private static readonly IntPtr NativeMethodInfoPtr_set_referenceDpi_Public_set_Void_Single_0;

		// Token: 0x04001415 RID: 5141
		private static readonly IntPtr NativeMethodInfoPtr_get_fallbackDpi_Public_get_Single_0;

		// Token: 0x04001416 RID: 5142
		private static readonly IntPtr NativeMethodInfoPtr_set_fallbackDpi_Public_set_Void_Single_0;

		// Token: 0x04001417 RID: 5143
		private static readonly IntPtr NativeMethodInfoPtr_get_referenceResolution_Public_get_Vector2Int_0;

		// Token: 0x04001418 RID: 5144
		private static readonly IntPtr NativeMethodInfoPtr_set_referenceResolution_Public_set_Void_Vector2Int_0;

		// Token: 0x04001419 RID: 5145
		private static readonly IntPtr NativeMethodInfoPtr_get_screenMatchMode_Public_get_PanelScreenMatchMode_0;

		// Token: 0x0400141A RID: 5146
		private static readonly IntPtr NativeMethodInfoPtr_set_screenMatchMode_Public_set_Void_PanelScreenMatchMode_0;

		// Token: 0x0400141B RID: 5147
		private static readonly IntPtr NativeMethodInfoPtr_get_match_Public_get_Single_0;

		// Token: 0x0400141C RID: 5148
		private static readonly IntPtr NativeMethodInfoPtr_set_match_Public_set_Void_Single_0;

		// Token: 0x0400141D RID: 5149
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0;

		// Token: 0x0400141E RID: 5150
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0;

		// Token: 0x0400141F RID: 5151
		private static readonly IntPtr NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0;

		// Token: 0x04001420 RID: 5152
		private static readonly IntPtr NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0;

		// Token: 0x04001421 RID: 5153
		private static readonly IntPtr NativeMethodInfoPtr_set_targetDisplay_Public_set_Void_Int32_0;

		// Token: 0x04001422 RID: 5154
		private static readonly IntPtr NativeMethodInfoPtr_get_clearDepthStencil_Public_get_Boolean_0;

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeMethodInfoPtr_set_clearDepthStencil_Public_set_Void_Boolean_0;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeMethodInfoPtr_get_depthClearValue_Public_get_Single_0;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeMethodInfoPtr_get_clearColor_Public_get_Boolean_0;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeMethodInfoPtr_set_clearColor_Public_set_Void_Boolean_0;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeMethodInfoPtr_get_colorClearValue_Public_get_Color_0;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeMethodInfoPtr_set_colorClearValue_Public_set_Void_Color_0;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeMethodInfoPtr_get_visualTree_Internal_get_VisualElement_0;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeMethodInfoPtr_get_dynamicAtlasSettings_Public_get_DynamicAtlasSettings_0;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeMethodInfoPtr_set_dynamicAtlasSettings_Public_set_Void_DynamicAtlasSettings_0;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x0400142F RID: 5167
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04001430 RID: 5168
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04001431 RID: 5169
		private static readonly IntPtr NativeMethodInfoPtr_DisposePanel_Internal_Void_0;

		// Token: 0x04001432 RID: 5170
		private static readonly IntPtr NativeMethodInfoPtr_get_ScreenDPI_Private_get_Single_0;

		// Token: 0x04001433 RID: 5171
		private static readonly IntPtr NativeMethodInfoPtr_set_ScreenDPI_Private_set_Void_Single_0;

		// Token: 0x04001434 RID: 5172
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScreenDPI_Internal_Void_0;

		// Token: 0x04001435 RID: 5173
		private static readonly IntPtr NativeMethodInfoPtr_ApplyThemeStyleSheet_Private_Void_VisualElement_0;

		// Token: 0x04001436 RID: 5174
		private static readonly IntPtr NativeMethodInfoPtr_InitializeShaders_Private_Void_0;

		// Token: 0x04001437 RID: 5175
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPanelSettings_Internal_Void_0;

		// Token: 0x04001438 RID: 5176
		private static readonly IntPtr NativeMethodInfoPtr_SetScreenToPanelSpaceFunction_Public_Void_Func_2_Vector2_Vector2_0;

		// Token: 0x04001439 RID: 5177
		private static readonly IntPtr NativeMethodInfoPtr_ResolveScale_Internal_Single_Rect_Single_0;

		// Token: 0x0400143A RID: 5178
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayRect_Internal_Rect_0;

		// Token: 0x0400143B RID: 5179
		private static readonly IntPtr NativeMethodInfoPtr_AttachAndInsertUIDocumentToVisualTree_Internal_Void_UIDocument_0;

		// Token: 0x0400143C RID: 5180
		private static readonly IntPtr NativeMethodInfoPtr_DetachUIDocument_Internal_Void_UIDocument_0;

		// Token: 0x02000248 RID: 584
		public class RuntimePanelAccess : Object
		{
			// Token: 0x06001D79 RID: 7545 RVA: 0x0008B220 File Offset: 0x00089420
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RuntimePanelAccess(PanelSettings settings)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr__ctor_Internal_Void_PanelSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170008E4 RID: 2276
			// (get) Token: 0x06001D7A RID: 7546 RVA: 0x0008B284 File Offset: 0x00089484
			public unsafe bool isInitialized
			{
				[CallerCount(7)]
				[CachedScanResults(RefRangeStart = 588955, RefRangeEnd = 588962, XrefRangeStart = 588955, XrefRangeEnd = 588962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170008E5 RID: 2277
			// (get) Token: 0x06001D7B RID: 7547 RVA: 0x0008B2D4 File Offset: 0x000894D4
			public unsafe BaseRuntimePanel panel
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 652503, RefRangeEnd = 652519, XrefRangeStart = 652477, XrefRangeEnd = 652503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
				}
			}

			// Token: 0x06001D7C RID: 7548 RVA: 0x0008B32C File Offset: 0x0008952C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 652524, RefRangeEnd = 652526, XrefRangeStart = 652519, XrefRangeEnd = 652524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DisposePanel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_DisposePanel_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D7D RID: 7549 RVA: 0x0008B370 File Offset: 0x00089570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652526, XrefRangeEnd = 652527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetTargetTexture()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetTargetTexture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D7E RID: 7550 RVA: 0x0008B3B4 File Offset: 0x000895B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652527, XrefRangeEnd = 652528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetSortingPriority()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetSortingPriority_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D7F RID: 7551 RVA: 0x0008B3F8 File Offset: 0x000895F8
			[CallerCount(0)]
			public unsafe void SetTargetDisplay()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetTargetDisplay_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D80 RID: 7552 RVA: 0x0008B43C File Offset: 0x0008963C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652528, XrefRangeEnd = 652540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BaseRuntimePanel CreateRelatedRuntimePanel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_CreateRelatedRuntimePanel_Private_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
			}

			// Token: 0x06001D81 RID: 7553 RVA: 0x0008B494 File Offset: 0x00089694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652540, XrefRangeEnd = 652544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void DisposeRelatedPanel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_DisposeRelatedPanel_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D82 RID: 7554 RVA: 0x0008B4D8 File Offset: 0x000896D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652544, XrefRangeEnd = 652548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MarkPotentiallyEmpty()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001D83 RID: 7555 RVA: 0x0008B51C File Offset: 0x0008971C
			// Note: this type is marked as 'beforefieldinit'.
			static RuntimePanelAccess()
			{
				Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PanelSettings>.NativeClassPtr, "RuntimePanelAccess");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr);
				PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, "m_Settings");
				PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_RuntimePanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, "m_RuntimePanel");
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr__ctor_Internal_Void_PanelSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666730);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666731);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666732);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_DisposePanel_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666733);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetTargetTexture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666734);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetSortingPriority_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666735);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_SetTargetDisplay_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666736);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_CreateRelatedRuntimePanel_Private_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666737);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_DisposeRelatedPanel_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666738);
				PanelSettings.RuntimePanelAccess.NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanelSettings.RuntimePanelAccess>.NativeClassPtr, 100666739);
			}

			// Token: 0x06001D84 RID: 7556 RVA: 0x000022B4 File Offset: 0x000004B4
			public RuntimePanelAccess(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170008E2 RID: 2274
			// (get) Token: 0x06001D85 RID: 7557 RVA: 0x0008B638 File Offset: 0x00089838
			// (set) Token: 0x06001D86 RID: 7558 RVA: 0x0008B66C File Offset: 0x0008986C
			public unsafe PanelSettings m_Settings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_Settings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170008E3 RID: 2275
			// (get) Token: 0x06001D87 RID: 7559 RVA: 0x0008B694 File Offset: 0x00089894
			// (set) Token: 0x06001D88 RID: 7560 RVA: 0x0008B6C8 File Offset: 0x000898C8
			public unsafe BaseRuntimePanel m_RuntimePanel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_RuntimePanel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PanelSettings.RuntimePanelAccess.NativeFieldInfoPtr_m_RuntimePanel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400143D RID: 5181
			private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

			// Token: 0x0400143E RID: 5182
			private static readonly IntPtr NativeFieldInfoPtr_m_RuntimePanel;

			// Token: 0x0400143F RID: 5183
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PanelSettings_0;

			// Token: 0x04001440 RID: 5184
			private static readonly IntPtr NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0;

			// Token: 0x04001441 RID: 5185
			private static readonly IntPtr NativeMethodInfoPtr_get_panel_Internal_get_BaseRuntimePanel_0;

			// Token: 0x04001442 RID: 5186
			private static readonly IntPtr NativeMethodInfoPtr_DisposePanel_Internal_Void_0;

			// Token: 0x04001443 RID: 5187
			private static readonly IntPtr NativeMethodInfoPtr_SetTargetTexture_Internal_Void_0;

			// Token: 0x04001444 RID: 5188
			private static readonly IntPtr NativeMethodInfoPtr_SetSortingPriority_Internal_Void_0;

			// Token: 0x04001445 RID: 5189
			private static readonly IntPtr NativeMethodInfoPtr_SetTargetDisplay_Internal_Void_0;

			// Token: 0x04001446 RID: 5190
			private static readonly IntPtr NativeMethodInfoPtr_CreateRelatedRuntimePanel_Private_BaseRuntimePanel_0;

			// Token: 0x04001447 RID: 5191
			private static readonly IntPtr NativeMethodInfoPtr_DisposeRelatedPanel_Private_Void_0;

			// Token: 0x04001448 RID: 5192
			private static readonly IntPtr NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Void_0;
		}
	}
}
