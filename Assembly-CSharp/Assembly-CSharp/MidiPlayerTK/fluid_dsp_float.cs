using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020002A8 RID: 680
	public class fluid_dsp_float : Object
	{
		// Token: 0x06007A18 RID: 31256 RVA: 0x00288994 File Offset: 0x00286B94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280509, RefRangeEnd = 280510, XrefRangeStart = 280466, XrefRangeEnd = 280509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void fluid_dsp_float_config()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_config_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007A19 RID: 31257 RVA: 0x002889C8 File Offset: 0x00286BC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280515, RefRangeEnd = 280516, XrefRangeStart = 280510, XrefRangeEnd = 280515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int fluid_dsp_float_interpolate_none(fluid_voice voice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_none_Public_Static_Int32_fluid_voice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007A1A RID: 31258 RVA: 0x00288A20 File Offset: 0x00286C20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280525, RefRangeEnd = 280526, XrefRangeStart = 280516, XrefRangeEnd = 280525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int fluid_dsp_float_interpolate_linear(fluid_voice voice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_linear_Public_Static_Int32_fluid_voice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007A1B RID: 31259 RVA: 0x00288A78 File Offset: 0x00286C78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280541, RefRangeEnd = 280542, XrefRangeStart = 280526, XrefRangeEnd = 280541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int fluid_dsp_float_interpolate_4th_order(fluid_voice voice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_4th_order_Public_Static_Int32_fluid_voice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007A1C RID: 31260 RVA: 0x00288AD0 File Offset: 0x00286CD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 280561, RefRangeEnd = 280562, XrefRangeStart = 280542, XrefRangeEnd = 280561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int fluid_dsp_float_interpolate_7th_order(fluid_voice voice)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voice);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_7th_order_Public_Static_Int32_fluid_voice_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06007A1D RID: 31261 RVA: 0x00288B28 File Offset: 0x00286D28
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_dsp_float()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_dsp_float.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007A1E RID: 31262 RVA: 0x00288B74 File Offset: 0x00286D74
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_dsp_float()
		{
			Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_dsp_float");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr);
			fluid_dsp_float.NativeFieldInfoPtr_SINC_INTERP_ORDER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "SINC_INTERP_ORDER");
			fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "FLUID_INTERP_BITS");
			fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "FLUID_INTERP_BITS_MASK");
			fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_SHIFT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "FLUID_INTERP_BITS_SHIFT");
			fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "FLUID_INTERP_MAX");
			fluid_dsp_float.NativeFieldInfoPtr_FLUID_FRACT_MAX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "FLUID_FRACT_MAX");
			fluid_dsp_float.NativeFieldInfoPtr_interp_coeff_linear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "interp_coeff_linear");
			fluid_dsp_float.NativeFieldInfoPtr_interp_coeff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "interp_coeff");
			fluid_dsp_float.NativeFieldInfoPtr_sinc_table7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, "sinc_table7");
			fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_config_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682552);
			fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_none_Public_Static_Int32_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682553);
			fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_linear_Public_Static_Int32_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682554);
			fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_4th_order_Public_Static_Int32_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682555);
			fluid_dsp_float.NativeMethodInfoPtr_fluid_dsp_float_interpolate_7th_order_Public_Static_Int32_fluid_voice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682556);
			fluid_dsp_float.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_dsp_float>.NativeClassPtr, 100682557);
		}

		// Token: 0x06007A1F RID: 31263 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_dsp_float(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06007A20 RID: 31264 RVA: 0x00288CD0 File Offset: 0x00286ED0
		// (set) Token: 0x06007A21 RID: 31265 RVA: 0x00288CEE File Offset: 0x00286EEE
		public unsafe static int SINC_INTERP_ORDER
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_SINC_INTERP_ORDER, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_SINC_INTERP_ORDER, (void*)(&value));
			}
		}

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06007A22 RID: 31266 RVA: 0x00288D00 File Offset: 0x00286F00
		// (set) Token: 0x06007A23 RID: 31267 RVA: 0x00288D1E File Offset: 0x00286F1E
		public unsafe static int FLUID_INTERP_BITS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS, (void*)(&value));
			}
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06007A24 RID: 31268 RVA: 0x00288D30 File Offset: 0x00286F30
		// (set) Token: 0x06007A25 RID: 31269 RVA: 0x00288D4E File Offset: 0x00286F4E
		public unsafe static uint FLUID_INTERP_BITS_MASK
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_MASK, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_MASK, (void*)(&value));
			}
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x06007A26 RID: 31270 RVA: 0x00288D60 File Offset: 0x00286F60
		// (set) Token: 0x06007A27 RID: 31271 RVA: 0x00288D7E File Offset: 0x00286F7E
		public unsafe static int FLUID_INTERP_BITS_SHIFT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_SHIFT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_BITS_SHIFT, (void*)(&value));
			}
		}

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x06007A28 RID: 31272 RVA: 0x00288D90 File Offset: 0x00286F90
		// (set) Token: 0x06007A29 RID: 31273 RVA: 0x00288DAE File Offset: 0x00286FAE
		public unsafe static int FLUID_INTERP_MAX
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_MAX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_INTERP_MAX, (void*)(&value));
			}
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x06007A2A RID: 31274 RVA: 0x00288DC0 File Offset: 0x00286FC0
		// (set) Token: 0x06007A2B RID: 31275 RVA: 0x00288DDE File Offset: 0x00286FDE
		public unsafe static float FLUID_FRACT_MAX
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_FRACT_MAX, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_FLUID_FRACT_MAX, (void*)(&value));
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x06007A2C RID: 31276 RVA: 0x00288DF0 File Offset: 0x00286FF0
		// (set) Token: 0x06007A2D RID: 31277 RVA: 0x00288E1B File Offset: 0x0028701B
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<float>> interp_coeff_linear
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_interp_coeff_linear, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_interp_coeff_linear, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06007A2E RID: 31278 RVA: 0x00288E30 File Offset: 0x00287030
		// (set) Token: 0x06007A2F RID: 31279 RVA: 0x00288E5B File Offset: 0x0028705B
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<float>> interp_coeff
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_interp_coeff, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_interp_coeff, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06007A30 RID: 31280 RVA: 0x00288E70 File Offset: 0x00287070
		// (set) Token: 0x06007A31 RID: 31281 RVA: 0x00288E9B File Offset: 0x0028709B
		public unsafe static Il2CppReferenceArray<Il2CppStructArray<float>> sinc_table7
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_dsp_float.NativeFieldInfoPtr_sinc_table7, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppStructArray<float>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_dsp_float.NativeFieldInfoPtr_sinc_table7, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040062AD RID: 25261
		private static readonly IntPtr NativeFieldInfoPtr_SINC_INTERP_ORDER;

		// Token: 0x040062AE RID: 25262
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_INTERP_BITS;

		// Token: 0x040062AF RID: 25263
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_INTERP_BITS_MASK;

		// Token: 0x040062B0 RID: 25264
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_INTERP_BITS_SHIFT;

		// Token: 0x040062B1 RID: 25265
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_INTERP_MAX;

		// Token: 0x040062B2 RID: 25266
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_FRACT_MAX;

		// Token: 0x040062B3 RID: 25267
		private static readonly IntPtr NativeFieldInfoPtr_interp_coeff_linear;

		// Token: 0x040062B4 RID: 25268
		private static readonly IntPtr NativeFieldInfoPtr_interp_coeff;

		// Token: 0x040062B5 RID: 25269
		private static readonly IntPtr NativeFieldInfoPtr_sinc_table7;

		// Token: 0x040062B6 RID: 25270
		private static readonly IntPtr NativeMethodInfoPtr_fluid_dsp_float_config_Public_Static_Void_0;

		// Token: 0x040062B7 RID: 25271
		private static readonly IntPtr NativeMethodInfoPtr_fluid_dsp_float_interpolate_none_Public_Static_Int32_fluid_voice_0;

		// Token: 0x040062B8 RID: 25272
		private static readonly IntPtr NativeMethodInfoPtr_fluid_dsp_float_interpolate_linear_Public_Static_Int32_fluid_voice_0;

		// Token: 0x040062B9 RID: 25273
		private static readonly IntPtr NativeMethodInfoPtr_fluid_dsp_float_interpolate_4th_order_Public_Static_Int32_fluid_voice_0;

		// Token: 0x040062BA RID: 25274
		private static readonly IntPtr NativeMethodInfoPtr_fluid_dsp_float_interpolate_7th_order_Public_Static_Int32_fluid_voice_0;

		// Token: 0x040062BB RID: 25275
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
