using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000104 RID: 260
	public class MidiEventCollection : Object
	{
		// Token: 0x06001154 RID: 4436 RVA: 0x0004E5E4 File Offset: 0x0004C7E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 955098, RefRangeEnd = 955101, XrefRangeStart = 955089, XrefRangeEnd = 955098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEventCollection(int midiFileType, int deltaTicksPerQuarterNote)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiFileType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deltaTicksPerQuarterNote;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0004E654 File Offset: 0x0004C854
		public unsafe int Tracks
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955101, XrefRangeEnd = 955102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x0004E6A4 File Offset: 0x0004C8A4
		// (set) Token: 0x06001157 RID: 4439 RVA: 0x0004E6F4 File Offset: 0x0004C8F4
		public unsafe long StartAbsoluteTime
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_get_StartAbsoluteTime_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_set_StartAbsoluteTime_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0004E748 File Offset: 0x0004C948
		public unsafe int DeltaTicksPerQuarterNote
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0004E798 File Offset: 0x0004C998
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 955106, RefRangeEnd = 955108, XrefRangeStart = 955102, XrefRangeEnd = 955106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList<MidiEvent> GetTrackEvents(int trackNumber)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_GetTrackEvents_Public_IList_1_MidiEvent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<MidiEvent>>(intPtr3) : null;
			}
		}

		// Token: 0x17000535 RID: 1333
		public unsafe IList<MidiEvent> this[int trackNumber]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 955112, RefRangeEnd = 955113, XrefRangeStart = 955108, XrefRangeEnd = 955112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref trackNumber;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_get_Item_Public_get_IList_1_MidiEvent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<MidiEvent>>(intPtr3) : null;
				}
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0004E868 File Offset: 0x0004CA68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 955123, RefRangeEnd = 955125, XrefRangeStart = 955113, XrefRangeEnd = 955123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList<MidiEvent> AddTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<MidiEvent>>(intPtr3) : null;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0004E8C0 File Offset: 0x0004CAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955125, XrefRangeEnd = 955137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList<MidiEvent> AddTrack(IList<MidiEvent> initialEvents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialEvents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<MidiEvent>>(intPtr3) : null;
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0004E930 File Offset: 0x0004CB30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955137, XrefRangeEnd = 955141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTrack(int track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref track;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_RemoveTrack_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0004E984 File Offset: 0x0004CB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955141, XrefRangeEnd = 955143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0004E9C8 File Offset: 0x0004CBC8
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x0004EA18 File Offset: 0x0004CC18
		public unsafe int MidiFileType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_get_MidiFileType_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955143, XrefRangeEnd = 955145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_set_MidiFileType_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0004EA6C File Offset: 0x0004CC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955145, XrefRangeEnd = 955157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddEvent(MidiEvent midiEvent, int originalTrack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref originalTrack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_AddEvent_Public_Void_MidiEvent_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0004EAD8 File Offset: 0x0004CCD8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 955167, RefRangeEnd = 955173, XrefRangeStart = 955157, XrefRangeEnd = 955167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureTracks(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_EnsureTracks_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0004EB2C File Offset: 0x0004CD2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 955211, RefRangeEnd = 955212, XrefRangeStart = 955173, XrefRangeEnd = 955211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExplodeToManyTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_ExplodeToManyTracks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0004EB70 File Offset: 0x0004CD70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 955243, RefRangeEnd = 955244, XrefRangeStart = 955212, XrefRangeEnd = 955243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlattenToOneTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_FlattenToOneTrack_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0004EBB4 File Offset: 0x0004CDB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 955301, RefRangeEnd = 955304, XrefRangeStart = 955244, XrefRangeEnd = 955301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareForExport()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_PrepareForExport_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0004EBF8 File Offset: 0x0004CDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955304, XrefRangeEnd = 955310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<IList<MidiEvent>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<IList<MidiEvent>>>(intPtr3) : null;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0004EC50 File Offset: 0x0004CE50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955310, XrefRangeEnd = 955316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEventCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0004ECA8 File Offset: 0x0004CEA8
		// Note: this type is marked as 'beforefieldinit'.
		static MidiEventCollection()
		{
			Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "MidiEventCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr);
			MidiEventCollection.NativeFieldInfoPtr_midiFileType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, "midiFileType");
			MidiEventCollection.NativeFieldInfoPtr_trackEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, "trackEvents");
			MidiEventCollection.NativeFieldInfoPtr_deltaTicksPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, "deltaTicksPerQuarterNote");
			MidiEventCollection.NativeFieldInfoPtr_startAbsoluteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, "startAbsoluteTime");
			MidiEventCollection.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665116);
			MidiEventCollection.NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665117);
			MidiEventCollection.NativeMethodInfoPtr_get_StartAbsoluteTime_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665118);
			MidiEventCollection.NativeMethodInfoPtr_set_StartAbsoluteTime_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665119);
			MidiEventCollection.NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665120);
			MidiEventCollection.NativeMethodInfoPtr_GetTrackEvents_Public_IList_1_MidiEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665121);
			MidiEventCollection.NativeMethodInfoPtr_get_Item_Public_get_IList_1_MidiEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665122);
			MidiEventCollection.NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665123);
			MidiEventCollection.NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665124);
			MidiEventCollection.NativeMethodInfoPtr_RemoveTrack_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665125);
			MidiEventCollection.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665126);
			MidiEventCollection.NativeMethodInfoPtr_get_MidiFileType_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665127);
			MidiEventCollection.NativeMethodInfoPtr_set_MidiFileType_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665128);
			MidiEventCollection.NativeMethodInfoPtr_AddEvent_Public_Void_MidiEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665129);
			MidiEventCollection.NativeMethodInfoPtr_EnsureTracks_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665130);
			MidiEventCollection.NativeMethodInfoPtr_ExplodeToManyTracks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665131);
			MidiEventCollection.NativeMethodInfoPtr_FlattenToOneTrack_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665132);
			MidiEventCollection.NativeMethodInfoPtr_PrepareForExport_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665133);
			MidiEventCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665134);
			MidiEventCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEventCollection>.NativeClassPtr, 100665135);
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiEventCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x0004EEB8 File Offset: 0x0004D0B8
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x0004EEE0 File Offset: 0x0004D0E0
		public unsafe int midiFileType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_midiFileType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_midiFileType)) = value;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0004EF04 File Offset: 0x0004D104
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x0004EF38 File Offset: 0x0004D138
		public unsafe List<IList<MidiEvent>> trackEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_trackEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IList<MidiEvent>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_trackEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x0004EF60 File Offset: 0x0004D160
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x0004EF88 File Offset: 0x0004D188
		public unsafe int deltaTicksPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_deltaTicksPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_deltaTicksPerQuarterNote)) = value;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x0004EFAC File Offset: 0x0004D1AC
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x0004EFD4 File Offset: 0x0004D1D4
		public unsafe long startAbsoluteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_startAbsoluteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEventCollection.NativeFieldInfoPtr_startAbsoluteTime)) = value;
			}
		}

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeFieldInfoPtr_midiFileType;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeFieldInfoPtr_trackEvents;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeFieldInfoPtr_deltaTicksPerQuarterNote;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeFieldInfoPtr_startAbsoluteTime;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_get_StartAbsoluteTime_Public_get_Int64_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_set_StartAbsoluteTime_Public_set_Void_Int64_0;

		// Token: 0x04000DEE RID: 3566
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0;

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeMethodInfoPtr_GetTrackEvents_Public_IList_1_MidiEvent_Int32_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_IList_1_MidiEvent_Int32_0;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_AddTrack_Public_IList_1_MidiEvent_IList_1_MidiEvent_0;

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTrack_Public_Void_Int32_0;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeMethodInfoPtr_get_MidiFileType_Public_get_Int32_0;

		// Token: 0x04000DF6 RID: 3574
		private static readonly IntPtr NativeMethodInfoPtr_set_MidiFileType_Public_set_Void_Int32_0;

		// Token: 0x04000DF7 RID: 3575
		private static readonly IntPtr NativeMethodInfoPtr_AddEvent_Public_Void_MidiEvent_Int32_0;

		// Token: 0x04000DF8 RID: 3576
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTracks_Private_Void_Int32_0;

		// Token: 0x04000DF9 RID: 3577
		private static readonly IntPtr NativeMethodInfoPtr_ExplodeToManyTracks_Private_Void_0;

		// Token: 0x04000DFA RID: 3578
		private static readonly IntPtr NativeMethodInfoPtr_FlattenToOneTrack_Private_Void_0;

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeMethodInfoPtr_PrepareForExport_Public_Void_0;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_IList_1_MidiEvent_0;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
	}
}
