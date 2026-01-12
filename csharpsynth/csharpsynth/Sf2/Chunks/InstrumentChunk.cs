using System;
using AudioSynthesis.Util.Riff;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2.Chunks
{
	// Token: 0x0200002F RID: 47
	public class InstrumentChunk : Chunk
	{
		// Token: 0x06000208 RID: 520 RVA: 0x0000A530 File Offset: 0x00008730
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125115, RefRangeEnd = 1125116, XrefRangeStart = 1125094, XrefRangeEnd = 1125115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstrumentChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstrumentChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A5C0 File Offset: 0x000087C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125132, RefRangeEnd = 1125133, XrefRangeStart = 1125116, XrefRangeEnd = 1125132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Instrument> ToInstruments(Il2CppReferenceArray<Zone> zones)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(zones);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstrumentChunk.NativeMethodInfoPtr_ToInstruments_Public_Il2CppReferenceArray_1_Instrument_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instrument>>(intPtr3) : null;
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A630 File Offset: 0x00008830
		// Note: this type is marked as 'beforefieldinit'.
		static InstrumentChunk()
		{
			Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "InstrumentChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr);
			InstrumentChunk.NativeFieldInfoPtr_rawInstruments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr, "rawInstruments");
			InstrumentChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr, 100663462);
			InstrumentChunk.NativeMethodInfoPtr_ToInstruments_Public_Il2CppReferenceArray_1_Instrument_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr, 100663463);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000353C File Offset: 0x0000173C
		public InstrumentChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000A69C File Offset: 0x0000889C
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000A6D0 File Offset: 0x000088D0
		public unsafe Il2CppReferenceArray<InstrumentChunk.RawInstrument> rawInstruments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.NativeFieldInfoPtr_rawInstruments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<InstrumentChunk.RawInstrument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.NativeFieldInfoPtr_rawInstruments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr_rawInstruments;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_ToInstruments_Public_Il2CppReferenceArray_1_Instrument_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x02000030 RID: 48
		public class RawInstrument : Object
		{
			// Token: 0x0600020E RID: 526 RVA: 0x0000A6F8 File Offset: 0x000088F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RawInstrument()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstrumentChunk.RawInstrument.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000A744 File Offset: 0x00008944
			// Note: this type is marked as 'beforefieldinit'.
			static RawInstrument()
			{
				Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InstrumentChunk>.NativeClassPtr, "RawInstrument");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr);
				InstrumentChunk.RawInstrument.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr, "name");
				InstrumentChunk.RawInstrument.NativeFieldInfoPtr_startInstrumentZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr, "startInstrumentZoneIndex");
				InstrumentChunk.RawInstrument.NativeFieldInfoPtr_endInstrumentZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr, "endInstrumentZoneIndex");
				InstrumentChunk.RawInstrument.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstrumentChunk.RawInstrument>.NativeClassPtr, 100663464);
			}

			// Token: 0x06000210 RID: 528 RVA: 0x0000245C File Offset: 0x0000065C
			public RawInstrument(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000A7C0 File Offset: 0x000089C0
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000A7E9 File Offset: 0x000089E9
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000A810 File Offset: 0x00008A10
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000A838 File Offset: 0x00008A38
			public unsafe ushort startInstrumentZoneIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_startInstrumentZoneIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_startInstrumentZoneIndex)) = value;
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000A85C File Offset: 0x00008A5C
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000A884 File Offset: 0x00008A84
			public unsafe ushort endInstrumentZoneIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_endInstrumentZoneIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstrumentChunk.RawInstrument.NativeFieldInfoPtr_endInstrumentZoneIndex)) = value;
				}
			}

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040001BF RID: 447
			private static readonly IntPtr NativeFieldInfoPtr_startInstrumentZoneIndex;

			// Token: 0x040001C0 RID: 448
			private static readonly IntPtr NativeFieldInfoPtr_endInstrumentZoneIndex;

			// Token: 0x040001C1 RID: 449
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
