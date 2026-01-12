using System;
using AudioSynthesis.Synthesis;
using ForieroEngine.Collections.NonBlocking;
using ForieroEngine.MIDIUnified.Synthesizer;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using UnityEngine;

// Token: 0x0200005F RID: 95
public class CSharpSynth : MonoBehaviour
{
	// Token: 0x17000342 RID: 834
	// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0002DF3C File Offset: 0x0002C13C
	// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0002DF84 File Offset: 0x0002C184
	public unsafe static CSharpSynth Instance
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948681, XrefRangeEnd = 948685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_get_Instance_Public_Static_get_CSharpSynth_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CSharpSynth>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948685, XrefRangeEnd = 948691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_CSharpSynth_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x0002DFD0 File Offset: 0x0002C1D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948691, XrefRangeEnd = 948728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x0002E014 File Offset: 0x0002C214
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948728, XrefRangeEnd = 948729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnApplicationQuit()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x0002E058 File Offset: 0x0002C258
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x0002E09C File Offset: 0x0002C29C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948740, RefRangeEnd = 948742, XrefRangeStart = 948729, XrefRangeEnd = 948740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CleanUp()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_CleanUp_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x0002E0E0 File Offset: 0x0002C2E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948742, XrefRangeEnd = 948747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDisable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0002E124 File Offset: 0x0002C324
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948747, XrefRangeEnd = 948752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnEnable()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0002E168 File Offset: 0x0002C368
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948752, XrefRangeEnd = 948757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x0002E1C0 File Offset: 0x0002C3C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948757, XrefRangeEnd = 948821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool InitSynth()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_InitSynth_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0002E210 File Offset: 0x0002C410
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948821, XrefRangeEnd = 948869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0002E27C File Offset: 0x0002C47C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948903, RefRangeEnd = 948904, XrefRangeStart = 948869, XrefRangeEnd = 948903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(bgClip);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref speed;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref semitone;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0002E310 File Offset: 0x0002C510
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948915, RefRangeEnd = 948916, XrefRangeStart = 948904, XrefRangeEnd = 948915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void StopRecording()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0002E354 File Offset: 0x0002C554
	// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0002E3A4 File Offset: 0x0002C5A4
	public unsafe float volume
	{
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 948921, RefRangeEnd = 948923, XrefRangeStart = 948916, XrefRangeEnd = 948921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_get_volume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948923, XrefRangeEnd = 948935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0002E3F8 File Offset: 0x0002C5F8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948966, RefRangeEnd = 948968, XrefRangeStart = 948935, XrefRangeEnd = 948966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StartSynthesizer(Synth.Settings settings)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref settings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_StartSynthesizer_Public_Static_Void_Settings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x0002E440 File Offset: 0x0002C640
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948989, RefRangeEnd = 948991, XrefRangeStart = 948968, XrefRangeEnd = 948989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void StopSynthesizer()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_StopSynthesizer_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0002E474 File Offset: 0x0002C674
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 949010, RefRangeEnd = 949012, XrefRangeStart = 948991, XrefRangeEnd = 949010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void SendShortMessage(byte Command, byte Data1, byte Data2)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref Command;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Byte_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0002E4E0 File Offset: 0x0002C6E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949012, XrefRangeEnd = 949017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void AllSoundOff()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr_AllSoundOff_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0002E514 File Offset: 0x0002C714
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949017, XrefRangeEnd = 949029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CSharpSynth()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x0002E560 File Offset: 0x0002C760
	// Note: this type is marked as 'beforefieldinit'.
	static CSharpSynth()
	{
		Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "CSharpSynth");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr);
		CSharpSynth.NativeFieldInfoPtr_field_Private_Static_CSharpSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "<Instance>k__BackingField");
		CSharpSynth.NativeFieldInfoPtr__audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_audioSource");
		CSharpSynth.NativeFieldInfoPtr__channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_channels");
		CSharpSynth.NativeFieldInfoPtr__bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_bufferSize");
		CSharpSynth.NativeFieldInfoPtr__numBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_numBuffers");
		CSharpSynth.NativeFieldInfoPtr__outputSampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_outputSampleRate");
		CSharpSynth.NativeFieldInfoPtr__soundBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_soundBank");
		CSharpSynth.NativeFieldInfoPtr__currentBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_currentBufferIndex");
		CSharpSynth.NativeFieldInfoPtr__currentBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_currentBuffer");
		CSharpSynth.NativeFieldInfoPtr__tempBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_tempBuffer");
		CSharpSynth.NativeFieldInfoPtr__midiMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_midiMessage");
		CSharpSynth.NativeFieldInfoPtr__synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_synth");
		CSharpSynth.NativeFieldInfoPtr__sampleRateDivider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_sampleRateDivider");
		CSharpSynth.NativeFieldInfoPtr__length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_length");
		CSharpSynth.NativeFieldInfoPtr__dataIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_dataIndex");
		CSharpSynth.NativeFieldInfoPtr_record = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "record");
		CSharpSynth.NativeFieldInfoPtr_fileStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "fileStream");
		CSharpSynth.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "settings");
		CSharpSynth.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "initialized");
		CSharpSynth.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "active");
		CSharpSynth.NativeFieldInfoPtr_isEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "isEnabled");
		CSharpSynth.NativeFieldInfoPtr_allSoundsOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "allSoundsOff");
		CSharpSynth.NativeFieldInfoPtr_queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "queue");
		CSharpSynth.NativeFieldInfoPtr__volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "_volume");
		CSharpSynth.NativeMethodInfoPtr_get_Instance_Public_Static_get_CSharpSynth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664352);
		CSharpSynth.NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_CSharpSynth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664353);
		CSharpSynth.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664354);
		CSharpSynth.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664355);
		CSharpSynth.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664356);
		CSharpSynth.NativeMethodInfoPtr_CleanUp_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664357);
		CSharpSynth.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664358);
		CSharpSynth.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664359);
		CSharpSynth.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664360);
		CSharpSynth.NativeMethodInfoPtr_InitSynth_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664361);
		CSharpSynth.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664362);
		CSharpSynth.NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664363);
		CSharpSynth.NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664364);
		CSharpSynth.NativeMethodInfoPtr_get_volume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664365);
		CSharpSynth.NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664366);
		CSharpSynth.NativeMethodInfoPtr_StartSynthesizer_Public_Static_Void_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664367);
		CSharpSynth.NativeMethodInfoPtr_StopSynthesizer_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664368);
		CSharpSynth.NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Byte_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664369);
		CSharpSynth.NativeMethodInfoPtr_AllSoundOff_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664370);
		CSharpSynth.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, 100664371);
	}

	// Token: 0x060009F9 RID: 2553 RVA: 0x00002160 File Offset: 0x00000360
	public CSharpSynth(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x060009FA RID: 2554 RVA: 0x0002E900 File Offset: 0x0002CB00
	// (set) Token: 0x060009FB RID: 2555 RVA: 0x0002E92B File Offset: 0x0002CB2B
	public unsafe static CSharpSynth field_Private_Static_CSharpSynth_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_field_Private_Static_CSharpSynth_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<CSharpSynth>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_field_Private_Static_CSharpSynth_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x060009FC RID: 2556 RVA: 0x0002E940 File Offset: 0x0002CB40
	// (set) Token: 0x060009FD RID: 2557 RVA: 0x0002E974 File Offset: 0x0002CB74
	public unsafe AudioSource _audioSource
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__audioSource);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x060009FE RID: 2558 RVA: 0x0002E99C File Offset: 0x0002CB9C
	// (set) Token: 0x060009FF RID: 2559 RVA: 0x0002E9C4 File Offset: 0x0002CBC4
	public unsafe int _channels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__channels);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__channels)) = value;
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0002E9E8 File Offset: 0x0002CBE8
	// (set) Token: 0x06000A01 RID: 2561 RVA: 0x0002EA10 File Offset: 0x0002CC10
	public unsafe int _bufferSize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__bufferSize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__bufferSize)) = value;
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0002EA34 File Offset: 0x0002CC34
	// (set) Token: 0x06000A03 RID: 2563 RVA: 0x0002EA5C File Offset: 0x0002CC5C
	public unsafe int _numBuffers
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__numBuffers);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__numBuffers)) = value;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0002EA80 File Offset: 0x0002CC80
	// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0002EAA8 File Offset: 0x0002CCA8
	public unsafe int _outputSampleRate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__outputSampleRate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__outputSampleRate)) = value;
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0002EACC File Offset: 0x0002CCCC
	// (set) Token: 0x06000A07 RID: 2567 RVA: 0x0002EAF5 File Offset: 0x0002CCF5
	public unsafe string _soundBank
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__soundBank);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__soundBank), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0002EB1C File Offset: 0x0002CD1C
	// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0002EB44 File Offset: 0x0002CD44
	public unsafe int _currentBufferIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__currentBufferIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__currentBufferIndex)) = value;
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x06000A0A RID: 2570 RVA: 0x0002EB68 File Offset: 0x0002CD68
	// (set) Token: 0x06000A0B RID: 2571 RVA: 0x0002EB9C File Offset: 0x0002CD9C
	public unsafe Il2CppStructArray<float> _currentBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__currentBuffer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__currentBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0002EBC4 File Offset: 0x0002CDC4
	// (set) Token: 0x06000A0D RID: 2573 RVA: 0x0002EBF8 File Offset: 0x0002CDF8
	public unsafe Il2CppStructArray<float> _tempBuffer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__tempBuffer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__tempBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0002EC20 File Offset: 0x0002CE20
	// (set) Token: 0x06000A0F RID: 2575 RVA: 0x0002EC48 File Offset: 0x0002CE48
	public unsafe MidiMessage _midiMessage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__midiMessage);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__midiMessage)) = value;
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0002EC6C File Offset: 0x0002CE6C
	// (set) Token: 0x06000A11 RID: 2577 RVA: 0x0002ECA0 File Offset: 0x0002CEA0
	public unsafe Synthesizer _synth
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__synth);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Synthesizer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__synth), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0002ECC8 File Offset: 0x0002CEC8
	// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0002ECF0 File Offset: 0x0002CEF0
	public unsafe int _sampleRateDivider
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__sampleRateDivider);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__sampleRateDivider)) = value;
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0002ED14 File Offset: 0x0002CF14
	// (set) Token: 0x06000A15 RID: 2581 RVA: 0x0002ED3C File Offset: 0x0002CF3C
	public unsafe int _length
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__length);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__length)) = value;
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x06000A16 RID: 2582 RVA: 0x0002ED60 File Offset: 0x0002CF60
	// (set) Token: 0x06000A17 RID: 2583 RVA: 0x0002ED88 File Offset: 0x0002CF88
	public unsafe int _dataIndex
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__dataIndex);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr__dataIndex)) = value;
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0002EDAC File Offset: 0x0002CFAC
	// (set) Token: 0x06000A19 RID: 2585 RVA: 0x0002EDD4 File Offset: 0x0002CFD4
	public unsafe bool record
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr_record);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr_record)) = value;
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0002EDF8 File Offset: 0x0002CFF8
	// (set) Token: 0x06000A1B RID: 2587 RVA: 0x0002EE2C File Offset: 0x0002D02C
	public unsafe FileStream fileStream
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr_fileStream);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.NativeFieldInfoPtr_fileStream), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002EE54 File Offset: 0x0002D054
	// (set) Token: 0x06000A1D RID: 2589 RVA: 0x0002EE72 File Offset: 0x0002D072
	public unsafe static Synth.Settings settings
	{
		get
		{
			Synth.Settings settings;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_settings, (void*)(&settings));
			return settings;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_settings, (void*)(&value));
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06000A1E RID: 2590 RVA: 0x0002EE84 File Offset: 0x0002D084
	// (set) Token: 0x06000A1F RID: 2591 RVA: 0x0002EEA2 File Offset: 0x0002D0A2
	public unsafe static bool initialized
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_initialized, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_initialized, (void*)(&value));
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06000A20 RID: 2592 RVA: 0x0002EEB4 File Offset: 0x0002D0B4
	// (set) Token: 0x06000A21 RID: 2593 RVA: 0x0002EED2 File Offset: 0x0002D0D2
	public unsafe static bool active
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_active, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_active, (void*)(&value));
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06000A22 RID: 2594 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
	// (set) Token: 0x06000A23 RID: 2595 RVA: 0x0002EF02 File Offset: 0x0002D102
	public unsafe static bool isEnabled
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_isEnabled, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_isEnabled, (void*)(&value));
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0002EF14 File Offset: 0x0002D114
	// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0002EF32 File Offset: 0x0002D132
	public unsafe static bool allSoundsOff
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_allSoundsOff, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_allSoundsOff, (void*)(&value));
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0002EF44 File Offset: 0x0002D144
	// (set) Token: 0x06000A27 RID: 2599 RVA: 0x0002EF6F File Offset: 0x0002D16F
	public unsafe static NonBlockingQueue<MidiMessage> queue
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr_queue, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NonBlockingQueue<MidiMessage>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr_queue, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0002EF84 File Offset: 0x0002D184
	// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0002EFA2 File Offset: 0x0002D1A2
	public unsafe static float _volume
	{
		get
		{
			float num;
			IL2CPP.il2cpp_field_static_get_value(CSharpSynth.NativeFieldInfoPtr__volume, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(CSharpSynth.NativeFieldInfoPtr__volume, (void*)(&value));
		}
	}

	// Token: 0x040006DD RID: 1757
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_CSharpSynth_0;

	// Token: 0x040006DE RID: 1758
	private static readonly IntPtr NativeFieldInfoPtr__audioSource;

	// Token: 0x040006DF RID: 1759
	private static readonly IntPtr NativeFieldInfoPtr__channels;

	// Token: 0x040006E0 RID: 1760
	private static readonly IntPtr NativeFieldInfoPtr__bufferSize;

	// Token: 0x040006E1 RID: 1761
	private static readonly IntPtr NativeFieldInfoPtr__numBuffers;

	// Token: 0x040006E2 RID: 1762
	private static readonly IntPtr NativeFieldInfoPtr__outputSampleRate;

	// Token: 0x040006E3 RID: 1763
	private static readonly IntPtr NativeFieldInfoPtr__soundBank;

	// Token: 0x040006E4 RID: 1764
	private static readonly IntPtr NativeFieldInfoPtr__currentBufferIndex;

	// Token: 0x040006E5 RID: 1765
	private static readonly IntPtr NativeFieldInfoPtr__currentBuffer;

	// Token: 0x040006E6 RID: 1766
	private static readonly IntPtr NativeFieldInfoPtr__tempBuffer;

	// Token: 0x040006E7 RID: 1767
	private static readonly IntPtr NativeFieldInfoPtr__midiMessage;

	// Token: 0x040006E8 RID: 1768
	private static readonly IntPtr NativeFieldInfoPtr__synth;

	// Token: 0x040006E9 RID: 1769
	private static readonly IntPtr NativeFieldInfoPtr__sampleRateDivider;

	// Token: 0x040006EA RID: 1770
	private static readonly IntPtr NativeFieldInfoPtr__length;

	// Token: 0x040006EB RID: 1771
	private static readonly IntPtr NativeFieldInfoPtr__dataIndex;

	// Token: 0x040006EC RID: 1772
	private static readonly IntPtr NativeFieldInfoPtr_record;

	// Token: 0x040006ED RID: 1773
	private static readonly IntPtr NativeFieldInfoPtr_fileStream;

	// Token: 0x040006EE RID: 1774
	private static readonly IntPtr NativeFieldInfoPtr_settings;

	// Token: 0x040006EF RID: 1775
	private static readonly IntPtr NativeFieldInfoPtr_initialized;

	// Token: 0x040006F0 RID: 1776
	private static readonly IntPtr NativeFieldInfoPtr_active;

	// Token: 0x040006F1 RID: 1777
	private static readonly IntPtr NativeFieldInfoPtr_isEnabled;

	// Token: 0x040006F2 RID: 1778
	private static readonly IntPtr NativeFieldInfoPtr_allSoundsOff;

	// Token: 0x040006F3 RID: 1779
	private static readonly IntPtr NativeFieldInfoPtr_queue;

	// Token: 0x040006F4 RID: 1780
	private static readonly IntPtr NativeFieldInfoPtr__volume;

	// Token: 0x040006F5 RID: 1781
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_CSharpSynth_0;

	// Token: 0x040006F6 RID: 1782
	private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Private_Static_set_Void_CSharpSynth_0;

	// Token: 0x040006F7 RID: 1783
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040006F8 RID: 1784
	private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

	// Token: 0x040006F9 RID: 1785
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x040006FA RID: 1786
	private static readonly IntPtr NativeMethodInfoPtr_CleanUp_Private_Void_0;

	// Token: 0x040006FB RID: 1787
	private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

	// Token: 0x040006FC RID: 1788
	private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

	// Token: 0x040006FD RID: 1789
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x040006FE RID: 1790
	private static readonly IntPtr NativeMethodInfoPtr_InitSynth_Private_Boolean_0;

	// Token: 0x040006FF RID: 1791
	private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

	// Token: 0x04000700 RID: 1792
	private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Virtual_Final_New_Void_AudioClip_Single_Single_Int32_0;

	// Token: 0x04000701 RID: 1793
	private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000702 RID: 1794
	private static readonly IntPtr NativeMethodInfoPtr_get_volume_Public_get_Single_0;

	// Token: 0x04000703 RID: 1795
	private static readonly IntPtr NativeMethodInfoPtr_set_volume_Public_set_Void_Single_0;

	// Token: 0x04000704 RID: 1796
	private static readonly IntPtr NativeMethodInfoPtr_StartSynthesizer_Public_Static_Void_Settings_0;

	// Token: 0x04000705 RID: 1797
	private static readonly IntPtr NativeMethodInfoPtr_StopSynthesizer_Public_Static_Void_0;

	// Token: 0x04000706 RID: 1798
	private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Void_Byte_Byte_Byte_0;

	// Token: 0x04000707 RID: 1799
	private static readonly IntPtr NativeMethodInfoPtr_AllSoundOff_Public_Static_Void_0;

	// Token: 0x04000708 RID: 1800
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000060 RID: 96
	public class MFile : global::Il2CppSystem.Object
	{
		// Token: 0x06000A2A RID: 2602 RVA: 0x0002EFB4 File Offset: 0x0002D1B4
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MFile(Il2CppStructArray<byte> file, string fileName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fileName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0002F030 File Offset: 0x0002D230
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0002F07C File Offset: 0x0002D27C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool DeleteAllowed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_DeleteAllowed_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0002F0CC File Offset: 0x0002D2CC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ReadAllowed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_ReadAllowed_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0002F11C File Offset: 0x0002D31C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool WriteAllowed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_WriteAllowed_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0002F16C File Offset: 0x0002D36C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DeleteResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_DeleteResource_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0002F1B0 File Offset: 0x0002D3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948647, XrefRangeEnd = 948651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Stream OpenResourceForRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_OpenResourceForRead_Public_Virtual_Final_New_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0002F208 File Offset: 0x0002D408
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Stream OpenResourceForWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.MFile.NativeMethodInfoPtr_OpenResourceForWrite_Public_Virtual_Final_New_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0002F260 File Offset: 0x0002D460
		// Note: this type is marked as 'beforefieldinit'.
		static MFile()
		{
			Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "MFile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr);
			CSharpSynth.MFile.NativeFieldInfoPtr__file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, "_file");
			CSharpSynth.MFile.NativeFieldInfoPtr__fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, "_fileName");
			CSharpSynth.MFile.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664373);
			CSharpSynth.MFile.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664374);
			CSharpSynth.MFile.NativeMethodInfoPtr_DeleteAllowed_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664375);
			CSharpSynth.MFile.NativeMethodInfoPtr_ReadAllowed_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664376);
			CSharpSynth.MFile.NativeMethodInfoPtr_WriteAllowed_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664377);
			CSharpSynth.MFile.NativeMethodInfoPtr_DeleteResource_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664378);
			CSharpSynth.MFile.NativeMethodInfoPtr_OpenResourceForRead_Public_Virtual_Final_New_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664379);
			CSharpSynth.MFile.NativeMethodInfoPtr_OpenResourceForWrite_Public_Virtual_Final_New_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.MFile>.NativeClassPtr, 100664380);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x000024BB File Offset: 0x000006BB
		public MFile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002F354 File Offset: 0x0002D554
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x0002F388 File Offset: 0x0002D588
		public unsafe Il2CppStructArray<byte> _file
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.MFile.NativeFieldInfoPtr__file);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.MFile.NativeFieldInfoPtr__file), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0002F3B0 File Offset: 0x0002D5B0
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0002F3D9 File Offset: 0x0002D5D9
		public unsafe string _fileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.MFile.NativeFieldInfoPtr__fileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth.MFile.NativeFieldInfoPtr__fileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeFieldInfoPtr__file;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeFieldInfoPtr__fileName;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAllowed_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllowed_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllowed_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_DeleteResource_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeMethodInfoPtr_OpenResourceForRead_Public_Virtual_Final_New_Stream_0;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr_OpenResourceForWrite_Public_Virtual_Final_New_Stream_0;
	}

	// Token: 0x02000061 RID: 97
	[ObfuscatedName("CSharpSynth/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000A38 RID: 2616 RVA: 0x0002F400 File Offset: 0x0002D600
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002F44C File Offset: 0x0002D64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948651, XrefRangeEnd = 948655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Start_b__24_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__24_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002F49C File Offset: 0x0002D69C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
		{
			Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
			CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
			CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__24_0");
			CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664382);
			CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__24_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664383);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0002F518 File Offset: 0x0002D718
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x0002F543 File Offset: 0x0002D743
		public unsafe static CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0002F558 File Offset: 0x0002D758
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x0002F583 File Offset: 0x0002D783
		public unsafe static Func<bool> __9__24_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CSharpSynth.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__24_0_Internal_Boolean_0;
	}

	// Token: 0x02000062 RID: 98
	[ObfuscatedName("CSharpSynth/<Start>d__24")]
	public sealed class _Start_d__24 : global::Il2CppSystem.Object
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x0002F598 File Offset: 0x0002D798
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__24(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002F63C File Offset: 0x0002D83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948655, XrefRangeEnd = 948675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0002F68C File Offset: 0x0002D88C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002F6E4 File Offset: 0x0002D8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948675, XrefRangeEnd = 948681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0002F728 File Offset: 0x0002D928
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002F780 File Offset: 0x0002D980
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__24()
		{
			Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CSharpSynth>.NativeClassPtr, "<Start>d__24");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr);
			CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, "<>1__state");
			CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, "<>2__current");
			CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Public_CSharpSynth_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, "<>4__this");
			CSharpSynth._Start_d__24.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664384);
			CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664385);
			CSharpSynth._Start_d__24.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664386);
			CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664387);
			CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664388);
			CSharpSynth._Start_d__24.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSharpSynth._Start_d__24>.NativeClassPtr, 100664389);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000024BB File Offset: 0x000006BB
		public _Start_d__24(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0002F860 File Offset: 0x0002DA60
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0002F888 File Offset: 0x0002DA88
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0002F8AC File Offset: 0x0002DAAC
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0002F8E0 File Offset: 0x0002DAE0
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0002F908 File Offset: 0x0002DB08
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x0002F93C File Offset: 0x0002DB3C
		public unsafe CSharpSynth field_Public_CSharpSynth_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Public_CSharpSynth_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CSharpSynth>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CSharpSynth._Start_d__24.NativeFieldInfoPtr_field_Public_CSharpSynth_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_CSharpSynth_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
