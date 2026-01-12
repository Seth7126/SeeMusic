using System;
using AudioSynthesis.Bank.Descriptors;
using AudioSynthesis.Wave;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000059 RID: 89
	public class SampleGenerator : Generator
	{
		// Token: 0x170001B5 RID: 437
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00014BF4 File Offset: 0x00012DF4
		public unsafe PcmData Samples
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleGenerator.NativeMethodInfoPtr_set_Samples_Public_set_Void_PcmData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00014C50 File Offset: 0x00012E50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126830, RefRangeEnd = 1126831, XrefRangeStart = 1126822, XrefRangeEnd = 1126830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00014C9C File Offset: 0x00012E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126831, XrefRangeEnd = 1126840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SampleGenerator(GeneratorDescriptor description, AssetManager assets)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_AssetManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00014D18 File Offset: 0x00012F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126840, XrefRangeEnd = 1126841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SampleGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00014D88 File Offset: 0x00012F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126841, XrefRangeEnd = 1126848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SampleGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00014E18 File Offset: 0x00013018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126853, RefRangeEnd = 1126854, XrefRangeStart = 1126848, XrefRangeEnd = 1126853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Interpolate(GeneratorParameters generatorParams, Il2CppStructArray<float> blockBuffer, double increment, int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generatorParams);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blockBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref increment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SampleGenerator.NativeMethodInfoPtr_Interpolate_Private_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00014EC4 File Offset: 0x000130C4
		// Note: this type is marked as 'beforefieldinit'.
		static SampleGenerator()
		{
			Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "SampleGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr);
			SampleGenerator.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, "data");
			SampleGenerator.NativeMethodInfoPtr_set_Samples_Public_set_Void_PcmData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663643);
			SampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663644);
			SampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663645);
			SampleGenerator.NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663646);
			SampleGenerator.NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663647);
			SampleGenerator.NativeMethodInfoPtr_Interpolate_Private_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SampleGenerator>.NativeClassPtr, 100663648);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00014F80 File Offset: 0x00013180
		public SampleGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00014F8C File Offset: 0x0001318C
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00014FC0 File Offset: 0x000131C0
		public unsafe PcmData data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleGenerator.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PcmData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SampleGenerator.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_set_Samples_Public_set_Void_PcmData_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_AssetManager_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Single_Double_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Virtual_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_Interpolate_Private_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_Int32_Int32_0;
	}
}
