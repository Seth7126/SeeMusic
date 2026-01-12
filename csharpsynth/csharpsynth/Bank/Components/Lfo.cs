using System;
using AudioSynthesis.Bank.Components.Generators;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x02000056 RID: 86
	public class Lfo : Object
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00013080 File Offset: 0x00011280
		public unsafe double Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_get_Value_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x000130D0 File Offset: 0x000112D0
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00013120 File Offset: 0x00011320
		public unsafe double Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_get_Depth_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_set_Depth_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00013174 File Offset: 0x00011374
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1126753, RefRangeEnd = 1126760, XrefRangeStart = 1126752, XrefRangeEnd = 1126753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuickSetup(int sampleRate, LfoDescriptor lfoInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lfoInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_LfoDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000131E0 File Offset: 0x000113E0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1126761, RefRangeEnd = 1126768, XrefRangeStart = 1126760, XrefRangeEnd = 1126761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Increment(int amount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref amount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_Increment_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00013234 File Offset: 0x00011434
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00013278 File Offset: 0x00011478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126768, XrefRangeEnd = 1126779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Lfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000132D0 File Offset: 0x000114D0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Lfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Lfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Lfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001331C File Offset: 0x0001151C
		// Note: this type is marked as 'beforefieldinit'.
		static Lfo()
		{
			Il2CppClassPointerStore<Lfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components", "Lfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Lfo>.NativeClassPtr);
			Lfo.NativeFieldInfoPtr_lfoState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "lfoState");
			Lfo.NativeFieldInfoPtr_phase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "phase");
			Lfo.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "value");
			Lfo.NativeFieldInfoPtr_increment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "increment");
			Lfo.NativeFieldInfoPtr_frequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "frequency");
			Lfo.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "depth");
			Lfo.NativeFieldInfoPtr_delayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "delayTime");
			Lfo.NativeFieldInfoPtr_generator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Lfo>.NativeClassPtr, "generator");
			Lfo.NativeMethodInfoPtr_get_Value_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663602);
			Lfo.NativeMethodInfoPtr_get_Depth_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663603);
			Lfo.NativeMethodInfoPtr_set_Depth_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663604);
			Lfo.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_LfoDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663605);
			Lfo.NativeMethodInfoPtr_Increment_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663606);
			Lfo.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663607);
			Lfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663608);
			Lfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Lfo>.NativeClassPtr, 100663609);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000245C File Offset: 0x0000065C
		public Lfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001348C File Offset: 0x0001168C
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000134B4 File Offset: 0x000116B4
		public unsafe LfoStateEnum lfoState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_lfoState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_lfoState)) = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000134D8 File Offset: 0x000116D8
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00013500 File Offset: 0x00011700
		public unsafe double phase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_phase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_phase)) = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00013524 File Offset: 0x00011724
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001354C File Offset: 0x0001174C
		public unsafe double value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_value)) = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00013570 File Offset: 0x00011770
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00013598 File Offset: 0x00011798
		public unsafe double increment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_increment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_increment)) = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000135BC File Offset: 0x000117BC
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x000135E4 File Offset: 0x000117E4
		public unsafe double frequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_frequency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_frequency)) = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00013608 File Offset: 0x00011808
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00013630 File Offset: 0x00011830
		public unsafe double depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00013654 File Offset: 0x00011854
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0001367C File Offset: 0x0001187C
		public unsafe int delayTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_delayTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_delayTime)) = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000136A0 File Offset: 0x000118A0
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x000136D4 File Offset: 0x000118D4
		public unsafe Generator generator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_generator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Lfo.NativeFieldInfoPtr_generator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeFieldInfoPtr_lfoState;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeFieldInfoPtr_phase;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeFieldInfoPtr_increment;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeFieldInfoPtr_frequency;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr_delayTime;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeFieldInfoPtr_generator;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Double_0;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_get_Double_0;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeMethodInfoPtr_set_Depth_Public_set_Void_Double_0;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_LfoDescriptor_0;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Void_Int32_0;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
