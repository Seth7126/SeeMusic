using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200005A RID: 90
	public class SawGenerator : Generator
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x00014FE8 File Offset: 0x000131E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126854, XrefRangeEnd = 1126858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SawGenerator(GeneratorDescriptor description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SawGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SawGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001504C File Offset: 0x0001324C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126858, XrefRangeEnd = 1126862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SawGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000150BC File Offset: 0x000132BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126862, XrefRangeEnd = 1126870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetValues(GeneratorParameters generatorParams, Il2CppStructArray<float> blockBuffer, double increment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generatorParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blockBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref increment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SawGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001514C File Offset: 0x0001334C
		// Note: this type is marked as 'beforefieldinit'.
		static SawGenerator()
		{
			Il2CppClassPointerStore<SawGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "SawGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SawGenerator>.NativeClassPtr);
			SawGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SawGenerator>.NativeClassPtr, 100663649);
			SawGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SawGenerator>.NativeClassPtr, 100663650);
			SawGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SawGenerator>.NativeClassPtr, 100663651);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00014F80 File Offset: 0x00013180
		public SawGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;
	}
}
