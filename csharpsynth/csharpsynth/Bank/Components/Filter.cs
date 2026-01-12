using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components
{
	// Token: 0x02000055 RID: 85
	public class Filter : Object
	{
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x000126E8 File Offset: 0x000108E8
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00012738 File Offset: 0x00010938
		public unsafe double Cutoff
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_get_Cutoff_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1126703, RefRangeEnd = 1126705, XrefRangeStart = 1126703, XrefRangeEnd = 1126703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_set_Cutoff_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0001278C File Offset: 0x0001098C
		public unsafe bool CoeffNeedsUpdating
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_get_CoeffNeedsUpdating_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x000127DC File Offset: 0x000109DC
		public unsafe bool Enabled
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1126705, RefRangeEnd = 1126708, XrefRangeStart = 1126705, XrefRangeEnd = 1126705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0001282C File Offset: 0x00010A2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 54156, RefRangeEnd = 54159, XrefRangeStart = 54156, XrefRangeEnd = 54159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Disable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_Disable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012870 File Offset: 0x00010A70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126710, RefRangeEnd = 1126711, XrefRangeStart = 1126708, XrefRangeEnd = 1126710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuickSetup(int sampleRate, int note, float velocity, FilterDescriptor filterInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filterInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Int32_Single_FilterDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00012904 File Offset: 0x00010B04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126713, RefRangeEnd = 1126715, XrefRangeStart = 1126711, XrefRangeEnd = 1126713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyFilter(Il2CppStructArray<float> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_ApplyFilter_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00012960 File Offset: 0x00010B60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126719, RefRangeEnd = 1126721, XrefRangeStart = 1126715, XrefRangeEnd = 1126719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyFilterInterp(Il2CppStructArray<float> data, int sampleRate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_ApplyFilterInterp_Public_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x000129CC File Offset: 0x00010BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126721, XrefRangeEnd = 1126722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCoeff(int sampleRate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_UpdateCoeff_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00012A20 File Offset: 0x00010C20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126722, XrefRangeEnd = 1126727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Filter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00012A78 File Offset: 0x00010C78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126749, RefRangeEnd = 1126752, XrefRangeStart = 1126727, XrefRangeEnd = 1126749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<float> GenerateFilterCoeff(double fc, double q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fc;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref q;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr_GenerateFilterCoeff_Private_Il2CppStructArray_1_Single_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00012AF4 File Offset: 0x00010CF4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Filter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Filter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Filter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00012B40 File Offset: 0x00010D40
		// Note: this type is marked as 'beforefieldinit'.
		static Filter()
		{
			Il2CppClassPointerStore<Filter>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components", "Filter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Filter>.NativeClassPtr);
			Filter.NativeFieldInfoPtr_filterType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "filterType");
			Filter.NativeFieldInfoPtr_a1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "a1");
			Filter.NativeFieldInfoPtr_a2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "a2");
			Filter.NativeFieldInfoPtr_b1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "b1");
			Filter.NativeFieldInfoPtr_b2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "b2");
			Filter.NativeFieldInfoPtr_m1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "m1");
			Filter.NativeFieldInfoPtr_m2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "m2");
			Filter.NativeFieldInfoPtr_m3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "m3");
			Filter.NativeFieldInfoPtr_cutOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "cutOff");
			Filter.NativeFieldInfoPtr_resonance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "resonance");
			Filter.NativeFieldInfoPtr_coeffUpdateRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Filter>.NativeClassPtr, "coeffUpdateRequired");
			Filter.NativeMethodInfoPtr_get_Cutoff_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663590);
			Filter.NativeMethodInfoPtr_set_Cutoff_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663591);
			Filter.NativeMethodInfoPtr_get_CoeffNeedsUpdating_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663592);
			Filter.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663593);
			Filter.NativeMethodInfoPtr_Disable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663594);
			Filter.NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Int32_Single_FilterDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663595);
			Filter.NativeMethodInfoPtr_ApplyFilter_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663596);
			Filter.NativeMethodInfoPtr_ApplyFilterInterp_Public_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663597);
			Filter.NativeMethodInfoPtr_UpdateCoeff_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663598);
			Filter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663599);
			Filter.NativeMethodInfoPtr_GenerateFilterCoeff_Private_Il2CppStructArray_1_Single_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663600);
			Filter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Filter>.NativeClassPtr, 100663601);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000245C File Offset: 0x0000065C
		public Filter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00012D3C File Offset: 0x00010F3C
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00012D64 File Offset: 0x00010F64
		public unsafe FilterTypeEnum filterType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_filterType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_filterType)) = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00012D88 File Offset: 0x00010F88
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00012DB0 File Offset: 0x00010FB0
		public unsafe float a1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_a1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_a1)) = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00012DD4 File Offset: 0x00010FD4
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00012DFC File Offset: 0x00010FFC
		public unsafe float a2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_a2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_a2)) = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00012E20 File Offset: 0x00011020
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00012E48 File Offset: 0x00011048
		public unsafe float b1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_b1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_b1)) = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00012E6C File Offset: 0x0001106C
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00012E94 File Offset: 0x00011094
		public unsafe float b2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_b2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_b2)) = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00012EB8 File Offset: 0x000110B8
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00012EE0 File Offset: 0x000110E0
		public unsafe float m1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m1)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00012F04 File Offset: 0x00011104
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00012F2C File Offset: 0x0001112C
		public unsafe float m2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m2)) = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00012F50 File Offset: 0x00011150
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00012F78 File Offset: 0x00011178
		public unsafe float m3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_m3)) = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00012F9C File Offset: 0x0001119C
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00012FC4 File Offset: 0x000111C4
		public unsafe double cutOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_cutOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_cutOff)) = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00012FE8 File Offset: 0x000111E8
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00013010 File Offset: 0x00011210
		public unsafe double resonance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_resonance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_resonance)) = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00013034 File Offset: 0x00011234
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0001305C File Offset: 0x0001125C
		public unsafe bool coeffUpdateRequired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_coeffUpdateRequired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Filter.NativeFieldInfoPtr_coeffUpdateRequired)) = value;
			}
		}

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_filterType;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr_a1;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_a2;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr_b1;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr_b2;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr_m1;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr_m2;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr_m3;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr_cutOff;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_resonance;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_coeffUpdateRequired;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_get_Cutoff_Public_get_Double_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_set_Cutoff_Public_set_Void_Double_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_get_CoeffNeedsUpdating_Public_get_Boolean_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_Disable_Public_Void_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_QuickSetup_Public_Void_Int32_Int32_Single_FilterDescriptor_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_ApplyFilter_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_ApplyFilterInterp_Public_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCoeff_Public_Void_Int32_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_GenerateFilterCoeff_Private_Il2CppStructArray_1_Single_Double_Double_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
