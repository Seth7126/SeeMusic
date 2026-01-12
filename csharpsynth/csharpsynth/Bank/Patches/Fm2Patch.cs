using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x0200003F RID: 63
	public class Fm2Patch : Patch
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000D378 File Offset: 0x0000B578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125913, XrefRangeEnd = 1125916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Fm2Patch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000D3EC File Offset: 0x0000B5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125916, XrefRangeEnd = 1125920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Fm2Patch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000D450 File Offset: 0x0000B650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125920, XrefRangeEnd = 1125934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Process(VoiceParameters voiceparams, int startIndex, int endIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Fm2Patch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D4DC File Offset: 0x0000B6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125934, XrefRangeEnd = 1125982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Load(DescriptorList description, AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Fm2Patch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D558 File Offset: 0x0000B758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125982, XrefRangeEnd = 1125986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Fm2Patch.SyncMode GetSyncModeFromString(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Fm2Patch.NativeMethodInfoPtr_GetSyncModeFromString_Public_Static_SyncMode_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		// Note: this type is marked as 'beforefieldinit'.
		static Fm2Patch()
		{
			Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "Fm2Patch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr);
			Fm2Patch.NativeFieldInfoPtr_sync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "sync");
			Fm2Patch.NativeFieldInfoPtr_mIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "mIndex");
			Fm2Patch.NativeFieldInfoPtr_cIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "cIndex");
			Fm2Patch.NativeFieldInfoPtr_feedBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "feedBack");
			Fm2Patch.NativeFieldInfoPtr_cGen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "cGen");
			Fm2Patch.NativeFieldInfoPtr_mGen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "mGen");
			Fm2Patch.NativeFieldInfoPtr_cEnv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "cEnv");
			Fm2Patch.NativeFieldInfoPtr_mEnv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "mEnv");
			Fm2Patch.NativeFieldInfoPtr_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, "lfo");
			Fm2Patch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, 100663513);
			Fm2Patch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, 100663514);
			Fm2Patch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, 100663515);
			Fm2Patch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, 100663516);
			Fm2Patch.NativeMethodInfoPtr_GetSyncModeFromString_Public_Static_SyncMode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Fm2Patch>.NativeClassPtr, 100663517);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000D258 File Offset: 0x0000B458
		public Fm2Patch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000D720 File Offset: 0x0000B920
		public unsafe Fm2Patch.SyncMode sync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_sync);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_sync)) = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000D744 File Offset: 0x0000B944
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x0000D76C File Offset: 0x0000B96C
		public unsafe double mIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mIndex)) = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000D790 File Offset: 0x0000B990
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
		public unsafe double cIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cIndex)) = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000D7DC File Offset: 0x0000B9DC
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000D804 File Offset: 0x0000BA04
		public unsafe double feedBack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_feedBack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_feedBack)) = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000D828 File Offset: 0x0000BA28
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public unsafe Generator cGen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cGen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cGen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000D884 File Offset: 0x0000BA84
		// (set) Token: 0x060002CC RID: 716 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		public unsafe Generator mGen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mGen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mGen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000D8E0 File Offset: 0x0000BAE0
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000D914 File Offset: 0x0000BB14
		public unsafe EnvelopeDescriptor cEnv
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cEnv);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_cEnv), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000D93C File Offset: 0x0000BB3C
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000D970 File Offset: 0x0000BB70
		public unsafe EnvelopeDescriptor mEnv
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mEnv);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_mEnv), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000D998 File Offset: 0x0000BB98
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000D9CC File Offset: 0x0000BBCC
		public unsafe LfoDescriptor lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Fm2Patch.NativeFieldInfoPtr_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeFieldInfoPtr_sync;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeFieldInfoPtr_mIndex;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeFieldInfoPtr_cIndex;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeFieldInfoPtr_feedBack;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeFieldInfoPtr_cGen;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeFieldInfoPtr_mGen;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_cEnv;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_mEnv;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_lfo;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_GetSyncModeFromString_Public_Static_SyncMode_String_0;

		// Token: 0x02000040 RID: 64
		public enum SyncMode
		{
			// Token: 0x0400027A RID: 634
			Soft,
			// Token: 0x0400027B RID: 635
			Hard
		}
	}
}
