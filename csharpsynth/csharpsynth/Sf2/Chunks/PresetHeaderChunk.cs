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
	// Token: 0x02000032 RID: 50
	public class PresetHeaderChunk : Chunk
	{
		// Token: 0x0600021D RID: 541 RVA: 0x0000AA58 File Offset: 0x00008C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125182, RefRangeEnd = 1125183, XrefRangeStart = 1125161, XrefRangeEnd = 1125182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PresetHeaderChunk(string id, int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeaderChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125199, RefRangeEnd = 1125200, XrefRangeStart = 1125183, XrefRangeEnd = 1125199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<PresetHeader> ToPresets(Il2CppReferenceArray<Zone> presetZones)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(presetZones);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeaderChunk.NativeMethodInfoPtr_ToPresets_Public_Il2CppReferenceArray_1_PresetHeader_Il2CppReferenceArray_1_Zone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PresetHeader>>(intPtr3) : null;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000AB58 File Offset: 0x00008D58
		// Note: this type is marked as 'beforefieldinit'.
		static PresetHeaderChunk()
		{
			Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2.Chunks", "PresetHeaderChunk");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr);
			PresetHeaderChunk.NativeFieldInfoPtr_rawPresets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr, "rawPresets");
			PresetHeaderChunk.NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr, 100663467);
			PresetHeaderChunk.NativeMethodInfoPtr_ToPresets_Public_Il2CppReferenceArray_1_PresetHeader_Il2CppReferenceArray_1_Zone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr, 100663468);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000353C File Offset: 0x0000173C
		public PresetHeaderChunk(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000ABC4 File Offset: 0x00008DC4
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public unsafe Il2CppReferenceArray<PresetHeaderChunk.RawPreset> rawPresets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.NativeFieldInfoPtr_rawPresets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PresetHeaderChunk.RawPreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.NativeFieldInfoPtr_rawPresets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_rawPresets;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Int32_BinaryReader_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_ToPresets_Public_Il2CppReferenceArray_1_PresetHeader_Il2CppReferenceArray_1_Zone_0;

		// Token: 0x02000033 RID: 51
		public class RawPreset : Object
		{
			// Token: 0x06000223 RID: 547 RVA: 0x0000AC20 File Offset: 0x00008E20
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RawPreset()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetHeaderChunk.RawPreset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000224 RID: 548 RVA: 0x0000AC6C File Offset: 0x00008E6C
			// Note: this type is marked as 'beforefieldinit'.
			static RawPreset()
			{
				Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetHeaderChunk>.NativeClassPtr, "RawPreset");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr);
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "name");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_patchNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "patchNumber");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_bankNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "bankNumber");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_startPresetZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "startPresetZoneIndex");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_endPresetZoneIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "endPresetZoneIndex");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_library = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "library");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_genre = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "genre");
				PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_morphology = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, "morphology");
				PresetHeaderChunk.RawPreset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetHeaderChunk.RawPreset>.NativeClassPtr, 100663469);
			}

			// Token: 0x06000225 RID: 549 RVA: 0x0000245C File Offset: 0x0000065C
			public RawPreset(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000226 RID: 550 RVA: 0x0000AD4C File Offset: 0x00008F4C
			// (set) Token: 0x06000227 RID: 551 RVA: 0x0000AD75 File Offset: 0x00008F75
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000228 RID: 552 RVA: 0x0000AD9C File Offset: 0x00008F9C
			// (set) Token: 0x06000229 RID: 553 RVA: 0x0000ADC4 File Offset: 0x00008FC4
			public unsafe ushort patchNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_patchNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_patchNumber)) = value;
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x0600022A RID: 554 RVA: 0x0000ADE8 File Offset: 0x00008FE8
			// (set) Token: 0x0600022B RID: 555 RVA: 0x0000AE10 File Offset: 0x00009010
			public unsafe ushort bankNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_bankNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_bankNumber)) = value;
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x0600022C RID: 556 RVA: 0x0000AE34 File Offset: 0x00009034
			// (set) Token: 0x0600022D RID: 557 RVA: 0x0000AE5C File Offset: 0x0000905C
			public unsafe ushort startPresetZoneIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_startPresetZoneIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_startPresetZoneIndex)) = value;
				}
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600022E RID: 558 RVA: 0x0000AE80 File Offset: 0x00009080
			// (set) Token: 0x0600022F RID: 559 RVA: 0x0000AEA8 File Offset: 0x000090A8
			public unsafe ushort endPresetZoneIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_endPresetZoneIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_endPresetZoneIndex)) = value;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x06000230 RID: 560 RVA: 0x0000AECC File Offset: 0x000090CC
			// (set) Token: 0x06000231 RID: 561 RVA: 0x0000AEF4 File Offset: 0x000090F4
			public unsafe uint library
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_library);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_library)) = value;
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000232 RID: 562 RVA: 0x0000AF18 File Offset: 0x00009118
			// (set) Token: 0x06000233 RID: 563 RVA: 0x0000AF40 File Offset: 0x00009140
			public unsafe uint genre
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_genre);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_genre)) = value;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000234 RID: 564 RVA: 0x0000AF64 File Offset: 0x00009164
			// (set) Token: 0x06000235 RID: 565 RVA: 0x0000AF8C File Offset: 0x0000918C
			public unsafe uint morphology
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_morphology);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetHeaderChunk.RawPreset.NativeFieldInfoPtr_morphology)) = value;
				}
			}

			// Token: 0x040001C8 RID: 456
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x040001C9 RID: 457
			private static readonly IntPtr NativeFieldInfoPtr_patchNumber;

			// Token: 0x040001CA RID: 458
			private static readonly IntPtr NativeFieldInfoPtr_bankNumber;

			// Token: 0x040001CB RID: 459
			private static readonly IntPtr NativeFieldInfoPtr_startPresetZoneIndex;

			// Token: 0x040001CC RID: 460
			private static readonly IntPtr NativeFieldInfoPtr_endPresetZoneIndex;

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeFieldInfoPtr_library;

			// Token: 0x040001CE RID: 462
			private static readonly IntPtr NativeFieldInfoPtr_genre;

			// Token: 0x040001CF RID: 463
			private static readonly IntPtr NativeFieldInfoPtr_morphology;

			// Token: 0x040001D0 RID: 464
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
