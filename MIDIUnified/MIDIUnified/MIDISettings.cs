using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200006E RID: 110
public class MIDISettings : Settings<MIDISettings>
{
	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x00031D8C File Offset: 0x0002FF8C
	public unsafe static bool IsDebug
	{
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 949482, RefRangeEnd = 949486, XrefRangeStart = 949479, XrefRangeEnd = 949482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.NativeMethodInfoPtr_get_IsDebug_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00031DD0 File Offset: 0x0002FFD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949486, XrefRangeEnd = 949500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MIDISettings()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x00031E1C File Offset: 0x0003001C
	// Note: this type is marked as 'beforefieldinit'.
	static MIDISettings()
	{
		Il2CppClassPointerStore<MIDISettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MIDISettings");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr);
		MIDISettings.NativeFieldInfoPtr_debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "debug");
		MIDISettings.NativeFieldInfoPtr_soundFontPersistentPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "soundFontPersistentPath");
		MIDISettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "initialize");
		MIDISettings.NativeFieldInfoPtr_appId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "appId");
		MIDISettings.NativeFieldInfoPtr_forceDefaultMidiIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "forceDefaultMidiIn");
		MIDISettings.NativeFieldInfoPtr_defaultMidiIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "defaultMidiIn");
		MIDISettings.NativeFieldInfoPtr_virtualIns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "virtualIns");
		MIDISettings.NativeFieldInfoPtr_forceDefaultMidiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "forceDefaultMidiOut");
		MIDISettings.NativeFieldInfoPtr_defaultMidiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "defaultMidiOut");
		MIDISettings.NativeFieldInfoPtr_virtualOuts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "virtualOuts");
		MIDISettings.NativeFieldInfoPtr_midiInOutExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "midiInOutExclusive");
		MIDISettings.NativeFieldInfoPtr_watchInfiniteLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "watchInfiniteLoop");
		MIDISettings.NativeFieldInfoPtr_infiniteLoopThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "infiniteLoopThreshold");
		MIDISettings.NativeFieldInfoPtr_synthChannelMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "synthChannelMask");
		MIDISettings.NativeFieldInfoPtr_channelMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "channelMask");
		MIDISettings.NativeFieldInfoPtr_ignoreProgramMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "ignoreProgramMessages");
		MIDISettings.NativeFieldInfoPtr_instrumentsSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "instrumentsSettings");
		MIDISettings.NativeFieldInfoPtr_inputSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "inputSettings");
		MIDISettings.NativeFieldInfoPtr_outputSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "outputSettings");
		MIDISettings.NativeFieldInfoPtr_keyboardSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "keyboardSettings");
		MIDISettings.NativeFieldInfoPtr_playmakerSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "playmakerSettings");
		MIDISettings.NativeMethodInfoPtr_get_IsDebug_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, 100664438);
		MIDISettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, 100664439);
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x00032018 File Offset: 0x00030218
	public MIDISettings(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00032024 File Offset: 0x00030224
	// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0003204C File Offset: 0x0003024C
	public unsafe bool debug
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_debug);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_debug)) = value;
		}
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00032070 File Offset: 0x00030270
	// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x00032090 File Offset: 0x00030290
	public unsafe static string soundFontPersistentPath
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MIDISettings.NativeFieldInfoPtr_soundFontPersistentPath, (void*)(&intPtr));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MIDISettings.NativeFieldInfoPtr_soundFontPersistentPath, IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x000320A8 File Offset: 0x000302A8
	// (set) Token: 0x06000AEA RID: 2794 RVA: 0x000320D0 File Offset: 0x000302D0
	public unsafe bool initialize
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_initialize);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_initialize)) = value;
		}
	}

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000320F4 File Offset: 0x000302F4
	// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0003211D File Offset: 0x0003031D
	public unsafe string appId
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_appId);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_appId), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x06000AED RID: 2797 RVA: 0x00032144 File Offset: 0x00030344
	// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0003216C File Offset: 0x0003036C
	public unsafe bool forceDefaultMidiIn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_forceDefaultMidiIn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_forceDefaultMidiIn)) = value;
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00032190 File Offset: 0x00030390
	// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x000321B8 File Offset: 0x000303B8
	public unsafe int defaultMidiIn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_defaultMidiIn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_defaultMidiIn)) = value;
		}
	}

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x000321DC File Offset: 0x000303DC
	// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00032210 File Offset: 0x00030410
	public unsafe Il2CppStringArray virtualIns
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_virtualIns);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_virtualIns), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00032238 File Offset: 0x00030438
	// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x00032260 File Offset: 0x00030460
	public unsafe bool forceDefaultMidiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_forceDefaultMidiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_forceDefaultMidiOut)) = value;
		}
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00032284 File Offset: 0x00030484
	// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x000322AC File Offset: 0x000304AC
	public unsafe int defaultMidiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_defaultMidiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_defaultMidiOut)) = value;
		}
	}

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x000322D0 File Offset: 0x000304D0
	// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00032304 File Offset: 0x00030504
	public unsafe Il2CppStringArray virtualOuts
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_virtualOuts);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_virtualOuts), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0003232C File Offset: 0x0003052C
	// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00032354 File Offset: 0x00030554
	public unsafe bool midiInOutExclusive
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_midiInOutExclusive);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_midiInOutExclusive)) = value;
		}
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00032378 File Offset: 0x00030578
	// (set) Token: 0x06000AFC RID: 2812 RVA: 0x000323A0 File Offset: 0x000305A0
	public unsafe bool watchInfiniteLoop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_watchInfiniteLoop);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_watchInfiniteLoop)) = value;
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06000AFD RID: 2813 RVA: 0x000323C4 File Offset: 0x000305C4
	// (set) Token: 0x06000AFE RID: 2814 RVA: 0x000323EC File Offset: 0x000305EC
	public unsafe int infiniteLoopThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_infiniteLoopThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_infiniteLoopThreshold)) = value;
		}
	}

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00032410 File Offset: 0x00030610
	// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00032438 File Offset: 0x00030638
	public unsafe int synthChannelMask
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_synthChannelMask);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_synthChannelMask)) = value;
		}
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0003245C File Offset: 0x0003065C
	// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00032484 File Offset: 0x00030684
	public unsafe int channelMask
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_channelMask);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_channelMask)) = value;
		}
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06000B03 RID: 2819 RVA: 0x000324A8 File Offset: 0x000306A8
	// (set) Token: 0x06000B04 RID: 2820 RVA: 0x000324D0 File Offset: 0x000306D0
	public unsafe bool ignoreProgramMessages
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_ignoreProgramMessages);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_ignoreProgramMessages)) = value;
		}
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x06000B05 RID: 2821 RVA: 0x000324F4 File Offset: 0x000306F4
	// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00032528 File Offset: 0x00030728
	public unsafe MIDISettings.MidiInstrumentsSettings instrumentsSettings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_instrumentsSettings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISettings.MidiInstrumentsSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_instrumentsSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00032550 File Offset: 0x00030750
	// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00032584 File Offset: 0x00030784
	public unsafe MIDISettings.MidiInputSettings inputSettings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_inputSettings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISettings.MidiInputSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_inputSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x06000B09 RID: 2825 RVA: 0x000325AC File Offset: 0x000307AC
	// (set) Token: 0x06000B0A RID: 2826 RVA: 0x000325E0 File Offset: 0x000307E0
	public unsafe MIDISettings.MidiOutputSettings outputSettings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_outputSettings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISettings.MidiOutputSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_outputSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00032608 File Offset: 0x00030808
	// (set) Token: 0x06000B0C RID: 2828 RVA: 0x0003263C File Offset: 0x0003083C
	public unsafe MIDISettings.MidiKeyboardInputSettings keyboardSettings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_keyboardSettings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISettings.MidiKeyboardInputSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_keyboardSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x06000B0D RID: 2829 RVA: 0x00032664 File Offset: 0x00030864
	// (set) Token: 0x06000B0E RID: 2830 RVA: 0x00032698 File Offset: 0x00030898
	public unsafe MIDISettings.MidiPlaymakerInputSettings playmakerSettings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_playmakerSettings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDISettings.MidiPlaymakerInputSettings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.NativeFieldInfoPtr_playmakerSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000776 RID: 1910
	private static readonly IntPtr NativeFieldInfoPtr_debug;

	// Token: 0x04000777 RID: 1911
	private static readonly IntPtr NativeFieldInfoPtr_soundFontPersistentPath;

	// Token: 0x04000778 RID: 1912
	private static readonly IntPtr NativeFieldInfoPtr_initialize;

	// Token: 0x04000779 RID: 1913
	private static readonly IntPtr NativeFieldInfoPtr_appId;

	// Token: 0x0400077A RID: 1914
	private static readonly IntPtr NativeFieldInfoPtr_forceDefaultMidiIn;

	// Token: 0x0400077B RID: 1915
	private static readonly IntPtr NativeFieldInfoPtr_defaultMidiIn;

	// Token: 0x0400077C RID: 1916
	private static readonly IntPtr NativeFieldInfoPtr_virtualIns;

	// Token: 0x0400077D RID: 1917
	private static readonly IntPtr NativeFieldInfoPtr_forceDefaultMidiOut;

	// Token: 0x0400077E RID: 1918
	private static readonly IntPtr NativeFieldInfoPtr_defaultMidiOut;

	// Token: 0x0400077F RID: 1919
	private static readonly IntPtr NativeFieldInfoPtr_virtualOuts;

	// Token: 0x04000780 RID: 1920
	private static readonly IntPtr NativeFieldInfoPtr_midiInOutExclusive;

	// Token: 0x04000781 RID: 1921
	private static readonly IntPtr NativeFieldInfoPtr_watchInfiniteLoop;

	// Token: 0x04000782 RID: 1922
	private static readonly IntPtr NativeFieldInfoPtr_infiniteLoopThreshold;

	// Token: 0x04000783 RID: 1923
	private static readonly IntPtr NativeFieldInfoPtr_synthChannelMask;

	// Token: 0x04000784 RID: 1924
	private static readonly IntPtr NativeFieldInfoPtr_channelMask;

	// Token: 0x04000785 RID: 1925
	private static readonly IntPtr NativeFieldInfoPtr_ignoreProgramMessages;

	// Token: 0x04000786 RID: 1926
	private static readonly IntPtr NativeFieldInfoPtr_instrumentsSettings;

	// Token: 0x04000787 RID: 1927
	private static readonly IntPtr NativeFieldInfoPtr_inputSettings;

	// Token: 0x04000788 RID: 1928
	private static readonly IntPtr NativeFieldInfoPtr_outputSettings;

	// Token: 0x04000789 RID: 1929
	private static readonly IntPtr NativeFieldInfoPtr_keyboardSettings;

	// Token: 0x0400078A RID: 1930
	private static readonly IntPtr NativeFieldInfoPtr_playmakerSettings;

	// Token: 0x0400078B RID: 1931
	private static readonly IntPtr NativeMethodInfoPtr_get_IsDebug_Public_Static_get_Boolean_0;

	// Token: 0x0400078C RID: 1932
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200006F RID: 111
	[Serializable]
	public class MidiInstrumentsSettings : Object
	{
		// Token: 0x06000B0F RID: 2831 RVA: 0x000326C0 File Offset: 0x000308C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949467, XrefRangeEnd = 949475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiInstrumentsSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.MidiInstrumentsSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0003270C File Offset: 0x0003090C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiInstrumentsSettings()
		{
			Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "MidiInstrumentsSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr);
			MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr, "initialize");
			MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_instruments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr, "instruments");
			MIDISettings.MidiInstrumentsSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings.MidiInstrumentsSettings>.NativeClassPtr, 100664441);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiInstrumentsSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00032774 File Offset: 0x00030974
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x0003279C File Offset: 0x0003099C
		public unsafe bool initialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_initialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_initialize)) = value;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x000327C0 File Offset: 0x000309C0
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x000327F4 File Offset: 0x000309F4
		public unsafe Il2CppStructArray<ProgramEnum> instruments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_instruments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ProgramEnum>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInstrumentsSettings.NativeFieldInfoPtr_instruments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeFieldInfoPtr_initialize;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeFieldInfoPtr_instruments;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000070 RID: 112
	[Serializable]
	public class MidiInputSettings : Object
	{
		// Token: 0x06000B16 RID: 2838 RVA: 0x0003281C File Offset: 0x00030A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949475, XrefRangeEnd = 949476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiInputSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.MidiInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00032868 File Offset: 0x00030A68
		// Note: this type is marked as 'beforefieldinit'.
		static MidiInputSettings()
		{
			Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "MidiInputSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr);
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "initialize");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "active");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "threaded");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "sleep");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_through = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "through");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "synth");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "midiOut");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_update = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "update");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_useCustomVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "useCustomVolume");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_customVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "customVolume");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_multiplyVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "multiplyVolume");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "midiChannel");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_cleanBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "cleanBuffer");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "logAll");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logShortMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "logShortMessages");
			MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logSystemMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, "logSystemMessages");
			MIDISettings.MidiInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings.MidiInputSettings>.NativeClassPtr, 100664442);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiInputSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x000329E8 File Offset: 0x00030BE8
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x00032A10 File Offset: 0x00030C10
		public unsafe bool initialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_initialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_initialize)) = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00032A34 File Offset: 0x00030C34
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00032A5C File Offset: 0x00030C5C
		public unsafe bool active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_active)) = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00032A80 File Offset: 0x00030C80
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00032AA8 File Offset: 0x00030CA8
		public unsafe bool threaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_threaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_threaded)) = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00032ACC File Offset: 0x00030CCC
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00032AF4 File Offset: 0x00030CF4
		public unsafe int sleep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_sleep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_sleep)) = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00032B18 File Offset: 0x00030D18
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00032B40 File Offset: 0x00030D40
		public unsafe bool through
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_through);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_through)) = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00032B64 File Offset: 0x00030D64
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x00032B8C File Offset: 0x00030D8C
		public unsafe bool synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_synth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_synth)) = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00032BB0 File Offset: 0x00030DB0
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x00032BD8 File Offset: 0x00030DD8
		public unsafe bool midiOut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiOut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiOut)) = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00032BFC File Offset: 0x00030DFC
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00032C24 File Offset: 0x00030E24
		public unsafe MIDISettings.MidiInputSettings.UpdateEnum update
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_update);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_update)) = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00032C48 File Offset: 0x00030E48
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00032C70 File Offset: 0x00030E70
		public unsafe bool useCustomVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_useCustomVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_useCustomVolume)) = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00032C94 File Offset: 0x00030E94
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00032CBC File Offset: 0x00030EBC
		public unsafe float customVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_customVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_customVolume)) = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00032CE0 File Offset: 0x00030EE0
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00032D08 File Offset: 0x00030F08
		public unsafe float multiplyVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_multiplyVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_multiplyVolume)) = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00032D2C File Offset: 0x00030F2C
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00032D54 File Offset: 0x00030F54
		public unsafe ChannelEnum midiChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_midiChannel)) = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00032D78 File Offset: 0x00030F78
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00032DA0 File Offset: 0x00030FA0
		public unsafe bool cleanBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_cleanBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_cleanBuffer)) = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00032DC4 File Offset: 0x00030FC4
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00032DEC File Offset: 0x00030FEC
		public unsafe bool logAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logAll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logAll)) = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00032E10 File Offset: 0x00031010
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00032E38 File Offset: 0x00031038
		public unsafe bool logShortMessages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logShortMessages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logShortMessages)) = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00032E5C File Offset: 0x0003105C
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00032E84 File Offset: 0x00031084
		public unsafe bool logSystemMessages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logSystemMessages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiInputSettings.NativeFieldInfoPtr_logSystemMessages)) = value;
			}
		}

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeFieldInfoPtr_initialize;

		// Token: 0x04000791 RID: 1937
		private static readonly IntPtr NativeFieldInfoPtr_active;

		// Token: 0x04000792 RID: 1938
		private static readonly IntPtr NativeFieldInfoPtr_threaded;

		// Token: 0x04000793 RID: 1939
		private static readonly IntPtr NativeFieldInfoPtr_sleep;

		// Token: 0x04000794 RID: 1940
		private static readonly IntPtr NativeFieldInfoPtr_through;

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeFieldInfoPtr_midiOut;

		// Token: 0x04000797 RID: 1943
		private static readonly IntPtr NativeFieldInfoPtr_update;

		// Token: 0x04000798 RID: 1944
		private static readonly IntPtr NativeFieldInfoPtr_useCustomVolume;

		// Token: 0x04000799 RID: 1945
		private static readonly IntPtr NativeFieldInfoPtr_customVolume;

		// Token: 0x0400079A RID: 1946
		private static readonly IntPtr NativeFieldInfoPtr_multiplyVolume;

		// Token: 0x0400079B RID: 1947
		private static readonly IntPtr NativeFieldInfoPtr_midiChannel;

		// Token: 0x0400079C RID: 1948
		private static readonly IntPtr NativeFieldInfoPtr_cleanBuffer;

		// Token: 0x0400079D RID: 1949
		private static readonly IntPtr NativeFieldInfoPtr_logAll;

		// Token: 0x0400079E RID: 1950
		private static readonly IntPtr NativeFieldInfoPtr_logShortMessages;

		// Token: 0x0400079F RID: 1951
		private static readonly IntPtr NativeFieldInfoPtr_logSystemMessages;

		// Token: 0x040007A0 RID: 1952
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000071 RID: 113
		public enum UpdateEnum
		{
			// Token: 0x040007A2 RID: 1954
			Update,
			// Token: 0x040007A3 RID: 1955
			LateUpdate,
			// Token: 0x040007A4 RID: 1956
			FixedUpdate
		}
	}

	// Token: 0x02000072 RID: 114
	[Serializable]
	public class MidiOutputSettings : Object
	{
		// Token: 0x06000B39 RID: 2873 RVA: 0x00032EA8 File Offset: 0x000310A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949476, XrefRangeEnd = 949477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiOutputSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.MidiOutputSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00032EF4 File Offset: 0x000310F4
		// Note: this type is marked as 'beforefieldinit'.
		static MidiOutputSettings()
		{
			Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "MidiOutputSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr);
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "active");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_threaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "threaded");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_sleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "sleep");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "synth");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "logAll");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logShortMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "logShortMessages");
			MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logSystemMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, "logSystemMessages");
			MIDISettings.MidiOutputSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings.MidiOutputSettings>.NativeClassPtr, 100664443);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiOutputSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00032FC0 File Offset: 0x000311C0
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00032FE8 File Offset: 0x000311E8
		public unsafe bool active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_active)) = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0003300C File Offset: 0x0003120C
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00033034 File Offset: 0x00031234
		public unsafe bool threaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_threaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_threaded)) = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00033058 File Offset: 0x00031258
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00033080 File Offset: 0x00031280
		public unsafe int sleep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_sleep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_sleep)) = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x000330A4 File Offset: 0x000312A4
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x000330CC File Offset: 0x000312CC
		public unsafe bool synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_synth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_synth)) = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x000330F0 File Offset: 0x000312F0
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00033118 File Offset: 0x00031318
		public unsafe bool logAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logAll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logAll)) = value;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x0003313C File Offset: 0x0003133C
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00033164 File Offset: 0x00031364
		public unsafe bool logShortMessages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logShortMessages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logShortMessages)) = value;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00033188 File Offset: 0x00031388
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x000331B0 File Offset: 0x000313B0
		public unsafe bool logSystemMessages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logSystemMessages);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiOutputSettings.NativeFieldInfoPtr_logSystemMessages)) = value;
			}
		}

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeFieldInfoPtr_active;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeFieldInfoPtr_threaded;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeFieldInfoPtr_sleep;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeFieldInfoPtr_logAll;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeFieldInfoPtr_logShortMessages;

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeFieldInfoPtr_logSystemMessages;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000073 RID: 115
	[Serializable]
	public class MidiKeyboardInputSettings : Object
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x000331D4 File Offset: 0x000313D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949477, XrefRangeEnd = 949478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiKeyboardInputSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.MidiKeyboardInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00033220 File Offset: 0x00031420
		// Note: this type is marked as 'beforefieldinit'.
		static MidiKeyboardInputSettings()
		{
			Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "MidiKeyboardInputSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr);
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "initialize");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "active");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "synth");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "midiOut");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardOctave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "keyboardOctave");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_updateKeyboardOctave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "updateKeyboardOctave");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_muteTonesWhenChangingOctave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "muteTonesWhenChangingOctave");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_customVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "customVolume");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "midiChannel");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "keyboardInputType");
			MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, "keyboardInputBinding");
			MIDISettings.MidiKeyboardInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings.MidiKeyboardInputSettings>.NativeClassPtr, 100664444);
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiKeyboardInputSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0003333C File Offset: 0x0003153C
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00033364 File Offset: 0x00031564
		public unsafe bool initialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_initialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_initialize)) = value;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00033388 File Offset: 0x00031588
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x000333B0 File Offset: 0x000315B0
		public unsafe bool active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_active)) = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x000333D4 File Offset: 0x000315D4
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x000333FC File Offset: 0x000315FC
		public unsafe bool synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_synth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_synth)) = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00033420 File Offset: 0x00031620
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00033448 File Offset: 0x00031648
		public unsafe bool midiOut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiOut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiOut)) = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0003346C File Offset: 0x0003166C
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x00033494 File Offset: 0x00031694
		public unsafe int keyboardOctave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardOctave);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardOctave)) = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000334B8 File Offset: 0x000316B8
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x000334E0 File Offset: 0x000316E0
		public unsafe bool updateKeyboardOctave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_updateKeyboardOctave);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_updateKeyboardOctave)) = value;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00033504 File Offset: 0x00031704
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x0003352C File Offset: 0x0003172C
		public unsafe bool muteTonesWhenChangingOctave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_muteTonesWhenChangingOctave);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_muteTonesWhenChangingOctave)) = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00033550 File Offset: 0x00031750
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00033578 File Offset: 0x00031778
		public unsafe float customVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_customVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_customVolume)) = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0003359C File Offset: 0x0003179C
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x000335C4 File Offset: 0x000317C4
		public unsafe ChannelEnum midiChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_midiChannel)) = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000335E8 File Offset: 0x000317E8
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x00033610 File Offset: 0x00031810
		public unsafe MIDISettings.MidiKeyboardInputSettings.KeyboardInputType keyboardInputType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputType)) = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00033634 File Offset: 0x00031834
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00033668 File Offset: 0x00031868
		public unsafe MidiKeyboardInputBinding keyboardInputBinding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputBinding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInputBinding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiKeyboardInputSettings.NativeFieldInfoPtr_keyboardInputBinding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeFieldInfoPtr_initialize;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeFieldInfoPtr_active;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeFieldInfoPtr_midiOut;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeFieldInfoPtr_keyboardOctave;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeFieldInfoPtr_updateKeyboardOctave;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeFieldInfoPtr_muteTonesWhenChangingOctave;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeFieldInfoPtr_customVolume;

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeFieldInfoPtr_midiChannel;

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr_keyboardInputType;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeFieldInfoPtr_keyboardInputBinding;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000074 RID: 116
		public enum KeyboardInputType
		{
			// Token: 0x040007BA RID: 1978
			EnumValue0,
			// Token: 0x040007BB RID: 1979
			EnumValue1,
			// Token: 0x040007BC RID: 1980
			Custom,
			// Token: 0x040007BD RID: 1981
			Undefined = 2147483647
		}
	}

	// Token: 0x02000075 RID: 117
	[Serializable]
	public class MidiPlaymakerInputSettings : Object
	{
		// Token: 0x06000B63 RID: 2915 RVA: 0x00033690 File Offset: 0x00031890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949478, XrefRangeEnd = 949479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiPlaymakerInputSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDISettings.MidiPlaymakerInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000336DC File Offset: 0x000318DC
		// Note: this type is marked as 'beforefieldinit'.
		static MidiPlaymakerInputSettings()
		{
			Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDISettings>.NativeClassPtr, "MidiPlaymakerInputSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr);
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_initialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "initialize");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_active = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "active");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_synth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "synth");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "midiOut");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "midiChannel");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_useCustomVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "useCustomVolume");
			MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_customVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, "customVolume");
			MIDISettings.MidiPlaymakerInputSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDISettings.MidiPlaymakerInputSettings>.NativeClassPtr, 100664445);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiPlaymakerInputSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x000337A8 File Offset: 0x000319A8
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x000337D0 File Offset: 0x000319D0
		public unsafe bool initialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_initialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_initialize)) = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x000337F4 File Offset: 0x000319F4
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0003381C File Offset: 0x00031A1C
		public unsafe bool active
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_active);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_active)) = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00033840 File Offset: 0x00031A40
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00033868 File Offset: 0x00031A68
		public unsafe bool synth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_synth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_synth)) = value;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0003388C File Offset: 0x00031A8C
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x000338B4 File Offset: 0x00031AB4
		public unsafe bool midiOut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiOut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiOut)) = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x000338D8 File Offset: 0x00031AD8
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00033900 File Offset: 0x00031B00
		public unsafe ChannelEnum midiChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_midiChannel)) = value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00033924 File Offset: 0x00031B24
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0003394C File Offset: 0x00031B4C
		public unsafe bool useCustomVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_useCustomVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_useCustomVolume)) = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00033970 File Offset: 0x00031B70
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00033998 File Offset: 0x00031B98
		public unsafe float customVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_customVolume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDISettings.MidiPlaymakerInputSettings.NativeFieldInfoPtr_customVolume)) = value;
			}
		}

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeFieldInfoPtr_initialize;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeFieldInfoPtr_active;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeFieldInfoPtr_synth;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeFieldInfoPtr_midiOut;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeFieldInfoPtr_midiChannel;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeFieldInfoPtr_useCustomVolume;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeFieldInfoPtr_customVolume;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
