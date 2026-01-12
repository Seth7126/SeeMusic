using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000075 RID: 117
	public sealed class TextureDesc : ValueType
	{
		// Token: 0x060006A3 RID: 1699 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 927589, RefRangeEnd = 927592, XrefRangeStart = 927588, XrefRangeEnd = 927589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDefaultValues(bool dynamicResolution, bool xrReady)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dynamicResolution;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xrReady;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr_InitDefaultValues_Private_Void_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001FA3C File Offset: 0x0001DC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927592, XrefRangeEnd = 927593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc(int width, int height, bool dynamicResolution = false, bool xrReady = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamicResolution;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xrReady;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927593, XrefRangeEnd = 927594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc(Vector2 scale, bool dynamicResolution = false, bool xrReady = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scale;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamicResolution;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xrReady;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001FB60 File Offset: 0x0001DD60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927594, XrefRangeEnd = 927596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc(ScaleFunc func, bool dynamicResolution = false, bool xrReady = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(func);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dynamicResolution;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xrReady;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_ScaleFunc_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001FBF0 File Offset: 0x0001DDF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927596, XrefRangeEnd = 927597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextureDesc(TextureDesc input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_TextureDesc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001FC5C File Offset: 0x0001DE5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927602, RefRangeEnd = 927603, XrefRangeStart = 927597, XrefRangeEnd = 927602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureDesc.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001FCB4 File Offset: 0x0001DEB4
		// Note: this type is marked as 'beforefieldinit'.
		static TextureDesc()
		{
			Il2CppClassPointerStore<TextureDesc>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "TextureDesc");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr);
			TextureDesc.NativeFieldInfoPtr_sizeMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "sizeMode");
			TextureDesc.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "width");
			TextureDesc.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "height");
			TextureDesc.NativeFieldInfoPtr_slices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "slices");
			TextureDesc.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "scale");
			TextureDesc.NativeFieldInfoPtr_func = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "func");
			TextureDesc.NativeFieldInfoPtr_depthBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "depthBufferBits");
			TextureDesc.NativeFieldInfoPtr_colorFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "colorFormat");
			TextureDesc.NativeFieldInfoPtr_filterMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "filterMode");
			TextureDesc.NativeFieldInfoPtr_wrapMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "wrapMode");
			TextureDesc.NativeFieldInfoPtr_dimension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "dimension");
			TextureDesc.NativeFieldInfoPtr_enableRandomWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "enableRandomWrite");
			TextureDesc.NativeFieldInfoPtr_useMipMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "useMipMap");
			TextureDesc.NativeFieldInfoPtr_autoGenerateMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "autoGenerateMips");
			TextureDesc.NativeFieldInfoPtr_isShadowMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "isShadowMap");
			TextureDesc.NativeFieldInfoPtr_anisoLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "anisoLevel");
			TextureDesc.NativeFieldInfoPtr_mipMapBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "mipMapBias");
			TextureDesc.NativeFieldInfoPtr_msaaSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "msaaSamples");
			TextureDesc.NativeFieldInfoPtr_bindTextureMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "bindTextureMS");
			TextureDesc.NativeFieldInfoPtr_useDynamicScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "useDynamicScale");
			TextureDesc.NativeFieldInfoPtr_memoryless = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "memoryless");
			TextureDesc.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "name");
			TextureDesc.NativeFieldInfoPtr_fastMemoryDesc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "fastMemoryDesc");
			TextureDesc.NativeFieldInfoPtr_fallBackToBlackTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "fallBackToBlackTexture");
			TextureDesc.NativeFieldInfoPtr_clearBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "clearBuffer");
			TextureDesc.NativeFieldInfoPtr_clearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, "clearColor");
			TextureDesc.NativeMethodInfoPtr_InitDefaultValues_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663936);
			TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663937);
			TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663938);
			TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_ScaleFunc_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663939);
			TextureDesc.NativeMethodInfoPtr__ctor_Public_Void_TextureDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663940);
			TextureDesc.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr, 100663941);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0000415B File Offset: 0x0000235B
		public TextureDesc(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001FF64 File Offset: 0x0001E164
		public TextureDesc()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextureDesc>.NativeClassPtr))
		{
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001FF78 File Offset: 0x0001E178
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0001FFA0 File Offset: 0x0001E1A0
		public unsafe TextureSizeMode sizeMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_sizeMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_sizeMode)) = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0001FFC4 File Offset: 0x0001E1C4
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0001FFEC File Offset: 0x0001E1EC
		public unsafe int width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00020010 File Offset: 0x0001E210
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00020038 File Offset: 0x0001E238
		public unsafe int height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0002005C File Offset: 0x0001E25C
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00020084 File Offset: 0x0001E284
		public unsafe int slices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_slices);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_slices)) = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x000200A8 File Offset: 0x0001E2A8
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x000200D0 File Offset: 0x0001E2D0
		public unsafe Vector2 scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000200F4 File Offset: 0x0001E2F4
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00020128 File Offset: 0x0001E328
		public unsafe ScaleFunc func
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_func);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScaleFunc>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_func), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00020150 File Offset: 0x0001E350
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00020178 File Offset: 0x0001E378
		public unsafe DepthBits depthBufferBits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_depthBufferBits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_depthBufferBits)) = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0002019C File Offset: 0x0001E39C
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x000201C4 File Offset: 0x0001E3C4
		public unsafe GraphicsFormat colorFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_colorFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_colorFormat)) = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x000201E8 File Offset: 0x0001E3E8
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x00020210 File Offset: 0x0001E410
		public unsafe FilterMode filterMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_filterMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_filterMode)) = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00020234 File Offset: 0x0001E434
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0002025C File Offset: 0x0001E45C
		public unsafe TextureWrapMode wrapMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_wrapMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_wrapMode)) = value;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00020280 File Offset: 0x0001E480
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x000202A8 File Offset: 0x0001E4A8
		public unsafe TextureDimension dimension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_dimension);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_dimension)) = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x000202CC File Offset: 0x0001E4CC
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x000202F4 File Offset: 0x0001E4F4
		public unsafe bool enableRandomWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_enableRandomWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_enableRandomWrite)) = value;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00020318 File Offset: 0x0001E518
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00020340 File Offset: 0x0001E540
		public unsafe bool useMipMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_useMipMap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_useMipMap)) = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x00020364 File Offset: 0x0001E564
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0002038C File Offset: 0x0001E58C
		public unsafe bool autoGenerateMips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_autoGenerateMips);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_autoGenerateMips)) = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x000203B0 File Offset: 0x0001E5B0
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x000203D8 File Offset: 0x0001E5D8
		public unsafe bool isShadowMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_isShadowMap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_isShadowMap)) = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000203FC File Offset: 0x0001E5FC
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x00020424 File Offset: 0x0001E624
		public unsafe int anisoLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_anisoLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_anisoLevel)) = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00020448 File Offset: 0x0001E648
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x00020470 File Offset: 0x0001E670
		public unsafe float mipMapBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_mipMapBias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_mipMapBias)) = value;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00020494 File Offset: 0x0001E694
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x000204BC File Offset: 0x0001E6BC
		public unsafe MSAASamples msaaSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_msaaSamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_msaaSamples)) = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x000204E0 File Offset: 0x0001E6E0
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00020508 File Offset: 0x0001E708
		public unsafe bool bindTextureMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_bindTextureMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_bindTextureMS)) = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0002052C File Offset: 0x0001E72C
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00020554 File Offset: 0x0001E754
		public unsafe bool useDynamicScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_useDynamicScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_useDynamicScale)) = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x00020578 File Offset: 0x0001E778
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x000205A0 File Offset: 0x0001E7A0
		public unsafe RenderTextureMemoryless memoryless
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_memoryless);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_memoryless)) = value;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x000205C4 File Offset: 0x0001E7C4
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x000205ED File Offset: 0x0001E7ED
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00020614 File Offset: 0x0001E814
		// (set) Token: 0x060006D9 RID: 1753 RVA: 0x0002063C File Offset: 0x0001E83C
		public unsafe FastMemoryDesc fastMemoryDesc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_fastMemoryDesc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_fastMemoryDesc)) = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00020660 File Offset: 0x0001E860
		// (set) Token: 0x060006DB RID: 1755 RVA: 0x00020688 File Offset: 0x0001E888
		public unsafe bool fallBackToBlackTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_fallBackToBlackTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_fallBackToBlackTexture)) = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x000206AC File Offset: 0x0001E8AC
		// (set) Token: 0x060006DD RID: 1757 RVA: 0x000206D4 File Offset: 0x0001E8D4
		public unsafe bool clearBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_clearBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_clearBuffer)) = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x000206F8 File Offset: 0x0001E8F8
		// (set) Token: 0x060006DF RID: 1759 RVA: 0x00020720 File Offset: 0x0001E920
		public unsafe Color clearColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_clearColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextureDesc.NativeFieldInfoPtr_clearColor)) = value;
			}
		}

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeFieldInfoPtr_sizeMode;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeFieldInfoPtr_slices;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeFieldInfoPtr_func;

		// Token: 0x040004C3 RID: 1219
		private static readonly IntPtr NativeFieldInfoPtr_depthBufferBits;

		// Token: 0x040004C4 RID: 1220
		private static readonly IntPtr NativeFieldInfoPtr_colorFormat;

		// Token: 0x040004C5 RID: 1221
		private static readonly IntPtr NativeFieldInfoPtr_filterMode;

		// Token: 0x040004C6 RID: 1222
		private static readonly IntPtr NativeFieldInfoPtr_wrapMode;

		// Token: 0x040004C7 RID: 1223
		private static readonly IntPtr NativeFieldInfoPtr_dimension;

		// Token: 0x040004C8 RID: 1224
		private static readonly IntPtr NativeFieldInfoPtr_enableRandomWrite;

		// Token: 0x040004C9 RID: 1225
		private static readonly IntPtr NativeFieldInfoPtr_useMipMap;

		// Token: 0x040004CA RID: 1226
		private static readonly IntPtr NativeFieldInfoPtr_autoGenerateMips;

		// Token: 0x040004CB RID: 1227
		private static readonly IntPtr NativeFieldInfoPtr_isShadowMap;

		// Token: 0x040004CC RID: 1228
		private static readonly IntPtr NativeFieldInfoPtr_anisoLevel;

		// Token: 0x040004CD RID: 1229
		private static readonly IntPtr NativeFieldInfoPtr_mipMapBias;

		// Token: 0x040004CE RID: 1230
		private static readonly IntPtr NativeFieldInfoPtr_msaaSamples;

		// Token: 0x040004CF RID: 1231
		private static readonly IntPtr NativeFieldInfoPtr_bindTextureMS;

		// Token: 0x040004D0 RID: 1232
		private static readonly IntPtr NativeFieldInfoPtr_useDynamicScale;

		// Token: 0x040004D1 RID: 1233
		private static readonly IntPtr NativeFieldInfoPtr_memoryless;

		// Token: 0x040004D2 RID: 1234
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040004D3 RID: 1235
		private static readonly IntPtr NativeFieldInfoPtr_fastMemoryDesc;

		// Token: 0x040004D4 RID: 1236
		private static readonly IntPtr NativeFieldInfoPtr_fallBackToBlackTexture;

		// Token: 0x040004D5 RID: 1237
		private static readonly IntPtr NativeFieldInfoPtr_clearBuffer;

		// Token: 0x040004D6 RID: 1238
		private static readonly IntPtr NativeFieldInfoPtr_clearColor;

		// Token: 0x040004D7 RID: 1239
		private static readonly IntPtr NativeMethodInfoPtr_InitDefaultValues_Private_Void_Boolean_Boolean_0;

		// Token: 0x040004D8 RID: 1240
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Boolean_Boolean_0;

		// Token: 0x040004D9 RID: 1241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_Boolean_Boolean_0;

		// Token: 0x040004DA RID: 1242
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ScaleFunc_Boolean_Boolean_0;

		// Token: 0x040004DB RID: 1243
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextureDesc_0;

		// Token: 0x040004DC RID: 1244
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
