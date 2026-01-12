using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class MidiPlayMakerInput : MonoBehaviour
{
	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000239 RID: 569 RVA: 0x0000BA10 File Offset: 0x00009C10
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000BA5C File Offset: 0x00009C5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943276, XrefRangeEnd = 943280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000BAB8 File Offset: 0x00009CB8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943280, XrefRangeEnd = 943284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000BB14 File Offset: 0x00009D14
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943284, XrefRangeEnd = 943307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000BB58 File Offset: 0x00009D58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943307, XrefRangeEnd = 943311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000BB9C File Offset: 0x00009D9C
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 943314, RefRangeEnd = 943323, XrefRangeStart = 943311, XrefRangeEnd = 943314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ChannelEnum GetMidiChannel()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_GetMidiChannel_Public_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0000BBEC File Offset: 0x00009DEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943323, XrefRangeEnd = 943329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetInstrument(ProgramEnum anInstrument, ChannelEnum aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref anInstrument;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000BC54 File Offset: 0x00009E54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943329, XrefRangeEnd = 943335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetInstrument(int anInstrument)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref anInstrument;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000BCA8 File Offset: 0x00009EA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943335, XrefRangeEnd = 943341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOn(int aNoteIndex, int aVolume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNoteIndex;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000BD10 File Offset: 0x00009F10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943341, XrefRangeEnd = 943347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOn(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, int aVolume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNote;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000BDA0 File Offset: 0x00009FA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943347, XrefRangeEnd = 943352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOff(int aNoteIndex)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNoteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0000BDF4 File Offset: 0x00009FF4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943352, XrefRangeEnd = 943358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void NoteOff(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aNote;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x0000BE70 File Offset: 0x0000A070
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943358, XrefRangeEnd = 943364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Pedal(int aPedal, int aValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPedal;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0000BED8 File Offset: 0x0000A0D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943364, XrefRangeEnd = 943370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Pedal(PedalEnum aPedal, int aValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPedal;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0000BF40 File Offset: 0x0000A140
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943370, XrefRangeEnd = 943376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendControl(ControllerEnum aControl, int aValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aControl;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943376, XrefRangeEnd = 943382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendControl(int aControl, int aValue)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aControl;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000C010 File Offset: 0x0000A210
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943382, XrefRangeEnd = 943387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AllSoundOff()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_AllSoundOff_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000C054 File Offset: 0x0000A254
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943387, XrefRangeEnd = 943392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetAllControllers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_ResetAllControllers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0000C098 File Offset: 0x0000A298
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943392, XrefRangeEnd = 943393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ShortMessageHelper(int aCommand, int aData1, int aData2, int deviceId)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_ShortMessageHelper_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0000C128 File Offset: 0x0000A328
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943422, RefRangeEnd = 943423, XrefRangeStart = 943393, XrefRangeEnd = 943422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SendShortMessage(int aCommand, int aData1, int aData2, int deviceId)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943423, XrefRangeEnd = 943434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiPlayMakerInput()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000C204 File Offset: 0x0000A404
	// Note: this type is marked as 'beforefieldinit'.
	static MidiPlayMakerInput()
	{
		Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiPlayMakerInput");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr);
		MidiPlayMakerInput.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "singleton");
		MidiPlayMakerInput.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "OnInitialized");
		MidiPlayMakerInput.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "id");
		MidiPlayMakerInput.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "ShortMessageEvent");
		MidiPlayMakerInput.NativeFieldInfoPtr_shortMessageEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "shortMessageEventHandler");
		MidiPlayMakerInput.NativeFieldInfoPtr_midiOutHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "midiOutHelper");
		MidiPlayMakerInput.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663530);
		MidiPlayMakerInput.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663531);
		MidiPlayMakerInput.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663532);
		MidiPlayMakerInput.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663533);
		MidiPlayMakerInput.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663534);
		MidiPlayMakerInput.NativeMethodInfoPtr_GetMidiChannel_Public_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663535);
		MidiPlayMakerInput.NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663536);
		MidiPlayMakerInput.NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663537);
		MidiPlayMakerInput.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663538);
		MidiPlayMakerInput.NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663539);
		MidiPlayMakerInput.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663540);
		MidiPlayMakerInput.NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663541);
		MidiPlayMakerInput.NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663542);
		MidiPlayMakerInput.NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663543);
		MidiPlayMakerInput.NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663544);
		MidiPlayMakerInput.NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663545);
		MidiPlayMakerInput.NativeMethodInfoPtr_AllSoundOff_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663546);
		MidiPlayMakerInput.NativeMethodInfoPtr_ResetAllControllers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663547);
		MidiPlayMakerInput.NativeMethodInfoPtr_ShortMessageHelper_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663548);
		MidiPlayMakerInput.NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663549);
		MidiPlayMakerInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, 100663550);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x00002160 File Offset: 0x00000360
	public MidiPlayMakerInput(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000250 RID: 592 RVA: 0x0000C450 File Offset: 0x0000A650
	// (set) Token: 0x06000251 RID: 593 RVA: 0x0000C47B File Offset: 0x0000A67B
	public unsafe static MidiPlayMakerInput singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiPlayMakerInput.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiPlayMakerInput>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiPlayMakerInput.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000252 RID: 594 RVA: 0x0000C490 File Offset: 0x0000A690
	// (set) Token: 0x06000253 RID: 595 RVA: 0x0000C4BB File Offset: 0x0000A6BB
	public unsafe static Action<MidiPlayMakerInput> OnInitialized
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiPlayMakerInput.NativeFieldInfoPtr_OnInitialized, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiPlayMakerInput>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiPlayMakerInput.NativeFieldInfoPtr_OnInitialized, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000254 RID: 596 RVA: 0x0000C4D0 File Offset: 0x0000A6D0
	// (set) Token: 0x06000255 RID: 597 RVA: 0x0000C4F9 File Offset: 0x0000A6F9
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000256 RID: 598 RVA: 0x0000C520 File Offset: 0x0000A720
	// (set) Token: 0x06000257 RID: 599 RVA: 0x0000C554 File Offset: 0x0000A754
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000258 RID: 600 RVA: 0x0000C57C File Offset: 0x0000A77C
	// (set) Token: 0x06000259 RID: 601 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
	public unsafe ShortMessageEventHandler shortMessageEventHandler
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_shortMessageEventHandler);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_shortMessageEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600025A RID: 602 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
	// (set) Token: 0x0600025B RID: 603 RVA: 0x0000C60C File Offset: 0x0000A80C
	public unsafe MidiPlayMakerInput.MidiOutHelper midiOutHelper
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_midiOutHelper);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiPlayMakerInput.MidiOutHelper>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.NativeFieldInfoPtr_midiOutHelper), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400017C RID: 380
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x0400017D RID: 381
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x0400017E RID: 382
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x0400017F RID: 383
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x04000180 RID: 384
	private static readonly IntPtr NativeFieldInfoPtr_shortMessageEventHandler;

	// Token: 0x04000181 RID: 385
	private static readonly IntPtr NativeFieldInfoPtr_midiOutHelper;

	// Token: 0x04000182 RID: 386
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x04000183 RID: 387
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x04000184 RID: 388
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x04000185 RID: 389
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04000186 RID: 390
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04000187 RID: 391
	private static readonly IntPtr NativeMethodInfoPtr_GetMidiChannel_Public_ChannelEnum_0;

	// Token: 0x04000188 RID: 392
	private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0;

	// Token: 0x04000189 RID: 393
	private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_0;

	// Token: 0x0400018A RID: 394
	private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_0;

	// Token: 0x0400018B RID: 395
	private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_0;

	// Token: 0x0400018C RID: 396
	private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Void_Int32_0;

	// Token: 0x0400018D RID: 397
	private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_0;

	// Token: 0x0400018E RID: 398
	private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_0;

	// Token: 0x0400018F RID: 399
	private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_0;

	// Token: 0x04000190 RID: 400
	private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_0;

	// Token: 0x04000191 RID: 401
	private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_0;

	// Token: 0x04000192 RID: 402
	private static readonly IntPtr NativeMethodInfoPtr_AllSoundOff_Public_Void_0;

	// Token: 0x04000193 RID: 403
	private static readonly IntPtr NativeMethodInfoPtr_ResetAllControllers_Public_Void_0;

	// Token: 0x04000194 RID: 404
	private static readonly IntPtr NativeMethodInfoPtr_ShortMessageHelper_Private_Void_Int32_Int32_Int32_Int32_0;

	// Token: 0x04000195 RID: 405
	private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0;

	// Token: 0x04000196 RID: 406
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000022 RID: 34
	public class MidiOutHelper : global::Il2CppSystem.Object
	{
		// Token: 0x0600025C RID: 604 RVA: 0x0000C634 File Offset: 0x0000A834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943268, XrefRangeEnd = 943272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C690 File Offset: 0x0000A890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943272, XrefRangeEnd = 943276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C6EC File Offset: 0x0000A8EC
		[CallerCount(0)]
		public unsafe void SetInstrument(ProgramEnum anInstrument, ChannelEnum aChannel = ChannelEnum.C0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anInstrument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C754 File Offset: 0x0000A954
		[CallerCount(0)]
		public unsafe void SetInstrument(int anInstrument, int aChannel = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anInstrument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		[CallerCount(0)]
		public unsafe void NoteOn(int aNoteIndex, int aVolume = 80, int aChannel = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C838 File Offset: 0x0000AA38
		[CallerCount(0)]
		public unsafe void NoteOn(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, int aVolume = 80, ChannelEnum aChannel = ChannelEnum.C0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		[CallerCount(0)]
		public unsafe void NoteOff(int aNoteIndex, int aChannel = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C940 File Offset: 0x0000AB40
		[CallerCount(0)]
		public unsafe void NoteOff(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, ChannelEnum aChannel = ChannelEnum.C0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		[CallerCount(0)]
		public unsafe void Pedal(int aPedal, int aValue, int aChannel = 0)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CA4C File Offset: 0x0000AC4C
		[CallerCount(0)]
		public unsafe void Pedal(PedalEnum aPedal, int aValue, ChannelEnum aChannel = ChannelEnum.C0)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		[CallerCount(0)]
		public unsafe void SendControl(ControllerEnum aControl, int aValue, ChannelEnum aChannel = ChannelEnum.C0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aControl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_ChannelEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CB44 File Offset: 0x0000AD44
		[CallerCount(0)]
		public unsafe void SendControl(int aControl, int aValue, int aChannel = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aControl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		[CallerCount(0)]
		public unsafe void AllSoundOff()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_AllSoundOff_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CC04 File Offset: 0x0000AE04
		[CallerCount(0)]
		public unsafe void ResetAllControllers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_ResetAllControllers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CC48 File Offset: 0x0000AE48
		[CallerCount(0)]
		public unsafe void SendShortMessage(int aCommand, int aData1, int aData2, int deviceId)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiOutHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CD24 File Offset: 0x0000AF24
		// Note: this type is marked as 'beforefieldinit'.
		static MidiOutHelper()
		{
			Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiPlayMakerInput>.NativeClassPtr, "MidiOutHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr);
			MidiPlayMakerInput.MidiOutHelper.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, "ShortMessageEvent");
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663551);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663552);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663553);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663554);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663555);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663556);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663557);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663558);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663559);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663560);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663561);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663562);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_AllSoundOff_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663563);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_ResetAllControllers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663564);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663565);
			MidiPlayMakerInput.MidiOutHelper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiPlayMakerInput.MidiOutHelper>.NativeClassPtr, 100663566);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiOutHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		public unsafe ShortMessageEventHandler ShortMessageEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.MidiOutHelper.NativeFieldInfoPtr_ShortMessageEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiPlayMakerInput.MidiOutHelper.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Void_ProgramEnum_ChannelEnum_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Void_Int32_Int32_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Void_Int32_Int32_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Void_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Void_PedalEnum_Int32_ChannelEnum_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Void_ControllerEnum_Int32_ChannelEnum_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_AllSoundOff_Public_Void_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllControllers_Public_Void_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
