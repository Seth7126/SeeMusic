using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200007F RID: 127
	public static class ShaderUtilities : global::Il2CppSystem.Object
	{
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0002E798 File Offset: 0x0002C998
		public unsafe static Shader ShaderRef_MobileSDF
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914733, RefRangeEnd = 914734, XrefRangeStart = 914714, XrefRangeEnd = 914733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0002E7E0 File Offset: 0x0002C9E0
		public unsafe static Shader ShaderRef_MobileBitmap
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914753, RefRangeEnd = 914754, XrefRangeStart = 914734, XrefRangeEnd = 914753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0002E828 File Offset: 0x0002CA28
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 915003, RefRangeEnd = 915011, XrefRangeStart = 914754, XrefRangeEnd = 915003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetShaderPropertyIDs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_GetShaderPropertyIDs_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0002E85C File Offset: 0x0002CA5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 915082, RefRangeEnd = 915084, XrefRangeStart = 915011, XrefRangeEnd = 915082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateShaderRatios(Material mat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_UpdateShaderRatios_Public_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0002E8A8 File Offset: 0x0002CAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915084, XrefRangeEnd = 915086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetFontExtent(Material material)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_GetFontExtent_Public_Static_Vector4_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0002E900 File Offset: 0x0002CB00
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 915114, RefRangeEnd = 915119, XrefRangeStart = 915086, XrefRangeEnd = 915114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMaskingEnabled(Material material)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_IsMaskingEnabled_Public_Static_Boolean_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0002E958 File Offset: 0x0002CB58
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 915227, RefRangeEnd = 915236, XrefRangeStart = 915119, XrefRangeEnd = 915227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPadding(Material material, bool enableExtraPadding, bool isBold)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableExtraPadding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBold;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_GetPadding_Public_Static_Single_Material_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0002E9D8 File Offset: 0x0002CBD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915236, XrefRangeEnd = 915341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPadding(Il2CppReferenceArray<Material> materials, bool enableExtraPadding, bool isBold)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(materials);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enableExtraPadding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBold;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShaderUtilities.NativeMethodInfoPtr_GetPadding_Public_Static_Single_Il2CppReferenceArray_1_Material_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0002EA58 File Offset: 0x0002CC58
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderUtilities()
		{
			Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "ShaderUtilities");
			ShaderUtilities.NativeFieldInfoPtr_ID_MainTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_MainTex");
			ShaderUtilities.NativeFieldInfoPtr_ID_FaceTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_FaceTex");
			ShaderUtilities.NativeFieldInfoPtr_ID_FaceColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_FaceColor");
			ShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_FaceDilate");
			ShaderUtilities.NativeFieldInfoPtr_ID_Shininess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_Shininess");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayColor");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayOffsetX");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayOffsetY");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayDilate");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlaySoftness");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayOffset");
			ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayIsoPerimeter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UnderlayIsoPerimeter");
			ShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_WeightNormal");
			ShaderUtilities.NativeFieldInfoPtr_ID_WeightBold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_WeightBold");
			ShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_OutlineTex");
			ShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_OutlineWidth");
			ShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_OutlineSoftness");
			ShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_OutlineColor");
			ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_Outline2Color");
			ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_Outline2Width");
			ShaderUtilities.NativeFieldInfoPtr_ID_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_Padding");
			ShaderUtilities.NativeFieldInfoPtr_ID_GradientScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GradientScale");
			ShaderUtilities.NativeFieldInfoPtr_ID_ScaleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ScaleX");
			ShaderUtilities.NativeFieldInfoPtr_ID_ScaleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ScaleY");
			ShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_PerspectiveFilter");
			ShaderUtilities.NativeFieldInfoPtr_ID_Sharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_Sharpness");
			ShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_TextureWidth");
			ShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_TextureHeight");
			ShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_BevelAmount");
			ShaderUtilities.NativeFieldInfoPtr_ID_GlowColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GlowColor");
			ShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GlowOffset");
			ShaderUtilities.NativeFieldInfoPtr_ID_GlowPower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GlowPower");
			ShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GlowOuter");
			ShaderUtilities.NativeFieldInfoPtr_ID_GlowInner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_GlowInner");
			ShaderUtilities.NativeFieldInfoPtr_ID_LightAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_LightAngle");
			ShaderUtilities.NativeFieldInfoPtr_ID_EnvMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_EnvMap");
			ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_EnvMatrix");
			ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_EnvMatrixRotation");
			ShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_MaskCoord");
			ShaderUtilities.NativeFieldInfoPtr_ID_ClipRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ClipRect");
			ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_MaskSoftnessX");
			ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_MaskSoftnessY");
			ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_VertexOffsetX");
			ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_VertexOffsetY");
			ShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_UseClipRect");
			ShaderUtilities.NativeFieldInfoPtr_ID_StencilID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_StencilID");
			ShaderUtilities.NativeFieldInfoPtr_ID_StencilOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_StencilOp");
			ShaderUtilities.NativeFieldInfoPtr_ID_StencilComp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_StencilComp");
			ShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_StencilReadMask");
			ShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_StencilWriteMask");
			ShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ShaderFlags");
			ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_A");
			ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_B");
			ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_C");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_Bevel");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_Glow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_Glow");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_Underlay");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_Ratios");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_MASK_SOFT");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_MASK_HARD");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_MASK_TEX");
			ShaderUtilities.NativeFieldInfoPtr_Keyword_Outline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "Keyword_Outline");
			ShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ShaderTag_ZTestMode");
			ShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "ShaderTag_CullMode");
			ShaderUtilities.NativeFieldInfoPtr_m_clamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "m_clamp");
			ShaderUtilities.NativeFieldInfoPtr_isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "isInitialized");
			ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "k_ShaderRef_MobileSDF");
			ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, "k_ShaderRef_MobileBitmap");
			ShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664314);
			ShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664315);
			ShaderUtilities.NativeMethodInfoPtr_GetShaderPropertyIDs_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664317);
			ShaderUtilities.NativeMethodInfoPtr_UpdateShaderRatios_Public_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664318);
			ShaderUtilities.NativeMethodInfoPtr_GetFontExtent_Public_Static_Vector4_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664319);
			ShaderUtilities.NativeMethodInfoPtr_IsMaskingEnabled_Public_Static_Boolean_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664320);
			ShaderUtilities.NativeMethodInfoPtr_GetPadding_Public_Static_Single_Material_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664321);
			ShaderUtilities.NativeMethodInfoPtr_GetPadding_Public_Static_Single_Il2CppReferenceArray_1_Material_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShaderUtilities>.NativeClassPtr, 100664322);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00002240 File Offset: 0x00000440
		public ShaderUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0002F070 File Offset: 0x0002D270
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0002F08E File Offset: 0x0002D28E
		public unsafe static int ID_MainTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_MainTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_MainTex, (void*)(&value));
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0002F0A0 File Offset: 0x0002D2A0
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0002F0BE File Offset: 0x0002D2BE
		public unsafe static int ID_FaceTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceTex, (void*)(&value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0002F0D0 File Offset: 0x0002D2D0
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0002F0EE File Offset: 0x0002D2EE
		public unsafe static int ID_FaceColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceColor, (void*)(&value));
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0002F100 File Offset: 0x0002D300
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0002F11E File Offset: 0x0002D31E
		public unsafe static int ID_FaceDilate
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate, (void*)(&value));
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0002F130 File Offset: 0x0002D330
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0002F14E File Offset: 0x0002D34E
		public unsafe static int ID_Shininess
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_Shininess, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_Shininess, (void*)(&value));
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0002F160 File Offset: 0x0002D360
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0002F17E File Offset: 0x0002D37E
		public unsafe static int ID_UnderlayColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor, (void*)(&value));
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0002F190 File Offset: 0x0002D390
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0002F1AE File Offset: 0x0002D3AE
		public unsafe static int ID_UnderlayOffsetX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX, (void*)(&value));
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0002F1C0 File Offset: 0x0002D3C0
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0002F1DE File Offset: 0x0002D3DE
		public unsafe static int ID_UnderlayOffsetY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY, (void*)(&value));
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0002F20E File Offset: 0x0002D40E
		public unsafe static int ID_UnderlayDilate
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate, (void*)(&value));
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0002F220 File Offset: 0x0002D420
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0002F23E File Offset: 0x0002D43E
		public unsafe static int ID_UnderlaySoftness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness, (void*)(&value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002F250 File Offset: 0x0002D450
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0002F26E File Offset: 0x0002D46E
		public unsafe static int ID_UnderlayOffset
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffset, (void*)(&value));
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0002F280 File Offset: 0x0002D480
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0002F29E File Offset: 0x0002D49E
		public unsafe static int ID_UnderlayIsoPerimeter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayIsoPerimeter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UnderlayIsoPerimeter, (void*)(&value));
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0002F2B0 File Offset: 0x0002D4B0
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0002F2CE File Offset: 0x0002D4CE
		public unsafe static int ID_WeightNormal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal, (void*)(&value));
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0002F2E0 File Offset: 0x0002D4E0
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x0002F2FE File Offset: 0x0002D4FE
		public unsafe static int ID_WeightBold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_WeightBold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_WeightBold, (void*)(&value));
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0002F310 File Offset: 0x0002D510
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0002F32E File Offset: 0x0002D52E
		public unsafe static int ID_OutlineTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex, (void*)(&value));
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0002F340 File Offset: 0x0002D540
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x0002F35E File Offset: 0x0002D55E
		public unsafe static int ID_OutlineWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth, (void*)(&value));
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x0002F370 File Offset: 0x0002D570
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x0002F38E File Offset: 0x0002D58E
		public unsafe static int ID_OutlineSoftness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness, (void*)(&value));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0002F3A0 File Offset: 0x0002D5A0
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0002F3BE File Offset: 0x0002D5BE
		public unsafe static int ID_OutlineColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor, (void*)(&value));
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0002F3D0 File Offset: 0x0002D5D0
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0002F3EE File Offset: 0x0002D5EE
		public unsafe static int ID_Outline2Color
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color, (void*)(&value));
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0002F400 File Offset: 0x0002D600
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x0002F41E File Offset: 0x0002D61E
		public unsafe static int ID_Outline2Width
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width, (void*)(&value));
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0002F430 File Offset: 0x0002D630
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x0002F44E File Offset: 0x0002D64E
		public unsafe static int ID_Padding
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_Padding, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_Padding, (void*)(&value));
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0002F460 File Offset: 0x0002D660
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0002F47E File Offset: 0x0002D67E
		public unsafe static int ID_GradientScale
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GradientScale, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GradientScale, (void*)(&value));
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0002F490 File Offset: 0x0002D690
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0002F4AE File Offset: 0x0002D6AE
		public unsafe static int ID_ScaleX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleX, (void*)(&value));
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0002F4C0 File Offset: 0x0002D6C0
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0002F4DE File Offset: 0x0002D6DE
		public unsafe static int ID_ScaleY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleY, (void*)(&value));
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0002F4F0 File Offset: 0x0002D6F0
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x0002F50E File Offset: 0x0002D70E
		public unsafe static int ID_PerspectiveFilter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter, (void*)(&value));
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0002F520 File Offset: 0x0002D720
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0002F53E File Offset: 0x0002D73E
		public unsafe static int ID_Sharpness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_Sharpness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_Sharpness, (void*)(&value));
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0002F550 File Offset: 0x0002D750
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0002F56E File Offset: 0x0002D76E
		public unsafe static int ID_TextureWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth, (void*)(&value));
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0002F580 File Offset: 0x0002D780
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x0002F59E File Offset: 0x0002D79E
		public unsafe static int ID_TextureHeight
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight, (void*)(&value));
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0002F5B0 File Offset: 0x0002D7B0
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x0002F5CE File Offset: 0x0002D7CE
		public unsafe static int ID_BevelAmount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount, (void*)(&value));
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0002F5E0 File Offset: 0x0002D7E0
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x0002F5FE File Offset: 0x0002D7FE
		public unsafe static int ID_GlowColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowColor, (void*)(&value));
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0002F610 File Offset: 0x0002D810
		// (set) Token: 0x06000A46 RID: 2630 RVA: 0x0002F62E File Offset: 0x0002D82E
		public unsafe static int ID_GlowOffset
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset, (void*)(&value));
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0002F640 File Offset: 0x0002D840
		// (set) Token: 0x06000A48 RID: 2632 RVA: 0x0002F65E File Offset: 0x0002D85E
		public unsafe static int ID_GlowPower
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowPower, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowPower, (void*)(&value));
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0002F670 File Offset: 0x0002D870
		// (set) Token: 0x06000A4A RID: 2634 RVA: 0x0002F68E File Offset: 0x0002D88E
		public unsafe static int ID_GlowOuter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter, (void*)(&value));
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0002F6A0 File Offset: 0x0002D8A0
		// (set) Token: 0x06000A4C RID: 2636 RVA: 0x0002F6BE File Offset: 0x0002D8BE
		public unsafe static int ID_GlowInner
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowInner, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_GlowInner, (void*)(&value));
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x0002F6D0 File Offset: 0x0002D8D0
		// (set) Token: 0x06000A4E RID: 2638 RVA: 0x0002F6EE File Offset: 0x0002D8EE
		public unsafe static int ID_LightAngle
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_LightAngle, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_LightAngle, (void*)(&value));
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x0002F700 File Offset: 0x0002D900
		// (set) Token: 0x06000A50 RID: 2640 RVA: 0x0002F71E File Offset: 0x0002D91E
		public unsafe static int ID_EnvMap
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMap, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMap, (void*)(&value));
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0002F730 File Offset: 0x0002D930
		// (set) Token: 0x06000A52 RID: 2642 RVA: 0x0002F74E File Offset: 0x0002D94E
		public unsafe static int ID_EnvMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix, (void*)(&value));
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0002F760 File Offset: 0x0002D960
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x0002F77E File Offset: 0x0002D97E
		public unsafe static int ID_EnvMatrixRotation
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation, (void*)(&value));
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0002F790 File Offset: 0x0002D990
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0002F7AE File Offset: 0x0002D9AE
		public unsafe static int ID_MaskCoord
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord, (void*)(&value));
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0002F7C0 File Offset: 0x0002D9C0
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0002F7DE File Offset: 0x0002D9DE
		public unsafe static int ID_ClipRect
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ClipRect, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ClipRect, (void*)(&value));
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0002F7F0 File Offset: 0x0002D9F0
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0002F80E File Offset: 0x0002DA0E
		public unsafe static int ID_MaskSoftnessX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX, (void*)(&value));
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0002F820 File Offset: 0x0002DA20
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0002F83E File Offset: 0x0002DA3E
		public unsafe static int ID_MaskSoftnessY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY, (void*)(&value));
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0002F850 File Offset: 0x0002DA50
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x0002F86E File Offset: 0x0002DA6E
		public unsafe static int ID_VertexOffsetX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX, (void*)(&value));
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0002F880 File Offset: 0x0002DA80
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0002F89E File Offset: 0x0002DA9E
		public unsafe static int ID_VertexOffsetY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY, (void*)(&value));
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0002F8B0 File Offset: 0x0002DAB0
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0002F8CE File Offset: 0x0002DACE
		public unsafe static int ID_UseClipRect
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect, (void*)(&value));
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0002F8E0 File Offset: 0x0002DAE0
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0002F8FE File Offset: 0x0002DAFE
		public unsafe static int ID_StencilID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilID, (void*)(&value));
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0002F910 File Offset: 0x0002DB10
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0002F92E File Offset: 0x0002DB2E
		public unsafe static int ID_StencilOp
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilOp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilOp, (void*)(&value));
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0002F940 File Offset: 0x0002DB40
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0002F95E File Offset: 0x0002DB5E
		public unsafe static int ID_StencilComp
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilComp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilComp, (void*)(&value));
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0002F970 File Offset: 0x0002DB70
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0002F98E File Offset: 0x0002DB8E
		public unsafe static int ID_StencilReadMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask, (void*)(&value));
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0002F9A0 File Offset: 0x0002DBA0
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0002F9BE File Offset: 0x0002DBBE
		public unsafe static int ID_StencilWriteMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask, (void*)(&value));
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0002F9D0 File Offset: 0x0002DBD0
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0002F9EE File Offset: 0x0002DBEE
		public unsafe static int ID_ShaderFlags
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags, (void*)(&value));
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0002FA00 File Offset: 0x0002DC00
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x0002FA1E File Offset: 0x0002DC1E
		public unsafe static int ID_ScaleRatio_A
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A, (void*)(&value));
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x0002FA30 File Offset: 0x0002DC30
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x0002FA4E File Offset: 0x0002DC4E
		public unsafe static int ID_ScaleRatio_B
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B, (void*)(&value));
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x0002FA60 File Offset: 0x0002DC60
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x0002FA7E File Offset: 0x0002DC7E
		public unsafe static int ID_ScaleRatio_C
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C, (void*)(&value));
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x0002FA90 File Offset: 0x0002DC90
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x0002FAB0 File Offset: 0x0002DCB0
		public unsafe static string Keyword_Bevel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0002FAC8 File Offset: 0x0002DCC8
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x0002FAE8 File Offset: 0x0002DCE8
		public unsafe static string Keyword_Glow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Glow, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Glow, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0002FB00 File Offset: 0x0002DD00
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x0002FB20 File Offset: 0x0002DD20
		public unsafe static string Keyword_Underlay
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0002FB38 File Offset: 0x0002DD38
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x0002FB58 File Offset: 0x0002DD58
		public unsafe static string Keyword_Ratios
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0002FB70 File Offset: 0x0002DD70
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x0002FB90 File Offset: 0x0002DD90
		public unsafe static string Keyword_MASK_SOFT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0002FBA8 File Offset: 0x0002DDA8
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x0002FBC8 File Offset: 0x0002DDC8
		public unsafe static string Keyword_MASK_HARD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0002FBE0 File Offset: 0x0002DDE0
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x0002FC00 File Offset: 0x0002DE00
		public unsafe static string Keyword_MASK_TEX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x0002FC18 File Offset: 0x0002DE18
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x0002FC38 File Offset: 0x0002DE38
		public unsafe static string Keyword_Outline
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Outline, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_Keyword_Outline, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x0002FC50 File Offset: 0x0002DE50
		// (set) Token: 0x06000A86 RID: 2694 RVA: 0x0002FC70 File Offset: 0x0002DE70
		public unsafe static string ShaderTag_ZTestMode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x0002FC88 File Offset: 0x0002DE88
		// (set) Token: 0x06000A88 RID: 2696 RVA: 0x0002FCA8 File Offset: 0x0002DEA8
		public unsafe static string ShaderTag_CullMode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0002FCC0 File Offset: 0x0002DEC0
		// (set) Token: 0x06000A8A RID: 2698 RVA: 0x0002FCDE File Offset: 0x0002DEDE
		public unsafe static float m_clamp
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_m_clamp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_m_clamp, (void*)(&value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0002FCF0 File Offset: 0x0002DEF0
		// (set) Token: 0x06000A8C RID: 2700 RVA: 0x0002FD0E File Offset: 0x0002DF0E
		public unsafe static bool isInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_isInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_isInitialized, (void*)(&value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0002FD20 File Offset: 0x0002DF20
		// (set) Token: 0x06000A8E RID: 2702 RVA: 0x0002FD4B File Offset: 0x0002DF4B
		public unsafe static Shader k_ShaderRef_MobileSDF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x0002FD60 File Offset: 0x0002DF60
		// (set) Token: 0x06000A90 RID: 2704 RVA: 0x0002FD8B File Offset: 0x0002DF8B
		public unsafe static Shader k_ShaderRef_MobileBitmap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeFieldInfoPtr_ID_MainTex;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceTex;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceColor;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceDilate;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeFieldInfoPtr_ID_Shininess;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayColor;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayOffsetX;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayOffsetY;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayDilate;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlaySoftness;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayOffset;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayIsoPerimeter;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeFieldInfoPtr_ID_WeightNormal;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeFieldInfoPtr_ID_WeightBold;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineTex;

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineWidth;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineSoftness;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineColor;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeFieldInfoPtr_ID_Outline2Color;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeFieldInfoPtr_ID_Outline2Width;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeFieldInfoPtr_ID_Padding;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeFieldInfoPtr_ID_GradientScale;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleX;

		// Token: 0x0400080A RID: 2058
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleY;

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeFieldInfoPtr_ID_PerspectiveFilter;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeFieldInfoPtr_ID_Sharpness;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeFieldInfoPtr_ID_TextureWidth;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeFieldInfoPtr_ID_TextureHeight;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeFieldInfoPtr_ID_BevelAmount;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowColor;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowOffset;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowPower;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowOuter;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowInner;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeFieldInfoPtr_ID_LightAngle;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMap;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMatrix;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMatrixRotation;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskCoord;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeFieldInfoPtr_ID_ClipRect;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskSoftnessX;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskSoftnessY;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeFieldInfoPtr_ID_VertexOffsetX;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeFieldInfoPtr_ID_VertexOffsetY;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeFieldInfoPtr_ID_UseClipRect;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilID;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilOp;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilComp;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilReadMask;

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilWriteMask;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeFieldInfoPtr_ID_ShaderFlags;

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_A;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_B;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_C;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Bevel;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Glow;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Underlay;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Ratios;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_SOFT;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_HARD;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_TEX;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Outline;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeFieldInfoPtr_ShaderTag_ZTestMode;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeFieldInfoPtr_ShaderTag_CullMode;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeFieldInfoPtr_m_clamp;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeFieldInfoPtr_isInitialized;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderRef_MobileSDF;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderRef_MobileBitmap;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_GetShaderPropertyIDs_Public_Static_Void_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_UpdateShaderRatios_Public_Static_Void_Material_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_GetFontExtent_Public_Static_Vector4_Material_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_IsMaskingEnabled_Public_Static_Boolean_Material_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_GetPadding_Public_Static_Single_Material_Boolean_Boolean_0;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeMethodInfoPtr_GetPadding_Public_Static_Single_Il2CppReferenceArray_1_Material_Boolean_Boolean_0;
	}
}
