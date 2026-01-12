using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200002A RID: 42
	public class SoundFontInfo : Object
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009390 File Offset: 0x00007590
		public unsafe string BankName
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontInfo.NativeMethodInfoPtr_get_BankName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000093DC File Offset: 0x000075DC
		public unsafe string Comments
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontInfo.NativeMethodInfoPtr_get_Comments_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00009428 File Offset: 0x00007628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1124857, RefRangeEnd = 1124858, XrefRangeStart = 1124750, XrefRangeEnd = 1124857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SoundFontInfo(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SoundFontInfo.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000948C File Offset: 0x0000768C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124858, XrefRangeEnd = 1124897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SoundFontInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000094E4 File Offset: 0x000076E4
		// Note: this type is marked as 'beforefieldinit'.
		static SoundFontInfo()
		{
			Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "SoundFontInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr);
			SoundFontInfo.NativeFieldInfoPtr_verMajorROM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "verMajorROM");
			SoundFontInfo.NativeFieldInfoPtr_verMinorROM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "verMinorROM");
			SoundFontInfo.NativeFieldInfoPtr_verMajorSF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "verMajorSF");
			SoundFontInfo.NativeFieldInfoPtr_verMinorSF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "verMinorSF");
			SoundFontInfo.NativeFieldInfoPtr_waveTableSoundEngine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "waveTableSoundEngine");
			SoundFontInfo.NativeFieldInfoPtr_bankName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "bankName");
			SoundFontInfo.NativeFieldInfoPtr_dataROM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "dataROM");
			SoundFontInfo.NativeFieldInfoPtr_creationDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "creationDate");
			SoundFontInfo.NativeFieldInfoPtr_author = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "author");
			SoundFontInfo.NativeFieldInfoPtr_targetProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "targetProduct");
			SoundFontInfo.NativeFieldInfoPtr_copyright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "copyright");
			SoundFontInfo.NativeFieldInfoPtr_comments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "comments");
			SoundFontInfo.NativeFieldInfoPtr_tools = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, "tools");
			SoundFontInfo.NativeMethodInfoPtr_get_BankName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, 100663443);
			SoundFontInfo.NativeMethodInfoPtr_get_Comments_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, 100663444);
			SoundFontInfo.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, 100663445);
			SoundFontInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SoundFontInfo>.NativeClassPtr, 100663446);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000245C File Offset: 0x0000065C
		public SoundFontInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00009668 File Offset: 0x00007868
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x00009690 File Offset: 0x00007890
		public unsafe short verMajorROM
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMajorROM);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMajorROM)) = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x000096B4 File Offset: 0x000078B4
		// (set) Token: 0x060001CA RID: 458 RVA: 0x000096DC File Offset: 0x000078DC
		public unsafe short verMinorROM
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMinorROM);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMinorROM)) = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00009700 File Offset: 0x00007900
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00009728 File Offset: 0x00007928
		public unsafe short verMajorSF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMajorSF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMajorSF)) = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000974C File Offset: 0x0000794C
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00009774 File Offset: 0x00007974
		public unsafe short verMinorSF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMinorSF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_verMinorSF)) = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00009798 File Offset: 0x00007998
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x000097C1 File Offset: 0x000079C1
		public unsafe string waveTableSoundEngine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_waveTableSoundEngine);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_waveTableSoundEngine), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000097E8 File Offset: 0x000079E8
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00009811 File Offset: 0x00007A11
		public unsafe string bankName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_bankName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_bankName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00009838 File Offset: 0x00007A38
		// (set) Token: 0x060001D4 RID: 468 RVA: 0x00009861 File Offset: 0x00007A61
		public unsafe string dataROM
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_dataROM);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_dataROM), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00009888 File Offset: 0x00007A88
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x000098B1 File Offset: 0x00007AB1
		public unsafe string creationDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_creationDate);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_creationDate), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x000098D8 File Offset: 0x00007AD8
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x00009901 File Offset: 0x00007B01
		public unsafe string author
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_author);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_author), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x00009928 File Offset: 0x00007B28
		// (set) Token: 0x060001DA RID: 474 RVA: 0x00009951 File Offset: 0x00007B51
		public unsafe string targetProduct
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_targetProduct);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_targetProduct), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00009978 File Offset: 0x00007B78
		// (set) Token: 0x060001DC RID: 476 RVA: 0x000099A1 File Offset: 0x00007BA1
		public unsafe string copyright
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_copyright);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_copyright), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001DD RID: 477 RVA: 0x000099C8 File Offset: 0x00007BC8
		// (set) Token: 0x060001DE RID: 478 RVA: 0x000099F1 File Offset: 0x00007BF1
		public unsafe string comments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_comments);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_comments), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00009A18 File Offset: 0x00007C18
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x00009A41 File Offset: 0x00007C41
		public unsafe string tools
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_tools);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SoundFontInfo.NativeFieldInfoPtr_tools), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_verMajorROM;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_verMinorROM;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_verMajorSF;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_verMinorSF;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_waveTableSoundEngine;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_bankName;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_dataROM;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_creationDate;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_author;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_targetProduct;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_copyright;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_comments;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_tools;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_get_BankName_Public_get_String_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_get_Comments_Public_get_String_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
