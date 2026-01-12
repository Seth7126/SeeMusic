using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x020001C6 RID: 454
	public class MidiFileWriter2 : Object
	{
		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060050C5 RID: 20677 RVA: 0x001B9594 File Offset: 0x001B7794
		public unsafe int Bpm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186260, XrefRangeEnd = 186266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_Bpm_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060050C6 RID: 20678 RVA: 0x001B95E4 File Offset: 0x001B77E4
		public unsafe int MPTK_MicrosecondsPerQuaterNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_MicrosecondsPerQuaterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x001B9634 File Offset: 0x001B7834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186266, XrefRangeEnd = 186272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_GetMicrosecondsPerQuaterNote(int bpm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bpm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_GetMicrosecondsPerQuaterNote_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x001B9688 File Offset: 0x001B7888
		[CallerCount(0)]
		public unsafe static int MPTK_BPM2MPQN(int bpm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bpm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050C9 RID: 20681 RVA: 0x001B96DC File Offset: 0x001B78DC
		[CallerCount(0)]
		public unsafe static int MPTK_MPQN2BPM(int microsecondsPerQuaterNote)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microsecondsPerQuaterNote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x001B9730 File Offset: 0x001B7930
		public unsafe double MPTK_Tempo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060050CB RID: 20683 RVA: 0x001B9780 File Offset: 0x001B7980
		public unsafe float MPTK_PulseLenght
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050CC RID: 20684 RVA: 0x001B97D0 File Offset: 0x001B79D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 186273, RefRangeEnd = 186275, XrefRangeStart = 186272, XrefRangeEnd = 186273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long MPTK_ConvertTickToMilli(long tick)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tick;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_ConvertTickToMilli_Public_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x001B9834 File Offset: 0x001B7A34
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 186279, RefRangeEnd = 186291, XrefRangeStart = 186275, XrefRangeEnd = 186279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long MPTK_ConvertMilliToTick(float time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_ConvertMilliToTick_Public_Int64_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060050CE RID: 20686 RVA: 0x001B9898 File Offset: 0x001B7A98
		public unsafe int MPTK_TrackCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186291, XrefRangeEnd = 186294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060050CF RID: 20687 RVA: 0x001B98E8 File Offset: 0x001B7AE8
		public unsafe MPTKEvent MPTK_LastEvent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186294, XrefRangeEnd = 186298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_LastEvent_Public_get_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr3) : null;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x060050D0 RID: 20688 RVA: 0x001B9940 File Offset: 0x001B7B40
		public unsafe int MPTK_CountEvent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186298, XrefRangeEnd = 186299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_CountEvent_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050D1 RID: 20689 RVA: 0x001B9990 File Offset: 0x001B7B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186299, XrefRangeEnd = 186314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFileWriter2(int deltaTicksPerQuarterNote = 240, int midiFileType = 1, int bpm = 120)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deltaTicksPerQuarterNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref midiFileType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bpm;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050D2 RID: 20690 RVA: 0x001B9A14 File Offset: 0x001B7C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186314, XrefRangeEnd = 186319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050D3 RID: 20691 RVA: 0x001B9A58 File Offset: 0x001B7C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186319, XrefRangeEnd = 186331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_CreateTempoMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTempoMap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050D4 RID: 20692 RVA: 0x001B9A9C File Offset: 0x001B7C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186331, XrefRangeEnd = 186547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_ImportFromEventsList(List<MPTKEvent> midiEventsToInsert, int deltaTicksPerQuarterNote, long position = -1L, string name = null, bool logDebug = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEventsToInsert);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTicksPerQuarterNote;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logDebug;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_ImportFromEventsList_Public_Boolean_List_1_MPTKEvent_Int32_Int64_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050D5 RID: 20693 RVA: 0x001B9B54 File Offset: 0x001B7D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186547, XrefRangeEnd = 186553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_LoadFromMPTK()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromMPTK_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050D6 RID: 20694 RVA: 0x001B9BA4 File Offset: 0x001B7DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186553, XrefRangeEnd = 186563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_LoadFromFile(string filename)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromFile_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050D7 RID: 20695 RVA: 0x001B9C0C File Offset: 0x001B7E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186563, XrefRangeEnd = 186610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_LoadFromMidiDB(int indexMidiDb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref indexMidiDb;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromMidiDB_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050D8 RID: 20696 RVA: 0x001B9C70 File Offset: 0x001B7E70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186625, RefRangeEnd = 186626, XrefRangeStart = 186610, XrefRangeEnd = 186625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<long, MPTKStat> MPTK_CreateTracksStat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTracksStat_Public_Dictionary_2_Int64_MPTKStat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<long, MPTKStat>>(intPtr3) : null;
		}

		// Token: 0x060050D9 RID: 20697 RVA: 0x001B9CC8 File Offset: 0x001B7EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186650, RefRangeEnd = 186651, XrefRangeStart = 186626, XrefRangeEnd = 186650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateStatTrack(MPTKEvent midiEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_UpdateStatTrack_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050DA RID: 20698 RVA: 0x001B9D24 File Offset: 0x001B7F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186651, XrefRangeEnd = 186657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_CreateTrack(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTrack_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050DB RID: 20699 RVA: 0x001B9D78 File Offset: 0x001B7F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186657, XrefRangeEnd = 186663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_EndTrack(int trackNumber)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_EndTrack_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050DC RID: 20700 RVA: 0x001B9DCC File Offset: 0x001B7FCC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 186670, RefRangeEnd = 186681, XrefRangeStart = 186663, XrefRangeEnd = 186670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddRawEvent(MPTKEvent mptkEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddRawEvent_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050DD RID: 20701 RVA: 0x001B9E28 File Offset: 0x001B8028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186681, XrefRangeEnd = 186689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddNoteMilli(int track, float timeToPlay, int channel, int note, int velocity, float duration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddNoteMilli_Public_Void_Int32_Single_Int32_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050DE RID: 20702 RVA: 0x001B9EDC File Offset: 0x001B80DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 186704, RefRangeEnd = 186707, XrefRangeStart = 186689, XrefRangeEnd = 186704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddNote(int track, long tick, int channel, int note, int velocity, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddNote_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050DF RID: 20703 RVA: 0x001B9F90 File Offset: 0x001B8190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186707, XrefRangeEnd = 186715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddSilenceMilli(int track, float timeToPlay, int channel, float duration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddSilenceMilli_Public_Void_Int32_Single_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E0 RID: 20704 RVA: 0x001BA020 File Offset: 0x001B8220
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186724, RefRangeEnd = 186725, XrefRangeStart = 186715, XrefRangeEnd = 186724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddSilence(int track, long tick, int channel, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddSilence_Public_Void_Int32_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E1 RID: 20705 RVA: 0x001BA0B0 File Offset: 0x001B82B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186725, XrefRangeEnd = 186731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddOffMilli(int track, float timeToPlay, int channel, int note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddOffMilli_Public_Void_Int32_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E2 RID: 20706 RVA: 0x001BA140 File Offset: 0x001B8340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186773, RefRangeEnd = 186774, XrefRangeStart = 186731, XrefRangeEnd = 186773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddOff(int track, long tick, int channel, int note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddOff_Public_Void_Int32_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E3 RID: 20707 RVA: 0x001BA1D0 File Offset: 0x001B83D0
		[CallerCount(0)]
		public unsafe void CalculateLastTick(MPTKEvent midiEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_CalculateLastTick_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050E4 RID: 20708 RVA: 0x001BA22C File Offset: 0x001B842C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186774, XrefRangeEnd = 186795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChordFromRange(int track, long tick, int channel, MPTKRangeLib range, MPTKChordBuilder chord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(range);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chord);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChordFromRange_Public_Void_Int32_Int64_Int32_MPTKRangeLib_MPTKChordBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E5 RID: 20709 RVA: 0x001BA2D8 File Offset: 0x001B84D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186795, XrefRangeEnd = 186816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChordFromLib(int track, long tick, int channel, MPTKChordName chordName, MPTKChordBuilder chord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chordName;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chord);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChordFromLib_Public_Void_Int32_Int64_Int32_MPTKChordName_MPTKChordBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E6 RID: 20710 RVA: 0x001BA380 File Offset: 0x001B8580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186816, XrefRangeEnd = 186822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChangePresetMilli(int track, float timeToPlay, int channel, int preset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChangePresetMilli_Public_Void_Int32_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x001BA410 File Offset: 0x001B8610
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186831, RefRangeEnd = 186832, XrefRangeStart = 186822, XrefRangeEnd = 186831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChangePreset(int track, long tick, int channel, int preset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChangePreset_Public_Void_Int32_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x001BA4A0 File Offset: 0x001B86A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186832, XrefRangeEnd = 186838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChannelAfterTouchMilli(int track, float timeToPlay, int channel, int afterTouchPressure)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref afterTouchPressure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChannelAfterTouchMilli_Public_Void_Int32_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x001BA530 File Offset: 0x001B8730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186847, RefRangeEnd = 186848, XrefRangeStart = 186838, XrefRangeEnd = 186847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddChannelAfterTouch(int track, long tick, int channel, int afterTouchPressure)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref afterTouchPressure;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChannelAfterTouch_Public_Void_Int32_Int64_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x001BA5C0 File Offset: 0x001B87C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186848, XrefRangeEnd = 186854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddControlChangeMilli(int track, float timeToPlay, int channel, MPTKController controller, int controllerValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controller;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controllerValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddControlChangeMilli_Public_Void_Int32_Single_Int32_MPTKController_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x001BA660 File Offset: 0x001B8860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186863, RefRangeEnd = 186864, XrefRangeStart = 186854, XrefRangeEnd = 186863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddControlChange(int track, long tick, int channel, MPTKController controller, int controllerValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controller;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref controllerValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddControlChange_Public_Void_Int32_Int64_Int32_MPTKController_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x001BA700 File Offset: 0x001B8900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186864, XrefRangeEnd = 186870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddPitchWheelChangeMilli(int track, float timeToPlay, int channel, float pitchWheel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pitchWheel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddPitchWheelChangeMilli_Public_Void_Int32_Single_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x001BA790 File Offset: 0x001B8990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186880, RefRangeEnd = 186881, XrefRangeStart = 186870, XrefRangeEnd = 186880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddPitchWheelChange(int track, long tick, int channel, float pitchWheel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pitchWheel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddPitchWheelChange_Public_Void_Int32_Int64_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EE RID: 20718 RVA: 0x001BA820 File Offset: 0x001B8A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186881, XrefRangeEnd = 186899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddBPMChange(int track, long tick, int bpm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bpm;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddBPMChange_Public_Void_Int32_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050EF RID: 20719 RVA: 0x001BA89C File Offset: 0x001B8A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186899, XrefRangeEnd = 186916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddTempoChange(int track, long tick, int microsecondsPerQuarterNote)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref microsecondsPerQuarterNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTempoChange_Public_Void_Int32_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F0 RID: 20720 RVA: 0x001BA918 File Offset: 0x001B8B18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 186949, RefRangeEnd = 186952, XrefRangeStart = 186916, XrefRangeEnd = 186949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToTempoMap(int track, long tick, int microsecondsPerQuarterNote)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref microsecondsPerQuarterNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_AddToTempoMap_Private_Void_Int32_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x001BA994 File Offset: 0x001B8B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186952, XrefRangeEnd = 186961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddTimeSignature(int track, long tick, int numerator = 4, int denominator = 4, int ticksInMetronomeClick = 24, int no32ndNotesInQuarterNote = 32)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numerator;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denominator;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ticksInMetronomeClick;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref no32ndNotesInQuarterNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTimeSignature_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F2 RID: 20722 RVA: 0x001BAA48 File Offset: 0x001B8C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186961, XrefRangeEnd = 186967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddTextMilli(int track, float timeToPlay, MPTKMeta typeMeta, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeToPlay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeMeta;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTextMilli_Public_Void_Int32_Single_MPTKMeta_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x001BAADC File Offset: 0x001B8CDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 186977, RefRangeEnd = 186978, XrefRangeStart = 186967, XrefRangeEnd = 186977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_AddText(int track, long tick, MPTKMeta typeMeta, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tick;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeMeta;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddText_Public_Void_Int32_Int64_MPTKMeta_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x001BAB70 File Offset: 0x001B8D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186978, XrefRangeEnd = 186987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_DeleteChannel(int channel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_DeleteChannel_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x001BABC4 File Offset: 0x001B8DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186987, XrefRangeEnd = 186996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_DeleteTrack(int track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_DeleteTrack_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x001BAC18 File Offset: 0x001B8E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186996, XrefRangeEnd = 187029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StableSortEvents(bool logPerf = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref logPerf;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_StableSortEvents_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x001BAC6C File Offset: 0x001B8E6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 187043, RefRangeEnd = 187044, XrefRangeStart = 187029, XrefRangeEnd = 187043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_WriteToFile(string filename)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_WriteToFile_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x001BACD4 File Offset: 0x001B8ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187044, XrefRangeEnd = 187096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_WriteToMidiDB(string filename)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_WriteToMidiDB_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x001BAD3C File Offset: 0x001B8F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 187242, RefRangeEnd = 187244, XrefRangeStart = 187096, XrefRangeEnd = 187242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectPublicObBMUIGJNBUIBoIEInLOUnique MPTK_BuildNAudioMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_BuildNAudioMidi_Public_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicObBMUIGJNBUIBoIEInLOUnique>(intPtr3) : null;
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x001BAD94 File Offset: 0x001B8F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187244, XrefRangeEnd = 187394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Debug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_Debug_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050FB RID: 20731 RVA: 0x001BADE4 File Offset: 0x001B8FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187394, XrefRangeEnd = 187473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_DebugRaw()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_MPTK_DebugRaw_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050FC RID: 20732 RVA: 0x001BAE34 File Offset: 0x001B9034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187473, XrefRangeEnd = 187482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Test(string source, string target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr_Test_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x001BAEA4 File Offset: 0x001B90A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 187482, XrefRangeEnd = 187483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _MPTK_CreateTempoMap_b__30_0(MPTKEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.NativeMethodInfoPtr__MPTK_CreateTempoMap_b__30_0_Private_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x001BAF00 File Offset: 0x001B9100
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFileWriter2()
		{
			Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiFileWriter2");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr);
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_DeltaTicksPerQuarterNote");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_NumberBeatsMeasure");
			MidiFileWriter2.NativeFieldInfoPtr__bpm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "_bpm");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_TempoMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_TempoMap");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiFileType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_MidiFileType");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_MidiName");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_MidiEvents");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_TickLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_TickLast");
			MidiFileWriter2.NativeFieldInfoPtr_MPTK_TrackStat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "MPTK_TrackStat");
			MidiFileWriter2.NativeMethodInfoPtr_get_Bpm_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676573);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_MicrosecondsPerQuaterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676574);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_GetMicrosecondsPerQuaterNote_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676575);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676576);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676577);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676578);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676579);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_ConvertTickToMilli_Public_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676580);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_ConvertMilliToTick_Public_Int64_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676581);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676582);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_LastEvent_Public_get_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676583);
			MidiFileWriter2.NativeMethodInfoPtr_get_MPTK_CountEvent_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676584);
			MidiFileWriter2.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676585);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676586);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTempoMap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676587);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_ImportFromEventsList_Public_Boolean_List_1_MPTKEvent_Int32_Int64_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676588);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromMPTK_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676589);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromFile_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676590);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_LoadFromMidiDB_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676591);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTracksStat_Public_Dictionary_2_Int64_MPTKStat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676592);
			MidiFileWriter2.NativeMethodInfoPtr_UpdateStatTrack_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676593);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_CreateTrack_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676594);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_EndTrack_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676595);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddRawEvent_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676596);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddNoteMilli_Public_Void_Int32_Single_Int32_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676597);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddNote_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676598);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddSilenceMilli_Public_Void_Int32_Single_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676599);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddSilence_Public_Void_Int32_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676600);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddOffMilli_Public_Void_Int32_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676601);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddOff_Public_Void_Int32_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676602);
			MidiFileWriter2.NativeMethodInfoPtr_CalculateLastTick_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676603);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChordFromRange_Public_Void_Int32_Int64_Int32_MPTKRangeLib_MPTKChordBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676604);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChordFromLib_Public_Void_Int32_Int64_Int32_MPTKChordName_MPTKChordBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676605);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChangePresetMilli_Public_Void_Int32_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676606);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChangePreset_Public_Void_Int32_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676607);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChannelAfterTouchMilli_Public_Void_Int32_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676608);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddChannelAfterTouch_Public_Void_Int32_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676609);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddControlChangeMilli_Public_Void_Int32_Single_Int32_MPTKController_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676610);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddControlChange_Public_Void_Int32_Int64_Int32_MPTKController_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676611);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddPitchWheelChangeMilli_Public_Void_Int32_Single_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676612);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddPitchWheelChange_Public_Void_Int32_Int64_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676613);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddBPMChange_Public_Void_Int32_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676614);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTempoChange_Public_Void_Int32_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676615);
			MidiFileWriter2.NativeMethodInfoPtr_AddToTempoMap_Private_Void_Int32_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676616);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTimeSignature_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676617);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddTextMilli_Public_Void_Int32_Single_MPTKMeta_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676618);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_AddText_Public_Void_Int32_Int64_MPTKMeta_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676619);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_DeleteChannel_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676620);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_DeleteTrack_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676621);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_StableSortEvents_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676622);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_WriteToFile_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676623);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_WriteToMidiDB_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676624);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_BuildNAudioMidi_Public_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676625);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_Debug_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676626);
			MidiFileWriter2.NativeMethodInfoPtr_MPTK_DebugRaw_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676627);
			MidiFileWriter2.NativeMethodInfoPtr_Test_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676628);
			MidiFileWriter2.NativeMethodInfoPtr__MPTK_CreateTempoMap_b__30_0_Private_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, 100676629);
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x00003C40 File Offset: 0x00001E40
		public MidiFileWriter2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06005100 RID: 20736 RVA: 0x001BB458 File Offset: 0x001B9658
		// (set) Token: 0x06005101 RID: 20737 RVA: 0x001BB480 File Offset: 0x001B9680
		public unsafe int MPTK_DeltaTicksPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote)) = value;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06005102 RID: 20738 RVA: 0x001BB4A4 File Offset: 0x001B96A4
		// (set) Token: 0x06005103 RID: 20739 RVA: 0x001BB4CC File Offset: 0x001B96CC
		public unsafe int MPTK_NumberBeatsMeasure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure)) = value;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06005104 RID: 20740 RVA: 0x001BB4F0 File Offset: 0x001B96F0
		// (set) Token: 0x06005105 RID: 20741 RVA: 0x001BB518 File Offset: 0x001B9718
		public unsafe int _bpm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr__bpm);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr__bpm)) = value;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06005106 RID: 20742 RVA: 0x001BB53C File Offset: 0x001B973C
		// (set) Token: 0x06005107 RID: 20743 RVA: 0x001BB570 File Offset: 0x001B9770
		public unsafe List<MPTKTempo> MPTK_TempoMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TempoMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKTempo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TempoMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06005108 RID: 20744 RVA: 0x001BB598 File Offset: 0x001B9798
		// (set) Token: 0x06005109 RID: 20745 RVA: 0x001BB5C0 File Offset: 0x001B97C0
		public unsafe int MPTK_MidiFileType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiFileType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiFileType)) = value;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x0600510A RID: 20746 RVA: 0x001BB5E4 File Offset: 0x001B97E4
		// (set) Token: 0x0600510B RID: 20747 RVA: 0x001BB60D File Offset: 0x001B980D
		public unsafe string MPTK_MidiName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600510C RID: 20748 RVA: 0x001BB634 File Offset: 0x001B9834
		// (set) Token: 0x0600510D RID: 20749 RVA: 0x001BB668 File Offset: 0x001B9868
		public unsafe List<MPTKEvent> MPTK_MidiEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_MidiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x0600510E RID: 20750 RVA: 0x001BB690 File Offset: 0x001B9890
		// (set) Token: 0x0600510F RID: 20751 RVA: 0x001BB6B8 File Offset: 0x001B98B8
		public unsafe long MPTK_TickLast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TickLast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TickLast)) = value;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06005110 RID: 20752 RVA: 0x001BB6DC File Offset: 0x001B98DC
		// (set) Token: 0x06005111 RID: 20753 RVA: 0x001BB710 File Offset: 0x001B9910
		public unsafe Dictionary<long, MPTKStat> MPTK_TrackStat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TrackStat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<long, MPTKStat>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.NativeFieldInfoPtr_MPTK_TrackStat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400429D RID: 17053
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote;

		// Token: 0x0400429E RID: 17054
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_NumberBeatsMeasure;

		// Token: 0x0400429F RID: 17055
		private static readonly IntPtr NativeFieldInfoPtr__bpm;

		// Token: 0x040042A0 RID: 17056
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TempoMap;

		// Token: 0x040042A1 RID: 17057
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiFileType;

		// Token: 0x040042A2 RID: 17058
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiName;

		// Token: 0x040042A3 RID: 17059
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiEvents;

		// Token: 0x040042A4 RID: 17060
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickLast;

		// Token: 0x040042A5 RID: 17061
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TrackStat;

		// Token: 0x040042A6 RID: 17062
		private static readonly IntPtr NativeMethodInfoPtr_get_Bpm_Public_get_Int32_0;

		// Token: 0x040042A7 RID: 17063
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MicrosecondsPerQuaterNote_Public_get_Int32_0;

		// Token: 0x040042A8 RID: 17064
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_GetMicrosecondsPerQuaterNote_Public_Static_Int32_Int32_0;

		// Token: 0x040042A9 RID: 17065
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0;

		// Token: 0x040042AA RID: 17066
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0;

		// Token: 0x040042AB RID: 17067
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_Tempo_Public_get_Double_0;

		// Token: 0x040042AC RID: 17068
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_PulseLenght_Public_get_Single_0;

		// Token: 0x040042AD RID: 17069
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ConvertTickToMilli_Public_Int64_Int64_0;

		// Token: 0x040042AE RID: 17070
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ConvertMilliToTick_Public_Int64_Single_0;

		// Token: 0x040042AF RID: 17071
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_TrackCount_Public_get_Int32_0;

		// Token: 0x040042B0 RID: 17072
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_LastEvent_Public_get_MPTKEvent_0;

		// Token: 0x040042B1 RID: 17073
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_CountEvent_Public_get_Int32_0;

		// Token: 0x040042B2 RID: 17074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040042B3 RID: 17075
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Clear_Public_Void_0;

		// Token: 0x040042B4 RID: 17076
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CreateTempoMap_Public_Void_0;

		// Token: 0x040042B5 RID: 17077
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ImportFromEventsList_Public_Boolean_List_1_MPTKEvent_Int32_Int64_String_Boolean_0;

		// Token: 0x040042B6 RID: 17078
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_LoadFromMPTK_Public_Boolean_0;

		// Token: 0x040042B7 RID: 17079
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_LoadFromFile_Public_Boolean_String_0;

		// Token: 0x040042B8 RID: 17080
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_LoadFromMidiDB_Public_Boolean_Int32_0;

		// Token: 0x040042B9 RID: 17081
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CreateTracksStat_Public_Dictionary_2_Int64_MPTKStat_0;

		// Token: 0x040042BA RID: 17082
		private static readonly IntPtr NativeMethodInfoPtr_UpdateStatTrack_Private_Void_MPTKEvent_0;

		// Token: 0x040042BB RID: 17083
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_CreateTrack_Public_Void_Int32_0;

		// Token: 0x040042BC RID: 17084
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_EndTrack_Public_Void_Int32_0;

		// Token: 0x040042BD RID: 17085
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddRawEvent_Public_Void_MPTKEvent_0;

		// Token: 0x040042BE RID: 17086
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddNoteMilli_Public_Void_Int32_Single_Int32_Int32_Int32_Single_0;

		// Token: 0x040042BF RID: 17087
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddNote_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x040042C0 RID: 17088
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddSilenceMilli_Public_Void_Int32_Single_Int32_Single_0;

		// Token: 0x040042C1 RID: 17089
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddSilence_Public_Void_Int32_Int64_Int32_Int32_0;

		// Token: 0x040042C2 RID: 17090
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddOffMilli_Public_Void_Int32_Single_Int32_Int32_0;

		// Token: 0x040042C3 RID: 17091
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddOff_Public_Void_Int32_Int64_Int32_Int32_0;

		// Token: 0x040042C4 RID: 17092
		private static readonly IntPtr NativeMethodInfoPtr_CalculateLastTick_Private_Void_MPTKEvent_0;

		// Token: 0x040042C5 RID: 17093
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChordFromRange_Public_Void_Int32_Int64_Int32_MPTKRangeLib_MPTKChordBuilder_0;

		// Token: 0x040042C6 RID: 17094
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChordFromLib_Public_Void_Int32_Int64_Int32_MPTKChordName_MPTKChordBuilder_0;

		// Token: 0x040042C7 RID: 17095
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChangePresetMilli_Public_Void_Int32_Single_Int32_Int32_0;

		// Token: 0x040042C8 RID: 17096
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChangePreset_Public_Void_Int32_Int64_Int32_Int32_0;

		// Token: 0x040042C9 RID: 17097
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChannelAfterTouchMilli_Public_Void_Int32_Single_Int32_Int32_0;

		// Token: 0x040042CA RID: 17098
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddChannelAfterTouch_Public_Void_Int32_Int64_Int32_Int32_0;

		// Token: 0x040042CB RID: 17099
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddControlChangeMilli_Public_Void_Int32_Single_Int32_MPTKController_Int32_0;

		// Token: 0x040042CC RID: 17100
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddControlChange_Public_Void_Int32_Int64_Int32_MPTKController_Int32_0;

		// Token: 0x040042CD RID: 17101
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddPitchWheelChangeMilli_Public_Void_Int32_Single_Int32_Single_0;

		// Token: 0x040042CE RID: 17102
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddPitchWheelChange_Public_Void_Int32_Int64_Int32_Single_0;

		// Token: 0x040042CF RID: 17103
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddBPMChange_Public_Void_Int32_Int64_Int32_0;

		// Token: 0x040042D0 RID: 17104
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddTempoChange_Public_Void_Int32_Int64_Int32_0;

		// Token: 0x040042D1 RID: 17105
		private static readonly IntPtr NativeMethodInfoPtr_AddToTempoMap_Private_Void_Int32_Int64_Int32_0;

		// Token: 0x040042D2 RID: 17106
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddTimeSignature_Public_Void_Int32_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x040042D3 RID: 17107
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddTextMilli_Public_Void_Int32_Single_MPTKMeta_String_0;

		// Token: 0x040042D4 RID: 17108
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_AddText_Public_Void_Int32_Int64_MPTKMeta_String_0;

		// Token: 0x040042D5 RID: 17109
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DeleteChannel_Public_Void_Int32_0;

		// Token: 0x040042D6 RID: 17110
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DeleteTrack_Public_Void_Int32_0;

		// Token: 0x040042D7 RID: 17111
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StableSortEvents_Public_Void_Boolean_0;

		// Token: 0x040042D8 RID: 17112
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_WriteToFile_Public_Boolean_String_0;

		// Token: 0x040042D9 RID: 17113
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_WriteToMidiDB_Public_Boolean_String_0;

		// Token: 0x040042DA RID: 17114
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BuildNAudioMidi_Public_ObjectPublicObBMUIGJNBUIBoIEInLOUnique_0;

		// Token: 0x040042DB RID: 17115
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Debug_Public_Boolean_0;

		// Token: 0x040042DC RID: 17116
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DebugRaw_Public_Boolean_0;

		// Token: 0x040042DD RID: 17117
		private static readonly IntPtr NativeMethodInfoPtr_Test_Private_Static_Boolean_String_String_0;

		// Token: 0x040042DE RID: 17118
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_CreateTempoMap_b__30_0_Private_Void_MPTKEvent_0;

		// Token: 0x020001C7 RID: 455
		[ObfuscatedName("MidiPlayerTK.MidiFileWriter2/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique : Object
		{
			// Token: 0x06005112 RID: 20754 RVA: 0x001BB738 File Offset: 0x001B9938
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005113 RID: 20755 RVA: 0x001BB784 File Offset: 0x001B9984
			[CallerCount(0)]
			public unsafe void _MPTK_ImportFromEventsList_b__0(MPTKEvent midiEvent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__0_Internal_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005114 RID: 20756 RVA: 0x001BB7E0 File Offset: 0x001B99E0
			[CallerCount(0)]
			public unsafe void _MPTK_ImportFromEventsList_b__1(MPTKEvent midiEvent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__1_Internal_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005115 RID: 20757 RVA: 0x001BB83C File Offset: 0x001B9A3C
			[CallerCount(0)]
			public unsafe void _MPTK_ImportFromEventsList_b__2(MPTKEvent midiEvent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__2_Internal_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005116 RID: 20758 RVA: 0x001BB898 File Offset: 0x001B9A98
			[CallerCount(0)]
			public unsafe void _MPTK_ImportFromEventsList_b__3(MPTKEvent midiEvent)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__3_Internal_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005117 RID: 20759 RVA: 0x001BB8F4 File Offset: 0x001B9AF4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique()
			{
				Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_ratioDTPQN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, "ratioDTPQN");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, "shiftTick");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, "shiftTime");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, 100676630);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__0_Internal_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, 100676631);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__1_Internal_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, 100676632);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__2_Internal_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, 100676633);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__3_Internal_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique>.NativeClassPtr, 100676634);
			}

			// Token: 0x06005118 RID: 20760 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F0C RID: 3852
			// (get) Token: 0x06005119 RID: 20761 RVA: 0x001BB9C0 File Offset: 0x001B9BC0
			// (set) Token: 0x0600511A RID: 20762 RVA: 0x001BB9E8 File Offset: 0x001B9BE8
			public unsafe float ratioDTPQN
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_ratioDTPQN);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_ratioDTPQN)) = value;
				}
			}

			// Token: 0x17000F0D RID: 3853
			// (get) Token: 0x0600511B RID: 20763 RVA: 0x001BBA0C File Offset: 0x001B9C0C
			// (set) Token: 0x0600511C RID: 20764 RVA: 0x001BBA34 File Offset: 0x001B9C34
			public unsafe long shiftTick
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTick);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTick)) = value;
				}
			}

			// Token: 0x17000F0E RID: 3854
			// (get) Token: 0x0600511D RID: 20765 RVA: 0x001BBA58 File Offset: 0x001B9C58
			// (set) Token: 0x0600511E RID: 20766 RVA: 0x001BBA80 File Offset: 0x001B9C80
			public unsafe float shiftTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedSiraInshSishUnique.NativeFieldInfoPtr_shiftTime)) = value;
				}
			}

			// Token: 0x040042DF RID: 17119
			private static readonly IntPtr NativeFieldInfoPtr_ratioDTPQN;

			// Token: 0x040042E0 RID: 17120
			private static readonly IntPtr NativeFieldInfoPtr_shiftTick;

			// Token: 0x040042E1 RID: 17121
			private static readonly IntPtr NativeFieldInfoPtr_shiftTime;

			// Token: 0x040042E2 RID: 17122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040042E3 RID: 17123
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__0_Internal_Void_MPTKEvent_0;

			// Token: 0x040042E4 RID: 17124
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__1_Internal_Void_MPTKEvent_0;

			// Token: 0x040042E5 RID: 17125
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__2_Internal_Void_MPTKEvent_0;

			// Token: 0x040042E6 RID: 17126
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_ImportFromEventsList_b__3_Internal_Void_MPTKEvent_0;
		}

		// Token: 0x020001C8 RID: 456
		[ObfuscatedName("MidiPlayerTK.MidiFileWriter2/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique : Object
		{
			// Token: 0x0600511F RID: 20767 RVA: 0x001BBAA4 File Offset: 0x001B9CA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005120 RID: 20768 RVA: 0x001BBAF0 File Offset: 0x001B9CF0
			[CallerCount(0)]
			public unsafe long _AddToTempoMap_b__59_0(MPTKTempo o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__AddToTempoMap_b__59_0_Internal_Int64_MPTKTempo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06005121 RID: 20769 RVA: 0x001BBB58 File Offset: 0x001B9D58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 186220, XrefRangeEnd = 186260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MPTK_Debug_b__69_0(MPTKTempo t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__MPTK_Debug_b__69_0_Internal_Void_MPTKTempo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005122 RID: 20770 RVA: 0x001BBBB4 File Offset: 0x001B9DB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique()
			{
				Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFileWriter2>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, "<>9");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__59_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, "<>9__59_0");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__69_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, "<>9__69_0");
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, 100676636);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__AddToTempoMap_b__59_0_Internal_Int64_MPTKTempo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, 100676637);
				MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeMethodInfoPtr__MPTK_Debug_b__69_0_Internal_Void_MPTKTempo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>.NativeClassPtr, 100676638);
			}

			// Token: 0x06005123 RID: 20771 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000F0F RID: 3855
			// (get) Token: 0x06005124 RID: 20772 RVA: 0x001BBC58 File Offset: 0x001B9E58
			// (set) Token: 0x06005125 RID: 20773 RVA: 0x001BBC83 File Offset: 0x001B9E83
			public unsafe static MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F10 RID: 3856
			// (get) Token: 0x06005126 RID: 20774 RVA: 0x001BBC98 File Offset: 0x001B9E98
			// (set) Token: 0x06005127 RID: 20775 RVA: 0x001BBCC3 File Offset: 0x001B9EC3
			public unsafe static Func<MPTKTempo, long> __9__59_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__59_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MPTKTempo, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__59_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000F11 RID: 3857
			// (get) Token: 0x06005128 RID: 20776 RVA: 0x001BBCD8 File Offset: 0x001B9ED8
			// (set) Token: 0x06005129 RID: 20777 RVA: 0x001BBD03 File Offset: 0x001B9F03
			public unsafe static Action<MPTKTempo> __9__69_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__69_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MPTKTempo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiFileWriter2.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPUnique.NativeFieldInfoPtr___9__69_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040042E7 RID: 17127
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040042E8 RID: 17128
			private static readonly IntPtr NativeFieldInfoPtr___9__59_0;

			// Token: 0x040042E9 RID: 17129
			private static readonly IntPtr NativeFieldInfoPtr___9__69_0;

			// Token: 0x040042EA RID: 17130
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040042EB RID: 17131
			private static readonly IntPtr NativeMethodInfoPtr__AddToTempoMap_b__59_0_Internal_Int64_MPTKTempo_0;

			// Token: 0x040042EC RID: 17132
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_Debug_b__69_0_Internal_Void_MPTKTempo_0;
		}
	}
}
