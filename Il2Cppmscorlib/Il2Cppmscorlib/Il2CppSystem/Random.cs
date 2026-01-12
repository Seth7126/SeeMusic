using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200013C RID: 316
	public class Random : Object
	{
		// Token: 0x06000FF2 RID: 4082 RVA: 0x00060680 File Offset: 0x0005E880
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1241631, RefRangeEnd = 1241646, XrefRangeStart = 1241626, XrefRangeEnd = 1241631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Random()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Random>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FF3 RID: 4083 RVA: 0x000606CC File Offset: 0x0005E8CC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1241655, RefRangeEnd = 1241667, XrefRangeStart = 1241646, XrefRangeEnd = 1241655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Random(int Seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Random>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x0006072C File Offset: 0x0005E92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241667, XrefRangeEnd = 1241668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual double Sample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_Sample_Protected_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x00060788 File Offset: 0x0005E988
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1241668, RefRangeEnd = 1241674, XrefRangeStart = 1241668, XrefRangeEnd = 1241668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalSample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_InternalSample_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x000607D8 File Offset: 0x0005E9D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1241699, RefRangeEnd = 1241700, XrefRangeStart = 1241674, XrefRangeEnd = 1241699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateSeed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_GenerateSeed_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x0006081C File Offset: 0x0005EA1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241700, XrefRangeEnd = 1241701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateGlobalSeed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_GenerateGlobalSeed_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x00060860 File Offset: 0x0005EA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241701, XrefRangeEnd = 1241702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x000608BC File Offset: 0x0005EABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241702, XrefRangeEnd = 1241704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetSampleForLargeRange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_GetSampleForLargeRange_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x0006090C File Offset: 0x0005EB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241704, XrefRangeEnd = 1241706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Next(int minValue, int maxValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0006098C File Offset: 0x0005EB8C
		[CallerCount(0)]
		public unsafe virtual int Next(int maxValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x000609FC File Offset: 0x0005EBFC
		[CallerCount(0)]
		public unsafe virtual double NextDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_NextDouble_Public_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00060A58 File Offset: 0x0005EC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1241706, XrefRangeEnd = 1241708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NextBytes(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Random.NativeMethodInfoPtr_NextBytes_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00060ABC File Offset: 0x0005ECBC
		// Note: this type is marked as 'beforefieldinit'.
		static Random()
		{
			Il2CppClassPointerStore<Random>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Random");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Random>.NativeClassPtr);
			Random.NativeFieldInfoPtr__inext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random>.NativeClassPtr, "_inext");
			Random.NativeFieldInfoPtr__inextp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random>.NativeClassPtr, "_inextp");
			Random.NativeFieldInfoPtr__seedArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random>.NativeClassPtr, "_seedArray");
			Random.NativeFieldInfoPtr_t_threadRandom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random>.NativeClassPtr, "t_threadRandom");
			Random.NativeFieldInfoPtr_s_globalRandom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random>.NativeClassPtr, "s_globalRandom");
			Random.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665754);
			Random.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665755);
			Random.NativeMethodInfoPtr_Sample_Protected_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665756);
			Random.NativeMethodInfoPtr_InternalSample_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665757);
			Random.NativeMethodInfoPtr_GenerateSeed_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665758);
			Random.NativeMethodInfoPtr_GenerateGlobalSeed_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665759);
			Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665760);
			Random.NativeMethodInfoPtr_GetSampleForLargeRange_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665761);
			Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665762);
			Random.NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665763);
			Random.NativeMethodInfoPtr_NextDouble_Public_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665764);
			Random.NativeMethodInfoPtr_NextBytes_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665765);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0000215C File Offset: 0x0000035C
		public Random(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00060C40 File Offset: 0x0005EE40
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x00060C68 File Offset: 0x0005EE68
		public unsafe int _inext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__inext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__inext)) = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00060C8C File Offset: 0x0005EE8C
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x00060CB4 File Offset: 0x0005EEB4
		public unsafe int _inextp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__inextp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__inextp)) = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00060CD8 File Offset: 0x0005EED8
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x00060D0C File Offset: 0x0005EF0C
		public unsafe Il2CppStructArray<int> _seedArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__seedArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Random.NativeFieldInfoPtr__seedArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00060D34 File Offset: 0x0005EF34
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x00060D5F File Offset: 0x0005EF5F
		public unsafe static Random t_threadRandom
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Random.NativeFieldInfoPtr_t_threadRandom, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Random.NativeFieldInfoPtr_t_threadRandom, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00060D74 File Offset: 0x0005EF74
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x00060D9F File Offset: 0x0005EF9F
		public unsafe static Random s_globalRandom
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Random.NativeFieldInfoPtr_s_globalRandom, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Random.NativeFieldInfoPtr_s_globalRandom, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EA1 RID: 3745
		private static readonly IntPtr NativeFieldInfoPtr__inext;

		// Token: 0x04000EA2 RID: 3746
		private static readonly IntPtr NativeFieldInfoPtr__inextp;

		// Token: 0x04000EA3 RID: 3747
		private static readonly IntPtr NativeFieldInfoPtr__seedArray;

		// Token: 0x04000EA4 RID: 3748
		private static readonly IntPtr NativeFieldInfoPtr_t_threadRandom;

		// Token: 0x04000EA5 RID: 3749
		private static readonly IntPtr NativeFieldInfoPtr_s_globalRandom;

		// Token: 0x04000EA6 RID: 3750
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000EA7 RID: 3751
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000EA8 RID: 3752
		private static readonly IntPtr NativeMethodInfoPtr_Sample_Protected_Virtual_New_Double_0;

		// Token: 0x04000EA9 RID: 3753
		private static readonly IntPtr NativeMethodInfoPtr_InternalSample_Private_Int32_0;

		// Token: 0x04000EAA RID: 3754
		private static readonly IntPtr NativeMethodInfoPtr_GenerateSeed_Private_Static_Int32_0;

		// Token: 0x04000EAB RID: 3755
		private static readonly IntPtr NativeMethodInfoPtr_GenerateGlobalSeed_Private_Static_Int32_0;

		// Token: 0x04000EAC RID: 3756
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_0;

		// Token: 0x04000EAD RID: 3757
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleForLargeRange_Private_Double_0;

		// Token: 0x04000EAE RID: 3758
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_Int32_0;

		// Token: 0x04000EAF RID: 3759
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_New_Int32_Int32_0;

		// Token: 0x04000EB0 RID: 3760
		private static readonly IntPtr NativeMethodInfoPtr_NextDouble_Public_Virtual_New_Double_0;

		// Token: 0x04000EB1 RID: 3761
		private static readonly IntPtr NativeMethodInfoPtr_NextBytes_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0;
	}
}
