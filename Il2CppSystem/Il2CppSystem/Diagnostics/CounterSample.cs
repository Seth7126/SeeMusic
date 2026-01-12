using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200038C RID: 908
	[StructLayout(2)]
	public struct CounterSample
	{
		// Token: 0x06003325 RID: 13093 RVA: 0x00103AB0 File Offset: 0x00101CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619919, XrefRangeEnd = 619922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterSample(long rawValue, long baseValue, long counterFrequency, long systemFrequency, long timeStamp, long timeStamp100nSec, PerformanceCounterType counterType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rawValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterFrequency;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref systemFrequency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeStamp;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeStamp100nSec;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x00103B68 File Offset: 0x00101D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619922, XrefRangeEnd = 619925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CounterSample(long rawValue, long baseValue, long counterFrequency, long systemFrequency, long timeStamp, long timeStamp100nSec, PerformanceCounterType counterType, long counterTimeStamp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rawValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterFrequency;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref systemFrequency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeStamp;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeStamp100nSec;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterType;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref counterTimeStamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_Int64_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06003327 RID: 13095 RVA: 0x00103C34 File Offset: 0x00101E34
		public unsafe long BaseValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619925, XrefRangeEnd = 619928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_BaseValue_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06003328 RID: 13096 RVA: 0x00103C78 File Offset: 0x00101E78
		public unsafe long CounterFrequency
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619928, XrefRangeEnd = 619931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_CounterFrequency_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x00103CBC File Offset: 0x00101EBC
		public unsafe long CounterTimeStamp
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619931, XrefRangeEnd = 619934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_CounterTimeStamp_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x0600332A RID: 13098 RVA: 0x00103D00 File Offset: 0x00101F00
		public unsafe PerformanceCounterType CounterType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619934, XrefRangeEnd = 619937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x00103D44 File Offset: 0x00101F44
		public unsafe long RawValue
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619937, XrefRangeEnd = 619940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x00103D88 File Offset: 0x00101F88
		public unsafe long SystemFrequency
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619940, XrefRangeEnd = 619943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_SystemFrequency_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x0600332D RID: 13101 RVA: 0x00103DCC File Offset: 0x00101FCC
		public unsafe long TimeStamp
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619943, XrefRangeEnd = 619946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_TimeStamp_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x0600332E RID: 13102 RVA: 0x00103E10 File Offset: 0x00102010
		public unsafe long TimeStamp100nSec
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619946, XrefRangeEnd = 619949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_get_TimeStamp100nSec_Public_get_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x00103E54 File Offset: 0x00102054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619949, XrefRangeEnd = 619952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Calculate(CounterSample counterSample)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref counterSample;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x00103EA8 File Offset: 0x001020A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619952, XrefRangeEnd = 619955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Calculate(CounterSample counterSample, CounterSample nextCounterSample)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref counterSample;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextCounterSample;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_CounterSample_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x00103F10 File Offset: 0x00102110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619955, XrefRangeEnd = 619958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CounterSample sample)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sample;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_Equals_Public_Boolean_CounterSample_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00103F64 File Offset: 0x00102164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619958, XrefRangeEnd = 619961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(CounterSample a, CounterSample b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CounterSample_CounterSample_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x00103FCC File Offset: 0x001021CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619961, XrefRangeEnd = 619964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(CounterSample a, CounterSample b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CounterSample.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CounterSample_CounterSample_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x00104034 File Offset: 0x00102234
		// Note: this type is marked as 'beforefieldinit'.
		static CounterSample()
		{
			Il2CppClassPointerStore<CounterSample>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "CounterSample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CounterSample>.NativeClassPtr);
			CounterSample.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, "Empty");
			CounterSample.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669597);
			CounterSample.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669598);
			CounterSample.NativeMethodInfoPtr_get_BaseValue_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669599);
			CounterSample.NativeMethodInfoPtr_get_CounterFrequency_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669600);
			CounterSample.NativeMethodInfoPtr_get_CounterTimeStamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669601);
			CounterSample.NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669602);
			CounterSample.NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669603);
			CounterSample.NativeMethodInfoPtr_get_SystemFrequency_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669604);
			CounterSample.NativeMethodInfoPtr_get_TimeStamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669605);
			CounterSample.NativeMethodInfoPtr_get_TimeStamp100nSec_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669606);
			CounterSample.NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669607);
			CounterSample.NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669608);
			CounterSample.NativeMethodInfoPtr_Equals_Public_Boolean_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669609);
			CounterSample.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CounterSample_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669610);
			CounterSample.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CounterSample_CounterSample_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, 100669611);
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x001041A4 File Offset: 0x001023A4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CounterSample>.NativeClassPtr, ref this));
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06003336 RID: 13110 RVA: 0x001041B8 File Offset: 0x001023B8
		// (set) Token: 0x06003337 RID: 13111 RVA: 0x001041D6 File Offset: 0x001023D6
		public unsafe static CounterSample Empty
		{
			get
			{
				CounterSample counterSample;
				IL2CPP.il2cpp_field_static_get_value(CounterSample.NativeFieldInfoPtr_Empty, (void*)(&counterSample));
				return counterSample;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CounterSample.NativeFieldInfoPtr_Empty, (void*)(&value));
			}
		}

		// Token: 0x040027A0 RID: 10144
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x040027A1 RID: 10145
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_0;

		// Token: 0x040027A2 RID: 10146
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int64_Int64_Int64_Int64_Int64_PerformanceCounterType_Int64_0;

		// Token: 0x040027A3 RID: 10147
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseValue_Public_get_Int64_0;

		// Token: 0x040027A4 RID: 10148
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterFrequency_Public_get_Int64_0;

		// Token: 0x040027A5 RID: 10149
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterTimeStamp_Public_get_Int64_0;

		// Token: 0x040027A6 RID: 10150
		private static readonly IntPtr NativeMethodInfoPtr_get_CounterType_Public_get_PerformanceCounterType_0;

		// Token: 0x040027A7 RID: 10151
		private static readonly IntPtr NativeMethodInfoPtr_get_RawValue_Public_get_Int64_0;

		// Token: 0x040027A8 RID: 10152
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemFrequency_Public_get_Int64_0;

		// Token: 0x040027A9 RID: 10153
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeStamp_Public_get_Int64_0;

		// Token: 0x040027AA RID: 10154
		private static readonly IntPtr NativeMethodInfoPtr_get_TimeStamp100nSec_Public_get_Int64_0;

		// Token: 0x040027AB RID: 10155
		private static readonly IntPtr NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_0;

		// Token: 0x040027AC RID: 10156
		private static readonly IntPtr NativeMethodInfoPtr_Calculate_Public_Static_Single_CounterSample_CounterSample_0;

		// Token: 0x040027AD RID: 10157
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_CounterSample_0;

		// Token: 0x040027AE RID: 10158
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_CounterSample_CounterSample_0;

		// Token: 0x040027AF RID: 10159
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_CounterSample_CounterSample_0;
	}
}
