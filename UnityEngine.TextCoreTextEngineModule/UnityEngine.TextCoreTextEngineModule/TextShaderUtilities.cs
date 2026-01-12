using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003E RID: 62
	public static class TextShaderUtilities : Object
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x000182E0 File Offset: 0x000164E0
		public unsafe static Shader ShaderRef_MobileSDF
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1047033, RefRangeEnd = 1047034, XrefRangeStart = 1047002, XrefRangeEnd = 1047033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00018328 File Offset: 0x00016528
		public unsafe static Shader ShaderRef_MobileBitmap
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1047065, RefRangeEnd = 1047066, XrefRangeStart = 1047034, XrefRangeEnd = 1047065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00018370 File Offset: 0x00016570
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1047280, RefRangeEnd = 1047282, XrefRangeStart = 1047066, XrefRangeEnd = 1047280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetShaderPropertyIDs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_GetShaderPropertyIDs_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000183A4 File Offset: 0x000165A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047353, RefRangeEnd = 1047354, XrefRangeStart = 1047282, XrefRangeEnd = 1047353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateShaderRatios(Material mat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_UpdateShaderRatios_Private_Static_Void_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000183F0 File Offset: 0x000165F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047382, RefRangeEnd = 1047383, XrefRangeStart = 1047354, XrefRangeEnd = 1047382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMaskingEnabled(Material material)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_IsMaskingEnabled_Internal_Static_Boolean_Material_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00018448 File Offset: 0x00016648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047501, RefRangeEnd = 1047502, XrefRangeStart = 1047383, XrefRangeEnd = 1047501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShaderUtilities.NativeMethodInfoPtr_GetPadding_Internal_Static_Single_Material_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000184C8 File Offset: 0x000166C8
		// Note: this type is marked as 'beforefieldinit'.
		static TextShaderUtilities()
		{
			Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextShaderUtilities");
			TextShaderUtilities.NativeFieldInfoPtr_ID_MainTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_MainTex");
			TextShaderUtilities.NativeFieldInfoPtr_ID_FaceTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_FaceTex");
			TextShaderUtilities.NativeFieldInfoPtr_ID_FaceColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_FaceColor");
			TextShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_FaceDilate");
			TextShaderUtilities.NativeFieldInfoPtr_ID_Shininess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_Shininess");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UnderlayColor");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UnderlayOffsetX");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UnderlayOffsetY");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UnderlayDilate");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UnderlaySoftness");
			TextShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_WeightNormal");
			TextShaderUtilities.NativeFieldInfoPtr_ID_WeightBold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_WeightBold");
			TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_OutlineTex");
			TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_OutlineWidth");
			TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_OutlineSoftness");
			TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_OutlineColor");
			TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_Outline2Color");
			TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_Outline2Width");
			TextShaderUtilities.NativeFieldInfoPtr_ID_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_Padding");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GradientScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GradientScale");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ScaleX");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ScaleY");
			TextShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_PerspectiveFilter");
			TextShaderUtilities.NativeFieldInfoPtr_ID_Sharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_Sharpness");
			TextShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_TextureWidth");
			TextShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_TextureHeight");
			TextShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_BevelAmount");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GlowColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GlowColor");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GlowOffset");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GlowPower = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GlowPower");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GlowOuter");
			TextShaderUtilities.NativeFieldInfoPtr_ID_GlowInner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_GlowInner");
			TextShaderUtilities.NativeFieldInfoPtr_ID_LightAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_LightAngle");
			TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_EnvMap");
			TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_EnvMatrix");
			TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_EnvMatrixRotation");
			TextShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_MaskCoord");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ClipRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ClipRect");
			TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_MaskSoftnessX");
			TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_MaskSoftnessY");
			TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_VertexOffsetX");
			TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_VertexOffsetY");
			TextShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_UseClipRect");
			TextShaderUtilities.NativeFieldInfoPtr_ID_StencilID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_StencilID");
			TextShaderUtilities.NativeFieldInfoPtr_ID_StencilOp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_StencilOp");
			TextShaderUtilities.NativeFieldInfoPtr_ID_StencilComp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_StencilComp");
			TextShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_StencilReadMask");
			TextShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_StencilWriteMask");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ShaderFlags");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_A");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_B");
			TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ID_ScaleRatio_C");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_Bevel");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_Glow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_Glow");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_Underlay");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_Ratios");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_MASK_SOFT");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_MASK_HARD");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_MASK_TEX");
			TextShaderUtilities.NativeFieldInfoPtr_Keyword_Outline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "Keyword_Outline");
			TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ShaderTag_ZTestMode");
			TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "ShaderTag_CullMode");
			TextShaderUtilities.NativeFieldInfoPtr_m_clamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "m_clamp");
			TextShaderUtilities.NativeFieldInfoPtr_isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "isInitialized");
			TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "k_ShaderRef_MobileSDF");
			TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, "k_ShaderRef_MobileBitmap");
			TextShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663640);
			TextShaderUtilities.NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663641);
			TextShaderUtilities.NativeMethodInfoPtr_GetShaderPropertyIDs_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663643);
			TextShaderUtilities.NativeMethodInfoPtr_UpdateShaderRatios_Private_Static_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663644);
			TextShaderUtilities.NativeMethodInfoPtr_IsMaskingEnabled_Internal_Static_Boolean_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663645);
			TextShaderUtilities.NativeMethodInfoPtr_GetPadding_Internal_Static_Single_Material_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShaderUtilities>.NativeClassPtr, 100663646);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000233C File Offset: 0x0000053C
		public TextShaderUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00018A90 File Offset: 0x00016C90
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00018AAE File Offset: 0x00016CAE
		public unsafe static int ID_MainTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MainTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MainTex, (void*)(&value));
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00018AC0 File Offset: 0x00016CC0
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x00018ADE File Offset: 0x00016CDE
		public unsafe static int ID_FaceTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceTex, (void*)(&value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x00018AF0 File Offset: 0x00016CF0
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x00018B0E File Offset: 0x00016D0E
		public unsafe static int ID_FaceColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceColor, (void*)(&value));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00018B20 File Offset: 0x00016D20
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00018B3E File Offset: 0x00016D3E
		public unsafe static int ID_FaceDilate
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_FaceDilate, (void*)(&value));
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00018B50 File Offset: 0x00016D50
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00018B6E File Offset: 0x00016D6E
		public unsafe static int ID_Shininess
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Shininess, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Shininess, (void*)(&value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00018B80 File Offset: 0x00016D80
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x00018B9E File Offset: 0x00016D9E
		public unsafe static int ID_UnderlayColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayColor, (void*)(&value));
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x00018BB0 File Offset: 0x00016DB0
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00018BCE File Offset: 0x00016DCE
		public unsafe static int ID_UnderlayOffsetX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetX, (void*)(&value));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00018BE0 File Offset: 0x00016DE0
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00018BFE File Offset: 0x00016DFE
		public unsafe static int ID_UnderlayOffsetY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayOffsetY, (void*)(&value));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00018C10 File Offset: 0x00016E10
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x00018C2E File Offset: 0x00016E2E
		public unsafe static int ID_UnderlayDilate
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlayDilate, (void*)(&value));
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00018C40 File Offset: 0x00016E40
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00018C5E File Offset: 0x00016E5E
		public unsafe static int ID_UnderlaySoftness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UnderlaySoftness, (void*)(&value));
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00018C70 File Offset: 0x00016E70
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00018C8E File Offset: 0x00016E8E
		public unsafe static int ID_WeightNormal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_WeightNormal, (void*)(&value));
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00018CA0 File Offset: 0x00016EA0
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00018CBE File Offset: 0x00016EBE
		public unsafe static int ID_WeightBold
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_WeightBold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_WeightBold, (void*)(&value));
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00018CD0 File Offset: 0x00016ED0
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00018CEE File Offset: 0x00016EEE
		public unsafe static int ID_OutlineTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineTex, (void*)(&value));
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x00018D00 File Offset: 0x00016F00
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00018D1E File Offset: 0x00016F1E
		public unsafe static int ID_OutlineWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineWidth, (void*)(&value));
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00018D30 File Offset: 0x00016F30
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00018D4E File Offset: 0x00016F4E
		public unsafe static int ID_OutlineSoftness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineSoftness, (void*)(&value));
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00018D60 File Offset: 0x00016F60
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x00018D7E File Offset: 0x00016F7E
		public unsafe static int ID_OutlineColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_OutlineColor, (void*)(&value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00018D90 File Offset: 0x00016F90
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00018DAE File Offset: 0x00016FAE
		public unsafe static int ID_Outline2Color
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Color, (void*)(&value));
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00018DC0 File Offset: 0x00016FC0
		// (set) Token: 0x06000571 RID: 1393 RVA: 0x00018DDE File Offset: 0x00016FDE
		public unsafe static int ID_Outline2Width
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Outline2Width, (void*)(&value));
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00018DF0 File Offset: 0x00016FF0
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x00018E0E File Offset: 0x0001700E
		public unsafe static int ID_Padding
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Padding, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Padding, (void*)(&value));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00018E20 File Offset: 0x00017020
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00018E3E File Offset: 0x0001703E
		public unsafe static int ID_GradientScale
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GradientScale, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GradientScale, (void*)(&value));
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00018E50 File Offset: 0x00017050
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00018E6E File Offset: 0x0001706E
		public unsafe static int ID_ScaleX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleX, (void*)(&value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00018E80 File Offset: 0x00017080
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00018E9E File Offset: 0x0001709E
		public unsafe static int ID_ScaleY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleY, (void*)(&value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00018EB0 File Offset: 0x000170B0
		// (set) Token: 0x0600057B RID: 1403 RVA: 0x00018ECE File Offset: 0x000170CE
		public unsafe static int ID_PerspectiveFilter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_PerspectiveFilter, (void*)(&value));
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00018EE0 File Offset: 0x000170E0
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x00018EFE File Offset: 0x000170FE
		public unsafe static int ID_Sharpness
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Sharpness, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_Sharpness, (void*)(&value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x00018F10 File Offset: 0x00017110
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x00018F2E File Offset: 0x0001712E
		public unsafe static int ID_TextureWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_TextureWidth, (void*)(&value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00018F40 File Offset: 0x00017140
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00018F5E File Offset: 0x0001715E
		public unsafe static int ID_TextureHeight
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_TextureHeight, (void*)(&value));
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00018F70 File Offset: 0x00017170
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00018F8E File Offset: 0x0001718E
		public unsafe static int ID_BevelAmount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_BevelAmount, (void*)(&value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x00018FA0 File Offset: 0x000171A0
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x00018FBE File Offset: 0x000171BE
		public unsafe static int ID_GlowColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowColor, (void*)(&value));
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x00018FD0 File Offset: 0x000171D0
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00018FEE File Offset: 0x000171EE
		public unsafe static int ID_GlowOffset
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOffset, (void*)(&value));
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00019000 File Offset: 0x00017200
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0001901E File Offset: 0x0001721E
		public unsafe static int ID_GlowPower
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowPower, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowPower, (void*)(&value));
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x00019030 File Offset: 0x00017230
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0001904E File Offset: 0x0001724E
		public unsafe static int ID_GlowOuter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowOuter, (void*)(&value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x00019060 File Offset: 0x00017260
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0001907E File Offset: 0x0001727E
		public unsafe static int ID_GlowInner
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowInner, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_GlowInner, (void*)(&value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00019090 File Offset: 0x00017290
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x000190AE File Offset: 0x000172AE
		public unsafe static int ID_LightAngle
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_LightAngle, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_LightAngle, (void*)(&value));
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x000190C0 File Offset: 0x000172C0
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x000190DE File Offset: 0x000172DE
		public unsafe static int ID_EnvMap
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMap, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMap, (void*)(&value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x000190F0 File Offset: 0x000172F0
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001910E File Offset: 0x0001730E
		public unsafe static int ID_EnvMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrix, (void*)(&value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00019120 File Offset: 0x00017320
		// (set) Token: 0x06000595 RID: 1429 RVA: 0x0001913E File Offset: 0x0001733E
		public unsafe static int ID_EnvMatrixRotation
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_EnvMatrixRotation, (void*)(&value));
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x00019150 File Offset: 0x00017350
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001916E File Offset: 0x0001736E
		public unsafe static int ID_MaskCoord
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskCoord, (void*)(&value));
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x00019180 File Offset: 0x00017380
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001919E File Offset: 0x0001739E
		public unsafe static int ID_ClipRect
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ClipRect, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ClipRect, (void*)(&value));
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000191B0 File Offset: 0x000173B0
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x000191CE File Offset: 0x000173CE
		public unsafe static int ID_MaskSoftnessX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessX, (void*)(&value));
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x000191E0 File Offset: 0x000173E0
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x000191FE File Offset: 0x000173FE
		public unsafe static int ID_MaskSoftnessY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_MaskSoftnessY, (void*)(&value));
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00019210 File Offset: 0x00017410
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0001922E File Offset: 0x0001742E
		public unsafe static int ID_VertexOffsetX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetX, (void*)(&value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00019240 File Offset: 0x00017440
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x0001925E File Offset: 0x0001745E
		public unsafe static int ID_VertexOffsetY
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_VertexOffsetY, (void*)(&value));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00019270 File Offset: 0x00017470
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0001928E File Offset: 0x0001748E
		public unsafe static int ID_UseClipRect
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_UseClipRect, (void*)(&value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x000192A0 File Offset: 0x000174A0
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x000192BE File Offset: 0x000174BE
		public unsafe static int ID_StencilID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilID, (void*)(&value));
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000192D0 File Offset: 0x000174D0
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x000192EE File Offset: 0x000174EE
		public unsafe static int ID_StencilOp
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilOp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilOp, (void*)(&value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00019300 File Offset: 0x00017500
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0001931E File Offset: 0x0001751E
		public unsafe static int ID_StencilComp
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilComp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilComp, (void*)(&value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00019330 File Offset: 0x00017530
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0001934E File Offset: 0x0001754E
		public unsafe static int ID_StencilReadMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilReadMask, (void*)(&value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00019360 File Offset: 0x00017560
		// (set) Token: 0x060005AD RID: 1453 RVA: 0x0001937E File Offset: 0x0001757E
		public unsafe static int ID_StencilWriteMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_StencilWriteMask, (void*)(&value));
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00019390 File Offset: 0x00017590
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x000193AE File Offset: 0x000175AE
		public unsafe static int ID_ShaderFlags
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ShaderFlags, (void*)(&value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000193C0 File Offset: 0x000175C0
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x000193DE File Offset: 0x000175DE
		public unsafe static int ID_ScaleRatio_A
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_A, (void*)(&value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000193F0 File Offset: 0x000175F0
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0001940E File Offset: 0x0001760E
		public unsafe static int ID_ScaleRatio_B
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_B, (void*)(&value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00019420 File Offset: 0x00017620
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0001943E File Offset: 0x0001763E
		public unsafe static int ID_ScaleRatio_C
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ID_ScaleRatio_C, (void*)(&value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00019450 File Offset: 0x00017650
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x00019470 File Offset: 0x00017670
		public unsafe static string Keyword_Bevel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Bevel, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00019488 File Offset: 0x00017688
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x000194A8 File Offset: 0x000176A8
		public unsafe static string Keyword_Glow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Glow, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Glow, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x000194C0 File Offset: 0x000176C0
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x000194E0 File Offset: 0x000176E0
		public unsafe static string Keyword_Underlay
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Underlay, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000194F8 File Offset: 0x000176F8
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x00019518 File Offset: 0x00017718
		public unsafe static string Keyword_Ratios
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Ratios, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00019530 File Offset: 0x00017730
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00019550 File Offset: 0x00017750
		public unsafe static string Keyword_MASK_SOFT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_SOFT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00019568 File Offset: 0x00017768
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00019588 File Offset: 0x00017788
		public unsafe static string Keyword_MASK_HARD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_HARD, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x000195A0 File Offset: 0x000177A0
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x000195C0 File Offset: 0x000177C0
		public unsafe static string Keyword_MASK_TEX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_MASK_TEX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000195D8 File Offset: 0x000177D8
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x000195F8 File Offset: 0x000177F8
		public unsafe static string Keyword_Outline
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Outline, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_Keyword_Outline, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00019610 File Offset: 0x00017810
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00019630 File Offset: 0x00017830
		public unsafe static string ShaderTag_ZTestMode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_ZTestMode, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00019648 File Offset: 0x00017848
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00019668 File Offset: 0x00017868
		public unsafe static string ShaderTag_CullMode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_ShaderTag_CullMode, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00019680 File Offset: 0x00017880
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001969E File Offset: 0x0001789E
		public unsafe static float m_clamp
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_m_clamp, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_m_clamp, (void*)(&value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000196B0 File Offset: 0x000178B0
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x000196CE File Offset: 0x000178CE
		public unsafe static bool isInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_isInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_isInitialized, (void*)(&value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000196E0 File Offset: 0x000178E0
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001970B File Offset: 0x0001790B
		public unsafe static Shader k_ShaderRef_MobileSDF
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileSDF, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00019720 File Offset: 0x00017920
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0001974B File Offset: 0x0001794B
		public unsafe static Shader k_ShaderRef_MobileBitmap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextShaderUtilities.NativeFieldInfoPtr_k_ShaderRef_MobileBitmap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00008605 File Offset: 0x00006805
		public static Shader ShaderRef_Sprite
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00019760 File Offset: 0x00017960
		public static Vector4 GetFontExtent(Material material)
		{
			return Vector4.zero;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00008605 File Offset: 0x00006805
		public static float GetPadding(Il2CppReferenceArray<Material> materials, bool enableExtraPadding, bool isBold)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400045F RID: 1119
		private static readonly IntPtr NativeFieldInfoPtr_ID_MainTex;

		// Token: 0x04000460 RID: 1120
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceTex;

		// Token: 0x04000461 RID: 1121
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceColor;

		// Token: 0x04000462 RID: 1122
		private static readonly IntPtr NativeFieldInfoPtr_ID_FaceDilate;

		// Token: 0x04000463 RID: 1123
		private static readonly IntPtr NativeFieldInfoPtr_ID_Shininess;

		// Token: 0x04000464 RID: 1124
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayColor;

		// Token: 0x04000465 RID: 1125
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayOffsetX;

		// Token: 0x04000466 RID: 1126
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayOffsetY;

		// Token: 0x04000467 RID: 1127
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlayDilate;

		// Token: 0x04000468 RID: 1128
		private static readonly IntPtr NativeFieldInfoPtr_ID_UnderlaySoftness;

		// Token: 0x04000469 RID: 1129
		private static readonly IntPtr NativeFieldInfoPtr_ID_WeightNormal;

		// Token: 0x0400046A RID: 1130
		private static readonly IntPtr NativeFieldInfoPtr_ID_WeightBold;

		// Token: 0x0400046B RID: 1131
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineTex;

		// Token: 0x0400046C RID: 1132
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineWidth;

		// Token: 0x0400046D RID: 1133
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineSoftness;

		// Token: 0x0400046E RID: 1134
		private static readonly IntPtr NativeFieldInfoPtr_ID_OutlineColor;

		// Token: 0x0400046F RID: 1135
		private static readonly IntPtr NativeFieldInfoPtr_ID_Outline2Color;

		// Token: 0x04000470 RID: 1136
		private static readonly IntPtr NativeFieldInfoPtr_ID_Outline2Width;

		// Token: 0x04000471 RID: 1137
		private static readonly IntPtr NativeFieldInfoPtr_ID_Padding;

		// Token: 0x04000472 RID: 1138
		private static readonly IntPtr NativeFieldInfoPtr_ID_GradientScale;

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleX;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleY;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_ID_PerspectiveFilter;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_ID_Sharpness;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeFieldInfoPtr_ID_TextureWidth;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeFieldInfoPtr_ID_TextureHeight;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeFieldInfoPtr_ID_BevelAmount;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowColor;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowOffset;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowPower;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowOuter;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeFieldInfoPtr_ID_GlowInner;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeFieldInfoPtr_ID_LightAngle;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMap;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMatrix;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeFieldInfoPtr_ID_EnvMatrixRotation;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskCoord;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeFieldInfoPtr_ID_ClipRect;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskSoftnessX;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeFieldInfoPtr_ID_MaskSoftnessY;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeFieldInfoPtr_ID_VertexOffsetX;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeFieldInfoPtr_ID_VertexOffsetY;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeFieldInfoPtr_ID_UseClipRect;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilID;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilOp;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilComp;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilReadMask;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeFieldInfoPtr_ID_StencilWriteMask;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeFieldInfoPtr_ID_ShaderFlags;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_A;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_B;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeFieldInfoPtr_ID_ScaleRatio_C;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Bevel;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Glow;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Underlay;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Ratios;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_SOFT;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_HARD;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_MASK_TEX;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeFieldInfoPtr_Keyword_Outline;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeFieldInfoPtr_ShaderTag_ZTestMode;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeFieldInfoPtr_ShaderTag_CullMode;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeFieldInfoPtr_m_clamp;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeFieldInfoPtr_isInitialized;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderRef_MobileSDF;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderRef_MobileBitmap;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr_get_ShaderRef_MobileSDF_Internal_Static_get_Shader_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr_get_ShaderRef_MobileBitmap_Internal_Static_get_Shader_0;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeMethodInfoPtr_GetShaderPropertyIDs_Internal_Static_Void_0;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_UpdateShaderRatios_Private_Static_Void_Material_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_IsMaskingEnabled_Internal_Static_Boolean_Material_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_GetPadding_Internal_Static_Single_Material_Boolean_Boolean_0;
	}
}
