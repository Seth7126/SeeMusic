using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000012 RID: 18
	public sealed class Canvas : Behaviour
	{
		// Token: 0x06000070 RID: 112 RVA: 0x0000427C File Offset: 0x0000247C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176371, RefRangeEnd = 1176372, XrefRangeStart = 1176364, XrefRangeEnd = 1176371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_preWillRenderCanvases(Canvas.WillRenderCanvases value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_add_preWillRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000042C8 File Offset: 0x000024C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1176379, RefRangeEnd = 1176380, XrefRangeStart = 1176372, XrefRangeEnd = 1176379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_preWillRenderCanvases(Canvas.WillRenderCanvases value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_remove_preWillRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004314 File Offset: 0x00002514
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1176387, RefRangeEnd = 1176391, XrefRangeStart = 1176380, XrefRangeEnd = 1176387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_willRenderCanvases(Canvas.WillRenderCanvases value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_add_willRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004360 File Offset: 0x00002560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176391, XrefRangeEnd = 1176398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_willRenderCanvases(Canvas.WillRenderCanvases value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_remove_willRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000043AC File Offset: 0x000025AC
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000043FC File Offset: 0x000025FC
		public unsafe RenderMode renderMode
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1176400, RefRangeEnd = 1176418, XrefRangeStart = 1176398, XrefRangeEnd = 1176400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_renderMode_Public_get_RenderMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1176420, RefRangeEnd = 1176423, XrefRangeStart = 1176418, XrefRangeEnd = 1176420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_renderMode_Public_set_Void_RenderMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004450 File Offset: 0x00002650
		public unsafe bool isRootCanvas
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1176425, RefRangeEnd = 1176430, XrefRangeStart = 1176423, XrefRangeEnd = 1176425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_isRootCanvas_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000044A0 File Offset: 0x000026A0
		public unsafe Rect pixelRect
		{
			[CallerCount(47)]
			[CachedScanResults(RefRangeStart = 1176432, RefRangeEnd = 1176479, XrefRangeStart = 1176430, XrefRangeEnd = 1176432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000044F0 File Offset: 0x000026F0
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00004540 File Offset: 0x00002740
		public unsafe float scaleFactor
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1176481, RefRangeEnd = 1176488, XrefRangeStart = 1176479, XrefRangeEnd = 1176481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1176490, RefRangeEnd = 1176496, XrefRangeStart = 1176488, XrefRangeEnd = 1176490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004594 File Offset: 0x00002794
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000045E4 File Offset: 0x000027E4
		public unsafe float referencePixelsPerUnit
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1176498, RefRangeEnd = 1176501, XrefRangeStart = 1176496, XrefRangeEnd = 1176498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1176503, RefRangeEnd = 1176509, XrefRangeStart = 1176501, XrefRangeEnd = 1176503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004638 File Offset: 0x00002838
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000056E4 File Offset: 0x000038E4
		public unsafe bool pixelPerfect
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1176511, RefRangeEnd = 1176513, XrefRangeStart = 1176509, XrefRangeEnd = 1176511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_pixelPerfect_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Canvas.set_pixelPerfectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000056FA File Offset: 0x000038FA
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004688 File Offset: 0x00002888
		public unsafe float planeDistance
		{
			get
			{
				return Canvas.get_planeDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1176515, RefRangeEnd = 1176516, XrefRangeStart = 1176513, XrefRangeEnd = 1176515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_planeDistance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000046DC File Offset: 0x000028DC
		public unsafe int renderOrder
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1176518, RefRangeEnd = 1176519, XrefRangeStart = 1176516, XrefRangeEnd = 1176518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_renderOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000472C File Offset: 0x0000292C
		// (set) Token: 0x06000080 RID: 128 RVA: 0x0000477C File Offset: 0x0000297C
		public unsafe bool overrideSorting
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1176521, RefRangeEnd = 1176528, XrefRangeStart = 1176519, XrefRangeEnd = 1176521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_overrideSorting_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1176530, RefRangeEnd = 1176534, XrefRangeStart = 1176528, XrefRangeEnd = 1176530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_overrideSorting_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000047D0 File Offset: 0x000029D0
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00004820 File Offset: 0x00002A20
		public unsafe int sortingOrder
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1176536, RefRangeEnd = 1176540, XrefRangeStart = 1176534, XrefRangeEnd = 1176536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1176542, RefRangeEnd = 1176547, XrefRangeStart = 1176540, XrefRangeEnd = 1176542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004874 File Offset: 0x00002A74
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000570C File Offset: 0x0000390C
		public unsafe int targetDisplay
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1176549, RefRangeEnd = 1176552, XrefRangeStart = 1176547, XrefRangeEnd = 1176549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Canvas.set_targetDisplayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000048C4 File Offset: 0x00002AC4
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004914 File Offset: 0x00002B14
		public unsafe int sortingLayerID
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1176554, RefRangeEnd = 1176559, XrefRangeStart = 1176552, XrefRangeEnd = 1176554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1176561, RefRangeEnd = 1176566, XrefRangeStart = 1176559, XrefRangeEnd = 1176561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004968 File Offset: 0x00002B68
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000049B8 File Offset: 0x00002BB8
		public unsafe AdditionalCanvasShaderChannels additionalShaderChannels
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1176568, RefRangeEnd = 1176570, XrefRangeStart = 1176566, XrefRangeEnd = 1176568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_additionalShaderChannels_Public_get_AdditionalCanvasShaderChannels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1176572, RefRangeEnd = 1176573, XrefRangeStart = 1176570, XrefRangeEnd = 1176572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_additionalShaderChannels_Public_set_Void_AdditionalCanvasShaderChannels_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004A0C File Offset: 0x00002C0C
		public unsafe Canvas rootCanvas
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1176575, RefRangeEnd = 1176582, XrefRangeStart = 1176573, XrefRangeEnd = 1176575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_rootCanvas_Public_get_Canvas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr3) : null;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00004A64 File Offset: 0x00002C64
		public unsafe Vector2 renderingDisplaySize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1176584, RefRangeEnd = 1176585, XrefRangeStart = 1176582, XrefRangeEnd = 1176584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_renderingDisplaySize_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004AB4 File Offset: 0x00002CB4
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004AFC File Offset: 0x00002CFC
		public unsafe static Action<int> externBeginRenderOverlays
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176585, XrefRangeEnd = 1176587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_externBeginRenderOverlays_Internal_Static_get_Action_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176587, XrefRangeEnd = 1176591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_externBeginRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00004B48 File Offset: 0x00002D48
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00004B90 File Offset: 0x00002D90
		public unsafe static Action<int, int> externRenderOverlaysBefore
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176591, XrefRangeEnd = 1176593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_externRenderOverlaysBefore_Internal_Static_get_Action_2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176593, XrefRangeEnd = 1176597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_externRenderOverlaysBefore_Internal_Static_set_Void_Action_2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00004BDC File Offset: 0x00002DDC
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004C24 File Offset: 0x00002E24
		public unsafe static Action<int> externEndRenderOverlays
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176597, XrefRangeEnd = 1176599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_externEndRenderOverlays_Internal_Static_get_Action_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176599, XrefRangeEnd = 1176603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_externEndRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004C70 File Offset: 0x00002E70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176605, RefRangeEnd = 1176607, XrefRangeStart = 1176603, XrefRangeEnd = 1176605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExternalCanvasEnabled(bool enabled)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_SetExternalCanvasEnabled_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004CB8 File Offset: 0x00002EB8
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004D10 File Offset: 0x00002F10
		public unsafe Camera worldCamera
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 1176609, RefRangeEnd = 1176626, XrefRangeStart = 1176607, XrefRangeEnd = 1176609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_worldCamera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1176628, RefRangeEnd = 1176630, XrefRangeStart = 1176626, XrefRangeEnd = 1176628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_set_worldCamera_Public_set_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004D6C File Offset: 0x00002F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176632, RefRangeEnd = 1176634, XrefRangeStart = 1176630, XrefRangeEnd = 1176632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetDefaultCanvasMaterial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_GetDefaultCanvasMaterial_Public_Static_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004DB4 File Offset: 0x00002FB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1176636, RefRangeEnd = 1176638, XrefRangeStart = 1176634, XrefRangeEnd = 1176636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Material GetETC1SupportedCanvasMaterial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_GetETC1SupportedCanvasMaterial_Public_Static_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004DFC File Offset: 0x00002FFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1176642, RefRangeEnd = 1176646, XrefRangeStart = 1176638, XrefRangeEnd = 1176642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForceUpdateCanvases()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_ForceUpdateCanvases_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004E30 File Offset: 0x00003030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176646, XrefRangeEnd = 1176648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendPreWillRenderCanvases()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_SendPreWillRenderCanvases_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004E64 File Offset: 0x00003064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176648, XrefRangeEnd = 1176650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendWillRenderCanvases()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_SendWillRenderCanvases_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004E98 File Offset: 0x00003098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176650, XrefRangeEnd = 1176652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginRenderExtraOverlays(int displayIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_BeginRenderExtraOverlays_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004EE0 File Offset: 0x000030E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176652, XrefRangeEnd = 1176654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortingOrder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_RenderExtraOverlaysBefore_Private_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004F38 File Offset: 0x00003138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176654, XrefRangeEnd = 1176656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndRenderExtraOverlays(int displayIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_EndRenderExtraOverlays_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004F80 File Offset: 0x00003180
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Canvas()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Canvas>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004FCC File Offset: 0x000031CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176656, XrefRangeEnd = 1176658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_pixelRect_Injected(out Rect ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005024 File Offset: 0x00003224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1176658, XrefRangeEnd = 1176660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_renderingDisplaySize_Injected(out Vector2 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.NativeMethodInfoPtr_get_renderingDisplaySize_Injected_Private_Void_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000507C File Offset: 0x0000327C
		// Note: this type is marked as 'beforefieldinit'.
		static Canvas()
		{
			Il2CppClassPointerStore<Canvas>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIModule.dll", "UnityEngine", "Canvas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Canvas>.NativeClassPtr);
			Canvas.NativeFieldInfoPtr_preWillRenderCanvases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "preWillRenderCanvases");
			Canvas.NativeFieldInfoPtr_willRenderCanvases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "willRenderCanvases");
			Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "<externBeginRenderOverlays>k__BackingField");
			Canvas.NativeFieldInfoPtr_field_Private_Static_Action_2_Int32_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "<externRenderOverlaysBefore>k__BackingField");
			Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "<externEndRenderOverlays>k__BackingField");
			Canvas.NativeMethodInfoPtr_add_preWillRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663354);
			Canvas.NativeMethodInfoPtr_remove_preWillRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663355);
			Canvas.NativeMethodInfoPtr_add_willRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663356);
			Canvas.NativeMethodInfoPtr_remove_willRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663357);
			Canvas.NativeMethodInfoPtr_get_renderMode_Public_get_RenderMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663358);
			Canvas.NativeMethodInfoPtr_set_renderMode_Public_set_Void_RenderMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663359);
			Canvas.NativeMethodInfoPtr_get_isRootCanvas_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663360);
			Canvas.NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663361);
			Canvas.NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663362);
			Canvas.NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663363);
			Canvas.NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663364);
			Canvas.NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663365);
			Canvas.NativeMethodInfoPtr_get_pixelPerfect_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663366);
			Canvas.NativeMethodInfoPtr_set_planeDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663367);
			Canvas.NativeMethodInfoPtr_get_renderOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663368);
			Canvas.NativeMethodInfoPtr_get_overrideSorting_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663369);
			Canvas.NativeMethodInfoPtr_set_overrideSorting_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663370);
			Canvas.NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663371);
			Canvas.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663372);
			Canvas.NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663373);
			Canvas.NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663374);
			Canvas.NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663375);
			Canvas.NativeMethodInfoPtr_get_additionalShaderChannels_Public_get_AdditionalCanvasShaderChannels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663376);
			Canvas.NativeMethodInfoPtr_set_additionalShaderChannels_Public_set_Void_AdditionalCanvasShaderChannels_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663377);
			Canvas.NativeMethodInfoPtr_get_rootCanvas_Public_get_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663378);
			Canvas.NativeMethodInfoPtr_get_renderingDisplaySize_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663379);
			Canvas.NativeMethodInfoPtr_get_externBeginRenderOverlays_Internal_Static_get_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663380);
			Canvas.NativeMethodInfoPtr_set_externBeginRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663381);
			Canvas.NativeMethodInfoPtr_get_externRenderOverlaysBefore_Internal_Static_get_Action_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663382);
			Canvas.NativeMethodInfoPtr_set_externRenderOverlaysBefore_Internal_Static_set_Void_Action_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663383);
			Canvas.NativeMethodInfoPtr_get_externEndRenderOverlays_Internal_Static_get_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663384);
			Canvas.NativeMethodInfoPtr_set_externEndRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663385);
			Canvas.NativeMethodInfoPtr_SetExternalCanvasEnabled_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663386);
			Canvas.NativeMethodInfoPtr_get_worldCamera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663387);
			Canvas.NativeMethodInfoPtr_set_worldCamera_Public_set_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663388);
			Canvas.NativeMethodInfoPtr_GetDefaultCanvasMaterial_Public_Static_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663389);
			Canvas.NativeMethodInfoPtr_GetETC1SupportedCanvasMaterial_Public_Static_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663390);
			Canvas.NativeMethodInfoPtr_ForceUpdateCanvases_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663391);
			Canvas.NativeMethodInfoPtr_SendPreWillRenderCanvases_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663392);
			Canvas.NativeMethodInfoPtr_SendWillRenderCanvases_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663393);
			Canvas.NativeMethodInfoPtr_BeginRenderExtraOverlays_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663394);
			Canvas.NativeMethodInfoPtr_RenderExtraOverlaysBefore_Private_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663395);
			Canvas.NativeMethodInfoPtr_EndRenderExtraOverlays_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663396);
			Canvas.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663397);
			Canvas.NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663398);
			Canvas.NativeMethodInfoPtr_get_renderingDisplaySize_Injected_Private_Void_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas>.NativeClassPtr, 100663399);
			Canvas.get_overridePixelPerfectDelegateField = IL2CPP.ResolveICall<Canvas.get_overridePixelPerfectDelegate>("UnityEngine.Canvas::get_overridePixelPerfect");
			Canvas.set_overridePixelPerfectDelegateField = IL2CPP.ResolveICall<Canvas.set_overridePixelPerfectDelegate>("UnityEngine.Canvas::set_overridePixelPerfect");
			Canvas.set_pixelPerfectDelegateField = IL2CPP.ResolveICall<Canvas.set_pixelPerfectDelegate>("UnityEngine.Canvas::set_pixelPerfect");
			Canvas.get_planeDistanceDelegateField = IL2CPP.ResolveICall<Canvas.get_planeDistanceDelegate>("UnityEngine.Canvas::get_planeDistance");
			Canvas.set_targetDisplayDelegateField = IL2CPP.ResolveICall<Canvas.set_targetDisplayDelegate>("UnityEngine.Canvas::set_targetDisplay");
			Canvas.get_cachedSortingLayerValueDelegateField = IL2CPP.ResolveICall<Canvas.get_cachedSortingLayerValueDelegate>("UnityEngine.Canvas::get_cachedSortingLayerValue");
			Canvas.get_sortingLayerNameDelegateField = IL2CPP.ResolveICall<Canvas.get_sortingLayerNameDelegate>("UnityEngine.Canvas::get_sortingLayerName");
			Canvas.set_sortingLayerNameDelegateField = IL2CPP.ResolveICall<Canvas.set_sortingLayerNameDelegate>("UnityEngine.Canvas::set_sortingLayerName");
			Canvas.get_normalizedSortingGridSizeDelegateField = IL2CPP.ResolveICall<Canvas.get_normalizedSortingGridSizeDelegate>("UnityEngine.Canvas::get_normalizedSortingGridSize");
			Canvas.set_normalizedSortingGridSizeDelegateField = IL2CPP.ResolveICall<Canvas.set_normalizedSortingGridSizeDelegate>("UnityEngine.Canvas::set_normalizedSortingGridSize");
			Canvas.get_sortingGridNormalizedSizeDelegateField = IL2CPP.ResolveICall<Canvas.get_sortingGridNormalizedSizeDelegate>("UnityEngine.Canvas::get_sortingGridNormalizedSize");
			Canvas.set_sortingGridNormalizedSizeDelegateField = IL2CPP.ResolveICall<Canvas.set_sortingGridNormalizedSizeDelegate>("UnityEngine.Canvas::set_sortingGridNormalizedSize");
			Canvas.GetDefaultCanvasTextMaterialDelegateField = IL2CPP.ResolveICall<Canvas.GetDefaultCanvasTextMaterialDelegate>("UnityEngine.Canvas::GetDefaultCanvasTextMaterial");
			Canvas.UpdateCanvasRectTransformDelegateField = IL2CPP.ResolveICall<Canvas.UpdateCanvasRectTransformDelegate>("UnityEngine.Canvas::UpdateCanvasRectTransform");
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000023F5 File Offset: 0x000005F5
		public Canvas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000557C File Offset: 0x0000377C
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000055A7 File Offset: 0x000037A7
		public unsafe static Canvas.WillRenderCanvases preWillRenderCanvases
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Canvas.NativeFieldInfoPtr_preWillRenderCanvases, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas.WillRenderCanvases>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Canvas.NativeFieldInfoPtr_preWillRenderCanvases, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000055BC File Offset: 0x000037BC
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000055E7 File Offset: 0x000037E7
		public unsafe static Canvas.WillRenderCanvases willRenderCanvases
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Canvas.NativeFieldInfoPtr_willRenderCanvases, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas.WillRenderCanvases>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Canvas.NativeFieldInfoPtr_willRenderCanvases, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000055FC File Offset: 0x000037FC
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00005627 File Offset: 0x00003827
		public unsafe static Action<int> field_Private_Static_Action_1_Int32_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000563C File Offset: 0x0000383C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00005667 File Offset: 0x00003867
		public unsafe static Action<int, int> field_Private_Static_Action_2_Int32_Int32_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_2_Int32_Int32_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000567C File Offset: 0x0000387C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000056A7 File Offset: 0x000038A7
		public unsafe static Action<int> field_Private_Static_Action_1_Int32_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Canvas.NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000056BC File Offset: 0x000038BC
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000056CE File Offset: 0x000038CE
		public bool overridePixelPerfect
		{
			get
			{
				return Canvas.get_overridePixelPerfectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Canvas.set_overridePixelPerfectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00005722 File Offset: 0x00003922
		public int cachedSortingLayerValue
		{
			get
			{
				return Canvas.get_cachedSortingLayerValueDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005734 File Offset: 0x00003934
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x0000575E File Offset: 0x0000395E
		public string sortingLayerName
		{
			get
			{
				IntPtr intPtr = Canvas.get_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				Canvas.set_sortingLayerNameDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005779 File Offset: 0x00003979
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000578B File Offset: 0x0000398B
		public float normalizedSortingGridSize
		{
			get
			{
				return Canvas.get_normalizedSortingGridSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Canvas.set_normalizedSortingGridSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000057A1 File Offset: 0x000039A1
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000057B3 File Offset: 0x000039B3
		public int sortingGridNormalizedSize
		{
			get
			{
				return Canvas.get_sortingGridNormalizedSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Canvas.set_sortingGridNormalizedSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000057CC File Offset: 0x000039CC
		public static Material GetDefaultCanvasTextMaterial()
		{
			IntPtr intPtr = Canvas.GetDefaultCanvasTextMaterialDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000057FB File Offset: 0x000039FB
		public void UpdateCanvasRectTransform(bool alignWithCamera)
		{
			Canvas.UpdateCanvasRectTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), alignWithCamera);
		}

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_preWillRenderCanvases;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_willRenderCanvases;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Action_2_Int32_Int32_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Action_1_Int32_1;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_add_preWillRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_remove_preWillRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_add_willRenderCanvases_Public_Static_add_Void_WillRenderCanvases_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_remove_willRenderCanvases_Public_Static_rem_Void_WillRenderCanvases_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_get_renderMode_Public_get_RenderMode_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_set_renderMode_Public_set_Void_RenderMode_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_get_isRootCanvas_Public_get_Boolean_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelRect_Public_get_Rect_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_get_scaleFactor_Public_get_Single_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_set_scaleFactor_Public_set_Void_Single_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_get_referencePixelsPerUnit_Public_get_Single_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_set_referencePixelsPerUnit_Public_set_Void_Single_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelPerfect_Public_get_Boolean_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_set_planeDistance_Public_set_Void_Single_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_get_renderOrder_Public_get_Int32_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_overrideSorting_Public_get_Boolean_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_set_overrideSorting_Public_set_Void_Boolean_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Int32_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Int32_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_get_targetDisplay_Public_get_Int32_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingLayerID_Public_get_Int32_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingLayerID_Public_set_Void_Int32_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalShaderChannels_Public_get_AdditionalCanvasShaderChannels_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_set_additionalShaderChannels_Public_set_Void_AdditionalCanvasShaderChannels_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_get_rootCanvas_Public_get_Canvas_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingDisplaySize_Public_get_Vector2_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_externBeginRenderOverlays_Internal_Static_get_Action_1_Int32_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_set_externBeginRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_externRenderOverlaysBefore_Internal_Static_get_Action_2_Int32_Int32_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_set_externRenderOverlaysBefore_Internal_Static_set_Void_Action_2_Int32_Int32_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_externEndRenderOverlays_Internal_Static_get_Action_1_Int32_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_set_externEndRenderOverlays_Internal_Static_set_Void_Action_1_Int32_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_SetExternalCanvasEnabled_Internal_Static_Void_Boolean_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_get_worldCamera_Public_get_Camera_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_set_worldCamera_Public_set_Void_Camera_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultCanvasMaterial_Public_Static_Material_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_GetETC1SupportedCanvasMaterial_Public_Static_Material_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateCanvases_Public_Static_Void_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_SendPreWillRenderCanvases_Private_Static_Void_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_SendWillRenderCanvases_Private_Static_Void_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_BeginRenderExtraOverlays_Private_Static_Void_Int32_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_RenderExtraOverlaysBefore_Private_Static_Void_Int32_Int32_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_EndRenderExtraOverlays_Private_Static_Void_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelRect_Injected_Private_Void_byref_Rect_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_get_renderingDisplaySize_Injected_Private_Void_byref_Vector2_0;

		// Token: 0x04000083 RID: 131
		private static readonly Canvas.get_overridePixelPerfectDelegate get_overridePixelPerfectDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly Canvas.set_overridePixelPerfectDelegate set_overridePixelPerfectDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly Canvas.set_pixelPerfectDelegate set_pixelPerfectDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly Canvas.get_planeDistanceDelegate get_planeDistanceDelegateField;

		// Token: 0x04000087 RID: 135
		private static readonly Canvas.set_targetDisplayDelegate set_targetDisplayDelegateField;

		// Token: 0x04000088 RID: 136
		private static readonly Canvas.get_cachedSortingLayerValueDelegate get_cachedSortingLayerValueDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly Canvas.get_sortingLayerNameDelegate get_sortingLayerNameDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly Canvas.set_sortingLayerNameDelegate set_sortingLayerNameDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly Canvas.get_normalizedSortingGridSizeDelegate get_normalizedSortingGridSizeDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly Canvas.set_normalizedSortingGridSizeDelegate set_normalizedSortingGridSizeDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly Canvas.get_sortingGridNormalizedSizeDelegate get_sortingGridNormalizedSizeDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly Canvas.set_sortingGridNormalizedSizeDelegate set_sortingGridNormalizedSizeDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly Canvas.GetDefaultCanvasTextMaterialDelegate GetDefaultCanvasTextMaterialDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly Canvas.UpdateCanvasRectTransformDelegate UpdateCanvasRectTransformDelegateField;

		// Token: 0x02000013 RID: 19
		public sealed class WillRenderCanvases : MulticastDelegate
		{
			// Token: 0x060000B8 RID: 184 RVA: 0x00005814 File Offset: 0x00003A14
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WillRenderCanvases(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Canvas.WillRenderCanvases>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.WillRenderCanvases.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000B9 RID: 185 RVA: 0x0000588C File Offset: 0x00003A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Canvas.WillRenderCanvases.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000BA RID: 186 RVA: 0x000058CE File Offset: 0x00003ACE
			// Note: this type is marked as 'beforefieldinit'.
			static WillRenderCanvases()
			{
				Il2CppClassPointerStore<Canvas.WillRenderCanvases>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Canvas>.NativeClassPtr, "WillRenderCanvases");
				Canvas.WillRenderCanvases.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas.WillRenderCanvases>.NativeClassPtr, 100663400);
				Canvas.WillRenderCanvases.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Canvas.WillRenderCanvases>.NativeClassPtr, 100663401);
			}

			// Token: 0x060000BB RID: 187 RVA: 0x0000590C File Offset: 0x00003B0C
			public WillRenderCanvases(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000BC RID: 188 RVA: 0x00005915 File Offset: 0x00003B15
			public static implicit operator Canvas.WillRenderCanvases(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<Canvas.WillRenderCanvases>(A_0);
			}

			// Token: 0x060000BD RID: 189 RVA: 0x0000591D File Offset: 0x00003B1D
			public static Canvas.WillRenderCanvases operator +(Canvas.WillRenderCanvases A_0, Canvas.WillRenderCanvases A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Canvas.WillRenderCanvases>();
			}

			// Token: 0x060000BE RID: 190 RVA: 0x0000592B File Offset: 0x00003B2B
			public static Canvas.WillRenderCanvases operator -(Canvas.WillRenderCanvases A_0, Canvas.WillRenderCanvases A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<Canvas.WillRenderCanvases>();
				}
				return delegate2;
			}

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x060000C0 RID: 192
		private delegate bool get_overridePixelPerfectDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate void set_overridePixelPerfectDelegate(IntPtr @this, bool value);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x060000C4 RID: 196
		private delegate void set_pixelPerfectDelegate(IntPtr @this, bool value);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x060000C6 RID: 198
		private delegate float get_planeDistanceDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000C8 RID: 200
		private delegate void set_targetDisplayDelegate(IntPtr @this, int value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000CA RID: 202
		private delegate int get_cachedSortingLayerValueDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000CC RID: 204
		private delegate IntPtr get_sortingLayerNameDelegate(IntPtr @this);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000CE RID: 206
		private delegate void set_sortingLayerNameDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000D0 RID: 208
		private delegate float get_normalizedSortingGridSizeDelegate(IntPtr @this);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000D2 RID: 210
		private delegate void set_normalizedSortingGridSizeDelegate(IntPtr @this, float value);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000D4 RID: 212
		private delegate int get_sortingGridNormalizedSizeDelegate(IntPtr @this);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000D6 RID: 214
		private delegate void set_sortingGridNormalizedSizeDelegate(IntPtr @this, int value);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000D8 RID: 216
		private delegate IntPtr GetDefaultCanvasTextMaterialDelegate();

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000DA RID: 218
		private delegate void UpdateCanvasRectTransformDelegate(IntPtr @this, bool alignWithCamera);
	}
}
