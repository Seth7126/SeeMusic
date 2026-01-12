using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000133 RID: 307
	public static class TextureXR : Object
	{
		// Token: 0x1700043F RID: 1087
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x00046C88 File Offset: 0x00044E88
		public unsafe static int maxViews
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933870, XrefRangeEnd = 933874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_set_maxViews_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x00046CD0 File Offset: 0x00044ED0
		public unsafe static int slices
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933874, XrefRangeEnd = 933878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_get_slices_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00046D14 File Offset: 0x00044F14
		public unsafe static bool useTexArray
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933878, XrefRangeEnd = 933879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_get_useTexArray_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00046D58 File Offset: 0x00044F58
		public unsafe static TextureDimension dimension
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 933883, RefRangeEnd = 933884, XrefRangeStart = 933879, XrefRangeEnd = 933883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_get_dimension_Public_Static_get_TextureDimension_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00046D9C File Offset: 0x00044F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933891, RefRangeEnd = 933892, XrefRangeStart = 933884, XrefRangeEnd = 933891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetBlackUIntTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetBlackUIntTexture_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00046DE4 File Offset: 0x00044FE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933899, RefRangeEnd = 933900, XrefRangeStart = 933892, XrefRangeEnd = 933899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetClearTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetClearTexture_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00046E2C File Offset: 0x0004502C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933907, RefRangeEnd = 933908, XrefRangeStart = 933900, XrefRangeEnd = 933907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetMagentaTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetMagentaTexture_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00046E74 File Offset: 0x00045074
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933915, RefRangeEnd = 933916, XrefRangeStart = 933908, XrefRangeEnd = 933915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetBlackTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetBlackTexture_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00046EBC File Offset: 0x000450BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933916, XrefRangeEnd = 933920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetBlackTextureArray()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetBlackTextureArray_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00046F04 File Offset: 0x00045104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933920, XrefRangeEnd = 933924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetBlackTexture3D()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetBlackTexture3D_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00046F4C File Offset: 0x0004514C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 933931, RefRangeEnd = 933932, XrefRangeStart = 933924, XrefRangeEnd = 933931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RTHandle GetWhiteTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_GetWhiteTexture_Public_Static_RTHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00046F94 File Offset: 0x00045194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933932, XrefRangeEnd = 934110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(CommandBuffer cmd, ComputeShader clearR32_UIntShader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clearR32_UIntShader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_Initialize_Public_Static_Void_CommandBuffer_ComputeShader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00046FF8 File Offset: 0x000451F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 934134, RefRangeEnd = 934138, XrefRangeStart = 934110, XrefRangeEnd = 934134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2DArray CreateTexture2DArrayFromTexture2D(Texture2D source, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_CreateTexture2DArrayFromTexture2D_Private_Static_Texture2DArray_Texture2D_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2DArray>(intPtr3) : null;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x00047070 File Offset: 0x00045270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 934169, RefRangeEnd = 934170, XrefRangeStart = 934138, XrefRangeEnd = 934169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture CreateBlackUIntTextureArray(CommandBuffer cmd, ComputeShader clearR32_UIntShader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clearR32_UIntShader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_CreateBlackUIntTextureArray_Private_Static_Texture_CommandBuffer_ComputeShader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x000470E8 File Offset: 0x000452E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 934201, RefRangeEnd = 934202, XrefRangeStart = 934170, XrefRangeEnd = 934201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture CreateBlackUintTexture(CommandBuffer cmd, ComputeShader clearR32_UIntShader)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clearR32_UIntShader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_CreateBlackUintTexture_Private_Static_Texture_CommandBuffer_ComputeShader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00047160 File Offset: 0x00045360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 934202, XrefRangeEnd = 934209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture3D CreateBlackTexture3D(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextureXR.NativeMethodInfoPtr_CreateBlackTexture3D_Private_Static_Texture3D_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr3) : null;
			}
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x000471C0 File Offset: 0x000453C0
		// Note: this type is marked as 'beforefieldinit'.
		static TextureXR()
		{
			Il2CppClassPointerStore<TextureXR>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "TextureXR");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextureXR>.NativeClassPtr);
			TextureXR.NativeFieldInfoPtr_m_MaxViews = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_MaxViews");
			TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackUIntTexture2DArray");
			TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackUIntTexture");
			TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArrayRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackUIntTexture2DArrayRTH");
			TextureXR.NativeFieldInfoPtr_m_BlackUIntTextureRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackUIntTextureRTH");
			TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_ClearTexture2DArray");
			TextureXR.NativeFieldInfoPtr_m_ClearTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_ClearTexture");
			TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArrayRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_ClearTexture2DArrayRTH");
			TextureXR.NativeFieldInfoPtr_m_ClearTextureRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_ClearTextureRTH");
			TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_MagentaTexture2DArray");
			TextureXR.NativeFieldInfoPtr_m_MagentaTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_MagentaTexture");
			TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArrayRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_MagentaTexture2DArrayRTH");
			TextureXR.NativeFieldInfoPtr_m_MagentaTextureRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_MagentaTextureRTH");
			TextureXR.NativeFieldInfoPtr_m_BlackTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTexture");
			TextureXR.NativeFieldInfoPtr_m_BlackTexture3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTexture3D");
			TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTexture2DArray");
			TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArrayRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTexture2DArrayRTH");
			TextureXR.NativeFieldInfoPtr_m_BlackTextureRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTextureRTH");
			TextureXR.NativeFieldInfoPtr_m_BlackTexture3DRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_BlackTexture3DRTH");
			TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_WhiteTexture2DArray");
			TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArrayRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_WhiteTexture2DArrayRTH");
			TextureXR.NativeFieldInfoPtr_m_WhiteTextureRTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, "m_WhiteTextureRTH");
			TextureXR.NativeMethodInfoPtr_set_maxViews_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664793);
			TextureXR.NativeMethodInfoPtr_get_slices_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664794);
			TextureXR.NativeMethodInfoPtr_get_useTexArray_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664795);
			TextureXR.NativeMethodInfoPtr_get_dimension_Public_Static_get_TextureDimension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664796);
			TextureXR.NativeMethodInfoPtr_GetBlackUIntTexture_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664797);
			TextureXR.NativeMethodInfoPtr_GetClearTexture_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664798);
			TextureXR.NativeMethodInfoPtr_GetMagentaTexture_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664799);
			TextureXR.NativeMethodInfoPtr_GetBlackTexture_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664800);
			TextureXR.NativeMethodInfoPtr_GetBlackTextureArray_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664801);
			TextureXR.NativeMethodInfoPtr_GetBlackTexture3D_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664802);
			TextureXR.NativeMethodInfoPtr_GetWhiteTexture_Public_Static_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664803);
			TextureXR.NativeMethodInfoPtr_Initialize_Public_Static_Void_CommandBuffer_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664804);
			TextureXR.NativeMethodInfoPtr_CreateTexture2DArrayFromTexture2D_Private_Static_Texture2DArray_Texture2D_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664805);
			TextureXR.NativeMethodInfoPtr_CreateBlackUIntTextureArray_Private_Static_Texture_CommandBuffer_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664806);
			TextureXR.NativeMethodInfoPtr_CreateBlackUintTexture_Private_Static_Texture_CommandBuffer_ComputeShader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664807);
			TextureXR.NativeMethodInfoPtr_CreateBlackTexture3D_Private_Static_Texture3D_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextureXR>.NativeClassPtr, 100664808);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public TextureXR(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x000474E8 File Offset: 0x000456E8
		// (set) Token: 0x06000EB5 RID: 3765 RVA: 0x00047506 File Offset: 0x00045706
		public unsafe static int m_MaxViews
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_MaxViews, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_MaxViews, (void*)(&value));
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00047518 File Offset: 0x00045718
		// (set) Token: 0x06000EB7 RID: 3767 RVA: 0x00047543 File Offset: 0x00045743
		public unsafe static Texture m_BlackUIntTexture2DArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00047558 File Offset: 0x00045758
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x00047583 File Offset: 0x00045783
		public unsafe static Texture m_BlackUIntTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00047598 File Offset: 0x00045798
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x000475C3 File Offset: 0x000457C3
		public unsafe static RTHandle m_BlackUIntTexture2DArrayRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArrayRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTexture2DArrayRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x000475D8 File Offset: 0x000457D8
		// (set) Token: 0x06000EBD RID: 3773 RVA: 0x00047603 File Offset: 0x00045803
		public unsafe static RTHandle m_BlackUIntTextureRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTextureRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackUIntTextureRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00047618 File Offset: 0x00045818
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x00047643 File Offset: 0x00045843
		public unsafe static Texture2DArray m_ClearTexture2DArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2DArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00047658 File Offset: 0x00045858
		// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x00047683 File Offset: 0x00045883
		public unsafe static Texture2D m_ClearTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00047698 File Offset: 0x00045898
		// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x000476C3 File Offset: 0x000458C3
		public unsafe static RTHandle m_ClearTexture2DArrayRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArrayRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_ClearTexture2DArrayRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x000476D8 File Offset: 0x000458D8
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x00047703 File Offset: 0x00045903
		public unsafe static RTHandle m_ClearTextureRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_ClearTextureRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_ClearTextureRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00047718 File Offset: 0x00045918
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x00047743 File Offset: 0x00045943
		public unsafe static Texture2DArray m_MagentaTexture2DArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2DArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00047758 File Offset: 0x00045958
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x00047783 File Offset: 0x00045983
		public unsafe static Texture2D m_MagentaTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00047798 File Offset: 0x00045998
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x000477C3 File Offset: 0x000459C3
		public unsafe static RTHandle m_MagentaTexture2DArrayRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArrayRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_MagentaTexture2DArrayRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x000477D8 File Offset: 0x000459D8
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00047803 File Offset: 0x00045A03
		public unsafe static RTHandle m_MagentaTextureRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_MagentaTextureRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_MagentaTextureRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00047818 File Offset: 0x00045A18
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x00047843 File Offset: 0x00045A43
		public unsafe static Texture2D m_BlackTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x00047858 File Offset: 0x00045A58
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x00047883 File Offset: 0x00045A83
		public unsafe static Texture3D m_BlackTexture3D
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture3D, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture3D, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x00047898 File Offset: 0x00045A98
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x000478C3 File Offset: 0x00045AC3
		public unsafe static Texture2DArray m_BlackTexture2DArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2DArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x000478D8 File Offset: 0x00045AD8
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00047903 File Offset: 0x00045B03
		public unsafe static RTHandle m_BlackTexture2DArrayRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArrayRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture2DArrayRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00047918 File Offset: 0x00045B18
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00047943 File Offset: 0x00045B43
		public unsafe static RTHandle m_BlackTextureRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTextureRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTextureRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00047958 File Offset: 0x00045B58
		// (set) Token: 0x06000ED9 RID: 3801 RVA: 0x00047983 File Offset: 0x00045B83
		public unsafe static RTHandle m_BlackTexture3DRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture3DRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_BlackTexture3DRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00047998 File Offset: 0x00045B98
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x000479C3 File Offset: 0x00045BC3
		public unsafe static Texture2DArray m_WhiteTexture2DArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2DArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x000479D8 File Offset: 0x00045BD8
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x00047A03 File Offset: 0x00045C03
		public unsafe static RTHandle m_WhiteTexture2DArrayRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArrayRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_WhiteTexture2DArrayRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00047A18 File Offset: 0x00045C18
		// (set) Token: 0x06000EDF RID: 3807 RVA: 0x00047A43 File Offset: 0x00045C43
		public unsafe static RTHandle m_WhiteTextureRTH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextureXR.NativeFieldInfoPtr_m_WhiteTextureRTH, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextureXR.NativeFieldInfoPtr_m_WhiteTextureRTH, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxViews;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackUIntTexture2DArray;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackUIntTexture;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackUIntTexture2DArrayRTH;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackUIntTextureRTH;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearTexture2DArray;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearTexture;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearTexture2DArrayRTH;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearTextureRTH;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaTexture2DArray;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaTexture;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaTexture2DArrayRTH;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeFieldInfoPtr_m_MagentaTextureRTH;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture3D;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture2DArray;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture2DArrayRTH;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTextureRTH;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeFieldInfoPtr_m_BlackTexture3DRTH;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeFieldInfoPtr_m_WhiteTexture2DArray;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeFieldInfoPtr_m_WhiteTexture2DArrayRTH;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeFieldInfoPtr_m_WhiteTextureRTH;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeMethodInfoPtr_set_maxViews_Public_Static_set_Void_Int32_0;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeMethodInfoPtr_get_slices_Public_Static_get_Int32_0;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeMethodInfoPtr_get_useTexArray_Public_Static_get_Boolean_0;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeMethodInfoPtr_get_dimension_Public_Static_get_TextureDimension_0;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeMethodInfoPtr_GetBlackUIntTexture_Public_Static_RTHandle_0;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr_GetClearTexture_Public_Static_RTHandle_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_GetMagentaTexture_Public_Static_RTHandle_0;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr_GetBlackTexture_Public_Static_RTHandle_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_GetBlackTextureArray_Public_Static_RTHandle_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_GetBlackTexture3D_Public_Static_RTHandle_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_GetWhiteTexture_Public_Static_RTHandle_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_CommandBuffer_ComputeShader_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_CreateTexture2DArrayFromTexture2D_Private_Static_Texture2DArray_Texture2D_String_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_CreateBlackUIntTextureArray_Private_Static_Texture_CommandBuffer_ComputeShader_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_CreateBlackUintTexture_Private_Static_Texture_CommandBuffer_ComputeShader_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_CreateBlackTexture3D_Private_Static_Texture3D_String_0;
	}
}
