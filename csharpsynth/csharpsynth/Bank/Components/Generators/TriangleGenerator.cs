using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x0200005D RID: 93
	public class TriangleGenerator : Generator
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x00015558 File Offset: 0x00013758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126905, XrefRangeEnd = 1126909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TriangleGenerator(GeneratorDescriptor description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TriangleGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x000155BC File Offset: 0x000137BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126909, XrefRangeEnd = 1126913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TriangleGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001562C File Offset: 0x0001382C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126913, XrefRangeEnd = 1126921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TriangleGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000156BC File Offset: 0x000138BC
		// Note: this type is marked as 'beforefieldinit'.
		static TriangleGenerator()
		{
			Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "TriangleGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr);
			TriangleGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr, 100663658);
			TriangleGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr, 100663659);
			TriangleGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TriangleGenerator>.NativeClassPtr, 100663660);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014F80 File Offset: 0x00013180
		public TriangleGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;
	}
}
