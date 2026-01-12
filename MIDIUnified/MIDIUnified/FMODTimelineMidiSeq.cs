using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class FMODTimelineMidiSeq : MonoBehaviour
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x06000137 RID: 311 RVA: 0x0000720C File Offset: 0x0000540C
	public unsafe double Time
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_get_Time_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x06000138 RID: 312 RVA: 0x0000725C File Offset: 0x0000545C
	public unsafe string TimeString
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942568, XrefRangeEnd = 942575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_get_TimeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x000072A8 File Offset: 0x000054A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942575, XrefRangeEnd = 942595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600013A RID: 314 RVA: 0x000072EC File Offset: 0x000054EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942595, XrefRangeEnd = 942602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00007330 File Offset: 0x00005530
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00007374 File Offset: 0x00005574
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitMidiSequencers()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_InitMidiSequencers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x0600013D RID: 317 RVA: 0x000073B8 File Offset: 0x000055B8
	// (set) Token: 0x0600013E RID: 318 RVA: 0x00007408 File Offset: 0x00005608
	public unsafe virtual MidiSeqStates State
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(0)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x0000745C File Offset: 0x0000565C
	[CallerCount(0)]
	public unsafe virtual void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000140 RID: 320 RVA: 0x000074A0 File Offset: 0x000056A0
	[CallerCount(0)]
	public unsafe virtual void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000141 RID: 321 RVA: 0x000074E4 File Offset: 0x000056E4
	[CallerCount(0)]
	public unsafe virtual void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00007528 File Offset: 0x00005728
	[CallerCount(0)]
	public unsafe virtual void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000756C File Offset: 0x0000576C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942602, XrefRangeEnd = 942606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000075C8 File Offset: 0x000057C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942606, XrefRangeEnd = 942610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00007624 File Offset: 0x00005824
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942610, XrefRangeEnd = 942615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007680 File Offset: 0x00005880
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942615, XrefRangeEnd = 942620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000147 RID: 327 RVA: 0x000076DC File Offset: 0x000058DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942620, XrefRangeEnd = 942624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00007738 File Offset: 0x00005938
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942624, XrefRangeEnd = 942628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00007794 File Offset: 0x00005994
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942628, XrefRangeEnd = 942633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014A RID: 330 RVA: 0x000077F0 File Offset: 0x000059F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942633, XrefRangeEnd = 942638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000784C File Offset: 0x00005A4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942638, XrefRangeEnd = 942642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000078A8 File Offset: 0x00005AA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942642, XrefRangeEnd = 942646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00007904 File Offset: 0x00005B04
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942646, XrefRangeEnd = 942651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00007960 File Offset: 0x00005B60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942651, XrefRangeEnd = 942656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600014F RID: 335 RVA: 0x000079BC File Offset: 0x00005BBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942656, XrefRangeEnd = 942661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x00007A18 File Offset: 0x00005C18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942661, XrefRangeEnd = 942666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00007A74 File Offset: 0x00005C74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942666, XrefRangeEnd = 942670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000152 RID: 338 RVA: 0x00007AD0 File Offset: 0x00005CD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942670, XrefRangeEnd = 942674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000153 RID: 339 RVA: 0x00007B2C File Offset: 0x00005D2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942674, XrefRangeEnd = 942678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00007B88 File Offset: 0x00005D88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942678, XrefRangeEnd = 942682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00007BE4 File Offset: 0x00005DE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942682, XrefRangeEnd = 942686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00007C40 File Offset: 0x00005E40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942686, XrefRangeEnd = 942690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00007C9C File Offset: 0x00005E9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942690, XrefRangeEnd = 942694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00007CF8 File Offset: 0x00005EF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942694, XrefRangeEnd = 942698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00007D54 File Offset: 0x00005F54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942698, XrefRangeEnd = 942702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00007DB0 File Offset: 0x00005FB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942702, XrefRangeEnd = 942706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00007E0C File Offset: 0x0000600C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942706, XrefRangeEnd = 942711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00007E68 File Offset: 0x00006068
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942711, XrefRangeEnd = 942716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00007EC4 File Offset: 0x000060C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942716, XrefRangeEnd = 942721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015E RID: 350 RVA: 0x00007F20 File Offset: 0x00006120
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942721, XrefRangeEnd = 942726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600015F RID: 351 RVA: 0x00007F7C File Offset: 0x0000617C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942726, XrefRangeEnd = 942731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00007FD8 File Offset: 0x000061D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942731, XrefRangeEnd = 942736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00008034 File Offset: 0x00006234
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942736, XrefRangeEnd = 942740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00008090 File Offset: 0x00006290
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942740, XrefRangeEnd = 942744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000163 RID: 355 RVA: 0x000080EC File Offset: 0x000062EC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942744, XrefRangeEnd = 942748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00008148 File Offset: 0x00006348
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942748, XrefRangeEnd = 942752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000165 RID: 357 RVA: 0x000081A4 File Offset: 0x000063A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942752, XrefRangeEnd = 942757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00008200 File Offset: 0x00006400
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942757, XrefRangeEnd = 942762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0000825C File Offset: 0x0000645C
	[CallerCount(0)]
	public unsafe virtual void OnInitializedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnInitializedCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x000082A0 File Offset: 0x000064A0
	[CallerCount(0)]
	public unsafe virtual void OnWordCallback(MidiSeqKaraoke.WordText w)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordCallback_Public_Virtual_Final_New_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000169 RID: 361 RVA: 0x000082FC File Offset: 0x000064FC
	[CallerCount(0)]
	public unsafe virtual void OnWordFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordFinishedCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00008340 File Offset: 0x00006540
	[CallerCount(0)]
	public unsafe virtual void OnWordOffsetCallback(MidiSeqKaraoke.WordText w)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordOffsetCallback_Public_Virtual_Final_New_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600016B RID: 363 RVA: 0x0000839C File Offset: 0x0000659C
	[CallerCount(0)]
	public unsafe virtual void OnWordOffsetFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x000083E0 File Offset: 0x000065E0
	[CallerCount(0)]
	public unsafe virtual void OnSentenceCallback(MidiSeqKaraoke.SentenceText s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnSentenceCallback_Public_Virtual_Final_New_Void_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0000843C File Offset: 0x0000663C
	[CallerCount(0)]
	public unsafe virtual void OnVerseCallback(MidiSeqKaraoke.MidiText t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnVerseCallback_Public_Virtual_Final_New_Void_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00008498 File Offset: 0x00006698
	[CallerCount(0)]
	public unsafe virtual void OnFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnFinishedCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x000084DC File Offset: 0x000066DC
	[CallerCount(0)]
	public unsafe virtual void OnPlayCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPlayCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00008520 File Offset: 0x00006720
	[CallerCount(0)]
	public unsafe virtual void OnContinueCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnContinueCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00008564 File Offset: 0x00006764
	[CallerCount(0)]
	public unsafe virtual void OnStopCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnStopCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x000085A8 File Offset: 0x000067A8
	[CallerCount(0)]
	public unsafe virtual void OnPauseCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPauseCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x000085EC File Offset: 0x000067EC
	[CallerCount(0)]
	public unsafe virtual void OnRepeatCallback(int r)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnRepeatCallback_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00008640 File Offset: 0x00006840
	[CallerCount(0)]
	public unsafe virtual void OnPickUpBarCallback(int p)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickUpBarCallback_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00008694 File Offset: 0x00006894
	[CallerCount(0)]
	public unsafe virtual void OnPickupBarBeginCallback(int p)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x000086E8 File Offset: 0x000068E8
	[CallerCount(0)]
	public unsafe virtual void OnPickupBarEndCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000177 RID: 375 RVA: 0x0000872C File Offset: 0x0000692C
	[CallerCount(0)]
	public unsafe virtual void OnMidiLoadedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00008770 File Offset: 0x00006970
	[CallerCount(0)]
	public unsafe virtual void OnTempoChangeCallback(float t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr_OnTempoChangeCallback_Public_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x000087C4 File Offset: 0x000069C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942762, XrefRangeEnd = 942763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FMODTimelineMidiSeq()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x00008810 File Offset: 0x00006A10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942763, XrefRangeEnd = 942783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _InitMidiSequencers_b__13_0(FMODTimelineMidiSeq.MidiTimelineItem i)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.NativeMethodInfoPtr__InitMidiSequencers_b__13_0_Private_Void_MidiTimelineItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000886C File Offset: 0x00006A6C
	// Note: this type is marked as 'beforefieldinit'.
	static FMODTimelineMidiSeq()
	{
		Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "FMODTimelineMidiSeq");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr);
		FMODTimelineMidiSeq.NativeFieldInfoPtr_timelineJson = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "timelineJson");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_timeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "timeOffset");
		FMODTimelineMidiSeq.NativeFieldInfoPtr__timeMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "_timeMS");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_markers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "markers");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "items");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_field_Private_MidiSeqStates_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "<State>k__BackingField");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnInitialized");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnWord");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnWordFinished");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnWordOffset");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffsetFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnWordOffsetFinished");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnSentence");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnVerse");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnFinished");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnPlay");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnResume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnResume");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnStop");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnPause");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnRepeat");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnPickUpBar");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarBegin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnPickupBarBegin");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnPickupBarEnd");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnMidiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnMidiLoaded");
		FMODTimelineMidiSeq.NativeFieldInfoPtr_OnTempoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "OnTempoChange");
		FMODTimelineMidiSeq.NativeMethodInfoPtr_get_Time_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663418);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_get_TimeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663419);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663420);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663421);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663422);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_InitMidiSequencers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663423);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663424);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663425);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663426);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663427);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663428);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663429);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663430);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663431);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663432);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663433);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663434);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663435);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663436);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663437);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663438);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663439);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663440);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663441);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663442);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663443);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663444);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663445);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663446);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663447);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663448);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663449);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663450);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663451);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663452);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663453);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663454);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663455);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663456);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663457);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663458);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663459);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663460);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663461);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663462);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663463);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663464);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663465);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnInitializedCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663466);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordCallback_Public_Virtual_Final_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663467);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordFinishedCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663468);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordOffsetCallback_Public_Virtual_Final_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663469);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663470);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnSentenceCallback_Public_Virtual_Final_New_Void_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663471);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnVerseCallback_Public_Virtual_Final_New_Void_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663472);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnFinishedCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663473);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPlayCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663474);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnContinueCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663475);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnStopCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663476);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPauseCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663477);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnRepeatCallback_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663478);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickUpBarCallback_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663479);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663480);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663481);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663482);
		FMODTimelineMidiSeq.NativeMethodInfoPtr_OnTempoChangeCallback_Public_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663483);
		FMODTimelineMidiSeq.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663484);
		FMODTimelineMidiSeq.NativeMethodInfoPtr__InitMidiSequencers_b__13_0_Private_Void_MidiTimelineItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, 100663485);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00002160 File Offset: 0x00000360
	public FMODTimelineMidiSeq(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x0600017D RID: 381 RVA: 0x00008FCC File Offset: 0x000071CC
	// (set) Token: 0x0600017E RID: 382 RVA: 0x00009000 File Offset: 0x00007200
	public unsafe TextAsset timelineJson
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_timelineJson);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_timelineJson), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x0600017F RID: 383 RVA: 0x00009028 File Offset: 0x00007228
	// (set) Token: 0x06000180 RID: 384 RVA: 0x00009050 File Offset: 0x00007250
	public unsafe double timeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_timeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_timeOffset)) = value;
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000181 RID: 385 RVA: 0x00009074 File Offset: 0x00007274
	// (set) Token: 0x06000182 RID: 386 RVA: 0x0000909C File Offset: 0x0000729C
	public unsafe int _timeMS
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr__timeMS);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr__timeMS)) = value;
		}
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000183 RID: 387 RVA: 0x000090C0 File Offset: 0x000072C0
	// (set) Token: 0x06000184 RID: 388 RVA: 0x000090F4 File Offset: 0x000072F4
	public unsafe FMODTimelineMarkers markers
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_markers);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<FMODTimelineMarkers>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_markers), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x06000185 RID: 389 RVA: 0x0000911C File Offset: 0x0000731C
	// (set) Token: 0x06000186 RID: 390 RVA: 0x00009150 File Offset: 0x00007350
	public unsafe Il2CppReferenceArray<FMODTimelineMidiSeq.MidiTimelineItem> items
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_items);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FMODTimelineMidiSeq.MidiTimelineItem>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_items), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x06000187 RID: 391 RVA: 0x00009178 File Offset: 0x00007378
	// (set) Token: 0x06000188 RID: 392 RVA: 0x000091A0 File Offset: 0x000073A0
	public unsafe MidiSeqStates field_Private_MidiSeqStates_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_field_Private_MidiSeqStates_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_field_Private_MidiSeqStates_0)) = value;
		}
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x06000189 RID: 393 RVA: 0x000091C4 File Offset: 0x000073C4
	// (set) Token: 0x0600018A RID: 394 RVA: 0x000091F8 File Offset: 0x000073F8
	public unsafe Action OnInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnInitialized);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnInitialized), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x0600018B RID: 395 RVA: 0x00009220 File Offset: 0x00007420
	// (set) Token: 0x0600018C RID: 396 RVA: 0x00009254 File Offset: 0x00007454
	public unsafe Action<MidiSeqKaraoke.WordText> OnWord
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWord);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWord), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x0600018D RID: 397 RVA: 0x0000927C File Offset: 0x0000747C
	// (set) Token: 0x0600018E RID: 398 RVA: 0x000092B0 File Offset: 0x000074B0
	public unsafe Action OnWordFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x0600018F RID: 399 RVA: 0x000092D8 File Offset: 0x000074D8
	// (set) Token: 0x06000190 RID: 400 RVA: 0x0000930C File Offset: 0x0000750C
	public unsafe Action<MidiSeqKaraoke.WordText> OnWordOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000191 RID: 401 RVA: 0x00009334 File Offset: 0x00007534
	// (set) Token: 0x06000192 RID: 402 RVA: 0x00009368 File Offset: 0x00007568
	public unsafe Action OnWordOffsetFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffsetFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnWordOffsetFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000193 RID: 403 RVA: 0x00009390 File Offset: 0x00007590
	// (set) Token: 0x06000194 RID: 404 RVA: 0x000093C4 File Offset: 0x000075C4
	public unsafe Action<MidiSeqKaraoke.SentenceText> OnSentence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnSentence);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.SentenceText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnSentence), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x06000195 RID: 405 RVA: 0x000093EC File Offset: 0x000075EC
	// (set) Token: 0x06000196 RID: 406 RVA: 0x00009420 File Offset: 0x00007620
	public unsafe Action<MidiSeqKaraoke.MidiText> OnVerse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnVerse);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.MidiText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnVerse), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000197 RID: 407 RVA: 0x00009448 File Offset: 0x00007648
	// (set) Token: 0x06000198 RID: 408 RVA: 0x0000947C File Offset: 0x0000767C
	public unsafe Action OnFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000199 RID: 409 RVA: 0x000094A4 File Offset: 0x000076A4
	// (set) Token: 0x0600019A RID: 410 RVA: 0x000094D8 File Offset: 0x000076D8
	public unsafe Action OnPlay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPlay);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x0600019B RID: 411 RVA: 0x00009500 File Offset: 0x00007700
	// (set) Token: 0x0600019C RID: 412 RVA: 0x00009534 File Offset: 0x00007734
	public unsafe Action OnResume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnResume);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnResume), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x0600019D RID: 413 RVA: 0x0000955C File Offset: 0x0000775C
	// (set) Token: 0x0600019E RID: 414 RVA: 0x00009590 File Offset: 0x00007790
	public unsafe Action OnStop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnStop);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnStop), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x0600019F RID: 415 RVA: 0x000095B8 File Offset: 0x000077B8
	// (set) Token: 0x060001A0 RID: 416 RVA: 0x000095EC File Offset: 0x000077EC
	public unsafe Action OnPause
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPause);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPause), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060001A1 RID: 417 RVA: 0x00009614 File Offset: 0x00007814
	// (set) Token: 0x060001A2 RID: 418 RVA: 0x00009648 File Offset: 0x00007848
	public unsafe Action<int> OnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnRepeat);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnRepeat), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060001A3 RID: 419 RVA: 0x00009670 File Offset: 0x00007870
	// (set) Token: 0x060001A4 RID: 420 RVA: 0x000096A4 File Offset: 0x000078A4
	public unsafe Action<int> OnPickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickUpBar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickUpBar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060001A5 RID: 421 RVA: 0x000096CC File Offset: 0x000078CC
	// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009700 File Offset: 0x00007900
	public unsafe Action<int> OnPickupBarBegin
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarBegin);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarBegin), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009728 File Offset: 0x00007928
	// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000975C File Offset: 0x0000795C
	public unsafe Action OnPickupBarEnd
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarEnd);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnPickupBarEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009784 File Offset: 0x00007984
	// (set) Token: 0x060001AA RID: 426 RVA: 0x000097B8 File Offset: 0x000079B8
	public unsafe Action OnMidiLoaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnMidiLoaded);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnMidiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060001AB RID: 427 RVA: 0x000097E0 File Offset: 0x000079E0
	// (set) Token: 0x060001AC RID: 428 RVA: 0x00009814 File Offset: 0x00007A14
	public unsafe Action<float> OnTempoChange
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnTempoChange);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.NativeFieldInfoPtr_OnTempoChange), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040000CC RID: 204
	private static readonly IntPtr NativeFieldInfoPtr_timelineJson;

	// Token: 0x040000CD RID: 205
	private static readonly IntPtr NativeFieldInfoPtr_timeOffset;

	// Token: 0x040000CE RID: 206
	private static readonly IntPtr NativeFieldInfoPtr__timeMS;

	// Token: 0x040000CF RID: 207
	private static readonly IntPtr NativeFieldInfoPtr_markers;

	// Token: 0x040000D0 RID: 208
	private static readonly IntPtr NativeFieldInfoPtr_items;

	// Token: 0x040000D1 RID: 209
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MidiSeqStates_0;

	// Token: 0x040000D2 RID: 210
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x040000D3 RID: 211
	private static readonly IntPtr NativeFieldInfoPtr_OnWord;

	// Token: 0x040000D4 RID: 212
	private static readonly IntPtr NativeFieldInfoPtr_OnWordFinished;

	// Token: 0x040000D5 RID: 213
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffset;

	// Token: 0x040000D6 RID: 214
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffsetFinished;

	// Token: 0x040000D7 RID: 215
	private static readonly IntPtr NativeFieldInfoPtr_OnSentence;

	// Token: 0x040000D8 RID: 216
	private static readonly IntPtr NativeFieldInfoPtr_OnVerse;

	// Token: 0x040000D9 RID: 217
	private static readonly IntPtr NativeFieldInfoPtr_OnFinished;

	// Token: 0x040000DA RID: 218
	private static readonly IntPtr NativeFieldInfoPtr_OnPlay;

	// Token: 0x040000DB RID: 219
	private static readonly IntPtr NativeFieldInfoPtr_OnResume;

	// Token: 0x040000DC RID: 220
	private static readonly IntPtr NativeFieldInfoPtr_OnStop;

	// Token: 0x040000DD RID: 221
	private static readonly IntPtr NativeFieldInfoPtr_OnPause;

	// Token: 0x040000DE RID: 222
	private static readonly IntPtr NativeFieldInfoPtr_OnRepeat;

	// Token: 0x040000DF RID: 223
	private static readonly IntPtr NativeFieldInfoPtr_OnPickUpBar;

	// Token: 0x040000E0 RID: 224
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarBegin;

	// Token: 0x040000E1 RID: 225
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarEnd;

	// Token: 0x040000E2 RID: 226
	private static readonly IntPtr NativeFieldInfoPtr_OnMidiLoaded;

	// Token: 0x040000E3 RID: 227
	private static readonly IntPtr NativeFieldInfoPtr_OnTempoChange;

	// Token: 0x040000E4 RID: 228
	private static readonly IntPtr NativeMethodInfoPtr_get_Time_Public_get_Double_0;

	// Token: 0x040000E5 RID: 229
	private static readonly IntPtr NativeMethodInfoPtr_get_TimeString_Public_get_String_0;

	// Token: 0x040000E6 RID: 230
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040000E7 RID: 231
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x040000E8 RID: 232
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x040000E9 RID: 233
	private static readonly IntPtr NativeMethodInfoPtr_InitMidiSequencers_Private_Void_0;

	// Token: 0x040000EA RID: 234
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0;

	// Token: 0x040000EB RID: 235
	private static readonly IntPtr NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0;

	// Token: 0x040000EC RID: 236
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0;

	// Token: 0x040000ED RID: 237
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0;

	// Token: 0x040000EE RID: 238
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0;

	// Token: 0x040000EF RID: 239
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

	// Token: 0x040000F0 RID: 240
	private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040000F1 RID: 241
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040000F2 RID: 242
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x040000F3 RID: 243
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x040000F4 RID: 244
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040000F5 RID: 245
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040000F6 RID: 246
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x040000F7 RID: 247
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x040000F8 RID: 248
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040000F9 RID: 249
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040000FA RID: 250
	private static readonly IntPtr NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0;

	// Token: 0x040000FB RID: 251
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0;

	// Token: 0x040000FC RID: 252
	private static readonly IntPtr NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0;

	// Token: 0x040000FD RID: 253
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0;

	// Token: 0x040000FE RID: 254
	private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040000FF RID: 255
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000100 RID: 256
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000101 RID: 257
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000102 RID: 258
	private static readonly IntPtr NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000103 RID: 259
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000104 RID: 260
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000105 RID: 261
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000106 RID: 262
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000107 RID: 263
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000108 RID: 264
	private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x04000109 RID: 265
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x0400010A RID: 266
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x0400010B RID: 267
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x0400010C RID: 268
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x0400010D RID: 269
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x0400010E RID: 270
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x0400010F RID: 271
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000110 RID: 272
	private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000111 RID: 273
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000112 RID: 274
	private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0;

	// Token: 0x04000113 RID: 275
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0;

	// Token: 0x04000114 RID: 276
	private static readonly IntPtr NativeMethodInfoPtr_OnInitializedCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000115 RID: 277
	private static readonly IntPtr NativeMethodInfoPtr_OnWordCallback_Public_Virtual_Final_New_Void_WordText_0;

	// Token: 0x04000116 RID: 278
	private static readonly IntPtr NativeMethodInfoPtr_OnWordFinishedCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000117 RID: 279
	private static readonly IntPtr NativeMethodInfoPtr_OnWordOffsetCallback_Public_Virtual_Final_New_Void_WordText_0;

	// Token: 0x04000118 RID: 280
	private static readonly IntPtr NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000119 RID: 281
	private static readonly IntPtr NativeMethodInfoPtr_OnSentenceCallback_Public_Virtual_Final_New_Void_SentenceText_0;

	// Token: 0x0400011A RID: 282
	private static readonly IntPtr NativeMethodInfoPtr_OnVerseCallback_Public_Virtual_Final_New_Void_MidiText_0;

	// Token: 0x0400011B RID: 283
	private static readonly IntPtr NativeMethodInfoPtr_OnFinishedCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400011C RID: 284
	private static readonly IntPtr NativeMethodInfoPtr_OnPlayCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400011D RID: 285
	private static readonly IntPtr NativeMethodInfoPtr_OnContinueCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400011E RID: 286
	private static readonly IntPtr NativeMethodInfoPtr_OnStopCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400011F RID: 287
	private static readonly IntPtr NativeMethodInfoPtr_OnPauseCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000120 RID: 288
	private static readonly IntPtr NativeMethodInfoPtr_OnRepeatCallback_Public_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000121 RID: 289
	private static readonly IntPtr NativeMethodInfoPtr_OnPickUpBarCallback_Public_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000122 RID: 290
	private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000123 RID: 291
	private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000124 RID: 292
	private static readonly IntPtr NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000125 RID: 293
	private static readonly IntPtr NativeMethodInfoPtr_OnTempoChangeCallback_Public_Virtual_Final_New_Void_Single_0;

	// Token: 0x04000126 RID: 294
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000127 RID: 295
	private static readonly IntPtr NativeMethodInfoPtr__InitMidiSequencers_b__13_0_Private_Void_MidiTimelineItem_0;

	// Token: 0x02000016 RID: 22
	[Serializable]
	public class MidiTimelineItem : global::Il2CppSystem.Object
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000983C File Offset: 0x00007A3C
		public unsafe string StartTimeString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942561, XrefRangeEnd = 942568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.MidiTimelineItem.NativeMethodInfoPtr_get_StartTimeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00009888 File Offset: 0x00007A88
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiTimelineItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FMODTimelineMidiSeq.MidiTimelineItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x000098D4 File Offset: 0x00007AD4
		// Note: this type is marked as 'beforefieldinit'.
		static MidiTimelineItem()
		{
			Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FMODTimelineMidiSeq>.NativeClassPtr, "MidiTimelineItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr);
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_marker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "marker");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_startTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "startTime");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_triggerParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "triggerParameter");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "midiFile");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "midiSeq");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_timeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, "timeOffset");
			FMODTimelineMidiSeq.MidiTimelineItem.NativeMethodInfoPtr_get_StartTimeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, 100663486);
			FMODTimelineMidiSeq.MidiTimelineItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FMODTimelineMidiSeq.MidiTimelineItem>.NativeClassPtr, 100663487);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiTimelineItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x000099A0 File Offset: 0x00007BA0
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x000099C9 File Offset: 0x00007BC9
		public unsafe string marker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_marker);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_marker), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x000099F0 File Offset: 0x00007BF0
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00009A18 File Offset: 0x00007C18
		public unsafe double startTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_startTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_startTime)) = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00009A3C File Offset: 0x00007C3C
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00009A65 File Offset: 0x00007C65
		public unsafe string triggerParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_triggerParameter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_triggerParameter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00009A8C File Offset: 0x00007C8C
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public unsafe TextAsset midiFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiFile);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiFile), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00009AE8 File Offset: 0x00007CE8
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00009B1C File Offset: 0x00007D1C
		public unsafe FMODMidiSeq midiSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FMODMidiSeq>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_midiSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00009B44 File Offset: 0x00007D44
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00009B6C File Offset: 0x00007D6C
		public unsafe double timeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_timeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FMODTimelineMidiSeq.MidiTimelineItem.NativeFieldInfoPtr_timeOffset)) = value;
			}
		}

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeFieldInfoPtr_marker;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeFieldInfoPtr_startTime;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_triggerParameter;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_midiFile;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr_midiSeq;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeFieldInfoPtr_timeOffset;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTimeString_Public_get_String_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
