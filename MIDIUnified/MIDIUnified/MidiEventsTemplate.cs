using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class MidiEventsTemplate : MonoBehaviour
{
	// Token: 0x06000945 RID: 2373 RVA: 0x0002AE54 File Offset: 0x00029054
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948238, XrefRangeEnd = 948284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x0002AE98 File Offset: 0x00029098
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948284, XrefRangeEnd = 948325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x0002AEDC File Offset: 0x000290DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948325, XrefRangeEnd = 948345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void RawMidi(int aCommand, int aData1, int aData2, int deviceId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aCommand;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_RawMidi_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x0002AF6C File Offset: 0x0002916C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948345, XrefRangeEnd = 948359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOn(int aNote, int aVolume, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNote;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x0002AFE8 File Offset: 0x000291E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948359, XrefRangeEnd = 948371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOff(int aNote, int aVolume, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNote;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0002B064 File Offset: 0x00029264
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948371, XrefRangeEnd = 948384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PedalOn(PedalEnum aPedal, int aValue, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPedal;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x0002B0E0 File Offset: 0x000292E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948384, XrefRangeEnd = 948397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PedalOff(PedalEnum aPedal, int aValue, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPedal;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x0002B15C File Offset: 0x0002935C
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ControllerEventHandler(ControllerEnum aControllerCommand, int aValue, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aControllerCommand;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr_ControllerEventHandler_Private_Void_ControllerEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x0002B1D8 File Offset: 0x000293D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948397, XrefRangeEnd = 948404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiEventsTemplate()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventsTemplate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0002B224 File Offset: 0x00029424
	// Note: this type is marked as 'beforefieldinit'.
	static MidiEventsTemplate()
	{
		Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiEventsTemplate");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr);
		MidiEventsTemplate.NativeFieldInfoPtr_hookMidiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookMidiOut");
		MidiEventsTemplate.NativeFieldInfoPtr_hookSequencer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookSequencer");
		MidiEventsTemplate.NativeFieldInfoPtr_hookKeyboard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookKeyboard");
		MidiEventsTemplate.NativeFieldInfoPtr_hookInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookInput");
		MidiEventsTemplate.NativeFieldInfoPtr_hookPlaymaker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookPlaymaker");
		MidiEventsTemplate.NativeFieldInfoPtr_hookSynthSequencer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "hookSynthSequencer");
		MidiEventsTemplate.NativeFieldInfoPtr_midiOutMonitor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiOutMonitor");
		MidiEventsTemplate.NativeFieldInfoPtr_midiSequencerScript = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiSequencerScript");
		MidiEventsTemplate.NativeFieldInfoPtr_midiKeyboardInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiKeyboardInput");
		MidiEventsTemplate.NativeFieldInfoPtr_midiInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiInput");
		MidiEventsTemplate.NativeFieldInfoPtr_midiPlayMakerInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiPlayMakerInput");
		MidiEventsTemplate.NativeFieldInfoPtr_rawMidi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "rawMidi");
		MidiEventsTemplate.NativeFieldInfoPtr_noteOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "noteOn");
		MidiEventsTemplate.NativeFieldInfoPtr_noteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "noteOff");
		MidiEventsTemplate.NativeFieldInfoPtr_pedalOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "pedalOn");
		MidiEventsTemplate.NativeFieldInfoPtr_pedalOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "pedalOff");
		MidiEventsTemplate.NativeFieldInfoPtr_midiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, "midiEvents");
		MidiEventsTemplate.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664268);
		MidiEventsTemplate.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664269);
		MidiEventsTemplate.NativeMethodInfoPtr_RawMidi_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664270);
		MidiEventsTemplate.NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664271);
		MidiEventsTemplate.NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664272);
		MidiEventsTemplate.NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664273);
		MidiEventsTemplate.NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664274);
		MidiEventsTemplate.NativeMethodInfoPtr_ControllerEventHandler_Private_Void_ControllerEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664275);
		MidiEventsTemplate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventsTemplate>.NativeClassPtr, 100664276);
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x00002160 File Offset: 0x00000360
	public MidiEventsTemplate(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06000950 RID: 2384 RVA: 0x0002B45C File Offset: 0x0002965C
	// (set) Token: 0x06000951 RID: 2385 RVA: 0x0002B484 File Offset: 0x00029684
	public unsafe bool hookMidiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookMidiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookMidiOut)) = value;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06000952 RID: 2386 RVA: 0x0002B4A8 File Offset: 0x000296A8
	// (set) Token: 0x06000953 RID: 2387 RVA: 0x0002B4D0 File Offset: 0x000296D0
	public unsafe bool hookSequencer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookSequencer);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookSequencer)) = value;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06000954 RID: 2388 RVA: 0x0002B4F4 File Offset: 0x000296F4
	// (set) Token: 0x06000955 RID: 2389 RVA: 0x0002B51C File Offset: 0x0002971C
	public unsafe bool hookKeyboard
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookKeyboard);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookKeyboard)) = value;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06000956 RID: 2390 RVA: 0x0002B540 File Offset: 0x00029740
	// (set) Token: 0x06000957 RID: 2391 RVA: 0x0002B568 File Offset: 0x00029768
	public unsafe bool hookInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookInput);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookInput)) = value;
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002B58C File Offset: 0x0002978C
	// (set) Token: 0x06000959 RID: 2393 RVA: 0x0002B5B4 File Offset: 0x000297B4
	public unsafe bool hookPlaymaker
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookPlaymaker);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookPlaymaker)) = value;
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x0600095A RID: 2394 RVA: 0x0002B5D8 File Offset: 0x000297D8
	// (set) Token: 0x0600095B RID: 2395 RVA: 0x0002B600 File Offset: 0x00029800
	public unsafe bool hookSynthSequencer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookSynthSequencer);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_hookSynthSequencer)) = value;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x0600095C RID: 2396 RVA: 0x0002B624 File Offset: 0x00029824
	// (set) Token: 0x0600095D RID: 2397 RVA: 0x0002B658 File Offset: 0x00029858
	public unsafe MidiOutMonitor midiOutMonitor
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiOutMonitor);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiOutMonitor>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiOutMonitor), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x0600095E RID: 2398 RVA: 0x0002B680 File Offset: 0x00029880
	// (set) Token: 0x0600095F RID: 2399 RVA: 0x0002B6B4 File Offset: 0x000298B4
	public unsafe MidiSeqKaraokeScript midiSequencerScript
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiSequencerScript);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiSequencerScript), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06000960 RID: 2400 RVA: 0x0002B6DC File Offset: 0x000298DC
	// (set) Token: 0x06000961 RID: 2401 RVA: 0x0002B710 File Offset: 0x00029910
	public unsafe MidiKeyboardInput midiKeyboardInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiKeyboardInput);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInput>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiKeyboardInput), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06000962 RID: 2402 RVA: 0x0002B738 File Offset: 0x00029938
	// (set) Token: 0x06000963 RID: 2403 RVA: 0x0002B76C File Offset: 0x0002996C
	public unsafe MidiInput midiInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiInput);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInput>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiInput), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06000964 RID: 2404 RVA: 0x0002B794 File Offset: 0x00029994
	// (set) Token: 0x06000965 RID: 2405 RVA: 0x0002B7C8 File Offset: 0x000299C8
	public unsafe MidiPlayMakerInput midiPlayMakerInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiPlayMakerInput);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiPlayMakerInput>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiPlayMakerInput), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06000966 RID: 2406 RVA: 0x0002B7F0 File Offset: 0x000299F0
	// (set) Token: 0x06000967 RID: 2407 RVA: 0x0002B818 File Offset: 0x00029A18
	public unsafe bool rawMidi
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_rawMidi);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_rawMidi)) = value;
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06000968 RID: 2408 RVA: 0x0002B83C File Offset: 0x00029A3C
	// (set) Token: 0x06000969 RID: 2409 RVA: 0x0002B864 File Offset: 0x00029A64
	public unsafe bool noteOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_noteOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_noteOn)) = value;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x0002B888 File Offset: 0x00029A88
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x0002B8B0 File Offset: 0x00029AB0
	public unsafe bool noteOff
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_noteOff);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_noteOff)) = value;
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x0002B8D4 File Offset: 0x00029AD4
	// (set) Token: 0x0600096D RID: 2413 RVA: 0x0002B8FC File Offset: 0x00029AFC
	public unsafe bool pedalOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_pedalOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_pedalOn)) = value;
		}
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x0600096E RID: 2414 RVA: 0x0002B920 File Offset: 0x00029B20
	// (set) Token: 0x0600096F RID: 2415 RVA: 0x0002B948 File Offset: 0x00029B48
	public unsafe bool pedalOff
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_pedalOff);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_pedalOff)) = value;
		}
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06000970 RID: 2416 RVA: 0x0002B96C File Offset: 0x00029B6C
	// (set) Token: 0x06000971 RID: 2417 RVA: 0x0002B9A0 File Offset: 0x00029BA0
	public unsafe MidiEvents midiEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventsTemplate.NativeFieldInfoPtr_midiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000665 RID: 1637
	private static readonly IntPtr NativeFieldInfoPtr_hookMidiOut;

	// Token: 0x04000666 RID: 1638
	private static readonly IntPtr NativeFieldInfoPtr_hookSequencer;

	// Token: 0x04000667 RID: 1639
	private static readonly IntPtr NativeFieldInfoPtr_hookKeyboard;

	// Token: 0x04000668 RID: 1640
	private static readonly IntPtr NativeFieldInfoPtr_hookInput;

	// Token: 0x04000669 RID: 1641
	private static readonly IntPtr NativeFieldInfoPtr_hookPlaymaker;

	// Token: 0x0400066A RID: 1642
	private static readonly IntPtr NativeFieldInfoPtr_hookSynthSequencer;

	// Token: 0x0400066B RID: 1643
	private static readonly IntPtr NativeFieldInfoPtr_midiOutMonitor;

	// Token: 0x0400066C RID: 1644
	private static readonly IntPtr NativeFieldInfoPtr_midiSequencerScript;

	// Token: 0x0400066D RID: 1645
	private static readonly IntPtr NativeFieldInfoPtr_midiKeyboardInput;

	// Token: 0x0400066E RID: 1646
	private static readonly IntPtr NativeFieldInfoPtr_midiInput;

	// Token: 0x0400066F RID: 1647
	private static readonly IntPtr NativeFieldInfoPtr_midiPlayMakerInput;

	// Token: 0x04000670 RID: 1648
	private static readonly IntPtr NativeFieldInfoPtr_rawMidi;

	// Token: 0x04000671 RID: 1649
	private static readonly IntPtr NativeFieldInfoPtr_noteOn;

	// Token: 0x04000672 RID: 1650
	private static readonly IntPtr NativeFieldInfoPtr_noteOff;

	// Token: 0x04000673 RID: 1651
	private static readonly IntPtr NativeFieldInfoPtr_pedalOn;

	// Token: 0x04000674 RID: 1652
	private static readonly IntPtr NativeFieldInfoPtr_pedalOff;

	// Token: 0x04000675 RID: 1653
	private static readonly IntPtr NativeFieldInfoPtr_midiEvents;

	// Token: 0x04000676 RID: 1654
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000677 RID: 1655
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000678 RID: 1656
	private static readonly IntPtr NativeMethodInfoPtr_RawMidi_Private_Void_Int32_Int32_Int32_Int32_0;

	// Token: 0x04000679 RID: 1657
	private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0;

	// Token: 0x0400067A RID: 1658
	private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0;

	// Token: 0x0400067B RID: 1659
	private static readonly IntPtr NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0;

	// Token: 0x0400067C RID: 1660
	private static readonly IntPtr NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0;

	// Token: 0x0400067D RID: 1661
	private static readonly IntPtr NativeMethodInfoPtr_ControllerEventHandler_Private_Void_ControllerEnum_Int32_Int32_0;

	// Token: 0x0400067E RID: 1662
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
