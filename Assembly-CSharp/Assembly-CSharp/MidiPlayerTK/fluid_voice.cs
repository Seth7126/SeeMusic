using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000386 RID: 902
	public class fluid_voice : Object
	{
		// Token: 0x06009EEB RID: 40683 RVA: 0x00349190 File Offset: 0x00347390
		[CallerCount(0)]
		public unsafe static long TicksToMilli(long ticks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_TicksToMilli_Public_Static_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06009EEC RID: 40684 RVA: 0x003491E4 File Offset: 0x003473E4
		[CallerCount(0)]
		public unsafe static float TicksToMilliF(long ticks)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_TicksToMilliF_Public_Static_Single_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06009EED RID: 40685 RVA: 0x00349238 File Offset: 0x00347438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364269, RefRangeEnd = 364270, XrefRangeStart = 364186, XrefRangeEnd = 364269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe fluid_voice(MidiSynth psynth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(psynth);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009EEE RID: 40686 RVA: 0x0034929C File Offset: 0x0034749C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364270, XrefRangeEnd = 364274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_init(mptk_channel mchannel, fluid_channel pchannel, int pkey, int pvel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mchannel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pchannel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pkey;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pvel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_init_Public_Void_mptk_channel_fluid_channel_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EEF RID: 40687 RVA: 0x00349334 File Offset: 0x00347534
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 364294, RefRangeEnd = 364296, XrefRangeStart = 364274, XrefRangeEnd = 364294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_add_mod(HiMod pmod, fluid_voice_addorover_mod mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pmod);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_add_mod_Public_Void_HiMod_fluid_voice_addorover_mod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EF0 RID: 40688 RVA: 0x003493A0 File Offset: 0x003475A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364354, RefRangeEnd = 364355, XrefRangeStart = 364296, XrefRangeEnd = 364354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_start(MPTKEvent note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(note);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_start_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009EF1 RID: 40689 RVA: 0x003493FC File Offset: 0x003475FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364392, RefRangeEnd = 364393, XrefRangeStart = 364355, XrefRangeEnd = 364392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_calculate_runtime_synthesis_parameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_calculate_runtime_synthesis_parameters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EF2 RID: 40690 RVA: 0x00349440 File Offset: 0x00347640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364409, RefRangeEnd = 364410, XrefRangeStart = 364393, XrefRangeEnd = 364409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float fluid_voice_get_lower_boundary_for_attenuation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_get_lower_boundary_for_attenuation_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06009EF3 RID: 40691 RVA: 0x00349490 File Offset: 0x00347690
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 364615, RefRangeEnd = 364623, XrefRangeStart = 364410, XrefRangeEnd = 364615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_update_param(int igen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref igen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_update_param_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009EF4 RID: 40692 RVA: 0x003494E4 File Offset: 0x003476E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 364624, RefRangeEnd = 364629, XrefRangeStart = 364623, XrefRangeEnd = 364624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CalculateGeneratorValue(int igen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref igen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_CalculateGeneratorValue_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06009EF5 RID: 40693 RVA: 0x00349548 File Offset: 0x00347748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364629, XrefRangeEnd = 364631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint calculate_hold_decay_buffers(int gen_base, int gen_key2base, bool is_decay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gen_base;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gen_key2base;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref is_decay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_calculate_hold_decay_buffers_Private_UInt32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06009EF6 RID: 40694 RVA: 0x003495D0 File Offset: 0x003477D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364631, XrefRangeEnd = 364635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float calculate_hold_decay_ms(int gen_base, int gen_key2base, bool is_decay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gen_base;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gen_key2base;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref is_decay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_calculate_hold_decay_ms_Private_Single_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06009EF7 RID: 40695 RVA: 0x00349658 File Offset: 0x00347858
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364679, RefRangeEnd = 364680, XrefRangeStart = 364635, XrefRangeEnd = 364679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_modulate(int cc, int ctrl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ctrl;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_modulate_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EF8 RID: 40696 RVA: 0x003496C0 File Offset: 0x003478C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364707, RefRangeEnd = 364708, XrefRangeStart = 364680, XrefRangeEnd = 364707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_modulate_all()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_modulate_all_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EF9 RID: 40697 RVA: 0x00349704 File Offset: 0x00347904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364712, RefRangeEnd = 364713, XrefRangeStart = 364708, XrefRangeEnd = 364712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_check_sample_sanity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_check_sample_sanity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EFA RID: 40698 RVA: 0x00349748 File Offset: 0x00347948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364794, RefRangeEnd = 364795, XrefRangeStart = 364713, XrefRangeEnd = 364794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int fluid_voice_write(long onAudioFilterTicks, Il2CppStructArray<float> dsp_left_buf, Il2CppStructArray<float> dsp_right_buf, Il2CppStructArray<float> dsp_reverb_buf, Il2CppStructArray<float> dsp_chorus_buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onAudioFilterTicks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_left_buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_right_buf);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_reverb_buf);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_chorus_buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_write_Public_Int32_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06009EFB RID: 40699 RVA: 0x0034980C File Offset: 0x00347A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364795, XrefRangeEnd = 364796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_effects(int count, Il2CppStructArray<float> dsp_left_buf, Il2CppStructArray<float> dsp_right_buf, Il2CppStructArray<float> dsp_reverb_buf, Il2CppStructArray<float> dsp_chorus_buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_left_buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_right_buf);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_reverb_buf);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_chorus_buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_effects_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009EFC RID: 40700 RVA: 0x003498C0 File Offset: 0x00347AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364796, XrefRangeEnd = 364801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
		}

		// Token: 0x06009EFD RID: 40701 RVA: 0x00349918 File Offset: 0x00347B18
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 364804, RefRangeEnd = 364817, XrefRangeStart = 364801, XrefRangeEnd = 364804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_noteoff(bool force = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref force;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_noteoff_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009EFE RID: 40702 RVA: 0x0034996C File Offset: 0x00347B6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364826, RefRangeEnd = 364827, XrefRangeStart = 364817, XrefRangeEnd = 364826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int fluid_voice_kill_excl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_kill_excl_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06009EFF RID: 40703 RVA: 0x003499BC File Offset: 0x00347BBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 364838, RefRangeEnd = 364840, XrefRangeStart = 364827, XrefRangeEnd = 364838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_voice_off()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_fluid_voice_off_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009F00 RID: 40704 RVA: 0x00349A00 File Offset: 0x00347C00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 364875, RefRangeEnd = 364877, XrefRangeStart = 364840, XrefRangeEnd = 364875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugKillByExclusive(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugKillByExclusive_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F01 RID: 40705 RVA: 0x00349A5C File Offset: 0x00347C5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364910, RefRangeEnd = 364911, XrefRangeStart = 364877, XrefRangeEnd = 364910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugSynth(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugSynth_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F02 RID: 40706 RVA: 0x00349AB8 File Offset: 0x00347CB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 364944, RefRangeEnd = 364948, XrefRangeStart = 364911, XrefRangeEnd = 364944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugOverload(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugOverload_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F03 RID: 40707 RVA: 0x00349B14 File Offset: 0x00347D14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 364986, RefRangeEnd = 364987, XrefRangeStart = 364948, XrefRangeEnd = 364986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugVolume(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugVolume_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F04 RID: 40708 RVA: 0x00349B70 File Offset: 0x00347D70
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 365038, RefRangeEnd = 365044, XrefRangeStart = 364987, XrefRangeEnd = 365038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugVolEnv(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugVolEnv_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F05 RID: 40709 RVA: 0x00349BCC File Offset: 0x00347DCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 365091, RefRangeEnd = 365093, XrefRangeStart = 365044, XrefRangeEnd = 365091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugModEnv(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugModEnv_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F06 RID: 40710 RVA: 0x00349C28 File Offset: 0x00347E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365093, XrefRangeEnd = 365139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugLFO(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugLFO_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F07 RID: 40711 RVA: 0x00349C84 File Offset: 0x00347E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365139, XrefRangeEnd = 365188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugVib(string info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_DebugVib_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F08 RID: 40712 RVA: 0x00349CE0 File Offset: 0x00347EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365188, XrefRangeEnd = 365195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitFilter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_InitFilter_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009F09 RID: 40713 RVA: 0x00349D24 File Offset: 0x00347F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 365195, XrefRangeEnd = 365197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalcAndApplyFilter(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_CalcAndApplyFilter_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06009F0A RID: 40714 RVA: 0x00349D78 File Offset: 0x00347F78
		[CallerCount(0)]
		public unsafe void ApplyEffect(int count, Il2CppStructArray<float> dsp_reverb_buf, Il2CppStructArray<float> dsp_chorus_buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_reverb_buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dsp_chorus_buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice.NativeMethodInfoPtr_ApplyEffect_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06009F0B RID: 40715 RVA: 0x00349DFC File Offset: 0x00347FFC
		// Note: this type is marked as 'beforefieldinit'.
		static fluid_voice()
		{
			Il2CppClassPointerStore<fluid_voice>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "fluid_voice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr);
			fluid_voice.NativeFieldInfoPtr_TimeAtStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "TimeAtStart");
			fluid_voice.NativeFieldInfoPtr_TimeFromStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "TimeFromStart");
			fluid_voice.NativeFieldInfoPtr_TimeAtEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "TimeAtEnd");
			fluid_voice.NativeFieldInfoPtr_NewTimeWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "NewTimeWrite");
			fluid_voice.NativeFieldInfoPtr_LastTimeWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "LastTimeWrite");
			fluid_voice.NativeFieldInfoPtr_DeltaTimeWrite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "DeltaTimeWrite");
			fluid_voice.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "ticks");
			fluid_voice.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "synth");
			fluid_voice.NativeFieldInfoPtr_MptkEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "MptkEvent");
			fluid_voice.NativeFieldInfoPtr_IndexActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "IndexActive");
			fluid_voice.NativeFieldInfoPtr_LatenceTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "LatenceTick");
			fluid_voice.NativeFieldInfoPtr_VoiceAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "VoiceAudio");
			fluid_voice.NativeFieldInfoPtr_StartVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "StartVolume");
			fluid_voice.NativeFieldInfoPtr_IsLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "IsLoop");
			fluid_voice.NativeFieldInfoPtr_LastId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "LastId");
			fluid_voice.NativeFieldInfoPtr_IdVoice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "IdVoice");
			fluid_voice.NativeFieldInfoPtr_IdSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "IdSession");
			fluid_voice.NativeFieldInfoPtr_DurationTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "DurationTick");
			fluid_voice.NativeFieldInfoPtr_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "Duration");
			fluid_voice.NativeFieldInfoPtr_Nano100ToMilli = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "Nano100ToMilli");
			fluid_voice.NativeFieldInfoPtr_NO_CHANNEL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "NO_CHANNEL");
			fluid_voice.NativeFieldInfoPtr_FLUID_MAX_AUDIBLE_FILTER_FC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_MAX_AUDIBLE_FILTER_FC");
			fluid_voice.NativeFieldInfoPtr_FLUID_MIN_AUDIBLE_FILTER_Q = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_MIN_AUDIBLE_FILTER_Q");
			fluid_voice.NativeFieldInfoPtr_FLUID_NOISE_FLOOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_NOISE_FLOOR");
			fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_MIN_LOOP_SIZE");
			fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_PAD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_MIN_LOOP_PAD");
			fluid_voice.NativeFieldInfoPtr_FLUID_MIN_VOLENVRELEASE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FLUID_MIN_VOLENVRELEASE");
			fluid_voice.NativeFieldInfoPtr_M_PI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "M_PI");
			fluid_voice.NativeFieldInfoPtr_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "status");
			fluid_voice.NativeFieldInfoPtr_chan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "chan");
			fluid_voice.NativeFieldInfoPtr_key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "key");
			fluid_voice.NativeFieldInfoPtr_vel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "vel");
			fluid_voice.NativeFieldInfoPtr_midiChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "midiChannel");
			fluid_voice.NativeFieldInfoPtr_mptkChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "mptkChannel");
			fluid_voice.NativeFieldInfoPtr_gens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "gens");
			fluid_voice.NativeFieldInfoPtr_mods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "mods");
			fluid_voice.NativeFieldInfoPtr_mod_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "mod_count");
			fluid_voice.NativeFieldInfoPtr_has_looped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "has_looped");
			fluid_voice.NativeFieldInfoPtr_sample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "sample");
			fluid_voice.NativeFieldInfoPtr_check_sample_sanity_flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "check_sample_sanity_flag");
			fluid_voice.NativeFieldInfoPtr_output_rate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "output_rate");
			fluid_voice.NativeFieldInfoPtr_FluidTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "FluidTicks");
			fluid_voice.NativeFieldInfoPtr_amp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp");
			fluid_voice.NativeFieldInfoPtr_phase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "phase");
			fluid_voice.NativeFieldInfoPtr_phase_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "phase_incr");
			fluid_voice.NativeFieldInfoPtr_amp_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp_incr");
			fluid_voice.NativeFieldInfoPtr_dsp_buf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "dsp_buf");
			fluid_voice.NativeFieldInfoPtr_pitch_update = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "pitch_update");
			fluid_voice.NativeFieldInfoPtr_attenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "attenuation");
			fluid_voice.NativeFieldInfoPtr_min_attenuation_cB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "min_attenuation_cB");
			fluid_voice.NativeFieldInfoPtr_root_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "root_pitch");
			fluid_voice.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "start");
			fluid_voice.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "end");
			fluid_voice.NativeFieldInfoPtr_loopstart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "loopstart");
			fluid_voice.NativeFieldInfoPtr_loopend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "loopend");
			fluid_voice.NativeFieldInfoPtr_volenv_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "volenv_data");
			fluid_voice.NativeFieldInfoPtr_volenv_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "volenv_count");
			fluid_voice.NativeFieldInfoPtr_volenv_section = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "volenv_section");
			fluid_voice.NativeFieldInfoPtr_volenv_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "volenv_val");
			fluid_voice.NativeFieldInfoPtr_modenv_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_data");
			fluid_voice.NativeFieldInfoPtr_modenv_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_count");
			fluid_voice.NativeFieldInfoPtr_modenv_section = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_section");
			fluid_voice.NativeFieldInfoPtr_modenv_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_val");
			fluid_voice.NativeFieldInfoPtr_modenv_to_fc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_to_fc");
			fluid_voice.NativeFieldInfoPtr_modenv_to_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modenv_to_pitch");
			fluid_voice.NativeFieldInfoPtr_modlfo_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_val");
			fluid_voice.NativeFieldInfoPtr_modlfo_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_delay");
			fluid_voice.NativeFieldInfoPtr_modlfo_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_incr");
			fluid_voice.NativeFieldInfoPtr_modlfo_to_fc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_to_fc");
			fluid_voice.NativeFieldInfoPtr_modlfo_to_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_to_pitch");
			fluid_voice.NativeFieldInfoPtr_modlfo_to_vol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "modlfo_to_vol");
			fluid_voice.NativeFieldInfoPtr_viblfo_val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "viblfo_val");
			fluid_voice.NativeFieldInfoPtr_viblfo_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "viblfo_delay");
			fluid_voice.NativeFieldInfoPtr_viblfo_incr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "viblfo_incr");
			fluid_voice.NativeFieldInfoPtr_viblfo_to_pitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "viblfo_to_pitch");
			fluid_voice.NativeFieldInfoPtr_pan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "pan");
			fluid_voice.NativeFieldInfoPtr_amp_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp_left");
			fluid_voice.NativeFieldInfoPtr_amp_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp_right");
			fluid_voice.NativeFieldInfoPtr_list_of_generators_to_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "list_of_generators_to_initialize");
			fluid_voice.NativeFieldInfoPtr_list_of_weakgenerators_to_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "list_of_weakgenerators_to_initialize");
			fluid_voice.NativeFieldInfoPtr__ratioHalfTone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "_ratioHalfTone");
			fluid_voice.NativeFieldInfoPtr_weakDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "weakDevice");
			fluid_voice.NativeFieldInfoPtr_q_dB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "q_dB");
			fluid_voice.NativeFieldInfoPtr_fres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "fres");
			fluid_voice.NativeFieldInfoPtr_reverb_send = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "reverb_send");
			fluid_voice.NativeFieldInfoPtr_amp_reverb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp_reverb");
			fluid_voice.NativeFieldInfoPtr_chorus_send = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "chorus_send");
			fluid_voice.NativeFieldInfoPtr_amp_chorus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "amp_chorus");
			fluid_voice.NativeFieldInfoPtr_resonant_filter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "resonant_filter");
			fluid_voice.NativeMethodInfoPtr_TicksToMilli_Public_Static_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688132);
			fluid_voice.NativeMethodInfoPtr_TicksToMilliF_Public_Static_Single_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688133);
			fluid_voice.NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688134);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_init_Public_Void_mptk_channel_fluid_channel_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688135);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_add_mod_Public_Void_HiMod_fluid_voice_addorover_mod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688136);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_start_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688137);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_calculate_runtime_synthesis_parameters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688138);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_get_lower_boundary_for_attenuation_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688139);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_update_param_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688140);
			fluid_voice.NativeMethodInfoPtr_CalculateGeneratorValue_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688141);
			fluid_voice.NativeMethodInfoPtr_calculate_hold_decay_buffers_Private_UInt32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688142);
			fluid_voice.NativeMethodInfoPtr_calculate_hold_decay_ms_Private_Single_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688143);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_modulate_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688144);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_modulate_all_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688145);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_check_sample_sanity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688146);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_write_Public_Int32_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688147);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_effects_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688148);
			fluid_voice.NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688149);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_noteoff_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688150);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_kill_excl_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688151);
			fluid_voice.NativeMethodInfoPtr_fluid_voice_off_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688152);
			fluid_voice.NativeMethodInfoPtr_DebugKillByExclusive_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688153);
			fluid_voice.NativeMethodInfoPtr_DebugSynth_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688154);
			fluid_voice.NativeMethodInfoPtr_DebugOverload_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688155);
			fluid_voice.NativeMethodInfoPtr_DebugVolume_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688156);
			fluid_voice.NativeMethodInfoPtr_DebugVolEnv_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688157);
			fluid_voice.NativeMethodInfoPtr_DebugModEnv_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688158);
			fluid_voice.NativeMethodInfoPtr_DebugLFO_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688159);
			fluid_voice.NativeMethodInfoPtr_DebugVib_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688160);
			fluid_voice.NativeMethodInfoPtr_InitFilter_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688161);
			fluid_voice.NativeMethodInfoPtr_CalcAndApplyFilter_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688162);
			fluid_voice.NativeMethodInfoPtr_ApplyEffect_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, 100688163);
		}

		// Token: 0x06009F0C RID: 40716 RVA: 0x00003C40 File Offset: 0x00001E40
		public fluid_voice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001F65 RID: 8037
		// (get) Token: 0x06009F0D RID: 40717 RVA: 0x0034A7A0 File Offset: 0x003489A0
		// (set) Token: 0x06009F0E RID: 40718 RVA: 0x0034A7C8 File Offset: 0x003489C8
		public unsafe long TimeAtStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeAtStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeAtStart)) = value;
			}
		}

		// Token: 0x17001F66 RID: 8038
		// (get) Token: 0x06009F0F RID: 40719 RVA: 0x0034A7EC File Offset: 0x003489EC
		// (set) Token: 0x06009F10 RID: 40720 RVA: 0x0034A814 File Offset: 0x00348A14
		public unsafe long TimeFromStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeFromStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeFromStart)) = value;
			}
		}

		// Token: 0x17001F67 RID: 8039
		// (get) Token: 0x06009F11 RID: 40721 RVA: 0x0034A838 File Offset: 0x00348A38
		// (set) Token: 0x06009F12 RID: 40722 RVA: 0x0034A860 File Offset: 0x00348A60
		public unsafe long TimeAtEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeAtEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_TimeAtEnd)) = value;
			}
		}

		// Token: 0x17001F68 RID: 8040
		// (get) Token: 0x06009F13 RID: 40723 RVA: 0x0034A884 File Offset: 0x00348A84
		// (set) Token: 0x06009F14 RID: 40724 RVA: 0x0034A8AC File Offset: 0x00348AAC
		public unsafe long NewTimeWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_NewTimeWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_NewTimeWrite)) = value;
			}
		}

		// Token: 0x17001F69 RID: 8041
		// (get) Token: 0x06009F15 RID: 40725 RVA: 0x0034A8D0 File Offset: 0x00348AD0
		// (set) Token: 0x06009F16 RID: 40726 RVA: 0x0034A8F8 File Offset: 0x00348AF8
		public unsafe long LastTimeWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_LastTimeWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_LastTimeWrite)) = value;
			}
		}

		// Token: 0x17001F6A RID: 8042
		// (get) Token: 0x06009F17 RID: 40727 RVA: 0x0034A91C File Offset: 0x00348B1C
		// (set) Token: 0x06009F18 RID: 40728 RVA: 0x0034A944 File Offset: 0x00348B44
		public unsafe long DeltaTimeWrite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_DeltaTimeWrite);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_DeltaTimeWrite)) = value;
			}
		}

		// Token: 0x17001F6B RID: 8043
		// (get) Token: 0x06009F19 RID: 40729 RVA: 0x0034A968 File Offset: 0x00348B68
		// (set) Token: 0x06009F1A RID: 40730 RVA: 0x0034A990 File Offset: 0x00348B90
		public unsafe long ticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_ticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_ticks)) = value;
			}
		}

		// Token: 0x17001F6C RID: 8044
		// (get) Token: 0x06009F1B RID: 40731 RVA: 0x0034A9B4 File Offset: 0x00348BB4
		// (set) Token: 0x06009F1C RID: 40732 RVA: 0x0034A9E8 File Offset: 0x00348BE8
		public unsafe MidiSynth synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_synth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSynth>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_synth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6D RID: 8045
		// (get) Token: 0x06009F1D RID: 40733 RVA: 0x0034AA10 File Offset: 0x00348C10
		// (set) Token: 0x06009F1E RID: 40734 RVA: 0x0034AA44 File Offset: 0x00348C44
		public unsafe MPTKEvent MptkEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_MptkEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_MptkEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F6E RID: 8046
		// (get) Token: 0x06009F1F RID: 40735 RVA: 0x0034AA6C File Offset: 0x00348C6C
		// (set) Token: 0x06009F20 RID: 40736 RVA: 0x0034AA94 File Offset: 0x00348C94
		public unsafe int IndexActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IndexActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IndexActive)) = value;
			}
		}

		// Token: 0x17001F6F RID: 8047
		// (get) Token: 0x06009F21 RID: 40737 RVA: 0x0034AAB8 File Offset: 0x00348CB8
		// (set) Token: 0x06009F22 RID: 40738 RVA: 0x0034AAE0 File Offset: 0x00348CE0
		public unsafe long LatenceTick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_LatenceTick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_LatenceTick)) = value;
			}
		}

		// Token: 0x17001F70 RID: 8048
		// (get) Token: 0x06009F23 RID: 40739 RVA: 0x0034AB04 File Offset: 0x00348D04
		// (set) Token: 0x06009F24 RID: 40740 RVA: 0x0034AB38 File Offset: 0x00348D38
		public unsafe VoiceAudioSource VoiceAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_VoiceAudio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceAudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_VoiceAudio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F71 RID: 8049
		// (get) Token: 0x06009F25 RID: 40741 RVA: 0x0034AB60 File Offset: 0x00348D60
		// (set) Token: 0x06009F26 RID: 40742 RVA: 0x0034AB88 File Offset: 0x00348D88
		public unsafe float StartVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_StartVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_StartVolume)) = value;
			}
		}

		// Token: 0x17001F72 RID: 8050
		// (get) Token: 0x06009F27 RID: 40743 RVA: 0x0034ABAC File Offset: 0x00348DAC
		// (set) Token: 0x06009F28 RID: 40744 RVA: 0x0034ABD4 File Offset: 0x00348DD4
		public unsafe bool IsLoop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IsLoop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IsLoop)) = value;
			}
		}

		// Token: 0x17001F73 RID: 8051
		// (get) Token: 0x06009F29 RID: 40745 RVA: 0x0034ABF8 File Offset: 0x00348DF8
		// (set) Token: 0x06009F2A RID: 40746 RVA: 0x0034AC16 File Offset: 0x00348E16
		public unsafe static int LastId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_LastId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_LastId, (void*)(&value));
			}
		}

		// Token: 0x17001F74 RID: 8052
		// (get) Token: 0x06009F2B RID: 40747 RVA: 0x0034AC28 File Offset: 0x00348E28
		// (set) Token: 0x06009F2C RID: 40748 RVA: 0x0034AC50 File Offset: 0x00348E50
		public unsafe int IdVoice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IdVoice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IdVoice)) = value;
			}
		}

		// Token: 0x17001F75 RID: 8053
		// (get) Token: 0x06009F2D RID: 40749 RVA: 0x0034AC74 File Offset: 0x00348E74
		// (set) Token: 0x06009F2E RID: 40750 RVA: 0x0034AC9C File Offset: 0x00348E9C
		public unsafe int IdSession
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IdSession);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_IdSession)) = value;
			}
		}

		// Token: 0x17001F76 RID: 8054
		// (get) Token: 0x06009F2F RID: 40751 RVA: 0x0034ACC0 File Offset: 0x00348EC0
		// (set) Token: 0x06009F30 RID: 40752 RVA: 0x0034ACE8 File Offset: 0x00348EE8
		public unsafe long DurationTick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_DurationTick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_DurationTick)) = value;
			}
		}

		// Token: 0x17001F77 RID: 8055
		// (get) Token: 0x06009F31 RID: 40753 RVA: 0x0034AD0C File Offset: 0x00348F0C
		// (set) Token: 0x06009F32 RID: 40754 RVA: 0x0034AD34 File Offset: 0x00348F34
		public unsafe long Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_Duration)) = value;
			}
		}

		// Token: 0x17001F78 RID: 8056
		// (get) Token: 0x06009F33 RID: 40755 RVA: 0x0034AD58 File Offset: 0x00348F58
		// (set) Token: 0x06009F34 RID: 40756 RVA: 0x0034AD76 File Offset: 0x00348F76
		public unsafe static uint Nano100ToMilli
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_Nano100ToMilli, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_Nano100ToMilli, (void*)(&value));
			}
		}

		// Token: 0x17001F79 RID: 8057
		// (get) Token: 0x06009F35 RID: 40757 RVA: 0x0034AD88 File Offset: 0x00348F88
		// (set) Token: 0x06009F36 RID: 40758 RVA: 0x0034ADA6 File Offset: 0x00348FA6
		public unsafe static int NO_CHANNEL
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_NO_CHANNEL, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_NO_CHANNEL, (void*)(&value));
			}
		}

		// Token: 0x17001F7A RID: 8058
		// (get) Token: 0x06009F37 RID: 40759 RVA: 0x0034ADB8 File Offset: 0x00348FB8
		// (set) Token: 0x06009F38 RID: 40760 RVA: 0x0034ADD6 File Offset: 0x00348FD6
		public unsafe static float FLUID_MAX_AUDIBLE_FILTER_FC
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_MAX_AUDIBLE_FILTER_FC, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_MAX_AUDIBLE_FILTER_FC, (void*)(&value));
			}
		}

		// Token: 0x17001F7B RID: 8059
		// (get) Token: 0x06009F39 RID: 40761 RVA: 0x0034ADE8 File Offset: 0x00348FE8
		// (set) Token: 0x06009F3A RID: 40762 RVA: 0x0034AE06 File Offset: 0x00349006
		public unsafe static float FLUID_MIN_AUDIBLE_FILTER_Q
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_AUDIBLE_FILTER_Q, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_AUDIBLE_FILTER_Q, (void*)(&value));
			}
		}

		// Token: 0x17001F7C RID: 8060
		// (get) Token: 0x06009F3B RID: 40763 RVA: 0x0034AE18 File Offset: 0x00349018
		// (set) Token: 0x06009F3C RID: 40764 RVA: 0x0034AE36 File Offset: 0x00349036
		public unsafe static float FLUID_NOISE_FLOOR
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_NOISE_FLOOR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_NOISE_FLOOR, (void*)(&value));
			}
		}

		// Token: 0x17001F7D RID: 8061
		// (get) Token: 0x06009F3D RID: 40765 RVA: 0x0034AE48 File Offset: 0x00349048
		// (set) Token: 0x06009F3E RID: 40766 RVA: 0x0034AE66 File Offset: 0x00349066
		public unsafe static int FLUID_MIN_LOOP_SIZE
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_SIZE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x06009F3F RID: 40767 RVA: 0x0034AE78 File Offset: 0x00349078
		// (set) Token: 0x06009F40 RID: 40768 RVA: 0x0034AE96 File Offset: 0x00349096
		public unsafe static int FLUID_MIN_LOOP_PAD
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_PAD, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_LOOP_PAD, (void*)(&value));
			}
		}

		// Token: 0x17001F7F RID: 8063
		// (get) Token: 0x06009F41 RID: 40769 RVA: 0x0034AEA8 File Offset: 0x003490A8
		// (set) Token: 0x06009F42 RID: 40770 RVA: 0x0034AEC6 File Offset: 0x003490C6
		public unsafe static float FLUID_MIN_VOLENVRELEASE
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_VOLENVRELEASE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_FLUID_MIN_VOLENVRELEASE, (void*)(&value));
			}
		}

		// Token: 0x17001F80 RID: 8064
		// (get) Token: 0x06009F43 RID: 40771 RVA: 0x0034AED8 File Offset: 0x003490D8
		// (set) Token: 0x06009F44 RID: 40772 RVA: 0x0034AEF6 File Offset: 0x003490F6
		public unsafe static float M_PI
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_M_PI, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_M_PI, (void*)(&value));
			}
		}

		// Token: 0x17001F81 RID: 8065
		// (get) Token: 0x06009F45 RID: 40773 RVA: 0x0034AF08 File Offset: 0x00349108
		// (set) Token: 0x06009F46 RID: 40774 RVA: 0x0034AF30 File Offset: 0x00349130
		public unsafe fluid_voice_status status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_status);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_status)) = value;
			}
		}

		// Token: 0x17001F82 RID: 8066
		// (get) Token: 0x06009F47 RID: 40775 RVA: 0x0034AF54 File Offset: 0x00349154
		// (set) Token: 0x06009F48 RID: 40776 RVA: 0x0034AF7C File Offset: 0x0034917C
		public unsafe int chan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_chan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_chan)) = value;
			}
		}

		// Token: 0x17001F83 RID: 8067
		// (get) Token: 0x06009F49 RID: 40777 RVA: 0x0034AFA0 File Offset: 0x003491A0
		// (set) Token: 0x06009F4A RID: 40778 RVA: 0x0034AFC8 File Offset: 0x003491C8
		public unsafe int key
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_key);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_key)) = value;
			}
		}

		// Token: 0x17001F84 RID: 8068
		// (get) Token: 0x06009F4B RID: 40779 RVA: 0x0034AFEC File Offset: 0x003491EC
		// (set) Token: 0x06009F4C RID: 40780 RVA: 0x0034B014 File Offset: 0x00349214
		public unsafe int vel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_vel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_vel)) = value;
			}
		}

		// Token: 0x17001F85 RID: 8069
		// (get) Token: 0x06009F4D RID: 40781 RVA: 0x0034B038 File Offset: 0x00349238
		// (set) Token: 0x06009F4E RID: 40782 RVA: 0x0034B06C File Offset: 0x0034926C
		public unsafe fluid_channel midiChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_midiChannel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_channel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_midiChannel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F86 RID: 8070
		// (get) Token: 0x06009F4F RID: 40783 RVA: 0x0034B094 File Offset: 0x00349294
		// (set) Token: 0x06009F50 RID: 40784 RVA: 0x0034B0C8 File Offset: 0x003492C8
		public unsafe mptk_channel mptkChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mptkChannel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<mptk_channel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mptkChannel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F87 RID: 8071
		// (get) Token: 0x06009F51 RID: 40785 RVA: 0x0034B0F0 File Offset: 0x003492F0
		// (set) Token: 0x06009F52 RID: 40786 RVA: 0x0034B124 File Offset: 0x00349324
		public unsafe Il2CppReferenceArray<HiGen> gens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_gens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiGen>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_gens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F88 RID: 8072
		// (get) Token: 0x06009F53 RID: 40787 RVA: 0x0034B14C File Offset: 0x0034934C
		// (set) Token: 0x06009F54 RID: 40788 RVA: 0x0034B180 File Offset: 0x00349380
		public unsafe List<HiMod> mods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<HiMod>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F89 RID: 8073
		// (get) Token: 0x06009F55 RID: 40789 RVA: 0x0034B1A8 File Offset: 0x003493A8
		// (set) Token: 0x06009F56 RID: 40790 RVA: 0x0034B1D0 File Offset: 0x003493D0
		public unsafe int mod_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mod_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_mod_count)) = value;
			}
		}

		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x06009F57 RID: 40791 RVA: 0x0034B1F4 File Offset: 0x003493F4
		// (set) Token: 0x06009F58 RID: 40792 RVA: 0x0034B21C File Offset: 0x0034941C
		public unsafe bool has_looped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_has_looped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_has_looped)) = value;
			}
		}

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x06009F59 RID: 40793 RVA: 0x0034B240 File Offset: 0x00349440
		// (set) Token: 0x06009F5A RID: 40794 RVA: 0x0034B274 File Offset: 0x00349474
		public unsafe HiSample sample
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_sample);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiSample>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_sample), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x06009F5B RID: 40795 RVA: 0x0034B29C File Offset: 0x0034949C
		// (set) Token: 0x06009F5C RID: 40796 RVA: 0x0034B2C4 File Offset: 0x003494C4
		public unsafe int check_sample_sanity_flag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_check_sample_sanity_flag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_check_sample_sanity_flag)) = value;
			}
		}

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x06009F5D RID: 40797 RVA: 0x0034B2E8 File Offset: 0x003494E8
		// (set) Token: 0x06009F5E RID: 40798 RVA: 0x0034B310 File Offset: 0x00349510
		public unsafe float output_rate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_output_rate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_output_rate)) = value;
			}
		}

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x06009F5F RID: 40799 RVA: 0x0034B334 File Offset: 0x00349534
		// (set) Token: 0x06009F60 RID: 40800 RVA: 0x0034B35C File Offset: 0x0034955C
		public unsafe uint FluidTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_FluidTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_FluidTicks)) = value;
			}
		}

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x06009F61 RID: 40801 RVA: 0x0034B380 File Offset: 0x00349580
		// (set) Token: 0x06009F62 RID: 40802 RVA: 0x0034B3A8 File Offset: 0x003495A8
		public unsafe float amp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp)) = value;
			}
		}

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x06009F63 RID: 40803 RVA: 0x0034B3CC File Offset: 0x003495CC
		// (set) Token: 0x06009F64 RID: 40804 RVA: 0x0034B3F4 File Offset: 0x003495F4
		public unsafe ulong phase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_phase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_phase)) = value;
			}
		}

		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x06009F65 RID: 40805 RVA: 0x0034B418 File Offset: 0x00349618
		// (set) Token: 0x06009F66 RID: 40806 RVA: 0x0034B440 File Offset: 0x00349640
		public unsafe float phase_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_phase_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_phase_incr)) = value;
			}
		}

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x06009F67 RID: 40807 RVA: 0x0034B464 File Offset: 0x00349664
		// (set) Token: 0x06009F68 RID: 40808 RVA: 0x0034B48C File Offset: 0x0034968C
		public unsafe float amp_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_incr)) = value;
			}
		}

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x06009F69 RID: 40809 RVA: 0x0034B4B0 File Offset: 0x003496B0
		// (set) Token: 0x06009F6A RID: 40810 RVA: 0x0034B4E4 File Offset: 0x003496E4
		public unsafe Il2CppStructArray<float> dsp_buf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_dsp_buf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_dsp_buf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F94 RID: 8084
		// (get) Token: 0x06009F6B RID: 40811 RVA: 0x0034B50C File Offset: 0x0034970C
		// (set) Token: 0x06009F6C RID: 40812 RVA: 0x0034B534 File Offset: 0x00349734
		public unsafe float pitch_update
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_pitch_update);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_pitch_update)) = value;
			}
		}

		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x06009F6D RID: 40813 RVA: 0x0034B558 File Offset: 0x00349758
		// (set) Token: 0x06009F6E RID: 40814 RVA: 0x0034B580 File Offset: 0x00349780
		public unsafe float attenuation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_attenuation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_attenuation)) = value;
			}
		}

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x06009F6F RID: 40815 RVA: 0x0034B5A4 File Offset: 0x003497A4
		// (set) Token: 0x06009F70 RID: 40816 RVA: 0x0034B5CC File Offset: 0x003497CC
		public unsafe float min_attenuation_cB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_min_attenuation_cB);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_min_attenuation_cB)) = value;
			}
		}

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x06009F71 RID: 40817 RVA: 0x0034B5F0 File Offset: 0x003497F0
		// (set) Token: 0x06009F72 RID: 40818 RVA: 0x0034B618 File Offset: 0x00349818
		public unsafe float root_pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_root_pitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_root_pitch)) = value;
			}
		}

		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x06009F73 RID: 40819 RVA: 0x0034B63C File Offset: 0x0034983C
		// (set) Token: 0x06009F74 RID: 40820 RVA: 0x0034B664 File Offset: 0x00349864
		public unsafe int start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x06009F75 RID: 40821 RVA: 0x0034B688 File Offset: 0x00349888
		// (set) Token: 0x06009F76 RID: 40822 RVA: 0x0034B6B0 File Offset: 0x003498B0
		public unsafe int end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x06009F77 RID: 40823 RVA: 0x0034B6D4 File Offset: 0x003498D4
		// (set) Token: 0x06009F78 RID: 40824 RVA: 0x0034B6FC File Offset: 0x003498FC
		public unsafe int loopstart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_loopstart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_loopstart)) = value;
			}
		}

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x06009F79 RID: 40825 RVA: 0x0034B720 File Offset: 0x00349920
		// (set) Token: 0x06009F7A RID: 40826 RVA: 0x0034B748 File Offset: 0x00349948
		public unsafe int loopend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_loopend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_loopend)) = value;
			}
		}

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x06009F7B RID: 40827 RVA: 0x0034B76C File Offset: 0x0034996C
		// (set) Token: 0x06009F7C RID: 40828 RVA: 0x0034B7A0 File Offset: 0x003499A0
		public unsafe Il2CppReferenceArray<fluid_env_data> volenv_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<fluid_env_data>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x06009F7D RID: 40829 RVA: 0x0034B7C8 File Offset: 0x003499C8
		// (set) Token: 0x06009F7E RID: 40830 RVA: 0x0034B7F0 File Offset: 0x003499F0
		public unsafe long volenv_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_count)) = value;
			}
		}

		// Token: 0x17001F9E RID: 8094
		// (get) Token: 0x06009F7F RID: 40831 RVA: 0x0034B814 File Offset: 0x00349A14
		// (set) Token: 0x06009F80 RID: 40832 RVA: 0x0034B83C File Offset: 0x00349A3C
		public unsafe fluid_voice_envelope_index volenv_section
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_section);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_section)) = value;
			}
		}

		// Token: 0x17001F9F RID: 8095
		// (get) Token: 0x06009F81 RID: 40833 RVA: 0x0034B860 File Offset: 0x00349A60
		// (set) Token: 0x06009F82 RID: 40834 RVA: 0x0034B888 File Offset: 0x00349A88
		public unsafe float volenv_val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_volenv_val)) = value;
			}
		}

		// Token: 0x17001FA0 RID: 8096
		// (get) Token: 0x06009F83 RID: 40835 RVA: 0x0034B8AC File Offset: 0x00349AAC
		// (set) Token: 0x06009F84 RID: 40836 RVA: 0x0034B8E0 File Offset: 0x00349AE0
		public unsafe Il2CppReferenceArray<fluid_env_data> modenv_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<fluid_env_data>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001FA1 RID: 8097
		// (get) Token: 0x06009F85 RID: 40837 RVA: 0x0034B908 File Offset: 0x00349B08
		// (set) Token: 0x06009F86 RID: 40838 RVA: 0x0034B930 File Offset: 0x00349B30
		public unsafe long modenv_count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_count)) = value;
			}
		}

		// Token: 0x17001FA2 RID: 8098
		// (get) Token: 0x06009F87 RID: 40839 RVA: 0x0034B954 File Offset: 0x00349B54
		// (set) Token: 0x06009F88 RID: 40840 RVA: 0x0034B97C File Offset: 0x00349B7C
		public unsafe fluid_voice_envelope_index modenv_section
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_section);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_section)) = value;
			}
		}

		// Token: 0x17001FA3 RID: 8099
		// (get) Token: 0x06009F89 RID: 40841 RVA: 0x0034B9A0 File Offset: 0x00349BA0
		// (set) Token: 0x06009F8A RID: 40842 RVA: 0x0034B9C8 File Offset: 0x00349BC8
		public unsafe float modenv_val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_val)) = value;
			}
		}

		// Token: 0x17001FA4 RID: 8100
		// (get) Token: 0x06009F8B RID: 40843 RVA: 0x0034B9EC File Offset: 0x00349BEC
		// (set) Token: 0x06009F8C RID: 40844 RVA: 0x0034BA14 File Offset: 0x00349C14
		public unsafe float modenv_to_fc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_to_fc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_to_fc)) = value;
			}
		}

		// Token: 0x17001FA5 RID: 8101
		// (get) Token: 0x06009F8D RID: 40845 RVA: 0x0034BA38 File Offset: 0x00349C38
		// (set) Token: 0x06009F8E RID: 40846 RVA: 0x0034BA60 File Offset: 0x00349C60
		public unsafe float modenv_to_pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_to_pitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modenv_to_pitch)) = value;
			}
		}

		// Token: 0x17001FA6 RID: 8102
		// (get) Token: 0x06009F8F RID: 40847 RVA: 0x0034BA84 File Offset: 0x00349C84
		// (set) Token: 0x06009F90 RID: 40848 RVA: 0x0034BAAC File Offset: 0x00349CAC
		public unsafe float modlfo_val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_val)) = value;
			}
		}

		// Token: 0x17001FA7 RID: 8103
		// (get) Token: 0x06009F91 RID: 40849 RVA: 0x0034BAD0 File Offset: 0x00349CD0
		// (set) Token: 0x06009F92 RID: 40850 RVA: 0x0034BAF8 File Offset: 0x00349CF8
		public unsafe uint modlfo_delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_delay)) = value;
			}
		}

		// Token: 0x17001FA8 RID: 8104
		// (get) Token: 0x06009F93 RID: 40851 RVA: 0x0034BB1C File Offset: 0x00349D1C
		// (set) Token: 0x06009F94 RID: 40852 RVA: 0x0034BB44 File Offset: 0x00349D44
		public unsafe float modlfo_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_incr)) = value;
			}
		}

		// Token: 0x17001FA9 RID: 8105
		// (get) Token: 0x06009F95 RID: 40853 RVA: 0x0034BB68 File Offset: 0x00349D68
		// (set) Token: 0x06009F96 RID: 40854 RVA: 0x0034BB90 File Offset: 0x00349D90
		public unsafe float modlfo_to_fc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_fc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_fc)) = value;
			}
		}

		// Token: 0x17001FAA RID: 8106
		// (get) Token: 0x06009F97 RID: 40855 RVA: 0x0034BBB4 File Offset: 0x00349DB4
		// (set) Token: 0x06009F98 RID: 40856 RVA: 0x0034BBDC File Offset: 0x00349DDC
		public unsafe float modlfo_to_pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_pitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_pitch)) = value;
			}
		}

		// Token: 0x17001FAB RID: 8107
		// (get) Token: 0x06009F99 RID: 40857 RVA: 0x0034BC00 File Offset: 0x00349E00
		// (set) Token: 0x06009F9A RID: 40858 RVA: 0x0034BC28 File Offset: 0x00349E28
		public unsafe float modlfo_to_vol
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_vol);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_modlfo_to_vol)) = value;
			}
		}

		// Token: 0x17001FAC RID: 8108
		// (get) Token: 0x06009F9B RID: 40859 RVA: 0x0034BC4C File Offset: 0x00349E4C
		// (set) Token: 0x06009F9C RID: 40860 RVA: 0x0034BC74 File Offset: 0x00349E74
		public unsafe float viblfo_val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_val)) = value;
			}
		}

		// Token: 0x17001FAD RID: 8109
		// (get) Token: 0x06009F9D RID: 40861 RVA: 0x0034BC98 File Offset: 0x00349E98
		// (set) Token: 0x06009F9E RID: 40862 RVA: 0x0034BCC0 File Offset: 0x00349EC0
		public unsafe long viblfo_delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_delay)) = value;
			}
		}

		// Token: 0x17001FAE RID: 8110
		// (get) Token: 0x06009F9F RID: 40863 RVA: 0x0034BCE4 File Offset: 0x00349EE4
		// (set) Token: 0x06009FA0 RID: 40864 RVA: 0x0034BD0C File Offset: 0x00349F0C
		public unsafe float viblfo_incr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_incr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_incr)) = value;
			}
		}

		// Token: 0x17001FAF RID: 8111
		// (get) Token: 0x06009FA1 RID: 40865 RVA: 0x0034BD30 File Offset: 0x00349F30
		// (set) Token: 0x06009FA2 RID: 40866 RVA: 0x0034BD58 File Offset: 0x00349F58
		public unsafe float viblfo_to_pitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_to_pitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_viblfo_to_pitch)) = value;
			}
		}

		// Token: 0x17001FB0 RID: 8112
		// (get) Token: 0x06009FA3 RID: 40867 RVA: 0x0034BD7C File Offset: 0x00349F7C
		// (set) Token: 0x06009FA4 RID: 40868 RVA: 0x0034BDA4 File Offset: 0x00349FA4
		public unsafe float pan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_pan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_pan)) = value;
			}
		}

		// Token: 0x17001FB1 RID: 8113
		// (get) Token: 0x06009FA5 RID: 40869 RVA: 0x0034BDC8 File Offset: 0x00349FC8
		// (set) Token: 0x06009FA6 RID: 40870 RVA: 0x0034BDF0 File Offset: 0x00349FF0
		public unsafe float amp_left
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_left);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_left)) = value;
			}
		}

		// Token: 0x17001FB2 RID: 8114
		// (get) Token: 0x06009FA7 RID: 40871 RVA: 0x0034BE14 File Offset: 0x0034A014
		// (set) Token: 0x06009FA8 RID: 40872 RVA: 0x0034BE3C File Offset: 0x0034A03C
		public unsafe float amp_right
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_right);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_right)) = value;
			}
		}

		// Token: 0x17001FB3 RID: 8115
		// (get) Token: 0x06009FA9 RID: 40873 RVA: 0x0034BE60 File Offset: 0x0034A060
		// (set) Token: 0x06009FAA RID: 40874 RVA: 0x0034BE8B File Offset: 0x0034A08B
		public unsafe static Il2CppStructArray<int> list_of_generators_to_initialize
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_list_of_generators_to_initialize, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_list_of_generators_to_initialize, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001FB4 RID: 8116
		// (get) Token: 0x06009FAB RID: 40875 RVA: 0x0034BEA0 File Offset: 0x0034A0A0
		// (set) Token: 0x06009FAC RID: 40876 RVA: 0x0034BECB File Offset: 0x0034A0CB
		public unsafe static Il2CppStructArray<int> list_of_weakgenerators_to_initialize
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr_list_of_weakgenerators_to_initialize, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr_list_of_weakgenerators_to_initialize, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001FB5 RID: 8117
		// (get) Token: 0x06009FAD RID: 40877 RVA: 0x0034BEE0 File Offset: 0x0034A0E0
		// (set) Token: 0x06009FAE RID: 40878 RVA: 0x0034BEFE File Offset: 0x0034A0FE
		public unsafe static float _ratioHalfTone
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(fluid_voice.NativeFieldInfoPtr__ratioHalfTone, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(fluid_voice.NativeFieldInfoPtr__ratioHalfTone, (void*)(&value));
			}
		}

		// Token: 0x17001FB6 RID: 8118
		// (get) Token: 0x06009FAF RID: 40879 RVA: 0x0034BF10 File Offset: 0x0034A110
		// (set) Token: 0x06009FB0 RID: 40880 RVA: 0x0034BF38 File Offset: 0x0034A138
		public unsafe bool weakDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_weakDevice);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_weakDevice)) = value;
			}
		}

		// Token: 0x17001FB7 RID: 8119
		// (get) Token: 0x06009FB1 RID: 40881 RVA: 0x0034BF5C File Offset: 0x0034A15C
		// (set) Token: 0x06009FB2 RID: 40882 RVA: 0x0034BF84 File Offset: 0x0034A184
		public unsafe float q_dB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_q_dB);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_q_dB)) = value;
			}
		}

		// Token: 0x17001FB8 RID: 8120
		// (get) Token: 0x06009FB3 RID: 40883 RVA: 0x0034BFA8 File Offset: 0x0034A1A8
		// (set) Token: 0x06009FB4 RID: 40884 RVA: 0x0034BFD0 File Offset: 0x0034A1D0
		public unsafe float fres
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_fres);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_fres)) = value;
			}
		}

		// Token: 0x17001FB9 RID: 8121
		// (get) Token: 0x06009FB5 RID: 40885 RVA: 0x0034BFF4 File Offset: 0x0034A1F4
		// (set) Token: 0x06009FB6 RID: 40886 RVA: 0x0034C01C File Offset: 0x0034A21C
		public unsafe float reverb_send
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_reverb_send);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_reverb_send)) = value;
			}
		}

		// Token: 0x17001FBA RID: 8122
		// (get) Token: 0x06009FB7 RID: 40887 RVA: 0x0034C040 File Offset: 0x0034A240
		// (set) Token: 0x06009FB8 RID: 40888 RVA: 0x0034C068 File Offset: 0x0034A268
		public unsafe float amp_reverb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_reverb);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_reverb)) = value;
			}
		}

		// Token: 0x17001FBB RID: 8123
		// (get) Token: 0x06009FB9 RID: 40889 RVA: 0x0034C08C File Offset: 0x0034A28C
		// (set) Token: 0x06009FBA RID: 40890 RVA: 0x0034C0B4 File Offset: 0x0034A2B4
		public unsafe float chorus_send
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_chorus_send);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_chorus_send)) = value;
			}
		}

		// Token: 0x17001FBC RID: 8124
		// (get) Token: 0x06009FBB RID: 40891 RVA: 0x0034C0D8 File Offset: 0x0034A2D8
		// (set) Token: 0x06009FBC RID: 40892 RVA: 0x0034C100 File Offset: 0x0034A300
		public unsafe float amp_chorus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_chorus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_amp_chorus)) = value;
			}
		}

		// Token: 0x17001FBD RID: 8125
		// (get) Token: 0x06009FBD RID: 40893 RVA: 0x0034C124 File Offset: 0x0034A324
		// (set) Token: 0x06009FBE RID: 40894 RVA: 0x0034C158 File Offset: 0x0034A358
		public unsafe fluid_iir_filter resonant_filter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_resonant_filter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_iir_filter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice.NativeFieldInfoPtr_resonant_filter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008039 RID: 32825
		private static readonly IntPtr NativeFieldInfoPtr_TimeAtStart;

		// Token: 0x0400803A RID: 32826
		private static readonly IntPtr NativeFieldInfoPtr_TimeFromStart;

		// Token: 0x0400803B RID: 32827
		private static readonly IntPtr NativeFieldInfoPtr_TimeAtEnd;

		// Token: 0x0400803C RID: 32828
		private static readonly IntPtr NativeFieldInfoPtr_NewTimeWrite;

		// Token: 0x0400803D RID: 32829
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeWrite;

		// Token: 0x0400803E RID: 32830
		private static readonly IntPtr NativeFieldInfoPtr_DeltaTimeWrite;

		// Token: 0x0400803F RID: 32831
		private static readonly IntPtr NativeFieldInfoPtr_ticks;

		// Token: 0x04008040 RID: 32832
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x04008041 RID: 32833
		private static readonly IntPtr NativeFieldInfoPtr_MptkEvent;

		// Token: 0x04008042 RID: 32834
		private static readonly IntPtr NativeFieldInfoPtr_IndexActive;

		// Token: 0x04008043 RID: 32835
		private static readonly IntPtr NativeFieldInfoPtr_LatenceTick;

		// Token: 0x04008044 RID: 32836
		private static readonly IntPtr NativeFieldInfoPtr_VoiceAudio;

		// Token: 0x04008045 RID: 32837
		private static readonly IntPtr NativeFieldInfoPtr_StartVolume;

		// Token: 0x04008046 RID: 32838
		private static readonly IntPtr NativeFieldInfoPtr_IsLoop;

		// Token: 0x04008047 RID: 32839
		private static readonly IntPtr NativeFieldInfoPtr_LastId;

		// Token: 0x04008048 RID: 32840
		private static readonly IntPtr NativeFieldInfoPtr_IdVoice;

		// Token: 0x04008049 RID: 32841
		private static readonly IntPtr NativeFieldInfoPtr_IdSession;

		// Token: 0x0400804A RID: 32842
		private static readonly IntPtr NativeFieldInfoPtr_DurationTick;

		// Token: 0x0400804B RID: 32843
		private static readonly IntPtr NativeFieldInfoPtr_Duration;

		// Token: 0x0400804C RID: 32844
		private static readonly IntPtr NativeFieldInfoPtr_Nano100ToMilli;

		// Token: 0x0400804D RID: 32845
		private static readonly IntPtr NativeFieldInfoPtr_NO_CHANNEL;

		// Token: 0x0400804E RID: 32846
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MAX_AUDIBLE_FILTER_FC;

		// Token: 0x0400804F RID: 32847
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MIN_AUDIBLE_FILTER_Q;

		// Token: 0x04008050 RID: 32848
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_NOISE_FLOOR;

		// Token: 0x04008051 RID: 32849
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MIN_LOOP_SIZE;

		// Token: 0x04008052 RID: 32850
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MIN_LOOP_PAD;

		// Token: 0x04008053 RID: 32851
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_MIN_VOLENVRELEASE;

		// Token: 0x04008054 RID: 32852
		private static readonly IntPtr NativeFieldInfoPtr_M_PI;

		// Token: 0x04008055 RID: 32853
		private static readonly IntPtr NativeFieldInfoPtr_status;

		// Token: 0x04008056 RID: 32854
		private static readonly IntPtr NativeFieldInfoPtr_chan;

		// Token: 0x04008057 RID: 32855
		private static readonly IntPtr NativeFieldInfoPtr_key;

		// Token: 0x04008058 RID: 32856
		private static readonly IntPtr NativeFieldInfoPtr_vel;

		// Token: 0x04008059 RID: 32857
		private static readonly IntPtr NativeFieldInfoPtr_midiChannel;

		// Token: 0x0400805A RID: 32858
		private static readonly IntPtr NativeFieldInfoPtr_mptkChannel;

		// Token: 0x0400805B RID: 32859
		private static readonly IntPtr NativeFieldInfoPtr_gens;

		// Token: 0x0400805C RID: 32860
		private static readonly IntPtr NativeFieldInfoPtr_mods;

		// Token: 0x0400805D RID: 32861
		private static readonly IntPtr NativeFieldInfoPtr_mod_count;

		// Token: 0x0400805E RID: 32862
		private static readonly IntPtr NativeFieldInfoPtr_has_looped;

		// Token: 0x0400805F RID: 32863
		private static readonly IntPtr NativeFieldInfoPtr_sample;

		// Token: 0x04008060 RID: 32864
		private static readonly IntPtr NativeFieldInfoPtr_check_sample_sanity_flag;

		// Token: 0x04008061 RID: 32865
		private static readonly IntPtr NativeFieldInfoPtr_output_rate;

		// Token: 0x04008062 RID: 32866
		private static readonly IntPtr NativeFieldInfoPtr_FluidTicks;

		// Token: 0x04008063 RID: 32867
		private static readonly IntPtr NativeFieldInfoPtr_amp;

		// Token: 0x04008064 RID: 32868
		private static readonly IntPtr NativeFieldInfoPtr_phase;

		// Token: 0x04008065 RID: 32869
		private static readonly IntPtr NativeFieldInfoPtr_phase_incr;

		// Token: 0x04008066 RID: 32870
		private static readonly IntPtr NativeFieldInfoPtr_amp_incr;

		// Token: 0x04008067 RID: 32871
		private static readonly IntPtr NativeFieldInfoPtr_dsp_buf;

		// Token: 0x04008068 RID: 32872
		private static readonly IntPtr NativeFieldInfoPtr_pitch_update;

		// Token: 0x04008069 RID: 32873
		private static readonly IntPtr NativeFieldInfoPtr_attenuation;

		// Token: 0x0400806A RID: 32874
		private static readonly IntPtr NativeFieldInfoPtr_min_attenuation_cB;

		// Token: 0x0400806B RID: 32875
		private static readonly IntPtr NativeFieldInfoPtr_root_pitch;

		// Token: 0x0400806C RID: 32876
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x0400806D RID: 32877
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x0400806E RID: 32878
		private static readonly IntPtr NativeFieldInfoPtr_loopstart;

		// Token: 0x0400806F RID: 32879
		private static readonly IntPtr NativeFieldInfoPtr_loopend;

		// Token: 0x04008070 RID: 32880
		private static readonly IntPtr NativeFieldInfoPtr_volenv_data;

		// Token: 0x04008071 RID: 32881
		private static readonly IntPtr NativeFieldInfoPtr_volenv_count;

		// Token: 0x04008072 RID: 32882
		private static readonly IntPtr NativeFieldInfoPtr_volenv_section;

		// Token: 0x04008073 RID: 32883
		private static readonly IntPtr NativeFieldInfoPtr_volenv_val;

		// Token: 0x04008074 RID: 32884
		private static readonly IntPtr NativeFieldInfoPtr_modenv_data;

		// Token: 0x04008075 RID: 32885
		private static readonly IntPtr NativeFieldInfoPtr_modenv_count;

		// Token: 0x04008076 RID: 32886
		private static readonly IntPtr NativeFieldInfoPtr_modenv_section;

		// Token: 0x04008077 RID: 32887
		private static readonly IntPtr NativeFieldInfoPtr_modenv_val;

		// Token: 0x04008078 RID: 32888
		private static readonly IntPtr NativeFieldInfoPtr_modenv_to_fc;

		// Token: 0x04008079 RID: 32889
		private static readonly IntPtr NativeFieldInfoPtr_modenv_to_pitch;

		// Token: 0x0400807A RID: 32890
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_val;

		// Token: 0x0400807B RID: 32891
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_delay;

		// Token: 0x0400807C RID: 32892
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_incr;

		// Token: 0x0400807D RID: 32893
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_to_fc;

		// Token: 0x0400807E RID: 32894
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_to_pitch;

		// Token: 0x0400807F RID: 32895
		private static readonly IntPtr NativeFieldInfoPtr_modlfo_to_vol;

		// Token: 0x04008080 RID: 32896
		private static readonly IntPtr NativeFieldInfoPtr_viblfo_val;

		// Token: 0x04008081 RID: 32897
		private static readonly IntPtr NativeFieldInfoPtr_viblfo_delay;

		// Token: 0x04008082 RID: 32898
		private static readonly IntPtr NativeFieldInfoPtr_viblfo_incr;

		// Token: 0x04008083 RID: 32899
		private static readonly IntPtr NativeFieldInfoPtr_viblfo_to_pitch;

		// Token: 0x04008084 RID: 32900
		private static readonly IntPtr NativeFieldInfoPtr_pan;

		// Token: 0x04008085 RID: 32901
		private static readonly IntPtr NativeFieldInfoPtr_amp_left;

		// Token: 0x04008086 RID: 32902
		private static readonly IntPtr NativeFieldInfoPtr_amp_right;

		// Token: 0x04008087 RID: 32903
		private static readonly IntPtr NativeFieldInfoPtr_list_of_generators_to_initialize;

		// Token: 0x04008088 RID: 32904
		private static readonly IntPtr NativeFieldInfoPtr_list_of_weakgenerators_to_initialize;

		// Token: 0x04008089 RID: 32905
		private static readonly IntPtr NativeFieldInfoPtr__ratioHalfTone;

		// Token: 0x0400808A RID: 32906
		private static readonly IntPtr NativeFieldInfoPtr_weakDevice;

		// Token: 0x0400808B RID: 32907
		private static readonly IntPtr NativeFieldInfoPtr_q_dB;

		// Token: 0x0400808C RID: 32908
		private static readonly IntPtr NativeFieldInfoPtr_fres;

		// Token: 0x0400808D RID: 32909
		private static readonly IntPtr NativeFieldInfoPtr_reverb_send;

		// Token: 0x0400808E RID: 32910
		private static readonly IntPtr NativeFieldInfoPtr_amp_reverb;

		// Token: 0x0400808F RID: 32911
		private static readonly IntPtr NativeFieldInfoPtr_chorus_send;

		// Token: 0x04008090 RID: 32912
		private static readonly IntPtr NativeFieldInfoPtr_amp_chorus;

		// Token: 0x04008091 RID: 32913
		private static readonly IntPtr NativeFieldInfoPtr_resonant_filter;

		// Token: 0x04008092 RID: 32914
		private static readonly IntPtr NativeMethodInfoPtr_TicksToMilli_Public_Static_Int64_Int64_0;

		// Token: 0x04008093 RID: 32915
		private static readonly IntPtr NativeMethodInfoPtr_TicksToMilliF_Public_Static_Single_Int64_0;

		// Token: 0x04008094 RID: 32916
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MidiSynth_0;

		// Token: 0x04008095 RID: 32917
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_init_Public_Void_mptk_channel_fluid_channel_Int32_Int32_0;

		// Token: 0x04008096 RID: 32918
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_add_mod_Public_Void_HiMod_fluid_voice_addorover_mod_0;

		// Token: 0x04008097 RID: 32919
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_start_Public_Void_MPTKEvent_0;

		// Token: 0x04008098 RID: 32920
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_calculate_runtime_synthesis_parameters_Private_Void_0;

		// Token: 0x04008099 RID: 32921
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_get_lower_boundary_for_attenuation_Private_Single_0;

		// Token: 0x0400809A RID: 32922
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_update_param_Public_Void_Int32_0;

		// Token: 0x0400809B RID: 32923
		private static readonly IntPtr NativeMethodInfoPtr_CalculateGeneratorValue_Private_Single_Int32_0;

		// Token: 0x0400809C RID: 32924
		private static readonly IntPtr NativeMethodInfoPtr_calculate_hold_decay_buffers_Private_UInt32_Int32_Int32_Boolean_0;

		// Token: 0x0400809D RID: 32925
		private static readonly IntPtr NativeMethodInfoPtr_calculate_hold_decay_ms_Private_Single_Int32_Int32_Boolean_0;

		// Token: 0x0400809E RID: 32926
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_modulate_Public_Void_Int32_Int32_0;

		// Token: 0x0400809F RID: 32927
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_modulate_all_Public_Void_0;

		// Token: 0x040080A0 RID: 32928
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_check_sample_sanity_Private_Void_0;

		// Token: 0x040080A1 RID: 32929
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_write_Public_Int32_Int64_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x040080A2 RID: 32930
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_effects_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x040080A3 RID: 32931
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_IEnumerator_1_Single_0;

		// Token: 0x040080A4 RID: 32932
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_noteoff_Public_Void_Boolean_0;

		// Token: 0x040080A5 RID: 32933
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_kill_excl_Public_Int32_0;

		// Token: 0x040080A6 RID: 32934
		private static readonly IntPtr NativeMethodInfoPtr_fluid_voice_off_Public_Void_0;

		// Token: 0x040080A7 RID: 32935
		private static readonly IntPtr NativeMethodInfoPtr_DebugKillByExclusive_Public_Void_String_0;

		// Token: 0x040080A8 RID: 32936
		private static readonly IntPtr NativeMethodInfoPtr_DebugSynth_Public_Void_String_0;

		// Token: 0x040080A9 RID: 32937
		private static readonly IntPtr NativeMethodInfoPtr_DebugOverload_Public_Void_String_0;

		// Token: 0x040080AA RID: 32938
		private static readonly IntPtr NativeMethodInfoPtr_DebugVolume_Public_Void_String_0;

		// Token: 0x040080AB RID: 32939
		private static readonly IntPtr NativeMethodInfoPtr_DebugVolEnv_Public_Void_String_0;

		// Token: 0x040080AC RID: 32940
		private static readonly IntPtr NativeMethodInfoPtr_DebugModEnv_Public_Void_String_0;

		// Token: 0x040080AD RID: 32941
		private static readonly IntPtr NativeMethodInfoPtr_DebugLFO_Public_Void_String_0;

		// Token: 0x040080AE RID: 32942
		private static readonly IntPtr NativeMethodInfoPtr_DebugVib_Public_Void_String_0;

		// Token: 0x040080AF RID: 32943
		private static readonly IntPtr NativeMethodInfoPtr_InitFilter_Private_Void_0;

		// Token: 0x040080B0 RID: 32944
		private static readonly IntPtr NativeMethodInfoPtr_CalcAndApplyFilter_Private_Void_Int32_0;

		// Token: 0x040080B1 RID: 32945
		private static readonly IntPtr NativeMethodInfoPtr_ApplyEffect_Private_Void_Int32_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x02000387 RID: 903
		[ObfuscatedName("MidiPlayerTK.fluid_voice/<Release>d__99")]
		public sealed class _Release_d__99 : Object
		{
			// Token: 0x06009FBF RID: 40895 RVA: 0x0034C180 File Offset: 0x0034A380
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Release_d__99(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06009FC0 RID: 40896 RVA: 0x0034C1E0 File Offset: 0x0034A3E0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06009FC1 RID: 40897 RVA: 0x0034C224 File Offset: 0x0034A424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364176, XrefRangeEnd = 364177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17001FC1 RID: 8129
			// (get) Token: 0x06009FC2 RID: 40898 RVA: 0x0034C274 File Offset: 0x0034A474
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06009FC3 RID: 40899 RVA: 0x0034C2C4 File Offset: 0x0034A4C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364177, XrefRangeEnd = 364183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001FC2 RID: 8130
			// (get) Token: 0x06009FC4 RID: 40900 RVA: 0x0034C308 File Offset: 0x0034A508
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 364183, XrefRangeEnd = 364186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06009FC5 RID: 40901 RVA: 0x0034C360 File Offset: 0x0034A560
			// Note: this type is marked as 'beforefieldinit'.
			static _Release_d__99()
			{
				Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<fluid_voice>.NativeClassPtr, "<Release>d__99");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr);
				fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, "<>1__state");
				fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, "<>2__current");
				fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Public_fluid_voice_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, "<>4__this");
				fluid_voice._Release_d__99.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688165);
				fluid_voice._Release_d__99.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688166);
				fluid_voice._Release_d__99.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688167);
				fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688168);
				fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688169);
				fluid_voice._Release_d__99.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<fluid_voice._Release_d__99>.NativeClassPtr, 100688170);
			}

			// Token: 0x06009FC6 RID: 40902 RVA: 0x00003C40 File Offset: 0x00001E40
			public _Release_d__99(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001FBE RID: 8126
			// (get) Token: 0x06009FC7 RID: 40903 RVA: 0x0034C440 File Offset: 0x0034A640
			// (set) Token: 0x06009FC8 RID: 40904 RVA: 0x0034C468 File Offset: 0x0034A668
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17001FBF RID: 8127
			// (get) Token: 0x06009FC9 RID: 40905 RVA: 0x0034C48C File Offset: 0x0034A68C
			// (set) Token: 0x06009FCA RID: 40906 RVA: 0x0034C4B4 File Offset: 0x0034A6B4
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x17001FC0 RID: 8128
			// (get) Token: 0x06009FCB RID: 40907 RVA: 0x0034C4D8 File Offset: 0x0034A6D8
			// (set) Token: 0x06009FCC RID: 40908 RVA: 0x0034C50C File Offset: 0x0034A70C
			public unsafe fluid_voice field_Public_fluid_voice_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Public_fluid_voice_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<fluid_voice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(fluid_voice._Release_d__99.NativeFieldInfoPtr_field_Public_fluid_voice_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040080B2 RID: 32946
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040080B3 RID: 32947
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x040080B4 RID: 32948
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_fluid_voice_0;

			// Token: 0x040080B5 RID: 32949
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040080B6 RID: 32950
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040080B7 RID: 32951
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040080B8 RID: 32952
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x040080B9 RID: 32953
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040080BA RID: 32954
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
