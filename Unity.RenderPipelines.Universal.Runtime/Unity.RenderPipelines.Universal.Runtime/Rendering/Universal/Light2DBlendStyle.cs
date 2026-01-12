using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public sealed class Light2DBlendStyle : ValueType
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00010D24 File Offset: 0x0000EF24
		public unsafe Vector2 blendFactors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_get_blendFactors_Internal_get_Vector2_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00010D7C File Offset: 0x0000EF7C
		public unsafe Light2DBlendStyle.MaskChannelFilter maskTextureChannelFilter
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 722978, RefRangeEnd = 722980, XrefRangeStart = 722978, XrefRangeEnd = 722978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_get_maskTextureChannelFilter_Internal_get_MaskChannelFilter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00010DD4 File Offset: 0x0000EFD4
		// (set) Token: 0x06000306 RID: 774 RVA: 0x00010E2C File Offset: 0x0000F02C
		public unsafe bool isDirty
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_get_isDirty_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_set_isDirty_Internal_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00010E88 File Offset: 0x0000F088
		// (set) Token: 0x06000308 RID: 776 RVA: 0x00010EE0 File Offset: 0x0000F0E0
		public unsafe bool hasRenderTarget
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_get_hasRenderTarget_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.NativeMethodInfoPtr_set_hasRenderTarget_Internal_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00010F3C File Offset: 0x0000F13C
		// Note: this type is marked as 'beforefieldinit'.
		static Light2DBlendStyle()
		{
			Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Light2DBlendStyle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr);
			Light2DBlendStyle.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "name");
			Light2DBlendStyle.NativeFieldInfoPtr_maskTextureChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "maskTextureChannel");
			Light2DBlendStyle.NativeFieldInfoPtr_blendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "blendMode");
			Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "<isDirty>k__BackingField");
			Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "<hasRenderTarget>k__BackingField");
			Light2DBlendStyle.NativeFieldInfoPtr_renderTargetHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "renderTargetHandle");
			Light2DBlendStyle.NativeMethodInfoPtr_get_blendFactors_Internal_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663648);
			Light2DBlendStyle.NativeMethodInfoPtr_get_maskTextureChannelFilter_Internal_get_MaskChannelFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663649);
			Light2DBlendStyle.NativeMethodInfoPtr_get_isDirty_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663650);
			Light2DBlendStyle.NativeMethodInfoPtr_set_isDirty_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663651);
			Light2DBlendStyle.NativeMethodInfoPtr_get_hasRenderTarget_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663652);
			Light2DBlendStyle.NativeMethodInfoPtr_set_hasRenderTarget_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, 100663653);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0001105C File Offset: 0x0000F25C
		public Light2DBlendStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00011065 File Offset: 0x0000F265
		public Light2DBlendStyle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr))
		{
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00011078 File Offset: 0x0000F278
		// (set) Token: 0x0600030D RID: 781 RVA: 0x000110A1 File Offset: 0x0000F2A1
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000110C8 File Offset: 0x0000F2C8
		// (set) Token: 0x0600030F RID: 783 RVA: 0x000110F0 File Offset: 0x0000F2F0
		public unsafe Light2DBlendStyle.TextureChannel maskTextureChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_maskTextureChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_maskTextureChannel)) = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00011114 File Offset: 0x0000F314
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0001113C File Offset: 0x0000F33C
		public unsafe Light2DBlendStyle.BlendMode blendMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_blendMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_blendMode)) = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00011160 File Offset: 0x0000F360
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00011188 File Offset: 0x0000F388
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000111AC File Offset: 0x0000F3AC
		// (set) Token: 0x06000315 RID: 789 RVA: 0x000111D4 File Offset: 0x0000F3D4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000316 RID: 790 RVA: 0x000111F8 File Offset: 0x0000F3F8
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00011220 File Offset: 0x0000F420
		public unsafe RenderTargetHandle renderTargetHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_renderTargetHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Light2DBlendStyle.NativeFieldInfoPtr_renderTargetHandle)) = value;
			}
		}

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_maskTextureChannel;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_blendMode;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeFieldInfoPtr_renderTargetHandle;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_get_blendFactors_Internal_get_Vector2_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_get_maskTextureChannelFilter_Internal_get_MaskChannelFilter_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_get_isDirty_Internal_get_Boolean_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_set_isDirty_Internal_set_Void_Boolean_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_get_hasRenderTarget_Internal_get_Boolean_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_set_hasRenderTarget_Internal_set_Void_Boolean_0;

		// Token: 0x02000030 RID: 48
		public enum TextureChannel
		{
			// Token: 0x0400027C RID: 636
			None,
			// Token: 0x0400027D RID: 637
			R,
			// Token: 0x0400027E RID: 638
			G,
			// Token: 0x0400027F RID: 639
			B,
			// Token: 0x04000280 RID: 640
			A,
			// Token: 0x04000281 RID: 641
			OneMinusR,
			// Token: 0x04000282 RID: 642
			OneMinusG,
			// Token: 0x04000283 RID: 643
			OneMinusB,
			// Token: 0x04000284 RID: 644
			OneMinusA
		}

		// Token: 0x02000031 RID: 49
		[StructLayout(2)]
		public struct MaskChannelFilter
		{
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x06000318 RID: 792 RVA: 0x00011244 File Offset: 0x0000F444
			// (set) Token: 0x06000319 RID: 793 RVA: 0x00011288 File Offset: 0x0000F488
			public unsafe Vector4 mask
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_get_mask_Public_get_Vector4_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 722967, RefRangeEnd = 722978, XrefRangeStart = 722967, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_set_mask_Private_set_Void_Vector4_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x0600031A RID: 794 RVA: 0x000112D0 File Offset: 0x0000F4D0
			// (set) Token: 0x0600031B RID: 795 RVA: 0x00011314 File Offset: 0x0000F514
			public unsafe Vector4 inverted
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_get_inverted_Public_get_Vector4_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_set_inverted_Private_set_Void_Vector4_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x0600031C RID: 796 RVA: 0x0001135C File Offset: 0x0000F55C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 101075, RefRangeEnd = 101076, XrefRangeStart = 101075, XrefRangeEnd = 101076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MaskChannelFilter(Vector4 m, Vector4 i)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref m;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr__ctor_Public_Void_Vector4_Vector4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600031D RID: 797 RVA: 0x000113B4 File Offset: 0x0000F5B4
			// Note: this type is marked as 'beforefieldinit'.
			static MaskChannelFilter()
			{
				Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "MaskChannelFilter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr);
				Light2DBlendStyle.MaskChannelFilter.NativeFieldInfoPtr_field_Private_Vector4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, "<mask>k__BackingField");
				Light2DBlendStyle.MaskChannelFilter.NativeFieldInfoPtr_field_Private_Vector4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, "<inverted>k__BackingField");
				Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_get_mask_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, 100663654);
				Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_set_mask_Private_set_Void_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, 100663655);
				Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_get_inverted_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, 100663656);
				Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr_set_inverted_Private_set_Void_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, 100663657);
				Light2DBlendStyle.MaskChannelFilter.NativeMethodInfoPtr__ctor_Public_Void_Vector4_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, 100663658);
			}

			// Token: 0x0600031E RID: 798 RVA: 0x0001146B File Offset: 0x0000F66B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Light2DBlendStyle.MaskChannelFilter>.NativeClassPtr, ref this));
			}

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector4_0;

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector4_1;

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeMethodInfoPtr_get_mask_Public_get_Vector4_0;

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeMethodInfoPtr_set_mask_Private_set_Void_Vector4_0;

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeMethodInfoPtr_get_inverted_Public_get_Vector4_0;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeMethodInfoPtr_set_inverted_Private_set_Void_Vector4_0;

			// Token: 0x0400028B RID: 651
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector4_Vector4_0;

			// Token: 0x0400028C RID: 652
			[FieldOffset(0)]
			public Vector4 field_Private_Vector4_0;

			// Token: 0x0400028D RID: 653
			[FieldOffset(16)]
			public Vector4 field_Private_Vector4_1;
		}

		// Token: 0x02000032 RID: 50
		public enum BlendMode
		{
			// Token: 0x0400028F RID: 655
			Additive,
			// Token: 0x04000290 RID: 656
			Multiply,
			// Token: 0x04000291 RID: 657
			Subtractive
		}

		// Token: 0x02000033 RID: 51
		[Serializable]
		[StructLayout(2)]
		public struct BlendFactors
		{
			// Token: 0x0600031F RID: 799 RVA: 0x00011480 File Offset: 0x0000F680
			// Note: this type is marked as 'beforefieldinit'.
			static BlendFactors()
			{
				Il2CppClassPointerStore<Light2DBlendStyle.BlendFactors>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Light2DBlendStyle>.NativeClassPtr, "BlendFactors");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DBlendStyle.BlendFactors>.NativeClassPtr);
				Light2DBlendStyle.BlendFactors.NativeFieldInfoPtr_multiplicative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle.BlendFactors>.NativeClassPtr, "multiplicative");
				Light2DBlendStyle.BlendFactors.NativeFieldInfoPtr_additive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DBlendStyle.BlendFactors>.NativeClassPtr, "additive");
			}

			// Token: 0x06000320 RID: 800 RVA: 0x000114D3 File Offset: 0x0000F6D3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Light2DBlendStyle.BlendFactors>.NativeClassPtr, ref this));
			}

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeFieldInfoPtr_multiplicative;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr_additive;

			// Token: 0x04000294 RID: 660
			[FieldOffset(0)]
			public float multiplicative;

			// Token: 0x04000295 RID: 661
			[FieldOffset(4)]
			public float additive;
		}
	}
}
