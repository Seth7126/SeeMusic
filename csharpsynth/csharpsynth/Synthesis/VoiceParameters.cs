using System;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x0200001A RID: 26
	public class VoiceParameters : Object
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000690C File Offset: 0x00004B0C
		public unsafe float CombinedVolume
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceParameters.NativeMethodInfoPtr_get_CombinedVolume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000695C File Offset: 0x00004B5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124588, RefRangeEnd = 1124590, XrefRangeStart = 1124539, XrefRangeEnd = 1124588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VoiceParameters()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000069A8 File Offset: 0x00004BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124590, XrefRangeEnd = 1124591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceParameters.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000069EC File Offset: 0x00004BEC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1124592, RefRangeEnd = 1124596, XrefRangeStart = 1124591, XrefRangeEnd = 1124592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MixMonoToMonoInterp(int startIndex, float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceParameters.NativeMethodInfoPtr_MixMonoToMonoInterp_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006A54 File Offset: 0x00004C54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1124597, RefRangeEnd = 1124601, XrefRangeStart = 1124596, XrefRangeEnd = 1124597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MixMonoToStereoInterp(int startIndex, float leftVol, float rightVol)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftVol;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightVol;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VoiceParameters.NativeMethodInfoPtr_MixMonoToStereoInterp_Public_Void_Int32_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006AD0 File Offset: 0x00004CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124601, XrefRangeEnd = 1124625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VoiceParameters.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006B28 File Offset: 0x00004D28
		// Note: this type is marked as 'beforefieldinit'.
		static VoiceParameters()
		{
			Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "VoiceParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr);
			VoiceParameters.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "channel");
			VoiceParameters.NativeFieldInfoPtr_note = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "note");
			VoiceParameters.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "velocity");
			VoiceParameters.NativeFieldInfoPtr_noteOffPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "noteOffPending");
			VoiceParameters.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "state");
			VoiceParameters.NativeFieldInfoPtr_pitchOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "pitchOffset");
			VoiceParameters.NativeFieldInfoPtr_volOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "volOffset");
			VoiceParameters.NativeFieldInfoPtr_blockBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "blockBuffer");
			VoiceParameters.NativeFieldInfoPtr_pData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "pData");
			VoiceParameters.NativeFieldInfoPtr_synthParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "synthParams");
			VoiceParameters.NativeFieldInfoPtr_generatorParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "generatorParams");
			VoiceParameters.NativeFieldInfoPtr_envelopes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "envelopes");
			VoiceParameters.NativeFieldInfoPtr_filters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "filters");
			VoiceParameters.NativeFieldInfoPtr_lfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "lfos");
			VoiceParameters.NativeFieldInfoPtr_mix1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "mix1");
			VoiceParameters.NativeFieldInfoPtr_mix2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, "mix2");
			VoiceParameters.NativeMethodInfoPtr_get_CombinedVolume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663393);
			VoiceParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663394);
			VoiceParameters.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663395);
			VoiceParameters.NativeMethodInfoPtr_MixMonoToMonoInterp_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663396);
			VoiceParameters.NativeMethodInfoPtr_MixMonoToStereoInterp_Public_Void_Int32_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663397);
			VoiceParameters.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VoiceParameters>.NativeClassPtr, 100663398);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000245C File Offset: 0x0000065C
		public VoiceParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006D10 File Offset: 0x00004F10
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00006D38 File Offset: 0x00004F38
		public unsafe int channel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_channel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_channel)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006D5C File Offset: 0x00004F5C
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00006D84 File Offset: 0x00004F84
		public unsafe int note
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_note);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_note)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00006DA8 File Offset: 0x00004FA8
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00006DD0 File Offset: 0x00004FD0
		public unsafe int velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_velocity)) = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006DF4 File Offset: 0x00004FF4
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00006E1C File Offset: 0x0000501C
		public unsafe bool noteOffPending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_noteOffPending);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_noteOffPending)) = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00006E40 File Offset: 0x00005040
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00006E68 File Offset: 0x00005068
		public unsafe VoiceStateEnum state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00006E8C File Offset: 0x0000508C
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00006EB4 File Offset: 0x000050B4
		public unsafe int pitchOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_pitchOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_pitchOffset)) = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006ED8 File Offset: 0x000050D8
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00006F00 File Offset: 0x00005100
		public unsafe float volOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_volOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_volOffset)) = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00006F24 File Offset: 0x00005124
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00006F58 File Offset: 0x00005158
		public unsafe Il2CppStructArray<float> blockBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_blockBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_blockBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00006F80 File Offset: 0x00005180
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00006FB4 File Offset: 0x000051B4
		public unsafe Il2CppStructArray<UnionData> pData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_pData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnionData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_pData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00006FDC File Offset: 0x000051DC
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00007010 File Offset: 0x00005210
		public unsafe SynthParameters synthParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_synthParams);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynthParameters>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_synthParams), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00007038 File Offset: 0x00005238
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000706C File Offset: 0x0000526C
		public unsafe Il2CppReferenceArray<GeneratorParameters> generatorParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_generatorParams);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GeneratorParameters>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_generatorParams), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007094 File Offset: 0x00005294
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000070C8 File Offset: 0x000052C8
		public unsafe Il2CppReferenceArray<Envelope> envelopes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_envelopes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Envelope>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_envelopes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000070F0 File Offset: 0x000052F0
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00007124 File Offset: 0x00005324
		public unsafe Il2CppReferenceArray<Filter> filters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_filters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Filter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_filters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000714C File Offset: 0x0000534C
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00007180 File Offset: 0x00005380
		public unsafe Il2CppReferenceArray<Lfo> lfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_lfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Lfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_lfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000071A8 File Offset: 0x000053A8
		// (set) Token: 0x0600013C RID: 316 RVA: 0x000071D0 File Offset: 0x000053D0
		public unsafe float mix1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_mix1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_mix1)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000071F4 File Offset: 0x000053F4
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000721C File Offset: 0x0000541C
		public unsafe float mix2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_mix2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VoiceParameters.NativeFieldInfoPtr_mix2)) = value;
			}
		}

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_channel;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_note;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_noteOffPending;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_pitchOffset;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeFieldInfoPtr_volOffset;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr_blockBuffer;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr_pData;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_synthParams;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_generatorParams;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_envelopes;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_filters;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_lfos;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_mix1;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_mix2;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_get_CombinedVolume_Public_get_Single_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_MixMonoToMonoInterp_Public_Void_Int32_Single_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_MixMonoToStereoInterp_Public_Void_Int32_Single_Single_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
