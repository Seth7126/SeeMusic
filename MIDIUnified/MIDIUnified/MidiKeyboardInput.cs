using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200001A RID: 26
public class MidiKeyboardInput : MonoBehaviour
{
	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000A3FC File Offset: 0x000085FC
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000A448 File Offset: 0x00008648
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942826, XrefRangeEnd = 942830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000A4A4 File Offset: 0x000086A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942830, XrefRangeEnd = 942834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000A500 File Offset: 0x00008700
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942834, XrefRangeEnd = 942838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000A544 File Offset: 0x00008744
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942838, XrefRangeEnd = 942857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000A588 File Offset: 0x00008788
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942857, XrefRangeEnd = 942861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000A5CC File Offset: 0x000087CC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 942875, RefRangeEnd = 942877, XrefRangeStart = 942861, XrefRangeEnd = 942875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void MuteTones()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_MuteTones_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000A610 File Offset: 0x00008810
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 942882, RefRangeEnd = 942883, XrefRangeStart = 942877, XrefRangeEnd = 942882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void KeyDown(int aMidiIdx)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aMidiIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_KeyDown_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000A664 File Offset: 0x00008864
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 942888, RefRangeEnd = 942889, XrefRangeStart = 942883, XrefRangeEnd = 942888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void KeyUp(int aMidiIdx)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aMidiIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_KeyUp_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000A6B8 File Offset: 0x000088B8
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 942905, RefRangeEnd = 942910, XrefRangeStart = 942889, XrefRangeEnd = 942905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendShortMessage(CommandEnum aCommand, int aData1, int aData2, int deviceId)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_SendShortMessage_Private_Void_CommandEnum_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000A748 File Offset: 0x00008948
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 942958, RefRangeEnd = 942959, XrefRangeStart = 942910, XrefRangeEnd = 942958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ProceedKeyboardInput()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr_ProceedKeyboardInput_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000A78C File Offset: 0x0000898C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942959, XrefRangeEnd = 943123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiKeyboardInput()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0000A7D8 File Offset: 0x000089D8
	// Note: this type is marked as 'beforefieldinit'.
	static MidiKeyboardInput()
	{
		Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiKeyboardInput");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr);
		MidiKeyboardInput.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "singleton");
		MidiKeyboardInput.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "OnInitialized");
		MidiKeyboardInput.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "id");
		MidiKeyboardInput.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "ShortMessageEvent");
		MidiKeyboardInput.NativeFieldInfoPtr_accidentalState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "accidentalState");
		MidiKeyboardInput.NativeFieldInfoPtr_ABCDEFGBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "ABCDEFGBindings");
		MidiKeyboardInput.NativeFieldInfoPtr_QUERTYBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "QUERTYBindings");
		MidiKeyboardInput.NativeFieldInfoPtr_keyBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, "keyBindings");
		MidiKeyboardInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663498);
		MidiKeyboardInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663499);
		MidiKeyboardInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663500);
		MidiKeyboardInput.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663501);
		MidiKeyboardInput.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663502);
		MidiKeyboardInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663503);
		MidiKeyboardInput.NativeMethodInfoPtr_MuteTones_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663504);
		MidiKeyboardInput.NativeMethodInfoPtr_KeyDown_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663505);
		MidiKeyboardInput.NativeMethodInfoPtr_KeyUp_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663506);
		MidiKeyboardInput.NativeMethodInfoPtr_SendShortMessage_Private_Void_CommandEnum_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663507);
		MidiKeyboardInput.NativeMethodInfoPtr_ProceedKeyboardInput_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663508);
		MidiKeyboardInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInput>.NativeClassPtr, 100663509);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00002160 File Offset: 0x00000360
	public MidiKeyboardInput(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000A998 File Offset: 0x00008B98
	// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000A9C3 File Offset: 0x00008BC3
	public unsafe static MidiKeyboardInput singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiKeyboardInput.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInput>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiKeyboardInput.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000A9D8 File Offset: 0x00008BD8
	// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000AA03 File Offset: 0x00008C03
	public unsafe static Action<MidiKeyboardInput> OnInitialized
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiKeyboardInput.NativeFieldInfoPtr_OnInitialized, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiKeyboardInput>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiKeyboardInput.NativeFieldInfoPtr_OnInitialized, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000AA18 File Offset: 0x00008C18
	// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000AA41 File Offset: 0x00008C41
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000AA68 File Offset: 0x00008C68
	// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000AA9C File Offset: 0x00008C9C
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000AAC4 File Offset: 0x00008CC4
	// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000AAEC File Offset: 0x00008CEC
	public unsafe MidiKeyboardInput.AccidentalState accidentalState
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_accidentalState);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_accidentalState)) = value;
		}
	}

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060001FA RID: 506 RVA: 0x0000AB10 File Offset: 0x00008D10
	// (set) Token: 0x060001FB RID: 507 RVA: 0x0000AB44 File Offset: 0x00008D44
	public unsafe MidiKeyboardInputBinding.KeyBindings ABCDEFGBindings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_ABCDEFGBindings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInputBinding.KeyBindings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_ABCDEFGBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x060001FC RID: 508 RVA: 0x0000AB6C File Offset: 0x00008D6C
	// (set) Token: 0x060001FD RID: 509 RVA: 0x0000ABA0 File Offset: 0x00008DA0
	public unsafe MidiKeyboardInputBinding.KeyBindings QUERTYBindings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_QUERTYBindings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInputBinding.KeyBindings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_QUERTYBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060001FE RID: 510 RVA: 0x0000ABC8 File Offset: 0x00008DC8
	// (set) Token: 0x060001FF RID: 511 RVA: 0x0000ABFC File Offset: 0x00008DFC
	public unsafe MidiKeyboardInputBinding.KeyBindings keyBindings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_keyBindings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInputBinding.KeyBindings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInput.NativeFieldInfoPtr_keyBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000144 RID: 324
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x04000145 RID: 325
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x04000146 RID: 326
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x04000147 RID: 327
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x04000148 RID: 328
	private static readonly IntPtr NativeFieldInfoPtr_accidentalState;

	// Token: 0x04000149 RID: 329
	private static readonly IntPtr NativeFieldInfoPtr_ABCDEFGBindings;

	// Token: 0x0400014A RID: 330
	private static readonly IntPtr NativeFieldInfoPtr_QUERTYBindings;

	// Token: 0x0400014B RID: 331
	private static readonly IntPtr NativeFieldInfoPtr_keyBindings;

	// Token: 0x0400014C RID: 332
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x0400014D RID: 333
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x0400014E RID: 334
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x0400014F RID: 335
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000150 RID: 336
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000151 RID: 337
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000152 RID: 338
	private static readonly IntPtr NativeMethodInfoPtr_MuteTones_Public_Void_0;

	// Token: 0x04000153 RID: 339
	private static readonly IntPtr NativeMethodInfoPtr_KeyDown_Private_Void_Int32_0;

	// Token: 0x04000154 RID: 340
	private static readonly IntPtr NativeMethodInfoPtr_KeyUp_Private_Void_Int32_0;

	// Token: 0x04000155 RID: 341
	private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Private_Void_CommandEnum_Int32_Int32_Int32_0;

	// Token: 0x04000156 RID: 342
	private static readonly IntPtr NativeMethodInfoPtr_ProceedKeyboardInput_Private_Void_0;

	// Token: 0x04000157 RID: 343
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200001B RID: 27
	public enum AccidentalState
	{
		// Token: 0x04000159 RID: 345
		none,
		// Token: 0x0400015A RID: 346
		sharp,
		// Token: 0x0400015B RID: 347
		flat = -1
	}
}
