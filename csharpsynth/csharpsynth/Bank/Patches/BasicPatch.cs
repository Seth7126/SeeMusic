using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Synthesis;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace AudioSynthesis.Bank.Patches
{
	// Token: 0x0200003E RID: 62
	public class BasicPatch : Patch
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000CFBC File Offset: 0x0000B1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125893, XrefRangeEnd = 1125896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Start(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000D030 File Offset: 0x0000B230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125896, XrefRangeEnd = 1125898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop(VoiceParameters voiceparams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(voiceparams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000D094 File Offset: 0x0000B294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125898, XrefRangeEnd = 1125907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D120 File Offset: 0x0000B320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1125907, XrefRangeEnd = 1125913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D19C File Offset: 0x0000B39C
		// Note: this type is marked as 'beforefieldinit'.
		static BasicPatch()
		{
			Il2CppClassPointerStore<BasicPatch>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Patches", "BasicPatch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr);
			BasicPatch.NativeFieldInfoPtr_gen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, "gen");
			BasicPatch.NativeFieldInfoPtr_env = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, "env");
			BasicPatch.NativeFieldInfoPtr_lfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, "lfo");
			BasicPatch.NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, 100663509);
			BasicPatch.NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, 100663510);
			BasicPatch.NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, 100663511);
			BasicPatch.NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicPatch>.NativeClassPtr, 100663512);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D258 File Offset: 0x0000B458
		public BasicPatch(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000D264 File Offset: 0x0000B464
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000D298 File Offset: 0x0000B498
		public unsafe Generator gen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_gen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_gen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
		public unsafe EnvelopeDescriptor env
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_env);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnvelopeDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_env), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000D31C File Offset: 0x0000B51C
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000D350 File Offset: 0x0000B550
		public unsafe LfoDescriptor lfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_lfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LfoDescriptor>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicPatch.NativeFieldInfoPtr_lfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_gen;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_env;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeFieldInfoPtr_lfo;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Boolean_VoiceParameters_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_VoiceParameters_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Void_VoiceParameters_Int32_Int32_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Virtual_Void_DescriptorList_AssetManager_0;
	}
}
