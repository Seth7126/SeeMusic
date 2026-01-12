using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Sf2;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x02000045 RID: 69
	public class Sf2Patch : Patch
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0000EB88 File Offset: 0x0000CD88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126025, RefRangeEnd = 1126027, XrefRangeStart = 1126025, XrefRangeEnd = 1126027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sf2Patch(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000EBEC File Offset: 0x0000CDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126164, XrefRangeEnd = 1126179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Sf2Patch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000EC60 File Offset: 0x0000CE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126179, XrefRangeEnd = 1126182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Sf2Patch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000ECC4 File Offset: 0x0000CEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126182, XrefRangeEnd = 1126198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Sf2Patch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000ED50 File Offset: 0x0000CF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126198, XrefRangeEnd = 1126205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Sf2Patch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126228, RefRangeEnd = 1126229, XrefRangeStart = 1126205, XrefRangeEnd = 1126228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Load(Sf2Region region, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_Load_Public_Void_Sf2Region_AssetManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000EE40 File Offset: 0x0000D040
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126245, RefRangeEnd = 1126246, XrefRangeStart = 1126229, XrefRangeEnd = 1126245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadGen(Sf2Region region, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_LoadGen_Private_Void_Sf2Region_AssetManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126281, RefRangeEnd = 1126282, XrefRangeStart = 1126246, XrefRangeEnd = 1126281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadEnvelopes(Sf2Region region)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_LoadEnvelopes_Private_Void_Sf2Region_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000EF10 File Offset: 0x0000D110
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126307, RefRangeEnd = 1126308, XrefRangeStart = 1126282, XrefRangeEnd = 1126307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadLfos(Sf2Region region)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_LoadLfos_Private_Void_Sf2Region_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000EF6C File Offset: 0x0000D16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126308, XrefRangeEnd = 1126318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFilter(Sf2Region region)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_LoadFilter_Private_Void_Sf2Region_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000EFC8 File Offset: 0x0000D1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126318, XrefRangeEnd = 1126330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double CalculateModulator(SourceTypeEnum s, TransformEnum t, DirectionEnum d, PolarityEnum p, int value, int min, int max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Sf2Patch.NativeMethodInfoPtr_CalculateModulator_Private_Static_Double_SourceTypeEnum_TransformEnum_DirectionEnum_PolarityEnum_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000F090 File Offset: 0x0000D290
		// Note: this type is marked as 'beforefieldinit'.
		static Sf2Patch()
		{
			Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "Sf2Patch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr);
			Sf2Patch.NativeFieldInfoPtr_iniFilterFc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "iniFilterFc");
			Sf2Patch.NativeFieldInfoPtr_filterQ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "filterQ");
			Sf2Patch.NativeFieldInfoPtr_initialAttn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "initialAttn");
			Sf2Patch.NativeFieldInfoPtr_keyOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "keyOverride");
			Sf2Patch.NativeFieldInfoPtr_velOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "velOverride");
			Sf2Patch.NativeFieldInfoPtr_keynumToModEnvHold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "keynumToModEnvHold");
			Sf2Patch.NativeFieldInfoPtr_keynumToModEnvDecay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "keynumToModEnvDecay");
			Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvHold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "keynumToVolEnvHold");
			Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvDecay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "keynumToVolEnvDecay");
			Sf2Patch.NativeFieldInfoPtr_pan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "pan");
			Sf2Patch.NativeFieldInfoPtr_modLfoToPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "modLfoToPitch");
			Sf2Patch.NativeFieldInfoPtr_vibLfoToPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "vibLfoToPitch");
			Sf2Patch.NativeFieldInfoPtr_modEnvToPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "modEnvToPitch");
			Sf2Patch.NativeFieldInfoPtr_modLfoToFilterFc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "modLfoToFilterFc");
			Sf2Patch.NativeFieldInfoPtr_modEnvToFilterFc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "modEnvToFilterFc");
			Sf2Patch.NativeFieldInfoPtr_modLfoToVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "modLfoToVolume");
			Sf2Patch.NativeFieldInfoPtr_gen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "gen");
			Sf2Patch.NativeFieldInfoPtr_mod_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "mod_env");
			Sf2Patch.NativeFieldInfoPtr_vel_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "vel_env");
			Sf2Patch.NativeFieldInfoPtr_mod_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "mod_lfo");
			Sf2Patch.NativeFieldInfoPtr_vib_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "vib_lfo");
			Sf2Patch.NativeFieldInfoPtr_fltr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, "fltr");
			Sf2Patch.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663542);
			Sf2Patch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663543);
			Sf2Patch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663544);
			Sf2Patch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663545);
			Sf2Patch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663546);
			Sf2Patch.NativeMethodInfoPtr_Load_Public_Void_Sf2Region_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663547);
			Sf2Patch.NativeMethodInfoPtr_LoadGen_Private_Void_Sf2Region_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663548);
			Sf2Patch.NativeMethodInfoPtr_LoadEnvelopes_Private_Void_Sf2Region_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663549);
			Sf2Patch.NativeMethodInfoPtr_LoadLfos_Private_Void_Sf2Region_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663550);
			Sf2Patch.NativeMethodInfoPtr_LoadFilter_Private_Void_Sf2Region_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663551);
			Sf2Patch.NativeMethodInfoPtr_CalculateModulator_Private_Static_Double_SourceTypeEnum_TransformEnum_DirectionEnum_PolarityEnum_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Sf2Patch>.NativeClassPtr, 100663552);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000D258 File Offset: 0x0000B458
		public Sf2Patch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0000F354 File Offset: 0x0000D554
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0000F37C File Offset: 0x0000D57C
		public unsafe int iniFilterFc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_iniFilterFc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_iniFilterFc)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000F3A0 File Offset: 0x0000D5A0
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
		public unsafe double filterQ
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_filterQ);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_filterQ)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0000F3EC File Offset: 0x0000D5EC
		// (set) Token: 0x0600031B RID: 795 RVA: 0x0000F414 File Offset: 0x0000D614
		public unsafe float initialAttn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_initialAttn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_initialAttn)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000F438 File Offset: 0x0000D638
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0000F460 File Offset: 0x0000D660
		public unsafe short keyOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keyOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keyOverride)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000F484 File Offset: 0x0000D684
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0000F4AC File Offset: 0x0000D6AC
		public unsafe short velOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_velOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_velOverride)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000F4F8 File Offset: 0x0000D6F8
		public unsafe short keynumToModEnvHold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToModEnvHold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToModEnvHold)) = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000F51C File Offset: 0x0000D71C
		// (set) Token: 0x06000323 RID: 803 RVA: 0x0000F544 File Offset: 0x0000D744
		public unsafe short keynumToModEnvDecay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToModEnvDecay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToModEnvDecay)) = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000F568 File Offset: 0x0000D768
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000F590 File Offset: 0x0000D790
		public unsafe short keynumToVolEnvHold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvHold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvHold)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000F5B4 File Offset: 0x0000D7B4
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public unsafe short keynumToVolEnvDecay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvDecay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_keynumToVolEnvDecay)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000F600 File Offset: 0x0000D800
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000F628 File Offset: 0x0000D828
		public unsafe PanComponent pan
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_pan);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_pan)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000F64C File Offset: 0x0000D84C
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000F674 File Offset: 0x0000D874
		public unsafe short modLfoToPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToPitch)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000F698 File Offset: 0x0000D898
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
		public unsafe short vibLfoToPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vibLfoToPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vibLfoToPitch)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		// (set) Token: 0x0600032F RID: 815 RVA: 0x0000F70C File Offset: 0x0000D90C
		public unsafe short modEnvToPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modEnvToPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modEnvToPitch)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000330 RID: 816 RVA: 0x0000F730 File Offset: 0x0000D930
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000F758 File Offset: 0x0000D958
		public unsafe short modLfoToFilterFc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToFilterFc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToFilterFc)) = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000F77C File Offset: 0x0000D97C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0000F7A4 File Offset: 0x0000D9A4
		public unsafe short modEnvToFilterFc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modEnvToFilterFc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modEnvToFilterFc)) = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000F7F0 File Offset: 0x0000D9F0
		public unsafe float modLfoToVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_modLfoToVolume)) = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000F814 File Offset: 0x0000DA14
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000F848 File Offset: 0x0000DA48
		public unsafe AudioSynthesis.Bank.Components.Generators.Generator gen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_gen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSynthesis.Bank.Components.Generators.Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_gen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000F870 File Offset: 0x0000DA70
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000F8A4 File Offset: 0x0000DAA4
		public unsafe EnvelopeDescriptor mod_env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_mod_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_mod_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000F8CC File Offset: 0x0000DACC
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000F900 File Offset: 0x0000DB00
		public unsafe EnvelopeDescriptor vel_env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vel_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vel_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000F928 File Offset: 0x0000DB28
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000F95C File Offset: 0x0000DB5C
		public unsafe LfoDescriptor mod_lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_mod_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_mod_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000F984 File Offset: 0x0000DB84
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
		public unsafe LfoDescriptor vib_lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vib_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_vib_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F9E0 File Offset: 0x0000DBE0
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000FA14 File Offset: 0x0000DC14
		public unsafe FilterDescriptor fltr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_fltr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FilterDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Sf2Patch.NativeFieldInfoPtr_fltr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_iniFilterFc;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_filterQ;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeFieldInfoPtr_initialAttn;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_keyOverride;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr_velOverride;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeFieldInfoPtr_keynumToModEnvHold;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_keynumToModEnvDecay;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_keynumToVolEnvHold;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_keynumToVolEnvDecay;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_pan;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_modLfoToPitch;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeFieldInfoPtr_vibLfoToPitch;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeFieldInfoPtr_modEnvToPitch;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeFieldInfoPtr_modLfoToFilterFc;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeFieldInfoPtr_modEnvToFilterFc;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeFieldInfoPtr_modLfoToVolume;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeFieldInfoPtr_gen;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_mod_env;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_vel_env;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeFieldInfoPtr_mod_lfo;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_vib_lfo;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_fltr;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Void_Sf2Region_AssetManager_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_LoadGen_Private_Void_Sf2Region_AssetManager_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_LoadEnvelopes_Private_Void_Sf2Region_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_LoadLfos_Private_Void_Sf2Region_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_LoadFilter_Private_Void_Sf2Region_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_CalculateModulator_Private_Static_Double_SourceTypeEnum_TransformEnum_DirectionEnum_PolarityEnum_Int32_Int32_Int32_0;
	}
}
