using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200005E RID: 94
	public class WhiteNoiseGenerator : Generator
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x00015728 File Offset: 0x00013928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126921, XrefRangeEnd = 1126925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WhiteNoiseGenerator(GeneratorDescriptor description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WhiteNoiseGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001578C File Offset: 0x0001398C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126925, XrefRangeEnd = 1126929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WhiteNoiseGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x000157FC File Offset: 0x000139FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126929, XrefRangeEnd = 1126938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WhiteNoiseGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001588C File Offset: 0x00013A8C
		// Note: this type is marked as 'beforefieldinit'.
		static WhiteNoiseGenerator()
		{
			Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "WhiteNoiseGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr);
			WhiteNoiseGenerator.NativeFieldInfoPtr_random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr, "random");
			WhiteNoiseGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr, 100663661);
			WhiteNoiseGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr, 100663662);
			WhiteNoiseGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WhiteNoiseGenerator>.NativeClassPtr, 100663663);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00014F80 File Offset: 0x00013180
		public WhiteNoiseGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001590C File Offset: 0x00013B0C
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00015937 File Offset: 0x00013B37
		public unsafe static Random random
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WhiteNoiseGenerator.NativeFieldInfoPtr_random, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WhiteNoiseGenerator.NativeFieldInfoPtr_random, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeFieldInfoPtr_random;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;
	}
}
