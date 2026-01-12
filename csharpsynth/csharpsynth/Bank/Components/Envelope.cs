using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x02000053 RID: 83
	public class Envelope : Object
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00011CF4 File Offset: 0x0000FEF4
		public unsafe float Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_get_Value_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00011D44 File Offset: 0x0000FF44
		public unsafe EnvelopeStateEnum CurrentState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_get_CurrentState_Public_get_EnvelopeStateEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00011D94 File Offset: 0x0000FF94
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00011DE4 File Offset: 0x0000FFE4
		public unsafe float Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_get_Depth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_set_Depth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00011E38 File Offset: 0x00010038
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126602, RefRangeEnd = 1126603, XrefRangeStart = 1126579, XrefRangeEnd = 1126602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Envelope()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Envelope>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011E84 File Offset: 0x00010084
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1126629, RefRangeEnd = 1126635, XrefRangeStart = 1126603, XrefRangeEnd = 1126629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuickSetup(int sampleRate, float velocity, EnvelopeDescriptor envelopeInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(envelopeInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Single_EnvelopeDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00011F04 File Offset: 0x00010104
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126669, RefRangeEnd = 1126671, XrefRangeStart = 1126635, XrefRangeEnd = 1126669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuickSetupSf2(int sampleRate, int note, short keyNumToHold, short keyNumToDecay, bool isVolumeEnvelope, EnvelopeDescriptor envelopeInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyNumToHold;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyNumToDecay;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isVolumeEnvelope;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(envelopeInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_QuickSetupSf2_Public_Void_Int32_Int32_Int16_Int16_Boolean_EnvelopeDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00011FBC File Offset: 0x000101BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1126673, RefRangeEnd = 1126681, XrefRangeStart = 1126671, XrefRangeEnd = 1126673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Increment(int samples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref samples;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_Increment_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012010 File Offset: 0x00010210
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1126682, RefRangeEnd = 1126689, XrefRangeStart = 1126681, XrefRangeEnd = 1126682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(float lowerLimit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowerLimit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_Release_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00012064 File Offset: 0x00010264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126690, RefRangeEnd = 1126691, XrefRangeStart = 1126689, XrefRangeEnd = 1126690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseSf2VolumeEnvelope()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.NativeMethodInfoPtr_ReleaseSf2VolumeEnvelope_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000120A8 File Offset: 0x000102A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126691, XrefRangeEnd = 1126703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Envelope.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012100 File Offset: 0x00010300
		// Note: this type is marked as 'beforefieldinit'.
		static Envelope()
		{
			Il2CppClassPointerStore<Envelope>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components", "Envelope");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Envelope>.NativeClassPtr);
			Envelope.NativeFieldInfoPtr_envState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "envState");
			Envelope.NativeFieldInfoPtr_stages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "stages");
			Envelope.NativeFieldInfoPtr_stage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "stage");
			Envelope.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "index");
			Envelope.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "value");
			Envelope.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "depth");
			Envelope.NativeMethodInfoPtr_get_Value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663578);
			Envelope.NativeMethodInfoPtr_get_CurrentState_Public_get_EnvelopeStateEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663579);
			Envelope.NativeMethodInfoPtr_get_Depth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663580);
			Envelope.NativeMethodInfoPtr_set_Depth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663581);
			Envelope.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663582);
			Envelope.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Single_EnvelopeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663583);
			Envelope.NativeMethodInfoPtr_QuickSetupSf2_Public_Void_Int32_Int32_Int16_Int16_Boolean_EnvelopeDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663584);
			Envelope.NativeMethodInfoPtr_Increment_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663585);
			Envelope.NativeMethodInfoPtr_Release_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663586);
			Envelope.NativeMethodInfoPtr_ReleaseSf2VolumeEnvelope_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663587);
			Envelope.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope>.NativeClassPtr, 100663588);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000245C File Offset: 0x0000065C
		public Envelope(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00012284 File Offset: 0x00010484
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000122AC File Offset: 0x000104AC
		public unsafe EnvelopeStateEnum envState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_envState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_envState)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000122D0 File Offset: 0x000104D0
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00012304 File Offset: 0x00010504
		public unsafe Il2CppReferenceArray<Envelope.EnvelopeStage> stages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_stages);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Envelope.EnvelopeStage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_stages), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001232C File Offset: 0x0001052C
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00012360 File Offset: 0x00010560
		public unsafe Envelope.EnvelopeStage stage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_stage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Envelope.EnvelopeStage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_stage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00012388 File Offset: 0x00010588
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000123B0 File Offset: 0x000105B0
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000123D4 File Offset: 0x000105D4
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x000123FC File Offset: 0x000105FC
		public unsafe float value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_value)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00012420 File Offset: 0x00010620
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00012448 File Offset: 0x00010648
		public unsafe float depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeFieldInfoPtr_envState;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeFieldInfoPtr_stages;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_stage;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Single_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentState_Public_get_EnvelopeStateEnum_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_get_Single_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_set_Depth_Public_set_Void_Single_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Single_EnvelopeDescriptor_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_QuickSetupSf2_Public_Void_Int32_Int32_Int16_Int16_Boolean_EnvelopeDescriptor_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Public_Void_Int32_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_Single_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseSf2VolumeEnvelope_Public_Void_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x02000054 RID: 84
		public class EnvelopeStage : Object
		{
			// Token: 0x060003F6 RID: 1014 RVA: 0x0001246C File Offset: 0x0001066C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126577, XrefRangeEnd = 1126579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnvelopeStage()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Envelope.EnvelopeStage.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F7 RID: 1015 RVA: 0x000124B8 File Offset: 0x000106B8
			// Note: this type is marked as 'beforefieldinit'.
			static EnvelopeStage()
			{
				Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Envelope>.NativeClassPtr, "EnvelopeStage");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr);
				Envelope.EnvelopeStage.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, "time");
				Envelope.EnvelopeStage.NativeFieldInfoPtr_graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, "graph");
				Envelope.EnvelopeStage.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, "scale");
				Envelope.EnvelopeStage.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, "offset");
				Envelope.EnvelopeStage.NativeFieldInfoPtr_reverse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, "reverse");
				Envelope.EnvelopeStage.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Envelope.EnvelopeStage>.NativeClassPtr, 100663589);
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x0000245C File Offset: 0x0000065C
			public EnvelopeStage(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0001255C File Offset: 0x0001075C
			// (set) Token: 0x060003FA RID: 1018 RVA: 0x00012584 File Offset: 0x00010784
			public unsafe int time
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_time);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_time)) = value;
				}
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x060003FB RID: 1019 RVA: 0x000125A8 File Offset: 0x000107A8
			// (set) Token: 0x060003FC RID: 1020 RVA: 0x000125DC File Offset: 0x000107DC
			public unsafe Il2CppStructArray<float> graph
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_graph);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_graph), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x060003FD RID: 1021 RVA: 0x00012604 File Offset: 0x00010804
			// (set) Token: 0x060003FE RID: 1022 RVA: 0x0001262C File Offset: 0x0001082C
			public unsafe float scale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_scale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_scale)) = value;
				}
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x060003FF RID: 1023 RVA: 0x00012650 File Offset: 0x00010850
			// (set) Token: 0x06000400 RID: 1024 RVA: 0x00012678 File Offset: 0x00010878
			public unsafe float offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x0001269C File Offset: 0x0001089C
			// (set) Token: 0x06000402 RID: 1026 RVA: 0x000126C4 File Offset: 0x000108C4
			public unsafe bool reverse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_reverse);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Envelope.EnvelopeStage.NativeFieldInfoPtr_reverse)) = value;
				}
			}

			// Token: 0x04000351 RID: 849
			private static readonly IntPtr NativeFieldInfoPtr_time;

			// Token: 0x04000352 RID: 850
			private static readonly IntPtr NativeFieldInfoPtr_graph;

			// Token: 0x04000353 RID: 851
			private static readonly IntPtr NativeFieldInfoPtr_scale;

			// Token: 0x04000354 RID: 852
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04000355 RID: 853
			private static readonly IntPtr NativeFieldInfoPtr_reverse;

			// Token: 0x04000356 RID: 854
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
