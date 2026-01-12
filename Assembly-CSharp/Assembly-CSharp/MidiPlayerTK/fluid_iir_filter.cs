using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x02000437 RID: 1079
	public class fluid_iir_filter : Object
	{
		// Token: 0x0600C374 RID: 50036 RVA: 0x004099A4 File Offset: 0x00407BA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 463858, RefRangeEnd = 463860, XrefRangeStart = 463857, XrefRangeEnd = 463858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_iir_filter(int bufsize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufsize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600C375 RID: 50037 RVA: 0x00409A04 File Offset: 0x00407C04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 463860, RefRangeEnd = 463862, XrefRangeStart = 463860, XrefRangeEnd = 463860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_apply(Il2CppStructArray<float> dsp_buf, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dsp_buf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_apply_Public_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C376 RID: 50038 RVA: 0x00409A70 File Offset: 0x00407C70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 463862, RefRangeEnd = 463864, XrefRangeStart = 463862, XrefRangeEnd = 463862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_init(fluid_iir_filter_type ptype, fluid_iir_filter_flags pflags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ptype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pflags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_init_Public_Void_fluid_iir_filter_type_fluid_iir_filter_flags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C377 RID: 50039 RVA: 0x00409AD8 File Offset: 0x00407CD8
		[CallerCount(0)]
		public unsafe void fluid_iir_filter_reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C378 RID: 50040 RVA: 0x00409B1C File Offset: 0x00407D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 463864, RefRangeEnd = 463865, XrefRangeStart = 463864, XrefRangeEnd = 463864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_set_fres(float pfres)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pfres;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_set_fres_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600C379 RID: 50041 RVA: 0x00409B70 File Offset: 0x00407D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 463865, XrefRangeEnd = 463867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_iir_filter_q_from_dB(float q_dB, float offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q_dB;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_q_from_dB_Private_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600C37A RID: 50042 RVA: 0x00409BD8 File Offset: 0x00407DD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 463872, RefRangeEnd = 463874, XrefRangeStart = 463867, XrefRangeEnd = 463872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_set_q(float pq, float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pq;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_set_q_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C37B RID: 50043 RVA: 0x00409C40 File Offset: 0x00407E40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 463879, RefRangeEnd = 463880, XrefRangeStart = 463874, XrefRangeEnd = 463879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_calculate_coefficients(int transition_samples, float output_rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref transition_samples;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref output_rate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_calculate_coefficients_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C37C RID: 50044 RVA: 0x00409CA8 File Offset: 0x00407EA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 463885, RefRangeEnd = 463887, XrefRangeStart = 463880, XrefRangeEnd = 463885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_iir_filter_calc(float output_rate, float fres_mod, float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output_rate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fres_mod;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_calc_Public_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C37D RID: 50045 RVA: 0x00409D24 File Offset: 0x00407F24
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_iir_filter()
		{
			Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_iir_filter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr);
			fluid_iir_filter.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "type");
			fluid_iir_filter.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "flags");
			fluid_iir_filter.NativeFieldInfoPtr_b02 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "b02");
			fluid_iir_filter.NativeFieldInfoPtr_b1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "b1");
			fluid_iir_filter.NativeFieldInfoPtr_a1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "a1");
			fluid_iir_filter.NativeFieldInfoPtr_a2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "a2");
			fluid_iir_filter.NativeFieldInfoPtr_b02_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "b02_incr");
			fluid_iir_filter.NativeFieldInfoPtr_b1_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "b1_incr");
			fluid_iir_filter.NativeFieldInfoPtr_a1_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "a1_incr");
			fluid_iir_filter.NativeFieldInfoPtr_a2_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "a2_incr");
			fluid_iir_filter.NativeFieldInfoPtr_filter_coeff_incr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "filter_coeff_incr_count");
			fluid_iir_filter.NativeFieldInfoPtr_compensate_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "compensate_incr");
			fluid_iir_filter.NativeFieldInfoPtr_hist1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "hist1");
			fluid_iir_filter.NativeFieldInfoPtr_hist2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "hist2");
			fluid_iir_filter.NativeFieldInfoPtr_filter_startup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "filter_startup");
			fluid_iir_filter.NativeFieldInfoPtr_fres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "fres");
			fluid_iir_filter.NativeFieldInfoPtr_last_fres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "last_fres");
			fluid_iir_filter.NativeFieldInfoPtr_q_lin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "q_lin");
			fluid_iir_filter.NativeFieldInfoPtr_filter_gain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "filter_gain");
			fluid_iir_filter.NativeFieldInfoPtr_FLUID_BUFSIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, "FLUID_BUFSIZE");
			fluid_iir_filter.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694334);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_apply_Public_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694335);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_init_Public_Void_fluid_iir_filter_type_fluid_iir_filter_flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694336);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694337);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_set_fres_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694338);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_q_from_dB_Private_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694339);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_set_q_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694340);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_calculate_coefficients_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694341);
			fluid_iir_filter.NativeMethodInfoPtr_fluid_iir_filter_calc_Public_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_iir_filter>.NativeClassPtr, 100694342);
		}

		// Token: 0x0600C37E RID: 50046 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_iir_filter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002587 RID: 9607
		// (get) Token: 0x0600C37F RID: 50047 RVA: 0x00409F98 File Offset: 0x00408198
		// (set) Token: 0x0600C380 RID: 50048 RVA: 0x00409FC0 File Offset: 0x004081C0
		public unsafe fluid_iir_filter_type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17002588 RID: 9608
		// (get) Token: 0x0600C381 RID: 50049 RVA: 0x00409FE4 File Offset: 0x004081E4
		// (set) Token: 0x0600C382 RID: 50050 RVA: 0x0040A00C File Offset: 0x0040820C
		public unsafe fluid_iir_filter_flags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17002589 RID: 9609
		// (get) Token: 0x0600C383 RID: 50051 RVA: 0x0040A030 File Offset: 0x00408230
		// (set) Token: 0x0600C384 RID: 50052 RVA: 0x0040A058 File Offset: 0x00408258
		public unsafe float b02
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b02);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b02)) = value;
			}
		}

		// Token: 0x1700258A RID: 9610
		// (get) Token: 0x0600C385 RID: 50053 RVA: 0x0040A07C File Offset: 0x0040827C
		// (set) Token: 0x0600C386 RID: 50054 RVA: 0x0040A0A4 File Offset: 0x004082A4
		public unsafe float b1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b1)) = value;
			}
		}

		// Token: 0x1700258B RID: 9611
		// (get) Token: 0x0600C387 RID: 50055 RVA: 0x0040A0C8 File Offset: 0x004082C8
		// (set) Token: 0x0600C388 RID: 50056 RVA: 0x0040A0F0 File Offset: 0x004082F0
		public unsafe float a1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a1)) = value;
			}
		}

		// Token: 0x1700258C RID: 9612
		// (get) Token: 0x0600C389 RID: 50057 RVA: 0x0040A114 File Offset: 0x00408314
		// (set) Token: 0x0600C38A RID: 50058 RVA: 0x0040A13C File Offset: 0x0040833C
		public unsafe float a2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a2)) = value;
			}
		}

		// Token: 0x1700258D RID: 9613
		// (get) Token: 0x0600C38B RID: 50059 RVA: 0x0040A160 File Offset: 0x00408360
		// (set) Token: 0x0600C38C RID: 50060 RVA: 0x0040A188 File Offset: 0x00408388
		public unsafe float b02_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b02_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b02_incr)) = value;
			}
		}

		// Token: 0x1700258E RID: 9614
		// (get) Token: 0x0600C38D RID: 50061 RVA: 0x0040A1AC File Offset: 0x004083AC
		// (set) Token: 0x0600C38E RID: 50062 RVA: 0x0040A1D4 File Offset: 0x004083D4
		public unsafe float b1_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b1_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_b1_incr)) = value;
			}
		}

		// Token: 0x1700258F RID: 9615
		// (get) Token: 0x0600C38F RID: 50063 RVA: 0x0040A1F8 File Offset: 0x004083F8
		// (set) Token: 0x0600C390 RID: 50064 RVA: 0x0040A220 File Offset: 0x00408420
		public unsafe float a1_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a1_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a1_incr)) = value;
			}
		}

		// Token: 0x17002590 RID: 9616
		// (get) Token: 0x0600C391 RID: 50065 RVA: 0x0040A244 File Offset: 0x00408444
		// (set) Token: 0x0600C392 RID: 50066 RVA: 0x0040A26C File Offset: 0x0040846C
		public unsafe float a2_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a2_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_a2_incr)) = value;
			}
		}

		// Token: 0x17002591 RID: 9617
		// (get) Token: 0x0600C393 RID: 50067 RVA: 0x0040A290 File Offset: 0x00408490
		// (set) Token: 0x0600C394 RID: 50068 RVA: 0x0040A2B8 File Offset: 0x004084B8
		public unsafe int filter_coeff_incr_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_coeff_incr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_coeff_incr_count)) = value;
			}
		}

		// Token: 0x17002592 RID: 9618
		// (get) Token: 0x0600C395 RID: 50069 RVA: 0x0040A2DC File Offset: 0x004084DC
		// (set) Token: 0x0600C396 RID: 50070 RVA: 0x0040A304 File Offset: 0x00408504
		public unsafe bool compensate_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_compensate_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_compensate_incr)) = value;
			}
		}

		// Token: 0x17002593 RID: 9619
		// (get) Token: 0x0600C397 RID: 50071 RVA: 0x0040A328 File Offset: 0x00408528
		// (set) Token: 0x0600C398 RID: 50072 RVA: 0x0040A350 File Offset: 0x00408550
		public unsafe float hist1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_hist1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_hist1)) = value;
			}
		}

		// Token: 0x17002594 RID: 9620
		// (get) Token: 0x0600C399 RID: 50073 RVA: 0x0040A374 File Offset: 0x00408574
		// (set) Token: 0x0600C39A RID: 50074 RVA: 0x0040A39C File Offset: 0x0040859C
		public unsafe float hist2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_hist2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_hist2)) = value;
			}
		}

		// Token: 0x17002595 RID: 9621
		// (get) Token: 0x0600C39B RID: 50075 RVA: 0x0040A3C0 File Offset: 0x004085C0
		// (set) Token: 0x0600C39C RID: 50076 RVA: 0x0040A3E8 File Offset: 0x004085E8
		public unsafe bool filter_startup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_startup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_startup)) = value;
			}
		}

		// Token: 0x17002596 RID: 9622
		// (get) Token: 0x0600C39D RID: 50077 RVA: 0x0040A40C File Offset: 0x0040860C
		// (set) Token: 0x0600C39E RID: 50078 RVA: 0x0040A434 File Offset: 0x00408634
		public unsafe float fres
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_fres);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_fres)) = value;
			}
		}

		// Token: 0x17002597 RID: 9623
		// (get) Token: 0x0600C39F RID: 50079 RVA: 0x0040A458 File Offset: 0x00408658
		// (set) Token: 0x0600C3A0 RID: 50080 RVA: 0x0040A480 File Offset: 0x00408680
		public unsafe float last_fres
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_last_fres);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_last_fres)) = value;
			}
		}

		// Token: 0x17002598 RID: 9624
		// (get) Token: 0x0600C3A1 RID: 50081 RVA: 0x0040A4A4 File Offset: 0x004086A4
		// (set) Token: 0x0600C3A2 RID: 50082 RVA: 0x0040A4CC File Offset: 0x004086CC
		public unsafe float q_lin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_q_lin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_q_lin)) = value;
			}
		}

		// Token: 0x17002599 RID: 9625
		// (get) Token: 0x0600C3A3 RID: 50083 RVA: 0x0040A4F0 File Offset: 0x004086F0
		// (set) Token: 0x0600C3A4 RID: 50084 RVA: 0x0040A518 File Offset: 0x00408718
		public unsafe float filter_gain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_gain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_filter_gain)) = value;
			}
		}

		// Token: 0x1700259A RID: 9626
		// (get) Token: 0x0600C3A5 RID: 50085 RVA: 0x0040A53C File Offset: 0x0040873C
		// (set) Token: 0x0600C3A6 RID: 50086 RVA: 0x0040A564 File Offset: 0x00408764
		public unsafe int FLUID_BUFSIZE
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_FLUID_BUFSIZE);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_iir_filter.NativeFieldInfoPtr_FLUID_BUFSIZE)) = value;
			}
		}

		// Token: 0x04009EAA RID: 40618
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04009EAB RID: 40619
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04009EAC RID: 40620
		private static readonly IntPtr NativeFieldInfoPtr_b02;

		// Token: 0x04009EAD RID: 40621
		private static readonly IntPtr NativeFieldInfoPtr_b1;

		// Token: 0x04009EAE RID: 40622
		private static readonly IntPtr NativeFieldInfoPtr_a1;

		// Token: 0x04009EAF RID: 40623
		private static readonly IntPtr NativeFieldInfoPtr_a2;

		// Token: 0x04009EB0 RID: 40624
		private static readonly IntPtr NativeFieldInfoPtr_b02_incr;

		// Token: 0x04009EB1 RID: 40625
		private static readonly IntPtr NativeFieldInfoPtr_b1_incr;

		// Token: 0x04009EB2 RID: 40626
		private static readonly IntPtr NativeFieldInfoPtr_a1_incr;

		// Token: 0x04009EB3 RID: 40627
		private static readonly IntPtr NativeFieldInfoPtr_a2_incr;

		// Token: 0x04009EB4 RID: 40628
		private static readonly IntPtr NativeFieldInfoPtr_filter_coeff_incr_count;

		// Token: 0x04009EB5 RID: 40629
		private static readonly IntPtr NativeFieldInfoPtr_compensate_incr;

		// Token: 0x04009EB6 RID: 40630
		private static readonly IntPtr NativeFieldInfoPtr_hist1;

		// Token: 0x04009EB7 RID: 40631
		private static readonly IntPtr NativeFieldInfoPtr_hist2;

		// Token: 0x04009EB8 RID: 40632
		private static readonly IntPtr NativeFieldInfoPtr_filter_startup;

		// Token: 0x04009EB9 RID: 40633
		private static readonly IntPtr NativeFieldInfoPtr_fres;

		// Token: 0x04009EBA RID: 40634
		private static readonly IntPtr NativeFieldInfoPtr_last_fres;

		// Token: 0x04009EBB RID: 40635
		private static readonly IntPtr NativeFieldInfoPtr_q_lin;

		// Token: 0x04009EBC RID: 40636
		private static readonly IntPtr NativeFieldInfoPtr_filter_gain;

		// Token: 0x04009EBD RID: 40637
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_BUFSIZE;

		// Token: 0x04009EBE RID: 40638
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04009EBF RID: 40639
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_apply_Public_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04009EC0 RID: 40640
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_init_Public_Void_fluid_iir_filter_type_fluid_iir_filter_flags_0;

		// Token: 0x04009EC1 RID: 40641
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_reset_Public_Void_0;

		// Token: 0x04009EC2 RID: 40642
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_set_fres_Public_Void_Single_0;

		// Token: 0x04009EC3 RID: 40643
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_q_from_dB_Private_Static_Single_Single_Single_0;

		// Token: 0x04009EC4 RID: 40644
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_set_q_Public_Void_Single_Single_0;

		// Token: 0x04009EC5 RID: 40645
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_calculate_coefficients_Private_Void_Int32_Single_0;

		// Token: 0x04009EC6 RID: 40646
		private static readonly IntPtr NativeMethodInfoPtr_fluid_iir_filter_calc_Public_Void_Single_Single_Single_0;
	}
}
