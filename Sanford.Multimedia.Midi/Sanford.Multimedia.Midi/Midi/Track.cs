using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x0200001B RID: 27
	public sealed class Track : Object
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00007590 File Offset: 0x00005790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1173776, RefRangeEnd = 1173778, XrefRangeStart = 1173765, XrefRangeEnd = 1173776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Track()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Track>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000075DC File Offset: 0x000057DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173787, RefRangeEnd = 1173788, XrefRangeStart = 1173778, XrefRangeEnd = 1173787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int position, IMidiMessage message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track.NativeMethodInfoPtr_Insert_Public_Void_Int32_IMidiMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00007648 File Offset: 0x00005848
		public unsafe int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track.NativeMethodInfoPtr_get_Length_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00007698 File Offset: 0x00005898
		public unsafe int EndOfTrackOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track.NativeMethodInfoPtr_get_EndOfTrackOffset_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000076E8 File Offset: 0x000058E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173794, RefRangeEnd = 1173795, XrefRangeStart = 1173788, XrefRangeEnd = 1173794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<MidiEvent> Iterator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track.NativeMethodInfoPtr_Iterator_Public_IEnumerable_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<MidiEvent>>(intPtr3) : null;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007740 File Offset: 0x00005940
		// Note: this type is marked as 'beforefieldinit'.
		static Track()
		{
			Il2CppClassPointerStore<Track>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "Track");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Track>.NativeClassPtr);
			Track.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track>.NativeClassPtr, "count");
			Track.NativeFieldInfoPtr_endOfTrackOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track>.NativeClassPtr, "endOfTrackOffset");
			Track.NativeFieldInfoPtr_head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track>.NativeClassPtr, "head");
			Track.NativeFieldInfoPtr_tail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track>.NativeClassPtr, "tail");
			Track.NativeFieldInfoPtr_endOfTrackMidiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track>.NativeClassPtr, "endOfTrackMidiEvent");
			Track.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track>.NativeClassPtr, 100663426);
			Track.NativeMethodInfoPtr_Insert_Public_Void_Int32_IMidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track>.NativeClassPtr, 100663427);
			Track.NativeMethodInfoPtr_get_Length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track>.NativeClassPtr, 100663428);
			Track.NativeMethodInfoPtr_get_EndOfTrackOffset_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track>.NativeClassPtr, 100663429);
			Track.NativeMethodInfoPtr_Iterator_Public_IEnumerable_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track>.NativeClassPtr, 100663430);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000028DC File Offset: 0x00000ADC
		public Track(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00007838 File Offset: 0x00005A38
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00007860 File Offset: 0x00005A60
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00007884 File Offset: 0x00005A84
		// (set) Token: 0x06000140 RID: 320 RVA: 0x000078AC File Offset: 0x00005AAC
		public unsafe int endOfTrackOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_endOfTrackOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_endOfTrackOffset)) = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000078D0 File Offset: 0x00005AD0
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00007904 File Offset: 0x00005B04
		public unsafe MidiEvent head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_head);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_head), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000792C File Offset: 0x00005B2C
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00007960 File Offset: 0x00005B60
		public unsafe MidiEvent tail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_tail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_tail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00007988 File Offset: 0x00005B88
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000079BC File Offset: 0x00005BBC
		public unsafe MidiEvent endOfTrackMidiEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_endOfTrackMidiEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track.NativeFieldInfoPtr_endOfTrackMidiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeFieldInfoPtr_endOfTrackOffset;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr_head;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr_tail;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_endOfTrackMidiEvent;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_IMidiMessage_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int32_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_get_EndOfTrackOffset_Public_get_Int32_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_Iterator_Public_IEnumerable_1_MidiEvent_0;

		// Token: 0x0200001C RID: 28
		[ObfuscatedName("Sanford.Multimedia.Midi.Track/<Iterator>d__22")]
		public sealed class _Iterator_d__22 : Object
		{
			// Token: 0x06000147 RID: 327 RVA: 0x000079E4 File Offset: 0x00005BE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Iterator_d__22(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000148 RID: 328 RVA: 0x00007A44 File Offset: 0x00005C44
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000149 RID: 329 RVA: 0x00007A88 File Offset: 0x00005C88
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600014A RID: 330 RVA: 0x00007AD8 File Offset: 0x00005CD8
			public unsafe MidiEvent System.Collections.Generic.IEnumerator<Sanford.Multimedia.Midi.MidiEvent>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Sanford_Multimedia_Midi_MidiEvent__get_Current_Private_Virtual_Final_New_get_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
				}
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00007B30 File Offset: 0x00005D30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173757, XrefRangeEnd = 1173763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600014C RID: 332 RVA: 0x00007B74 File Offset: 0x00005D74
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00007BCC File Offset: 0x00005DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1173763, XrefRangeEnd = 1173765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<MidiEvent> System_Collections_Generic_IEnumerable_Sanford_Multimedia_Midi_MidiEvent__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Sanford_Multimedia_Midi_MidiEvent__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<MidiEvent>>(intPtr3) : null;
			}

			// Token: 0x0600014E RID: 334 RVA: 0x00007C24 File Offset: 0x00005E24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0600014F RID: 335 RVA: 0x00007C7C File Offset: 0x00005E7C
			// Note: this type is marked as 'beforefieldinit'.
			static _Iterator_d__22()
			{
				Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Track>.NativeClassPtr, "<Iterator>d__22");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr);
				Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, "<>1__state");
				Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_MidiEvent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, "<>2__current");
				Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, "<>l__initialThreadId");
				Track._Iterator_d__22.NativeFieldInfoPtr_field_Public_Track_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, "<>4__this");
				Track._Iterator_d__22.NativeFieldInfoPtr__current_5__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, "<current>5__1");
				Track._Iterator_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663431);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663432);
				Track._Iterator_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663433);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Sanford_Multimedia_Midi_MidiEvent__get_Current_Private_Virtual_Final_New_get_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663434);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663435);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663436);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Sanford_Multimedia_Midi_MidiEvent__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663437);
				Track._Iterator_d__22.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Track._Iterator_d__22>.NativeClassPtr, 100663438);
			}

			// Token: 0x06000150 RID: 336 RVA: 0x000028DC File Offset: 0x00000ADC
			public _Iterator_d__22(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000151 RID: 337 RVA: 0x00007DAC File Offset: 0x00005FAC
			// (set) Token: 0x06000152 RID: 338 RVA: 0x00007DD4 File Offset: 0x00005FD4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000153 RID: 339 RVA: 0x00007DF8 File Offset: 0x00005FF8
			// (set) Token: 0x06000154 RID: 340 RVA: 0x00007E2C File Offset: 0x0000602C
			public unsafe MidiEvent field_Private_MidiEvent_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_MidiEvent_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_MidiEvent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000155 RID: 341 RVA: 0x00007E54 File Offset: 0x00006054
			// (set) Token: 0x06000156 RID: 342 RVA: 0x00007E7C File Offset: 0x0000607C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000157 RID: 343 RVA: 0x00007EA0 File Offset: 0x000060A0
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00007ED4 File Offset: 0x000060D4
			public unsafe Track field_Public_Track_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Public_Track_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Track>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr_field_Public_Track_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000159 RID: 345 RVA: 0x00007EFC File Offset: 0x000060FC
			// (set) Token: 0x0600015A RID: 346 RVA: 0x00007F30 File Offset: 0x00006130
			public unsafe MidiEvent _current_5__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr__current_5__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Track._Iterator_d__22.NativeFieldInfoPtr__current_5__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_MidiEvent_0;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040000F5 RID: 245
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Track_0;

			// Token: 0x040000F6 RID: 246
			private static readonly IntPtr NativeFieldInfoPtr__current_5__1;

			// Token: 0x040000F7 RID: 247
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_Sanford_Multimedia_Midi_MidiEvent__get_Current_Private_Virtual_Final_New_get_MidiEvent_0;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Sanford_Multimedia_Midi_MidiEvent__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_MidiEvent_0;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
