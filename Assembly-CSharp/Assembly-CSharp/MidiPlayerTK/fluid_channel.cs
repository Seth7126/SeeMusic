using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020002C7 RID: 711
	public class fluid_channel : Object
	{
		// Token: 0x06007F91 RID: 32657 RVA: 0x002A5C9C File Offset: 0x002A3E9C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_channel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F92 RID: 32658 RVA: 0x002A5CE8 File Offset: 0x002A3EE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 294039, RefRangeEnd = 294040, XrefRangeStart = 293997, XrefRangeEnd = 294039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_channel(MidiSynth psynth, int pchanum)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(psynth);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pchanum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F93 RID: 32659 RVA: 0x002A5D60 File Offset: 0x002A3F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294040, XrefRangeEnd = 294051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_channel_init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr_fluid_channel_init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F94 RID: 32660 RVA: 0x002A5DA4 File Offset: 0x002A3FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 294052, RefRangeEnd = 294053, XrefRangeStart = 294051, XrefRangeEnd = 294052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_channel_init_ctrl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr_fluid_channel_init_ctrl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F95 RID: 32661 RVA: 0x002A5DE8 File Offset: 0x002A3FE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 294077, RefRangeEnd = 294079, XrefRangeStart = 294053, XrefRangeEnd = 294077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_channel_cc(MPTKController numController, int valueController)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numController;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueController;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr_fluid_channel_cc_Public_Void_MPTKController_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007F96 RID: 32662 RVA: 0x002A5E50 File Offset: 0x002A4050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 294098, RefRangeEnd = 294100, XrefRangeStart = 294079, XrefRangeEnd = 294098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_channel_pitch_bend(int val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_channel.NativeMethodInfoPtr_fluid_channel_pitch_bend_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06007F97 RID: 32663 RVA: 0x002A5EA4 File Offset: 0x002A40A4
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_channel()
		{
			Il2CppClassPointerStore<fluid_channel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_channel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr);
			fluid_channel.NativeFieldInfoPtr_channum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "channum");
			fluid_channel.NativeFieldInfoPtr_banknum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "banknum");
			fluid_channel.NativeFieldInfoPtr_prognum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "prognum");
			fluid_channel.NativeFieldInfoPtr_preset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "preset");
			fluid_channel.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "synth");
			fluid_channel.NativeFieldInfoPtr_key_pressure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "key_pressure");
			fluid_channel.NativeFieldInfoPtr_channel_pressure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "channel_pressure");
			fluid_channel.NativeFieldInfoPtr_pitch_bend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "pitch_bend");
			fluid_channel.NativeFieldInfoPtr_pitch_wheel_sensitivity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "pitch_wheel_sensitivity");
			fluid_channel.NativeFieldInfoPtr_cc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "cc");
			fluid_channel.NativeFieldInfoPtr_tuning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "tuning");
			fluid_channel.NativeFieldInfoPtr_gens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "gens");
			fluid_channel.NativeFieldInfoPtr_gen_abs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "gen_abs");
			fluid_channel.NativeFieldInfoPtr_mptkChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, "mptkChannel");
			fluid_channel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683486);
			fluid_channel.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683487);
			fluid_channel.NativeMethodInfoPtr_fluid_channel_init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683488);
			fluid_channel.NativeMethodInfoPtr_fluid_channel_init_ctrl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683489);
			fluid_channel.NativeMethodInfoPtr_fluid_channel_cc_Public_Void_MPTKController_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683490);
			fluid_channel.NativeMethodInfoPtr_fluid_channel_pitch_bend_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_channel>.NativeClassPtr, 100683491);
		}

		// Token: 0x06007F98 RID: 32664 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_channel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x06007F99 RID: 32665 RVA: 0x002A6064 File Offset: 0x002A4264
		// (set) Token: 0x06007F9A RID: 32666 RVA: 0x002A608C File Offset: 0x002A428C
		public unsafe int channum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_channum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_channum)) = value;
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x06007F9B RID: 32667 RVA: 0x002A60B0 File Offset: 0x002A42B0
		// (set) Token: 0x06007F9C RID: 32668 RVA: 0x002A60D8 File Offset: 0x002A42D8
		public unsafe int banknum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_banknum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_banknum)) = value;
			}
		}

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x06007F9D RID: 32669 RVA: 0x002A60FC File Offset: 0x002A42FC
		// (set) Token: 0x06007F9E RID: 32670 RVA: 0x002A6124 File Offset: 0x002A4324
		public unsafe int prognum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_prognum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_prognum)) = value;
			}
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x06007F9F RID: 32671 RVA: 0x002A6148 File Offset: 0x002A4348
		// (set) Token: 0x06007FA0 RID: 32672 RVA: 0x002A617C File Offset: 0x002A437C
		public unsafe HiPreset preset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_preset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiPreset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_preset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x06007FA1 RID: 32673 RVA: 0x002A61A4 File Offset: 0x002A43A4
		// (set) Token: 0x06007FA2 RID: 32674 RVA: 0x002A61D8 File Offset: 0x002A43D8
		public unsafe MidiSynth synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_synth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_synth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700190B RID: 6411
		// (get) Token: 0x06007FA3 RID: 32675 RVA: 0x002A6200 File Offset: 0x002A4400
		// (set) Token: 0x06007FA4 RID: 32676 RVA: 0x002A6228 File Offset: 0x002A4428
		public unsafe short key_pressure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_key_pressure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_key_pressure)) = value;
			}
		}

		// Token: 0x1700190C RID: 6412
		// (get) Token: 0x06007FA5 RID: 32677 RVA: 0x002A624C File Offset: 0x002A444C
		// (set) Token: 0x06007FA6 RID: 32678 RVA: 0x002A6274 File Offset: 0x002A4474
		public unsafe short channel_pressure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_channel_pressure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_channel_pressure)) = value;
			}
		}

		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x06007FA7 RID: 32679 RVA: 0x002A6298 File Offset: 0x002A4498
		// (set) Token: 0x06007FA8 RID: 32680 RVA: 0x002A62C0 File Offset: 0x002A44C0
		public unsafe short pitch_bend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_pitch_bend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_pitch_bend)) = value;
			}
		}

		// Token: 0x1700190E RID: 6414
		// (get) Token: 0x06007FA9 RID: 32681 RVA: 0x002A62E4 File Offset: 0x002A44E4
		// (set) Token: 0x06007FAA RID: 32682 RVA: 0x002A630C File Offset: 0x002A450C
		public unsafe short pitch_wheel_sensitivity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_pitch_wheel_sensitivity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_pitch_wheel_sensitivity)) = value;
			}
		}

		// Token: 0x1700190F RID: 6415
		// (get) Token: 0x06007FAB RID: 32683 RVA: 0x002A6330 File Offset: 0x002A4530
		// (set) Token: 0x06007FAC RID: 32684 RVA: 0x002A6364 File Offset: 0x002A4564
		public unsafe Il2CppStructArray<short> cc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_cc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<short>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_cc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x06007FAD RID: 32685 RVA: 0x002A638C File Offset: 0x002A458C
		// (set) Token: 0x06007FAE RID: 32686 RVA: 0x002A63C0 File Offset: 0x002A45C0
		public unsafe fluid_tuning tuning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_tuning);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_tuning>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_tuning), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x06007FAF RID: 32687 RVA: 0x002A63E8 File Offset: 0x002A45E8
		// (set) Token: 0x06007FB0 RID: 32688 RVA: 0x002A641C File Offset: 0x002A461C
		public unsafe Il2CppStructArray<double> gens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_gens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_gens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x06007FB1 RID: 32689 RVA: 0x002A6444 File Offset: 0x002A4644
		// (set) Token: 0x06007FB2 RID: 32690 RVA: 0x002A6478 File Offset: 0x002A4678
		public unsafe Il2CppStructArray<bool> gen_abs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_gen_abs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_gen_abs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x06007FB3 RID: 32691 RVA: 0x002A64A0 File Offset: 0x002A46A0
		// (set) Token: 0x06007FB4 RID: 32692 RVA: 0x002A64D4 File Offset: 0x002A46D4
		public unsafe mptk_channel mptkChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_mptkChannel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<mptk_channel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_channel.NativeFieldInfoPtr_mptkChannel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04006729 RID: 26409
		private static readonly IntPtr NativeFieldInfoPtr_channum;

		// Token: 0x0400672A RID: 26410
		private static readonly IntPtr NativeFieldInfoPtr_banknum;

		// Token: 0x0400672B RID: 26411
		private static readonly IntPtr NativeFieldInfoPtr_prognum;

		// Token: 0x0400672C RID: 26412
		private static readonly IntPtr NativeFieldInfoPtr_preset;

		// Token: 0x0400672D RID: 26413
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x0400672E RID: 26414
		private static readonly IntPtr NativeFieldInfoPtr_key_pressure;

		// Token: 0x0400672F RID: 26415
		private static readonly IntPtr NativeFieldInfoPtr_channel_pressure;

		// Token: 0x04006730 RID: 26416
		private static readonly IntPtr NativeFieldInfoPtr_pitch_bend;

		// Token: 0x04006731 RID: 26417
		private static readonly IntPtr NativeFieldInfoPtr_pitch_wheel_sensitivity;

		// Token: 0x04006732 RID: 26418
		private static readonly IntPtr NativeFieldInfoPtr_cc;

		// Token: 0x04006733 RID: 26419
		private static readonly IntPtr NativeFieldInfoPtr_tuning;

		// Token: 0x04006734 RID: 26420
		private static readonly IntPtr NativeFieldInfoPtr_gens;

		// Token: 0x04006735 RID: 26421
		private static readonly IntPtr NativeFieldInfoPtr_gen_abs;

		// Token: 0x04006736 RID: 26422
		private static readonly IntPtr NativeFieldInfoPtr_mptkChannel;

		// Token: 0x04006737 RID: 26423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04006738 RID: 26424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_Int32_0;

		// Token: 0x04006739 RID: 26425
		private static readonly IntPtr NativeMethodInfoPtr_fluid_channel_init_Private_Void_0;

		// Token: 0x0400673A RID: 26426
		private static readonly IntPtr NativeMethodInfoPtr_fluid_channel_init_ctrl_Private_Void_0;

		// Token: 0x0400673B RID: 26427
		private static readonly IntPtr NativeMethodInfoPtr_fluid_channel_cc_Public_Void_MPTKController_Int32_0;

		// Token: 0x0400673C RID: 26428
		private static readonly IntPtr NativeMethodInfoPtr_fluid_channel_pitch_bend_Public_Void_Int32_0;
	}
}
