using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random.Detail
{
	// Token: 0x0200023F RID: 575
	public static class Distributions : Object
	{
		// Token: 0x0600103E RID: 4158 RVA: 0x00065EC0 File Offset: 0x000640C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 987341, RefRangeEnd = 987343, XrefRangeStart = 987319, XrefRangeEnd = 987341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Distributions.OneSidedFloatZigguratTable GenerateOneSidedFloatZigguratTable(int tableSizeMagnitidue, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, double acceptableError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tableSizeMagnitidue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptableError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_GenerateOneSidedFloatZigguratTable_Public_Static_OneSidedFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedFloatZigguratTable>(intPtr3) : null;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00065F88 File Offset: 0x00064188
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 987365, RefRangeEnd = 987367, XrefRangeStart = 987343, XrefRangeEnd = 987365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Distributions.OneSidedDoubleZigguratTable GenerateOneSidedDoubleZigguratTable(int tableSizeMagnitidue, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, double acceptableError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tableSizeMagnitidue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptableError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_GenerateOneSidedDoubleZigguratTable_Public_Static_OneSidedDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedDoubleZigguratTable>(intPtr3) : null;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00066050 File Offset: 0x00064250
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 987389, RefRangeEnd = 987391, XrefRangeStart = 987367, XrefRangeEnd = 987389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Distributions.TwoSidedSymmetricFloatZigguratTable GenerateTwoSidedSymmetricFloatZigguratTable(int tableSizeMagnitidue, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, double acceptableError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tableSizeMagnitidue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptableError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_GenerateTwoSidedSymmetricFloatZigguratTable_Public_Static_TwoSidedSymmetricFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricFloatZigguratTable>(intPtr3) : null;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00066118 File Offset: 0x00064318
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 987413, RefRangeEnd = 987415, XrefRangeStart = 987391, XrefRangeEnd = 987413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Distributions.TwoSidedSymmetricDoubleZigguratTable GenerateTwoSidedSymmetricDoubleZigguratTable(int tableSizeMagnitidue, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, double acceptableError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tableSizeMagnitidue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptableError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_GenerateTwoSidedSymmetricDoubleZigguratTable_Public_Static_TwoSidedSymmetricDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricDoubleZigguratTable>(intPtr3) : null;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x000661E0 File Offset: 0x000643E0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 987429, RefRangeEnd = 987433, XrefRangeStart = 987415, XrefRangeEnd = 987429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<double> GenerateZigguratTableXValues(int segmentCount, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, double activeArea, double acceptableError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref segmentCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activeArea;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref acceptableError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_GenerateZigguratTableXValues_Private_Static_Il2CppStructArray_1_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr3) : null;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x000662BC File Offset: 0x000644BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 987436, RefRangeEnd = 987437, XrefRangeStart = 987433, XrefRangeEnd = 987436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double CalculateZigguratTableError(double r, int segmentCount, Func<double, double> f, Func<double, double> fInv, Func<double, double> fCDF, double totalArea, Il2CppStructArray<double> x)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref segmentCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(f);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fInv);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fCDF);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref totalArea;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NativeMethodInfoPtr_CalculateZigguratTableError_Private_Static_Double_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x00066398 File Offset: 0x00064598
		// Note: this type is marked as 'beforefieldinit'.
		static Distributions()
		{
			Il2CppClassPointerStore<Distributions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random.Detail", "Distributions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions>.NativeClassPtr);
			Distributions.NativeMethodInfoPtr_GenerateOneSidedFloatZigguratTable_Public_Static_OneSidedFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665647);
			Distributions.NativeMethodInfoPtr_GenerateOneSidedDoubleZigguratTable_Public_Static_OneSidedDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665648);
			Distributions.NativeMethodInfoPtr_GenerateTwoSidedSymmetricFloatZigguratTable_Public_Static_TwoSidedSymmetricFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665649);
			Distributions.NativeMethodInfoPtr_GenerateTwoSidedSymmetricDoubleZigguratTable_Public_Static_TwoSidedSymmetricDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665650);
			Distributions.NativeMethodInfoPtr_GenerateZigguratTableXValues_Private_Static_Il2CppStructArray_1_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665651);
			Distributions.NativeMethodInfoPtr_CalculateZigguratTableError_Private_Static_Double_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions>.NativeClassPtr, 100665652);
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00002F24 File Offset: 0x00001124
		public Distributions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeMethodInfoPtr_GenerateOneSidedFloatZigguratTable_Public_Static_OneSidedFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeMethodInfoPtr_GenerateOneSidedDoubleZigguratTable_Public_Static_OneSidedDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTwoSidedSymmetricFloatZigguratTable_Public_Static_TwoSidedSymmetricFloatZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTwoSidedSymmetricDoubleZigguratTable_Public_Static_TwoSidedSymmetricDoubleZigguratTable_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_0;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeMethodInfoPtr_GenerateZigguratTableXValues_Private_Static_Il2CppStructArray_1_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Double_Double_0;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeMethodInfoPtr_CalculateZigguratTableError_Private_Static_Double_Double_Int32_Func_2_Double_Double_Func_2_Double_Double_Func_2_Double_Double_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x02000240 RID: 576
		[StructLayout(2)]
		public struct FloatZigguratSegment
		{
			// Token: 0x06001046 RID: 4166 RVA: 0x00066440 File Offset: 0x00064640
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 987192, RefRangeEnd = 987193, XrefRangeStart = 987192, XrefRangeEnd = 987192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatZigguratSegment(uint n, float s)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref n;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.FloatZigguratSegment.NativeMethodInfoPtr__ctor_Public_Void_UInt32_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001047 RID: 4167 RVA: 0x00066498 File Offset: 0x00064698
			// Note: this type is marked as 'beforefieldinit'.
			static FloatZigguratSegment()
			{
				Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "FloatZigguratSegment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr);
				Distributions.FloatZigguratSegment.NativeFieldInfoPtr_n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr, "n");
				Distributions.FloatZigguratSegment.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr, "s");
				Distributions.FloatZigguratSegment.NativeMethodInfoPtr__ctor_Public_Void_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr, 100665653);
			}

			// Token: 0x06001048 RID: 4168 RVA: 0x000664FF File Offset: 0x000646FF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Distributions.FloatZigguratSegment>.NativeClassPtr, ref this));
			}

			// Token: 0x04000C17 RID: 3095
			private static readonly IntPtr NativeFieldInfoPtr_n;

			// Token: 0x04000C18 RID: 3096
			private static readonly IntPtr NativeFieldInfoPtr_s;

			// Token: 0x04000C19 RID: 3097
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_Single_0;

			// Token: 0x04000C1A RID: 3098
			[FieldOffset(0)]
			public uint n;

			// Token: 0x04000C1B RID: 3099
			[FieldOffset(4)]
			public float s;
		}

		// Token: 0x02000241 RID: 577
		[StructLayout(2)]
		public struct DoubleZigguratSegment
		{
			// Token: 0x06001049 RID: 4169 RVA: 0x00066514 File Offset: 0x00064714
			[CallerCount(0)]
			public unsafe DoubleZigguratSegment(ulong n, double s)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref n;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.DoubleZigguratSegment.NativeMethodInfoPtr__ctor_Public_Void_UInt64_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104A RID: 4170 RVA: 0x0006656C File Offset: 0x0006476C
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleZigguratSegment()
			{
				Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "DoubleZigguratSegment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr);
				Distributions.DoubleZigguratSegment.NativeFieldInfoPtr_n = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr, "n");
				Distributions.DoubleZigguratSegment.NativeFieldInfoPtr_s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr, "s");
				Distributions.DoubleZigguratSegment.NativeMethodInfoPtr__ctor_Public_Void_UInt64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr, 100665654);
			}

			// Token: 0x0600104B RID: 4171 RVA: 0x000665D3 File Offset: 0x000647D3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Distributions.DoubleZigguratSegment>.NativeClassPtr, ref this));
			}

			// Token: 0x04000C1C RID: 3100
			private static readonly IntPtr NativeFieldInfoPtr_n;

			// Token: 0x04000C1D RID: 3101
			private static readonly IntPtr NativeFieldInfoPtr_s;

			// Token: 0x04000C1E RID: 3102
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_Double_0;

			// Token: 0x04000C1F RID: 3103
			[FieldOffset(0)]
			public ulong n;

			// Token: 0x04000C20 RID: 3104
			[FieldOffset(8)]
			public double s;
		}

		// Token: 0x02000242 RID: 578
		public class OneSidedFloatZigguratTable : Object
		{
			// Token: 0x0600104C RID: 4172 RVA: 0x000665E8 File Offset: 0x000647E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987193, XrefRangeEnd = 987196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OneSidedFloatZigguratTable(Il2CppStructArray<Distributions.FloatZigguratSegment> segments, Il2CppStructArray<float> segmentUpperBounds, uint mask, int shift)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(segments);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(segmentUpperBounds);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.OneSidedFloatZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600104D RID: 4173 RVA: 0x00066688 File Offset: 0x00064888
			// Note: this type is marked as 'beforefieldinit'.
			static OneSidedFloatZigguratTable()
			{
				Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "OneSidedFloatZigguratTable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr);
				Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr, "segments");
				Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr, "segmentUpperBounds");
				Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr, "mask");
				Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_shift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr, "shift");
				Distributions.OneSidedFloatZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.OneSidedFloatZigguratTable>.NativeClassPtr, 100665655);
			}

			// Token: 0x0600104E RID: 4174 RVA: 0x00002F24 File Offset: 0x00001124
			public OneSidedFloatZigguratTable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x0600104F RID: 4175 RVA: 0x00066718 File Offset: 0x00064918
			// (set) Token: 0x06001050 RID: 4176 RVA: 0x0006674C File Offset: 0x0006494C
			public unsafe Il2CppStructArray<Distributions.FloatZigguratSegment> segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Distributions.FloatZigguratSegment>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x06001051 RID: 4177 RVA: 0x00066774 File Offset: 0x00064974
			// (set) Token: 0x06001052 RID: 4178 RVA: 0x000667A8 File Offset: 0x000649A8
			public unsafe Il2CppStructArray<float> segmentUpperBounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x06001053 RID: 4179 RVA: 0x000667D0 File Offset: 0x000649D0
			// (set) Token: 0x06001054 RID: 4180 RVA: 0x000667F8 File Offset: 0x000649F8
			public unsafe uint mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x06001055 RID: 4181 RVA: 0x0006681C File Offset: 0x00064A1C
			// (set) Token: 0x06001056 RID: 4182 RVA: 0x00066844 File Offset: 0x00064A44
			public unsafe int shift
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_shift);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedFloatZigguratTable.NativeFieldInfoPtr_shift)) = value;
				}
			}

			// Token: 0x04000C21 RID: 3105
			private static readonly IntPtr NativeFieldInfoPtr_segments;

			// Token: 0x04000C22 RID: 3106
			private static readonly IntPtr NativeFieldInfoPtr_segmentUpperBounds;

			// Token: 0x04000C23 RID: 3107
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x04000C24 RID: 3108
			private static readonly IntPtr NativeFieldInfoPtr_shift;

			// Token: 0x04000C25 RID: 3109
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_UInt32_Int32_0;
		}

		// Token: 0x02000243 RID: 579
		public class OneSidedDoubleZigguratTable : Object
		{
			// Token: 0x06001057 RID: 4183 RVA: 0x00066868 File Offset: 0x00064A68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987196, XrefRangeEnd = 987199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OneSidedDoubleZigguratTable(Il2CppStructArray<Distributions.DoubleZigguratSegment> segments, Il2CppStructArray<double> segmentUpperBounds, ulong mask, int shift)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(segments);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(segmentUpperBounds);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.OneSidedDoubleZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001058 RID: 4184 RVA: 0x00066908 File Offset: 0x00064B08
			// Note: this type is marked as 'beforefieldinit'.
			static OneSidedDoubleZigguratTable()
			{
				Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "OneSidedDoubleZigguratTable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr);
				Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr, "segments");
				Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr, "segmentUpperBounds");
				Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr, "mask");
				Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_shift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr, "shift");
				Distributions.OneSidedDoubleZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.OneSidedDoubleZigguratTable>.NativeClassPtr, 100665656);
			}

			// Token: 0x06001059 RID: 4185 RVA: 0x00002F24 File Offset: 0x00001124
			public OneSidedDoubleZigguratTable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x0600105A RID: 4186 RVA: 0x00066998 File Offset: 0x00064B98
			// (set) Token: 0x0600105B RID: 4187 RVA: 0x000669CC File Offset: 0x00064BCC
			public unsafe Il2CppStructArray<Distributions.DoubleZigguratSegment> segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Distributions.DoubleZigguratSegment>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x0600105C RID: 4188 RVA: 0x000669F4 File Offset: 0x00064BF4
			// (set) Token: 0x0600105D RID: 4189 RVA: 0x00066A28 File Offset: 0x00064C28
			public unsafe Il2CppStructArray<double> segmentUpperBounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x0600105E RID: 4190 RVA: 0x00066A50 File Offset: 0x00064C50
			// (set) Token: 0x0600105F RID: 4191 RVA: 0x00066A78 File Offset: 0x00064C78
			public unsafe ulong mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x06001060 RID: 4192 RVA: 0x00066A9C File Offset: 0x00064C9C
			// (set) Token: 0x06001061 RID: 4193 RVA: 0x00066AC4 File Offset: 0x00064CC4
			public unsafe int shift
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_shift);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.OneSidedDoubleZigguratTable.NativeFieldInfoPtr_shift)) = value;
				}
			}

			// Token: 0x04000C26 RID: 3110
			private static readonly IntPtr NativeFieldInfoPtr_segments;

			// Token: 0x04000C27 RID: 3111
			private static readonly IntPtr NativeFieldInfoPtr_segmentUpperBounds;

			// Token: 0x04000C28 RID: 3112
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x04000C29 RID: 3113
			private static readonly IntPtr NativeFieldInfoPtr_shift;

			// Token: 0x04000C2A RID: 3114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_UInt64_Int32_0;
		}

		// Token: 0x02000244 RID: 580
		public class TwoSidedSymmetricFloatZigguratTable : Object
		{
			// Token: 0x06001062 RID: 4194 RVA: 0x00066AE8 File Offset: 0x00064CE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987199, XrefRangeEnd = 987202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TwoSidedSymmetricFloatZigguratTable(Il2CppStructArray<Distributions.FloatZigguratSegment> segments, Il2CppStructArray<float> segmentUpperBounds, int threshold, int mask, int shift)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(segments);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(segmentUpperBounds);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001063 RID: 4195 RVA: 0x00066B9C File Offset: 0x00064D9C
			// Note: this type is marked as 'beforefieldinit'.
			static TwoSidedSymmetricFloatZigguratTable()
			{
				Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "TwoSidedSymmetricFloatZigguratTable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr);
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, "segments");
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, "segmentUpperBounds");
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, "threshold");
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, "mask");
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_shift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, "shift");
				Distributions.TwoSidedSymmetricFloatZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricFloatZigguratTable>.NativeClassPtr, 100665657);
			}

			// Token: 0x06001064 RID: 4196 RVA: 0x00002F24 File Offset: 0x00001124
			public TwoSidedSymmetricFloatZigguratTable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x06001065 RID: 4197 RVA: 0x00066C40 File Offset: 0x00064E40
			// (set) Token: 0x06001066 RID: 4198 RVA: 0x00066C74 File Offset: 0x00064E74
			public unsafe Il2CppStructArray<Distributions.FloatZigguratSegment> segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Distributions.FloatZigguratSegment>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DF RID: 479
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x00066C9C File Offset: 0x00064E9C
			// (set) Token: 0x06001068 RID: 4200 RVA: 0x00066CD0 File Offset: 0x00064ED0
			public unsafe Il2CppStructArray<float> segmentUpperBounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_segmentUpperBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x06001069 RID: 4201 RVA: 0x00066CF8 File Offset: 0x00064EF8
			// (set) Token: 0x0600106A RID: 4202 RVA: 0x00066D20 File Offset: 0x00064F20
			public unsafe int threshold
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_threshold);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_threshold)) = value;
				}
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x0600106B RID: 4203 RVA: 0x00066D44 File Offset: 0x00064F44
			// (set) Token: 0x0600106C RID: 4204 RVA: 0x00066D6C File Offset: 0x00064F6C
			public unsafe int mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x0600106D RID: 4205 RVA: 0x00066D90 File Offset: 0x00064F90
			// (set) Token: 0x0600106E RID: 4206 RVA: 0x00066DB8 File Offset: 0x00064FB8
			public unsafe int shift
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_shift);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricFloatZigguratTable.NativeFieldInfoPtr_shift)) = value;
				}
			}

			// Token: 0x04000C2B RID: 3115
			private static readonly IntPtr NativeFieldInfoPtr_segments;

			// Token: 0x04000C2C RID: 3116
			private static readonly IntPtr NativeFieldInfoPtr_segmentUpperBounds;

			// Token: 0x04000C2D RID: 3117
			private static readonly IntPtr NativeFieldInfoPtr_threshold;

			// Token: 0x04000C2E RID: 3118
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x04000C2F RID: 3119
			private static readonly IntPtr NativeFieldInfoPtr_shift;

			// Token: 0x04000C30 RID: 3120
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_FloatZigguratSegment_Il2CppStructArray_1_Single_Int32_Int32_Int32_0;
		}

		// Token: 0x02000245 RID: 581
		public class TwoSidedSymmetricDoubleZigguratTable : Object
		{
			// Token: 0x0600106F RID: 4207 RVA: 0x00066DDC File Offset: 0x00064FDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987202, XrefRangeEnd = 987205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TwoSidedSymmetricDoubleZigguratTable(Il2CppStructArray<Distributions.DoubleZigguratSegment> segments, Il2CppStructArray<double> segmentUpperBounds, long threshold, long mask, int shift)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(segments);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(segmentUpperBounds);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_Int64_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001070 RID: 4208 RVA: 0x00066E90 File Offset: 0x00065090
			// Note: this type is marked as 'beforefieldinit'.
			static TwoSidedSymmetricDoubleZigguratTable()
			{
				Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "TwoSidedSymmetricDoubleZigguratTable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr);
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, "segments");
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, "segmentUpperBounds");
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, "threshold");
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, "mask");
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_shift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, "shift");
				Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_Int64_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.TwoSidedSymmetricDoubleZigguratTable>.NativeClassPtr, 100665658);
			}

			// Token: 0x06001071 RID: 4209 RVA: 0x00002F24 File Offset: 0x00001124
			public TwoSidedSymmetricDoubleZigguratTable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x06001072 RID: 4210 RVA: 0x00066F34 File Offset: 0x00065134
			// (set) Token: 0x06001073 RID: 4211 RVA: 0x00066F68 File Offset: 0x00065168
			public unsafe Il2CppStructArray<Distributions.DoubleZigguratSegment> segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Distributions.DoubleZigguratSegment>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x06001074 RID: 4212 RVA: 0x00066F90 File Offset: 0x00065190
			// (set) Token: 0x06001075 RID: 4213 RVA: 0x00066FC4 File Offset: 0x000651C4
			public unsafe Il2CppStructArray<double> segmentUpperBounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_segmentUpperBounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x06001076 RID: 4214 RVA: 0x00066FEC File Offset: 0x000651EC
			// (set) Token: 0x06001077 RID: 4215 RVA: 0x00067014 File Offset: 0x00065214
			public unsafe long threshold
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_threshold);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_threshold)) = value;
				}
			}

			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x06001078 RID: 4216 RVA: 0x00067038 File Offset: 0x00065238
			// (set) Token: 0x06001079 RID: 4217 RVA: 0x00067060 File Offset: 0x00065260
			public unsafe long mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_mask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_mask)) = value;
				}
			}

			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x0600107A RID: 4218 RVA: 0x00067084 File Offset: 0x00065284
			// (set) Token: 0x0600107B RID: 4219 RVA: 0x000670AC File Offset: 0x000652AC
			public unsafe int shift
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_shift);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Distributions.TwoSidedSymmetricDoubleZigguratTable.NativeFieldInfoPtr_shift)) = value;
				}
			}

			// Token: 0x04000C31 RID: 3121
			private static readonly IntPtr NativeFieldInfoPtr_segments;

			// Token: 0x04000C32 RID: 3122
			private static readonly IntPtr NativeFieldInfoPtr_segmentUpperBounds;

			// Token: 0x04000C33 RID: 3123
			private static readonly IntPtr NativeFieldInfoPtr_threshold;

			// Token: 0x04000C34 RID: 3124
			private static readonly IntPtr NativeFieldInfoPtr_mask;

			// Token: 0x04000C35 RID: 3125
			private static readonly IntPtr NativeFieldInfoPtr_shift;

			// Token: 0x04000C36 RID: 3126
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_DoubleZigguratSegment_Il2CppStructArray_1_Double_Int64_Int64_Int32_0;
		}

		// Token: 0x02000246 RID: 582
		public static class NormalFloat : Object
		{
			// Token: 0x0600107C RID: 4220 RVA: 0x000670D0 File Offset: 0x000652D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987205, XrefRangeEnd = 987206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float F(float x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalFloat.NativeMethodInfoPtr_F_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600107D RID: 4221 RVA: 0x00067124 File Offset: 0x00065324
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987206, XrefRangeEnd = 987210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float SampleFallback(IRandom random, float xMin)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xMin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalFloat.NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600107E RID: 4222 RVA: 0x00067190 File Offset: 0x00065390
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 987221, RefRangeEnd = 987225, XrefRangeStart = 987210, XrefRangeEnd = 987221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float Sample(IRandom random, Distributions.TwoSidedSymmetricFloatZigguratTable ziggurat)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ziggurat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalFloat.NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_TwoSidedSymmetricFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600107F RID: 4223 RVA: 0x00067200 File Offset: 0x00065400
			// Note: this type is marked as 'beforefieldinit'.
			static NormalFloat()
			{
				Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "NormalFloat");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr);
				Distributions.NormalFloat.NativeFieldInfoPtr_zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr, "zigguratTable");
				Distributions.NormalFloat.NativeMethodInfoPtr_F_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr, 100665659);
				Distributions.NormalFloat.NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr, 100665660);
				Distributions.NormalFloat.NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_TwoSidedSymmetricFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalFloat>.NativeClassPtr, 100665661);
			}

			// Token: 0x06001080 RID: 4224 RVA: 0x00002F24 File Offset: 0x00001124
			public NormalFloat(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x06001081 RID: 4225 RVA: 0x0006727C File Offset: 0x0006547C
			// (set) Token: 0x06001082 RID: 4226 RVA: 0x000672A7 File Offset: 0x000654A7
			public unsafe static Distributions.TwoSidedSymmetricFloatZigguratTable zigguratTable
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Distributions.NormalFloat.NativeFieldInfoPtr_zigguratTable, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Distributions.NormalFloat.NativeFieldInfoPtr_zigguratTable, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C37 RID: 3127
			private static readonly IntPtr NativeFieldInfoPtr_zigguratTable;

			// Token: 0x04000C38 RID: 3128
			private static readonly IntPtr NativeMethodInfoPtr_F_Public_Static_Single_Single_0;

			// Token: 0x04000C39 RID: 3129
			private static readonly IntPtr NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0;

			// Token: 0x04000C3A RID: 3130
			private static readonly IntPtr NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_TwoSidedSymmetricFloatZigguratTable_0;
		}

		// Token: 0x02000247 RID: 583
		public static class NormalDouble : Object
		{
			// Token: 0x06001083 RID: 4227 RVA: 0x000672BC File Offset: 0x000654BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987225, XrefRangeEnd = 987229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double F(double x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalDouble.NativeMethodInfoPtr_F_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001084 RID: 4228 RVA: 0x00067310 File Offset: 0x00065510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987229, XrefRangeEnd = 987233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Inv(double y)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref y;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalDouble.NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001085 RID: 4229 RVA: 0x00067364 File Offset: 0x00065564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987233, XrefRangeEnd = 987240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Method_Public_Static_Double_Double_PDM_0(double x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalDouble.NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001086 RID: 4230 RVA: 0x000673B8 File Offset: 0x000655B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987240, XrefRangeEnd = 987247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double SampleFallback(IRandom random, double xMin)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xMin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalDouble.NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001087 RID: 4231 RVA: 0x00067424 File Offset: 0x00065624
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 987261, RefRangeEnd = 987265, XrefRangeStart = 987247, XrefRangeEnd = 987261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Sample(IRandom random, Distributions.TwoSidedSymmetricDoubleZigguratTable ziggurat)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ziggurat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.NormalDouble.NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_TwoSidedSymmetricDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001088 RID: 4232 RVA: 0x00067494 File Offset: 0x00065694
			// Note: this type is marked as 'beforefieldinit'.
			static NormalDouble()
			{
				Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "NormalDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr);
				Distributions.NormalDouble.NativeFieldInfoPtr_zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, "zigguratTable");
				Distributions.NormalDouble.NativeMethodInfoPtr_F_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, 100665663);
				Distributions.NormalDouble.NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, 100665664);
				Distributions.NormalDouble.NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, 100665665);
				Distributions.NormalDouble.NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, 100665666);
				Distributions.NormalDouble.NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_TwoSidedSymmetricDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.NormalDouble>.NativeClassPtr, 100665667);
			}

			// Token: 0x06001089 RID: 4233 RVA: 0x00002F24 File Offset: 0x00001124
			public NormalDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x0600108A RID: 4234 RVA: 0x00067538 File Offset: 0x00065738
			// (set) Token: 0x0600108B RID: 4235 RVA: 0x00067563 File Offset: 0x00065763
			public unsafe static Distributions.TwoSidedSymmetricDoubleZigguratTable zigguratTable
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Distributions.NormalDouble.NativeFieldInfoPtr_zigguratTable, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Distributions.NormalDouble.NativeFieldInfoPtr_zigguratTable, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C3B RID: 3131
			private static readonly IntPtr NativeFieldInfoPtr_zigguratTable;

			// Token: 0x04000C3C RID: 3132
			private static readonly IntPtr NativeMethodInfoPtr_F_Public_Static_Double_Double_0;

			// Token: 0x04000C3D RID: 3133
			private static readonly IntPtr NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0;

			// Token: 0x04000C3E RID: 3134
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0;

			// Token: 0x04000C3F RID: 3135
			private static readonly IntPtr NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0;

			// Token: 0x04000C40 RID: 3136
			private static readonly IntPtr NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_TwoSidedSymmetricDoubleZigguratTable_0;
		}

		// Token: 0x02000248 RID: 584
		public static class ExponentialFloat : Object
		{
			// Token: 0x0600108C RID: 4236 RVA: 0x00067578 File Offset: 0x00065778
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987265, XrefRangeEnd = 987266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float F(float x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialFloat.NativeMethodInfoPtr_F_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600108D RID: 4237 RVA: 0x000675CC File Offset: 0x000657CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987266, XrefRangeEnd = 987271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float SampleFallback(IRandom random, float xMin)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xMin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialFloat.NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600108E RID: 4238 RVA: 0x00067638 File Offset: 0x00065838
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 987279, RefRangeEnd = 987284, XrefRangeStart = 987271, XrefRangeEnd = 987279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float Sample(IRandom random, Distributions.OneSidedFloatZigguratTable ziggurat)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ziggurat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialFloat.NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_OneSidedFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600108F RID: 4239 RVA: 0x000676A8 File Offset: 0x000658A8
			// Note: this type is marked as 'beforefieldinit'.
			static ExponentialFloat()
			{
				Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "ExponentialFloat");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr);
				Distributions.ExponentialFloat.NativeFieldInfoPtr_zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr, "zigguratTable");
				Distributions.ExponentialFloat.NativeMethodInfoPtr_F_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr, 100665669);
				Distributions.ExponentialFloat.NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr, 100665670);
				Distributions.ExponentialFloat.NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_OneSidedFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialFloat>.NativeClassPtr, 100665671);
			}

			// Token: 0x06001090 RID: 4240 RVA: 0x00002F24 File Offset: 0x00001124
			public ExponentialFloat(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x06001091 RID: 4241 RVA: 0x00067724 File Offset: 0x00065924
			// (set) Token: 0x06001092 RID: 4242 RVA: 0x0006774F File Offset: 0x0006594F
			public unsafe static Distributions.OneSidedFloatZigguratTable zigguratTable
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Distributions.ExponentialFloat.NativeFieldInfoPtr_zigguratTable, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Distributions.ExponentialFloat.NativeFieldInfoPtr_zigguratTable, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C41 RID: 3137
			private static readonly IntPtr NativeFieldInfoPtr_zigguratTable;

			// Token: 0x04000C42 RID: 3138
			private static readonly IntPtr NativeMethodInfoPtr_F_Public_Static_Single_Single_0;

			// Token: 0x04000C43 RID: 3139
			private static readonly IntPtr NativeMethodInfoPtr_SampleFallback_Public_Static_Single_IRandom_Single_0;

			// Token: 0x04000C44 RID: 3140
			private static readonly IntPtr NativeMethodInfoPtr_Sample_Public_Static_Single_IRandom_OneSidedFloatZigguratTable_0;
		}

		// Token: 0x02000249 RID: 585
		public static class ExponentialDouble : Object
		{
			// Token: 0x06001093 RID: 4243 RVA: 0x00067764 File Offset: 0x00065964
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987284, XrefRangeEnd = 987288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double F(double x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialDouble.NativeMethodInfoPtr_F_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001094 RID: 4244 RVA: 0x000677B8 File Offset: 0x000659B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987288, XrefRangeEnd = 987292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Inv(double y)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref y;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialDouble.NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001095 RID: 4245 RVA: 0x0006780C File Offset: 0x00065A0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987292, XrefRangeEnd = 987296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Method_Public_Static_Double_Double_PDM_0(double x)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialDouble.NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001096 RID: 4246 RVA: 0x00067860 File Offset: 0x00065A60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 987296, XrefRangeEnd = 987301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double SampleFallback(IRandom random, double xMin)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xMin;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialDouble.NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001097 RID: 4247 RVA: 0x000678CC File Offset: 0x00065ACC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 987314, RefRangeEnd = 987319, XrefRangeStart = 987301, XrefRangeEnd = 987314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double Sample(IRandom random, Distributions.OneSidedDoubleZigguratTable ziggurat)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ziggurat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Distributions.ExponentialDouble.NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_OneSidedDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001098 RID: 4248 RVA: 0x0006793C File Offset: 0x00065B3C
			// Note: this type is marked as 'beforefieldinit'.
			static ExponentialDouble()
			{
				Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Distributions>.NativeClassPtr, "ExponentialDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr);
				Distributions.ExponentialDouble.NativeFieldInfoPtr_zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, "zigguratTable");
				Distributions.ExponentialDouble.NativeMethodInfoPtr_F_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, 100665673);
				Distributions.ExponentialDouble.NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, 100665674);
				Distributions.ExponentialDouble.NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, 100665675);
				Distributions.ExponentialDouble.NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, 100665676);
				Distributions.ExponentialDouble.NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_OneSidedDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Distributions.ExponentialDouble>.NativeClassPtr, 100665677);
			}

			// Token: 0x06001099 RID: 4249 RVA: 0x00002F24 File Offset: 0x00001124
			public ExponentialDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x0600109A RID: 4250 RVA: 0x000679E0 File Offset: 0x00065BE0
			// (set) Token: 0x0600109B RID: 4251 RVA: 0x00067A0B File Offset: 0x00065C0B
			public unsafe static Distributions.OneSidedDoubleZigguratTable zigguratTable
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Distributions.ExponentialDouble.NativeFieldInfoPtr_zigguratTable, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Distributions.ExponentialDouble.NativeFieldInfoPtr_zigguratTable, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C45 RID: 3141
			private static readonly IntPtr NativeFieldInfoPtr_zigguratTable;

			// Token: 0x04000C46 RID: 3142
			private static readonly IntPtr NativeMethodInfoPtr_F_Public_Static_Double_Double_0;

			// Token: 0x04000C47 RID: 3143
			private static readonly IntPtr NativeMethodInfoPtr_Inv_Public_Static_Double_Double_0;

			// Token: 0x04000C48 RID: 3144
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Double_Double_PDM_0;

			// Token: 0x04000C49 RID: 3145
			private static readonly IntPtr NativeMethodInfoPtr_SampleFallback_Public_Static_Double_IRandom_Double_0;

			// Token: 0x04000C4A RID: 3146
			private static readonly IntPtr NativeMethodInfoPtr_Sample_Public_Static_Double_IRandom_OneSidedDoubleZigguratTable_0;
		}
	}
}
