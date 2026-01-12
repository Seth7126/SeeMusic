using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200002B RID: 43
	public class SoundFontPresets : Object
	{
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x00009A68 File Offset: 0x00007C68
		public unsafe Il2CppReferenceArray<SampleHeader> SampleHeaders
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontPresets.NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SampleHeader>>(intPtr3) : null;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00009AC0 File Offset: 0x00007CC0
		public unsafe Il2CppReferenceArray<PresetHeader> PresetHeaders
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontPresets.NativeMethodInfoPtr_get_PresetHeaders_Public_get_Il2CppReferenceArray_1_PresetHeader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PresetHeader>>(intPtr3) : null;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00009B18 File Offset: 0x00007D18
		public unsafe Il2CppReferenceArray<Instrument> Instruments
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontPresets.NativeMethodInfoPtr_get_Instruments_Public_get_Il2CppReferenceArray_1_Instrument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instrument>>(intPtr3) : null;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00009B70 File Offset: 0x00007D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125022, RefRangeEnd = 1125023, XrefRangeStart = 1124897, XrefRangeEnd = 1125022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundFontPresets(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontPresets.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00009BD4 File Offset: 0x00007DD4
		// Note: this type is marked as 'beforefieldinit'.
		static SoundFontPresets()
		{
			Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "SoundFontPresets");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr);
			SoundFontPresets.NativeFieldInfoPtr_sHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, "sHeaders");
			SoundFontPresets.NativeFieldInfoPtr_pHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, "pHeaders");
			SoundFontPresets.NativeFieldInfoPtr_insts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, "insts");
			SoundFontPresets.NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, 100663447);
			SoundFontPresets.NativeMethodInfoPtr_get_PresetHeaders_Public_get_Il2CppReferenceArray_1_PresetHeader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, 100663448);
			SoundFontPresets.NativeMethodInfoPtr_get_Instruments_Public_get_Il2CppReferenceArray_1_Instrument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, 100663449);
			SoundFontPresets.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontPresets>.NativeClassPtr, 100663450);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000245C File Offset: 0x0000065C
		public SoundFontPresets(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00009C90 File Offset: 0x00007E90
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00009CC4 File Offset: 0x00007EC4
		public unsafe Il2CppReferenceArray<SampleHeader> sHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_sHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SampleHeader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_sHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00009CEC File Offset: 0x00007EEC
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00009D20 File Offset: 0x00007F20
		public unsafe Il2CppReferenceArray<PresetHeader> pHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_pHeaders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PresetHeader>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_pHeaders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00009D48 File Offset: 0x00007F48
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00009D7C File Offset: 0x00007F7C
		public unsafe Il2CppReferenceArray<Instrument> insts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_insts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instrument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontPresets.NativeFieldInfoPtr_insts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeFieldInfoPtr_sHeaders;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeFieldInfoPtr_pHeaders;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeFieldInfoPtr_insts;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleHeaders_Public_get_Il2CppReferenceArray_1_SampleHeader_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_get_PresetHeaders_Public_get_Il2CppReferenceArray_1_PresetHeader_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_get_Instruments_Public_get_Il2CppReferenceArray_1_Instrument_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;
	}
}
