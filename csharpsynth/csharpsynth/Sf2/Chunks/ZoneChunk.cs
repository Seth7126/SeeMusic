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
	// Token: 0x02000035 RID: 53
	public class ZoneChunk : Chunk
	{
		// Token: 0x0600023C RID: 572 RVA: 0x0000B160 File Offset: 0x00009360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125240, RefRangeEnd = 1125241, XrefRangeStart = 1125227, XrefRangeEnd = 1125240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000B1F0 File Offset: 0x000093F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125261, RefRangeEnd = 1125263, XrefRangeStart = 1125241, XrefRangeEnd = 1125261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Zone> ToZones(Il2CppReferenceArray<Modulator> modulators, Il2CppReferenceArray<Generator> generators)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(modulators);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(generators);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneChunk.NativeMethodInfoPtr_ToZones_Public_Il2CppReferenceArray_1_Zone_Il2CppReferenceArray_1_Modulator_Il2CppReferenceArray_1_Generator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Zone>>(intPtr3) : null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000B278 File Offset: 0x00009478
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneChunk()
		{
			Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "ZoneChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr);
			ZoneChunk.NativeFieldInfoPtr_zoneData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr, "zoneData");
			ZoneChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr, 100663472);
			ZoneChunk.NativeMethodInfoPtr_ToZones_Public_Il2CppReferenceArray_1_Zone_Il2CppReferenceArray_1_Modulator_Il2CppReferenceArray_1_Generator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr, 100663473);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000353C File Offset: 0x0000173C
		public ZoneChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000B2E4 File Offset: 0x000094E4
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000B318 File Offset: 0x00009518
		public unsafe Il2CppReferenceArray<ZoneChunk.RawZoneData> zoneData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.NativeFieldInfoPtr_zoneData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ZoneChunk.RawZoneData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.NativeFieldInfoPtr_zoneData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeFieldInfoPtr_zoneData;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_ToZones_Public_Il2CppReferenceArray_1_Zone_Il2CppReferenceArray_1_Modulator_Il2CppReferenceArray_1_Generator_0;

		// Token: 0x02000036 RID: 54
		public class RawZoneData : Object
		{
			// Token: 0x06000242 RID: 578 RVA: 0x0000B340 File Offset: 0x00009540
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RawZoneData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneChunk.RawZoneData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000243 RID: 579 RVA: 0x0000B38C File Offset: 0x0000958C
			// Note: this type is marked as 'beforefieldinit'.
			static RawZoneData()
			{
				Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ZoneChunk>.NativeClassPtr, "RawZoneData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr);
				ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr, "generatorIndex");
				ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr, "modulatorIndex");
				ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr, "generatorCount");
				ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr, "modulatorCount");
				ZoneChunk.RawZoneData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneChunk.RawZoneData>.NativeClassPtr, 100663474);
			}

			// Token: 0x06000244 RID: 580 RVA: 0x0000245C File Offset: 0x0000065C
			public RawZoneData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000245 RID: 581 RVA: 0x0000B41C File Offset: 0x0000961C
			// (set) Token: 0x06000246 RID: 582 RVA: 0x0000B444 File Offset: 0x00009644
			public unsafe ushort generatorIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorIndex)) = value;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000247 RID: 583 RVA: 0x0000B468 File Offset: 0x00009668
			// (set) Token: 0x06000248 RID: 584 RVA: 0x0000B490 File Offset: 0x00009690
			public unsafe ushort modulatorIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorIndex)) = value;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000249 RID: 585 RVA: 0x0000B4B4 File Offset: 0x000096B4
			// (set) Token: 0x0600024A RID: 586 RVA: 0x0000B4DC File Offset: 0x000096DC
			public unsafe ushort generatorCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_generatorCount)) = value;
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x0600024B RID: 587 RVA: 0x0000B500 File Offset: 0x00009700
			// (set) Token: 0x0600024C RID: 588 RVA: 0x0000B528 File Offset: 0x00009728
			public unsafe ushort modulatorCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneChunk.RawZoneData.NativeFieldInfoPtr_modulatorCount)) = value;
				}
			}

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeFieldInfoPtr_generatorIndex;

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeFieldInfoPtr_modulatorIndex;

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeFieldInfoPtr_generatorCount;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeFieldInfoPtr_modulatorCount;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
