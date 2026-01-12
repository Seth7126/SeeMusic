using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020003C2 RID: 962
	public class fluid_gen_info : Object
	{
		// Token: 0x0600AACE RID: 43726 RVA: 0x0038843C File Offset: 0x0038663C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_gen_info()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_gen_info.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AACF RID: 43727 RVA: 0x00388488 File Offset: 0x00386688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 398961, XrefRangeEnd = 398963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_gen_info(int pnum, int pinit, int pscale, float pmin, float pmax, float pdef, bool preplace, string pinfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pinit;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pscale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pmin;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pmax;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pdef;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preplace;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pinfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_gen_info.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AAD0 RID: 43728 RVA: 0x00388570 File Offset: 0x00386770
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 398968, RefRangeEnd = 398969, XrefRangeStart = 398963, XrefRangeEnd = 398968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void fluid_gen_set_default_values(Il2CppReferenceArray<HiGen> gens)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gens);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_gen_info.NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Static_Void_Il2CppReferenceArray_1_HiGen_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600AAD1 RID: 43729 RVA: 0x003885BC File Offset: 0x003867BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_gen_set_default_values()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_gen_info.NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AAD2 RID: 43730 RVA: 0x00388600 File Offset: 0x00386800
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_gen_info()
		{
			Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_gen_info");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr);
			fluid_gen_info.NativeFieldInfoPtr_num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "num");
			fluid_gen_info.NativeFieldInfoPtr_init = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "init");
			fluid_gen_info.NativeFieldInfoPtr_nrpn_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "nrpn_scale");
			fluid_gen_info.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "min");
			fluid_gen_info.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "max");
			fluid_gen_info.NativeFieldInfoPtr_def = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "def");
			fluid_gen_info.NativeFieldInfoPtr_RealTimeChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "RealTimeChange");
			fluid_gen_info.NativeFieldInfoPtr_Description = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "Description");
			fluid_gen_info.NativeFieldInfoPtr_FluidGenInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, "FluidGenInfo");
			fluid_gen_info.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, 100690219);
			fluid_gen_info.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, 100690220);
			fluid_gen_info.NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Static_Void_Il2CppReferenceArray_1_HiGen_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, 100690221);
			fluid_gen_info.NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_gen_info>.NativeClassPtr, 100690222);
		}

		// Token: 0x0600AAD3 RID: 43731 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_gen_info(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002153 RID: 8531
		// (get) Token: 0x0600AAD4 RID: 43732 RVA: 0x00388734 File Offset: 0x00386934
		// (set) Token: 0x0600AAD5 RID: 43733 RVA: 0x0038875C File Offset: 0x0038695C
		public unsafe int num
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_num);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_num)) = value;
			}
		}

		// Token: 0x17002154 RID: 8532
		// (get) Token: 0x0600AAD6 RID: 43734 RVA: 0x00388780 File Offset: 0x00386980
		// (set) Token: 0x0600AAD7 RID: 43735 RVA: 0x003887A8 File Offset: 0x003869A8
		public unsafe int init
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_init);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_init)) = value;
			}
		}

		// Token: 0x17002155 RID: 8533
		// (get) Token: 0x0600AAD8 RID: 43736 RVA: 0x003887CC File Offset: 0x003869CC
		// (set) Token: 0x0600AAD9 RID: 43737 RVA: 0x003887F4 File Offset: 0x003869F4
		public unsafe int nrpn_scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_nrpn_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_nrpn_scale)) = value;
			}
		}

		// Token: 0x17002156 RID: 8534
		// (get) Token: 0x0600AADA RID: 43738 RVA: 0x00388818 File Offset: 0x00386A18
		// (set) Token: 0x0600AADB RID: 43739 RVA: 0x00388840 File Offset: 0x00386A40
		public unsafe float min
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_min);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_min)) = value;
			}
		}

		// Token: 0x17002157 RID: 8535
		// (get) Token: 0x0600AADC RID: 43740 RVA: 0x00388864 File Offset: 0x00386A64
		// (set) Token: 0x0600AADD RID: 43741 RVA: 0x0038888C File Offset: 0x00386A8C
		public unsafe float max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_max)) = value;
			}
		}

		// Token: 0x17002158 RID: 8536
		// (get) Token: 0x0600AADE RID: 43742 RVA: 0x003888B0 File Offset: 0x00386AB0
		// (set) Token: 0x0600AADF RID: 43743 RVA: 0x003888D8 File Offset: 0x00386AD8
		public unsafe float def
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_def);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_def)) = value;
			}
		}

		// Token: 0x17002159 RID: 8537
		// (get) Token: 0x0600AAE0 RID: 43744 RVA: 0x003888FC File Offset: 0x00386AFC
		// (set) Token: 0x0600AAE1 RID: 43745 RVA: 0x00388924 File Offset: 0x00386B24
		public unsafe bool RealTimeChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_RealTimeChange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_RealTimeChange)) = value;
			}
		}

		// Token: 0x1700215A RID: 8538
		// (get) Token: 0x0600AAE2 RID: 43746 RVA: 0x00388948 File Offset: 0x00386B48
		// (set) Token: 0x0600AAE3 RID: 43747 RVA: 0x00388971 File Offset: 0x00386B71
		public unsafe string Description
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_Description);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_gen_info.NativeFieldInfoPtr_Description), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700215B RID: 8539
		// (get) Token: 0x0600AAE4 RID: 43748 RVA: 0x00388998 File Offset: 0x00386B98
		// (set) Token: 0x0600AAE5 RID: 43749 RVA: 0x003889C3 File Offset: 0x00386BC3
		public unsafe static Il2CppReferenceArray<fluid_gen_info> FluidGenInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_gen_info.NativeFieldInfoPtr_FluidGenInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<fluid_gen_info>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_gen_info.NativeFieldInfoPtr_FluidGenInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008A36 RID: 35382
		private static readonly IntPtr NativeFieldInfoPtr_num;

		// Token: 0x04008A37 RID: 35383
		private static readonly IntPtr NativeFieldInfoPtr_init;

		// Token: 0x04008A38 RID: 35384
		private static readonly IntPtr NativeFieldInfoPtr_nrpn_scale;

		// Token: 0x04008A39 RID: 35385
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x04008A3A RID: 35386
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x04008A3B RID: 35387
		private static readonly IntPtr NativeFieldInfoPtr_def;

		// Token: 0x04008A3C RID: 35388
		private static readonly IntPtr NativeFieldInfoPtr_RealTimeChange;

		// Token: 0x04008A3D RID: 35389
		private static readonly IntPtr NativeFieldInfoPtr_Description;

		// Token: 0x04008A3E RID: 35390
		private static readonly IntPtr NativeFieldInfoPtr_FluidGenInfo;

		// Token: 0x04008A3F RID: 35391
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008A40 RID: 35392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Single_Single_Single_Boolean_String_0;

		// Token: 0x04008A41 RID: 35393
		private static readonly IntPtr NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Static_Void_Il2CppReferenceArray_1_HiGen_0;

		// Token: 0x04008A42 RID: 35394
		private static readonly IntPtr NativeMethodInfoPtr_fluid_gen_set_default_values_Public_Void_0;
	}
}
