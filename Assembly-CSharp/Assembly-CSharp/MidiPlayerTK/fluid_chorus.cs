using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020000F3 RID: 243
	public class fluid_chorus : Object
	{
		// Token: 0x06002C77 RID: 11383 RVA: 0x000EEBE4 File Offset: 0x000ECDE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 113166, RefRangeEnd = 113167, XrefRangeStart = 113150, XrefRangeEnd = 113166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_chorus(float psample_rate, int bufsize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref psample_rate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufsize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000EEC54 File Offset: 0x000ECE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113167, XrefRangeEnd = 113171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void set_sinus_frequency(sinus_modulator mod, float freq, float sample_rate, float phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref freq;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sample_rate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref phase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_set_sinus_frequency_Private_Void_sinus_modulator_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000EECE8 File Offset: 0x000ECEE8
		[CallerCount(0)]
		public unsafe float get_mod_sinus(sinus_modulator mod)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_get_mod_sinus_Private_Single_sinus_modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C7A RID: 11386 RVA: 0x000EED50 File Offset: 0x000ECF50
		[CallerCount(0)]
		public unsafe void set_triangle_frequency(triang_modulator mod, float freq, float sample_rate, float frac_phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref freq;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sample_rate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frac_phase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_set_triangle_frequency_Private_Void_triang_modulator_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C7B RID: 11387 RVA: 0x000EEDE4 File Offset: 0x000ECFE4
		[CallerCount(0)]
		public unsafe float get_mod_triang(triang_modulator mod)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_get_mod_triang_Private_Single_triang_modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C7C RID: 11388 RVA: 0x000EEE4C File Offset: 0x000ED04C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 113175, RefRangeEnd = 113176, XrefRangeStart = 113171, XrefRangeEnd = 113175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float get_mod_delay(modulator mod)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mod);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_get_mod_delay_Private_Single_modulator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C7D RID: 11389 RVA: 0x000EEEB4 File Offset: 0x000ED0B4
		[CallerCount(0)]
		public unsafe void set_center_position()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_set_center_position_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000EEEF8 File Offset: 0x000ED0F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113176, XrefRangeEnd = 113181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool new_mod_delay_line(int delay_length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay_length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_new_mod_delay_line_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000EEF5C File Offset: 0x000ED15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 113181, XrefRangeEnd = 113182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_chorus_reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_fluid_chorus_reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000EEFA0 File Offset: 0x000ED1A0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 113259, RefRangeEnd = 113269, XrefRangeStart = 113182, XrefRangeEnd = 113259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_chorus_set(int set, int nr, float plevel, float speed, float pdepth_ms, fluid_chorus.fluid_chorus_mod ptype, float pwidth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref set;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref plevel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref speed;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pdepth_ms;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ptype;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pwidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_fluid_chorus_set_Public_Void_Int32_Int32_Single_Single_Single_fluid_chorus_mod_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000EF068 File Offset: 0x000ED268
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 113271, RefRangeEnd = 113272, XrefRangeStart = 113269, XrefRangeEnd = 113271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_chorus_processmix(Il2CppStructArray<float> inp, Il2CppStructArray<float> left_out, Il2CppStructArray<float> right_out)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left_out);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right_out);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_chorus.NativeMethodInfoPtr_fluid_chorus_processmix_Public_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000EF0F4 File Offset: 0x000ED2F4
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_chorus()
		{
			Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_chorus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr);
			fluid_chorus.NativeFieldInfoPtr_MAX_CHORUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "MAX_CHORUS");
			fluid_chorus.NativeFieldInfoPtr_MAX_LEVEL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "MAX_LEVEL");
			fluid_chorus.NativeFieldInfoPtr_MIN_SPEED_HZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "MIN_SPEED_HZ");
			fluid_chorus.NativeFieldInfoPtr_MAX_SPEED_HZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "MAX_SPEED_HZ");
			fluid_chorus.NativeFieldInfoPtr_SCALE_WET_WIDTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "SCALE_WET_WIDTH");
			fluid_chorus.NativeFieldInfoPtr_SCALE_WET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "SCALE_WET");
			fluid_chorus.NativeFieldInfoPtr_MAX_SAMPLES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "MAX_SAMPLES");
			fluid_chorus.NativeFieldInfoPtr_LOW_MOD_DEPTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "LOW_MOD_DEPTH");
			fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_DEPTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "HIGH_MOD_DEPTH");
			fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_DEPTH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "RANGE_MOD_DEPTH");
			fluid_chorus.NativeFieldInfoPtr_LOW_MOD_RATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "LOW_MOD_RATE");
			fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_RATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "HIGH_MOD_RATE");
			fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_RATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "RANGE_MOD_RATE");
			fluid_chorus.NativeFieldInfoPtr_INTERP_SAMPLES_NBR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "INTERP_SAMPLES_NBR");
			fluid_chorus.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "type");
			fluid_chorus.NativeFieldInfoPtr_depth_ms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "depth_ms");
			fluid_chorus.NativeFieldInfoPtr_level = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "level");
			fluid_chorus.NativeFieldInfoPtr_speed_Hz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "speed_Hz");
			fluid_chorus.NativeFieldInfoPtr_number_blocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "number_blocks");
			fluid_chorus.NativeFieldInfoPtr_sample_rate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "sample_rate");
			fluid_chorus.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "width");
			fluid_chorus.NativeFieldInfoPtr_wet1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "wet1");
			fluid_chorus.NativeFieldInfoPtr_wet2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "wet2");
			fluid_chorus.NativeFieldInfoPtr_line = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "line");
			fluid_chorus.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "size");
			fluid_chorus.NativeFieldInfoPtr_line_in = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "line_in");
			fluid_chorus.NativeFieldInfoPtr_center_pos_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "center_pos_mod");
			fluid_chorus.NativeFieldInfoPtr_mod_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "mod_depth");
			fluid_chorus.NativeFieldInfoPtr_index_rate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "index_rate");
			fluid_chorus.NativeFieldInfoPtr_mod_rate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "mod_rate");
			fluid_chorus.NativeFieldInfoPtr_FLUID_BUFSIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "FLUID_BUFSIZE");
			fluid_chorus.NativeFieldInfoPtr_mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, "mod");
			fluid_chorus.NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670239);
			fluid_chorus.NativeMethodInfoPtr_set_sinus_frequency_Private_Void_sinus_modulator_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670240);
			fluid_chorus.NativeMethodInfoPtr_get_mod_sinus_Private_Single_sinus_modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670241);
			fluid_chorus.NativeMethodInfoPtr_set_triangle_frequency_Private_Void_triang_modulator_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670242);
			fluid_chorus.NativeMethodInfoPtr_get_mod_triang_Private_Single_triang_modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670243);
			fluid_chorus.NativeMethodInfoPtr_get_mod_delay_Private_Single_modulator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670244);
			fluid_chorus.NativeMethodInfoPtr_set_center_position_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670245);
			fluid_chorus.NativeMethodInfoPtr_new_mod_delay_line_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670246);
			fluid_chorus.NativeMethodInfoPtr_fluid_chorus_reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670247);
			fluid_chorus.NativeMethodInfoPtr_fluid_chorus_set_Public_Void_Int32_Int32_Single_Single_Single_fluid_chorus_mod_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670248);
			fluid_chorus.NativeMethodInfoPtr_fluid_chorus_processmix_Public_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_chorus>.NativeClassPtr, 100670249);
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_chorus(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002C84 RID: 11396 RVA: 0x000EF480 File Offset: 0x000ED680
		// (set) Token: 0x06002C85 RID: 11397 RVA: 0x000EF49E File Offset: 0x000ED69E
		public unsafe static int MAX_CHORUS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_MAX_CHORUS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_MAX_CHORUS, (void*)(&value));
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x000EF4B0 File Offset: 0x000ED6B0
		// (set) Token: 0x06002C87 RID: 11399 RVA: 0x000EF4CE File Offset: 0x000ED6CE
		public unsafe static int MAX_LEVEL
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_MAX_LEVEL, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_MAX_LEVEL, (void*)(&value));
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x000EF4E0 File Offset: 0x000ED6E0
		// (set) Token: 0x06002C89 RID: 11401 RVA: 0x000EF4FE File Offset: 0x000ED6FE
		public unsafe static float MIN_SPEED_HZ
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_MIN_SPEED_HZ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_MIN_SPEED_HZ, (void*)(&value));
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x000EF510 File Offset: 0x000ED710
		// (set) Token: 0x06002C8B RID: 11403 RVA: 0x000EF52E File Offset: 0x000ED72E
		public unsafe static int MAX_SPEED_HZ
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_MAX_SPEED_HZ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_MAX_SPEED_HZ, (void*)(&value));
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002C8C RID: 11404 RVA: 0x000EF540 File Offset: 0x000ED740
		// (set) Token: 0x06002C8D RID: 11405 RVA: 0x000EF55E File Offset: 0x000ED75E
		public unsafe static float SCALE_WET_WIDTH
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_SCALE_WET_WIDTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_SCALE_WET_WIDTH, (void*)(&value));
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x000EF570 File Offset: 0x000ED770
		// (set) Token: 0x06002C8F RID: 11407 RVA: 0x000EF58E File Offset: 0x000ED78E
		public unsafe static float SCALE_WET
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_SCALE_WET, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_SCALE_WET, (void*)(&value));
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x000EF5A0 File Offset: 0x000ED7A0
		// (set) Token: 0x06002C91 RID: 11409 RVA: 0x000EF5BE File Offset: 0x000ED7BE
		public unsafe static int MAX_SAMPLES
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_MAX_SAMPLES, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_MAX_SAMPLES, (void*)(&value));
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002C92 RID: 11410 RVA: 0x000EF5D0 File Offset: 0x000ED7D0
		// (set) Token: 0x06002C93 RID: 11411 RVA: 0x000EF5EE File Offset: 0x000ED7EE
		public unsafe static int LOW_MOD_DEPTH
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_LOW_MOD_DEPTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_LOW_MOD_DEPTH, (void*)(&value));
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002C94 RID: 11412 RVA: 0x000EF600 File Offset: 0x000ED800
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x000EF61E File Offset: 0x000ED81E
		public unsafe static float HIGH_MOD_DEPTH
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_DEPTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_DEPTH, (void*)(&value));
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000EF630 File Offset: 0x000ED830
		// (set) Token: 0x06002C97 RID: 11415 RVA: 0x000EF64E File Offset: 0x000ED84E
		public unsafe static float RANGE_MOD_DEPTH
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_DEPTH, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_DEPTH, (void*)(&value));
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002C98 RID: 11416 RVA: 0x000EF660 File Offset: 0x000ED860
		// (set) Token: 0x06002C99 RID: 11417 RVA: 0x000EF67E File Offset: 0x000ED87E
		public unsafe static int LOW_MOD_RATE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_LOW_MOD_RATE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_LOW_MOD_RATE, (void*)(&value));
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000EF690 File Offset: 0x000ED890
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000EF6AE File Offset: 0x000ED8AE
		public unsafe static int HIGH_MOD_RATE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_RATE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_HIGH_MOD_RATE, (void*)(&value));
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002C9C RID: 11420 RVA: 0x000EF6C0 File Offset: 0x000ED8C0
		// (set) Token: 0x06002C9D RID: 11421 RVA: 0x000EF6DE File Offset: 0x000ED8DE
		public unsafe static int RANGE_MOD_RATE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_RATE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_RANGE_MOD_RATE, (void*)(&value));
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002C9E RID: 11422 RVA: 0x000EF6F0 File Offset: 0x000ED8F0
		// (set) Token: 0x06002C9F RID: 11423 RVA: 0x000EF70E File Offset: 0x000ED90E
		public unsafe static int INTERP_SAMPLES_NBR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_chorus.NativeFieldInfoPtr_INTERP_SAMPLES_NBR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_chorus.NativeFieldInfoPtr_INTERP_SAMPLES_NBR, (void*)(&value));
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000EF720 File Offset: 0x000ED920
		// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x000EF748 File Offset: 0x000ED948
		public unsafe fluid_chorus.fluid_chorus_mod type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000EF76C File Offset: 0x000ED96C
		// (set) Token: 0x06002CA3 RID: 11427 RVA: 0x000EF794 File Offset: 0x000ED994
		public unsafe float depth_ms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_depth_ms);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_depth_ms)) = value;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002CA4 RID: 11428 RVA: 0x000EF7B8 File Offset: 0x000ED9B8
		// (set) Token: 0x06002CA5 RID: 11429 RVA: 0x000EF7E0 File Offset: 0x000ED9E0
		public unsafe float level
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_level);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_level)) = value;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002CA6 RID: 11430 RVA: 0x000EF804 File Offset: 0x000EDA04
		// (set) Token: 0x06002CA7 RID: 11431 RVA: 0x000EF82C File Offset: 0x000EDA2C
		public unsafe float speed_Hz
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_speed_Hz);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_speed_Hz)) = value;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x000EF850 File Offset: 0x000EDA50
		// (set) Token: 0x06002CA9 RID: 11433 RVA: 0x000EF878 File Offset: 0x000EDA78
		public unsafe int number_blocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_number_blocks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_number_blocks)) = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002CAA RID: 11434 RVA: 0x000EF89C File Offset: 0x000EDA9C
		// (set) Token: 0x06002CAB RID: 11435 RVA: 0x000EF8C4 File Offset: 0x000EDAC4
		public unsafe float sample_rate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_sample_rate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_sample_rate)) = value;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000EF8E8 File Offset: 0x000EDAE8
		// (set) Token: 0x06002CAD RID: 11437 RVA: 0x000EF910 File Offset: 0x000EDB10
		public unsafe float width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002CAE RID: 11438 RVA: 0x000EF934 File Offset: 0x000EDB34
		// (set) Token: 0x06002CAF RID: 11439 RVA: 0x000EF95C File Offset: 0x000EDB5C
		public unsafe float wet1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_wet1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_wet1)) = value;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000EF980 File Offset: 0x000EDB80
		// (set) Token: 0x06002CB1 RID: 11441 RVA: 0x000EF9A8 File Offset: 0x000EDBA8
		public unsafe float wet2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_wet2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_wet2)) = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x000EF9CC File Offset: 0x000EDBCC
		// (set) Token: 0x06002CB3 RID: 11443 RVA: 0x000EFA00 File Offset: 0x000EDC00
		public unsafe Il2CppStructArray<float> line
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_line);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_line), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000EFA28 File Offset: 0x000EDC28
		// (set) Token: 0x06002CB5 RID: 11445 RVA: 0x000EFA50 File Offset: 0x000EDC50
		public unsafe int size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002CB6 RID: 11446 RVA: 0x000EFA74 File Offset: 0x000EDC74
		// (set) Token: 0x06002CB7 RID: 11447 RVA: 0x000EFA9C File Offset: 0x000EDC9C
		public unsafe int line_in
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_line_in);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_line_in)) = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x000EFAC0 File Offset: 0x000EDCC0
		// (set) Token: 0x06002CB9 RID: 11449 RVA: 0x000EFAE8 File Offset: 0x000EDCE8
		public unsafe float center_pos_mod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_center_pos_mod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_center_pos_mod)) = value;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000EFB0C File Offset: 0x000EDD0C
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x000EFB34 File Offset: 0x000EDD34
		public unsafe int mod_depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod_depth)) = value;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x000EFB58 File Offset: 0x000EDD58
		// (set) Token: 0x06002CBD RID: 11453 RVA: 0x000EFB80 File Offset: 0x000EDD80
		public unsafe int index_rate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_index_rate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_index_rate)) = value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x000EFBA4 File Offset: 0x000EDDA4
		// (set) Token: 0x06002CBF RID: 11455 RVA: 0x000EFBCC File Offset: 0x000EDDCC
		public unsafe int mod_rate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod_rate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod_rate)) = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06002CC0 RID: 11456 RVA: 0x000EFBF0 File Offset: 0x000EDDF0
		// (set) Token: 0x06002CC1 RID: 11457 RVA: 0x000EFC18 File Offset: 0x000EDE18
		public unsafe int FLUID_BUFSIZE
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_FLUID_BUFSIZE);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_FLUID_BUFSIZE)) = value;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x000EFC3C File Offset: 0x000EDE3C
		// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x000EFC70 File Offset: 0x000EDE70
		public unsafe Il2CppReferenceArray<modulator> mod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<modulator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_chorus.NativeFieldInfoPtr_mod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400239F RID: 9119
		private static readonly IntPtr NativeFieldInfoPtr_MAX_CHORUS;

		// Token: 0x040023A0 RID: 9120
		private static readonly IntPtr NativeFieldInfoPtr_MAX_LEVEL;

		// Token: 0x040023A1 RID: 9121
		private static readonly IntPtr NativeFieldInfoPtr_MIN_SPEED_HZ;

		// Token: 0x040023A2 RID: 9122
		private static readonly IntPtr NativeFieldInfoPtr_MAX_SPEED_HZ;

		// Token: 0x040023A3 RID: 9123
		private static readonly IntPtr NativeFieldInfoPtr_SCALE_WET_WIDTH;

		// Token: 0x040023A4 RID: 9124
		private static readonly IntPtr NativeFieldInfoPtr_SCALE_WET;

		// Token: 0x040023A5 RID: 9125
		private static readonly IntPtr NativeFieldInfoPtr_MAX_SAMPLES;

		// Token: 0x040023A6 RID: 9126
		private static readonly IntPtr NativeFieldInfoPtr_LOW_MOD_DEPTH;

		// Token: 0x040023A7 RID: 9127
		private static readonly IntPtr NativeFieldInfoPtr_HIGH_MOD_DEPTH;

		// Token: 0x040023A8 RID: 9128
		private static readonly IntPtr NativeFieldInfoPtr_RANGE_MOD_DEPTH;

		// Token: 0x040023A9 RID: 9129
		private static readonly IntPtr NativeFieldInfoPtr_LOW_MOD_RATE;

		// Token: 0x040023AA RID: 9130
		private static readonly IntPtr NativeFieldInfoPtr_HIGH_MOD_RATE;

		// Token: 0x040023AB RID: 9131
		private static readonly IntPtr NativeFieldInfoPtr_RANGE_MOD_RATE;

		// Token: 0x040023AC RID: 9132
		private static readonly IntPtr NativeFieldInfoPtr_INTERP_SAMPLES_NBR;

		// Token: 0x040023AD RID: 9133
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040023AE RID: 9134
		private static readonly IntPtr NativeFieldInfoPtr_depth_ms;

		// Token: 0x040023AF RID: 9135
		private static readonly IntPtr NativeFieldInfoPtr_level;

		// Token: 0x040023B0 RID: 9136
		private static readonly IntPtr NativeFieldInfoPtr_speed_Hz;

		// Token: 0x040023B1 RID: 9137
		private static readonly IntPtr NativeFieldInfoPtr_number_blocks;

		// Token: 0x040023B2 RID: 9138
		private static readonly IntPtr NativeFieldInfoPtr_sample_rate;

		// Token: 0x040023B3 RID: 9139
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x040023B4 RID: 9140
		private static readonly IntPtr NativeFieldInfoPtr_wet1;

		// Token: 0x040023B5 RID: 9141
		private static readonly IntPtr NativeFieldInfoPtr_wet2;

		// Token: 0x040023B6 RID: 9142
		private static readonly IntPtr NativeFieldInfoPtr_line;

		// Token: 0x040023B7 RID: 9143
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x040023B8 RID: 9144
		private static readonly IntPtr NativeFieldInfoPtr_line_in;

		// Token: 0x040023B9 RID: 9145
		private static readonly IntPtr NativeFieldInfoPtr_center_pos_mod;

		// Token: 0x040023BA RID: 9146
		private static readonly IntPtr NativeFieldInfoPtr_mod_depth;

		// Token: 0x040023BB RID: 9147
		private static readonly IntPtr NativeFieldInfoPtr_index_rate;

		// Token: 0x040023BC RID: 9148
		private static readonly IntPtr NativeFieldInfoPtr_mod_rate;

		// Token: 0x040023BD RID: 9149
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_BUFSIZE;

		// Token: 0x040023BE RID: 9150
		private static readonly IntPtr NativeFieldInfoPtr_mod;

		// Token: 0x040023BF RID: 9151
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0;

		// Token: 0x040023C0 RID: 9152
		private static readonly IntPtr NativeMethodInfoPtr_set_sinus_frequency_Private_Void_sinus_modulator_Single_Single_Single_0;

		// Token: 0x040023C1 RID: 9153
		private static readonly IntPtr NativeMethodInfoPtr_get_mod_sinus_Private_Single_sinus_modulator_0;

		// Token: 0x040023C2 RID: 9154
		private static readonly IntPtr NativeMethodInfoPtr_set_triangle_frequency_Private_Void_triang_modulator_Single_Single_Single_0;

		// Token: 0x040023C3 RID: 9155
		private static readonly IntPtr NativeMethodInfoPtr_get_mod_triang_Private_Single_triang_modulator_0;

		// Token: 0x040023C4 RID: 9156
		private static readonly IntPtr NativeMethodInfoPtr_get_mod_delay_Private_Single_modulator_0;

		// Token: 0x040023C5 RID: 9157
		private static readonly IntPtr NativeMethodInfoPtr_set_center_position_Private_Void_0;

		// Token: 0x040023C6 RID: 9158
		private static readonly IntPtr NativeMethodInfoPtr_new_mod_delay_line_Private_Boolean_Int32_0;

		// Token: 0x040023C7 RID: 9159
		private static readonly IntPtr NativeMethodInfoPtr_fluid_chorus_reset_Private_Void_0;

		// Token: 0x040023C8 RID: 9160
		private static readonly IntPtr NativeMethodInfoPtr_fluid_chorus_set_Public_Void_Int32_Int32_Single_Single_Single_fluid_chorus_mod_Single_0;

		// Token: 0x040023C9 RID: 9161
		private static readonly IntPtr NativeMethodInfoPtr_fluid_chorus_processmix_Public_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x020000F4 RID: 244
		public enum fluid_chorus_mod
		{
			// Token: 0x040023CB RID: 9163
			FLUID_CHORUS_MOD_SINE,
			// Token: 0x040023CC RID: 9164
			FLUID_CHORUS_MOD_TRIANGLE
		}

		// Token: 0x020000F5 RID: 245
		public enum fluid_chorus_set_t
		{
			// Token: 0x040023CE RID: 9166
			FLUID_CHORUS_SET_NR = 1,
			// Token: 0x040023CF RID: 9167
			FLUID_CHORUS_SET_LEVEL,
			// Token: 0x040023D0 RID: 9168
			FLUID_CHORUS_SET_SPEED = 4,
			// Token: 0x040023D1 RID: 9169
			FLUID_CHORUS_SET_DEPTH = 8,
			// Token: 0x040023D2 RID: 9170
			FLUID_CHORUS_SET_TYPE = 16,
			// Token: 0x040023D3 RID: 9171
			FLUID_CHORUS_SET_ALL = 31
		}
	}
}
