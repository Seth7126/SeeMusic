using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000066 RID: 102
	public static class RandomInteger : Object
	{
		// Token: 0x06000399 RID: 921 RVA: 0x00018DE4 File Offset: 0x00016FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979707, XrefRangeEnd = 979710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte SByte(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_SByte_Public_Static_SByte_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00018E3C File Offset: 0x0001703C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979710, XrefRangeEnd = 979713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte SByteNonNegative(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_SByteNonNegative_Public_Static_SByte_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00018E94 File Offset: 0x00017094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979713, XrefRangeEnd = 979716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Byte(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_Byte_Public_Static_Byte_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00018EEC File Offset: 0x000170EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979716, XrefRangeEnd = 979719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short Short(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_Short_Public_Static_Int16_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00018F44 File Offset: 0x00017144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979719, XrefRangeEnd = 979722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ShortNonNegative(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_ShortNonNegative_Public_Static_Int16_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00018F9C File Offset: 0x0001719C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979722, XrefRangeEnd = 979725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort UShort(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_UShort_Public_Static_UInt16_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00018FF4 File Offset: 0x000171F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979725, XrefRangeEnd = 979729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Int(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_Int_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001904C File Offset: 0x0001724C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 979732, RefRangeEnd = 979737, XrefRangeStart = 979729, XrefRangeEnd = 979732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IntNonNegative(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_IntNonNegative_Public_Static_Int32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000190A4 File Offset: 0x000172A4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 979741, RefRangeEnd = 979746, XrefRangeStart = 979737, XrefRangeEnd = 979741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint UInt(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_UInt_Public_Static_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000190FC File Offset: 0x000172FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979746, XrefRangeEnd = 979750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long Long(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_Long_Public_Static_Int64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00019154 File Offset: 0x00017354
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 979753, RefRangeEnd = 979758, XrefRangeStart = 979750, XrefRangeEnd = 979753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long LongNonNegative(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_LongNonNegative_Public_Static_Int64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000191AC File Offset: 0x000173AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 979762, RefRangeEnd = 979767, XrefRangeStart = 979758, XrefRangeEnd = 979762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ULong(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_ULong_Public_Static_UInt64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00019204 File Offset: 0x00017404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979767, XrefRangeEnd = 979770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeOO(this IRandom random, sbyte lowerExclusive, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00019284 File Offset: 0x00017484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979770, XrefRangeEnd = 979773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeOO(this IRandom random, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000192F0 File Offset: 0x000174F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeOO(this IRandom random, byte lowerExclusive, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00019370 File Offset: 0x00017570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeOO(this IRandom random, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000193DC File Offset: 0x000175DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979773, XrefRangeEnd = 979776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeOO(this IRandom random, short lowerExclusive, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001945C File Offset: 0x0001765C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979776, XrefRangeEnd = 979779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeOO(this IRandom random, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000194C8 File Offset: 0x000176C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeOO(this IRandom random, ushort lowerExclusive, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00019548 File Offset: 0x00017748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeOO(this IRandom random, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000195B4 File Offset: 0x000177B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979779, XrefRangeEnd = 979782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeOO(this IRandom random, int lowerExclusive, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00019634 File Offset: 0x00017834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979782, XrefRangeEnd = 979785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeOO(this IRandom random, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000196A0 File Offset: 0x000178A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeOO(this IRandom random, uint lowerExclusive, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00019720 File Offset: 0x00017920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeOO(this IRandom random, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001978C File Offset: 0x0001798C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979785, XrefRangeEnd = 979788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeOO(this IRandom random, long lowerExclusive, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001980C File Offset: 0x00017A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979788, XrefRangeEnd = 979791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeOO(this IRandom random, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00019878 File Offset: 0x00017A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeOO(this IRandom random, ulong lowerExclusive, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000198F8 File Offset: 0x00017AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeOO(this IRandom random, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00019964 File Offset: 0x00017B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979791, XrefRangeEnd = 979794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeCO(this IRandom random, sbyte lowerInclusive, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000199E4 File Offset: 0x00017BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979794, XrefRangeEnd = 979797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeCO(this IRandom random, sbyte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00019A50 File Offset: 0x00017C50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeCO(this IRandom random, byte lowerInclusive, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00019AD0 File Offset: 0x00017CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeCO(this IRandom random, byte upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00019B3C File Offset: 0x00017D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979797, XrefRangeEnd = 979800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeCO(this IRandom random, short lowerInclusive, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00019BBC File Offset: 0x00017DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979800, XrefRangeEnd = 979803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeCO(this IRandom random, short upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00019C28 File Offset: 0x00017E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeCO(this IRandom random, ushort lowerInclusive, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00019CA8 File Offset: 0x00017EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeCO(this IRandom random, ushort upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00019D14 File Offset: 0x00017F14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 979806, RefRangeEnd = 979807, XrefRangeStart = 979803, XrefRangeEnd = 979806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeCO(this IRandom random, int lowerInclusive, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00019D94 File Offset: 0x00017F94
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 979808, RefRangeEnd = 979834, XrefRangeStart = 979807, XrefRangeEnd = 979808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeCO(this IRandom random, int upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00019E00 File Offset: 0x00018000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 979806, RefRangeEnd = 979807, XrefRangeStart = 979806, XrefRangeEnd = 979807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeCO(this IRandom random, uint lowerInclusive, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00019E80 File Offset: 0x00018080
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 979837, RefRangeEnd = 979962, XrefRangeStart = 979834, XrefRangeEnd = 979837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeCO(this IRandom random, uint upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00019EEC File Offset: 0x000180EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979962, XrefRangeEnd = 979965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeCO(this IRandom random, long lowerInclusive, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00019F6C File Offset: 0x0001816C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 979966, RefRangeEnd = 979972, XrefRangeStart = 979965, XrefRangeEnd = 979966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeCO(this IRandom random, long upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00019FD8 File Offset: 0x000181D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeCO(this IRandom random, ulong lowerInclusive, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001A058 File Offset: 0x00018258
		[CallerCount(47)]
		[CachedScanResults(RefRangeStart = 979975, RefRangeEnd = 980022, XrefRangeStart = 979972, XrefRangeEnd = 979975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeCO(this IRandom random, ulong upperExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0001A0C4 File Offset: 0x000182C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980022, XrefRangeEnd = 980025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeOC(this IRandom random, sbyte lowerExclusive, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001A144 File Offset: 0x00018344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980025, XrefRangeEnd = 980028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeOC(this IRandom random, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001A1B0 File Offset: 0x000183B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeOC(this IRandom random, byte lowerExclusive, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001A230 File Offset: 0x00018430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeOC(this IRandom random, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001A29C File Offset: 0x0001849C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980028, XrefRangeEnd = 980031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeOC(this IRandom random, short lowerExclusive, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0001A31C File Offset: 0x0001851C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980031, XrefRangeEnd = 980034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeOC(this IRandom random, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001A388 File Offset: 0x00018588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeOC(this IRandom random, ushort lowerExclusive, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001A408 File Offset: 0x00018608
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeOC(this IRandom random, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001A474 File Offset: 0x00018674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980034, XrefRangeEnd = 980037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeOC(this IRandom random, int lowerExclusive, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001A4F4 File Offset: 0x000186F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeOC(this IRandom random, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001A560 File Offset: 0x00018760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeOC(this IRandom random, uint lowerExclusive, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001A5E0 File Offset: 0x000187E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeOC(this IRandom random, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001A64C File Offset: 0x0001884C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980037, XrefRangeEnd = 980040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeOC(this IRandom random, long lowerExclusive, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001A6CC File Offset: 0x000188CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980040, XrefRangeEnd = 980041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeOC(this IRandom random, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001A738 File Offset: 0x00018938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeOC(this IRandom random, ulong lowerExclusive, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerExclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001A7B8 File Offset: 0x000189B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeOC(this IRandom random, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001A824 File Offset: 0x00018A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980041, XrefRangeEnd = 980042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeCC(this IRandom random, sbyte lowerInclusive, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001A8A4 File Offset: 0x00018AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980042, XrefRangeEnd = 980043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte RangeCC(this IRandom random, sbyte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001A910 File Offset: 0x00018B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeCC(this IRandom random, byte lowerInclusive, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001A990 File Offset: 0x00018B90
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 980046, RefRangeEnd = 980049, XrefRangeStart = 980043, XrefRangeEnd = 980046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte RangeCC(this IRandom random, byte upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001A9FC File Offset: 0x00018BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980049, XrefRangeEnd = 980050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeCC(this IRandom random, short lowerInclusive, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001AA7C File Offset: 0x00018C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980050, XrefRangeEnd = 980051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short RangeCC(this IRandom random, short upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeCC(this IRandom random, ushort lowerInclusive, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0001AB68 File Offset: 0x00018D68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 980054, RefRangeEnd = 980057, XrefRangeStart = 980051, XrefRangeEnd = 980054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort RangeCC(this IRandom random, ushort upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001ABD4 File Offset: 0x00018DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980058, RefRangeEnd = 980060, XrefRangeStart = 980057, XrefRangeEnd = 980058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeCC(this IRandom random, int lowerInclusive, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0001AC54 File Offset: 0x00018E54
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 980061, RefRangeEnd = 980067, XrefRangeStart = 980060, XrefRangeEnd = 980061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RangeCC(this IRandom random, int upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0001ACC0 File Offset: 0x00018EC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 980058, RefRangeEnd = 980060, XrefRangeStart = 980058, XrefRangeEnd = 980060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeCC(this IRandom random, uint lowerInclusive, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0001AD40 File Offset: 0x00018F40
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 980070, RefRangeEnd = 980079, XrefRangeStart = 980067, XrefRangeEnd = 980070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RangeCC(this IRandom random, uint upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0001ADAC File Offset: 0x00018FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980079, XrefRangeEnd = 980080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeCC(this IRandom random, long lowerInclusive, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0001AE2C File Offset: 0x0001902C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 980080, XrefRangeEnd = 980081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long RangeCC(this IRandom random, long upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001AE98 File Offset: 0x00019098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeCC(this IRandom random, ulong lowerInclusive, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowerInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0001AF18 File Offset: 0x00019118
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 980084, RefRangeEnd = 980087, XrefRangeStart = 980081, XrefRangeEnd = 980084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong RangeCC(this IRandom random, ulong upperInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref upperInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0001AF84 File Offset: 0x00019184
		// Note: this type is marked as 'beforefieldinit'.
		static RandomInteger()
		{
			Il2CppClassPointerStore<RandomInteger>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomInteger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr);
			RandomInteger.NativeMethodInfoPtr_SByte_Public_Static_SByte_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663857);
			RandomInteger.NativeMethodInfoPtr_SByteNonNegative_Public_Static_SByte_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663858);
			RandomInteger.NativeMethodInfoPtr_Byte_Public_Static_Byte_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663859);
			RandomInteger.NativeMethodInfoPtr_Short_Public_Static_Int16_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663860);
			RandomInteger.NativeMethodInfoPtr_ShortNonNegative_Public_Static_Int16_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663861);
			RandomInteger.NativeMethodInfoPtr_UShort_Public_Static_UInt16_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663862);
			RandomInteger.NativeMethodInfoPtr_Int_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663863);
			RandomInteger.NativeMethodInfoPtr_IntNonNegative_Public_Static_Int32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663864);
			RandomInteger.NativeMethodInfoPtr_UInt_Public_Static_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663865);
			RandomInteger.NativeMethodInfoPtr_Long_Public_Static_Int64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663866);
			RandomInteger.NativeMethodInfoPtr_LongNonNegative_Public_Static_Int64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663867);
			RandomInteger.NativeMethodInfoPtr_ULong_Public_Static_UInt64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663868);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663869);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663870);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663871);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663872);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663873);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663874);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663875);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663876);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663877);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663878);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663879);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663880);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663881);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663882);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663883);
			RandomInteger.NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663884);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663885);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663886);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663887);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663888);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663889);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663890);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663891);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663892);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663893);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663894);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663895);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663896);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663897);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663898);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663899);
			RandomInteger.NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663900);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663901);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663902);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663903);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663904);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663905);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663906);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663907);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663908);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663909);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663910);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663911);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663912);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663913);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663914);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663915);
			RandomInteger.NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663916);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663917);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663918);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663919);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663920);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663921);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663922);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663923);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663924);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663925);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663926);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663927);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663928);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663929);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663930);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663931);
			RandomInteger.NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomInteger>.NativeClassPtr, 100663932);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomInteger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_SByte_Public_Static_SByte_IRandom_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_SByteNonNegative_Public_Static_SByte_IRandom_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_Byte_Public_Static_Byte_IRandom_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_Short_Public_Static_Int16_IRandom_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_ShortNonNegative_Public_Static_Int16_IRandom_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_UShort_Public_Static_UInt16_IRandom_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_Int_Public_Static_Int32_IRandom_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_IntNonNegative_Public_Static_Int32_IRandom_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_UInt_Public_Static_UInt32_IRandom_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_Long_Public_Static_Int64_IRandom_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_LongNonNegative_Public_Static_Int64_IRandom_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_ULong_Public_Static_UInt64_IRandom_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_SByte_IRandom_SByte_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Byte_IRandom_Byte_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int16_IRandom_Int16_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt16_IRandom_UInt16_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt32_IRandom_UInt32_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_Int64_IRandom_Int64_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_RangeOO_Public_Static_UInt64_IRandom_UInt64_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_SByte_IRandom_SByte_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Byte_IRandom_Byte_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int16_IRandom_Int16_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt16_IRandom_UInt16_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt32_IRandom_UInt32_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_Int64_IRandom_Int64_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_RangeCO_Public_Static_UInt64_IRandom_UInt64_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_SByte_IRandom_SByte_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Byte_IRandom_Byte_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int16_IRandom_Int16_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt16_IRandom_UInt16_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt32_IRandom_UInt32_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_Int64_IRandom_Int64_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_RangeOC_Public_Static_UInt64_IRandom_UInt64_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_SByte_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_SByte_IRandom_SByte_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_Byte_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Byte_IRandom_Byte_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_Int16_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int16_IRandom_Int16_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_UInt16_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt16_IRandom_UInt16_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_Int32_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int32_IRandom_Int32_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_UInt32_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt32_IRandom_UInt32_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_Int64_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_Int64_IRandom_Int64_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_UInt64_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_RangeCC_Public_Static_UInt64_IRandom_UInt64_0;
	}
}
