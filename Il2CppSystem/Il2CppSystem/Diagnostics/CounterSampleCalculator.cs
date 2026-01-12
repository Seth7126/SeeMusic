using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200038D RID: 909
	public static class CounterSampleCalculator : Object
	{
		// Token: 0x06003338 RID: 13112 RVA: 0x001041E8 File Offset: 0x001023E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619964, XrefRangeEnd = 619967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeCounterValue(CounterSample newSample)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newSample;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSampleCalculator.NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x0010423C File Offset: 0x0010243C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619967, XrefRangeEnd = 619970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ComputeCounterValue(CounterSample oldSample, CounterSample newSample)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldSample;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newSample;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSampleCalculator.NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_CounterSample_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x001042A4 File Offset: 0x001024A4
		// Note: this type is marked as 'beforefieldinit'.
		static CounterSampleCalculator()
		{
			Il2CppClassPointerStore<CounterSampleCalculator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "CounterSampleCalculator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CounterSampleCalculator>.NativeClassPtr);
			CounterSampleCalculator.NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSampleCalculator>.NativeClassPtr, 100669612);
			CounterSampleCalculator.NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSampleCalculator>.NativeClassPtr, 100669613);
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x0000257C File Offset: 0x0000077C
		public CounterSampleCalculator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027B0 RID: 10160
		private static readonly IntPtr NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_0;

		// Token: 0x040027B1 RID: 10161
		private static readonly IntPtr NativeMethodInfoPtr_ComputeCounterValue_Public_Static_Single_CounterSample_CounterSample_0;
	}
}
