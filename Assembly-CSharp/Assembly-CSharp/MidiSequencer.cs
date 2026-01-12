using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.MIDIUnified.Interfaces;
using ForieroEngine.MIDIUnified.Midi;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MakeIt.Random;
using UnityEngine;

// Token: 0x0200010E RID: 270
public class MidiSequencer : MonoBehaviour
{
	// Token: 0x0600310B RID: 12555 RVA: 0x00107C78 File Offset: 0x00105E78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124686, XrefRangeEnd = 124690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPlay(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600310C RID: 12556 RVA: 0x00107CD4 File Offset: 0x00105ED4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124690, XrefRangeEnd = 124696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetMusic(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A31 RID: 2609
	// (get) Token: 0x06003127 RID: 12583 RVA: 0x0010863C File Offset: 0x0010683C
	// (set) Token: 0x0600310D RID: 12557 RVA: 0x00107D38 File Offset: 0x00105F38
	public unsafe double prop_Double_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_ticks_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_ticks_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600310E RID: 12558 RVA: 0x00107D8C File Offset: 0x00105F8C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 124696, RefRangeEnd = 124697, XrefRangeStart = 124696, XrefRangeEnd = 124696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600310F RID: 12559 RVA: 0x00107DD0 File Offset: 0x00105FD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124697, XrefRangeEnd = 124701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnStop(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A39 RID: 2617
	// (get) Token: 0x06003110 RID: 12560 RVA: 0x00107E2C File Offset: 0x0010602C
	// (set) Token: 0x060031AA RID: 12714 RVA: 0x0010B4C0 File Offset: 0x001096C0
	public unsafe int prop_Int32_1
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_beat_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A42 RID: 2626
	// (get) Token: 0x06003111 RID: 12561 RVA: 0x00107E7C File Offset: 0x0010607C
	// (set) Token: 0x06003182 RID: 12674 RVA: 0x0010A63C File Offset: 0x0010883C
	public unsafe int prop_Int32_6
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A3C RID: 2620
	// (get) Token: 0x06003112 RID: 12562 RVA: 0x00107ECC File Offset: 0x001060CC
	// (set) Token: 0x06003172 RID: 12658 RVA: 0x0010A110 File Offset: 0x00108310
	public unsafe int prop_Int32_3
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_bar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A37 RID: 2615
	// (get) Token: 0x06003113 RID: 12563 RVA: 0x00107F1C File Offset: 0x0010611C
	public unsafe string prop_String_5
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124701, XrefRangeEnd = 124708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_durationString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x00107F68 File Offset: 0x00106168
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124708, XrefRangeEnd = 124775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSequencer()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A2F RID: 2607
	// (get) Token: 0x060031BD RID: 12733 RVA: 0x0010BC20 File Offset: 0x00109E20
	// (set) Token: 0x06003115 RID: 12565 RVA: 0x00107FB4 File Offset: 0x001061B4
	public unsafe float prop_Single_1
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_speed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A36 RID: 2614
	// (get) Token: 0x0600317A RID: 12666 RVA: 0x0010A398 File Offset: 0x00108598
	// (set) Token: 0x06003116 RID: 12566 RVA: 0x00108008 File Offset: 0x00106208
	public unsafe double prop_Double_3
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_duration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x0010805C File Offset: 0x0010625C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 124786, RefRangeEnd = 124787, XrefRangeStart = 124775, XrefRangeEnd = 124786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float ConvertTicksToTimeForTempoInit(int param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTimeForTempoInit_Public_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x001080D4 File Offset: 0x001062D4
	[CallerCount(0)]
	public unsafe void Method_Private_Void_Double_0(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A48 RID: 2632
	// (get) Token: 0x06003119 RID: 12569 RVA: 0x00108128 File Offset: 0x00106328
	// (set) Token: 0x06003154 RID: 12628 RVA: 0x001096FC File Offset: 0x001078FC
	public unsafe List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> prop_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125097, XrefRangeEnd = 125098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x00108180 File Offset: 0x00106380
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124787, XrefRangeEnd = 124791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPlay(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600311B RID: 12571 RVA: 0x001081DC File Offset: 0x001063DC
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 124824, RefRangeEnd = 124830, XrefRangeStart = 124791, XrefRangeEnd = 124824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float ConvertTicksToTime(double param_1, bool param_2 = false, int param_3 = 0, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTime_Public_Single_Double_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x17000A2D RID: 2605
	// (get) Token: 0x0600314F RID: 12623 RVA: 0x0010950C File Offset: 0x0010770C
	// (set) Token: 0x0600311C RID: 12572 RVA: 0x00108278 File Offset: 0x00106478
	public unsafe string prop_String_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_musicClipId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124830, XrefRangeEnd = 124831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600311D RID: 12573 RVA: 0x001082D4 File Offset: 0x001064D4
	[CallerCount(0)]
	public unsafe double Method_Public_Double_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600311E RID: 12574 RVA: 0x00108324 File Offset: 0x00106524
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Int32_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A46 RID: 2630
	// (get) Token: 0x0600311F RID: 12575 RVA: 0x00108378 File Offset: 0x00106578
	// (set) Token: 0x06003149 RID: 12617 RVA: 0x00109314 File Offset: 0x00107514
	public unsafe int prop_Int32_8
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A27 RID: 2599
	// (get) Token: 0x060031A2 RID: 12706 RVA: 0x0010B1F8 File Offset: 0x001093F8
	// (set) Token: 0x06003120 RID: 12576 RVA: 0x001083C8 File Offset: 0x001065C8
	public unsafe string prop_String_1
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124831, XrefRangeEnd = 124832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A30 RID: 2608
	// (get) Token: 0x060031C2 RID: 12738 RVA: 0x0010BDE0 File Offset: 0x00109FE0
	// (set) Token: 0x06003121 RID: 12577 RVA: 0x00108424 File Offset: 0x00106624
	public unsafe int prop_Int32_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A4D RID: 2637
	// (get) Token: 0x0600317F RID: 12671 RVA: 0x0010A534 File Offset: 0x00108734
	// (set) Token: 0x06003122 RID: 12578 RVA: 0x00108478 File Offset: 0x00106678
	public unsafe int prop_Int32_10
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_startBar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003123 RID: 12579 RVA: 0x001084CC File Offset: 0x001066CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 124836, RefRangeEnd = 124837, XrefRangeStart = 124832, XrefRangeEnd = 124836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float SetSpeed(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A54 RID: 2644
	// (get) Token: 0x06003124 RID: 12580 RVA: 0x00108530 File Offset: 0x00106730
	// (set) Token: 0x0600313E RID: 12606 RVA: 0x00108F4C File Offset: 0x0010714C
	public unsafe bool prop_Boolean_11
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003125 RID: 12581 RVA: 0x00108580 File Offset: 0x00106780
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 124862, RefRangeEnd = 124871, XrefRangeStart = 124837, XrefRangeEnd = 124862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetSequencer()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ResetSequencer_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003126 RID: 12582 RVA: 0x001085C4 File Offset: 0x001067C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124871, XrefRangeEnd = 124882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float Method_Public_Single_Int32_Int32_PDM_0(int param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Single_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003128 RID: 12584 RVA: 0x0010868C File Offset: 0x0010688C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124882, XrefRangeEnd = 124903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SortEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SortEvents_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003129 RID: 12585 RVA: 0x001086D0 File Offset: 0x001068D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124903, XrefRangeEnd = 124907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_PitchWheelCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_PitchWheelCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A40 RID: 2624
	// (get) Token: 0x0600312A RID: 12586 RVA: 0x0010872C File Offset: 0x0010692C
	// (set) Token: 0x06003135 RID: 12597 RVA: 0x00108C18 File Offset: 0x00106E18
	public unsafe bool prop_Boolean_6
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600312B RID: 12587 RVA: 0x0010877C File Offset: 0x0010697C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124907, XrefRangeEnd = 124912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_PDM_0(ObjectPublicICloneableObALInMDENInBPSiMHInUnique param_1, int param_2, bool param_3, int param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600312C RID: 12588 RVA: 0x00108810 File Offset: 0x00106A10
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 124919, RefRangeEnd = 124921, XrefRangeStart = 124912, XrefRangeEnd = 124919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FillWithExistingData(List<List<Object2PublicInBGIJInDoIKUnique>> param_1, List<Object1PublicObLEByKCOOObInCHUnique> param_2, List<Object2PublicSBAPByMGDKSBInPLUnique> param_3, List<Object2PublicByKFBDByHBPMInByBFPBUnique> param_4, List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique> param_5, List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> param_6, List<int> param_7, double param_8, double param_9, int param_10)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_9;
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_FillWithExistingData_Public_Void_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A43 RID: 2627
	// (get) Token: 0x0600312D RID: 12589 RVA: 0x00108934 File Offset: 0x00106B34
	// (set) Token: 0x06003184 RID: 12676 RVA: 0x0010A6E0 File Offset: 0x001088E0
	public unsafe int prop_Int32_7
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600312E RID: 12590 RVA: 0x00108984 File Offset: 0x00106B84
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124921, XrefRangeEnd = 124944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float ConvertTicksToTimeSlow(double param_1, int param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTimeSlow_Public_Single_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600312F RID: 12591 RVA: 0x001089FC File Offset: 0x00106BFC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 124961, RefRangeEnd = 124962, XrefRangeStart = 124944, XrefRangeEnd = 124961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiEvent MPTKToUnifiedEvent(ObjectPublicICloneableObALInMDENInBPSiMHInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_MPTKToUnifiedEvent_Public_MidiEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
		}
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x00108A6C File Offset: 0x00106C6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124962, XrefRangeEnd = 124967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickUpBar(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A28 RID: 2600
	// (get) Token: 0x06003185 RID: 12677 RVA: 0x0010A734 File Offset: 0x00108934
	// (set) Token: 0x06003131 RID: 12593 RVA: 0x00108AC8 File Offset: 0x00106CC8
	public unsafe MidiSeqStates prop_MidiSeqStates_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_State_Public_get_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124970, RefRangeEnd = 124971, XrefRangeStart = 124967, XrefRangeEnd = 124970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A2B RID: 2603
	// (get) Token: 0x0600317C RID: 12668 RVA: 0x0010A438 File Offset: 0x00108638
	// (set) Token: 0x06003132 RID: 12594 RVA: 0x00108B1C File Offset: 0x00106D1C
	public unsafe bool prop_Boolean_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_music_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 124971, RefRangeEnd = 124975, XrefRangeStart = 124971, XrefRangeEnd = 124971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x00108B70 File Offset: 0x00106D70
	[CallerCount(0)]
	public unsafe double Method_Public_Double_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x17000A51 RID: 2641
	// (get) Token: 0x06003134 RID: 12596 RVA: 0x00108BC0 File Offset: 0x00106DC0
	// (set) Token: 0x06003193 RID: 12691 RVA: 0x0010ABD4 File Offset: 0x00108DD4
	public unsafe Il2CppStructArray<byte> prop_Il2CppStructArray_1_Byte_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_MidiBytes_Public_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125392, XrefRangeEnd = 125393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_MidiBytes_Public_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A47 RID: 2631
	// (get) Token: 0x06003136 RID: 12598 RVA: 0x00108C6C File Offset: 0x00106E6C
	// (set) Token: 0x0600316D RID: 12653 RVA: 0x00109F54 File Offset: 0x00108154
	public unsafe int prop_Int32_9
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x00108CBC File Offset: 0x00106EBC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Boolean_0(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003138 RID: 12600 RVA: 0x00108D10 File Offset: 0x00106F10
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 124986, RefRangeEnd = 124998, XrefRangeStart = 124975, XrefRangeEnd = 124986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Play_Public_Void_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003139 RID: 12601 RVA: 0x00108D64 File Offset: 0x00106F64
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124998, XrefRangeEnd = 125002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_PitchWheelCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_PitchWheelCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600313A RID: 12602 RVA: 0x00108DC0 File Offset: 0x00106FC0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125002, XrefRangeEnd = 125006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ControlChangeCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_ControlChangeCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600313B RID: 12603 RVA: 0x00108E1C File Offset: 0x0010701C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125006, XrefRangeEnd = 125018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Private_Int32_Int32_Double_PDM_0(int param_1, double param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Int32_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x17000A4F RID: 2639
	// (get) Token: 0x060031BB RID: 12731 RVA: 0x0010BA78 File Offset: 0x00109C78
	// (set) Token: 0x0600313C RID: 12604 RVA: 0x00108E94 File Offset: 0x00107094
	public unsafe bool prop_Boolean_8
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600313D RID: 12605 RVA: 0x00108EE8 File Offset: 0x001070E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125018, XrefRangeEnd = 125022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Private_Int32_Double_PDM_0(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600313F RID: 12607 RVA: 0x00108FA0 File Offset: 0x001071A0
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Single_0(float param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A38 RID: 2616
	// (get) Token: 0x06003177 RID: 12663 RVA: 0x0010A2AC File Offset: 0x001084AC
	// (set) Token: 0x06003140 RID: 12608 RVA: 0x00108FF4 File Offset: 0x001071F4
	public unsafe double prop_Double_4
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A53 RID: 2643
	// (get) Token: 0x06003141 RID: 12609 RVA: 0x00109048 File Offset: 0x00107248
	// (set) Token: 0x06003173 RID: 12659 RVA: 0x0010A164 File Offset: 0x00108364
	public unsafe bool prop_Boolean_10
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x00109098 File Offset: 0x00107298
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125022, XrefRangeEnd = 125026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnStop(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x001090F4 File Offset: 0x001072F4
	[CallerCount(0)]
	public unsafe int Method_Private_Int32_Double_PDM_1(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x00109158 File Offset: 0x00107358
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125026, XrefRangeEnd = 125053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiEventCollection MPTKCollectionToUnified(ObjectPublicIEnumerable1IList1ObfIEnumerableInLILi1ILOb1GKNBInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_MPTKCollectionToUnified_Public_MidiEventCollection_ObjectPublicIEnumerable1IList1ObfIEnumerableInLILi1ILOb1GKNBInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEventCollection>(intPtr3) : null;
		}
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x001091C8 File Offset: 0x001073C8
	[CallerCount(0)]
	public unsafe bool Method_Public_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x00109218 File Offset: 0x00107418
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x00109268 File Offset: 0x00107468
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125053, XrefRangeEnd = 125058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickupBarBegin(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A2A RID: 2602
	// (get) Token: 0x06003148 RID: 12616 RVA: 0x001092C4 File Offset: 0x001074C4
	// (set) Token: 0x06003155 RID: 12629 RVA: 0x00109758 File Offset: 0x00107958
	public unsafe bool prop_Boolean_1
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x00109368 File Offset: 0x00107568
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x001093B8 File Offset: 0x001075B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125058, XrefRangeEnd = 125062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPause(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A35 RID: 2613
	// (get) Token: 0x0600314C RID: 12620 RVA: 0x00109414 File Offset: 0x00107614
	public unsafe string prop_String_4
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125062, XrefRangeEnd = 125069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x00109460 File Offset: 0x00107660
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125069, XrefRangeEnd = 125073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_NoteOnCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVoObStInBoInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_NoteOnCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A44 RID: 2628
	// (get) Token: 0x0600314E RID: 12622 RVA: 0x001094BC File Offset: 0x001076BC
	// (set) Token: 0x06003187 RID: 12679 RVA: 0x0010A7D4 File Offset: 0x001089D4
	public unsafe float prop_Single_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_tempo_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A50 RID: 2640
	// (get) Token: 0x06003150 RID: 12624 RVA: 0x00109558 File Offset: 0x00107758
	// (set) Token: 0x060031D5 RID: 12757 RVA: 0x0010C578 File Offset: 0x0010A778
	public unsafe ObjectPublicObBMUIGJNBUIBoIEInLOUnique prop_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_MidiFile_Public_get_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObBMUIGJNBUIBoIEInLOUnique>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_MidiFile_Public_set_Void_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x001095B0 File Offset: 0x001077B0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 125074, RefRangeEnd = 125075, XrefRangeStart = 125073, XrefRangeEnd = 125074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsNoteActive(Object2PublicObBKEKObInKGEDInCGInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_IsNoteActive_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A33 RID: 2611
	// (get) Token: 0x06003152 RID: 12626 RVA: 0x00109618 File Offset: 0x00107818
	public unsafe string prop_String_3
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125075, XrefRangeEnd = 125082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_timeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x00109664 File Offset: 0x00107864
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 125096, RefRangeEnd = 125097, XrefRangeStart = 125082, XrefRangeEnd = 125096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(AudioClip param_1, AudioClip param_2, bool param_3 = false, float param_4 = 120f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Initialize_Public_Void_AudioClip_AudioClip_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x001097AC File Offset: 0x001079AC
	[CallerCount(13)]
	[CachedScanResults(RefRangeStart = 125101, RefRangeEnd = 125114, XrefRangeStart = 125098, XrefRangeEnd = 125101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A26 RID: 2598
	// (get) Token: 0x06003157 RID: 12631 RVA: 0x001097F0 File Offset: 0x001079F0
	// (set) Token: 0x060031D3 RID: 12755 RVA: 0x0010C4C8 File Offset: 0x0010A6C8
	public unsafe virtual string prop_String_0
	{
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x0010983C File Offset: 0x00107A3C
	[CallerCount(0)]
	public unsafe int Method_Private_Int32_Double_PDM_2(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A3F RID: 2623
	// (get) Token: 0x06003197 RID: 12695 RVA: 0x0010AD10 File Offset: 0x00108F10
	// (set) Token: 0x06003159 RID: 12633 RVA: 0x001098A0 File Offset: 0x00107AA0
	public unsafe bool prop_Boolean_5
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600315A RID: 12634 RVA: 0x001098F4 File Offset: 0x00107AF4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 125137, RefRangeEnd = 125138, XrefRangeStart = 125114, XrefRangeEnd = 125137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CallStartingNotes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_CallStartingNotes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600315B RID: 12635 RVA: 0x00109938 File Offset: 0x00107B38
	[CallerCount(0)]
	public unsafe Il2CppStructArray<bool> Method_Public_Il2CppStructArray_1_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
	}

	// Token: 0x0600315C RID: 12636 RVA: 0x00109990 File Offset: 0x00107B90
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Boolean_1(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A34 RID: 2612
	// (get) Token: 0x060031CA RID: 12746 RVA: 0x0010C1D4 File Offset: 0x0010A3D4
	// (set) Token: 0x0600315D RID: 12637 RVA: 0x001099E4 File Offset: 0x00107BE4
	public unsafe double prop_Double_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600315E RID: 12638 RVA: 0x00109A38 File Offset: 0x00107C38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125138, XrefRangeEnd = 125142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600315F RID: 12639 RVA: 0x00109A94 File Offset: 0x00107C94
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 125147, RefRangeEnd = 125151, XrefRangeStart = 125142, XrefRangeEnd = 125147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A3A RID: 2618
	// (get) Token: 0x060031BA RID: 12730 RVA: 0x0010BA28 File Offset: 0x00109C28
	// (set) Token: 0x06003160 RID: 12640 RVA: 0x00109AD8 File Offset: 0x00107CD8
	public unsafe int prop_Int32_2
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A2C RID: 2604
	// (get) Token: 0x06003165 RID: 12645 RVA: 0x00109C94 File Offset: 0x00107E94
	// (set) Token: 0x06003161 RID: 12641 RVA: 0x00109B2C File Offset: 0x00107D2C
	public unsafe AudioClip prop_AudioClip_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125151, XrefRangeEnd = 125152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_musicClip_Public_set_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003162 RID: 12642 RVA: 0x00109B88 File Offset: 0x00107D88
	[CallerCount(0)]
	public unsafe int Method_Private_Int32_Int32_PDM_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003163 RID: 12643 RVA: 0x00109BEC File Offset: 0x00107DEC
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Int32_1(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int32_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003164 RID: 12644 RVA: 0x00109C40 File Offset: 0x00107E40
	[CallerCount(0)]
	public unsafe void Method_Private_Void_Int32_0(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003166 RID: 12646 RVA: 0x00109CEC File Offset: 0x00107EEC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 125170, RefRangeEnd = 125172, XrefRangeStart = 125152, XrefRangeEnd = 125170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateSequencerTempo()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_UpdateSequencerTempo_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003167 RID: 12647 RVA: 0x00109D30 File Offset: 0x00107F30
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 125209, RefRangeEnd = 125212, XrefRangeStart = 125172, XrefRangeEnd = 125209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetEventPosForSeek()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SetEventPosForSeek_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A32 RID: 2610
	// (get) Token: 0x06003168 RID: 12648 RVA: 0x00109D74 File Offset: 0x00107F74
	// (set) Token: 0x06003171 RID: 12657 RVA: 0x0010A0BC File Offset: 0x001082BC
	public unsafe double prop_Double_1
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_time_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003169 RID: 12649 RVA: 0x00109DC4 File Offset: 0x00107FC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125212, XrefRangeEnd = 125216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ControlChangeCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_ControlChangeCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600316A RID: 12650 RVA: 0x00109E20 File Offset: 0x00108020
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 125253, RefRangeEnd = 125254, XrefRangeStart = 125216, XrefRangeEnd = 125253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBars()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_UpdateBars_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600316B RID: 12651 RVA: 0x00109E64 File Offset: 0x00108064
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 125259, RefRangeEnd = 125261, XrefRangeStart = 125254, XrefRangeEnd = 125259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InvokeNoteOnEvent(ObjectPublicICloneableObALInMDENInBPSiMHInUnique param_1, int param_2, bool param_3, int param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_InvokeNoteOnEvent_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x00109EF8 File Offset: 0x001080F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125261, XrefRangeEnd = 125265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnInitialized(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600316E RID: 12654 RVA: 0x00109FA8 File Offset: 0x001081A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125265, XrefRangeEnd = 125269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnMidiLoaded(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600316F RID: 12655 RVA: 0x0010A004 File Offset: 0x00108204
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125269, XrefRangeEnd = 125273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnFinished(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003170 RID: 12656 RVA: 0x0010A060 File Offset: 0x00108260
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125273, XrefRangeEnd = 125277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPause(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x0010A1B8 File Offset: 0x001083B8
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Double_0(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A3E RID: 2622
	// (get) Token: 0x06003175 RID: 12661 RVA: 0x0010A20C File Offset: 0x0010840C
	// (set) Token: 0x060031D4 RID: 12756 RVA: 0x0010C524 File Offset: 0x0010A724
	public unsafe bool prop_Boolean_4
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A3B RID: 2619
	// (get) Token: 0x06003176 RID: 12662 RVA: 0x0010A25C File Offset: 0x0010845C
	// (set) Token: 0x0600318E RID: 12686 RVA: 0x0010AA2C File Offset: 0x00108C2C
	public unsafe bool prop_Boolean_3
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x0010A2FC File Offset: 0x001084FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125277, XrefRangeEnd = 125310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000A4A RID: 2634
	// (get) Token: 0x06003179 RID: 12665 RVA: 0x0010A340 File Offset: 0x00108540
	// (set) Token: 0x06003180 RID: 12672 RVA: 0x0010A584 File Offset: 0x00108784
	public unsafe Il2CppStructArray<bool> prop_Il2CppStructArray_1_Boolean_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125314, XrefRangeEnd = 125315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A2E RID: 2606
	// (get) Token: 0x0600317B RID: 12667 RVA: 0x0010A3E8 File Offset: 0x001085E8
	// (set) Token: 0x060031B6 RID: 12726 RVA: 0x0010B8D4 File Offset: 0x00109AD4
	public unsafe float prop_Single_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x0010A488 File Offset: 0x00108688
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125310, XrefRangeEnd = 125314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickupBarEnd(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x0010A4E4 File Offset: 0x001086E4
	[CallerCount(0)]
	public unsafe double Method_Public_Double_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x0010A5E0 File Offset: 0x001087E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125315, XrefRangeEnd = 125319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnInitialized(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x0010A690 File Offset: 0x00108890
	[CallerCount(0)]
	public unsafe bool Method_Public_Boolean_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x0010A784 File Offset: 0x00108984
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x17000A4C RID: 2636
	// (get) Token: 0x06003188 RID: 12680 RVA: 0x0010A828 File Offset: 0x00108A28
	// (set) Token: 0x0600319C RID: 12700 RVA: 0x0010AECC File Offset: 0x001090CC
	public unsafe bool prop_Boolean_7
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A49 RID: 2633
	// (get) Token: 0x06003189 RID: 12681 RVA: 0x0010A878 File Offset: 0x00108A78
	// (set) Token: 0x060031AF RID: 12719 RVA: 0x0010B654 File Offset: 0x00109854
	public unsafe Il2CppStructArray<int> prop_Il2CppStructArray_1_Int32_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125610, XrefRangeEnd = 125611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A4E RID: 2638
	// (get) Token: 0x060031C4 RID: 12740 RVA: 0x0010BE84 File Offset: 0x0010A084
	// (set) Token: 0x0600318A RID: 12682 RVA: 0x0010A8D0 File Offset: 0x00108AD0
	public unsafe int prop_Int32_11
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_endBar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000A29 RID: 2601
	// (get) Token: 0x0600318B RID: 12683 RVA: 0x0010A924 File Offset: 0x00108B24
	// (set) Token: 0x060031CF RID: 12751 RVA: 0x0010C384 File Offset: 0x0010A584
	public unsafe bool prop_Boolean_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0010A974 File Offset: 0x00108B74
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125319, XrefRangeEnd = 125322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_MidiSeqStates_PDM_0(MidiSeqStates param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_MidiSeqStates_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x0010A9C8 File Offset: 0x00108BC8
	[CallerCount(29)]
	[CachedScanResults(RefRangeStart = 125345, RefRangeEnd = 125374, XrefRangeStart = 125322, XrefRangeEnd = 125345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double ConvertTimeToTicks(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ConvertTimeToTicks_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A45 RID: 2629
	// (get) Token: 0x0600318F RID: 12687 RVA: 0x0010AA80 File Offset: 0x00108C80
	public unsafe float prop_Single_3
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x0010AAD0 File Offset: 0x00108CD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125374, XrefRangeEnd = 125383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Private_Int32_Double_PDM_3(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06003191 RID: 12689 RVA: 0x0010AB34 File Offset: 0x00108D34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125383, XrefRangeEnd = 125388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003192 RID: 12690 RVA: 0x0010AB78 File Offset: 0x00108D78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125388, XrefRangeEnd = 125392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnMidiLoaded(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x0010AC30 File Offset: 0x00108E30
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 125394, RefRangeEnd = 125397, XrefRangeStart = 125393, XrefRangeEnd = 125394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ManualUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_ManualUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x0010AC74 File Offset: 0x00108E74
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual string Method_Public_Virtual_Final_New_String_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06003196 RID: 12694 RVA: 0x0010ACC0 File Offset: 0x00108EC0
	[CallerCount(0)]
	public unsafe bool Method_Public_Boolean_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x0010AD60 File Offset: 0x00108F60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125397, XrefRangeEnd = 125401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_0(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003199 RID: 12697 RVA: 0x0010ADBC File Offset: 0x00108FBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125401, XrefRangeEnd = 125404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Continue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x0010AE00 File Offset: 0x00109000
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125404, XrefRangeEnd = 125410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Boolean_Single_PDM_0(bool param_1 = false, float param_2 = 120f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Boolean_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x0010AE68 File Offset: 0x00109068
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125410, XrefRangeEnd = 125415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int Method_Private_Int32_Double_PDM_4(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000A3D RID: 2621
	// (get) Token: 0x060031CC RID: 12748 RVA: 0x0010C28C File Offset: 0x0010A48C
	// (set) Token: 0x0600319D RID: 12701 RVA: 0x0010AF20 File Offset: 0x00109120
	public unsafe int prop_Int32_4
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x0010AF74 File Offset: 0x00109174
	[CallerCount(0)]
	public unsafe void Method_Public_Void_Boolean_2(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A4B RID: 2635
	// (get) Token: 0x0600319F RID: 12703 RVA: 0x0010AFC8 File Offset: 0x001091C8
	// (set) Token: 0x060031C1 RID: 12737 RVA: 0x0010BD84 File Offset: 0x00109F84
	public unsafe Il2CppStructArray<bool> prop_Il2CppStructArray_1_Boolean_1
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125693, XrefRangeEnd = 125694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x0010B020 File Offset: 0x00109220
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125415, XrefRangeEnd = 125445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Int64_Int64_PDM_0(long param_1, long param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int64_Int64_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x0010B088 File Offset: 0x00109288
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 125565, RefRangeEnd = 125568, XrefRangeStart = 125445, XrefRangeEnd = 125565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool InitializeMidiFileMPTK(bool param_1 = false, float param_2 = 120f, bool param_3 = false, List<List<Object2PublicInBGIJInDoIKUnique>> param_4 = null, List<Object1PublicObLEByKCOOObInCHUnique> param_5 = null, List<Object2PublicByKFBDByHBPMInByBFPBUnique> param_6 = null, List<Object2PublicSBAPByMGDKSBInPLUnique> param_7 = null, List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique> param_8 = null, List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> param_9 = null, List<int> param_10 = null, double param_11 = 0.0, double param_12 = 0.0, int param_13 = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_8);
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_9);
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_10);
		ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_11;
		ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_12;
		ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_13;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_InitializeMidiFileMPTK_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x0010B244 File Offset: 0x00109444
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125569, XrefRangeEnd = 125574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnRepeat(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A41 RID: 2625
	// (get) Token: 0x060031B9 RID: 12729 RVA: 0x0010B9D8 File Offset: 0x00109BD8
	// (set) Token: 0x060031A4 RID: 12708 RVA: 0x0010B2A0 File Offset: 0x001094A0
	public unsafe int prop_Int32_5
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0010B2F4 File Offset: 0x001094F4
	[CallerCount(0)]
	public unsafe double TicksToTime(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0010B358 File Offset: 0x00109558
	[CallerCount(0)]
	public unsafe float Method_Public_Single_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x0010B3A8 File Offset: 0x001095A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125574, XrefRangeEnd = 125578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnResume(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnResume_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x0010B404 File Offset: 0x00109604
	[CallerCount(0)]
	public unsafe Il2CppStructArray<byte> Method_Public_Il2CppStructArray_1_Byte_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x0010B45C File Offset: 0x0010965C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125578, XrefRangeEnd = 125581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int SetSemitone(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x0010B514 File Offset: 0x00109714
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 125598, RefRangeEnd = 125599, XrefRangeStart = 125581, XrefRangeEnd = 125598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x0010B558 File Offset: 0x00109758
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125599, XrefRangeEnd = 125603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnFinished(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x0010B5B4 File Offset: 0x001097B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125603, XrefRangeEnd = 125605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x0010B5F8 File Offset: 0x001097F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125605, XrefRangeEnd = 125610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_1_Int32_PDM_0(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Action_1_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x0010B6B0 File Offset: 0x001098B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125611, XrefRangeEnd = 125615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_NoteOnCustomEventEvent(ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVoObStInBoInUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_NoteOnCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x0010B70C File Offset: 0x0010990C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125615, XrefRangeEnd = 125620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnTempoChange(Action<float> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x0010B768 File Offset: 0x00109968
	[CallerCount(0)]
	public unsafe double TimeToTicks(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060031B3 RID: 12723 RVA: 0x0010B7CC File Offset: 0x001099CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125620, XrefRangeEnd = 125623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031B4 RID: 12724 RVA: 0x0010B810 File Offset: 0x00109A10
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 125653, RefRangeEnd = 125655, XrefRangeStart = 125623, XrefRangeEnd = 125653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CallNotesInRange(long param_1, long param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_CallNotesInRange_Public_Void_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031B5 RID: 12725 RVA: 0x0010B878 File Offset: 0x00109A78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125655, XrefRangeEnd = 125660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickUpBar(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031B7 RID: 12727 RVA: 0x0010B928 File Offset: 0x00109B28
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125660, XrefRangeEnd = 125665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnRepeat(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031B8 RID: 12728 RVA: 0x0010B984 File Offset: 0x00109B84
	[CallerCount(0)]
	public unsafe void Method_Private_Void_Double_1(double param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Double_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031BC RID: 12732 RVA: 0x0010BAC8 File Offset: 0x00109CC8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 125679, RefRangeEnd = 125681, XrefRangeStart = 125665, XrefRangeEnd = 125679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitializeWithData(AudioClip param_1, AudioClip param_2, List<List<Object2PublicInBGIJInDoIKUnique>> param_3, List<Object1PublicObLEByKCOOObInCHUnique> param_4, List<Object2PublicSBAPByMGDKSBInPLUnique> param_5, List<Object2PublicByKFBDByHBPMInByBFPBUnique> param_6, List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique> param_7, List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> param_8, List<int> param_9, double param_10, double param_11, int param_12)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_8);
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_9);
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_10;
		ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_11;
		ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_12;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_InitializeWithData_Public_Void_AudioClip_AudioClip_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031BE RID: 12734 RVA: 0x0010BC70 File Offset: 0x00109E70
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125681, XrefRangeEnd = 125685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnResume(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnResume_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031BF RID: 12735 RVA: 0x0010BCCC File Offset: 0x00109ECC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125685, XrefRangeEnd = 125689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void remove_OnPickupBarEnd(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031C0 RID: 12736 RVA: 0x0010BD28 File Offset: 0x00109F28
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125689, XrefRangeEnd = 125693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000A52 RID: 2642
	// (get) Token: 0x060031D0 RID: 12752 RVA: 0x0010C3D8 File Offset: 0x0010A5D8
	// (set) Token: 0x060031C3 RID: 12739 RVA: 0x0010BE30 File Offset: 0x0010A030
	public unsafe bool prop_Boolean_9
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060031C5 RID: 12741 RVA: 0x0010BED4 File Offset: 0x0010A0D4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 126007, RefRangeEnd = 126009, XrefRangeStart = 125694, XrefRangeEnd = 126007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CalculateMIDIEventSeconds(bool param_1 = false, float param_2 = 120f)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_CalculateMIDIEventSeconds_Public_Void_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031C6 RID: 12742 RVA: 0x0010BF3C File Offset: 0x0010A13C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126009, XrefRangeEnd = 126014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnTempoChange(Action<float> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031C7 RID: 12743 RVA: 0x0010BF98 File Offset: 0x0010A198
	[CallerCount(0)]
	public unsafe bool Method_Public_Boolean_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031C8 RID: 12744 RVA: 0x0010BFE8 File Offset: 0x0010A1E8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 126043, RefRangeEnd = 126045, XrefRangeStart = 126014, XrefRangeEnd = 126043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBar(int param_1, bool param_2, bool param_3 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031C9 RID: 12745 RVA: 0x0010C064 File Offset: 0x0010A264
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126045, XrefRangeEnd = 126165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_PDM_0(bool param_1 = false, float param_2 = 120f, bool param_3 = false, List<List<Object2PublicInBGIJInDoIKUnique>> param_4 = null, List<Object1PublicObLEByKCOOObInCHUnique> param_5 = null, List<Object2PublicByKFBDByHBPMInByBFPBUnique> param_6 = null, List<Object2PublicSBAPByMGDKSBInPLUnique> param_7 = null, List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique> param_8 = null, List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> param_9 = null, List<int> param_10 = null, double param_11 = 0.0, double param_12 = 0.0, int param_13 = 0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_6);
		ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
		ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_8);
		ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_9);
		ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_10);
		ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_11;
		ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_12;
		ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_13;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031CB RID: 12747 RVA: 0x0010C224 File Offset: 0x0010A424
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 126197, RefRangeEnd = 126203, XrefRangeStart = 126165, XrefRangeEnd = 126197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CallActiveNotes(bool param_1, double param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_CallActiveNotes_Public_Void_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060031CD RID: 12749 RVA: 0x0010C2DC File Offset: 0x0010A4DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126203, XrefRangeEnd = 126210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x060031CE RID: 12750 RVA: 0x0010C328 File Offset: 0x0010A528
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126210, XrefRangeEnd = 126215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void add_OnPickupBarBegin(Action<int> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060031D1 RID: 12753 RVA: 0x0010C428 File Offset: 0x0010A628
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031D2 RID: 12754 RVA: 0x0010C478 File Offset: 0x0010A678
	[CallerCount(0)]
	public unsafe int Method_Public_Int32_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031D6 RID: 12758 RVA: 0x0010C5D4 File Offset: 0x0010A7D4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 126321, RefRangeEnd = 126323, XrefRangeStart = 126215, XrefRangeEnd = 126321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Private_Boolean_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.NativeMethodInfoPtr_Method_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060031D7 RID: 12759 RVA: 0x0010C624 File Offset: 0x0010A824
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSequencer()
	{
		Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "MidiSequencer");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr);
		MidiSequencer.NativeFieldInfoPtr_tempoEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "tempoEvents");
		MidiSequencer.NativeFieldInfoPtr_sustainEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "sustainEvents");
		MidiSequencer.NativeFieldInfoPtr_timeSignatureEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "timeSignatureEvents");
		MidiSequencer.NativeFieldInfoPtr_keySignatureEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "keySignatureEvents");
		MidiSequencer.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<NJHCAEOBMPF>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LHDOMFCBKFE>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "debug");
		MidiSequencer.NativeFieldInfoPtr_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "synchronizationContext");
		MidiSequencer.NativeFieldInfoPtr_playingDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "playingDelay");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "KCKKAGJMHMI");
		MidiSequencer.NativeFieldInfoPtr_field_Private_MidiSeqStates_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MHIMKMIFDFH");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<HPCNFKEODEH>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<DAMGFGJNHNE>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_AudioClip_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<JEIJFOGOMLC>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<EEFOBHBMAMH>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<FCLELIGBPOK>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<IJDALBBPDOJ>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<NNGEBFACLJJ>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<HKHPAGMNLFG>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<BBOFEGIGCNB>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<PCKOPKPNHJK>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<OPLGOPHDNKL>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<FIDGLMBLKPF>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<ABGCJBIBLDE>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<COMLNIEMHCA>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LDEDNGADPEI>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<OOKFOOMNFEF>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<AAJODGAGHFG>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<ACNKAANGLNK>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<OCPCLMOEBLG>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<OJIFLMHFFKC>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<CDJCJEJGKHC>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<ODBCCGLBAIA>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<EDNKAPGGPKD>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_PPQNMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PPQNMinValue");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<KFEBMMFOADL>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<ANHHKKAHCHG>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LMJJGBIKBLD>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LCIJEDAAABF>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<KICEMJJHINE>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<JFBFJFKLGNH>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<FFKPOIJJDBD>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<FCDPNEPLOLP>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<FFNDPLKFCLI>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<EPLOLEEMNJK>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<DHAICNBPLBM>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LPFNHEDEDMI>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<GBOAEDOGKKN>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FNCBJAHFOAM");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PBDMPJLEOCD");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "DMIHCGEENFD");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "JNJPKKNILNJ");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PDCBPILNMLB");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "NNPALLIHHHI");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "IMALDLFLLME");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FHIJMKHBCKN");
		MidiSequencer.NativeFieldInfoPtr_lastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "lastTime");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "GDEFDHBJMNK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "AKKMGCDKAJP");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FLKFLFLJHJA");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "HACIFHDCGAK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "KNIAJBMBEJH");
		MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "GGGJGHMNCIE");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Object1PublicObCJInNAOMObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "CJICBDMFILG");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "IEBJJLLMHGH");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "ENOKMCDPONF");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "KPKPHGBDNFK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "LICBEICNMEK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<PICILIOIKKF>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<MGCKCJHBGPE>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<LNIAKFCCNIN>k__BackingField");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FLFALKIPLOO");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "JFOFOKEOCML");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PHOLKADKNEH");
		MidiSequencer.NativeFieldInfoPtr_renderingVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "renderingVideo");
		MidiSequencer.NativeFieldInfoPtr_renderTimestep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "renderTimestep");
		MidiSequencer.NativeFieldInfoPtr_timePlayStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "timePlayStarted");
		MidiSequencer.NativeFieldInfoPtr_sequencerTimePlayStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "sequencerTimePlayStarted");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Double_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "DKCMJKCCHMC");
		MidiSequencer.NativeFieldInfoPtr_frameNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "frameNumber");
		MidiSequencer.NativeFieldInfoPtr_renderFramerate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "renderFramerate");
		MidiSequencer.NativeFieldInfoPtr_bars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "bars");
		MidiSequencer.NativeFieldInfoPtr_originalLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "originalLength");
		MidiSequencer.NativeFieldInfoPtr_tempoTrackToUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "tempoTrackToUse");
		MidiSequencer.NativeFieldInfoPtr_trackTempoEventsMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "trackTempoEventsMax");
		MidiSequencer.NativeFieldInfoPtr_tracksAreTimeStacked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "tracksAreTimeStacked");
		MidiSequencer.NativeFieldInfoPtr_channels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "channels");
		MidiSequencer.NativeFieldInfoPtr_field_Private_IRandom_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "EIFJPGGIJNM");
		MidiSequencer.NativeFieldInfoPtr_PianoRollMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PianoRollMode");
		MidiSequencer.NativeFieldInfoPtr_PianoRollSeekConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PianoRollSeekConstant");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "NLHLPLHGKOI");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "CMDFJPCEJKB");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "DNKJNCDACHF");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FDNDGIGJGPB");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "BEIPMHNGBJO");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "JGMOOPJPGBC");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "ELLAJMJJOAF");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "BFAEEAJEBJO");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "AMHMBJPNOJD");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "JKMMCEPGFDL");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "DALEBLENPOL");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "GBGKFEJBHLL");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MGDMKNMNFIB");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "IIACDBFFJGD");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "PPCGKMHGKIK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "KGMHIPANFHM");
		MidiSequencer.NativeFieldInfoPtr_fireEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "fireEvents");
		MidiSequencer.NativeFieldInfoPtr_useChannelForTrackColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "useChannelForTrackColors");
		MidiSequencer.NativeFieldInfoPtr_MusicInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MusicInterface");
		MidiSequencer.NativeFieldInfoPtr_field_Private_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "EBJBGOIFGGF");
		MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoObStInBoInUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "HJFFJFCMIMK");
		MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "LKFJMELCAFM");
		MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "JPGHGJOKEDL");
		MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MicrosecondsPerMinute");
		MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MicrosecondsPerSecond");
		MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "MicrosecondsPerMillisecond");
		MidiSequencer.NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671036);
		MidiSequencer.NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671037);
		MidiSequencer.NativeMethodInfoPtr_set_ticks_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671038);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671039);
		MidiSequencer.NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671040);
		MidiSequencer.NativeMethodInfoPtr_get_beat_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671041);
		MidiSequencer.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671042);
		MidiSequencer.NativeMethodInfoPtr_get_bar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671043);
		MidiSequencer.NativeMethodInfoPtr_get_durationString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671044);
		MidiSequencer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671045);
		MidiSequencer.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671046);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671047);
		MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTimeForTempoInit_Public_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671048);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671049);
		MidiSequencer.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671050);
		MidiSequencer.NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671051);
		MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTime_Public_Single_Double_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671052);
		MidiSequencer.NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671053);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671054);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671055);
		MidiSequencer.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671056);
		MidiSequencer.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671057);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671058);
		MidiSequencer.NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671059);
		MidiSequencer.NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671060);
		MidiSequencer.NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671061);
		MidiSequencer.NativeMethodInfoPtr_ResetSequencer_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671062);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Single_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671063);
		MidiSequencer.NativeMethodInfoPtr_get_ticks_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671064);
		MidiSequencer.NativeMethodInfoPtr_SortEvents_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671065);
		MidiSequencer.NativeMethodInfoPtr_remove_PitchWheelCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671066);
		MidiSequencer.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671067);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671068);
		MidiSequencer.NativeMethodInfoPtr_FillWithExistingData_Public_Void_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671069);
		MidiSequencer.NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671070);
		MidiSequencer.NativeMethodInfoPtr_ConvertTicksToTimeSlow_Public_Single_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671071);
		MidiSequencer.NativeMethodInfoPtr_MPTKToUnifiedEvent_Public_MidiEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671072);
		MidiSequencer.NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671073);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671074);
		MidiSequencer.NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671075);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671076);
		MidiSequencer.NativeMethodInfoPtr_get_MidiBytes_Public_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671077);
		MidiSequencer.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671078);
		MidiSequencer.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671079);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671080);
		MidiSequencer.NativeMethodInfoPtr_Play_Public_Void_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671081);
		MidiSequencer.NativeMethodInfoPtr_add_PitchWheelCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671082);
		MidiSequencer.NativeMethodInfoPtr_add_ControlChangeCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671083);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Int32_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671084);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671085);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671086);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671087);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671088);
		MidiSequencer.NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671089);
		MidiSequencer.NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671090);
		MidiSequencer.NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671091);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671092);
		MidiSequencer.NativeMethodInfoPtr_MPTKCollectionToUnified_Public_MidiEventCollection_ObjectPublicIEnumerable1IList1ObfIEnumerableInLILi1ILOb1GKNBInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671093);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671094);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671095);
		MidiSequencer.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671096);
		MidiSequencer.NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671097);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671098);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671099);
		MidiSequencer.NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671100);
		MidiSequencer.NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671101);
		MidiSequencer.NativeMethodInfoPtr_remove_NoteOnCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671102);
		MidiSequencer.NativeMethodInfoPtr_get_tempo_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671103);
		MidiSequencer.NativeMethodInfoPtr_get_musicClipId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671104);
		MidiSequencer.NativeMethodInfoPtr_get_MidiFile_Public_get_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671105);
		MidiSequencer.NativeMethodInfoPtr_IsNoteActive_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671106);
		MidiSequencer.NativeMethodInfoPtr_get_timeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671107);
		MidiSequencer.NativeMethodInfoPtr_Initialize_Public_Void_AudioClip_AudioClip_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671108);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671109);
		MidiSequencer.NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671110);
		MidiSequencer.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671111);
		MidiSequencer.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671112);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671113);
		MidiSequencer.NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671114);
		MidiSequencer.NativeMethodInfoPtr_CallStartingNotes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671115);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671116);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671117);
		MidiSequencer.NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671118);
		MidiSequencer.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671119);
		MidiSequencer.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671120);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671121);
		MidiSequencer.NativeMethodInfoPtr_set_musicClip_Public_set_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671122);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671123);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671124);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671125);
		MidiSequencer.NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671126);
		MidiSequencer.NativeMethodInfoPtr_UpdateSequencerTempo_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671127);
		MidiSequencer.NativeMethodInfoPtr_SetEventPosForSeek_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671128);
		MidiSequencer.NativeMethodInfoPtr_get_time_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671129);
		MidiSequencer.NativeMethodInfoPtr_remove_ControlChangeCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671130);
		MidiSequencer.NativeMethodInfoPtr_UpdateBars_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671131);
		MidiSequencer.NativeMethodInfoPtr_InvokeNoteOnEvent_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671132);
		MidiSequencer.NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671133);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671134);
		MidiSequencer.NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671135);
		MidiSequencer.NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671136);
		MidiSequencer.NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671137);
		MidiSequencer.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671138);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671139);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671140);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671141);
		MidiSequencer.NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671142);
		MidiSequencer.NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671143);
		MidiSequencer.NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671144);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671145);
		MidiSequencer.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671146);
		MidiSequencer.NativeMethodInfoPtr_get_duration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671147);
		MidiSequencer.NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671148);
		MidiSequencer.NativeMethodInfoPtr_get_music_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671149);
		MidiSequencer.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671150);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Double_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671151);
		MidiSequencer.NativeMethodInfoPtr_get_startBar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671152);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671153);
		MidiSequencer.NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671154);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671155);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671156);
		MidiSequencer.NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671157);
		MidiSequencer.NativeMethodInfoPtr_get_State_Public_get_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671158);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671159);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671160);
		MidiSequencer.NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671161);
		MidiSequencer.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671162);
		MidiSequencer.NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671163);
		MidiSequencer.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671164);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_MidiSeqStates_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671165);
		MidiSequencer.NativeMethodInfoPtr_ConvertTimeToTicks_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671166);
		MidiSequencer.NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671167);
		MidiSequencer.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671168);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671169);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671170);
		MidiSequencer.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671171);
		MidiSequencer.NativeMethodInfoPtr_set_MidiBytes_Public_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671172);
		MidiSequencer.NativeMethodInfoPtr_ManualUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671173);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671174);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671175);
		MidiSequencer.NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671176);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671177);
		MidiSequencer.NativeMethodInfoPtr_Continue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671178);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Boolean_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671179);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671180);
		MidiSequencer.NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671181);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671182);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671183);
		MidiSequencer.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671184);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Int64_Int64_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671185);
		MidiSequencer.NativeMethodInfoPtr_InitializeMidiFileMPTK_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671186);
		MidiSequencer.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671187);
		MidiSequencer.NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671188);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671189);
		MidiSequencer.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671190);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671191);
		MidiSequencer.NativeMethodInfoPtr_add_OnResume_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671192);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671193);
		MidiSequencer.NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671194);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Int32_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671195);
		MidiSequencer.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671196);
		MidiSequencer.NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671197);
		MidiSequencer.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671198);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_Action_1_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671199);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671200);
		MidiSequencer.NativeMethodInfoPtr_add_NoteOnCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671201);
		MidiSequencer.NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671202);
		MidiSequencer.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671203);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671204);
		MidiSequencer.NativeMethodInfoPtr_CallNotesInRange_Public_Void_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671205);
		MidiSequencer.NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671206);
		MidiSequencer.NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671207);
		MidiSequencer.NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671208);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Void_Double_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671209);
		MidiSequencer.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671210);
		MidiSequencer.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671211);
		MidiSequencer.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671212);
		MidiSequencer.NativeMethodInfoPtr_InitializeWithData_Public_Void_AudioClip_AudioClip_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671213);
		MidiSequencer.NativeMethodInfoPtr_get_speed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671214);
		MidiSequencer.NativeMethodInfoPtr_remove_OnResume_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671215);
		MidiSequencer.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671216);
		MidiSequencer.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671217);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671218);
		MidiSequencer.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671219);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671220);
		MidiSequencer.NativeMethodInfoPtr_get_endBar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671221);
		MidiSequencer.NativeMethodInfoPtr_CalculateMIDIEventSeconds_Public_Void_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671222);
		MidiSequencer.NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671223);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671224);
		MidiSequencer.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671225);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671226);
		MidiSequencer.NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671227);
		MidiSequencer.NativeMethodInfoPtr_CallActiveNotes_Public_Void_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671228);
		MidiSequencer.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671229);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671230);
		MidiSequencer.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671231);
		MidiSequencer.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671232);
		MidiSequencer.NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671233);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671234);
		MidiSequencer.NativeMethodInfoPtr_Method_Public_Int32_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671235);
		MidiSequencer.NativeMethodInfoPtr_set_Id_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671236);
		MidiSequencer.NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671237);
		MidiSequencer.NativeMethodInfoPtr_set_MidiFile_Public_set_Void_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671238);
		MidiSequencer.NativeMethodInfoPtr_Method_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, 100671239);
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x000057FC File Offset: 0x000039FC
	public MidiSequencer(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170009B2 RID: 2482
	// (get) Token: 0x060031D9 RID: 12761 RVA: 0x0010DF54 File Offset: 0x0010C154
	// (set) Token: 0x060031DA RID: 12762 RVA: 0x0010DF88 File Offset: 0x0010C188
	public unsafe List<List<Object2PublicInBGIJInDoIKUnique>> tempoEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tempoEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<List<Object2PublicInBGIJInDoIKUnique>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tempoEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009B3 RID: 2483
	// (get) Token: 0x060031DB RID: 12763 RVA: 0x0010DFB0 File Offset: 0x0010C1B0
	// (set) Token: 0x060031DC RID: 12764 RVA: 0x0010DFE4 File Offset: 0x0010C1E4
	public unsafe List<Object1PublicObLEByKCOOObInCHUnique> sustainEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_sustainEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object1PublicObLEByKCOOObInCHUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_sustainEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009B4 RID: 2484
	// (get) Token: 0x060031DD RID: 12765 RVA: 0x0010E00C File Offset: 0x0010C20C
	// (set) Token: 0x060031DE RID: 12766 RVA: 0x0010E040 File Offset: 0x0010C240
	public unsafe List<Object2PublicByKFBDByHBPMInByBFPBUnique> timeSignatureEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_timeSignatureEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object2PublicByKFBDByHBPMInByBFPBUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_timeSignatureEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009B5 RID: 2485
	// (get) Token: 0x060031DF RID: 12767 RVA: 0x0010E068 File Offset: 0x0010C268
	// (set) Token: 0x060031E0 RID: 12768 RVA: 0x0010E09C File Offset: 0x0010C29C
	public unsafe List<Object2PublicSBAPByMGDKSBInPLUnique> keySignatureEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_keySignatureEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Object2PublicSBAPByMGDKSBInPLUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_keySignatureEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009B6 RID: 2486
	// (get) Token: 0x060031E1 RID: 12769 RVA: 0x0010E0C4 File Offset: 0x0010C2C4
	// (set) Token: 0x060031E2 RID: 12770 RVA: 0x0010E0ED File Offset: 0x0010C2ED
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170009B7 RID: 2487
	// (get) Token: 0x060031E3 RID: 12771 RVA: 0x0010E114 File Offset: 0x0010C314
	// (set) Token: 0x060031E4 RID: 12772 RVA: 0x0010E13D File Offset: 0x0010C33D
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170009B8 RID: 2488
	// (get) Token: 0x060031E5 RID: 12773 RVA: 0x0010E164 File Offset: 0x0010C364
	// (set) Token: 0x060031E6 RID: 12774 RVA: 0x0010E18C File Offset: 0x0010C38C
	public unsafe bool debug
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_debug);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_debug)) = value;
		}
	}

	// Token: 0x170009B9 RID: 2489
	// (get) Token: 0x060031E7 RID: 12775 RVA: 0x0010E1B0 File Offset: 0x0010C3B0
	// (set) Token: 0x060031E8 RID: 12776 RVA: 0x0010E1D8 File Offset: 0x0010C3D8
	public unsafe MidiSequencer.EnumNPublicSealedvaMiMuVoMa5vUnique synchronizationContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_synchronizationContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_synchronizationContext)) = value;
		}
	}

	// Token: 0x170009BA RID: 2490
	// (get) Token: 0x060031E9 RID: 12777 RVA: 0x0010E1FC File Offset: 0x0010C3FC
	// (set) Token: 0x060031EA RID: 12778 RVA: 0x0010E224 File Offset: 0x0010C424
	public unsafe float playingDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_playingDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_playingDelay)) = value;
		}
	}

	// Token: 0x170009BB RID: 2491
	// (get) Token: 0x060031EB RID: 12779 RVA: 0x0010E248 File Offset: 0x0010C448
	// (set) Token: 0x060031EC RID: 12780 RVA: 0x0010E270 File Offset: 0x0010C470
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x170009BC RID: 2492
	// (get) Token: 0x060031ED RID: 12781 RVA: 0x0010E294 File Offset: 0x0010C494
	// (set) Token: 0x060031EE RID: 12782 RVA: 0x0010E2BC File Offset: 0x0010C4BC
	public unsafe MidiSeqStates field_Private_MidiSeqStates_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MidiSeqStates_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MidiSeqStates_0)) = value;
		}
	}

	// Token: 0x170009BD RID: 2493
	// (get) Token: 0x060031EF RID: 12783 RVA: 0x0010E2E0 File Offset: 0x0010C4E0
	// (set) Token: 0x060031F0 RID: 12784 RVA: 0x0010E308 File Offset: 0x0010C508
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x170009BE RID: 2494
	// (get) Token: 0x060031F1 RID: 12785 RVA: 0x0010E32C File Offset: 0x0010C52C
	// (set) Token: 0x060031F2 RID: 12786 RVA: 0x0010E354 File Offset: 0x0010C554
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x170009BF RID: 2495
	// (get) Token: 0x060031F3 RID: 12787 RVA: 0x0010E378 File Offset: 0x0010C578
	// (set) Token: 0x060031F4 RID: 12788 RVA: 0x0010E3AC File Offset: 0x0010C5AC
	public unsafe AudioClip field_Private_AudioClip_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_AudioClip_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_AudioClip_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009C0 RID: 2496
	// (get) Token: 0x060031F5 RID: 12789 RVA: 0x0010E3D4 File Offset: 0x0010C5D4
	// (set) Token: 0x060031F6 RID: 12790 RVA: 0x0010E3FD File Offset: 0x0010C5FD
	public unsafe string field_Private_String_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170009C1 RID: 2497
	// (get) Token: 0x060031F7 RID: 12791 RVA: 0x0010E424 File Offset: 0x0010C624
	// (set) Token: 0x060031F8 RID: 12792 RVA: 0x0010E44C File Offset: 0x0010C64C
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x170009C2 RID: 2498
	// (get) Token: 0x060031F9 RID: 12793 RVA: 0x0010E470 File Offset: 0x0010C670
	// (set) Token: 0x060031FA RID: 12794 RVA: 0x0010E498 File Offset: 0x0010C698
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x170009C3 RID: 2499
	// (get) Token: 0x060031FB RID: 12795 RVA: 0x0010E4BC File Offset: 0x0010C6BC
	// (set) Token: 0x060031FC RID: 12796 RVA: 0x0010E4E4 File Offset: 0x0010C6E4
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x170009C4 RID: 2500
	// (get) Token: 0x060031FD RID: 12797 RVA: 0x0010E508 File Offset: 0x0010C708
	// (set) Token: 0x060031FE RID: 12798 RVA: 0x0010E530 File Offset: 0x0010C730
	public unsafe double field_Private_Double_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_0)) = value;
		}
	}

	// Token: 0x170009C5 RID: 2501
	// (get) Token: 0x060031FF RID: 12799 RVA: 0x0010E554 File Offset: 0x0010C754
	// (set) Token: 0x06003200 RID: 12800 RVA: 0x0010E57C File Offset: 0x0010C77C
	public unsafe double field_Private_Double_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_1)) = value;
		}
	}

	// Token: 0x170009C6 RID: 2502
	// (get) Token: 0x06003201 RID: 12801 RVA: 0x0010E5A0 File Offset: 0x0010C7A0
	// (set) Token: 0x06003202 RID: 12802 RVA: 0x0010E5C8 File Offset: 0x0010C7C8
	public unsafe double field_Private_Double_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_2)) = value;
		}
	}

	// Token: 0x170009C7 RID: 2503
	// (get) Token: 0x06003203 RID: 12803 RVA: 0x0010E5EC File Offset: 0x0010C7EC
	// (set) Token: 0x06003204 RID: 12804 RVA: 0x0010E614 File Offset: 0x0010C814
	public unsafe double field_Private_Double_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_3)) = value;
		}
	}

	// Token: 0x170009C8 RID: 2504
	// (get) Token: 0x06003205 RID: 12805 RVA: 0x0010E638 File Offset: 0x0010C838
	// (set) Token: 0x06003206 RID: 12806 RVA: 0x0010E660 File Offset: 0x0010C860
	public unsafe double field_Private_Double_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_4)) = value;
		}
	}

	// Token: 0x170009C9 RID: 2505
	// (get) Token: 0x06003207 RID: 12807 RVA: 0x0010E684 File Offset: 0x0010C884
	// (set) Token: 0x06003208 RID: 12808 RVA: 0x0010E6AC File Offset: 0x0010C8AC
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x170009CA RID: 2506
	// (get) Token: 0x06003209 RID: 12809 RVA: 0x0010E6D0 File Offset: 0x0010C8D0
	// (set) Token: 0x0600320A RID: 12810 RVA: 0x0010E6F8 File Offset: 0x0010C8F8
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x170009CB RID: 2507
	// (get) Token: 0x0600320B RID: 12811 RVA: 0x0010E71C File Offset: 0x0010C91C
	// (set) Token: 0x0600320C RID: 12812 RVA: 0x0010E744 File Offset: 0x0010C944
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x170009CC RID: 2508
	// (get) Token: 0x0600320D RID: 12813 RVA: 0x0010E768 File Offset: 0x0010C968
	// (set) Token: 0x0600320E RID: 12814 RVA: 0x0010E790 File Offset: 0x0010C990
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x170009CD RID: 2509
	// (get) Token: 0x0600320F RID: 12815 RVA: 0x0010E7B4 File Offset: 0x0010C9B4
	// (set) Token: 0x06003210 RID: 12816 RVA: 0x0010E7DC File Offset: 0x0010C9DC
	public unsafe int field_Private_Int32_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
		}
	}

	// Token: 0x170009CE RID: 2510
	// (get) Token: 0x06003211 RID: 12817 RVA: 0x0010E800 File Offset: 0x0010CA00
	// (set) Token: 0x06003212 RID: 12818 RVA: 0x0010E828 File Offset: 0x0010CA28
	public unsafe bool field_Private_Boolean_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
		}
	}

	// Token: 0x170009CF RID: 2511
	// (get) Token: 0x06003213 RID: 12819 RVA: 0x0010E84C File Offset: 0x0010CA4C
	// (set) Token: 0x06003214 RID: 12820 RVA: 0x0010E874 File Offset: 0x0010CA74
	public unsafe bool field_Private_Boolean_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
		}
	}

	// Token: 0x170009D0 RID: 2512
	// (get) Token: 0x06003215 RID: 12821 RVA: 0x0010E898 File Offset: 0x0010CA98
	// (set) Token: 0x06003216 RID: 12822 RVA: 0x0010E8C0 File Offset: 0x0010CAC0
	public unsafe bool field_Private_Boolean_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
		}
	}

	// Token: 0x170009D1 RID: 2513
	// (get) Token: 0x06003217 RID: 12823 RVA: 0x0010E8E4 File Offset: 0x0010CAE4
	// (set) Token: 0x06003218 RID: 12824 RVA: 0x0010E90C File Offset: 0x0010CB0C
	public unsafe int field_Private_Int32_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
		}
	}

	// Token: 0x170009D2 RID: 2514
	// (get) Token: 0x06003219 RID: 12825 RVA: 0x0010E930 File Offset: 0x0010CB30
	// (set) Token: 0x0600321A RID: 12826 RVA: 0x0010E958 File Offset: 0x0010CB58
	public unsafe int field_Private_Int32_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
		}
	}

	// Token: 0x170009D3 RID: 2515
	// (get) Token: 0x0600321B RID: 12827 RVA: 0x0010E97C File Offset: 0x0010CB7C
	// (set) Token: 0x0600321C RID: 12828 RVA: 0x0010E9A4 File Offset: 0x0010CBA4
	public unsafe int field_Private_Int32_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_7)) = value;
		}
	}

	// Token: 0x170009D4 RID: 2516
	// (get) Token: 0x0600321D RID: 12829 RVA: 0x0010E9C8 File Offset: 0x0010CBC8
	// (set) Token: 0x0600321E RID: 12830 RVA: 0x0010E9F0 File Offset: 0x0010CBF0
	public unsafe int PPQNMinValue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PPQNMinValue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PPQNMinValue)) = value;
		}
	}

	// Token: 0x170009D5 RID: 2517
	// (get) Token: 0x0600321F RID: 12831 RVA: 0x0010EA14 File Offset: 0x0010CC14
	// (set) Token: 0x06003220 RID: 12832 RVA: 0x0010EA3C File Offset: 0x0010CC3C
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x170009D6 RID: 2518
	// (get) Token: 0x06003221 RID: 12833 RVA: 0x0010EA60 File Offset: 0x0010CC60
	// (set) Token: 0x06003222 RID: 12834 RVA: 0x0010EA88 File Offset: 0x0010CC88
	public unsafe int field_Private_Int32_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_8)) = value;
		}
	}

	// Token: 0x170009D7 RID: 2519
	// (get) Token: 0x06003223 RID: 12835 RVA: 0x0010EAAC File Offset: 0x0010CCAC
	// (set) Token: 0x06003224 RID: 12836 RVA: 0x0010EAD4 File Offset: 0x0010CCD4
	public unsafe int field_Private_Int32_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_9)) = value;
		}
	}

	// Token: 0x170009D8 RID: 2520
	// (get) Token: 0x06003225 RID: 12837 RVA: 0x0010EAF8 File Offset: 0x0010CCF8
	// (set) Token: 0x06003226 RID: 12838 RVA: 0x0010EB2C File Offset: 0x0010CD2C
	public unsafe List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> field_Private_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IList<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009D9 RID: 2521
	// (get) Token: 0x06003227 RID: 12839 RVA: 0x0010EB54 File Offset: 0x0010CD54
	// (set) Token: 0x06003228 RID: 12840 RVA: 0x0010EB88 File Offset: 0x0010CD88
	public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009DA RID: 2522
	// (get) Token: 0x06003229 RID: 12841 RVA: 0x0010EBB0 File Offset: 0x0010CDB0
	// (set) Token: 0x0600322A RID: 12842 RVA: 0x0010EBE4 File Offset: 0x0010CDE4
	public unsafe Il2CppStructArray<bool> field_Private_Il2CppStructArray_1_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009DB RID: 2523
	// (get) Token: 0x0600322B RID: 12843 RVA: 0x0010EC0C File Offset: 0x0010CE0C
	// (set) Token: 0x0600322C RID: 12844 RVA: 0x0010EC40 File Offset: 0x0010CE40
	public unsafe Il2CppStructArray<bool> field_Private_Il2CppStructArray_1_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009DC RID: 2524
	// (get) Token: 0x0600322D RID: 12845 RVA: 0x0010EC68 File Offset: 0x0010CE68
	// (set) Token: 0x0600322E RID: 12846 RVA: 0x0010EC90 File Offset: 0x0010CE90
	public unsafe bool field_Private_Boolean_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
		}
	}

	// Token: 0x170009DD RID: 2525
	// (get) Token: 0x0600322F RID: 12847 RVA: 0x0010ECB4 File Offset: 0x0010CEB4
	// (set) Token: 0x06003230 RID: 12848 RVA: 0x0010ECDC File Offset: 0x0010CEDC
	public unsafe int field_Private_Int32_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_10)) = value;
		}
	}

	// Token: 0x170009DE RID: 2526
	// (get) Token: 0x06003231 RID: 12849 RVA: 0x0010ED00 File Offset: 0x0010CF00
	// (set) Token: 0x06003232 RID: 12850 RVA: 0x0010ED28 File Offset: 0x0010CF28
	public unsafe int field_Private_Int32_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_11)) = value;
		}
	}

	// Token: 0x170009DF RID: 2527
	// (get) Token: 0x06003233 RID: 12851 RVA: 0x0010ED4C File Offset: 0x0010CF4C
	// (set) Token: 0x06003234 RID: 12852 RVA: 0x0010ED74 File Offset: 0x0010CF74
	public unsafe bool field_Private_Boolean_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
		}
	}

	// Token: 0x170009E0 RID: 2528
	// (get) Token: 0x06003235 RID: 12853 RVA: 0x0010ED98 File Offset: 0x0010CF98
	// (set) Token: 0x06003236 RID: 12854 RVA: 0x0010EDCC File Offset: 0x0010CFCC
	public unsafe ObjectPublicObBMUIGJNBUIBoIEInLOUnique field_Private_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicObBMUIGJNBUIBoIEInLOUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009E1 RID: 2529
	// (get) Token: 0x06003237 RID: 12855 RVA: 0x0010EDF4 File Offset: 0x0010CFF4
	// (set) Token: 0x06003238 RID: 12856 RVA: 0x0010EE28 File Offset: 0x0010D028
	public unsafe Il2CppStructArray<byte> field_Private_Il2CppStructArray_1_Byte_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009E2 RID: 2530
	// (get) Token: 0x06003239 RID: 12857 RVA: 0x0010EE50 File Offset: 0x0010D050
	// (set) Token: 0x0600323A RID: 12858 RVA: 0x0010EE78 File Offset: 0x0010D078
	public unsafe int field_Private_Int32_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_12)) = value;
		}
	}

	// Token: 0x170009E3 RID: 2531
	// (get) Token: 0x0600323B RID: 12859 RVA: 0x0010EE9C File Offset: 0x0010D09C
	// (set) Token: 0x0600323C RID: 12860 RVA: 0x0010EEC4 File Offset: 0x0010D0C4
	public unsafe int field_Private_Int32_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_13)) = value;
		}
	}

	// Token: 0x170009E4 RID: 2532
	// (get) Token: 0x0600323D RID: 12861 RVA: 0x0010EEE8 File Offset: 0x0010D0E8
	// (set) Token: 0x0600323E RID: 12862 RVA: 0x0010EF10 File Offset: 0x0010D110
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x170009E5 RID: 2533
	// (get) Token: 0x0600323F RID: 12863 RVA: 0x0010EF34 File Offset: 0x0010D134
	// (set) Token: 0x06003240 RID: 12864 RVA: 0x0010EF5C File Offset: 0x0010D15C
	public unsafe double field_Private_Double_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_5)) = value;
		}
	}

	// Token: 0x170009E6 RID: 2534
	// (get) Token: 0x06003241 RID: 12865 RVA: 0x0010EF80 File Offset: 0x0010D180
	// (set) Token: 0x06003242 RID: 12866 RVA: 0x0010EFA8 File Offset: 0x0010D1A8
	public unsafe double field_Private_Double_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_6)) = value;
		}
	}

	// Token: 0x170009E7 RID: 2535
	// (get) Token: 0x06003243 RID: 12867 RVA: 0x0010EFCC File Offset: 0x0010D1CC
	// (set) Token: 0x06003244 RID: 12868 RVA: 0x0010EFF4 File Offset: 0x0010D1F4
	public unsafe int field_Private_Int32_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_14)) = value;
		}
	}

	// Token: 0x170009E8 RID: 2536
	// (get) Token: 0x06003245 RID: 12869 RVA: 0x0010F018 File Offset: 0x0010D218
	// (set) Token: 0x06003246 RID: 12870 RVA: 0x0010F040 File Offset: 0x0010D240
	public unsafe bool field_Private_Boolean_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
		}
	}

	// Token: 0x170009E9 RID: 2537
	// (get) Token: 0x06003247 RID: 12871 RVA: 0x0010F064 File Offset: 0x0010D264
	// (set) Token: 0x06003248 RID: 12872 RVA: 0x0010F08C File Offset: 0x0010D28C
	public unsafe double field_Private_Double_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_7)) = value;
		}
	}

	// Token: 0x170009EA RID: 2538
	// (get) Token: 0x06003249 RID: 12873 RVA: 0x0010F0B0 File Offset: 0x0010D2B0
	// (set) Token: 0x0600324A RID: 12874 RVA: 0x0010F0D8 File Offset: 0x0010D2D8
	public unsafe double lastTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_lastTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_lastTime)) = value;
		}
	}

	// Token: 0x170009EB RID: 2539
	// (get) Token: 0x0600324B RID: 12875 RVA: 0x0010F0FC File Offset: 0x0010D2FC
	// (set) Token: 0x0600324C RID: 12876 RVA: 0x0010F124 File Offset: 0x0010D324
	public unsafe double field_Private_Double_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_8)) = value;
		}
	}

	// Token: 0x170009EC RID: 2540
	// (get) Token: 0x0600324D RID: 12877 RVA: 0x0010F148 File Offset: 0x0010D348
	// (set) Token: 0x0600324E RID: 12878 RVA: 0x0010F170 File Offset: 0x0010D370
	public unsafe double field_Private_Double_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_9)) = value;
		}
	}

	// Token: 0x170009ED RID: 2541
	// (get) Token: 0x0600324F RID: 12879 RVA: 0x0010F194 File Offset: 0x0010D394
	// (set) Token: 0x06003250 RID: 12880 RVA: 0x0010F1BC File Offset: 0x0010D3BC
	public unsafe double field_Private_Double_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_10)) = value;
		}
	}

	// Token: 0x170009EE RID: 2542
	// (get) Token: 0x06003251 RID: 12881 RVA: 0x0010F1E0 File Offset: 0x0010D3E0
	// (set) Token: 0x06003252 RID: 12882 RVA: 0x0010F208 File Offset: 0x0010D408
	public unsafe double field_Private_Double_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_11)) = value;
		}
	}

	// Token: 0x170009EF RID: 2543
	// (get) Token: 0x06003253 RID: 12883 RVA: 0x0010F22C File Offset: 0x0010D42C
	// (set) Token: 0x06003254 RID: 12884 RVA: 0x0010F254 File Offset: 0x0010D454
	public unsafe EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique field_Private_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_0)) = value;
		}
	}

	// Token: 0x170009F0 RID: 2544
	// (get) Token: 0x06003255 RID: 12885 RVA: 0x0010F278 File Offset: 0x0010D478
	// (set) Token: 0x06003256 RID: 12886 RVA: 0x0010F2AC File Offset: 0x0010D4AC
	public unsafe ObjectPublicICloneableObALInMDENInBPSiMHInUnique field_Private_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009F1 RID: 2545
	// (get) Token: 0x06003257 RID: 12887 RVA: 0x0010F2D4 File Offset: 0x0010D4D4
	// (set) Token: 0x06003258 RID: 12888 RVA: 0x0010F308 File Offset: 0x0010D508
	public unsafe Object1PublicObCJInNAOMObUnique field_Private_Object1PublicObCJInNAOMObUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Object1PublicObCJInNAOMObUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicObCJInNAOMObUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Object1PublicObCJInNAOMObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170009F2 RID: 2546
	// (get) Token: 0x06003259 RID: 12889 RVA: 0x0010F330 File Offset: 0x0010D530
	// (set) Token: 0x0600325A RID: 12890 RVA: 0x0010F358 File Offset: 0x0010D558
	public unsafe bool field_Private_Boolean_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_9)) = value;
		}
	}

	// Token: 0x170009F3 RID: 2547
	// (get) Token: 0x0600325B RID: 12891 RVA: 0x0010F37C File Offset: 0x0010D57C
	// (set) Token: 0x0600325C RID: 12892 RVA: 0x0010F3A4 File Offset: 0x0010D5A4
	public unsafe double field_Private_Double_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_12)) = value;
		}
	}

	// Token: 0x170009F4 RID: 2548
	// (get) Token: 0x0600325D RID: 12893 RVA: 0x0010F3C8 File Offset: 0x0010D5C8
	// (set) Token: 0x0600325E RID: 12894 RVA: 0x0010F3F0 File Offset: 0x0010D5F0
	public unsafe double field_Private_Double_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_13)) = value;
		}
	}

	// Token: 0x170009F5 RID: 2549
	// (get) Token: 0x0600325F RID: 12895 RVA: 0x0010F414 File Offset: 0x0010D614
	// (set) Token: 0x06003260 RID: 12896 RVA: 0x0010F43C File Offset: 0x0010D63C
	public unsafe double field_Private_Double_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_14)) = value;
		}
	}

	// Token: 0x170009F6 RID: 2550
	// (get) Token: 0x06003261 RID: 12897 RVA: 0x0010F460 File Offset: 0x0010D660
	// (set) Token: 0x06003262 RID: 12898 RVA: 0x0010F488 File Offset: 0x0010D688
	public unsafe bool field_Private_Boolean_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_10)) = value;
		}
	}

	// Token: 0x170009F7 RID: 2551
	// (get) Token: 0x06003263 RID: 12899 RVA: 0x0010F4AC File Offset: 0x0010D6AC
	// (set) Token: 0x06003264 RID: 12900 RVA: 0x0010F4D4 File Offset: 0x0010D6D4
	public unsafe bool field_Private_Boolean_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_11)) = value;
		}
	}

	// Token: 0x170009F8 RID: 2552
	// (get) Token: 0x06003265 RID: 12901 RVA: 0x0010F4F8 File Offset: 0x0010D6F8
	// (set) Token: 0x06003266 RID: 12902 RVA: 0x0010F520 File Offset: 0x0010D720
	public unsafe bool field_Private_Boolean_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Boolean_12)) = value;
		}
	}

	// Token: 0x170009F9 RID: 2553
	// (get) Token: 0x06003267 RID: 12903 RVA: 0x0010F544 File Offset: 0x0010D744
	// (set) Token: 0x06003268 RID: 12904 RVA: 0x0010F56C File Offset: 0x0010D76C
	public unsafe int field_Private_Int32_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_15)) = value;
		}
	}

	// Token: 0x170009FA RID: 2554
	// (get) Token: 0x06003269 RID: 12905 RVA: 0x0010F590 File Offset: 0x0010D790
	// (set) Token: 0x0600326A RID: 12906 RVA: 0x0010F5B8 File Offset: 0x0010D7B8
	public unsafe float field_Private_Single_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Single_5)) = value;
		}
	}

	// Token: 0x170009FB RID: 2555
	// (get) Token: 0x0600326B RID: 12907 RVA: 0x0010F5DC File Offset: 0x0010D7DC
	// (set) Token: 0x0600326C RID: 12908 RVA: 0x0010F604 File Offset: 0x0010D804
	public unsafe int field_Private_Int32_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_16);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_16)) = value;
		}
	}

	// Token: 0x170009FC RID: 2556
	// (get) Token: 0x0600326D RID: 12909 RVA: 0x0010F628 File Offset: 0x0010D828
	// (set) Token: 0x0600326E RID: 12910 RVA: 0x0010F650 File Offset: 0x0010D850
	public unsafe bool renderingVideo
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderingVideo);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderingVideo)) = value;
		}
	}

	// Token: 0x170009FD RID: 2557
	// (get) Token: 0x0600326F RID: 12911 RVA: 0x0010F674 File Offset: 0x0010D874
	// (set) Token: 0x06003270 RID: 12912 RVA: 0x0010F69C File Offset: 0x0010D89C
	public unsafe double renderTimestep
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderTimestep);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderTimestep)) = value;
		}
	}

	// Token: 0x170009FE RID: 2558
	// (get) Token: 0x06003271 RID: 12913 RVA: 0x0010F6C0 File Offset: 0x0010D8C0
	// (set) Token: 0x06003272 RID: 12914 RVA: 0x0010F6E8 File Offset: 0x0010D8E8
	public unsafe double timePlayStarted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_timePlayStarted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_timePlayStarted)) = value;
		}
	}

	// Token: 0x170009FF RID: 2559
	// (get) Token: 0x06003273 RID: 12915 RVA: 0x0010F70C File Offset: 0x0010D90C
	// (set) Token: 0x06003274 RID: 12916 RVA: 0x0010F734 File Offset: 0x0010D934
	public unsafe double sequencerTimePlayStarted
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_sequencerTimePlayStarted);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_sequencerTimePlayStarted)) = value;
		}
	}

	// Token: 0x17000A00 RID: 2560
	// (get) Token: 0x06003275 RID: 12917 RVA: 0x0010F758 File Offset: 0x0010D958
	// (set) Token: 0x06003276 RID: 12918 RVA: 0x0010F780 File Offset: 0x0010D980
	public unsafe double field_Private_Double_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Double_15)) = value;
		}
	}

	// Token: 0x17000A01 RID: 2561
	// (get) Token: 0x06003277 RID: 12919 RVA: 0x0010F7A4 File Offset: 0x0010D9A4
	// (set) Token: 0x06003278 RID: 12920 RVA: 0x0010F7CC File Offset: 0x0010D9CC
	public unsafe int frameNumber
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_frameNumber);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_frameNumber)) = value;
		}
	}

	// Token: 0x17000A02 RID: 2562
	// (get) Token: 0x06003279 RID: 12921 RVA: 0x0010F7F0 File Offset: 0x0010D9F0
	// (set) Token: 0x0600327A RID: 12922 RVA: 0x0010F818 File Offset: 0x0010DA18
	public unsafe double renderFramerate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderFramerate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_renderFramerate)) = value;
		}
	}

	// Token: 0x17000A03 RID: 2563
	// (get) Token: 0x0600327B RID: 12923 RVA: 0x0010F83C File Offset: 0x0010DA3C
	// (set) Token: 0x0600327C RID: 12924 RVA: 0x0010F870 File Offset: 0x0010DA70
	public unsafe List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique> bars
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_bars);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_bars), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A04 RID: 2564
	// (get) Token: 0x0600327D RID: 12925 RVA: 0x0010F898 File Offset: 0x0010DA98
	// (set) Token: 0x0600327E RID: 12926 RVA: 0x0010F8C0 File Offset: 0x0010DAC0
	public unsafe double originalLength
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_originalLength);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_originalLength)) = value;
		}
	}

	// Token: 0x17000A05 RID: 2565
	// (get) Token: 0x0600327F RID: 12927 RVA: 0x0010F8E4 File Offset: 0x0010DAE4
	// (set) Token: 0x06003280 RID: 12928 RVA: 0x0010F90C File Offset: 0x0010DB0C
	public unsafe int tempoTrackToUse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tempoTrackToUse);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tempoTrackToUse)) = value;
		}
	}

	// Token: 0x17000A06 RID: 2566
	// (get) Token: 0x06003281 RID: 12929 RVA: 0x0010F930 File Offset: 0x0010DB30
	// (set) Token: 0x06003282 RID: 12930 RVA: 0x0010F958 File Offset: 0x0010DB58
	public unsafe int trackTempoEventsMax
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_trackTempoEventsMax);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_trackTempoEventsMax)) = value;
		}
	}

	// Token: 0x17000A07 RID: 2567
	// (get) Token: 0x06003283 RID: 12931 RVA: 0x0010F97C File Offset: 0x0010DB7C
	// (set) Token: 0x06003284 RID: 12932 RVA: 0x0010F9A4 File Offset: 0x0010DBA4
	public unsafe bool tracksAreTimeStacked
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tracksAreTimeStacked);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_tracksAreTimeStacked)) = value;
		}
	}

	// Token: 0x17000A08 RID: 2568
	// (get) Token: 0x06003285 RID: 12933 RVA: 0x0010F9C8 File Offset: 0x0010DBC8
	// (set) Token: 0x06003286 RID: 12934 RVA: 0x0010F9FC File Offset: 0x0010DBFC
	public unsafe List<int> channels
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_channels);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_channels), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A09 RID: 2569
	// (get) Token: 0x06003287 RID: 12935 RVA: 0x0010FA24 File Offset: 0x0010DC24
	// (set) Token: 0x06003288 RID: 12936 RVA: 0x0010FA58 File Offset: 0x0010DC58
	public unsafe IRandom field_Private_IRandom_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_IRandom_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_IRandom_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A0A RID: 2570
	// (get) Token: 0x06003289 RID: 12937 RVA: 0x0010FA80 File Offset: 0x0010DC80
	// (set) Token: 0x0600328A RID: 12938 RVA: 0x0010FAA8 File Offset: 0x0010DCA8
	public unsafe bool PianoRollMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PianoRollMode);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PianoRollMode)) = value;
		}
	}

	// Token: 0x17000A0B RID: 2571
	// (get) Token: 0x0600328B RID: 12939 RVA: 0x0010FACC File Offset: 0x0010DCCC
	// (set) Token: 0x0600328C RID: 12940 RVA: 0x0010FAF4 File Offset: 0x0010DCF4
	public unsafe double PianoRollSeekConstant
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PianoRollSeekConstant);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_PianoRollSeekConstant)) = value;
		}
	}

	// Token: 0x17000A0C RID: 2572
	// (get) Token: 0x0600328D RID: 12941 RVA: 0x0010FB18 File Offset: 0x0010DD18
	// (set) Token: 0x0600328E RID: 12942 RVA: 0x0010FB40 File Offset: 0x0010DD40
	public unsafe int field_Private_Int32_17
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_17);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_17)) = value;
		}
	}

	// Token: 0x17000A0D RID: 2573
	// (get) Token: 0x0600328F RID: 12943 RVA: 0x0010FB64 File Offset: 0x0010DD64
	// (set) Token: 0x06003290 RID: 12944 RVA: 0x0010FB8C File Offset: 0x0010DD8C
	public unsafe int field_Private_Int32_18
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_18);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_18)) = value;
		}
	}

	// Token: 0x17000A0E RID: 2574
	// (get) Token: 0x06003291 RID: 12945 RVA: 0x0010FBB0 File Offset: 0x0010DDB0
	// (set) Token: 0x06003292 RID: 12946 RVA: 0x0010FBD8 File Offset: 0x0010DDD8
	public unsafe int field_Private_Int32_19
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_19);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_19)) = value;
		}
	}

	// Token: 0x17000A0F RID: 2575
	// (get) Token: 0x06003293 RID: 12947 RVA: 0x0010FBFC File Offset: 0x0010DDFC
	// (set) Token: 0x06003294 RID: 12948 RVA: 0x0010FC30 File Offset: 0x0010DE30
	public unsafe Action field_Private_Action_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A10 RID: 2576
	// (get) Token: 0x06003295 RID: 12949 RVA: 0x0010FC58 File Offset: 0x0010DE58
	// (set) Token: 0x06003296 RID: 12950 RVA: 0x0010FC8C File Offset: 0x0010DE8C
	public unsafe Action field_Private_Action_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A11 RID: 2577
	// (get) Token: 0x06003297 RID: 12951 RVA: 0x0010FCB4 File Offset: 0x0010DEB4
	// (set) Token: 0x06003298 RID: 12952 RVA: 0x0010FCE8 File Offset: 0x0010DEE8
	public unsafe Action field_Private_Action_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A12 RID: 2578
	// (get) Token: 0x06003299 RID: 12953 RVA: 0x0010FD10 File Offset: 0x0010DF10
	// (set) Token: 0x0600329A RID: 12954 RVA: 0x0010FD44 File Offset: 0x0010DF44
	public unsafe Action field_Private_Action_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_3);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_3), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A13 RID: 2579
	// (get) Token: 0x0600329B RID: 12955 RVA: 0x0010FD6C File Offset: 0x0010DF6C
	// (set) Token: 0x0600329C RID: 12956 RVA: 0x0010FDA0 File Offset: 0x0010DFA0
	public unsafe Action field_Private_Action_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_4);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_4), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A14 RID: 2580
	// (get) Token: 0x0600329D RID: 12957 RVA: 0x0010FDC8 File Offset: 0x0010DFC8
	// (set) Token: 0x0600329E RID: 12958 RVA: 0x0010FDFC File Offset: 0x0010DFFC
	public unsafe Action field_Private_Action_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_5);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_5), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A15 RID: 2581
	// (get) Token: 0x0600329F RID: 12959 RVA: 0x0010FE24 File Offset: 0x0010E024
	// (set) Token: 0x060032A0 RID: 12960 RVA: 0x0010FE58 File Offset: 0x0010E058
	public unsafe Action<int> field_Private_Action_1_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A16 RID: 2582
	// (get) Token: 0x060032A1 RID: 12961 RVA: 0x0010FE80 File Offset: 0x0010E080
	// (set) Token: 0x060032A2 RID: 12962 RVA: 0x0010FEB4 File Offset: 0x0010E0B4
	public unsafe Action<int> field_Private_Action_1_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A17 RID: 2583
	// (get) Token: 0x060032A3 RID: 12963 RVA: 0x0010FEDC File Offset: 0x0010E0DC
	// (set) Token: 0x060032A4 RID: 12964 RVA: 0x0010FF10 File Offset: 0x0010E110
	public unsafe Action<int> field_Private_Action_1_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_2);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Int32_2), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A18 RID: 2584
	// (get) Token: 0x060032A5 RID: 12965 RVA: 0x0010FF38 File Offset: 0x0010E138
	// (set) Token: 0x060032A6 RID: 12966 RVA: 0x0010FF6C File Offset: 0x0010E16C
	public unsafe Action field_Private_Action_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_6);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_6), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A19 RID: 2585
	// (get) Token: 0x060032A7 RID: 12967 RVA: 0x0010FF94 File Offset: 0x0010E194
	// (set) Token: 0x060032A8 RID: 12968 RVA: 0x0010FFC8 File Offset: 0x0010E1C8
	public unsafe Action field_Private_Action_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_7);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_7), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A1A RID: 2586
	// (get) Token: 0x060032A9 RID: 12969 RVA: 0x0010FFF0 File Offset: 0x0010E1F0
	// (set) Token: 0x060032AA RID: 12970 RVA: 0x00110024 File Offset: 0x0010E224
	public unsafe Action<float> field_Private_Action_1_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Single_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Action_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A1B RID: 2587
	// (get) Token: 0x060032AB RID: 12971 RVA: 0x0011004C File Offset: 0x0010E24C
	// (set) Token: 0x060032AC RID: 12972 RVA: 0x00110074 File Offset: 0x0010E274
	public unsafe int field_Private_Int32_20
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_20);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_Int32_20)) = value;
		}
	}

	// Token: 0x17000A1C RID: 2588
	// (get) Token: 0x060032AD RID: 12973 RVA: 0x00110098 File Offset: 0x0010E298
	// (set) Token: 0x060032AE RID: 12974 RVA: 0x001100C0 File Offset: 0x0010E2C0
	public unsafe bool fireEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_fireEvents);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_fireEvents)) = value;
		}
	}

	// Token: 0x17000A1D RID: 2589
	// (get) Token: 0x060032AF RID: 12975 RVA: 0x001100E4 File Offset: 0x0010E2E4
	// (set) Token: 0x060032B0 RID: 12976 RVA: 0x0011010C File Offset: 0x0010E30C
	public unsafe bool useChannelForTrackColors
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_useChannelForTrackColors);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_useChannelForTrackColors)) = value;
		}
	}

	// Token: 0x17000A1E RID: 2590
	// (get) Token: 0x060032B1 RID: 12977 RVA: 0x00110130 File Offset: 0x0010E330
	// (set) Token: 0x060032B2 RID: 12978 RVA: 0x00110164 File Offset: 0x0010E364
	public unsafe MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique MusicInterface
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_MusicInterface);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_MusicInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A1F RID: 2591
	// (get) Token: 0x060032B3 RID: 12979 RVA: 0x0011018C File Offset: 0x0010E38C
	// (set) Token: 0x060032B4 RID: 12980 RVA: 0x001101C0 File Offset: 0x0010E3C0
	public unsafe ShortMessageEventHandler field_Private_ShortMessageEventHandler_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ShortMessageEventHandler_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_ShortMessageEventHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A20 RID: 2592
	// (get) Token: 0x060032B5 RID: 12981 RVA: 0x001101E8 File Offset: 0x0010E3E8
	// (set) Token: 0x060032B6 RID: 12982 RVA: 0x0011021C File Offset: 0x0010E41C
	public unsafe ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVoObStInBoInUnique field_Private_MulticastDelegateNPublicSealedVoObStInBoInUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoObStInBoInUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVoObStInBoInUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoObStInBoInUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A21 RID: 2593
	// (get) Token: 0x060032B7 RID: 12983 RVA: 0x00110244 File Offset: 0x0010E444
	// (set) Token: 0x060032B8 RID: 12984 RVA: 0x00110278 File Offset: 0x0010E478
	public unsafe ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique field_Private_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A22 RID: 2594
	// (get) Token: 0x060032B9 RID: 12985 RVA: 0x001102A0 File Offset: 0x0010E4A0
	// (set) Token: 0x060032BA RID: 12986 RVA: 0x001102D4 File Offset: 0x0010E4D4
	public unsafe ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique field_Private_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicStDJInCJBoKAAc1PHStUnique.MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A23 RID: 2595
	// (get) Token: 0x060032BB RID: 12987 RVA: 0x001102FC File Offset: 0x0010E4FC
	// (set) Token: 0x060032BC RID: 12988 RVA: 0x0011031A File Offset: 0x0010E51A
	public unsafe static int MicrosecondsPerMinute
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&value));
		}
	}

	// Token: 0x17000A24 RID: 2596
	// (get) Token: 0x060032BD RID: 12989 RVA: 0x0011032C File Offset: 0x0010E52C
	// (set) Token: 0x060032BE RID: 12990 RVA: 0x0011034A File Offset: 0x0010E54A
	public unsafe static int MicrosecondsPerSecond
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&value));
		}
	}

	// Token: 0x17000A25 RID: 2597
	// (get) Token: 0x060032BF RID: 12991 RVA: 0x0011035C File Offset: 0x0010E55C
	// (set) Token: 0x060032C0 RID: 12992 RVA: 0x0011037A File Offset: 0x0010E57A
	public unsafe static int MicrosecondsPerMillisecond
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSequencer.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&value));
		}
	}

	// Token: 0x040027B3 RID: 10163
	private static readonly IntPtr NativeFieldInfoPtr_tempoEvents;

	// Token: 0x040027B4 RID: 10164
	private static readonly IntPtr NativeFieldInfoPtr_sustainEvents;

	// Token: 0x040027B5 RID: 10165
	private static readonly IntPtr NativeFieldInfoPtr_timeSignatureEvents;

	// Token: 0x040027B6 RID: 10166
	private static readonly IntPtr NativeFieldInfoPtr_keySignatureEvents;

	// Token: 0x040027B7 RID: 10167
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x040027B8 RID: 10168
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x040027B9 RID: 10169
	private static readonly IntPtr NativeFieldInfoPtr_debug;

	// Token: 0x040027BA RID: 10170
	private static readonly IntPtr NativeFieldInfoPtr_synchronizationContext;

	// Token: 0x040027BB RID: 10171
	private static readonly IntPtr NativeFieldInfoPtr_playingDelay;

	// Token: 0x040027BC RID: 10172
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x040027BD RID: 10173
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MidiSeqStates_0;

	// Token: 0x040027BE RID: 10174
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040027BF RID: 10175
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x040027C0 RID: 10176
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioClip_0;

	// Token: 0x040027C1 RID: 10177
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

	// Token: 0x040027C2 RID: 10178
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x040027C3 RID: 10179
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x040027C4 RID: 10180
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x040027C5 RID: 10181
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

	// Token: 0x040027C6 RID: 10182
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_1;

	// Token: 0x040027C7 RID: 10183
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_2;

	// Token: 0x040027C8 RID: 10184
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_3;

	// Token: 0x040027C9 RID: 10185
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_4;

	// Token: 0x040027CA RID: 10186
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x040027CB RID: 10187
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x040027CC RID: 10188
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x040027CD RID: 10189
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x040027CE RID: 10190
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

	// Token: 0x040027CF RID: 10191
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

	// Token: 0x040027D0 RID: 10192
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

	// Token: 0x040027D1 RID: 10193
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

	// Token: 0x040027D2 RID: 10194
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

	// Token: 0x040027D3 RID: 10195
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

	// Token: 0x040027D4 RID: 10196
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_7;

	// Token: 0x040027D5 RID: 10197
	private static readonly IntPtr NativeFieldInfoPtr_PPQNMinValue;

	// Token: 0x040027D6 RID: 10198
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x040027D7 RID: 10199
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_8;

	// Token: 0x040027D8 RID: 10200
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_9;

	// Token: 0x040027D9 RID: 10201
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

	// Token: 0x040027DA RID: 10202
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

	// Token: 0x040027DB RID: 10203
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0;

	// Token: 0x040027DC RID: 10204
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1;

	// Token: 0x040027DD RID: 10205
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

	// Token: 0x040027DE RID: 10206
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_10;

	// Token: 0x040027DF RID: 10207
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_11;

	// Token: 0x040027E0 RID: 10208
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

	// Token: 0x040027E1 RID: 10209
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0;

	// Token: 0x040027E2 RID: 10210
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0;

	// Token: 0x040027E3 RID: 10211
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_12;

	// Token: 0x040027E4 RID: 10212
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_13;

	// Token: 0x040027E5 RID: 10213
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x040027E6 RID: 10214
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_5;

	// Token: 0x040027E7 RID: 10215
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_6;

	// Token: 0x040027E8 RID: 10216
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_14;

	// Token: 0x040027E9 RID: 10217
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

	// Token: 0x040027EA RID: 10218
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_7;

	// Token: 0x040027EB RID: 10219
	private static readonly IntPtr NativeFieldInfoPtr_lastTime;

	// Token: 0x040027EC RID: 10220
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_8;

	// Token: 0x040027ED RID: 10221
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_9;

	// Token: 0x040027EE RID: 10222
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_10;

	// Token: 0x040027EF RID: 10223
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_11;

	// Token: 0x040027F0 RID: 10224
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_EnumPublicSealedvaNoKeNoCoPaChPiSyEoUnique_0;

	// Token: 0x040027F1 RID: 10225
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

	// Token: 0x040027F2 RID: 10226
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object1PublicObCJInNAOMObUnique_0;

	// Token: 0x040027F3 RID: 10227
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_9;

	// Token: 0x040027F4 RID: 10228
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_12;

	// Token: 0x040027F5 RID: 10229
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_13;

	// Token: 0x040027F6 RID: 10230
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_14;

	// Token: 0x040027F7 RID: 10231
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_10;

	// Token: 0x040027F8 RID: 10232
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_11;

	// Token: 0x040027F9 RID: 10233
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_12;

	// Token: 0x040027FA RID: 10234
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_15;

	// Token: 0x040027FB RID: 10235
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

	// Token: 0x040027FC RID: 10236
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_16;

	// Token: 0x040027FD RID: 10237
	private static readonly IntPtr NativeFieldInfoPtr_renderingVideo;

	// Token: 0x040027FE RID: 10238
	private static readonly IntPtr NativeFieldInfoPtr_renderTimestep;

	// Token: 0x040027FF RID: 10239
	private static readonly IntPtr NativeFieldInfoPtr_timePlayStarted;

	// Token: 0x04002800 RID: 10240
	private static readonly IntPtr NativeFieldInfoPtr_sequencerTimePlayStarted;

	// Token: 0x04002801 RID: 10241
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_15;

	// Token: 0x04002802 RID: 10242
	private static readonly IntPtr NativeFieldInfoPtr_frameNumber;

	// Token: 0x04002803 RID: 10243
	private static readonly IntPtr NativeFieldInfoPtr_renderFramerate;

	// Token: 0x04002804 RID: 10244
	private static readonly IntPtr NativeFieldInfoPtr_bars;

	// Token: 0x04002805 RID: 10245
	private static readonly IntPtr NativeFieldInfoPtr_originalLength;

	// Token: 0x04002806 RID: 10246
	private static readonly IntPtr NativeFieldInfoPtr_tempoTrackToUse;

	// Token: 0x04002807 RID: 10247
	private static readonly IntPtr NativeFieldInfoPtr_trackTempoEventsMax;

	// Token: 0x04002808 RID: 10248
	private static readonly IntPtr NativeFieldInfoPtr_tracksAreTimeStacked;

	// Token: 0x04002809 RID: 10249
	private static readonly IntPtr NativeFieldInfoPtr_channels;

	// Token: 0x0400280A RID: 10250
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_IRandom_0;

	// Token: 0x0400280B RID: 10251
	private static readonly IntPtr NativeFieldInfoPtr_PianoRollMode;

	// Token: 0x0400280C RID: 10252
	private static readonly IntPtr NativeFieldInfoPtr_PianoRollSeekConstant;

	// Token: 0x0400280D RID: 10253
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_17;

	// Token: 0x0400280E RID: 10254
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_18;

	// Token: 0x0400280F RID: 10255
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_19;

	// Token: 0x04002810 RID: 10256
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_0;

	// Token: 0x04002811 RID: 10257
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1;

	// Token: 0x04002812 RID: 10258
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2;

	// Token: 0x04002813 RID: 10259
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_3;

	// Token: 0x04002814 RID: 10260
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_4;

	// Token: 0x04002815 RID: 10261
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_5;

	// Token: 0x04002816 RID: 10262
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_Int32_0;

	// Token: 0x04002817 RID: 10263
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_Int32_1;

	// Token: 0x04002818 RID: 10264
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_Int32_2;

	// Token: 0x04002819 RID: 10265
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_6;

	// Token: 0x0400281A RID: 10266
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_7;

	// Token: 0x0400281B RID: 10267
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_1_Single_0;

	// Token: 0x0400281C RID: 10268
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_20;

	// Token: 0x0400281D RID: 10269
	private static readonly IntPtr NativeFieldInfoPtr_fireEvents;

	// Token: 0x0400281E RID: 10270
	private static readonly IntPtr NativeFieldInfoPtr_useChannelForTrackColors;

	// Token: 0x0400281F RID: 10271
	private static readonly IntPtr NativeFieldInfoPtr_MusicInterface;

	// Token: 0x04002820 RID: 10272
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_ShortMessageEventHandler_0;

	// Token: 0x04002821 RID: 10273
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVoObStInBoInUnique_0;

	// Token: 0x04002822 RID: 10274
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0;

	// Token: 0x04002823 RID: 10275
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0;

	// Token: 0x04002824 RID: 10276
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMinute;

	// Token: 0x04002825 RID: 10277
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerSecond;

	// Token: 0x04002826 RID: 10278
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMillisecond;

	// Token: 0x04002827 RID: 10279
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_rem_Void_Action_0;

	// Token: 0x04002828 RID: 10280
	private static readonly IntPtr NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0;

	// Token: 0x04002829 RID: 10281
	private static readonly IntPtr NativeMethodInfoPtr_set_ticks_Public_set_Void_Double_0;

	// Token: 0x0400282A RID: 10282
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

	// Token: 0x0400282B RID: 10283
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_add_Void_Action_0;

	// Token: 0x0400282C RID: 10284
	private static readonly IntPtr NativeMethodInfoPtr_get_beat_Public_get_Int32_0;

	// Token: 0x0400282D RID: 10285
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0;

	// Token: 0x0400282E RID: 10286
	private static readonly IntPtr NativeMethodInfoPtr_get_bar_Public_get_Int32_0;

	// Token: 0x0400282F RID: 10287
	private static readonly IntPtr NativeMethodInfoPtr_get_durationString_Public_get_String_0;

	// Token: 0x04002830 RID: 10288
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04002831 RID: 10289
	private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0;

	// Token: 0x04002832 RID: 10290
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Double_0;

	// Token: 0x04002833 RID: 10291
	private static readonly IntPtr NativeMethodInfoPtr_ConvertTicksToTimeForTempoInit_Public_Single_Int32_Int32_0;

	// Token: 0x04002834 RID: 10292
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_0;

	// Token: 0x04002835 RID: 10293
	private static readonly IntPtr NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

	// Token: 0x04002836 RID: 10294
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_add_Void_Action_0;

	// Token: 0x04002837 RID: 10295
	private static readonly IntPtr NativeMethodInfoPtr_ConvertTicksToTime_Public_Single_Double_Boolean_Int32_Boolean_0;

	// Token: 0x04002838 RID: 10296
	private static readonly IntPtr NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0;

	// Token: 0x04002839 RID: 10297
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_0;

	// Token: 0x0400283A RID: 10298
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_0;

	// Token: 0x0400283B RID: 10299
	private static readonly IntPtr NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0;

	// Token: 0x0400283C RID: 10300
	private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

	// Token: 0x0400283D RID: 10301
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_0;

	// Token: 0x0400283E RID: 10302
	private static readonly IntPtr NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0;

	// Token: 0x0400283F RID: 10303
	private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0;

	// Token: 0x04002840 RID: 10304
	private static readonly IntPtr NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0;

	// Token: 0x04002841 RID: 10305
	private static readonly IntPtr NativeMethodInfoPtr_ResetSequencer_Public_Void_0;

	// Token: 0x04002842 RID: 10306
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_Int32_Int32_PDM_0;

	// Token: 0x04002843 RID: 10307
	private static readonly IntPtr NativeMethodInfoPtr_get_ticks_Public_get_Double_0;

	// Token: 0x04002844 RID: 10308
	private static readonly IntPtr NativeMethodInfoPtr_SortEvents_Public_Void_0;

	// Token: 0x04002845 RID: 10309
	private static readonly IntPtr NativeMethodInfoPtr_remove_PitchWheelCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0;

	// Token: 0x04002846 RID: 10310
	private static readonly IntPtr NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0;

	// Token: 0x04002847 RID: 10311
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_PDM_0;

	// Token: 0x04002848 RID: 10312
	private static readonly IntPtr NativeMethodInfoPtr_FillWithExistingData_Public_Void_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0;

	// Token: 0x04002849 RID: 10313
	private static readonly IntPtr NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0;

	// Token: 0x0400284A RID: 10314
	private static readonly IntPtr NativeMethodInfoPtr_ConvertTicksToTimeSlow_Public_Single_Double_Int32_0;

	// Token: 0x0400284B RID: 10315
	private static readonly IntPtr NativeMethodInfoPtr_MPTKToUnifiedEvent_Public_MidiEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

	// Token: 0x0400284C RID: 10316
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_add_Void_Action_1_Int32_0;

	// Token: 0x0400284D RID: 10317
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_MidiSeqStates_0;

	// Token: 0x0400284E RID: 10318
	private static readonly IntPtr NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0;

	// Token: 0x0400284F RID: 10319
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_1;

	// Token: 0x04002850 RID: 10320
	private static readonly IntPtr NativeMethodInfoPtr_get_MidiBytes_Public_get_Il2CppStructArray_1_Byte_0;

	// Token: 0x04002851 RID: 10321
	private static readonly IntPtr NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0;

	// Token: 0x04002852 RID: 10322
	private static readonly IntPtr NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0;

	// Token: 0x04002853 RID: 10323
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_0;

	// Token: 0x04002854 RID: 10324
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_3;

	// Token: 0x04002855 RID: 10325
	private static readonly IntPtr NativeMethodInfoPtr_add_PitchWheelCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo83StInBoFIVoObCBDLUnique_0;

	// Token: 0x04002856 RID: 10326
	private static readonly IntPtr NativeMethodInfoPtr_add_ControlChangeCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0;

	// Token: 0x04002857 RID: 10327
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Int32_Double_PDM_0;

	// Token: 0x04002858 RID: 10328
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0;

	// Token: 0x04002859 RID: 10329
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_0;

	// Token: 0x0400285A RID: 10330
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_1;

	// Token: 0x0400285B RID: 10331
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_0;

	// Token: 0x0400285C RID: 10332
	private static readonly IntPtr NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0;

	// Token: 0x0400285D RID: 10333
	private static readonly IntPtr NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0;

	// Token: 0x0400285E RID: 10334
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_rem_Void_Action_0;

	// Token: 0x0400285F RID: 10335
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_1;

	// Token: 0x04002860 RID: 10336
	private static readonly IntPtr NativeMethodInfoPtr_MPTKCollectionToUnified_Public_MidiEventCollection_ObjectPublicIEnumerable1IList1ObfIEnumerableInLILi1ILOb1GKNBInUnique_0;

	// Token: 0x04002861 RID: 10337
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

	// Token: 0x04002862 RID: 10338
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

	// Token: 0x04002863 RID: 10339
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x04002864 RID: 10340
	private static readonly IntPtr NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0;

	// Token: 0x04002865 RID: 10341
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_0;

	// Token: 0x04002866 RID: 10342
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_1;

	// Token: 0x04002867 RID: 10343
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_add_Void_Action_0;

	// Token: 0x04002868 RID: 10344
	private static readonly IntPtr NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0;

	// Token: 0x04002869 RID: 10345
	private static readonly IntPtr NativeMethodInfoPtr_remove_NoteOnCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0;

	// Token: 0x0400286A RID: 10346
	private static readonly IntPtr NativeMethodInfoPtr_get_tempo_Public_get_Single_0;

	// Token: 0x0400286B RID: 10347
	private static readonly IntPtr NativeMethodInfoPtr_get_musicClipId_Public_get_String_0;

	// Token: 0x0400286C RID: 10348
	private static readonly IntPtr NativeMethodInfoPtr_get_MidiFile_Public_get_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0;

	// Token: 0x0400286D RID: 10349
	private static readonly IntPtr NativeMethodInfoPtr_IsNoteActive_Public_Boolean_Object2PublicObBKEKObInKGEDInCGInUnique_0;

	// Token: 0x0400286E RID: 10350
	private static readonly IntPtr NativeMethodInfoPtr_get_timeString_Public_get_String_0;

	// Token: 0x0400286F RID: 10351
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_AudioClip_AudioClip_Boolean_Single_0;

	// Token: 0x04002870 RID: 10352
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

	// Token: 0x04002871 RID: 10353
	private static readonly IntPtr NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0;

	// Token: 0x04002872 RID: 10354
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

	// Token: 0x04002873 RID: 10355
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x04002874 RID: 10356
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_2;

	// Token: 0x04002875 RID: 10357
	private static readonly IntPtr NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0;

	// Token: 0x04002876 RID: 10358
	private static readonly IntPtr NativeMethodInfoPtr_CallStartingNotes_Public_Void_0;

	// Token: 0x04002877 RID: 10359
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04002878 RID: 10360
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_1;

	// Token: 0x04002879 RID: 10361
	private static readonly IntPtr NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0;

	// Token: 0x0400287A RID: 10362
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x0400287B RID: 10363
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

	// Token: 0x0400287C RID: 10364
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_PDM_1;

	// Token: 0x0400287D RID: 10365
	private static readonly IntPtr NativeMethodInfoPtr_set_musicClip_Public_set_Void_AudioClip_0;

	// Token: 0x0400287E RID: 10366
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Int32_PDM_0;

	// Token: 0x0400287F RID: 10367
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_1;

	// Token: 0x04002880 RID: 10368
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_0;

	// Token: 0x04002881 RID: 10369
	private static readonly IntPtr NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0;

	// Token: 0x04002882 RID: 10370
	private static readonly IntPtr NativeMethodInfoPtr_UpdateSequencerTempo_Public_Void_0;

	// Token: 0x04002883 RID: 10371
	private static readonly IntPtr NativeMethodInfoPtr_SetEventPosForSeek_Public_Void_0;

	// Token: 0x04002884 RID: 10372
	private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Double_0;

	// Token: 0x04002885 RID: 10373
	private static readonly IntPtr NativeMethodInfoPtr_remove_ControlChangeCustomEventEvent_Public_Virtual_Final_New_rem_Void_MulticastDelegateNPublicSealedVo39StInBoFIVoObCBLGUnique_0;

	// Token: 0x04002886 RID: 10374
	private static readonly IntPtr NativeMethodInfoPtr_UpdateBars_Public_Void_0;

	// Token: 0x04002887 RID: 10375
	private static readonly IntPtr NativeMethodInfoPtr_InvokeNoteOnEvent_Public_Void_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_Boolean_Int32_0;

	// Token: 0x04002888 RID: 10376
	private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_add_Void_Action_0;

	// Token: 0x04002889 RID: 10377
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_1;

	// Token: 0x0400288A RID: 10378
	private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_add_Void_Action_0;

	// Token: 0x0400288B RID: 10379
	private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_add_Void_Action_0;

	// Token: 0x0400288C RID: 10380
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_rem_Void_Action_0;

	// Token: 0x0400288D RID: 10381
	private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_set_Void_Double_0;

	// Token: 0x0400288E RID: 10382
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_2;

	// Token: 0x0400288F RID: 10383
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_2;

	// Token: 0x04002890 RID: 10384
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Double_0;

	// Token: 0x04002891 RID: 10385
	private static readonly IntPtr NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0;

	// Token: 0x04002892 RID: 10386
	private static readonly IntPtr NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0;

	// Token: 0x04002893 RID: 10387
	private static readonly IntPtr NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0;

	// Token: 0x04002894 RID: 10388
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04002895 RID: 10389
	private static readonly IntPtr NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04002896 RID: 10390
	private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_get_Double_0;

	// Token: 0x04002897 RID: 10391
	private static readonly IntPtr NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0;

	// Token: 0x04002898 RID: 10392
	private static readonly IntPtr NativeMethodInfoPtr_get_music_Public_get_Boolean_0;

	// Token: 0x04002899 RID: 10393
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_add_Void_Action_0;

	// Token: 0x0400289A RID: 10394
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_2;

	// Token: 0x0400289B RID: 10395
	private static readonly IntPtr NativeMethodInfoPtr_get_startBar_Public_get_Int32_0;

	// Token: 0x0400289C RID: 10396
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_0;

	// Token: 0x0400289D RID: 10397
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_rem_Void_Action_0;

	// Token: 0x0400289E RID: 10398
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_3;

	// Token: 0x0400289F RID: 10399
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

	// Token: 0x040028A0 RID: 10400
	private static readonly IntPtr NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0;

	// Token: 0x040028A1 RID: 10401
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_get_MidiSeqStates_0;

	// Token: 0x040028A2 RID: 10402
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_2;

	// Token: 0x040028A3 RID: 10403
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Single_0;

	// Token: 0x040028A4 RID: 10404
	private static readonly IntPtr NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0;

	// Token: 0x040028A5 RID: 10405
	private static readonly IntPtr NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0;

	// Token: 0x040028A6 RID: 10406
	private static readonly IntPtr NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0;

	// Token: 0x040028A7 RID: 10407
	private static readonly IntPtr NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0;

	// Token: 0x040028A8 RID: 10408
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_MidiSeqStates_PDM_0;

	// Token: 0x040028A9 RID: 10409
	private static readonly IntPtr NativeMethodInfoPtr_ConvertTimeToTicks_Public_Double_Double_0;

	// Token: 0x040028AA RID: 10410
	private static readonly IntPtr NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0;

	// Token: 0x040028AB RID: 10411
	private static readonly IntPtr NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0;

	// Token: 0x040028AC RID: 10412
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_3;

	// Token: 0x040028AD RID: 10413
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040028AE RID: 10414
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_rem_Void_Action_0;

	// Token: 0x040028AF RID: 10415
	private static readonly IntPtr NativeMethodInfoPtr_set_MidiBytes_Public_set_Void_Il2CppStructArray_1_Byte_0;

	// Token: 0x040028B0 RID: 10416
	private static readonly IntPtr NativeMethodInfoPtr_ManualUpdate_Public_Void_0;

	// Token: 0x040028B1 RID: 10417
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_String_0;

	// Token: 0x040028B2 RID: 10418
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

	// Token: 0x040028B3 RID: 10419
	private static readonly IntPtr NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0;

	// Token: 0x040028B4 RID: 10420
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0;

	// Token: 0x040028B5 RID: 10421
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Void_0;

	// Token: 0x040028B6 RID: 10422
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_Single_PDM_0;

	// Token: 0x040028B7 RID: 10423
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Double_PDM_4;

	// Token: 0x040028B8 RID: 10424
	private static readonly IntPtr NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0;

	// Token: 0x040028B9 RID: 10425
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_4;

	// Token: 0x040028BA RID: 10426
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_2;

	// Token: 0x040028BB RID: 10427
	private static readonly IntPtr NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x040028BC RID: 10428
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int64_Int64_PDM_0;

	// Token: 0x040028BD RID: 10429
	private static readonly IntPtr NativeMethodInfoPtr_InitializeMidiFileMPTK_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0;

	// Token: 0x040028BE RID: 10430
	private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

	// Token: 0x040028BF RID: 10431
	private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_add_Void_Action_1_Int32_0;

	// Token: 0x040028C0 RID: 10432
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_5;

	// Token: 0x040028C1 RID: 10433
	private static readonly IntPtr NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0;

	// Token: 0x040028C2 RID: 10434
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_0;

	// Token: 0x040028C3 RID: 10435
	private static readonly IntPtr NativeMethodInfoPtr_add_OnResume_Public_add_Void_Action_0;

	// Token: 0x040028C4 RID: 10436
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Il2CppStructArray_1_Byte_0;

	// Token: 0x040028C5 RID: 10437
	private static readonly IntPtr NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0;

	// Token: 0x040028C6 RID: 10438
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Int32_6;

	// Token: 0x040028C7 RID: 10439
	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

	// Token: 0x040028C8 RID: 10440
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_rem_Void_Action_0;

	// Token: 0x040028C9 RID: 10441
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

	// Token: 0x040028CA RID: 10442
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_1_Int32_PDM_0;

	// Token: 0x040028CB RID: 10443
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Int32_0;

	// Token: 0x040028CC RID: 10444
	private static readonly IntPtr NativeMethodInfoPtr_add_NoteOnCustomEventEvent_Public_Virtual_Final_New_add_Void_MulticastDelegateNPublicSealedVoObStInBoInUnique_0;

	// Token: 0x040028CD RID: 10445
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_rem_Void_Action_1_Single_0;

	// Token: 0x040028CE RID: 10446
	private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0;

	// Token: 0x040028CF RID: 10447
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x040028D0 RID: 10448
	private static readonly IntPtr NativeMethodInfoPtr_CallNotesInRange_Public_Void_Int64_Int64_0;

	// Token: 0x040028D1 RID: 10449
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x040028D2 RID: 10450
	private static readonly IntPtr NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0;

	// Token: 0x040028D3 RID: 10451
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_rem_Void_Action_1_Int32_0;

	// Token: 0x040028D4 RID: 10452
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Double_1;

	// Token: 0x040028D5 RID: 10453
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0;

	// Token: 0x040028D6 RID: 10454
	private static readonly IntPtr NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0;

	// Token: 0x040028D7 RID: 10455
	private static readonly IntPtr NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0;

	// Token: 0x040028D8 RID: 10456
	private static readonly IntPtr NativeMethodInfoPtr_InitializeWithData_Public_Void_AudioClip_AudioClip_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_0;

	// Token: 0x040028D9 RID: 10457
	private static readonly IntPtr NativeMethodInfoPtr_get_speed_Public_get_Single_0;

	// Token: 0x040028DA RID: 10458
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnResume_Public_rem_Void_Action_0;

	// Token: 0x040028DB RID: 10459
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_rem_Void_Action_0;

	// Token: 0x040028DC RID: 10460
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x040028DD RID: 10461
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Il2CppStructArray_1_Boolean_1;

	// Token: 0x040028DE RID: 10462
	private static readonly IntPtr NativeMethodInfoPtr_get_semitone_Public_get_Int32_0;

	// Token: 0x040028DF RID: 10463
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_3;

	// Token: 0x040028E0 RID: 10464
	private static readonly IntPtr NativeMethodInfoPtr_get_endBar_Public_get_Int32_0;

	// Token: 0x040028E1 RID: 10465
	private static readonly IntPtr NativeMethodInfoPtr_CalculateMIDIEventSeconds_Public_Void_Boolean_Single_0;

	// Token: 0x040028E2 RID: 10466
	private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_add_Void_Action_1_Single_0;

	// Token: 0x040028E3 RID: 10467
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_3;

	// Token: 0x040028E4 RID: 10468
	private static readonly IntPtr NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0;

	// Token: 0x040028E5 RID: 10469
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_Boolean_Single_Boolean_List_1_List_1_Object2PublicInBGIJInDoIKUnique_List_1_Object1PublicObLEByKCOOObInCHUnique_List_1_Object2PublicByKFBDByHBPMInByBFPBUnique_List_1_Object2PublicSBAPByMGDKSBInPLUnique_List_1_ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique_List_1_IList_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_List_1_Int32_Double_Double_Int32_PDM_0;

	// Token: 0x040028E6 RID: 10470
	private static readonly IntPtr NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0;

	// Token: 0x040028E7 RID: 10471
	private static readonly IntPtr NativeMethodInfoPtr_CallActiveNotes_Public_Void_Boolean_Double_0;

	// Token: 0x040028E8 RID: 10472
	private static readonly IntPtr NativeMethodInfoPtr_get_barCount_Public_get_Int32_0;

	// Token: 0x040028E9 RID: 10473
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x040028EA RID: 10474
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_add_Void_Action_1_Int32_0;

	// Token: 0x040028EB RID: 10475
	private static readonly IntPtr NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0;

	// Token: 0x040028EC RID: 10476
	private static readonly IntPtr NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0;

	// Token: 0x040028ED RID: 10477
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_3;

	// Token: 0x040028EE RID: 10478
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_4;

	// Token: 0x040028EF RID: 10479
	private static readonly IntPtr NativeMethodInfoPtr_set_Id_Public_set_Void_String_0;

	// Token: 0x040028F0 RID: 10480
	private static readonly IntPtr NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0;

	// Token: 0x040028F1 RID: 10481
	private static readonly IntPtr NativeMethodInfoPtr_set_MidiFile_Public_set_Void_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0;

	// Token: 0x040028F2 RID: 10482
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_0;

	// Token: 0x0200010F RID: 271
	[ObfuscatedName("MidiSequencer/LAIHOEOGLDB")]
	public enum EnumNPublicSealedvaMiMuVoMa5vUnique
	{
		// Token: 0x040028F4 RID: 10484
		Midi,
		// Token: 0x040028F5 RID: 10485
		Music,
		// Token: 0x040028F6 RID: 10486
		Vocal,
		// Token: 0x040028F7 RID: 10487
		Manual
	}

	// Token: 0x02000110 RID: 272
	[ObfuscatedName("MidiSequencer/ICHDMLMJPLP")]
	public class ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060032C1 RID: 12993 RVA: 0x0011038C File Offset: 0x0010E58C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x001103D8 File Offset: 0x0010E5D8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique()
		{
			Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "ICHDMLMJPLP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr);
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "CCKIOGLFDBF");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "JKDIJJBDDID");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "KCCEHEPAAEL");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "GBLHAMNLLLN");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "NCDNGJAGNIJ");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "BMHLMCBBELH");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "MGGDIILHKKF");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "APCOLBMFCGP");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "CMANKKONGHC");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "CJIOFMDKMMP");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, "BGHJPGPOJHG");
			MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique>.NativeClassPtr, 100671240);
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x001104F4 File Offset: 0x0010E6F4
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x0011051C File Offset: 0x0010E71C
		public unsafe double field_Public_Double_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_0)) = value;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060032C6 RID: 12998 RVA: 0x00110540 File Offset: 0x0010E740
		// (set) Token: 0x060032C7 RID: 12999 RVA: 0x00110568 File Offset: 0x0010E768
		public unsafe double field_Public_Double_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_1)) = value;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060032C8 RID: 13000 RVA: 0x0011058C File Offset: 0x0010E78C
		// (set) Token: 0x060032C9 RID: 13001 RVA: 0x001105B4 File Offset: 0x0010E7B4
		public unsafe double field_Public_Double_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_2)) = value;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x001105D8 File Offset: 0x0010E7D8
		// (set) Token: 0x060032CB RID: 13003 RVA: 0x00110600 File Offset: 0x0010E800
		public unsafe double field_Public_Double_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Double_3)) = value;
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060032CC RID: 13004 RVA: 0x00110624 File Offset: 0x0010E824
		// (set) Token: 0x060032CD RID: 13005 RVA: 0x0011064C File Offset: 0x0010E84C
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060032CE RID: 13006 RVA: 0x00110670 File Offset: 0x0010E870
		// (set) Token: 0x060032CF RID: 13007 RVA: 0x00110698 File Offset: 0x0010E898
		public unsafe int field_Public_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_1)) = value;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060032D0 RID: 13008 RVA: 0x001106BC File Offset: 0x0010E8BC
		// (set) Token: 0x060032D1 RID: 13009 RVA: 0x001106E4 File Offset: 0x0010E8E4
		public unsafe int field_Public_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_2)) = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060032D2 RID: 13010 RVA: 0x00110708 File Offset: 0x0010E908
		// (set) Token: 0x060032D3 RID: 13011 RVA: 0x00110730 File Offset: 0x0010E930
		public unsafe int field_Public_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Int32_3)) = value;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060032D4 RID: 13012 RVA: 0x00110754 File Offset: 0x0010E954
		// (set) Token: 0x060032D5 RID: 13013 RVA: 0x0011077C File Offset: 0x0010E97C
		public unsafe float field_Public_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Single_0)) = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060032D6 RID: 13014 RVA: 0x001107A0 File Offset: 0x0010E9A0
		// (set) Token: 0x060032D7 RID: 13015 RVA: 0x001107D4 File Offset: 0x0010E9D4
		public unsafe Il2CppStructArray<int> field_Public_Il2CppStructArray_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x001107FC File Offset: 0x0010E9FC
		// (set) Token: 0x060032D9 RID: 13017 RVA: 0x00110830 File Offset: 0x0010EA30
		public unsafe Il2CppStructArray<bool> field_Public_Il2CppStructArray_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Boolean_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicDoCCJKDoKCGBInDoNCBMUnique.NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040028F8 RID: 10488
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Double_0;

		// Token: 0x040028F9 RID: 10489
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Double_1;

		// Token: 0x040028FA RID: 10490
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Double_2;

		// Token: 0x040028FB RID: 10491
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Double_3;

		// Token: 0x040028FC RID: 10492
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x040028FD RID: 10493
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_1;

		// Token: 0x040028FE RID: 10494
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_2;

		// Token: 0x040028FF RID: 10495
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_3;

		// Token: 0x04002900 RID: 10496
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Single_0;

		// Token: 0x04002901 RID: 10497
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Int32_0;

		// Token: 0x04002902 RID: 10498
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Il2CppStructArray_1_Boolean_0;

		// Token: 0x04002903 RID: 10499
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000111 RID: 273
	[ObfuscatedName("MidiSequencer/FLFKHOANOIP")]
	public class ObjectNPublicBoIAECBoKCIADBBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060032DA RID: 13018 RVA: 0x00110858 File Offset: 0x0010EA58
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x001108B0 File Offset: 0x0010EAB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 124490, RefRangeEnd = 124492, XrefRangeStart = 124487, XrefRangeEnd = 124490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x00110904 File Offset: 0x0010EB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124492, XrefRangeEnd = 124495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_0(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x00110960 File Offset: 0x0010EB60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 124498, RefRangeEnd = 124501, XrefRangeStart = 124495, XrefRangeEnd = 124498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSourceState Method_Public_AudioSourceState_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x001109B0 File Offset: 0x0010EBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124501, XrefRangeEnd = 124504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x001109F4 File Offset: 0x0010EBF4
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x0011193C File Offset: 0x0010FB3C
		public unsafe bool prop_Boolean_0
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x00110A44 File Offset: 0x0010EC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_IAudioSource_0(IAudioSource param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x00110AA0 File Offset: 0x0010ECA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124504, XrefRangeEnd = 124507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x00110AF0 File Offset: 0x0010ECF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124507, XrefRangeEnd = 124510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x00110B44 File Offset: 0x0010ED44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124510, XrefRangeEnd = 124513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00110B94 File Offset: 0x0010ED94
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x00110BEC File Offset: 0x0010EDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124513, XrefRangeEnd = 124516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x00110C40 File Offset: 0x0010EE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124516, XrefRangeEnd = 124519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x00110C94 File Offset: 0x0010EE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124519, XrefRangeEnd = 124522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x00110CE4 File Offset: 0x0010EEE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 124525, RefRangeEnd = 124527, XrefRangeStart = 124522, XrefRangeEnd = 124525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x00110D28 File Offset: 0x0010EF28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124527, XrefRangeEnd = 124530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x00110D6C File Offset: 0x0010EF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124530, XrefRangeEnd = 124533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x00110DB0 File Offset: 0x0010EFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124533, XrefRangeEnd = 124536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x00110E04 File Offset: 0x0010F004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124536, XrefRangeEnd = 124539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x00110E48 File Offset: 0x0010F048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124539, XrefRangeEnd = 124542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x00110E8C File Offset: 0x0010F08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124542, XrefRangeEnd = 124545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AudioClip_PDM_0(AudioClip param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x00110EE8 File Offset: 0x0010F0E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124545, XrefRangeEnd = 124548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x00110F38 File Offset: 0x0010F138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124548, XrefRangeEnd = 124551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_1(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x00110F94 File Offset: 0x0010F194
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPublicBoIAECBoKCIADBBoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr__ctor_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x00110FE0 File Offset: 0x0010F1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124551, XrefRangeEnd = 124554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x00111024 File Offset: 0x0010F224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_IAudioSource_1(IAudioSource param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x00111080 File Offset: 0x0010F280
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06003324 RID: 13092 RVA: 0x00111F8C File Offset: 0x0011018C
		// (set) Token: 0x060032F5 RID: 13045 RVA: 0x001110D8 File Offset: 0x0010F2D8
		public unsafe IAudioSource prop_IAudioSource_0
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x00111134 File Offset: 0x0010F334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124554, XrefRangeEnd = 124557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double Method_Public_Double_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x00111184 File Offset: 0x0010F384
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x001111DC File Offset: 0x0010F3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124557, XrefRangeEnd = 124560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AudioClip_PDM_1(AudioClip param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x00111238 File Offset: 0x0010F438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124563, RefRangeEnd = 124564, XrefRangeStart = 124560, XrefRangeEnd = 124563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSourceState Method_Public_AudioSourceState_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x00111288 File Offset: 0x0010F488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124564, XrefRangeEnd = 124567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x001112D8 File Offset: 0x0010F4D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124567, XrefRangeEnd = 124570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x0011131C File Offset: 0x0010F51C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124570, XrefRangeEnd = 124573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x00111360 File Offset: 0x0010F560
		public unsafe bool prop_Boolean_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x001113B0 File Offset: 0x0010F5B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124573, XrefRangeEnd = 124576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x001113F4 File Offset: 0x0010F5F4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x0011144C File Offset: 0x0010F64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124576, XrefRangeEnd = 124579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x001114A0 File Offset: 0x0010F6A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124579, XrefRangeEnd = 124582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x001114E4 File Offset: 0x0010F6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124582, XrefRangeEnd = 124585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x00111538 File Offset: 0x0010F738
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 124588, RefRangeEnd = 124590, XrefRangeStart = 124585, XrefRangeEnd = 124588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Double_PDM_0(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x0011158C File Offset: 0x0010F78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124590, XrefRangeEnd = 124593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double Method_Public_Double_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Double_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x001115DC File Offset: 0x0010F7DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124593, XrefRangeEnd = 124596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x00111620 File Offset: 0x0010F820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_IAudioSource_2(IAudioSource param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x0011167C File Offset: 0x0010F87C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124596, XrefRangeEnd = 124599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x001116C0 File Offset: 0x0010F8C0
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x00111714 File Offset: 0x0010F914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124599, XrefRangeEnd = 124602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x00111768 File Offset: 0x0010F968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124602, XrefRangeEnd = 124605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_2(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x001117C4 File Offset: 0x0010F9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_IAudioSource_3(IAudioSource param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x00111820 File Offset: 0x0010FA20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124605, XrefRangeEnd = 124608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x00111864 File Offset: 0x0010FA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124608, XrefRangeEnd = 124611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSourceState Method_Public_AudioSourceState_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x001118B4 File Offset: 0x0010FAB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124614, RefRangeEnd = 124615, XrefRangeStart = 124611, XrefRangeEnd = 124614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x001118F8 File Offset: 0x0010FAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124615, XrefRangeEnd = 124618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x00111990 File Offset: 0x0010FB90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124618, XrefRangeEnd = 124621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AudioClip_PDM_2(AudioClip param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x001119EC File Offset: 0x0010FBEC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00111A3C File Offset: 0x0010FC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124621, XrefRangeEnd = 124624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00111A80 File Offset: 0x0010FC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124624, XrefRangeEnd = 124627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Double_PDM_1(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x00111AD4 File Offset: 0x0010FCD4
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_1(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x00111B28 File Offset: 0x0010FD28
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Boolean_2(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003317 RID: 13079 RVA: 0x00111B7C File Offset: 0x0010FD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124627, XrefRangeEnd = 124630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003318 RID: 13080 RVA: 0x00111BC0 File Offset: 0x0010FDC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124630, XrefRangeEnd = 124633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AudioClip_PDM_3(AudioClip param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00111C1C File Offset: 0x0010FE1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124633, XrefRangeEnd = 124636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_String_PDM_3(string param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x00111C78 File Offset: 0x0010FE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124636, XrefRangeEnd = 124639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00111CBC File Offset: 0x0010FEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124639, XrefRangeEnd = 124642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x00111D00 File Offset: 0x0010FF00
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x00111D50 File Offset: 0x0010FF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124642, XrefRangeEnd = 124645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_5(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00111DA4 File Offset: 0x0010FFA4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x00111DFC File Offset: 0x0010FFFC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAudioSource Method_Public_IAudioSource_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x00111E54 File Offset: 0x00110054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 124648, RefRangeEnd = 124650, XrefRangeStart = 124645, XrefRangeEnd = 124648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x00111E98 File Offset: 0x00110098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124650, XrefRangeEnd = 124653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_AudioClip_PDM_4(AudioClip param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x00111EF4 File Offset: 0x001100F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124653, XrefRangeEnd = 124656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x00111F38 File Offset: 0x00110138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124656, XrefRangeEnd = 124659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Double_PDM_2(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x00111FE4 File Offset: 0x001101E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x00112034 File Offset: 0x00110234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124659, XrefRangeEnd = 124662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Int32_PDM_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x00112088 File Offset: 0x00110288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124662, XrefRangeEnd = 124665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x001120D8 File Offset: 0x001102D8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 124668, RefRangeEnd = 124673, XrefRangeStart = 124665, XrefRangeEnd = 124668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Double_0(double param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x0011212C File Offset: 0x0011032C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124673, XrefRangeEnd = 124676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_21()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x00112170 File Offset: 0x00110370
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPublicBoIAECBoKCIADBBoUnique()
		{
			Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "FLFKHOANOIP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, "<NGDOECELDEK>k__BackingField");
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_IAudioSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, "<NGDDDIDJFAH>k__BackingField");
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671241);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671242);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671243);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671244);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671245);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671246);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671247);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671248);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671249);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671250);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671251);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671252);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671253);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671254);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671255);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671256);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671257);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671258);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671259);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671260);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671261);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671262);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671263);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr__ctor_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671264);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671265);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671266);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671267);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671268);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671269);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671270);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671271);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671272);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671273);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671274);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671275);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671276);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671277);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671278);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671279);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671280);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671281);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671282);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Double_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671283);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671284);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671285);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671286);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671287);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671288);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671289);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_IAudioSource_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671290);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671291);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671292);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671293);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671294);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671295);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671296);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671297);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671298);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671299);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671300);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671301);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671302);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671303);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_String_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671304);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671305);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671306);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671307);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671308);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671309);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_IAudioSource_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671310);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671311);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671312);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671313);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671314);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_get_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671315);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671316);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671317);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671318);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671319);
			MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique>.NativeClassPtr, 100671320);
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPublicBoIAECBoKCIADBBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x00112804 File Offset: 0x00110A04
		// (set) Token: 0x0600332D RID: 13101 RVA: 0x0011282C File Offset: 0x00110A2C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x00112850 File Offset: 0x00110A50
		// (set) Token: 0x0600332F RID: 13103 RVA: 0x00112884 File Offset: 0x00110A84
		public unsafe IAudioSource field_Private_IAudioSource_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_IAudioSource_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSequencer.ObjectNPublicBoIAECBoKCIADBBoUnique.NativeFieldInfoPtr_field_Private_IAudioSource_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002904 RID: 10500
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002905 RID: 10501
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IAudioSource_0;

		// Token: 0x04002906 RID: 10502
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_0;

		// Token: 0x04002907 RID: 10503
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_0;

		// Token: 0x04002908 RID: 10504
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

		// Token: 0x04002909 RID: 10505
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioSourceState_0;

		// Token: 0x0400290A RID: 10506
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x0400290B RID: 10507
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Boolean_0;

		// Token: 0x0400290C RID: 10508
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IAudioSource_0;

		// Token: 0x0400290D RID: 10509
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x0400290E RID: 10510
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_0;

		// Token: 0x0400290F RID: 10511
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x04002910 RID: 10512
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_1;

		// Token: 0x04002911 RID: 10513
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x04002912 RID: 10514
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

		// Token: 0x04002913 RID: 10515
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_2;

		// Token: 0x04002914 RID: 10516
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

		// Token: 0x04002915 RID: 10517
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

		// Token: 0x04002916 RID: 10518
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

		// Token: 0x04002917 RID: 10519
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

		// Token: 0x04002918 RID: 10520
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

		// Token: 0x04002919 RID: 10521
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

		// Token: 0x0400291A RID: 10522
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_0;

		// Token: 0x0400291B RID: 10523
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_3;

		// Token: 0x0400291C RID: 10524
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_1;

		// Token: 0x0400291D RID: 10525
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_1;

		// Token: 0x0400291E RID: 10526
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

		// Token: 0x0400291F RID: 10527
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IAudioSource_1;

		// Token: 0x04002920 RID: 10528
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_2;

		// Token: 0x04002921 RID: 10529
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_IAudioSource_0;

		// Token: 0x04002922 RID: 10530
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_PDM_0;

		// Token: 0x04002923 RID: 10531
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_3;

		// Token: 0x04002924 RID: 10532
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_1;

		// Token: 0x04002925 RID: 10533
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_0;

		// Token: 0x04002926 RID: 10534
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_4;

		// Token: 0x04002927 RID: 10535
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

		// Token: 0x04002928 RID: 10536
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

		// Token: 0x04002929 RID: 10537
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_Boolean_1;

		// Token: 0x0400292A RID: 10538
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

		// Token: 0x0400292B RID: 10539
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_4;

		// Token: 0x0400292C RID: 10540
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

		// Token: 0x0400292D RID: 10541
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

		// Token: 0x0400292E RID: 10542
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_1;

		// Token: 0x0400292F RID: 10543
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Double_PDM_0;

		// Token: 0x04002930 RID: 10544
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Double_PDM_1;

		// Token: 0x04002931 RID: 10545
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

		// Token: 0x04002932 RID: 10546
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IAudioSource_2;

		// Token: 0x04002933 RID: 10547
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

		// Token: 0x04002934 RID: 10548
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_0;

		// Token: 0x04002935 RID: 10549
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_4;

		// Token: 0x04002936 RID: 10550
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_2;

		// Token: 0x04002937 RID: 10551
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IAudioSource_3;

		// Token: 0x04002938 RID: 10552
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

		// Token: 0x04002939 RID: 10553
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_AudioSourceState_PDM_1;

		// Token: 0x0400293A RID: 10554
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

		// Token: 0x0400293B RID: 10555
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

		// Token: 0x0400293C RID: 10556
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_set_Void_Boolean_0;

		// Token: 0x0400293D RID: 10557
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_2;

		// Token: 0x0400293E RID: 10558
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_0;

		// Token: 0x0400293F RID: 10559
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

		// Token: 0x04002940 RID: 10560
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Double_PDM_1;

		// Token: 0x04002941 RID: 10561
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_1;

		// Token: 0x04002942 RID: 10562
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_2;

		// Token: 0x04002943 RID: 10563
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

		// Token: 0x04002944 RID: 10564
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_3;

		// Token: 0x04002945 RID: 10565
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_3;

		// Token: 0x04002946 RID: 10566
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

		// Token: 0x04002947 RID: 10567
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

		// Token: 0x04002948 RID: 10568
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x04002949 RID: 10569
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_5;

		// Token: 0x0400294A RID: 10570
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_5;

		// Token: 0x0400294B RID: 10571
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IAudioSource_6;

		// Token: 0x0400294C RID: 10572
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

		// Token: 0x0400294D RID: 10573
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_AudioClip_PDM_4;

		// Token: 0x0400294E RID: 10574
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

		// Token: 0x0400294F RID: 10575
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Double_PDM_2;

		// Token: 0x04002950 RID: 10576
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_get_IAudioSource_0;

		// Token: 0x04002951 RID: 10577
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x04002952 RID: 10578
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Int32_PDM_2;

		// Token: 0x04002953 RID: 10579
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_5;

		// Token: 0x04002954 RID: 10580
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Double_0;

		// Token: 0x04002955 RID: 10581
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;
	}

	// Token: 0x02000112 RID: 274
	[ObfuscatedName("MidiSequencer/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06003330 RID: 13104 RVA: 0x001128AC File Offset: 0x00110AAC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x001128F8 File Offset: 0x00110AF8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_Boolean_0(bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x0011295C File Offset: 0x00110B5C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique()
		{
			Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSequencer>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr);
			MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr, "<>9");
			MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9__304_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr, "<>9__304_0");
			MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr, 100671322);
			MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>.NativeClassPtr, 100671323);
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06003334 RID: 13108 RVA: 0x001129D8 File Offset: 0x00110BD8
		// (set) Token: 0x06003335 RID: 13109 RVA: 0x00112A03 File Offset: 0x00110C03
		public unsafe static MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06003336 RID: 13110 RVA: 0x00112A18 File Offset: 0x00110C18
		// (set) Token: 0x06003337 RID: 13111 RVA: 0x00112A43 File Offset: 0x00110C43
		public unsafe static Func<bool, bool> __9__304_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9__304_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSequencer.ObjectCompilerGeneratedNPrivateSealedObFu2BoBoUnique.NativeFieldInfoPtr___9__304_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002956 RID: 10582
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04002957 RID: 10583
		private static readonly IntPtr NativeFieldInfoPtr___9__304_0;

		// Token: 0x04002958 RID: 10584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002959 RID: 10585
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_Boolean_0;
	}
}
