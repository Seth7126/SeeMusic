using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000142 RID: 322
	public static class ColorUtils : Object
	{
		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0004CF18 File Offset: 0x0004B118
		public unsafe static float lensImperfectionExposureScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935902, XrefRangeEnd = 935906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_get_lensImperfectionExposureScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0004CF5C File Offset: 0x0004B15C
		[CallerCount(0)]
		public unsafe static float StandardIlluminantY(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_StandardIlluminantY_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0004CFB0 File Offset: 0x0004B1B0
		[CallerCount(0)]
		public unsafe static Vector3 CIExyToLMS(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_CIExyToLMS_Public_Static_Vector3_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x0004D018 File Offset: 0x0004B218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935910, RefRangeEnd = 935911, XrefRangeStart = 935906, XrefRangeEnd = 935910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref temperature;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ColorBalanceToLMSCoeffs_Public_Static_Vector3_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0004D080 File Offset: 0x0004B280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935925, RefRangeEnd = 935926, XrefRangeStart = 935911, XrefRangeEnd = 935925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<Vector4, Vector4, Vector4> PrepareShadowsMidtonesHighlights([In] ref Vector4 inShadows, [In] ref Vector4 inMidtones, [In] ref Vector4 inHighlights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inShadows;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inMidtones;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inHighlights;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_PrepareShadowsMidtonesHighlights_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<Vector4, Vector4, Vector4>(intPtr);
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0004D0F8 File Offset: 0x0004B2F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935941, RefRangeEnd = 935942, XrefRangeStart = 935926, XrefRangeEnd = 935941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<Vector4, Vector4, Vector4> PrepareLiftGammaGain([In] ref Vector4 inLift, [In] ref Vector4 inGamma, [In] ref Vector4 inGain)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inLift;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inGamma;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inGain;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_PrepareLiftGammaGain_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<Vector4, Vector4, Vector4>(intPtr);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0004D170 File Offset: 0x0004B370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935945, RefRangeEnd = 935946, XrefRangeStart = 935942, XrefRangeEnd = 935945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<Vector4, Vector4> PrepareSplitToning([In] ref Vector4 inShadows, [In] ref Vector4 inHighlights, float balance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &inShadows;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &inHighlights;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref balance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_PrepareSplitToning_Public_Static_ValueTuple_2_Vector4_Vector4_byref_Vector4_byref_Vector4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<Vector4, Vector4>(intPtr);
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0004D1E8 File Offset: 0x0004B3E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 935946, RefRangeEnd = 935947, XrefRangeStart = 935946, XrefRangeEnd = 935946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Luminance([In] ref Color color)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &color;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_Luminance_Public_Static_Single_byref_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0004D23C File Offset: 0x0004B43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935947, XrefRangeEnd = 935951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeEV100(float aperture, float shutterSpeed, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aperture;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shutterSpeed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ComputeEV100_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0004D2B8 File Offset: 0x0004B4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935951, XrefRangeEnd = 935959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ConvertEV100ToExposure(float EV100)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref EV100;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ConvertEV100ToExposure_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0004D30C File Offset: 0x0004B50C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935959, XrefRangeEnd = 935970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ConvertExposureToEV100(float exposure)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exposure;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ConvertExposureToEV100_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0004D360 File Offset: 0x0004B560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935970, XrefRangeEnd = 935978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeEV100FromAvgLuminance(float avgLuminance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref avgLuminance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ComputeEV100FromAvgLuminance_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0004D3B4 File Offset: 0x0004B5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935978, XrefRangeEnd = 935979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeISO(float aperture, float shutterSpeed, float targetEV100)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aperture;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shutterSpeed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetEV100;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ComputeISO_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0004D430 File Offset: 0x0004B630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 935979, XrefRangeEnd = 935982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToHex(Color c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ToHex_Public_Static_UInt32_Color_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0004D484 File Offset: 0x0004B684
		[CallerCount(0)]
		public unsafe static Color ToRGBA(uint hex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorUtils.NativeMethodInfoPtr_ToRGBA_Public_Static_Color_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0004D4D8 File Offset: 0x0004B6D8
		// Note: this type is marked as 'beforefieldinit'.
		static ColorUtils()
		{
			Il2CppClassPointerStore<ColorUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ColorUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr);
			ColorUtils.NativeFieldInfoPtr_s_LightMeterCalibrationConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, "s_LightMeterCalibrationConstant");
			ColorUtils.NativeFieldInfoPtr_s_LensAttenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, "s_LensAttenuation");
			ColorUtils.NativeMethodInfoPtr_get_lensImperfectionExposureScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664977);
			ColorUtils.NativeMethodInfoPtr_StandardIlluminantY_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664978);
			ColorUtils.NativeMethodInfoPtr_CIExyToLMS_Public_Static_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664979);
			ColorUtils.NativeMethodInfoPtr_ColorBalanceToLMSCoeffs_Public_Static_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664980);
			ColorUtils.NativeMethodInfoPtr_PrepareShadowsMidtonesHighlights_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664981);
			ColorUtils.NativeMethodInfoPtr_PrepareLiftGammaGain_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664982);
			ColorUtils.NativeMethodInfoPtr_PrepareSplitToning_Public_Static_ValueTuple_2_Vector4_Vector4_byref_Vector4_byref_Vector4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664983);
			ColorUtils.NativeMethodInfoPtr_Luminance_Public_Static_Single_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664984);
			ColorUtils.NativeMethodInfoPtr_ComputeEV100_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664985);
			ColorUtils.NativeMethodInfoPtr_ConvertEV100ToExposure_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664986);
			ColorUtils.NativeMethodInfoPtr_ConvertExposureToEV100_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664987);
			ColorUtils.NativeMethodInfoPtr_ComputeEV100FromAvgLuminance_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664988);
			ColorUtils.NativeMethodInfoPtr_ComputeISO_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664989);
			ColorUtils.NativeMethodInfoPtr_ToHex_Public_Static_UInt32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664990);
			ColorUtils.NativeMethodInfoPtr_ToRGBA_Public_Static_Color_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorUtils>.NativeClassPtr, 100664991);
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ColorUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0004D65C File Offset: 0x0004B85C
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x0004D67A File Offset: 0x0004B87A
		public unsafe static float s_LightMeterCalibrationConstant
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ColorUtils.NativeFieldInfoPtr_s_LightMeterCalibrationConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorUtils.NativeFieldInfoPtr_s_LightMeterCalibrationConstant, (void*)(&value));
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0004D68C File Offset: 0x0004B88C
		// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x0004D6AA File Offset: 0x0004B8AA
		public unsafe static float s_LensAttenuation
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(ColorUtils.NativeFieldInfoPtr_s_LensAttenuation, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ColorUtils.NativeFieldInfoPtr_s_LensAttenuation, (void*)(&value));
			}
		}

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeFieldInfoPtr_s_LightMeterCalibrationConstant;

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeFieldInfoPtr_s_LensAttenuation;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeMethodInfoPtr_get_lensImperfectionExposureScale_Public_Static_get_Single_0;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeMethodInfoPtr_StandardIlluminantY_Public_Static_Single_Single_0;

		// Token: 0x04000BB6 RID: 2998
		private static readonly IntPtr NativeMethodInfoPtr_CIExyToLMS_Public_Static_Vector3_Single_Single_0;

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeMethodInfoPtr_ColorBalanceToLMSCoeffs_Public_Static_Vector3_Single_Single_0;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeMethodInfoPtr_PrepareShadowsMidtonesHighlights_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0;

		// Token: 0x04000BB9 RID: 3001
		private static readonly IntPtr NativeMethodInfoPtr_PrepareLiftGammaGain_Public_Static_ValueTuple_3_Vector4_Vector4_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0;

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeMethodInfoPtr_PrepareSplitToning_Public_Static_ValueTuple_2_Vector4_Vector4_byref_Vector4_byref_Vector4_Single_0;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeMethodInfoPtr_Luminance_Public_Static_Single_byref_Color_0;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeMethodInfoPtr_ComputeEV100_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeMethodInfoPtr_ConvertEV100ToExposure_Public_Static_Single_Single_0;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_ConvertExposureToEV100_Public_Static_Single_Single_0;

		// Token: 0x04000BBF RID: 3007
		private static readonly IntPtr NativeMethodInfoPtr_ComputeEV100FromAvgLuminance_Public_Static_Single_Single_0;

		// Token: 0x04000BC0 RID: 3008
		private static readonly IntPtr NativeMethodInfoPtr_ComputeISO_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x04000BC1 RID: 3009
		private static readonly IntPtr NativeMethodInfoPtr_ToHex_Public_Static_UInt32_Color_0;

		// Token: 0x04000BC2 RID: 3010
		private static readonly IntPtr NativeMethodInfoPtr_ToRGBA_Public_Static_Color_UInt32_0;
	}
}
