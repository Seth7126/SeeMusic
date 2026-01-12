using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001B7 RID: 439
	public class ColorGradingLutPass : ScriptableRenderPass
	{
		// Token: 0x06001C88 RID: 7304 RVA: 0x0007BC98 File Offset: 0x00079E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744276, RefRangeEnd = 744277, XrefRangeStart = 744252, XrefRangeEnd = 744276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorGradingLutPass(RenderPassEvent evt, PostProcessData data)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref evt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorGradingLutPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x0007BD10 File Offset: 0x00079F10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 744277, RefRangeEnd = 744278, XrefRangeStart = 744277, XrefRangeEnd = 744277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup([In] ref RenderTargetHandle internalLut)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &internalLut;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorGradingLutPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTargetHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x0007BD68 File Offset: 0x00079F68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744278, XrefRangeEnd = 744414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorGradingLutPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x0007BDE0 File Offset: 0x00079FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 744414, XrefRangeEnd = 744419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFinishCameraStackRendering(CommandBuffer cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ColorGradingLutPass.NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_Void_CommandBuffer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0007BE44 File Offset: 0x0007A044
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 744424, RefRangeEnd = 744427, XrefRangeStart = 744419, XrefRangeEnd = 744424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorGradingLutPass.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x0007BE88 File Offset: 0x0007A088
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 744445, RefRangeEnd = 744447, XrefRangeStart = 744427, XrefRangeEnd = 744445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material __ctor_g__Load_6_0(Shader shader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(shader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorGradingLutPass.NativeMethodInfoPtr___ctor_g__Load_6_0_Private_Material_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0007BEF8 File Offset: 0x0007A0F8
		// Note: this type is marked as 'beforefieldinit'.
		static ColorGradingLutPass()
		{
			Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "ColorGradingLutPass");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr);
			ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderLdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_LutBuilderLdr");
			ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderHdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_LutBuilderHdr");
			ColorGradingLutPass.NativeFieldInfoPtr_m_HdrLutFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_HdrLutFormat");
			ColorGradingLutPass.NativeFieldInfoPtr_m_LdrLutFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_LdrLutFormat");
			ColorGradingLutPass.NativeFieldInfoPtr_m_InternalLut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_InternalLut");
			ColorGradingLutPass.NativeFieldInfoPtr_m_AllowColorGradingACESHDR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "m_AllowColorGradingACESHDR");
			ColorGradingLutPass.NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665760);
			ColorGradingLutPass.NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTargetHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665761);
			ColorGradingLutPass.NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665762);
			ColorGradingLutPass.NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665763);
			ColorGradingLutPass.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665764);
			ColorGradingLutPass.NativeMethodInfoPtr___ctor_g__Load_6_0_Private_Material_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, 100665765);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00003854 File Offset: 0x00001A54
		public ColorGradingLutPass(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0007C018 File Offset: 0x0007A218
		// (set) Token: 0x06001C91 RID: 7313 RVA: 0x0007C04C File Offset: 0x0007A24C
		public unsafe Material m_LutBuilderLdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderLdr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderLdr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001C92 RID: 7314 RVA: 0x0007C074 File Offset: 0x0007A274
		// (set) Token: 0x06001C93 RID: 7315 RVA: 0x0007C0A8 File Offset: 0x0007A2A8
		public unsafe Material m_LutBuilderHdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderHdr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LutBuilderHdr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001C94 RID: 7316 RVA: 0x0007C0D0 File Offset: 0x0007A2D0
		// (set) Token: 0x06001C95 RID: 7317 RVA: 0x0007C0F8 File Offset: 0x0007A2F8
		public unsafe GraphicsFormat m_HdrLutFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_HdrLutFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_HdrLutFormat)) = value;
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001C96 RID: 7318 RVA: 0x0007C11C File Offset: 0x0007A31C
		// (set) Token: 0x06001C97 RID: 7319 RVA: 0x0007C144 File Offset: 0x0007A344
		public unsafe GraphicsFormat m_LdrLutFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LdrLutFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_LdrLutFormat)) = value;
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0007C168 File Offset: 0x0007A368
		// (set) Token: 0x06001C99 RID: 7321 RVA: 0x0007C190 File Offset: 0x0007A390
		public unsafe RenderTargetHandle m_InternalLut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_InternalLut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_InternalLut)) = value;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		// (set) Token: 0x06001C9B RID: 7323 RVA: 0x0007C1DC File Offset: 0x0007A3DC
		public unsafe bool m_AllowColorGradingACESHDR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_AllowColorGradingACESHDR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorGradingLutPass.NativeFieldInfoPtr_m_AllowColorGradingACESHDR)) = value;
			}
		}

		// Token: 0x04001423 RID: 5155
		private static readonly IntPtr NativeFieldInfoPtr_m_LutBuilderLdr;

		// Token: 0x04001424 RID: 5156
		private static readonly IntPtr NativeFieldInfoPtr_m_LutBuilderHdr;

		// Token: 0x04001425 RID: 5157
		private static readonly IntPtr NativeFieldInfoPtr_m_HdrLutFormat;

		// Token: 0x04001426 RID: 5158
		private static readonly IntPtr NativeFieldInfoPtr_m_LdrLutFormat;

		// Token: 0x04001427 RID: 5159
		private static readonly IntPtr NativeFieldInfoPtr_m_InternalLut;

		// Token: 0x04001428 RID: 5160
		private static readonly IntPtr NativeFieldInfoPtr_m_AllowColorGradingACESHDR;

		// Token: 0x04001429 RID: 5161
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderPassEvent_PostProcessData_0;

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_byref_RenderTargetHandle_0;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Void_ScriptableRenderContext_byref_RenderingData_0;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeMethodInfoPtr_OnFinishCameraStackRendering_Public_Virtual_Void_CommandBuffer_0;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr___ctor_g__Load_6_0_Private_Material_Shader_0;

		// Token: 0x020001B8 RID: 440
		public static class ShaderConstants : Object
		{
			// Token: 0x06001C9C RID: 7324 RVA: 0x0007C200 File Offset: 0x0007A400
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderConstants()
			{
				Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ColorGradingLutPass>.NativeClassPtr, "ShaderConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr);
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Lut_Params");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorBalance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ColorBalance");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ColorFilter");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerRed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ChannelMixerRed");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerGreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ChannelMixerGreen");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerBlue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ChannelMixerBlue");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__HueSatCon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_HueSatCon");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Lift");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gamma = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Gamma");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Gain");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Shadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Shadows");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Midtones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Midtones");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Highlights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_Highlights");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ShaHiLimits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_ShaHiLimits");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_SplitShadows");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitHighlights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_SplitHighlights");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveMaster = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveMaster");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveRed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveRed");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveGreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveGreen");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveBlue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveBlue");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveHueVsHue");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveHueVsSat");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveLumVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveLumVsSat");
				ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveSatVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorGradingLutPass.ShaderConstants>.NativeClassPtr, "_CurveSatVsSat");
			}

			// Token: 0x06001C9D RID: 7325 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000A4F RID: 2639
			// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0007C40C File Offset: 0x0007A60C
			// (set) Token: 0x06001C9F RID: 7327 RVA: 0x0007C42A File Offset: 0x0007A62A
			public unsafe static int _Lut_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lut_Params, (void*)(&value));
				}
			}

			// Token: 0x17000A50 RID: 2640
			// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x0007C43C File Offset: 0x0007A63C
			// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x0007C45A File Offset: 0x0007A65A
			public unsafe static int _ColorBalance
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorBalance, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorBalance, (void*)(&value));
				}
			}

			// Token: 0x17000A51 RID: 2641
			// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x0007C46C File Offset: 0x0007A66C
			// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x0007C48A File Offset: 0x0007A68A
			public unsafe static int _ColorFilter
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorFilter, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ColorFilter, (void*)(&value));
				}
			}

			// Token: 0x17000A52 RID: 2642
			// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x0007C49C File Offset: 0x0007A69C
			// (set) Token: 0x06001CA5 RID: 7333 RVA: 0x0007C4BA File Offset: 0x0007A6BA
			public unsafe static int _ChannelMixerRed
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerRed, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerRed, (void*)(&value));
				}
			}

			// Token: 0x17000A53 RID: 2643
			// (get) Token: 0x06001CA6 RID: 7334 RVA: 0x0007C4CC File Offset: 0x0007A6CC
			// (set) Token: 0x06001CA7 RID: 7335 RVA: 0x0007C4EA File Offset: 0x0007A6EA
			public unsafe static int _ChannelMixerGreen
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerGreen, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerGreen, (void*)(&value));
				}
			}

			// Token: 0x17000A54 RID: 2644
			// (get) Token: 0x06001CA8 RID: 7336 RVA: 0x0007C4FC File Offset: 0x0007A6FC
			// (set) Token: 0x06001CA9 RID: 7337 RVA: 0x0007C51A File Offset: 0x0007A71A
			public unsafe static int _ChannelMixerBlue
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerBlue, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ChannelMixerBlue, (void*)(&value));
				}
			}

			// Token: 0x17000A55 RID: 2645
			// (get) Token: 0x06001CAA RID: 7338 RVA: 0x0007C52C File Offset: 0x0007A72C
			// (set) Token: 0x06001CAB RID: 7339 RVA: 0x0007C54A File Offset: 0x0007A74A
			public unsafe static int _HueSatCon
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__HueSatCon, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__HueSatCon, (void*)(&value));
				}
			}

			// Token: 0x17000A56 RID: 2646
			// (get) Token: 0x06001CAC RID: 7340 RVA: 0x0007C55C File Offset: 0x0007A75C
			// (set) Token: 0x06001CAD RID: 7341 RVA: 0x0007C57A File Offset: 0x0007A77A
			public unsafe static int _Lift
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lift, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Lift, (void*)(&value));
				}
			}

			// Token: 0x17000A57 RID: 2647
			// (get) Token: 0x06001CAE RID: 7342 RVA: 0x0007C58C File Offset: 0x0007A78C
			// (set) Token: 0x06001CAF RID: 7343 RVA: 0x0007C5AA File Offset: 0x0007A7AA
			public unsafe static int _Gamma
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gamma, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gamma, (void*)(&value));
				}
			}

			// Token: 0x17000A58 RID: 2648
			// (get) Token: 0x06001CB0 RID: 7344 RVA: 0x0007C5BC File Offset: 0x0007A7BC
			// (set) Token: 0x06001CB1 RID: 7345 RVA: 0x0007C5DA File Offset: 0x0007A7DA
			public unsafe static int _Gain
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gain, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Gain, (void*)(&value));
				}
			}

			// Token: 0x17000A59 RID: 2649
			// (get) Token: 0x06001CB2 RID: 7346 RVA: 0x0007C5EC File Offset: 0x0007A7EC
			// (set) Token: 0x06001CB3 RID: 7347 RVA: 0x0007C60A File Offset: 0x0007A80A
			public unsafe static int _Shadows
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Shadows, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Shadows, (void*)(&value));
				}
			}

			// Token: 0x17000A5A RID: 2650
			// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x0007C61C File Offset: 0x0007A81C
			// (set) Token: 0x06001CB5 RID: 7349 RVA: 0x0007C63A File Offset: 0x0007A83A
			public unsafe static int _Midtones
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Midtones, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Midtones, (void*)(&value));
				}
			}

			// Token: 0x17000A5B RID: 2651
			// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x0007C64C File Offset: 0x0007A84C
			// (set) Token: 0x06001CB7 RID: 7351 RVA: 0x0007C66A File Offset: 0x0007A86A
			public unsafe static int _Highlights
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Highlights, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__Highlights, (void*)(&value));
				}
			}

			// Token: 0x17000A5C RID: 2652
			// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x0007C67C File Offset: 0x0007A87C
			// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x0007C69A File Offset: 0x0007A89A
			public unsafe static int _ShaHiLimits
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ShaHiLimits, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__ShaHiLimits, (void*)(&value));
				}
			}

			// Token: 0x17000A5D RID: 2653
			// (get) Token: 0x06001CBA RID: 7354 RVA: 0x0007C6AC File Offset: 0x0007A8AC
			// (set) Token: 0x06001CBB RID: 7355 RVA: 0x0007C6CA File Offset: 0x0007A8CA
			public unsafe static int _SplitShadows
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitShadows, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitShadows, (void*)(&value));
				}
			}

			// Token: 0x17000A5E RID: 2654
			// (get) Token: 0x06001CBC RID: 7356 RVA: 0x0007C6DC File Offset: 0x0007A8DC
			// (set) Token: 0x06001CBD RID: 7357 RVA: 0x0007C6FA File Offset: 0x0007A8FA
			public unsafe static int _SplitHighlights
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitHighlights, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__SplitHighlights, (void*)(&value));
				}
			}

			// Token: 0x17000A5F RID: 2655
			// (get) Token: 0x06001CBE RID: 7358 RVA: 0x0007C70C File Offset: 0x0007A90C
			// (set) Token: 0x06001CBF RID: 7359 RVA: 0x0007C72A File Offset: 0x0007A92A
			public unsafe static int _CurveMaster
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveMaster, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveMaster, (void*)(&value));
				}
			}

			// Token: 0x17000A60 RID: 2656
			// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x0007C73C File Offset: 0x0007A93C
			// (set) Token: 0x06001CC1 RID: 7361 RVA: 0x0007C75A File Offset: 0x0007A95A
			public unsafe static int _CurveRed
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveRed, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveRed, (void*)(&value));
				}
			}

			// Token: 0x17000A61 RID: 2657
			// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x0007C76C File Offset: 0x0007A96C
			// (set) Token: 0x06001CC3 RID: 7363 RVA: 0x0007C78A File Offset: 0x0007A98A
			public unsafe static int _CurveGreen
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveGreen, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveGreen, (void*)(&value));
				}
			}

			// Token: 0x17000A62 RID: 2658
			// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x0007C79C File Offset: 0x0007A99C
			// (set) Token: 0x06001CC5 RID: 7365 RVA: 0x0007C7BA File Offset: 0x0007A9BA
			public unsafe static int _CurveBlue
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveBlue, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveBlue, (void*)(&value));
				}
			}

			// Token: 0x17000A63 RID: 2659
			// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x0007C7CC File Offset: 0x0007A9CC
			// (set) Token: 0x06001CC7 RID: 7367 RVA: 0x0007C7EA File Offset: 0x0007A9EA
			public unsafe static int _CurveHueVsHue
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsHue, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsHue, (void*)(&value));
				}
			}

			// Token: 0x17000A64 RID: 2660
			// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x0007C7FC File Offset: 0x0007A9FC
			// (set) Token: 0x06001CC9 RID: 7369 RVA: 0x0007C81A File Offset: 0x0007AA1A
			public unsafe static int _CurveHueVsSat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsSat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveHueVsSat, (void*)(&value));
				}
			}

			// Token: 0x17000A65 RID: 2661
			// (get) Token: 0x06001CCA RID: 7370 RVA: 0x0007C82C File Offset: 0x0007AA2C
			// (set) Token: 0x06001CCB RID: 7371 RVA: 0x0007C84A File Offset: 0x0007AA4A
			public unsafe static int _CurveLumVsSat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveLumVsSat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveLumVsSat, (void*)(&value));
				}
			}

			// Token: 0x17000A66 RID: 2662
			// (get) Token: 0x06001CCC RID: 7372 RVA: 0x0007C85C File Offset: 0x0007AA5C
			// (set) Token: 0x06001CCD RID: 7373 RVA: 0x0007C87A File Offset: 0x0007AA7A
			public unsafe static int _CurveSatVsSat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveSatVsSat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ColorGradingLutPass.ShaderConstants.NativeFieldInfoPtr__CurveSatVsSat, (void*)(&value));
				}
			}

			// Token: 0x0400142F RID: 5167
			private static readonly IntPtr NativeFieldInfoPtr__Lut_Params;

			// Token: 0x04001430 RID: 5168
			private static readonly IntPtr NativeFieldInfoPtr__ColorBalance;

			// Token: 0x04001431 RID: 5169
			private static readonly IntPtr NativeFieldInfoPtr__ColorFilter;

			// Token: 0x04001432 RID: 5170
			private static readonly IntPtr NativeFieldInfoPtr__ChannelMixerRed;

			// Token: 0x04001433 RID: 5171
			private static readonly IntPtr NativeFieldInfoPtr__ChannelMixerGreen;

			// Token: 0x04001434 RID: 5172
			private static readonly IntPtr NativeFieldInfoPtr__ChannelMixerBlue;

			// Token: 0x04001435 RID: 5173
			private static readonly IntPtr NativeFieldInfoPtr__HueSatCon;

			// Token: 0x04001436 RID: 5174
			private static readonly IntPtr NativeFieldInfoPtr__Lift;

			// Token: 0x04001437 RID: 5175
			private static readonly IntPtr NativeFieldInfoPtr__Gamma;

			// Token: 0x04001438 RID: 5176
			private static readonly IntPtr NativeFieldInfoPtr__Gain;

			// Token: 0x04001439 RID: 5177
			private static readonly IntPtr NativeFieldInfoPtr__Shadows;

			// Token: 0x0400143A RID: 5178
			private static readonly IntPtr NativeFieldInfoPtr__Midtones;

			// Token: 0x0400143B RID: 5179
			private static readonly IntPtr NativeFieldInfoPtr__Highlights;

			// Token: 0x0400143C RID: 5180
			private static readonly IntPtr NativeFieldInfoPtr__ShaHiLimits;

			// Token: 0x0400143D RID: 5181
			private static readonly IntPtr NativeFieldInfoPtr__SplitShadows;

			// Token: 0x0400143E RID: 5182
			private static readonly IntPtr NativeFieldInfoPtr__SplitHighlights;

			// Token: 0x0400143F RID: 5183
			private static readonly IntPtr NativeFieldInfoPtr__CurveMaster;

			// Token: 0x04001440 RID: 5184
			private static readonly IntPtr NativeFieldInfoPtr__CurveRed;

			// Token: 0x04001441 RID: 5185
			private static readonly IntPtr NativeFieldInfoPtr__CurveGreen;

			// Token: 0x04001442 RID: 5186
			private static readonly IntPtr NativeFieldInfoPtr__CurveBlue;

			// Token: 0x04001443 RID: 5187
			private static readonly IntPtr NativeFieldInfoPtr__CurveHueVsHue;

			// Token: 0x04001444 RID: 5188
			private static readonly IntPtr NativeFieldInfoPtr__CurveHueVsSat;

			// Token: 0x04001445 RID: 5189
			private static readonly IntPtr NativeFieldInfoPtr__CurveLumVsSat;

			// Token: 0x04001446 RID: 5190
			private static readonly IntPtr NativeFieldInfoPtr__CurveSatVsSat;
		}
	}
}
