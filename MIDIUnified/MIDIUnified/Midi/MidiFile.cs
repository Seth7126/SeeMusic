using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x020000FB RID: 251
	public class MidiFile : Object
	{
		// Token: 0x060010DF RID: 4319 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954587, XrefRangeEnd = 954588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFile(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFile>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0004C220 File Offset: 0x0004A420
		public unsafe int FileFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_get_FileFormat_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0004C270 File Offset: 0x0004A470
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 954656, RefRangeEnd = 954659, XrefRangeStart = 954588, XrefRangeEnd = 954656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFile(Stream stream, bool strictChecking)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFile>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strictChecking;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0004C2E8 File Offset: 0x0004A4E8
		public unsafe MidiEventCollection Events
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_get_Events_Public_get_MidiEventCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEventCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0004C340 File Offset: 0x0004A540
		public unsafe int Tracks
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 954660, RefRangeEnd = 954680, XrefRangeStart = 954659, XrefRangeEnd = 954660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0004C390 File Offset: 0x0004A590
		public unsafe int DeltaTicksPerQuarterNote
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0004C3E0 File Offset: 0x0004A5E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954700, RefRangeEnd = 954701, XrefRangeStart = 954680, XrefRangeEnd = 954700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindNoteOn(NoteEvent offEvent, List<NoteOnEvent> outstandingNoteOns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(offEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outstandingNoteOns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_FindNoteOn_Private_Void_NoteEvent_List_1_NoteOnEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0004C454 File Offset: 0x0004A654
		[CallerCount(0)]
		public unsafe static uint SwapUInt32(uint i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_SwapUInt32_Private_Static_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0004C4A8 File Offset: 0x0004A6A8
		[CallerCount(0)]
		public unsafe static ushort SwapUInt16(ushort i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_SwapUInt16_Private_Static_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0004C4FC File Offset: 0x0004A6FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 954701, XrefRangeEnd = 954741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiFile.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0004C554 File Offset: 0x0004A754
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954783, RefRangeEnd = 954784, XrefRangeStart = 954741, XrefRangeEnd = 954783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Export(string filename, MidiEventCollection events)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(events);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFile.NativeMethodInfoPtr_Export_Public_Static_Void_String_MidiEventCollection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0004C5B8 File Offset: 0x0004A7B8
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFile()
		{
			Il2CppClassPointerStore<MidiFile>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "MidiFile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFile>.NativeClassPtr);
			MidiFile.NativeFieldInfoPtr_events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, "events");
			MidiFile.NativeFieldInfoPtr_fileFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, "fileFormat");
			MidiFile.NativeFieldInfoPtr_deltaTicksPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, "deltaTicksPerQuarterNote");
			MidiFile.NativeFieldInfoPtr_strictChecking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, "strictChecking");
			MidiFile.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665059);
			MidiFile.NativeMethodInfoPtr_get_FileFormat_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665060);
			MidiFile.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665061);
			MidiFile.NativeMethodInfoPtr_get_Events_Public_get_MidiEventCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665062);
			MidiFile.NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665063);
			MidiFile.NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665064);
			MidiFile.NativeMethodInfoPtr_FindNoteOn_Private_Void_NoteEvent_List_1_NoteOnEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665065);
			MidiFile.NativeMethodInfoPtr_SwapUInt32_Private_Static_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665066);
			MidiFile.NativeMethodInfoPtr_SwapUInt16_Private_Static_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665067);
			MidiFile.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665068);
			MidiFile.NativeMethodInfoPtr_Export_Public_Static_Void_String_MidiEventCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFile>.NativeClassPtr, 100665069);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiFile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0004C714 File Offset: 0x0004A914
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x0004C748 File Offset: 0x0004A948
		public unsafe MidiEventCollection events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEventCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0004C770 File Offset: 0x0004A970
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x0004C798 File Offset: 0x0004A998
		public unsafe ushort fileFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_fileFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_fileFormat)) = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0004C7BC File Offset: 0x0004A9BC
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x0004C7E4 File Offset: 0x0004A9E4
		public unsafe ushort deltaTicksPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_deltaTicksPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_deltaTicksPerQuarterNote)) = value;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0004C808 File Offset: 0x0004AA08
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x0004C830 File Offset: 0x0004AA30
		public unsafe bool strictChecking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_strictChecking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFile.NativeFieldInfoPtr_strictChecking)) = value;
			}
		}

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeFieldInfoPtr_events;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeFieldInfoPtr_fileFormat;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeFieldInfoPtr_deltaTicksPerQuarterNote;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeFieldInfoPtr_strictChecking;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeMethodInfoPtr_get_FileFormat_Public_get_Int32_0;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeMethodInfoPtr_get_Events_Public_get_MidiEventCollection_0;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeMethodInfoPtr_get_Tracks_Public_get_Int32_0;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTicksPerQuarterNote_Public_get_Int32_0;

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeMethodInfoPtr_FindNoteOn_Private_Void_NoteEvent_List_1_NoteOnEvent_0;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeMethodInfoPtr_SwapUInt32_Private_Static_UInt32_UInt32_0;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeMethodInfoPtr_SwapUInt16_Private_Static_UInt16_UInt16_0;

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Static_Void_String_MidiEventCollection_0;
	}
}
