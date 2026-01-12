using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200005C RID: 92
	public class SquareGenerator : Generator
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x00015388 File Offset: 0x00013588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126887, XrefRangeEnd = 1126891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SquareGenerator(GeneratorDescriptor description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SquareGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000153EC File Offset: 0x000135EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126891, XrefRangeEnd = 1126896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SquareGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001545C File Offset: 0x0001365C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126896, XrefRangeEnd = 1126905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SquareGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x000154EC File Offset: 0x000136EC
		// Note: this type is marked as 'beforefieldinit'.
		static SquareGenerator()
		{
			Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "SquareGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr);
			SquareGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr, 100663655);
			SquareGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr, 100663656);
			SquareGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SquareGenerator>.NativeClassPtr, 100663657);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00014F80 File Offset: 0x00013180
		public SquareGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;
	}
}
