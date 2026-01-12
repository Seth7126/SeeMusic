using System;
using AudioSynthesis.Sf2;
using AudioSynthesis.Wave;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank
{
	// Token: 0x0200003D RID: 61
	public class SampleDataAsset : Object
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		public unsafe int SampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000C744 File Offset: 0x0000A944
		public unsafe short RootKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000C794 File Offset: 0x0000A994
		public unsafe short Tune
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		public unsafe double Start
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_Start_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000C834 File Offset: 0x0000AA34
		public unsafe double End
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_End_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000C884 File Offset: 0x0000AA84
		public unsafe double LoopStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_LoopStart_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000C8D4 File Offset: 0x0000AAD4
		public unsafe double LoopEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_LoopEnd_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000C924 File Offset: 0x0000AB24
		public unsafe PcmData SampleData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr_get_SampleData_Public_get_PcmData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PcmData>(intPtr3) : null;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000C97C File Offset: 0x0000AB7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125879, RefRangeEnd = 1125880, XrefRangeStart = 1125865, XrefRangeEnd = 1125879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleDataAsset(int size, BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr__ctor_Public_Void_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125880, XrefRangeEnd = 1125885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleDataAsset(SampleHeader sample, SoundFontSampleData sampleData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sample);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampleData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleDataAsset.NativeMethodInfoPtr__ctor_Public_Void_SampleHeader_SoundFontSampleData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000CA70 File Offset: 0x0000AC70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125885, XrefRangeEnd = 1125893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SampleDataAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000CAC8 File Offset: 0x0000ACC8
		// Note: this type is marked as 'beforefieldinit'.
		static SampleDataAsset()
		{
			Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank", "SampleDataAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr);
			SampleDataAsset.NativeFieldInfoPtr_assetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "assetName");
			SampleDataAsset.NativeFieldInfoPtr_audioChannels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "audioChannels");
			SampleDataAsset.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "sampleRate");
			SampleDataAsset.NativeFieldInfoPtr_rootKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "rootKey");
			SampleDataAsset.NativeFieldInfoPtr_tune = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "tune");
			SampleDataAsset.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "start");
			SampleDataAsset.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "end");
			SampleDataAsset.NativeFieldInfoPtr_loopStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "loopStart");
			SampleDataAsset.NativeFieldInfoPtr_loopEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "loopEnd");
			SampleDataAsset.NativeFieldInfoPtr_sampleData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, "sampleData");
			SampleDataAsset.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663497);
			SampleDataAsset.NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663498);
			SampleDataAsset.NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663499);
			SampleDataAsset.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663500);
			SampleDataAsset.NativeMethodInfoPtr_get_Start_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663501);
			SampleDataAsset.NativeMethodInfoPtr_get_End_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663502);
			SampleDataAsset.NativeMethodInfoPtr_get_LoopStart_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663503);
			SampleDataAsset.NativeMethodInfoPtr_get_LoopEnd_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663504);
			SampleDataAsset.NativeMethodInfoPtr_get_SampleData_Public_get_PcmData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663505);
			SampleDataAsset.NativeMethodInfoPtr__ctor_Public_Void_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663506);
			SampleDataAsset.NativeMethodInfoPtr__ctor_Public_Void_SampleHeader_SoundFontSampleData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663507);
			SampleDataAsset.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleDataAsset>.NativeClassPtr, 100663508);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000245C File Offset: 0x0000065C
		public SampleDataAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000CCD9 File Offset: 0x0000AED9
		public unsafe string assetName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_assetName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_assetName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000CD00 File Offset: 0x0000AF00
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000CD28 File Offset: 0x0000AF28
		public unsafe int audioChannels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_audioChannels);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_audioChannels)) = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000CD74 File Offset: 0x0000AF74
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000CD98 File Offset: 0x0000AF98
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		public unsafe short rootKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_rootKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_rootKey)) = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000CDE4 File Offset: 0x0000AFE4
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000CE0C File Offset: 0x0000B00C
		public unsafe short tune
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_tune);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_tune)) = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000CE30 File Offset: 0x0000B030
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000CE58 File Offset: 0x0000B058
		public unsafe double start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000CE7C File Offset: 0x0000B07C
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000CEA4 File Offset: 0x0000B0A4
		public unsafe double end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000CEC8 File Offset: 0x0000B0C8
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		public unsafe double loopStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_loopStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_loopStart)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000CF14 File Offset: 0x0000B114
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public unsafe double loopEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_loopEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_loopEnd)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000CF60 File Offset: 0x0000B160
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000CF94 File Offset: 0x0000B194
		public unsafe PcmData sampleData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_sampleData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PcmData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleDataAsset.NativeFieldInfoPtr_sampleData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_assetName;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_audioChannels;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_rootKey;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_tune;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_loopStart;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_loopEnd;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_sampleData;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleRate_Public_get_Int32_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_get_Tune_Public_get_Int16_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_get_Start_Public_get_Double_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_get_End_Public_get_Double_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopStart_Public_get_Double_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopEnd_Public_get_Double_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_get_SampleData_Public_get_PcmData_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_BinaryReader_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SampleHeader_SoundFontSampleData_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
