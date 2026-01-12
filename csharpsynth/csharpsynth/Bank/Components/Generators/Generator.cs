using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000057 RID: 87
	public class Generator : Object
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x000136FC File Offset: 0x000118FC
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x0001374C File Offset: 0x0001194C
		public unsafe LoopModeEnum LoopMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_LoopMode_Public_get_LoopModeEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_LoopMode_Public_set_Void_LoopModeEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000137A0 File Offset: 0x000119A0
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000137F0 File Offset: 0x000119F0
		public unsafe double LoopStartPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_LoopStartPhase_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_LoopStartPhase_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00013844 File Offset: 0x00011A44
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00013894 File Offset: 0x00011A94
		public unsafe double LoopEndPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_LoopEndPhase_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_LoopEndPhase_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000138E8 File Offset: 0x00011AE8
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00013938 File Offset: 0x00011B38
		public unsafe double StartPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_StartPhase_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_StartPhase_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0001398C File Offset: 0x00011B8C
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x000139DC File Offset: 0x00011BDC
		public unsafe double EndPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_EndPhase_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_EndPhase_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00013A30 File Offset: 0x00011C30
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00013A80 File Offset: 0x00011C80
		public unsafe double Offset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_Offset_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_Offset_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00013AD4 File Offset: 0x00011CD4
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00013B24 File Offset: 0x00011D24
		public unsafe double Period
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_Period_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_Period_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00013B78 File Offset: 0x00011D78
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00013BC8 File Offset: 0x00011DC8
		public unsafe double Frequency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_Frequency_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_Frequency_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00013C1C File Offset: 0x00011E1C
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00013C6C File Offset: 0x00011E6C
		public unsafe short RootKey
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_RootKey_Public_set_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00013CC0 File Offset: 0x00011EC0
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00013D10 File Offset: 0x00011F10
		public unsafe short KeyTrack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_KeyTrack_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_KeyTrack_Public_set_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00013D64 File Offset: 0x00011F64
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00013DB4 File Offset: 0x00011FB4
		public unsafe short VelocityTrack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_VelocityTrack_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844063, RefRangeEnd = 844066, XrefRangeStart = 844063, XrefRangeEnd = 844066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_VelocityTrack_Public_set_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00013E08 File Offset: 0x00012008
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00013E58 File Offset: 0x00012058
		public unsafe short Tune
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_set_Tune_Public_set_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00013EAC File Offset: 0x000120AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126779, XrefRangeEnd = 1126780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Generator(GeneratorDescriptor description)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Generator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00013F10 File Offset: 0x00012110
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126780, RefRangeEnd = 1126783, XrefRangeStart = 1126780, XrefRangeEnd = 1126780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(GeneratorParameters generatorParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generatorParams);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Generator.NativeMethodInfoPtr_Release_Public_Void_GeneratorParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00013F6C File Offset: 0x0001216C
		[CallerCount(0)]
		public unsafe virtual float GetValue(double phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Generator.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00013FDC File Offset: 0x000121DC
		[CallerCount(0)]
		public unsafe virtual void GetValues(GeneratorParameters generatorParams, Il2CppStructArray<float> blockBuffer, double increment)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Generator.NativeMethodInfoPtr_GetValues_Public_Abstract_Virtual_New_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001406C File Offset: 0x0001226C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126783, XrefRangeEnd = 1126795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Generator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000140C4 File Offset: 0x000122C4
		// Note: this type is marked as 'beforefieldinit'.
		static Generator()
		{
			Il2CppClassPointerStore<Generator>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "Generator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Generator>.NativeClassPtr);
			Generator.NativeFieldInfoPtr_DefaultSine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "DefaultSine");
			Generator.NativeFieldInfoPtr_DefaultSaw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "DefaultSaw");
			Generator.NativeFieldInfoPtr_DefaultSquare = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "DefaultSquare");
			Generator.NativeFieldInfoPtr_DefaultTriangle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "DefaultTriangle");
			Generator.NativeFieldInfoPtr_loopMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "loopMethod");
			Generator.NativeFieldInfoPtr_loopStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "loopStart");
			Generator.NativeFieldInfoPtr_loopEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "loopEnd");
			Generator.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "start");
			Generator.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "end");
			Generator.NativeFieldInfoPtr_startOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "startOffset");
			Generator.NativeFieldInfoPtr_genPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "genPeriod");
			Generator.NativeFieldInfoPtr_freq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "freq");
			Generator.NativeFieldInfoPtr_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "root");
			Generator.NativeFieldInfoPtr_noteTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "noteTrack");
			Generator.NativeFieldInfoPtr_velTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "velTrack");
			Generator.NativeFieldInfoPtr_tuneCents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Generator>.NativeClassPtr, "tuneCents");
			Generator.NativeMethodInfoPtr_get_LoopMode_Public_get_LoopModeEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663610);
			Generator.NativeMethodInfoPtr_set_LoopMode_Public_set_Void_LoopModeEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663611);
			Generator.NativeMethodInfoPtr_get_LoopStartPhase_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663612);
			Generator.NativeMethodInfoPtr_set_LoopStartPhase_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663613);
			Generator.NativeMethodInfoPtr_get_LoopEndPhase_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663614);
			Generator.NativeMethodInfoPtr_set_LoopEndPhase_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663615);
			Generator.NativeMethodInfoPtr_get_StartPhase_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663616);
			Generator.NativeMethodInfoPtr_set_StartPhase_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663617);
			Generator.NativeMethodInfoPtr_get_EndPhase_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663618);
			Generator.NativeMethodInfoPtr_set_EndPhase_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663619);
			Generator.NativeMethodInfoPtr_get_Offset_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663620);
			Generator.NativeMethodInfoPtr_set_Offset_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663621);
			Generator.NativeMethodInfoPtr_get_Period_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663622);
			Generator.NativeMethodInfoPtr_set_Period_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663623);
			Generator.NativeMethodInfoPtr_get_Frequency_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663624);
			Generator.NativeMethodInfoPtr_set_Frequency_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663625);
			Generator.NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663626);
			Generator.NativeMethodInfoPtr_set_RootKey_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663627);
			Generator.NativeMethodInfoPtr_get_KeyTrack_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663628);
			Generator.NativeMethodInfoPtr_set_KeyTrack_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663629);
			Generator.NativeMethodInfoPtr_get_VelocityTrack_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663630);
			Generator.NativeMethodInfoPtr_set_VelocityTrack_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663631);
			Generator.NativeMethodInfoPtr_get_Tune_Public_get_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663632);
			Generator.NativeMethodInfoPtr_set_Tune_Public_set_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663633);
			Generator.NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663634);
			Generator.NativeMethodInfoPtr_Release_Public_Void_GeneratorParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663635);
			Generator.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663636);
			Generator.NativeMethodInfoPtr_GetValues_Public_Abstract_Virtual_New_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663637);
			Generator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Generator>.NativeClassPtr, 100663638);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000245C File Offset: 0x0000065C
		public Generator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00014478 File Offset: 0x00012678
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000144A3 File Offset: 0x000126A3
		public unsafe static SineGenerator DefaultSine
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Generator.NativeFieldInfoPtr_DefaultSine, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SineGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Generator.NativeFieldInfoPtr_DefaultSine, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000144B8 File Offset: 0x000126B8
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000144E3 File Offset: 0x000126E3
		public unsafe static SawGenerator DefaultSaw
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Generator.NativeFieldInfoPtr_DefaultSaw, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SawGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Generator.NativeFieldInfoPtr_DefaultSaw, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000144F8 File Offset: 0x000126F8
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00014523 File Offset: 0x00012723
		public unsafe static SquareGenerator DefaultSquare
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Generator.NativeFieldInfoPtr_DefaultSquare, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SquareGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Generator.NativeFieldInfoPtr_DefaultSquare, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00014538 File Offset: 0x00012738
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00014563 File Offset: 0x00012763
		public unsafe static TriangleGenerator DefaultTriangle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Generator.NativeFieldInfoPtr_DefaultTriangle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TriangleGenerator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Generator.NativeFieldInfoPtr_DefaultTriangle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00014578 File Offset: 0x00012778
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000145A0 File Offset: 0x000127A0
		public unsafe LoopModeEnum loopMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopMethod)) = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000145C4 File Offset: 0x000127C4
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000145EC File Offset: 0x000127EC
		public unsafe double loopStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopStart)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00014610 File Offset: 0x00012810
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00014638 File Offset: 0x00012838
		public unsafe double loopEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_loopEnd)) = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0001465C File Offset: 0x0001285C
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00014684 File Offset: 0x00012884
		public unsafe double start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_start)) = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000146A8 File Offset: 0x000128A8
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000146D0 File Offset: 0x000128D0
		public unsafe double end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_end)) = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000146F4 File Offset: 0x000128F4
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0001471C File Offset: 0x0001291C
		public unsafe double startOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_startOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_startOffset)) = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00014740 File Offset: 0x00012940
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00014768 File Offset: 0x00012968
		public unsafe double genPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_genPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_genPeriod)) = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0001478C File Offset: 0x0001298C
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x000147B4 File Offset: 0x000129B4
		public unsafe double freq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_freq);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_freq)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x000147D8 File Offset: 0x000129D8
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00014800 File Offset: 0x00012A00
		public unsafe short root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_root);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_root)) = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00014824 File Offset: 0x00012A24
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0001484C File Offset: 0x00012A4C
		public unsafe short noteTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_noteTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_noteTrack)) = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00014870 File Offset: 0x00012A70
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00014898 File Offset: 0x00012A98
		public unsafe short velTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_velTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_velTrack)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x000148BC File Offset: 0x00012ABC
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x000148E4 File Offset: 0x00012AE4
		public unsafe short tuneCents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_tuneCents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Generator.NativeFieldInfoPtr_tuneCents)) = value;
			}
		}

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_DefaultSine;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_DefaultSaw;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_DefaultSquare;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_DefaultTriangle;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_loopMethod;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_loopStart;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_loopEnd;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr_start;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr_end;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr_startOffset;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr_genPeriod;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeFieldInfoPtr_freq;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeFieldInfoPtr_root;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeFieldInfoPtr_noteTrack;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeFieldInfoPtr_velTrack;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeFieldInfoPtr_tuneCents;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopMode_Public_get_LoopModeEnum_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_set_LoopMode_Public_set_Void_LoopModeEnum_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopStartPhase_Public_get_Double_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_set_LoopStartPhase_Public_set_Void_Double_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_get_LoopEndPhase_Public_get_Double_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_set_LoopEndPhase_Public_set_Void_Double_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_get_StartPhase_Public_get_Double_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_set_StartPhase_Public_set_Void_Double_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_get_EndPhase_Public_get_Double_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_set_EndPhase_Public_set_Void_Double_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_get_Offset_Public_get_Double_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_set_Offset_Public_set_Void_Double_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_get_Period_Public_get_Double_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_set_Period_Public_set_Void_Double_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_get_Frequency_Public_get_Double_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_set_Frequency_Public_set_Void_Double_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_get_RootKey_Public_get_Int16_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_set_RootKey_Public_set_Void_Int16_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_get_KeyTrack_Public_get_Int16_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_set_KeyTrack_Public_set_Void_Int16_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_get_VelocityTrack_Public_get_Int16_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_set_VelocityTrack_Public_set_Void_Int16_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_get_Tune_Public_get_Int16_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_set_Tune_Public_set_Void_Int16_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GeneratorDescriptor_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_GeneratorParameters_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Single_Double_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_GetValues_Public_Abstract_Virtual_New_Void_GeneratorParameters_Il2CppStructArray_1_Single_Double_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
