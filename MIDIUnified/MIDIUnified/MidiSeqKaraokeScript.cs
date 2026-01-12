using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.MIDIUnified.Interfaces;
using ForieroEngine.MIDIUnified.Midi;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x0200002F RID: 47
public class MidiSeqKaraokeScript : MonoBehaviour
{
	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00018970 File Offset: 0x00016B70
	public unsafe virtual string Id
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x060004D6 RID: 1238 RVA: 0x000189BC File Offset: 0x00016BBC
	// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00018A14 File Offset: 0x00016C14
	public unsafe MidiSeqKaraoke Midi
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_Midi_Public_get_MidiSeqKaraoke_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke>(intPtr3) : null;
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_set_Midi_Private_set_Void_MidiSeqKaraoke_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00018A70 File Offset: 0x00016C70
	public unsafe virtual MidiSeqStates State
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 945275, RefRangeEnd = 945278, XrefRangeStart = 945275, XrefRangeEnd = 945275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00018AC0 File Offset: 0x00016CC0
	public unsafe double ticks
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_ticks_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x060004DA RID: 1242 RVA: 0x00018B10 File Offset: 0x00016D10
	public unsafe double time
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 945278, RefRangeEnd = 945279, XrefRangeStart = 945278, XrefRangeEnd = 945278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_time_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x060004DB RID: 1243 RVA: 0x00018B60 File Offset: 0x00016D60
	public unsafe string timeString
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945279, XrefRangeEnd = 945281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x060004DC RID: 1244 RVA: 0x00018BAC File Offset: 0x00016DAC
	public unsafe double duration
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_duration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x060004DD RID: 1245 RVA: 0x00018BFC File Offset: 0x00016DFC
	public unsafe string durationString
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945281, XrefRangeEnd = 945283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_durationString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x060004DE RID: 1246 RVA: 0x00018C48 File Offset: 0x00016E48
	public unsafe int beat
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_beat_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x060004DF RID: 1247 RVA: 0x00018C98 File Offset: 0x00016E98
	public unsafe int beatCount
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00018CE8 File Offset: 0x00016EE8
	public unsafe int bar
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_bar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00018D38 File Offset: 0x00016F38
	public unsafe int barCount
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00018D88 File Offset: 0x00016F88
	public unsafe int timeSignatureNumerator
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00018DD8 File Offset: 0x00016FD8
	public unsafe int timeSignatureDenominator
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00018E28 File Offset: 0x00017028
	public unsafe int PPQNMinValue
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_PPQNMinValue_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001EF RID: 495
	// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00018E78 File Offset: 0x00017078
	public unsafe float tempo
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tempo_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00018EC8 File Offset: 0x000170C8
	public unsafe float tempoTicks
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945283, XrefRangeEnd = 945285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00018F18 File Offset: 0x00017118
	public unsafe int keyMajorMinor
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00018F68 File Offset: 0x00017168
	public unsafe int keySharpsFlats
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00018FB8 File Offset: 0x000171B8
	public unsafe List<MidiSeqKaraoke.Bar> bars
	{
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 504645, RefRangeEnd = 504651, XrefRangeStart = 504645, XrefRangeEnd = 504651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_bars_Public_get_List_1_Bar_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.Bar>>(intPtr3) : null;
		}
	}

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x060004EA RID: 1258 RVA: 0x00019010 File Offset: 0x00017210
	public unsafe bool initialized
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_initialized_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x060004EB RID: 1259 RVA: 0x00019060 File Offset: 0x00017260
	public unsafe List<IList<MidiEvent>> tracks
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IList<MidiEvent>>>(intPtr3) : null;
		}
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x060004EC RID: 1260 RVA: 0x000190B8 File Offset: 0x000172B8
	public unsafe Il2CppStructArray<int> eventPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}
	}

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x060004ED RID: 1261 RVA: 0x00019110 File Offset: 0x00017310
	public unsafe Il2CppStructArray<bool> endOfTrack
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
	}

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x060004EE RID: 1262 RVA: 0x00019168 File Offset: 0x00017368
	public unsafe Il2CppStructArray<bool> muteTrack
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x000191C0 File Offset: 0x000173C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945285, XrefRangeEnd = 945333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x00019204 File Offset: 0x00017404
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945333, XrefRangeEnd = 945339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Init()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x00019248 File Offset: 0x00017448
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945339, XrefRangeEnd = 945344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x000192A0 File Offset: 0x000174A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945344, XrefRangeEnd = 945358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x000192E4 File Offset: 0x000174E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945358, XrefRangeEnd = 945360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00019328 File Offset: 0x00017528
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 945362, RefRangeEnd = 945363, XrefRangeStart = 945360, XrefRangeEnd = 945362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play(bool aPickUpBar)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPickUpBar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Play_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0001937C File Offset: 0x0001757C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945363, XrefRangeEnd = 945365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F6 RID: 1270 RVA: 0x000193C0 File Offset: 0x000175C0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 945367, RefRangeEnd = 945368, XrefRangeStart = 945365, XrefRangeEnd = 945367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004F7 RID: 1271 RVA: 0x00019404 File Offset: 0x00017604
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945368, XrefRangeEnd = 945369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocals(bool vocals)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref vocals;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x00019458 File Offset: 0x00017658
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945369, XrefRangeEnd = 945370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusic(bool music)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref music;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x000194AC File Offset: 0x000176AC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 945372, RefRangeEnd = 945374, XrefRangeStart = 945370, XrefRangeEnd = 945372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x000194F0 File Offset: 0x000176F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945374, XrefRangeEnd = 945375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSpeed(float speed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref speed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x00019544 File Offset: 0x00017744
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945375, XrefRangeEnd = 945376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSemitone(int semitone)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x00019598 File Offset: 0x00017798
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945376, XrefRangeEnd = 945378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiBytes, AudioClip vClip, AudioClip mClip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vClip);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mClip);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x00019624 File Offset: 0x00017824
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945378, XrefRangeEnd = 945380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiBytes, string vClipId, string mClipId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(vClipId);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mClipId);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x000196B0 File Offset: 0x000178B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945380, XrefRangeEnd = 945382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiBytes)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0001970C File Offset: 0x0001790C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945382, XrefRangeEnd = 945384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double TicksToTime(double t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x00019770 File Offset: 0x00017970
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double TimeToTicks(double t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x000197D4 File Offset: 0x000179D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945384, XrefRangeEnd = 945388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x00019830 File Offset: 0x00017A30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945388, XrefRangeEnd = 945392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x0001988C File Offset: 0x00017A8C
	[CallerCount(0)]
	public unsafe void ShortMessageEventHandler(int aCommand, int aData1, int aData2, int deviceId)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_ShortMessageEventHandler_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0001991C File Offset: 0x00017B1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945392, XrefRangeEnd = 945396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000505 RID: 1285 RVA: 0x00019978 File Offset: 0x00017B78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945396, XrefRangeEnd = 945400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000506 RID: 1286 RVA: 0x000199D4 File Offset: 0x00017BD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945400, XrefRangeEnd = 945405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000507 RID: 1287 RVA: 0x00019A30 File Offset: 0x00017C30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945405, XrefRangeEnd = 945410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000508 RID: 1288 RVA: 0x00019A8C File Offset: 0x00017C8C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945410, XrefRangeEnd = 945414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000509 RID: 1289 RVA: 0x00019AE8 File Offset: 0x00017CE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945414, XrefRangeEnd = 945418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050A RID: 1290 RVA: 0x00019B44 File Offset: 0x00017D44
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945418, XrefRangeEnd = 945423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050B RID: 1291 RVA: 0x00019BA0 File Offset: 0x00017DA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945423, XrefRangeEnd = 945428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x00019BFC File Offset: 0x00017DFC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945428, XrefRangeEnd = 945432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x00019C58 File Offset: 0x00017E58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945432, XrefRangeEnd = 945436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x00019CB4 File Offset: 0x00017EB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945436, XrefRangeEnd = 945441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x00019D10 File Offset: 0x00017F10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945441, XrefRangeEnd = 945446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x00019D6C File Offset: 0x00017F6C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945446, XrefRangeEnd = 945451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x00019DC8 File Offset: 0x00017FC8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945451, XrefRangeEnd = 945456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00019E24 File Offset: 0x00018024
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945456, XrefRangeEnd = 945460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x00019E80 File Offset: 0x00018080
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945460, XrefRangeEnd = 945464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x00019EDC File Offset: 0x000180DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945464, XrefRangeEnd = 945468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x00019F38 File Offset: 0x00018138
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945468, XrefRangeEnd = 945472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x00019F94 File Offset: 0x00018194
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945472, XrefRangeEnd = 945476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x00019FF0 File Offset: 0x000181F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945476, XrefRangeEnd = 945480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000518 RID: 1304 RVA: 0x0001A04C File Offset: 0x0001824C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945480, XrefRangeEnd = 945484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000519 RID: 1305 RVA: 0x0001A0A8 File Offset: 0x000182A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945484, XrefRangeEnd = 945488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051A RID: 1306 RVA: 0x0001A104 File Offset: 0x00018304
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945488, XrefRangeEnd = 945492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x0001A160 File Offset: 0x00018360
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945492, XrefRangeEnd = 945496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x0001A1BC File Offset: 0x000183BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945496, XrefRangeEnd = 945501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051D RID: 1309 RVA: 0x0001A218 File Offset: 0x00018418
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945501, XrefRangeEnd = 945506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x0001A274 File Offset: 0x00018474
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945506, XrefRangeEnd = 945511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x0001A2D0 File Offset: 0x000184D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945511, XrefRangeEnd = 945516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x0001A32C File Offset: 0x0001852C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945516, XrefRangeEnd = 945521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0001A388 File Offset: 0x00018588
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945521, XrefRangeEnd = 945526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x0001A3E4 File Offset: 0x000185E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945526, XrefRangeEnd = 945530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x0001A440 File Offset: 0x00018640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945530, XrefRangeEnd = 945534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x0001A49C File Offset: 0x0001869C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945534, XrefRangeEnd = 945538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x0001A4F8 File Offset: 0x000186F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945538, XrefRangeEnd = 945542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x0001A554 File Offset: 0x00018754
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945542, XrefRangeEnd = 945547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x0001A5B0 File Offset: 0x000187B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945547, XrefRangeEnd = 945552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x0001A60C File Offset: 0x0001880C
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnInitializedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnInitializedCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x0001A650 File Offset: 0x00018850
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordCallback(MidiSeqKaraoke.WordText w)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordCallback_Private_Virtual_Final_New_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x0001A6AC File Offset: 0x000188AC
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordFinishedCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600052B RID: 1323 RVA: 0x0001A6F0 File Offset: 0x000188F0
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetCallback(MidiSeqKaraoke.WordText w)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetCallback_Private_Virtual_Final_New_Void_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600052C RID: 1324 RVA: 0x0001A74C File Offset: 0x0001894C
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetFinishedCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x0001A790 File Offset: 0x00018990
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnSentenceCallback(MidiSeqKaraoke.SentenceText s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnSentenceCallback_Private_Virtual_Final_New_Void_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x0001A7EC File Offset: 0x000189EC
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnVerseCallback(MidiSeqKaraoke.MidiText t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnVerseCallback_Private_Virtual_Final_New_Void_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600052F RID: 1327 RVA: 0x0001A848 File Offset: 0x00018A48
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnFinishedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnFinishedCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x0001A88C File Offset: 0x00018A8C
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPlayCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPlayCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x0001A8D0 File Offset: 0x00018AD0
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnContinueCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnContinueCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x0001A914 File Offset: 0x00018B14
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnStopCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnStopCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x0001A958 File Offset: 0x00018B58
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPauseCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPauseCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x0001A99C File Offset: 0x00018B9C
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnRepeatCallback(int r)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref r;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnRepeatCallback_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x0001A9F0 File Offset: 0x00018BF0
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickUpBarCallback(int p)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickUpBarCallback_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x0001AA44 File Offset: 0x00018C44
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarBeginCallback(int p)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarBeginCallback_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0001AA98 File Offset: 0x00018C98
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarEndCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarEndCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x0001AADC File Offset: 0x00018CDC
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnMidiLoadedCallback()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnMidiLoadedCallback_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x0001AB20 File Offset: 0x00018D20
	[CallerCount(0)]
	public unsafe virtual void MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnTempoChangeCallback(float t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnTempoChangeCallback_Private_Virtual_Final_New_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x170001F9 RID: 505
	// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001AB74 File Offset: 0x00018D74
	public unsafe int wordPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001FA RID: 506
	// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001ABC4 File Offset: 0x00018DC4
	public unsafe int wordOffsetPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001FB RID: 507
	// (get) Token: 0x0600053C RID: 1340 RVA: 0x0001AC14 File Offset: 0x00018E14
	public unsafe List<MidiSeqKaraoke.WordText> words
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.WordText>>(intPtr3) : null;
		}
	}

	// Token: 0x170001FC RID: 508
	// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001AC6C File Offset: 0x00018E6C
	public unsafe int sentencePos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001FD RID: 509
	// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001ACBC File Offset: 0x00018EBC
	public unsafe List<MidiSeqKaraoke.SentenceText> sentences
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.SentenceText>>(intPtr3) : null;
		}
	}

	// Token: 0x170001FE RID: 510
	// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001AD14 File Offset: 0x00018F14
	public unsafe int versePos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_versePos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001AD64 File Offset: 0x00018F64
	public unsafe List<MidiSeqKaraoke.MidiText> verses
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.MidiText>>(intPtr3) : null;
		}
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x0001ADBC File Offset: 0x00018FBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945552, XrefRangeEnd = 945569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x0001AE00 File Offset: 0x00019000
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945569, XrefRangeEnd = 945570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LateUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x0001AE44 File Offset: 0x00019044
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945570, XrefRangeEnd = 945571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FixedUpdate()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x0001AE88 File Offset: 0x00019088
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945571, XrefRangeEnd = 945582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraokeScript()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x0001AED4 File Offset: 0x000190D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945582, XrefRangeEnd = 945592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _Start_b__110_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr__Start_b__110_1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x0001AF18 File Offset: 0x00019118
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945592, XrefRangeEnd = 945594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _Start_b__110_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.NativeMethodInfoPtr__Start_b__110_2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x0001AF5C File Offset: 0x0001915C
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSeqKaraokeScript()
	{
		Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSeqKaraokeScript");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr);
		MidiSeqKaraokeScript.NativeFieldInfoPtr_singleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "singleton");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "id");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__midi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_midi");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_midiFileTextAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "midiFileTextAsset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_music = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "music");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__music = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_music");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_musicInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "musicInterface");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "musicClip");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClipId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "musicClipId");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_musicVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "musicVolume");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__musicVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_musicVolume");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_vocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "vocals");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__vocals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_vocals");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "vocalsInterface");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "vocalsClip");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClipId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "vocalsClipId");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "vocalsVolume");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_vocalsVolume");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "synchronizationContext");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_synchronizationContext");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_update = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "update");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__update = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_update");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "midiOut");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__midiOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_midiOut");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_midiThrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "midiThrough");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__midiThrough = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_midiThrough");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_playOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "playOnStart");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "delay");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_playingDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "playingDelay");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__playingDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_playingDelay");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "pickUpBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_pickUpBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBarOnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "pickUpBarOnRepeat");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBarOnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_pickUpBarOnRepeat");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "speed");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_speed");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_semitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "semitone");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__semitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_semitone");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_metronome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "metronome");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__metronome = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_metronome");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_eventsOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "eventsOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__eventsOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_eventsOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_markerTimeThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "markerTimeThreshold");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__markerTimeThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_markerTimeThreshold");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_repeatBarSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "repeatBarSelection");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__repeatBarSelection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_repeatBarSelection");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_startBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "startBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__startBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_startBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_endBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "endBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__endBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_endBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_forceTrackAsChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "forceTrackAsChannel");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__forceTrackAsChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_forceTrackAsChannel");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "PPQN");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__PPQN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_PPQN");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__musicInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_musicInterface");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsInterface = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_vocalsInterface");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "ShortMessageEvent");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnInitialized");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnWord");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnWordFinished");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnWordOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffsetFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnWordOffsetFinished");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnSentence");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnVerse");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnFinished");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnPlay");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnResume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnResume");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnStop");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnPause");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnRepeat");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnPickUpBar");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarBegin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnPickupBarBegin");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnPickupBarEnd");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnMidiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnMidiLoaded");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_OnTempoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "OnTempoChange");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_lyricTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "lyricTrack");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__lyricTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_lyricTrack");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "wordTimeOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_wordTimeOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeFinishedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "wordTimeFinishedOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeFinishedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_wordTimeFinishedOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "forceSentences");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_forceSentences");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentenceNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "forceSentenceNewLine");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentenceNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_forceSentenceNewLine");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_forceCommaNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "forceCommaNewLine");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__forceCommaNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_forceCommaNewLine");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_sentenceTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "sentenceTimeOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__sentenceTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_sentenceTimeOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr_versetTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "versetTimeOffset");
		MidiSeqKaraokeScript.NativeFieldInfoPtr__versetTimeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "_versetTimeOffset");
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663869);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_Midi_Public_get_MidiSeqKaraoke_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663870);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_set_Midi_Private_set_Void_MidiSeqKaraoke_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663871);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663872);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_ticks_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663873);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_time_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663874);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663875);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_duration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663876);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_durationString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663877);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_beat_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663878);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663879);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_bar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663880);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663881);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663882);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663883);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_PPQNMinValue_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663884);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tempo_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663885);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663886);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663887);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663888);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_bars_Public_get_List_1_Bar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663889);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_initialized_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663890);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663891);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663892);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663893);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663894);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663895);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663896);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663897);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663898);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663899);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Play_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663900);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663901);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663902);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663903);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663904);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663905);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663906);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663907);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663908);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663909);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663910);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663911);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663912);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663913);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663914);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_ShortMessageEventHandler_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663915);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663916);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663917);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663918);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663919);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663920);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663921);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663922);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663923);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663924);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663925);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663926);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663927);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663928);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663929);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663930);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663931);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663932);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663933);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663934);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663935);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663936);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663937);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663938);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663939);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663940);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663941);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663942);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663943);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663944);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663945);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663946);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663947);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663948);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663949);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663950);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663951);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnInitializedCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663952);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordCallback_Private_Virtual_Final_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663953);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordFinishedCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663954);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetCallback_Private_Virtual_Final_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663955);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetFinishedCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663956);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnSentenceCallback_Private_Virtual_Final_New_Void_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663957);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnVerseCallback_Private_Virtual_Final_New_Void_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663958);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnFinishedCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663959);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPlayCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663960);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnContinueCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663961);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnStopCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663962);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPauseCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663963);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnRepeatCallback_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663964);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickUpBarCallback_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663965);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarBeginCallback_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663966);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarEndCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663967);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnMidiLoadedCallback_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663968);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnTempoChangeCallback_Private_Virtual_Final_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663969);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663970);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663971);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663972);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663973);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663974);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_versePos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663975);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663976);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663977);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663978);
		MidiSeqKaraokeScript.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663979);
		MidiSeqKaraokeScript.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663980);
		MidiSeqKaraokeScript.NativeMethodInfoPtr__Start_b__110_1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663981);
		MidiSeqKaraokeScript.NativeMethodInfoPtr__Start_b__110_2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, 100663982);
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x00002160 File Offset: 0x00000360
	public MidiSeqKaraokeScript(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001BF90 File Offset: 0x0001A190
	// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001BFBB File Offset: 0x0001A1BB
	public unsafe static MidiSeqKaraokeScript singleton
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeScript.NativeFieldInfoPtr_singleton, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeScript.NativeFieldInfoPtr_singleton, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001BFD0 File Offset: 0x0001A1D0
	// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001BFF9 File Offset: 0x0001A1F9
	public unsafe string id
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_id);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001C020 File Offset: 0x0001A220
	// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001C054 File Offset: 0x0001A254
	public unsafe MidiSeqKaraoke _midi
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midi);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midi), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001C07C File Offset: 0x0001A27C
	// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001C0B0 File Offset: 0x0001A2B0
	public unsafe TextAsset midiFileTextAsset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiFileTextAsset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiFileTextAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001C0D8 File Offset: 0x0001A2D8
	// (set) Token: 0x06000552 RID: 1362 RVA: 0x0001C100 File Offset: 0x0001A300
	public unsafe bool music
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_music);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_music)) = value;
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001C124 File Offset: 0x0001A324
	// (set) Token: 0x06000554 RID: 1364 RVA: 0x0001C14C File Offset: 0x0001A34C
	public unsafe bool _music
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__music);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__music)) = value;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001C170 File Offset: 0x0001A370
	// (set) Token: 0x06000556 RID: 1366 RVA: 0x0001C1A4 File Offset: 0x0001A3A4
	public unsafe global::UnityEngine.Object musicInterface
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicInterface);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::UnityEngine.Object>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001C1CC File Offset: 0x0001A3CC
	// (set) Token: 0x06000558 RID: 1368 RVA: 0x0001C200 File Offset: 0x0001A400
	public unsafe AudioClip musicClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001C228 File Offset: 0x0001A428
	// (set) Token: 0x0600055A RID: 1370 RVA: 0x0001C251 File Offset: 0x0001A451
	public unsafe string musicClipId
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClipId);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicClipId), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x0600055B RID: 1371 RVA: 0x0001C278 File Offset: 0x0001A478
	// (set) Token: 0x0600055C RID: 1372 RVA: 0x0001C2A0 File Offset: 0x0001A4A0
	public unsafe float musicVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_musicVolume)) = value;
		}
	}

	// Token: 0x1700018F RID: 399
	// (get) Token: 0x0600055D RID: 1373 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
	// (set) Token: 0x0600055E RID: 1374 RVA: 0x0001C2EC File Offset: 0x0001A4EC
	public unsafe float _musicVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__musicVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__musicVolume)) = value;
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001C310 File Offset: 0x0001A510
	// (set) Token: 0x06000560 RID: 1376 RVA: 0x0001C338 File Offset: 0x0001A538
	public unsafe bool vocals
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocals);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocals)) = value;
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001C35C File Offset: 0x0001A55C
	// (set) Token: 0x06000562 RID: 1378 RVA: 0x0001C384 File Offset: 0x0001A584
	public unsafe bool _vocals
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocals);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocals)) = value;
		}
	}

	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
	// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001C3DC File Offset: 0x0001A5DC
	public unsafe global::UnityEngine.Object vocalsInterface
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsInterface);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::UnityEngine.Object>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001C404 File Offset: 0x0001A604
	// (set) Token: 0x06000566 RID: 1382 RVA: 0x0001C438 File Offset: 0x0001A638
	public unsafe AudioClip vocalsClip
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClip);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClip), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001C460 File Offset: 0x0001A660
	// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001C489 File Offset: 0x0001A689
	public unsafe string vocalsClipId
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClipId);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsClipId), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000195 RID: 405
	// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001C4B0 File Offset: 0x0001A6B0
	// (set) Token: 0x0600056A RID: 1386 RVA: 0x0001C4D8 File Offset: 0x0001A6D8
	public unsafe float vocalsVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_vocalsVolume)) = value;
		}
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001C4FC File Offset: 0x0001A6FC
	// (set) Token: 0x0600056C RID: 1388 RVA: 0x0001C524 File Offset: 0x0001A724
	public unsafe float _vocalsVolume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsVolume);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsVolume)) = value;
		}
	}

	// Token: 0x17000197 RID: 407
	// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001C548 File Offset: 0x0001A748
	// (set) Token: 0x0600056E RID: 1390 RVA: 0x0001C570 File Offset: 0x0001A770
	public unsafe MidiSeqKaraoke.SynchronizationContext synchronizationContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_synchronizationContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_synchronizationContext)) = value;
		}
	}

	// Token: 0x17000198 RID: 408
	// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001C594 File Offset: 0x0001A794
	// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001C5BC File Offset: 0x0001A7BC
	public unsafe MidiSeqKaraoke.SynchronizationContext _synchronizationContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__synchronizationContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__synchronizationContext)) = value;
		}
	}

	// Token: 0x17000199 RID: 409
	// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001C5E0 File Offset: 0x0001A7E0
	// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001C608 File Offset: 0x0001A808
	public unsafe MidiSeqKaraokeScript.UpdateEnum update
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_update);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_update)) = value;
		}
	}

	// Token: 0x1700019A RID: 410
	// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001C62C File Offset: 0x0001A82C
	// (set) Token: 0x06000574 RID: 1396 RVA: 0x0001C654 File Offset: 0x0001A854
	public unsafe MidiSeqKaraokeScript.UpdateEnum _update
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__update);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__update)) = value;
		}
	}

	// Token: 0x1700019B RID: 411
	// (get) Token: 0x06000575 RID: 1397 RVA: 0x0001C678 File Offset: 0x0001A878
	// (set) Token: 0x06000576 RID: 1398 RVA: 0x0001C6A0 File Offset: 0x0001A8A0
	public unsafe bool midiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiOut)) = value;
		}
	}

	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06000577 RID: 1399 RVA: 0x0001C6C4 File Offset: 0x0001A8C4
	// (set) Token: 0x06000578 RID: 1400 RVA: 0x0001C6EC File Offset: 0x0001A8EC
	public unsafe bool _midiOut
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midiOut);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midiOut)) = value;
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06000579 RID: 1401 RVA: 0x0001C710 File Offset: 0x0001A910
	// (set) Token: 0x0600057A RID: 1402 RVA: 0x0001C738 File Offset: 0x0001A938
	public unsafe bool midiThrough
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiThrough);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_midiThrough)) = value;
		}
	}

	// Token: 0x1700019E RID: 414
	// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001C75C File Offset: 0x0001A95C
	// (set) Token: 0x0600057C RID: 1404 RVA: 0x0001C784 File Offset: 0x0001A984
	public unsafe bool _midiThrough
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midiThrough);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__midiThrough)) = value;
		}
	}

	// Token: 0x1700019F RID: 415
	// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001C7A8 File Offset: 0x0001A9A8
	// (set) Token: 0x0600057E RID: 1406 RVA: 0x0001C7D0 File Offset: 0x0001A9D0
	public unsafe bool playOnStart
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_playOnStart);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_playOnStart)) = value;
		}
	}

	// Token: 0x170001A0 RID: 416
	// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001C7F4 File Offset: 0x0001A9F4
	// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001C81C File Offset: 0x0001AA1C
	public unsafe float delay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_delay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_delay)) = value;
		}
	}

	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001C840 File Offset: 0x0001AA40
	// (set) Token: 0x06000582 RID: 1410 RVA: 0x0001C868 File Offset: 0x0001AA68
	public unsafe float playingDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_playingDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_playingDelay)) = value;
		}
	}

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001C88C File Offset: 0x0001AA8C
	// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001C8B4 File Offset: 0x0001AAB4
	public unsafe float _playingDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__playingDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__playingDelay)) = value;
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001C8D8 File Offset: 0x0001AAD8
	// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001C900 File Offset: 0x0001AB00
	public unsafe bool pickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBar)) = value;
		}
	}

	// Token: 0x170001A4 RID: 420
	// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001C924 File Offset: 0x0001AB24
	// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001C94C File Offset: 0x0001AB4C
	public unsafe bool _pickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBar)) = value;
		}
	}

	// Token: 0x170001A5 RID: 421
	// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001C970 File Offset: 0x0001AB70
	// (set) Token: 0x0600058A RID: 1418 RVA: 0x0001C998 File Offset: 0x0001AB98
	public unsafe bool pickUpBarOnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBarOnRepeat);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_pickUpBarOnRepeat)) = value;
		}
	}

	// Token: 0x170001A6 RID: 422
	// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001C9BC File Offset: 0x0001ABBC
	// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001C9E4 File Offset: 0x0001ABE4
	public unsafe bool _pickUpBarOnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBarOnRepeat);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__pickUpBarOnRepeat)) = value;
		}
	}

	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001CA08 File Offset: 0x0001AC08
	// (set) Token: 0x0600058E RID: 1422 RVA: 0x0001CA30 File Offset: 0x0001AC30
	public unsafe float speed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_speed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_speed)) = value;
		}
	}

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001CA54 File Offset: 0x0001AC54
	// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001CA7C File Offset: 0x0001AC7C
	public unsafe float _speed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__speed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__speed)) = value;
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001CAA0 File Offset: 0x0001ACA0
	// (set) Token: 0x06000592 RID: 1426 RVA: 0x0001CAC8 File Offset: 0x0001ACC8
	public unsafe int semitone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_semitone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_semitone)) = value;
		}
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001CAEC File Offset: 0x0001ACEC
	// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001CB14 File Offset: 0x0001AD14
	public unsafe int _semitone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__semitone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__semitone)) = value;
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001CB38 File Offset: 0x0001AD38
	// (set) Token: 0x06000596 RID: 1430 RVA: 0x0001CB60 File Offset: 0x0001AD60
	public unsafe bool metronome
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_metronome);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_metronome)) = value;
		}
	}

	// Token: 0x170001AC RID: 428
	// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001CB84 File Offset: 0x0001AD84
	// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001CBAC File Offset: 0x0001ADAC
	public unsafe bool _metronome
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__metronome);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__metronome)) = value;
		}
	}

	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06000599 RID: 1433 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
	// (set) Token: 0x0600059A RID: 1434 RVA: 0x0001CBF8 File Offset: 0x0001ADF8
	public unsafe float eventsOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_eventsOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_eventsOffset)) = value;
		}
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001CC1C File Offset: 0x0001AE1C
	// (set) Token: 0x0600059C RID: 1436 RVA: 0x0001CC44 File Offset: 0x0001AE44
	public unsafe float _eventsOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__eventsOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__eventsOffset)) = value;
		}
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001CC68 File Offset: 0x0001AE68
	// (set) Token: 0x0600059E RID: 1438 RVA: 0x0001CC90 File Offset: 0x0001AE90
	public unsafe double markerTimeThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_markerTimeThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_markerTimeThreshold)) = value;
		}
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001CCB4 File Offset: 0x0001AEB4
	// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001CCDC File Offset: 0x0001AEDC
	public unsafe double _markerTimeThreshold
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__markerTimeThreshold);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__markerTimeThreshold)) = value;
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001CD00 File Offset: 0x0001AF00
	// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001CD28 File Offset: 0x0001AF28
	public unsafe bool repeatBarSelection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_repeatBarSelection);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_repeatBarSelection)) = value;
		}
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0001CD4C File Offset: 0x0001AF4C
	// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0001CD74 File Offset: 0x0001AF74
	public unsafe bool _repeatBarSelection
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__repeatBarSelection);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__repeatBarSelection)) = value;
		}
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001CD98 File Offset: 0x0001AF98
	// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001CDC0 File Offset: 0x0001AFC0
	public unsafe int startBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_startBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_startBar)) = value;
		}
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001CDE4 File Offset: 0x0001AFE4
	// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001CE0C File Offset: 0x0001B00C
	public unsafe int _startBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__startBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__startBar)) = value;
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001CE30 File Offset: 0x0001B030
	// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001CE58 File Offset: 0x0001B058
	public unsafe int endBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_endBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_endBar)) = value;
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001CE7C File Offset: 0x0001B07C
	// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001CEA4 File Offset: 0x0001B0A4
	public unsafe int _endBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__endBar);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__endBar)) = value;
		}
	}

	// Token: 0x170001B7 RID: 439
	// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001CEC8 File Offset: 0x0001B0C8
	// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001CEF0 File Offset: 0x0001B0F0
	public unsafe bool forceTrackAsChannel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceTrackAsChannel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceTrackAsChannel)) = value;
		}
	}

	// Token: 0x170001B8 RID: 440
	// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001CF14 File Offset: 0x0001B114
	// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001CF3C File Offset: 0x0001B13C
	public unsafe bool _forceTrackAsChannel
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceTrackAsChannel);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceTrackAsChannel)) = value;
		}
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001CF60 File Offset: 0x0001B160
	// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0001CF88 File Offset: 0x0001B188
	public unsafe int field_Public_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_field_Public_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001CFAC File Offset: 0x0001B1AC
	// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001CFD4 File Offset: 0x0001B1D4
	public unsafe int _PPQN
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__PPQN);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__PPQN)) = value;
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001CFF8 File Offset: 0x0001B1F8
	// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001D02C File Offset: 0x0001B22C
	public unsafe IAudioSource _musicInterface
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__musicInterface);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__musicInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001D054 File Offset: 0x0001B254
	// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001D088 File Offset: 0x0001B288
	public unsafe IAudioSource _vocalsInterface
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsInterface);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__vocalsInterface), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001D0B0 File Offset: 0x0001B2B0
	// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001D0E4 File Offset: 0x0001B2E4
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x060005BB RID: 1467 RVA: 0x0001D10C File Offset: 0x0001B30C
	// (set) Token: 0x060005BC RID: 1468 RVA: 0x0001D140 File Offset: 0x0001B340
	public unsafe Action OnInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnInitialized);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnInitialized), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001D168 File Offset: 0x0001B368
	// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001D19C File Offset: 0x0001B39C
	public unsafe Action<MidiSeqKaraoke.WordText> OnWord
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWord);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWord), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001D1C4 File Offset: 0x0001B3C4
	// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001D1F8 File Offset: 0x0001B3F8
	public unsafe Action OnWordFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0001D220 File Offset: 0x0001B420
	// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0001D254 File Offset: 0x0001B454
	public unsafe Action<MidiSeqKaraoke.WordText> OnWordOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0001D27C File Offset: 0x0001B47C
	// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0001D2B0 File Offset: 0x0001B4B0
	public unsafe Action OnWordOffsetFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffsetFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnWordOffsetFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001D2D8 File Offset: 0x0001B4D8
	// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001D30C File Offset: 0x0001B50C
	public unsafe Action<MidiSeqKaraoke.SentenceText> OnSentence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnSentence);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.SentenceText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnSentence), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001D334 File Offset: 0x0001B534
	// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001D368 File Offset: 0x0001B568
	public unsafe Action<MidiSeqKaraoke.MidiText> OnVerse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnVerse);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.MidiText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnVerse), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001D390 File Offset: 0x0001B590
	// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
	public unsafe Action OnFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001D3EC File Offset: 0x0001B5EC
	// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001D420 File Offset: 0x0001B620
	public unsafe Action OnPlay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPlay);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001D448 File Offset: 0x0001B648
	// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001D47C File Offset: 0x0001B67C
	public unsafe Action OnResume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnResume);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnResume), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001D4A4 File Offset: 0x0001B6A4
	// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001D4D8 File Offset: 0x0001B6D8
	public unsafe Action OnStop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnStop);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnStop), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001D500 File Offset: 0x0001B700
	// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001D534 File Offset: 0x0001B734
	public unsafe Action OnPause
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPause);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPause), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001D55C File Offset: 0x0001B75C
	// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001D590 File Offset: 0x0001B790
	public unsafe Action<int> OnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnRepeat);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnRepeat), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001D5B8 File Offset: 0x0001B7B8
	// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001D5EC File Offset: 0x0001B7EC
	public unsafe Action<int> OnPickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickUpBar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickUpBar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001D614 File Offset: 0x0001B814
	// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001D648 File Offset: 0x0001B848
	public unsafe Action<int> OnPickupBarBegin
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarBegin);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarBegin), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001D670 File Offset: 0x0001B870
	// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
	public unsafe Action OnPickupBarEnd
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarEnd);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnPickupBarEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001D6CC File Offset: 0x0001B8CC
	// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001D700 File Offset: 0x0001B900
	public unsafe Action OnMidiLoaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnMidiLoaded);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnMidiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001D728 File Offset: 0x0001B928
	// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001D75C File Offset: 0x0001B95C
	public unsafe Action<float> OnTempoChange
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnTempoChange);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_OnTempoChange), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001D784 File Offset: 0x0001B984
	// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001D7AC File Offset: 0x0001B9AC
	public unsafe int lyricTrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_lyricTrack);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_lyricTrack)) = value;
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001D7D0 File Offset: 0x0001B9D0
	// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0001D7F8 File Offset: 0x0001B9F8
	public unsafe int _lyricTrack
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__lyricTrack);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__lyricTrack)) = value;
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001D81C File Offset: 0x0001BA1C
	// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0001D844 File Offset: 0x0001BA44
	public unsafe float wordTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeOffset)) = value;
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0001D868 File Offset: 0x0001BA68
	// (set) Token: 0x060005E6 RID: 1510 RVA: 0x0001D890 File Offset: 0x0001BA90
	public unsafe float _wordTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeOffset)) = value;
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0001D8B4 File Offset: 0x0001BAB4
	// (set) Token: 0x060005E8 RID: 1512 RVA: 0x0001D8DC File Offset: 0x0001BADC
	public unsafe float wordTimeFinishedOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeFinishedOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_wordTimeFinishedOffset)) = value;
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0001D900 File Offset: 0x0001BB00
	// (set) Token: 0x060005EA RID: 1514 RVA: 0x0001D928 File Offset: 0x0001BB28
	public unsafe float _wordTimeFinishedOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeFinishedOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__wordTimeFinishedOffset)) = value;
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x060005EB RID: 1515 RVA: 0x0001D94C File Offset: 0x0001BB4C
	// (set) Token: 0x060005EC RID: 1516 RVA: 0x0001D974 File Offset: 0x0001BB74
	public unsafe bool forceSentences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentences);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentences)) = value;
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x060005ED RID: 1517 RVA: 0x0001D998 File Offset: 0x0001BB98
	// (set) Token: 0x060005EE RID: 1518 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
	public unsafe bool _forceSentences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentences);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentences)) = value;
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001D9E4 File Offset: 0x0001BBE4
	// (set) Token: 0x060005F0 RID: 1520 RVA: 0x0001DA0C File Offset: 0x0001BC0C
	public unsafe bool forceSentenceNewLine
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentenceNewLine);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceSentenceNewLine)) = value;
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001DA30 File Offset: 0x0001BC30
	// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001DA58 File Offset: 0x0001BC58
	public unsafe bool _forceSentenceNewLine
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentenceNewLine);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceSentenceNewLine)) = value;
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001DA7C File Offset: 0x0001BC7C
	// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001DAA4 File Offset: 0x0001BCA4
	public unsafe bool forceCommaNewLine
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceCommaNewLine);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_forceCommaNewLine)) = value;
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001DAC8 File Offset: 0x0001BCC8
	// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001DAF0 File Offset: 0x0001BCF0
	public unsafe bool _forceCommaNewLine
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceCommaNewLine);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__forceCommaNewLine)) = value;
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x060005F7 RID: 1527 RVA: 0x0001DB14 File Offset: 0x0001BD14
	// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0001DB3C File Offset: 0x0001BD3C
	public unsafe float sentenceTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_sentenceTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_sentenceTimeOffset)) = value;
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001DB60 File Offset: 0x0001BD60
	// (set) Token: 0x060005FA RID: 1530 RVA: 0x0001DB88 File Offset: 0x0001BD88
	public unsafe float _sentenceTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__sentenceTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__sentenceTimeOffset)) = value;
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001DBAC File Offset: 0x0001BDAC
	// (set) Token: 0x060005FC RID: 1532 RVA: 0x0001DBD4 File Offset: 0x0001BDD4
	public unsafe float versetTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_versetTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr_versetTimeOffset)) = value;
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x060005FD RID: 1533 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
	// (set) Token: 0x060005FE RID: 1534 RVA: 0x0001DC20 File Offset: 0x0001BE20
	public unsafe float _versetTimeOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__versetTimeOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript.NativeFieldInfoPtr__versetTimeOffset)) = value;
		}
	}

	// Token: 0x0400036B RID: 875
	private static readonly IntPtr NativeFieldInfoPtr_singleton;

	// Token: 0x0400036C RID: 876
	private static readonly IntPtr NativeFieldInfoPtr_id;

	// Token: 0x0400036D RID: 877
	private static readonly IntPtr NativeFieldInfoPtr__midi;

	// Token: 0x0400036E RID: 878
	private static readonly IntPtr NativeFieldInfoPtr_midiFileTextAsset;

	// Token: 0x0400036F RID: 879
	private static readonly IntPtr NativeFieldInfoPtr_music;

	// Token: 0x04000370 RID: 880
	private static readonly IntPtr NativeFieldInfoPtr__music;

	// Token: 0x04000371 RID: 881
	private static readonly IntPtr NativeFieldInfoPtr_musicInterface;

	// Token: 0x04000372 RID: 882
	private static readonly IntPtr NativeFieldInfoPtr_musicClip;

	// Token: 0x04000373 RID: 883
	private static readonly IntPtr NativeFieldInfoPtr_musicClipId;

	// Token: 0x04000374 RID: 884
	private static readonly IntPtr NativeFieldInfoPtr_musicVolume;

	// Token: 0x04000375 RID: 885
	private static readonly IntPtr NativeFieldInfoPtr__musicVolume;

	// Token: 0x04000376 RID: 886
	private static readonly IntPtr NativeFieldInfoPtr_vocals;

	// Token: 0x04000377 RID: 887
	private static readonly IntPtr NativeFieldInfoPtr__vocals;

	// Token: 0x04000378 RID: 888
	private static readonly IntPtr NativeFieldInfoPtr_vocalsInterface;

	// Token: 0x04000379 RID: 889
	private static readonly IntPtr NativeFieldInfoPtr_vocalsClip;

	// Token: 0x0400037A RID: 890
	private static readonly IntPtr NativeFieldInfoPtr_vocalsClipId;

	// Token: 0x0400037B RID: 891
	private static readonly IntPtr NativeFieldInfoPtr_vocalsVolume;

	// Token: 0x0400037C RID: 892
	private static readonly IntPtr NativeFieldInfoPtr__vocalsVolume;

	// Token: 0x0400037D RID: 893
	private static readonly IntPtr NativeFieldInfoPtr_synchronizationContext;

	// Token: 0x0400037E RID: 894
	private static readonly IntPtr NativeFieldInfoPtr__synchronizationContext;

	// Token: 0x0400037F RID: 895
	private static readonly IntPtr NativeFieldInfoPtr_update;

	// Token: 0x04000380 RID: 896
	private static readonly IntPtr NativeFieldInfoPtr__update;

	// Token: 0x04000381 RID: 897
	private static readonly IntPtr NativeFieldInfoPtr_midiOut;

	// Token: 0x04000382 RID: 898
	private static readonly IntPtr NativeFieldInfoPtr__midiOut;

	// Token: 0x04000383 RID: 899
	private static readonly IntPtr NativeFieldInfoPtr_midiThrough;

	// Token: 0x04000384 RID: 900
	private static readonly IntPtr NativeFieldInfoPtr__midiThrough;

	// Token: 0x04000385 RID: 901
	private static readonly IntPtr NativeFieldInfoPtr_playOnStart;

	// Token: 0x04000386 RID: 902
	private static readonly IntPtr NativeFieldInfoPtr_delay;

	// Token: 0x04000387 RID: 903
	private static readonly IntPtr NativeFieldInfoPtr_playingDelay;

	// Token: 0x04000388 RID: 904
	private static readonly IntPtr NativeFieldInfoPtr__playingDelay;

	// Token: 0x04000389 RID: 905
	private static readonly IntPtr NativeFieldInfoPtr_pickUpBar;

	// Token: 0x0400038A RID: 906
	private static readonly IntPtr NativeFieldInfoPtr__pickUpBar;

	// Token: 0x0400038B RID: 907
	private static readonly IntPtr NativeFieldInfoPtr_pickUpBarOnRepeat;

	// Token: 0x0400038C RID: 908
	private static readonly IntPtr NativeFieldInfoPtr__pickUpBarOnRepeat;

	// Token: 0x0400038D RID: 909
	private static readonly IntPtr NativeFieldInfoPtr_speed;

	// Token: 0x0400038E RID: 910
	private static readonly IntPtr NativeFieldInfoPtr__speed;

	// Token: 0x0400038F RID: 911
	private static readonly IntPtr NativeFieldInfoPtr_semitone;

	// Token: 0x04000390 RID: 912
	private static readonly IntPtr NativeFieldInfoPtr__semitone;

	// Token: 0x04000391 RID: 913
	private static readonly IntPtr NativeFieldInfoPtr_metronome;

	// Token: 0x04000392 RID: 914
	private static readonly IntPtr NativeFieldInfoPtr__metronome;

	// Token: 0x04000393 RID: 915
	private static readonly IntPtr NativeFieldInfoPtr_eventsOffset;

	// Token: 0x04000394 RID: 916
	private static readonly IntPtr NativeFieldInfoPtr__eventsOffset;

	// Token: 0x04000395 RID: 917
	private static readonly IntPtr NativeFieldInfoPtr_markerTimeThreshold;

	// Token: 0x04000396 RID: 918
	private static readonly IntPtr NativeFieldInfoPtr__markerTimeThreshold;

	// Token: 0x04000397 RID: 919
	private static readonly IntPtr NativeFieldInfoPtr_repeatBarSelection;

	// Token: 0x04000398 RID: 920
	private static readonly IntPtr NativeFieldInfoPtr__repeatBarSelection;

	// Token: 0x04000399 RID: 921
	private static readonly IntPtr NativeFieldInfoPtr_startBar;

	// Token: 0x0400039A RID: 922
	private static readonly IntPtr NativeFieldInfoPtr__startBar;

	// Token: 0x0400039B RID: 923
	private static readonly IntPtr NativeFieldInfoPtr_endBar;

	// Token: 0x0400039C RID: 924
	private static readonly IntPtr NativeFieldInfoPtr__endBar;

	// Token: 0x0400039D RID: 925
	private static readonly IntPtr NativeFieldInfoPtr_forceTrackAsChannel;

	// Token: 0x0400039E RID: 926
	private static readonly IntPtr NativeFieldInfoPtr__forceTrackAsChannel;

	// Token: 0x0400039F RID: 927
	private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

	// Token: 0x040003A0 RID: 928
	private static readonly IntPtr NativeFieldInfoPtr__PPQN;

	// Token: 0x040003A1 RID: 929
	private static readonly IntPtr NativeFieldInfoPtr__musicInterface;

	// Token: 0x040003A2 RID: 930
	private static readonly IntPtr NativeFieldInfoPtr__vocalsInterface;

	// Token: 0x040003A3 RID: 931
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x040003A4 RID: 932
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x040003A5 RID: 933
	private static readonly IntPtr NativeFieldInfoPtr_OnWord;

	// Token: 0x040003A6 RID: 934
	private static readonly IntPtr NativeFieldInfoPtr_OnWordFinished;

	// Token: 0x040003A7 RID: 935
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffset;

	// Token: 0x040003A8 RID: 936
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffsetFinished;

	// Token: 0x040003A9 RID: 937
	private static readonly IntPtr NativeFieldInfoPtr_OnSentence;

	// Token: 0x040003AA RID: 938
	private static readonly IntPtr NativeFieldInfoPtr_OnVerse;

	// Token: 0x040003AB RID: 939
	private static readonly IntPtr NativeFieldInfoPtr_OnFinished;

	// Token: 0x040003AC RID: 940
	private static readonly IntPtr NativeFieldInfoPtr_OnPlay;

	// Token: 0x040003AD RID: 941
	private static readonly IntPtr NativeFieldInfoPtr_OnResume;

	// Token: 0x040003AE RID: 942
	private static readonly IntPtr NativeFieldInfoPtr_OnStop;

	// Token: 0x040003AF RID: 943
	private static readonly IntPtr NativeFieldInfoPtr_OnPause;

	// Token: 0x040003B0 RID: 944
	private static readonly IntPtr NativeFieldInfoPtr_OnRepeat;

	// Token: 0x040003B1 RID: 945
	private static readonly IntPtr NativeFieldInfoPtr_OnPickUpBar;

	// Token: 0x040003B2 RID: 946
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarBegin;

	// Token: 0x040003B3 RID: 947
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarEnd;

	// Token: 0x040003B4 RID: 948
	private static readonly IntPtr NativeFieldInfoPtr_OnMidiLoaded;

	// Token: 0x040003B5 RID: 949
	private static readonly IntPtr NativeFieldInfoPtr_OnTempoChange;

	// Token: 0x040003B6 RID: 950
	private static readonly IntPtr NativeFieldInfoPtr_lyricTrack;

	// Token: 0x040003B7 RID: 951
	private static readonly IntPtr NativeFieldInfoPtr__lyricTrack;

	// Token: 0x040003B8 RID: 952
	private static readonly IntPtr NativeFieldInfoPtr_wordTimeOffset;

	// Token: 0x040003B9 RID: 953
	private static readonly IntPtr NativeFieldInfoPtr__wordTimeOffset;

	// Token: 0x040003BA RID: 954
	private static readonly IntPtr NativeFieldInfoPtr_wordTimeFinishedOffset;

	// Token: 0x040003BB RID: 955
	private static readonly IntPtr NativeFieldInfoPtr__wordTimeFinishedOffset;

	// Token: 0x040003BC RID: 956
	private static readonly IntPtr NativeFieldInfoPtr_forceSentences;

	// Token: 0x040003BD RID: 957
	private static readonly IntPtr NativeFieldInfoPtr__forceSentences;

	// Token: 0x040003BE RID: 958
	private static readonly IntPtr NativeFieldInfoPtr_forceSentenceNewLine;

	// Token: 0x040003BF RID: 959
	private static readonly IntPtr NativeFieldInfoPtr__forceSentenceNewLine;

	// Token: 0x040003C0 RID: 960
	private static readonly IntPtr NativeFieldInfoPtr_forceCommaNewLine;

	// Token: 0x040003C1 RID: 961
	private static readonly IntPtr NativeFieldInfoPtr__forceCommaNewLine;

	// Token: 0x040003C2 RID: 962
	private static readonly IntPtr NativeFieldInfoPtr_sentenceTimeOffset;

	// Token: 0x040003C3 RID: 963
	private static readonly IntPtr NativeFieldInfoPtr__sentenceTimeOffset;

	// Token: 0x040003C4 RID: 964
	private static readonly IntPtr NativeFieldInfoPtr_versetTimeOffset;

	// Token: 0x040003C5 RID: 965
	private static readonly IntPtr NativeFieldInfoPtr__versetTimeOffset;

	// Token: 0x040003C6 RID: 966
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x040003C7 RID: 967
	private static readonly IntPtr NativeMethodInfoPtr_get_Midi_Public_get_MidiSeqKaraoke_0;

	// Token: 0x040003C8 RID: 968
	private static readonly IntPtr NativeMethodInfoPtr_set_Midi_Private_set_Void_MidiSeqKaraoke_0;

	// Token: 0x040003C9 RID: 969
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0;

	// Token: 0x040003CA RID: 970
	private static readonly IntPtr NativeMethodInfoPtr_get_ticks_Public_get_Double_0;

	// Token: 0x040003CB RID: 971
	private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Double_0;

	// Token: 0x040003CC RID: 972
	private static readonly IntPtr NativeMethodInfoPtr_get_timeString_Public_get_String_0;

	// Token: 0x040003CD RID: 973
	private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_get_Double_0;

	// Token: 0x040003CE RID: 974
	private static readonly IntPtr NativeMethodInfoPtr_get_durationString_Public_get_String_0;

	// Token: 0x040003CF RID: 975
	private static readonly IntPtr NativeMethodInfoPtr_get_beat_Public_get_Int32_0;

	// Token: 0x040003D0 RID: 976
	private static readonly IntPtr NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0;

	// Token: 0x040003D1 RID: 977
	private static readonly IntPtr NativeMethodInfoPtr_get_bar_Public_get_Int32_0;

	// Token: 0x040003D2 RID: 978
	private static readonly IntPtr NativeMethodInfoPtr_get_barCount_Public_get_Int32_0;

	// Token: 0x040003D3 RID: 979
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0;

	// Token: 0x040003D4 RID: 980
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0;

	// Token: 0x040003D5 RID: 981
	private static readonly IntPtr NativeMethodInfoPtr_get_PPQNMinValue_Public_get_Int32_0;

	// Token: 0x040003D6 RID: 982
	private static readonly IntPtr NativeMethodInfoPtr_get_tempo_Public_get_Single_0;

	// Token: 0x040003D7 RID: 983
	private static readonly IntPtr NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0;

	// Token: 0x040003D8 RID: 984
	private static readonly IntPtr NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0;

	// Token: 0x040003D9 RID: 985
	private static readonly IntPtr NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0;

	// Token: 0x040003DA RID: 986
	private static readonly IntPtr NativeMethodInfoPtr_get_bars_Public_get_List_1_Bar_0;

	// Token: 0x040003DB RID: 987
	private static readonly IntPtr NativeMethodInfoPtr_get_initialized_Private_get_Boolean_0;

	// Token: 0x040003DC RID: 988
	private static readonly IntPtr NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0;

	// Token: 0x040003DD RID: 989
	private static readonly IntPtr NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0;

	// Token: 0x040003DE RID: 990
	private static readonly IntPtr NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x040003DF RID: 991
	private static readonly IntPtr NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x040003E0 RID: 992
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040003E1 RID: 993
	private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

	// Token: 0x040003E2 RID: 994
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x040003E3 RID: 995
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x040003E4 RID: 996
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0;

	// Token: 0x040003E5 RID: 997
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_0;

	// Token: 0x040003E6 RID: 998
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0;

	// Token: 0x040003E7 RID: 999
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0;

	// Token: 0x040003E8 RID: 1000
	private static readonly IntPtr NativeMethodInfoPtr_SetVocals_Public_Void_Boolean_0;

	// Token: 0x040003E9 RID: 1001
	private static readonly IntPtr NativeMethodInfoPtr_SetMusic_Public_Void_Boolean_0;

	// Token: 0x040003EA RID: 1002
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

	// Token: 0x040003EB RID: 1003
	private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0;

	// Token: 0x040003EC RID: 1004
	private static readonly IntPtr NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0;

	// Token: 0x040003ED RID: 1005
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0;

	// Token: 0x040003EE RID: 1006
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0;

	// Token: 0x040003EF RID: 1007
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0;

	// Token: 0x040003F0 RID: 1008
	private static readonly IntPtr NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0;

	// Token: 0x040003F1 RID: 1009
	private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0;

	// Token: 0x040003F2 RID: 1010
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x040003F3 RID: 1011
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x040003F4 RID: 1012
	private static readonly IntPtr NativeMethodInfoPtr_ShortMessageEventHandler_Private_Void_Int32_Int32_Int32_Int32_0;

	// Token: 0x040003F5 RID: 1013
	private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040003F6 RID: 1014
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040003F7 RID: 1015
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x040003F8 RID: 1016
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x040003F9 RID: 1017
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040003FA RID: 1018
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040003FB RID: 1019
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x040003FC RID: 1020
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x040003FD RID: 1021
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040003FE RID: 1022
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040003FF RID: 1023
	private static readonly IntPtr NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0;

	// Token: 0x04000400 RID: 1024
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0;

	// Token: 0x04000401 RID: 1025
	private static readonly IntPtr NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0;

	// Token: 0x04000402 RID: 1026
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0;

	// Token: 0x04000403 RID: 1027
	private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000404 RID: 1028
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000405 RID: 1029
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000406 RID: 1030
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000407 RID: 1031
	private static readonly IntPtr NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000408 RID: 1032
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000409 RID: 1033
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x0400040A RID: 1034
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x0400040B RID: 1035
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x0400040C RID: 1036
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x0400040D RID: 1037
	private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x0400040E RID: 1038
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x0400040F RID: 1039
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x04000410 RID: 1040
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x04000411 RID: 1041
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x04000412 RID: 1042
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x04000413 RID: 1043
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000414 RID: 1044
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000415 RID: 1045
	private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x04000416 RID: 1046
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x04000417 RID: 1047
	private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0;

	// Token: 0x04000418 RID: 1048
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0;

	// Token: 0x04000419 RID: 1049
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnInitializedCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x0400041A RID: 1050
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordCallback_Private_Virtual_Final_New_Void_WordText_0;

	// Token: 0x0400041B RID: 1051
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordFinishedCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x0400041C RID: 1052
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetCallback_Private_Virtual_Final_New_Void_WordText_0;

	// Token: 0x0400041D RID: 1053
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnWordOffsetFinishedCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x0400041E RID: 1054
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnSentenceCallback_Private_Virtual_Final_New_Void_SentenceText_0;

	// Token: 0x0400041F RID: 1055
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnVerseCallback_Private_Virtual_Final_New_Void_MidiText_0;

	// Token: 0x04000420 RID: 1056
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnFinishedCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000421 RID: 1057
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPlayCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000422 RID: 1058
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnContinueCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000423 RID: 1059
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnStopCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000424 RID: 1060
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPauseCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000425 RID: 1061
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnRepeatCallback_Private_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000426 RID: 1062
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickUpBarCallback_Private_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000427 RID: 1063
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarBeginCallback_Private_Virtual_Final_New_Void_Int32_0;

	// Token: 0x04000428 RID: 1064
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnPickupBarEndCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x04000429 RID: 1065
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnMidiLoadedCallback_Private_Virtual_Final_New_Void_0;

	// Token: 0x0400042A RID: 1066
	private static readonly IntPtr NativeMethodInfoPtr_MidiSeqKaraoke_IMidiSeqKaraokeCallbacks_OnTempoChangeCallback_Private_Virtual_Final_New_Void_Single_0;

	// Token: 0x0400042B RID: 1067
	private static readonly IntPtr NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0;

	// Token: 0x0400042C RID: 1068
	private static readonly IntPtr NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0;

	// Token: 0x0400042D RID: 1069
	private static readonly IntPtr NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0;

	// Token: 0x0400042E RID: 1070
	private static readonly IntPtr NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0;

	// Token: 0x0400042F RID: 1071
	private static readonly IntPtr NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0;

	// Token: 0x04000430 RID: 1072
	private static readonly IntPtr NativeMethodInfoPtr_get_versePos_Public_get_Int32_0;

	// Token: 0x04000431 RID: 1073
	private static readonly IntPtr NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0;

	// Token: 0x04000432 RID: 1074
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000433 RID: 1075
	private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

	// Token: 0x04000434 RID: 1076
	private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

	// Token: 0x04000435 RID: 1077
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000436 RID: 1078
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__110_1_Private_Void_0;

	// Token: 0x04000437 RID: 1079
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__110_2_Private_Void_0;

	// Token: 0x02000030 RID: 48
	public enum UpdateEnum
	{
		// Token: 0x04000439 RID: 1081
		Update,
		// Token: 0x0400043A RID: 1082
		LateUpdate,
		// Token: 0x0400043B RID: 1083
		FixedUpdate,
		// Token: 0x0400043C RID: 1084
		Thread
	}

	// Token: 0x02000031 RID: 49
	[ObfuscatedName("MidiSeqKaraokeScript/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001DC44 File Offset: 0x0001BE44
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001DC90 File Offset: 0x0001BE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945236, XrefRangeEnd = 945240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Start_b__110_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__110_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001DCE0 File Offset: 0x0001BEE0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
			MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
			MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__110_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__110_0");
			MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100663984);
			MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__110_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100663985);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0001DD5C File Offset: 0x0001BF5C
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0001DD87 File Offset: 0x0001BF87
		public unsafe static MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0001DDC7 File Offset: 0x0001BFC7
		public unsafe static Func<bool> __9__110_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__110_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraokeScript.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__110_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeFieldInfoPtr___9__110_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__110_0_Internal_Boolean_0;
	}

	// Token: 0x02000032 RID: 50
	[ObfuscatedName("MidiSeqKaraokeScript/<Start>d__110")]
	public sealed class _Start_d__110 : global::Il2CppSystem.Object
	{
		// Token: 0x06000607 RID: 1543 RVA: 0x0001DDDC File Offset: 0x0001BFDC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__110(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001DE3C File Offset: 0x0001C03C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001DE80 File Offset: 0x0001C080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945240, XrefRangeEnd = 945269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001DED0 File Offset: 0x0001C0D0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001DF28 File Offset: 0x0001C128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 945269, XrefRangeEnd = 945275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001DF6C File Offset: 0x0001C16C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0001DFC4 File Offset: 0x0001C1C4
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__110()
		{
			Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraokeScript>.NativeClassPtr, "<Start>d__110");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr);
			MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, "<>1__state");
			MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, "<>2__current");
			MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeScript_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, "<>4__this");
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663986);
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663987);
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663988);
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663989);
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663990);
			MidiSeqKaraokeScript._Start_d__110.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeScript._Start_d__110>.NativeClassPtr, 100663991);
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000024BB File Offset: 0x000006BB
		public _Start_d__110(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001E0A4 File Offset: 0x0001C2A4
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001E124 File Offset: 0x0001C324
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001E14C File Offset: 0x0001C34C
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001E180 File Offset: 0x0001C380
		public unsafe MidiSeqKaraokeScript field_Public_MidiSeqKaraokeScript_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeScript_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraokeScript._Start_d__110.NativeFieldInfoPtr_field_Public_MidiSeqKaraokeScript_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiSeqKaraokeScript_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
