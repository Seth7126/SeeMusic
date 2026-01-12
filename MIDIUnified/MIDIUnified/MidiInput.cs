using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.MIDIUnified.Plugins;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class MidiInput : MonoBehaviour
{
	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000213 RID: 531 RVA: 0x0000AFD8 File Offset: 0x000091D8
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000B024 File Offset: 0x00009224
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943130, XrefRangeEnd = 943134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000B080 File Offset: 0x00009280
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943134, XrefRangeEnd = 943138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000B0DC File Offset: 0x000092DC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943145, RefRangeEnd = 943146, XrefRangeStart = 943138, XrefRangeEnd = 943145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void add_MidiBytesEvent(MidiInput.MidiBytesEventHandler value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_add_MidiBytesEvent_Public_Static_add_Void_MidiBytesEventHandler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0000B128 File Offset: 0x00009328
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943146, XrefRangeEnd = 943153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void remove_MidiBytesEvent(MidiInput.MidiBytesEventHandler value)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_remove_MidiBytesEvent_Public_Static_rem_Void_MidiBytesEventHandler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0000B174 File Offset: 0x00009374
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943153, XrefRangeEnd = 943172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000B1B8 File Offset: 0x000093B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943172, XrefRangeEnd = 943176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000B1FC File Offset: 0x000093FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943176, XrefRangeEnd = 943180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600021B RID: 539 RVA: 0x0000B240 File Offset: 0x00009440
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943180, XrefRangeEnd = 943184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LateUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600021C RID: 540 RVA: 0x0000B284 File Offset: 0x00009484
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943184, XrefRangeEnd = 943188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000B2C8 File Offset: 0x000094C8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943245, RefRangeEnd = 943246, XrefRangeStart = 943188, XrefRangeEnd = 943245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ProcessMidiMessage(MidiMessage midiMessage)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(midiMessage));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_MidiMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x0000B328 File Offset: 0x00009528
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 943260, RefRangeEnd = 943263, XrefRangeStart = 943246, XrefRangeEnd = 943260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ProcessMidiInMessages()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr_ProcessMidiInMessages_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0000B36C File Offset: 0x0000956C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943263, XrefRangeEnd = 943268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiInput()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInput>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0000B3B8 File Offset: 0x000095B8
	// Note: this type is marked as 'beforefieldinit'.
	static MidiInput()
	{
		Il2CppClassPointerStore<MidiInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiInput");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInput>.NativeClassPtr);
		MidiInput.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "singleton");
		MidiInput.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "OnInitialized");
		MidiInput.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "id");
		MidiInput.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "ShortMessageEvent");
		MidiInput.NativeFieldInfoPtr_MidiBytesEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "MidiBytesEvent");
		MidiInput.NativeFieldInfoPtr__volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "_volume");
		MidiInput.NativeFieldInfoPtr__command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "_command");
		MidiInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663513);
		MidiInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663514);
		MidiInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663515);
		MidiInput.NativeMethodInfoPtr_add_MidiBytesEvent_Public_Static_add_Void_MidiBytesEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663516);
		MidiInput.NativeMethodInfoPtr_remove_MidiBytesEvent_Public_Static_rem_Void_MidiBytesEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663517);
		MidiInput.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663518);
		MidiInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663519);
		MidiInput.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663520);
		MidiInput.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663521);
		MidiInput.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663522);
		MidiInput.NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_MidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663523);
		MidiInput.NativeMethodInfoPtr_ProcessMidiInMessages_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663524);
		MidiInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, 100663525);
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00002160 File Offset: 0x00000360
	public MidiInput(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000222 RID: 546 RVA: 0x0000B578 File Offset: 0x00009778
	// (set) Token: 0x06000223 RID: 547 RVA: 0x0000B5A3 File Offset: 0x000097A3
	public unsafe static MidiInput singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiInput.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInput>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiInput.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000224 RID: 548 RVA: 0x0000B5B8 File Offset: 0x000097B8
	// (set) Token: 0x06000225 RID: 549 RVA: 0x0000B5E3 File Offset: 0x000097E3
	public unsafe static Action<MidiInput> OnInitialized
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiInput.NativeFieldInfoPtr_OnInitialized, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiInput>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiInput.NativeFieldInfoPtr_OnInitialized, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x06000226 RID: 550 RVA: 0x0000B5F8 File Offset: 0x000097F8
	// (set) Token: 0x06000227 RID: 551 RVA: 0x0000B621 File Offset: 0x00009821
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000228 RID: 552 RVA: 0x0000B648 File Offset: 0x00009848
	// (set) Token: 0x06000229 RID: 553 RVA: 0x0000B67C File Offset: 0x0000987C
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x0600022A RID: 554 RVA: 0x0000B6A4 File Offset: 0x000098A4
	// (set) Token: 0x0600022B RID: 555 RVA: 0x0000B6CF File Offset: 0x000098CF
	public unsafe static MidiInput.MidiBytesEventHandler MidiBytesEvent
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiInput.NativeFieldInfoPtr_MidiBytesEvent, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInput.MidiBytesEventHandler>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiInput.NativeFieldInfoPtr_MidiBytesEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x0600022C RID: 556 RVA: 0x0000B6E4 File Offset: 0x000098E4
	// (set) Token: 0x0600022D RID: 557 RVA: 0x0000B70C File Offset: 0x0000990C
	public unsafe int _volume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr__volume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr__volume)) = value;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x0600022E RID: 558 RVA: 0x0000B730 File Offset: 0x00009930
	// (set) Token: 0x0600022F RID: 559 RVA: 0x0000B758 File Offset: 0x00009958
	public unsafe int _command
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr__command);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInput.NativeFieldInfoPtr__command)) = value;
		}
	}

	// Token: 0x04000164 RID: 356
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x04000165 RID: 357
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x04000166 RID: 358
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x04000167 RID: 359
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x04000168 RID: 360
	private static readonly IntPtr NativeFieldInfoPtr_MidiBytesEvent;

	// Token: 0x04000169 RID: 361
	private static readonly IntPtr NativeFieldInfoPtr__volume;

	// Token: 0x0400016A RID: 362
	private static readonly IntPtr NativeFieldInfoPtr__command;

	// Token: 0x0400016B RID: 363
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x0400016C RID: 364
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x0400016D RID: 365
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x0400016E RID: 366
	private static readonly IntPtr NativeMethodInfoPtr_add_MidiBytesEvent_Public_Static_add_Void_MidiBytesEventHandler_0;

	// Token: 0x0400016F RID: 367
	private static readonly IntPtr NativeMethodInfoPtr_remove_MidiBytesEvent_Public_Static_rem_Void_MidiBytesEventHandler_0;

	// Token: 0x04000170 RID: 368
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000171 RID: 369
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000172 RID: 370
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000173 RID: 371
	private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

	// Token: 0x04000174 RID: 372
	private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

	// Token: 0x04000175 RID: 373
	private static readonly IntPtr NativeMethodInfoPtr_ProcessMidiMessage_Public_Void_MidiMessage_0;

	// Token: 0x04000176 RID: 374
	private static readonly IntPtr NativeMethodInfoPtr_ProcessMidiInMessages_Private_Void_0;

	// Token: 0x04000177 RID: 375
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000020 RID: 32
	public sealed class MidiBytesEventHandler : MulticastDelegate
	{
		// Token: 0x06000230 RID: 560 RVA: 0x0000B77C File Offset: 0x0000997C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 560457, RefRangeEnd = 560460, XrefRangeStart = 560457, XrefRangeEnd = 560460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiBytesEventHandler(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000B7F4 File Offset: 0x000099F4
		[CallerCount(0)]
		public unsafe void Invoke(Il2CppStructArray<byte> bytes, int deviceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000B860 File Offset: 0x00009A60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943126, XrefRangeEnd = 943130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(Il2CppStructArray<byte> bytes, int deviceId, AsyncCallback callback, global::Il2CppSystem.Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000B910 File Offset: 0x00009B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000B96C File Offset: 0x00009B6C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiBytesEventHandler()
		{
			Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiInput>.NativeClassPtr, "MidiBytesEventHandler");
			MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr, 100663526);
			MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr, 100663527);
			MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr, 100663528);
			MidiInput.MidiBytesEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInput.MidiBytesEventHandler>.NativeClassPtr, 100663529);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000B9DD File Offset: 0x00009BDD
		public MidiBytesEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000B9E6 File Offset: 0x00009BE6
		public static implicit operator MidiInput.MidiBytesEventHandler(Action<Il2CppStructArray<byte>, int> A_0)
		{
			return DelegateSupport.ConvertDelegate<MidiInput.MidiBytesEventHandler>(A_0);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000B9EE File Offset: 0x00009BEE
		public static MidiInput.MidiBytesEventHandler operator +(MidiInput.MidiBytesEventHandler A_0, MidiInput.MidiBytesEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<MidiInput.MidiBytesEventHandler>();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000B9FC File Offset: 0x00009BFC
		public static MidiInput.MidiBytesEventHandler operator -(MidiInput.MidiBytesEventHandler A_0, MidiInput.MidiBytesEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<MidiInput.MidiBytesEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStructArray_1_Byte_Int32_AsyncCallback_Object_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}
