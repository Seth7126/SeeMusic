using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000046 RID: 70
	public class SfzPatch : Patch
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0000FA3C File Offset: 0x0000DC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126330, XrefRangeEnd = 1126347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SfzPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126347, XrefRangeEnd = 1126351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SfzPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000FB14 File Offset: 0x0000DD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126351, XrefRangeEnd = 1126373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SfzPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126373, XrefRangeEnd = 1126424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Load(DescriptorList description, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SfzPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000FC1C File Offset: 0x0000DE1C
		// Note: this type is marked as 'beforefieldinit'.
		static SfzPatch()
		{
			Il2CppClassPointerStore<SfzPatch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "SfzPatch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr);
			SfzPatch.NativeFieldInfoPtr_sfzVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "sfzVolume");
			SfzPatch.NativeFieldInfoPtr_ampKeyTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "ampKeyTrack");
			SfzPatch.NativeFieldInfoPtr_ampVelTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "ampVelTrack");
			SfzPatch.NativeFieldInfoPtr_sfzPan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "sfzPan");
			SfzPatch.NativeFieldInfoPtr_ampRootKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "ampRootKey");
			SfzPatch.NativeFieldInfoPtr_gen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "gen");
			SfzPatch.NativeFieldInfoPtr_ptch_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "ptch_env");
			SfzPatch.NativeFieldInfoPtr_fltr_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "fltr_env");
			SfzPatch.NativeFieldInfoPtr_amp_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "amp_env");
			SfzPatch.NativeFieldInfoPtr_ptch_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "ptch_lfo");
			SfzPatch.NativeFieldInfoPtr_fltr_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "fltr_lfo");
			SfzPatch.NativeFieldInfoPtr_amp_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "amp_lfo");
			SfzPatch.NativeFieldInfoPtr_fltr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, "fltr");
			SfzPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, 100663553);
			SfzPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, 100663554);
			SfzPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, 100663555);
			SfzPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SfzPatch>.NativeClassPtr, 100663556);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000D258 File Offset: 0x0000B458
		public SfzPatch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000FDA0 File Offset: 0x0000DFA0
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000FDC8 File Offset: 0x0000DFC8
		public unsafe float sfzVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_sfzVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_sfzVolume)) = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000FDEC File Offset: 0x0000DFEC
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000FE14 File Offset: 0x0000E014
		public unsafe float ampKeyTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampKeyTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampKeyTrack)) = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000FE38 File Offset: 0x0000E038
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000FE60 File Offset: 0x0000E060
		public unsafe float ampVelTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampVelTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampVelTrack)) = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000FE84 File Offset: 0x0000E084
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000FEAC File Offset: 0x0000E0AC
		public unsafe PanComponent sfzPan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_sfzPan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_sfzPan)) = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000FEF8 File Offset: 0x0000E0F8
		public unsafe short ampRootKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampRootKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ampRootKey)) = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000FF1C File Offset: 0x0000E11C
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000FF50 File Offset: 0x0000E150
		public unsafe Generator gen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_gen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_gen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000FF78 File Offset: 0x0000E178
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0000FFAC File Offset: 0x0000E1AC
		public unsafe EnvelopeDescriptor ptch_env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ptch_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ptch_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000FFD4 File Offset: 0x0000E1D4
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00010008 File Offset: 0x0000E208
		public unsafe EnvelopeDescriptor fltr_env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00010030 File Offset: 0x0000E230
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00010064 File Offset: 0x0000E264
		public unsafe EnvelopeDescriptor amp_env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_amp_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_amp_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0001008C File Offset: 0x0000E28C
		// (set) Token: 0x0600035B RID: 859 RVA: 0x000100C0 File Offset: 0x0000E2C0
		public unsafe LfoDescriptor ptch_lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ptch_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_ptch_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600035C RID: 860 RVA: 0x000100E8 File Offset: 0x0000E2E8
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0001011C File Offset: 0x0000E31C
		public unsafe LfoDescriptor fltr_lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00010144 File Offset: 0x0000E344
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00010178 File Offset: 0x0000E378
		public unsafe LfoDescriptor amp_lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_amp_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_amp_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000360 RID: 864 RVA: 0x000101A0 File Offset: 0x0000E3A0
		// (set) Token: 0x06000361 RID: 865 RVA: 0x000101D4 File Offset: 0x0000E3D4
		public unsafe FilterDescriptor fltr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FilterDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SfzPatch.NativeFieldInfoPtr_fltr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeFieldInfoPtr_sfzVolume;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeFieldInfoPtr_ampKeyTrack;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeFieldInfoPtr_ampVelTrack;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeFieldInfoPtr_sfzPan;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeFieldInfoPtr_ampRootKey;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeFieldInfoPtr_gen;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeFieldInfoPtr_ptch_env;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeFieldInfoPtr_fltr_env;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeFieldInfoPtr_amp_env;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeFieldInfoPtr_ptch_lfo;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeFieldInfoPtr_fltr_lfo;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeFieldInfoPtr_amp_lfo;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeFieldInfoPtr_fltr;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0;
	}
}
