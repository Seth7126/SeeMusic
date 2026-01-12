using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020000B6 RID: 182
	public class fluid_conv : Object
	{
		// Token: 0x06001E77 RID: 7799 RVA: 0x000ABFA8 File Offset: 0x000AA1A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 74767, RefRangeEnd = 74768, XrefRangeStart = 74735, XrefRangeEnd = 74767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void fluid_conversion_config()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_conversion_config_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000ABFDC File Offset: 0x000AA1DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 74769, RefRangeEnd = 74771, XrefRangeStart = 74768, XrefRangeEnd = 74769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_ct2hz_real(float cents)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cents;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_ct2hz_real_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x000AC030 File Offset: 0x000AA230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 74776, RefRangeEnd = 74777, XrefRangeStart = 74771, XrefRangeEnd = 74776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_ct2hz(float cents)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cents;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_ct2hz_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000AC084 File Offset: 0x000AA284
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 74781, RefRangeEnd = 74786, XrefRangeStart = 74777, XrefRangeEnd = 74781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_cb2amp(float cb)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_cb2amp_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000AC0D8 File Offset: 0x000AA2D8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 74790, RefRangeEnd = 74798, XrefRangeStart = 74786, XrefRangeEnd = 74790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_atten2amp(float atten)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref atten;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_atten2amp_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000AC12C File Offset: 0x000AA32C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 74799, RefRangeEnd = 74800, XrefRangeStart = 74798, XrefRangeEnd = 74799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_tc2sec_delay(float tc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_delay_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000AC180 File Offset: 0x000AA380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74800, XrefRangeEnd = 74801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_tc2sec_attack(float tc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_attack_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000AC1D4 File Offset: 0x000AA3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_tc2sec_release(float tc)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_release_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000AC228 File Offset: 0x000AA428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74801, XrefRangeEnd = 74802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_act2hz(float c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_act2hz_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000AC27C File Offset: 0x000AA47C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74802, XrefRangeEnd = 74803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_hz2ct(float f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_hz2ct_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x000AC2D0 File Offset: 0x000AA4D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 74807, RefRangeEnd = 74809, XrefRangeStart = 74803, XrefRangeEnd = 74807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_pan(float c, bool left)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref left;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_pan_Public_Static_Single_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x000AC338 File Offset: 0x000AA538
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 74813, RefRangeEnd = 74825, XrefRangeStart = 74809, XrefRangeEnd = 74813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_concave(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_concave_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x000AC38C File Offset: 0x000AA58C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 74829, RefRangeEnd = 74839, XrefRangeStart = 74825, XrefRangeEnd = 74829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float fluid_convex(float val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr_fluid_convex_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x000AC3E0 File Offset: 0x000AA5E0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_conv()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_conv.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x000AC42C File Offset: 0x000AA62C
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_conv()
		{
			Il2CppClassPointerStore<fluid_conv>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_conv");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr);
			fluid_conv.NativeFieldInfoPtr_FLUID_PEAK_ATTENUATION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_PEAK_ATTENUATION");
			fluid_conv.NativeFieldInfoPtr_FLUID_CENTS_HZ_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_CENTS_HZ_SIZE");
			fluid_conv.NativeFieldInfoPtr_FLUID_VEL_CB_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_VEL_CB_SIZE");
			fluid_conv.NativeFieldInfoPtr_FLUID_CB_AMP_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_CB_AMP_SIZE");
			fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_AMP_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_ATTEN_AMP_SIZE");
			fluid_conv.NativeFieldInfoPtr_FLUID_PAN_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_PAN_SIZE");
			fluid_conv.NativeFieldInfoPtr_M_LN10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "M_LN10");
			fluid_conv.NativeFieldInfoPtr_M_LN2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "M_LN2");
			fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_POWER_FACTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "FLUID_ATTEN_POWER_FACTOR");
			fluid_conv.NativeFieldInfoPtr_fluid_ct2hz_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_ct2hz_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_cb2amp_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_cb2amp_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_atten2amp_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_atten2amp_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_posbp_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_posbp_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_concave_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_concave_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_convex_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_convex_tab");
			fluid_conv.NativeFieldInfoPtr_fluid_pan_tab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, "fluid_pan_tab");
			fluid_conv.NativeMethodInfoPtr_fluid_conversion_config_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668424);
			fluid_conv.NativeMethodInfoPtr_fluid_ct2hz_real_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668425);
			fluid_conv.NativeMethodInfoPtr_fluid_ct2hz_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668426);
			fluid_conv.NativeMethodInfoPtr_fluid_cb2amp_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668427);
			fluid_conv.NativeMethodInfoPtr_fluid_atten2amp_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668428);
			fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_delay_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668429);
			fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_attack_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668430);
			fluid_conv.NativeMethodInfoPtr_fluid_tc2sec_release_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668431);
			fluid_conv.NativeMethodInfoPtr_fluid_act2hz_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668432);
			fluid_conv.NativeMethodInfoPtr_fluid_hz2ct_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668433);
			fluid_conv.NativeMethodInfoPtr_fluid_pan_Public_Static_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668434);
			fluid_conv.NativeMethodInfoPtr_fluid_concave_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668435);
			fluid_conv.NativeMethodInfoPtr_fluid_convex_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668436);
			fluid_conv.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_conv>.NativeClassPtr, 100668437);
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_conv(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x000AC6B4 File Offset: 0x000AA8B4
		// (set) Token: 0x06001E88 RID: 7816 RVA: 0x000AC6D2 File Offset: 0x000AA8D2
		public unsafe static float FLUID_PEAK_ATTENUATION
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_PEAK_ATTENUATION, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_PEAK_ATTENUATION, (void*)(&value));
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x000AC6E4 File Offset: 0x000AA8E4
		// (set) Token: 0x06001E8A RID: 7818 RVA: 0x000AC702 File Offset: 0x000AA902
		public unsafe static int FLUID_CENTS_HZ_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_CENTS_HZ_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_CENTS_HZ_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000AC714 File Offset: 0x000AA914
		// (set) Token: 0x06001E8C RID: 7820 RVA: 0x000AC732 File Offset: 0x000AA932
		public unsafe static int FLUID_VEL_CB_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_VEL_CB_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_VEL_CB_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001E8D RID: 7821 RVA: 0x000AC744 File Offset: 0x000AA944
		// (set) Token: 0x06001E8E RID: 7822 RVA: 0x000AC762 File Offset: 0x000AA962
		public unsafe static int FLUID_CB_AMP_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_CB_AMP_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_CB_AMP_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000AC774 File Offset: 0x000AA974
		// (set) Token: 0x06001E90 RID: 7824 RVA: 0x000AC792 File Offset: 0x000AA992
		public unsafe static int FLUID_ATTEN_AMP_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_AMP_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_AMP_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001E91 RID: 7825 RVA: 0x000AC7A4 File Offset: 0x000AA9A4
		// (set) Token: 0x06001E92 RID: 7826 RVA: 0x000AC7C2 File Offset: 0x000AA9C2
		public unsafe static int FLUID_PAN_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_PAN_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_PAN_SIZE, (void*)(&value));
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x000AC7D4 File Offset: 0x000AA9D4
		// (set) Token: 0x06001E94 RID: 7828 RVA: 0x000AC7F2 File Offset: 0x000AA9F2
		public unsafe static float M_LN10
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_M_LN10, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_M_LN10, (void*)(&value));
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x000AC804 File Offset: 0x000AAA04
		// (set) Token: 0x06001E96 RID: 7830 RVA: 0x000AC822 File Offset: 0x000AAA22
		public unsafe static float M_LN2
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_M_LN2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_M_LN2, (void*)(&value));
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x000AC834 File Offset: 0x000AAA34
		// (set) Token: 0x06001E98 RID: 7832 RVA: 0x000AC852 File Offset: 0x000AAA52
		public unsafe static float FLUID_ATTEN_POWER_FACTOR
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_POWER_FACTOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_FLUID_ATTEN_POWER_FACTOR, (void*)(&value));
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x000AC864 File Offset: 0x000AAA64
		// (set) Token: 0x06001E9A RID: 7834 RVA: 0x000AC88F File Offset: 0x000AAA8F
		public unsafe static Il2CppStructArray<float> fluid_ct2hz_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_ct2hz_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_ct2hz_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001E9B RID: 7835 RVA: 0x000AC8A4 File Offset: 0x000AAAA4
		// (set) Token: 0x06001E9C RID: 7836 RVA: 0x000AC8CF File Offset: 0x000AAACF
		public unsafe static Il2CppStructArray<float> fluid_cb2amp_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_cb2amp_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_cb2amp_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001E9D RID: 7837 RVA: 0x000AC8E4 File Offset: 0x000AAAE4
		// (set) Token: 0x06001E9E RID: 7838 RVA: 0x000AC90F File Offset: 0x000AAB0F
		public unsafe static Il2CppStructArray<float> fluid_atten2amp_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_atten2amp_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_atten2amp_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x000AC924 File Offset: 0x000AAB24
		// (set) Token: 0x06001EA0 RID: 7840 RVA: 0x000AC94F File Offset: 0x000AAB4F
		public unsafe static Il2CppStructArray<float> fluid_posbp_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_posbp_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_posbp_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x000AC964 File Offset: 0x000AAB64
		// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x000AC98F File Offset: 0x000AAB8F
		public unsafe static Il2CppStructArray<float> fluid_concave_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_concave_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_concave_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x000AC9A4 File Offset: 0x000AABA4
		// (set) Token: 0x06001EA4 RID: 7844 RVA: 0x000AC9CF File Offset: 0x000AABCF
		public unsafe static Il2CppStructArray<float> fluid_convex_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_convex_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_convex_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x000AC9E4 File Offset: 0x000AABE4
		// (set) Token: 0x06001EA6 RID: 7846 RVA: 0x000ACA0F File Offset: 0x000AAC0F
		public unsafe static Il2CppStructArray<float> fluid_pan_tab
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_conv.NativeFieldInfoPtr_fluid_pan_tab, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_conv.NativeFieldInfoPtr_fluid_pan_tab, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001927 RID: 6439
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_PEAK_ATTENUATION;

		// Token: 0x04001928 RID: 6440
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_CENTS_HZ_SIZE;

		// Token: 0x04001929 RID: 6441
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_VEL_CB_SIZE;

		// Token: 0x0400192A RID: 6442
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_CB_AMP_SIZE;

		// Token: 0x0400192B RID: 6443
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_ATTEN_AMP_SIZE;

		// Token: 0x0400192C RID: 6444
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_PAN_SIZE;

		// Token: 0x0400192D RID: 6445
		private static readonly IntPtr NativeFieldInfoPtr_M_LN10;

		// Token: 0x0400192E RID: 6446
		private static readonly IntPtr NativeFieldInfoPtr_M_LN2;

		// Token: 0x0400192F RID: 6447
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_ATTEN_POWER_FACTOR;

		// Token: 0x04001930 RID: 6448
		private static readonly IntPtr NativeFieldInfoPtr_fluid_ct2hz_tab;

		// Token: 0x04001931 RID: 6449
		private static readonly IntPtr NativeFieldInfoPtr_fluid_cb2amp_tab;

		// Token: 0x04001932 RID: 6450
		private static readonly IntPtr NativeFieldInfoPtr_fluid_atten2amp_tab;

		// Token: 0x04001933 RID: 6451
		private static readonly IntPtr NativeFieldInfoPtr_fluid_posbp_tab;

		// Token: 0x04001934 RID: 6452
		private static readonly IntPtr NativeFieldInfoPtr_fluid_concave_tab;

		// Token: 0x04001935 RID: 6453
		private static readonly IntPtr NativeFieldInfoPtr_fluid_convex_tab;

		// Token: 0x04001936 RID: 6454
		private static readonly IntPtr NativeFieldInfoPtr_fluid_pan_tab;

		// Token: 0x04001937 RID: 6455
		private static readonly IntPtr NativeMethodInfoPtr_fluid_conversion_config_Public_Static_Void_0;

		// Token: 0x04001938 RID: 6456
		private static readonly IntPtr NativeMethodInfoPtr_fluid_ct2hz_real_Public_Static_Single_Single_0;

		// Token: 0x04001939 RID: 6457
		private static readonly IntPtr NativeMethodInfoPtr_fluid_ct2hz_Public_Static_Single_Single_0;

		// Token: 0x0400193A RID: 6458
		private static readonly IntPtr NativeMethodInfoPtr_fluid_cb2amp_Public_Static_Single_Single_0;

		// Token: 0x0400193B RID: 6459
		private static readonly IntPtr NativeMethodInfoPtr_fluid_atten2amp_Public_Static_Single_Single_0;

		// Token: 0x0400193C RID: 6460
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tc2sec_delay_Public_Static_Single_Single_0;

		// Token: 0x0400193D RID: 6461
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tc2sec_attack_Public_Static_Single_Single_0;

		// Token: 0x0400193E RID: 6462
		private static readonly IntPtr NativeMethodInfoPtr_fluid_tc2sec_release_Public_Static_Single_Single_0;

		// Token: 0x0400193F RID: 6463
		private static readonly IntPtr NativeMethodInfoPtr_fluid_act2hz_Public_Static_Single_Single_0;

		// Token: 0x04001940 RID: 6464
		private static readonly IntPtr NativeMethodInfoPtr_fluid_hz2ct_Public_Static_Single_Single_0;

		// Token: 0x04001941 RID: 6465
		private static readonly IntPtr NativeMethodInfoPtr_fluid_pan_Public_Static_Single_Single_Boolean_0;

		// Token: 0x04001942 RID: 6466
		private static readonly IntPtr NativeMethodInfoPtr_fluid_concave_Public_Static_Single_Single_0;

		// Token: 0x04001943 RID: 6467
		private static readonly IntPtr NativeMethodInfoPtr_fluid_convex_Public_Static_Single_Single_0;

		// Token: 0x04001944 RID: 6468
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
