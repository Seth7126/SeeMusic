using System;
using AudioSynthesis.Bank;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Patches;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x0200000D RID: 13
	public class Synthesizer : Object
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003598 File Offset: 0x00001798
		public unsafe Il2CppStructArray<float> WorkingBuffer
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_get_WorkingBuffer_Public_get_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000035F0 File Offset: 0x000017F0
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003640 File Offset: 0x00001840
		public unsafe float MixGain
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_get_MixGain_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1124009, RefRangeEnd = 1124010, XrefRangeStart = 1124009, XrefRangeEnd = 1124009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_set_MixGain_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003694 File Offset: 0x00001894
		public unsafe int SampleRate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000036E4 File Offset: 0x000018E4
		public unsafe int AudioChannels
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_get_AudioChannels_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003734 File Offset: 0x00001934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124055, RefRangeEnd = 1124056, XrefRangeStart = 1124010, XrefRangeEnd = 1124055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Synthesizer(int sampleRate, int audioChannels, int bufferSize, int bufferCount, int polyphony)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioChannels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref polyphony;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000037E0 File Offset: 0x000019E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124097, RefRangeEnd = 1124098, XrefRangeStart = 1124056, XrefRangeEnd = 1124097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadBank(IResource bankFile)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bankFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000383C File Offset: 0x00001A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124098, XrefRangeEnd = 1124110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadBank(PatchBank bank)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bank);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_LoadBank_Public_Void_PatchBank_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003898 File Offset: 0x00001A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124110, XrefRangeEnd = 1124113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnloadBank()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_UnloadBank_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000038DC File Offset: 0x00001ADC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124122, RefRangeEnd = 1124124, XrefRangeStart = 1124113, XrefRangeEnd = 1124122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetSynthControls()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_ResetSynthControls_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003920 File Offset: 0x00001B20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124125, RefRangeEnd = 1124126, XrefRangeStart = 1124124, XrefRangeEnd = 1124125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetPrograms()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_ResetPrograms_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003964 File Offset: 0x00001B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124129, RefRangeEnd = 1124130, XrefRangeStart = 1124126, XrefRangeEnd = 1124129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_GetNext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000039A8 File Offset: 0x00001BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124154, RefRangeEnd = 1124155, XrefRangeStart = 1124130, XrefRangeEnd = 1124154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillWorkingBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_FillWorkingBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000039EC File Offset: 0x00001BEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124185, RefRangeEnd = 1124186, XrefRangeStart = 1124155, XrefRangeEnd = 1124185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteOn(int channel, int note, int velocity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003A68 File Offset: 0x00001C68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124187, RefRangeEnd = 1124189, XrefRangeStart = 1124186, XrefRangeEnd = 1124187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteOff(int channel, int note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003AD0 File Offset: 0x00001CD0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1124199, RefRangeEnd = 1124205, XrefRangeStart = 1124189, XrefRangeEnd = 1124199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoteOffAll(bool immediate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref immediate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_NoteOffAll_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003B24 File Offset: 0x00001D24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1124229, RefRangeEnd = 1124231, XrefRangeStart = 1124205, XrefRangeEnd = 1124229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessMidiMessage(int channel, int command, int data1, int data2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref command;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003BB4 File Offset: 0x00001DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124231, XrefRangeEnd = 1124238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseAllHoldPedals()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_ReleaseAllHoldPedals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003BF8 File Offset: 0x00001DF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124245, RefRangeEnd = 1124246, XrefRangeStart = 1124238, XrefRangeEnd = 1124245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseHoldPedal(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Synthesizer.NativeMethodInfoPtr_ReleaseHoldPedal_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003C4C File Offset: 0x00001E4C
		// Note: this type is marked as 'beforefieldinit'.
		static Synthesizer()
		{
			Il2CppClassPointerStore<Synthesizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "Synthesizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr);
			Synthesizer.NativeFieldInfoPtr_InterpolationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "InterpolationMode");
			Synthesizer.NativeFieldInfoPtr_TwoPi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "TwoPi");
			Synthesizer.NativeFieldInfoPtr_HalfPi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "HalfPi");
			Synthesizer.NativeFieldInfoPtr_InverseSqrtOfTwo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "InverseSqrtOfTwo");
			Synthesizer.NativeFieldInfoPtr_DefaultLfoFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultLfoFrequency");
			Synthesizer.NativeFieldInfoPtr_DefaultModDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultModDepth");
			Synthesizer.NativeFieldInfoPtr_DefaultPolyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultPolyphony");
			Synthesizer.NativeFieldInfoPtr_MinPolyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "MinPolyphony");
			Synthesizer.NativeFieldInfoPtr_MaxPolyphony = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "MaxPolyphony");
			Synthesizer.NativeFieldInfoPtr_DefaultBlockSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultBlockSize");
			Synthesizer.NativeFieldInfoPtr_MaxBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "MaxBufferSize");
			Synthesizer.NativeFieldInfoPtr_MinBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "MinBufferSize");
			Synthesizer.NativeFieldInfoPtr_DenormLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DenormLimit");
			Synthesizer.NativeFieldInfoPtr_NonAudible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "NonAudible");
			Synthesizer.NativeFieldInfoPtr_MaxVoiceComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "MaxVoiceComponents");
			Synthesizer.NativeFieldInfoPtr_DefaultChannelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultChannelCount");
			Synthesizer.NativeFieldInfoPtr_DefaultKeyCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "DefaultKeyCount");
			Synthesizer.NativeFieldInfoPtr_sampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "sampleBuffer");
			Synthesizer.NativeFieldInfoPtr_voiceManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "voiceManager");
			Synthesizer.NativeFieldInfoPtr_audioChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "audioChannels");
			Synthesizer.NativeFieldInfoPtr_littleEndian = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "littleEndian");
			Synthesizer.NativeFieldInfoPtr_bank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "bank");
			Synthesizer.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "sampleRate");
			Synthesizer.NativeFieldInfoPtr_mainVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "mainVolume");
			Synthesizer.NativeFieldInfoPtr_synthGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "synthGain");
			Synthesizer.NativeFieldInfoPtr_microBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "microBufferSize");
			Synthesizer.NativeFieldInfoPtr_microBufferCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "microBufferCount");
			Synthesizer.NativeFieldInfoPtr_synthChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "synthChannels");
			Synthesizer.NativeFieldInfoPtr_midiEventQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "midiEventQueue");
			Synthesizer.NativeFieldInfoPtr_midiEventCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "midiEventCounts");
			Synthesizer.NativeFieldInfoPtr_layerList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, "layerList");
			Synthesizer.NativeMethodInfoPtr_get_WorkingBuffer_Public_get_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663330);
			Synthesizer.NativeMethodInfoPtr_get_MixGain_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663331);
			Synthesizer.NativeMethodInfoPtr_set_MixGain_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663332);
			Synthesizer.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663333);
			Synthesizer.NativeMethodInfoPtr_get_AudioChannels_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663334);
			Synthesizer.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663335);
			Synthesizer.NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663336);
			Synthesizer.NativeMethodInfoPtr_LoadBank_Public_Void_PatchBank_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663337);
			Synthesizer.NativeMethodInfoPtr_UnloadBank_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663338);
			Synthesizer.NativeMethodInfoPtr_ResetSynthControls_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663339);
			Synthesizer.NativeMethodInfoPtr_ResetPrograms_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663340);
			Synthesizer.NativeMethodInfoPtr_GetNext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663341);
			Synthesizer.NativeMethodInfoPtr_FillWorkingBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663342);
			Synthesizer.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663343);
			Synthesizer.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663344);
			Synthesizer.NativeMethodInfoPtr_NoteOffAll_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663345);
			Synthesizer.NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663346);
			Synthesizer.NativeMethodInfoPtr_ReleaseAllHoldPedals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663347);
			Synthesizer.NativeMethodInfoPtr_ReleaseHoldPedal_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Synthesizer>.NativeClassPtr, 100663348);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000245C File Offset: 0x0000065C
		public Synthesizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00004064 File Offset: 0x00002264
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00004082 File Offset: 0x00002282
		public unsafe static InterpolationEnum InterpolationMode
		{
			get
			{
				InterpolationEnum interpolationEnum;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_InterpolationMode, (void*)(&interpolationEnum));
				return interpolationEnum;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_InterpolationMode, (void*)(&value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004094 File Offset: 0x00002294
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000040B2 File Offset: 0x000022B2
		public unsafe static double TwoPi
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_TwoPi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_TwoPi, (void*)(&value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000040C4 File Offset: 0x000022C4
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000040E2 File Offset: 0x000022E2
		public unsafe static double HalfPi
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_HalfPi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_HalfPi, (void*)(&value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000040F4 File Offset: 0x000022F4
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00004112 File Offset: 0x00002312
		public unsafe static double InverseSqrtOfTwo
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_InverseSqrtOfTwo, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_InverseSqrtOfTwo, (void*)(&value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004124 File Offset: 0x00002324
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00004142 File Offset: 0x00002342
		public unsafe static double DefaultLfoFrequency
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultLfoFrequency, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultLfoFrequency, (void*)(&value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004154 File Offset: 0x00002354
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00004172 File Offset: 0x00002372
		public unsafe static int DefaultModDepth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultModDepth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultModDepth, (void*)(&value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00004184 File Offset: 0x00002384
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000041A2 File Offset: 0x000023A2
		public unsafe static int DefaultPolyphony
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultPolyphony, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultPolyphony, (void*)(&value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000041B4 File Offset: 0x000023B4
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000041D2 File Offset: 0x000023D2
		public unsafe static int MinPolyphony
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_MinPolyphony, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_MinPolyphony, (void*)(&value));
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000041E4 File Offset: 0x000023E4
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004202 File Offset: 0x00002402
		public unsafe static int MaxPolyphony
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_MaxPolyphony, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_MaxPolyphony, (void*)(&value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00004214 File Offset: 0x00002414
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00004232 File Offset: 0x00002432
		public unsafe static int DefaultBlockSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultBlockSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultBlockSize, (void*)(&value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004244 File Offset: 0x00002444
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00004262 File Offset: 0x00002462
		public unsafe static double MaxBufferSize
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_MaxBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_MaxBufferSize, (void*)(&value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004274 File Offset: 0x00002474
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00004292 File Offset: 0x00002492
		public unsafe static double MinBufferSize
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_MinBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_MinBufferSize, (void*)(&value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000042A4 File Offset: 0x000024A4
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000042C2 File Offset: 0x000024C2
		public unsafe static float DenormLimit
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DenormLimit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DenormLimit, (void*)(&value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000042D4 File Offset: 0x000024D4
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000042F2 File Offset: 0x000024F2
		public unsafe static float NonAudible
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_NonAudible, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_NonAudible, (void*)(&value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004304 File Offset: 0x00002504
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00004322 File Offset: 0x00002522
		public unsafe static int MaxVoiceComponents
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_MaxVoiceComponents, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_MaxVoiceComponents, (void*)(&value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004334 File Offset: 0x00002534
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00004352 File Offset: 0x00002552
		public unsafe static int DefaultChannelCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultChannelCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultChannelCount, (void*)(&value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004364 File Offset: 0x00002564
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00004382 File Offset: 0x00002582
		public unsafe static int DefaultKeyCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Synthesizer.NativeFieldInfoPtr_DefaultKeyCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Synthesizer.NativeFieldInfoPtr_DefaultKeyCount, (void*)(&value));
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00004394 File Offset: 0x00002594
		// (set) Token: 0x06000081 RID: 129 RVA: 0x000043C8 File Offset: 0x000025C8
		public unsafe Il2CppStructArray<float> sampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_sampleBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_sampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000043F0 File Offset: 0x000025F0
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004424 File Offset: 0x00002624
		public unsafe VoiceManager voiceManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_voiceManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VoiceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_voiceManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000444C File Offset: 0x0000264C
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004474 File Offset: 0x00002674
		public unsafe int audioChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_audioChannels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_audioChannels)) = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004498 File Offset: 0x00002698
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000044C0 File Offset: 0x000026C0
		public unsafe bool littleEndian
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_littleEndian);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_littleEndian)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000044E4 File Offset: 0x000026E4
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004518 File Offset: 0x00002718
		public unsafe PatchBank bank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_bank);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PatchBank>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_bank), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00004540 File Offset: 0x00002740
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00004568 File Offset: 0x00002768
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008C RID: 140 RVA: 0x0000458C File Offset: 0x0000278C
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000045B4 File Offset: 0x000027B4
		public unsafe float mainVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_mainVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_mainVolume)) = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000045D8 File Offset: 0x000027D8
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00004600 File Offset: 0x00002800
		public unsafe float synthGain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_synthGain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_synthGain)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00004624 File Offset: 0x00002824
		// (set) Token: 0x06000091 RID: 145 RVA: 0x0000464C File Offset: 0x0000284C
		public unsafe int microBufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_microBufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_microBufferSize)) = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004670 File Offset: 0x00002870
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00004698 File Offset: 0x00002898
		public unsafe int microBufferCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_microBufferCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_microBufferCount)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000046BC File Offset: 0x000028BC
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000046F0 File Offset: 0x000028F0
		public unsafe Il2CppReferenceArray<SynthParameters> synthChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_synthChannels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SynthParameters>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_synthChannels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004718 File Offset: 0x00002918
		// (set) Token: 0x06000097 RID: 151 RVA: 0x0000474C File Offset: 0x0000294C
		public unsafe Queue<MidiMessage> midiEventQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_midiEventQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<MidiMessage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_midiEventQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004774 File Offset: 0x00002974
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000047A8 File Offset: 0x000029A8
		public unsafe Il2CppStructArray<int> midiEventCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_midiEventCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_midiEventCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000047D0 File Offset: 0x000029D0
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00004804 File Offset: 0x00002A04
		public unsafe Il2CppReferenceArray<Patch> layerList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_layerList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Patch>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Synthesizer.NativeFieldInfoPtr_layerList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr_InterpolationMode;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeFieldInfoPtr_TwoPi;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_HalfPi;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_InverseSqrtOfTwo;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_DefaultLfoFrequency;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_DefaultModDepth;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_DefaultPolyphony;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_MinPolyphony;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_MaxPolyphony;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_DefaultBlockSize;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_MaxBufferSize;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_MinBufferSize;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_DenormLimit;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_NonAudible;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_MaxVoiceComponents;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_DefaultChannelCount;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_DefaultKeyCount;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_sampleBuffer;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_voiceManager;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_audioChannels;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr_littleEndian;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeFieldInfoPtr_bank;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_mainVolume;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_synthGain;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_microBufferSize;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeFieldInfoPtr_microBufferCount;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeFieldInfoPtr_synthChannels;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeFieldInfoPtr_midiEventQueue;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeFieldInfoPtr_midiEventCounts;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeFieldInfoPtr_layerList;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_get_WorkingBuffer_Public_get_Il2CppStructArray_1_Single_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_get_MixGain_Public_get_Single_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_set_MixGain_Public_set_Void_Single_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioChannels_Public_get_Int32_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_LoadBank_Public_Void_PatchBank_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_UnloadBank_Public_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_ResetSynthControls_Public_Void_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_ResetPrograms_Public_Void_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Public_Void_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_FillWorkingBuffer_Private_Void_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_NoteOffAll_Public_Void_Boolean_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseAllHoldPedals_Private_Void_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseHoldPedal_Private_Void_Int32_0;
	}
}
