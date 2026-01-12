using System;
using AudioSynthesis.Bank.Patches;
using AudioSynthesis.Sf2;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank
{
	// Token: 0x0200003C RID: 60
	public class PatchBank : Object
	{
		// Token: 0x06000270 RID: 624 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125429, XrefRangeEnd = 1125473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCustomPatchTypes()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_ClearCustomPatchTypes_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000BEF8 File Offset: 0x0000A0F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125473, XrefRangeEnd = 1125507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PatchBank(IResource bankFile)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PatchBank>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bankFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr__ctor_Public_Void_IResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000BF5C File Offset: 0x0000A15C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125581, RefRangeEnd = 1125583, XrefRangeStart = 1125507, XrefRangeEnd = 1125581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadBank(IResource bankFile)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bankFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125583, XrefRangeEnd = 1125587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Patch GetPatch(int bankNumber, int patchNumber)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bankNumber;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref patchNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_GetPatch_Public_Patch_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Patch>(intPtr3) : null;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000C034 File Offset: 0x0000A234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125587, XrefRangeEnd = 1125591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsBankLoaded(int bankNumber)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bankNumber;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_IsBankLoaded_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000C098 File Offset: 0x0000A298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125699, RefRangeEnd = 1125700, XrefRangeStart = 1125591, XrefRangeEnd = 1125699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadMyBank(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_LoadMyBank_Private_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125773, RefRangeEnd = 1125774, XrefRangeStart = 1125700, XrefRangeEnd = 1125773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSf2(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_LoadSf2_Private_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000C150 File Offset: 0x0000A350
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125801, RefRangeEnd = 1125802, XrefRangeStart = 1125774, XrefRangeEnd = 1125801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Il2CppReferenceArray<Sf2Region>> ReadSf2Instruments(Il2CppReferenceArray<Instrument> instruments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instruments);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_ReadSf2Instruments_Private_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Sf2Region_Il2CppReferenceArray_1_Instrument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Sf2Region>>>(intPtr3) : null;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125847, RefRangeEnd = 1125848, XrefRangeStart = 1125802, XrefRangeEnd = 1125847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadSf2Region(Sf2Region region, Il2CppReferenceArray<Generator> globals, Il2CppReferenceArray<Generator> gens, bool isRelative)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(globals);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gens);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRelative;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_ReadSf2Region_Private_Void_Sf2Region_Il2CppReferenceArray_1_Generator_Il2CppReferenceArray_1_Generator_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000C25C File Offset: 0x0000A45C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125863, RefRangeEnd = 1125865, XrefRangeStart = 1125848, XrefRangeEnd = 1125863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignPatchToBank(Patch patch, int bankNumber, int startRange, int endRange)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(patch);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bankNumber;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startRange;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endRange;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PatchBank.NativeMethodInfoPtr_AssignPatchToBank_Private_Void_Patch_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		// Note: this type is marked as 'beforefieldinit'.
		static PatchBank()
		{
			Il2CppClassPointerStore<PatchBank>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank", "PatchBank");
			PatchBank.NativeFieldInfoPtr_BankVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "BankVersion");
			PatchBank.NativeFieldInfoPtr_DrumBank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "DrumBank");
			PatchBank.NativeFieldInfoPtr_BankSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "BankSize");
			PatchBank.NativeFieldInfoPtr_patchTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "patchTypes");
			PatchBank.NativeFieldInfoPtr_bank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "bank");
			PatchBank.NativeFieldInfoPtr_assets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "assets");
			PatchBank.NativeFieldInfoPtr_bankName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "bankName");
			PatchBank.NativeFieldInfoPtr_comment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, "comment");
			PatchBank.NativeMethodInfoPtr_ClearCustomPatchTypes_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663487);
			PatchBank.NativeMethodInfoPtr__ctor_Public_Void_IResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663488);
			PatchBank.NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663489);
			PatchBank.NativeMethodInfoPtr_GetPatch_Public_Patch_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663490);
			PatchBank.NativeMethodInfoPtr_IsBankLoaded_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663491);
			PatchBank.NativeMethodInfoPtr_LoadMyBank_Private_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663492);
			PatchBank.NativeMethodInfoPtr_LoadSf2_Private_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663493);
			PatchBank.NativeMethodInfoPtr_ReadSf2Instruments_Private_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Sf2Region_Il2CppReferenceArray_1_Instrument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663494);
			PatchBank.NativeMethodInfoPtr_ReadSf2Region_Private_Void_Sf2Region_Il2CppReferenceArray_1_Generator_Il2CppReferenceArray_1_Generator_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663495);
			PatchBank.NativeMethodInfoPtr_AssignPatchToBank_Private_Void_Patch_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PatchBank>.NativeClassPtr, 100663496);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000245C File Offset: 0x0000065C
		public PatchBank(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000C480 File Offset: 0x0000A680
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000C49E File Offset: 0x0000A69E
		public unsafe static float BankVersion
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(PatchBank.NativeFieldInfoPtr_BankVersion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PatchBank.NativeFieldInfoPtr_BankVersion, (void*)(&value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000C4CE File Offset: 0x0000A6CE
		public unsafe static int DrumBank
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PatchBank.NativeFieldInfoPtr_DrumBank, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PatchBank.NativeFieldInfoPtr_DrumBank, (void*)(&value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000C4FE File Offset: 0x0000A6FE
		public unsafe static int BankSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PatchBank.NativeFieldInfoPtr_BankSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PatchBank.NativeFieldInfoPtr_BankSize, (void*)(&value));
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000C510 File Offset: 0x0000A710
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000C53B File Offset: 0x0000A73B
		public unsafe static Dictionary<string, Type> patchTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PatchBank.NativeFieldInfoPtr_patchTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PatchBank.NativeFieldInfoPtr_patchTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000C550 File Offset: 0x0000A750
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000C584 File Offset: 0x0000A784
		public unsafe Dictionary<int, Il2CppReferenceArray<Patch>> bank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_bank);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Il2CppReferenceArray<Patch>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_bank), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
		public unsafe AssetManager assets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_assets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_assets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000C608 File Offset: 0x0000A808
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000C631 File Offset: 0x0000A831
		public unsafe string bankName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_bankName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_bankName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000C658 File Offset: 0x0000A858
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000C681 File Offset: 0x0000A881
		public unsafe string comment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_comment);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PatchBank.NativeFieldInfoPtr_comment), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeFieldInfoPtr_BankVersion;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeFieldInfoPtr_DrumBank;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeFieldInfoPtr_BankSize;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeFieldInfoPtr_patchTypes;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeFieldInfoPtr_bank;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeFieldInfoPtr_assets;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeFieldInfoPtr_bankName;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_comment;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_ClearCustomPatchTypes_Public_Static_Void_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IResource_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_LoadBank_Public_Void_IResource_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_GetPatch_Public_Patch_Int32_Int32_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_IsBankLoaded_Public_Boolean_Int32_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_LoadMyBank_Private_Void_Stream_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_LoadSf2_Private_Void_Stream_0;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeMethodInfoPtr_ReadSf2Instruments_Private_Il2CppReferenceArray_1_Il2CppReferenceArray_1_Sf2Region_Il2CppReferenceArray_1_Instrument_0;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeMethodInfoPtr_ReadSf2Region_Private_Void_Sf2Region_Il2CppReferenceArray_1_Generator_Il2CppReferenceArray_1_Generator_Boolean_0;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeMethodInfoPtr_AssignPatchToBank_Private_Void_Patch_Int32_Int32_Int32_0;
	}
}
