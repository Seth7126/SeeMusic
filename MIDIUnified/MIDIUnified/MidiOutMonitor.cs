using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x02000055 RID: 85
public class MidiOutMonitor : MonoBehaviour
{
	// Token: 0x17000302 RID: 770
	// (get) Token: 0x0600090E RID: 2318 RVA: 0x00029FD0 File Offset: 0x000281D0
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600090F RID: 2319 RVA: 0x0002A01C File Offset: 0x0002821C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947994, XrefRangeEnd = 947998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000910 RID: 2320 RVA: 0x0002A078 File Offset: 0x00028278
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 947998, XrefRangeEnd = 948002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0002A0D4 File Offset: 0x000282D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948002, XrefRangeEnd = 948050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0002A118 File Offset: 0x00028318
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948050, XrefRangeEnd = 948054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0002A15C File Offset: 0x0002835C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948054, XrefRangeEnd = 948100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShortMessage(int aCommand, int aData1, int aData2, int deviceId)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0002A1EC File Offset: 0x000283EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948100, XrefRangeEnd = 948114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0002A268 File Offset: 0x00028468
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948114, XrefRangeEnd = 948126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0002A2E4 File Offset: 0x000284E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948126, XrefRangeEnd = 948139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0002A360 File Offset: 0x00028560
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948139, XrefRangeEnd = 948152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0002A3DC File Offset: 0x000285DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948152, XrefRangeEnd = 948163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiOutMonitor()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOutMonitor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0002A428 File Offset: 0x00028628
	// Note: this type is marked as 'beforefieldinit'.
	static MidiOutMonitor()
	{
		Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiOutMonitor");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr);
		MidiOutMonitor.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "id");
		MidiOutMonitor.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "singleton");
		MidiOutMonitor.NativeFieldInfoPtr_rawMessage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "rawMessage");
		MidiOutMonitor.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "command");
		MidiOutMonitor.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "channel");
		MidiOutMonitor.NativeFieldInfoPtr_noteOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "noteOn");
		MidiOutMonitor.NativeFieldInfoPtr_noteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "noteOff");
		MidiOutMonitor.NativeFieldInfoPtr_pedalOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "pedalOn");
		MidiOutMonitor.NativeFieldInfoPtr_pedalOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "pedalOff");
		MidiOutMonitor.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "ShortMessageEvent");
		MidiOutMonitor.NativeFieldInfoPtr_midiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "midiEvents");
		MidiOutMonitor.NativeFieldInfoPtr_shortMessageEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, "shortMessageEventHandler");
		MidiOutMonitor.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664251);
		MidiOutMonitor.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664252);
		MidiOutMonitor.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664253);
		MidiOutMonitor.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664254);
		MidiOutMonitor.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664255);
		MidiOutMonitor.NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664256);
		MidiOutMonitor.NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664257);
		MidiOutMonitor.NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664258);
		MidiOutMonitor.NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664259);
		MidiOutMonitor.NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664260);
		MidiOutMonitor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOutMonitor>.NativeClassPtr, 100664261);
	}

	// Token: 0x0600091A RID: 2330 RVA: 0x00002160 File Offset: 0x00000360
	public MidiOutMonitor(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002A624 File Offset: 0x00028824
	// (set) Token: 0x0600091C RID: 2332 RVA: 0x0002A64D File Offset: 0x0002884D
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002A674 File Offset: 0x00028874
	// (set) Token: 0x0600091E RID: 2334 RVA: 0x0002A69F File Offset: 0x0002889F
	public unsafe static MidiOutMonitor singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiOutMonitor.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiOutMonitor>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiOutMonitor.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x0600091F RID: 2335 RVA: 0x0002A6B4 File Offset: 0x000288B4
	// (set) Token: 0x06000920 RID: 2336 RVA: 0x0002A6DC File Offset: 0x000288DC
	public unsafe bool rawMessage
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_rawMessage);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_rawMessage)) = value;
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06000921 RID: 2337 RVA: 0x0002A700 File Offset: 0x00028900
	// (set) Token: 0x06000922 RID: 2338 RVA: 0x0002A728 File Offset: 0x00028928
	public unsafe bool command
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_command);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_command)) = value;
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002A74C File Offset: 0x0002894C
	// (set) Token: 0x06000924 RID: 2340 RVA: 0x0002A774 File Offset: 0x00028974
	public unsafe bool channel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_channel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_channel)) = value;
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06000925 RID: 2341 RVA: 0x0002A798 File Offset: 0x00028998
	// (set) Token: 0x06000926 RID: 2342 RVA: 0x0002A7C0 File Offset: 0x000289C0
	public unsafe bool noteOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_noteOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_noteOn)) = value;
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x06000927 RID: 2343 RVA: 0x0002A7E4 File Offset: 0x000289E4
	// (set) Token: 0x06000928 RID: 2344 RVA: 0x0002A80C File Offset: 0x00028A0C
	public unsafe bool noteOff
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_noteOff);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_noteOff)) = value;
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06000929 RID: 2345 RVA: 0x0002A830 File Offset: 0x00028A30
	// (set) Token: 0x0600092A RID: 2346 RVA: 0x0002A858 File Offset: 0x00028A58
	public unsafe bool pedalOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_pedalOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_pedalOn)) = value;
		}
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x0600092B RID: 2347 RVA: 0x0002A87C File Offset: 0x00028A7C
	// (set) Token: 0x0600092C RID: 2348 RVA: 0x0002A8A4 File Offset: 0x00028AA4
	public unsafe bool pedalOff
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_pedalOff);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_pedalOff)) = value;
		}
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002A8C8 File Offset: 0x00028AC8
	// (set) Token: 0x0600092E RID: 2350 RVA: 0x0002A8FC File Offset: 0x00028AFC
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x0600092F RID: 2351 RVA: 0x0002A924 File Offset: 0x00028B24
	// (set) Token: 0x06000930 RID: 2352 RVA: 0x0002A958 File Offset: 0x00028B58
	public unsafe MidiEvents midiEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_midiEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_midiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06000931 RID: 2353 RVA: 0x0002A980 File Offset: 0x00028B80
	// (set) Token: 0x06000932 RID: 2354 RVA: 0x0002A9B4 File Offset: 0x00028BB4
	public unsafe ShortMessageEventHandler shortMessageEventHandler
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_shortMessageEventHandler);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOutMonitor.NativeFieldInfoPtr_shortMessageEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000643 RID: 1603
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x04000644 RID: 1604
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x04000645 RID: 1605
	private static readonly IntPtr NativeFieldInfoPtr_rawMessage;

	// Token: 0x04000646 RID: 1606
	private static readonly IntPtr NativeFieldInfoPtr_command;

	// Token: 0x04000647 RID: 1607
	private static readonly IntPtr NativeFieldInfoPtr_channel;

	// Token: 0x04000648 RID: 1608
	private static readonly IntPtr NativeFieldInfoPtr_noteOn;

	// Token: 0x04000649 RID: 1609
	private static readonly IntPtr NativeFieldInfoPtr_noteOff;

	// Token: 0x0400064A RID: 1610
	private static readonly IntPtr NativeFieldInfoPtr_pedalOn;

	// Token: 0x0400064B RID: 1611
	private static readonly IntPtr NativeFieldInfoPtr_pedalOff;

	// Token: 0x0400064C RID: 1612
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x0400064D RID: 1613
	private static readonly IntPtr NativeFieldInfoPtr_midiEvents;

	// Token: 0x0400064E RID: 1614
	private static readonly IntPtr NativeFieldInfoPtr_shortMessageEventHandler;

	// Token: 0x0400064F RID: 1615
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x04000650 RID: 1616
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x04000651 RID: 1617
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x04000652 RID: 1618
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000653 RID: 1619
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000654 RID: 1620
	private static readonly IntPtr NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0;

	// Token: 0x04000655 RID: 1621
	private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Private_Void_Int32_Int32_Int32_0;

	// Token: 0x04000656 RID: 1622
	private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Private_Void_Int32_Int32_Int32_0;

	// Token: 0x04000657 RID: 1623
	private static readonly IntPtr NativeMethodInfoPtr_PedalOn_Private_Void_PedalEnum_Int32_Int32_0;

	// Token: 0x04000658 RID: 1624
	private static readonly IntPtr NativeMethodInfoPtr_PedalOff_Private_Void_PedalEnum_Int32_Int32_0;

	// Token: 0x04000659 RID: 1625
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
