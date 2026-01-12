using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x0200000B RID: 11
public class SynthReaction : MonoBehaviour
{
	// Token: 0x0600009C RID: 156 RVA: 0x00004834 File Offset: 0x00002A34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942279, XrefRangeEnd = 942283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnPointerUp(PointerEventData eventData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthReaction.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00004890 File Offset: 0x00002A90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942283, XrefRangeEnd = 942287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnPointerDown(PointerEventData eventData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthReaction.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000048EC File Offset: 0x00002AEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942287, XrefRangeEnd = 942288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SynthReaction()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynthReaction.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00004938 File Offset: 0x00002B38
	// Note: this type is marked as 'beforefieldinit'.
	static SynthReaction()
	{
		Il2CppClassPointerStore<SynthReaction>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "SynthReaction");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr);
		SynthReaction.NativeFieldInfoPtr_note = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, "note");
		SynthReaction.NativeFieldInfoPtr_accidental = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, "accidental");
		SynthReaction.NativeFieldInfoPtr_octave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, "octave");
		SynthReaction.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, "channel");
		SynthReaction.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, "value");
		SynthReaction.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, 100663357);
		SynthReaction.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, 100663358);
		SynthReaction.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynthReaction>.NativeClassPtr, 100663359);
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00002160 File Offset: 0x00000360
	public SynthReaction(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004A08 File Offset: 0x00002C08
	// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004A30 File Offset: 0x00002C30
	public unsafe NoteEnum note
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_note);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_note)) = value;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060000A3 RID: 163 RVA: 0x00004A54 File Offset: 0x00002C54
	// (set) Token: 0x060000A4 RID: 164 RVA: 0x00004A7C File Offset: 0x00002C7C
	public unsafe AccidentalEnum accidental
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_accidental);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_accidental)) = value;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004AA0 File Offset: 0x00002CA0
	// (set) Token: 0x060000A6 RID: 166 RVA: 0x00004AC8 File Offset: 0x00002CC8
	public unsafe OctaveEnum octave
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_octave);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_octave)) = value;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004AEC File Offset: 0x00002CEC
	// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004B14 File Offset: 0x00002D14
	public unsafe ChannelEnum channel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_channel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_channel)) = value;
		}
	}

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x060000A9 RID: 169 RVA: 0x00004B38 File Offset: 0x00002D38
	// (set) Token: 0x060000AA RID: 170 RVA: 0x00004B60 File Offset: 0x00002D60
	public unsafe int value
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_value);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynthReaction.NativeFieldInfoPtr_value)) = value;
		}
	}

	// Token: 0x04000063 RID: 99
	private static readonly IntPtr NativeFieldInfoPtr_note;

	// Token: 0x04000064 RID: 100
	private static readonly IntPtr NativeFieldInfoPtr_accidental;

	// Token: 0x04000065 RID: 101
	private static readonly IntPtr NativeFieldInfoPtr_octave;

	// Token: 0x04000066 RID: 102
	private static readonly IntPtr NativeFieldInfoPtr_channel;

	// Token: 0x04000067 RID: 103
	private static readonly IntPtr NativeFieldInfoPtr_value;

	// Token: 0x04000068 RID: 104
	private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Final_New_Void_PointerEventData_0;

	// Token: 0x04000069 RID: 105
	private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Final_New_Void_PointerEventData_0;

	// Token: 0x0400006A RID: 106
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
