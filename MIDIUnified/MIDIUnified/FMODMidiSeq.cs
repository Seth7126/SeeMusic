using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class FMODMidiSeq : MonoBehaviour
{
	// Token: 0x17000044 RID: 68
	// (get) Token: 0x060000E0 RID: 224 RVA: 0x0000586C File Offset: 0x00003A6C
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000058B8 File Offset: 0x00003AB8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 942476, RefRangeEnd = 942477, XrefRangeStart = 942456, XrefRangeEnd = 942476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiBytes, double startTime, string name = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Double_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x0000593C File Offset: 0x00003B3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942477, XrefRangeEnd = 942478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ManualUpdate(double t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr_ManualUpdate_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00005990 File Offset: 0x00003B90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942478, XrefRangeEnd = 942482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x000059EC File Offset: 0x00003BEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942482, XrefRangeEnd = 942486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00005A48 File Offset: 0x00003C48
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942486, XrefRangeEnd = 942497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FMODMidiSeq()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00005A94 File Offset: 0x00003C94
	[CallerCount(0)]
	public unsafe void _Initialize_b__4_0(int commnad, int data1, int data2, int id)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref commnad;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data1;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data2;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODMidiSeq.NativeMethodInfoPtr__Initialize_b__4_0_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00005B24 File Offset: 0x00003D24
	// Note: this type is marked as 'beforefieldinit'.
	static FMODMidiSeq()
	{
		Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "FMODMidiSeq");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr);
		FMODMidiSeq.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, "id");
		FMODMidiSeq.NativeFieldInfoPtr_midiSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, "midiSeq");
		FMODMidiSeq.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, "ShortMessageEvent");
		FMODMidiSeq.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663375);
		FMODMidiSeq.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663376);
		FMODMidiSeq.NativeMethodInfoPtr_ManualUpdate_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663377);
		FMODMidiSeq.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663378);
		FMODMidiSeq.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663379);
		FMODMidiSeq.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663380);
		FMODMidiSeq.NativeMethodInfoPtr__Initialize_b__4_0_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODMidiSeq>.NativeClassPtr, 100663381);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00002160 File Offset: 0x00000360
	public FMODMidiSeq(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000041 RID: 65
	// (get) Token: 0x060000E9 RID: 233 RVA: 0x00005C1C File Offset: 0x00003E1C
	// (set) Token: 0x060000EA RID: 234 RVA: 0x00005C45 File Offset: 0x00003E45
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000042 RID: 66
	// (get) Token: 0x060000EB RID: 235 RVA: 0x00005C6C File Offset: 0x00003E6C
	// (set) Token: 0x060000EC RID: 236 RVA: 0x00005CA0 File Offset: 0x00003EA0
	public unsafe MidiSeqKaraoke midiSeq
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_midiSeq);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_midiSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000043 RID: 67
	// (get) Token: 0x060000ED RID: 237 RVA: 0x00005CC8 File Offset: 0x00003EC8
	// (set) Token: 0x060000EE RID: 238 RVA: 0x00005CFC File Offset: 0x00003EFC
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODMidiSeq.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400008A RID: 138
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x0400008B RID: 139
	private static readonly IntPtr NativeFieldInfoPtr_midiSeq;

	// Token: 0x0400008C RID: 140
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x0400008D RID: 141
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x0400008E RID: 142
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_Double_String_0;

	// Token: 0x0400008F RID: 143
	private static readonly IntPtr NativeMethodInfoPtr_ManualUpdate_Public_Void_Double_0;

	// Token: 0x04000090 RID: 144
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x04000091 RID: 145
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x04000092 RID: 146
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000093 RID: 147
	private static readonly IntPtr NativeMethodInfoPtr__Initialize_b__4_0_Private_Void_Int32_Int32_Int32_Int32_0;
}
