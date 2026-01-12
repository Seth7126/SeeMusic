using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using MakeIt.Random.Detail;

namespace MakeIt.Random
{
	// Token: 0x02000008 RID: 8
	public static class RandomBits : Object
	{
		// Token: 0x06000099 RID: 153 RVA: 0x000057CC File Offset: 0x000039CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976982, XrefRangeEnd = 976985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Bit(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_Bit_Public_Static_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005824 File Offset: 0x00003A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976985, XrefRangeEnd = 976989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeBitGenerator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_MakeBitGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005884 File Offset: 0x00003A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976989, XrefRangeEnd = 976993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Bits32(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000058DC File Offset: 0x00003ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976993, XrefRangeEnd = 976997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeBits32Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000593C File Offset: 0x00003B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976997, XrefRangeEnd = 977000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint Bits32(this IRandom random, int bitCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000059A8 File Offset: 0x00003BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977000, XrefRangeEnd = 977007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<uint> MakeBits32Generator(this IRandom random, int bitCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<uint>>(intPtr3) : null;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005A1C File Offset: 0x00003C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977007, XrefRangeEnd = 977011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong Bits64(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00005A74 File Offset: 0x00003C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977011, XrefRangeEnd = 977016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeBits64Generator(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005AD4 File Offset: 0x00003CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977016, XrefRangeEnd = 977019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong Bits64(this IRandom random, int bitCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005B40 File Offset: 0x00003D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 977019, XrefRangeEnd = 977027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<ulong> MakeBits64Generator(this IRandom random, int bitCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<ulong>>(intPtr3) : null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005BB4 File Offset: 0x00003DB4
		// Note: this type is marked as 'beforefieldinit'.
		static RandomBits()
		{
			Il2CppClassPointerStore<RandomBits>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomBits");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits>.NativeClassPtr);
			RandomBits.NativeMethodInfoPtr_Bit_Public_Static_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663408);
			RandomBits.NativeMethodInfoPtr_MakeBitGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663409);
			RandomBits.NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663410);
			RandomBits.NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663411);
			RandomBits.NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663412);
			RandomBits.NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663413);
			RandomBits.NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663414);
			RandomBits.NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663415);
			RandomBits.NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663416);
			RandomBits.NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, 100663417);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomBits(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_Bit_Public_Static_UInt32_IRandom_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_MakeBitGenerator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_Bits32_Public_Static_UInt32_IRandom_Int32_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_MakeBits32Generator_Public_Static_IRangeGenerator_1_UInt32_IRandom_Int32_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_Bits64_Public_Static_UInt64_IRandom_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_MakeBits64Generator_Public_Static_IRangeGenerator_1_UInt64_IRandom_Int32_0;

		// Token: 0x02000009 RID: 9
		public class SingleBitGenerator32 : BufferedBitGenerator
		{
			// Token: 0x060000A5 RID: 165 RVA: 0x00005CAC File Offset: 0x00003EAC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SingleBitGenerator32(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.SingleBitGenerator32>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.SingleBitGenerator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000A6 RID: 166 RVA: 0x00005D10 File Offset: 0x00003F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976970, XrefRangeEnd = 976971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual uint Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.SingleBitGenerator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000A7 RID: 167 RVA: 0x00005D60 File Offset: 0x00003F60
			// Note: this type is marked as 'beforefieldinit'.
			static SingleBitGenerator32()
			{
				Il2CppClassPointerStore<RandomBits.SingleBitGenerator32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "SingleBitGenerator32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.SingleBitGenerator32>.NativeClassPtr);
				RandomBits.SingleBitGenerator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.SingleBitGenerator32>.NativeClassPtr, 100663418);
				RandomBits.SingleBitGenerator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.SingleBitGenerator32>.NativeClassPtr, 100663419);
			}

			// Token: 0x060000A8 RID: 168 RVA: 0x00005DB3 File Offset: 0x00003FB3
			public SingleBitGenerator32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
		}

		// Token: 0x0200000A RID: 10
		public class SingleBitGenerator64 : BufferedBitGenerator
		{
			// Token: 0x060000A9 RID: 169 RVA: 0x00005DBC File Offset: 0x00003FBC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 503658, RefRangeEnd = 503659, XrefRangeStart = 503658, XrefRangeEnd = 503659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SingleBitGenerator64(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.SingleBitGenerator64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.SingleBitGenerator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000AA RID: 170 RVA: 0x00005E20 File Offset: 0x00004020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976971, XrefRangeEnd = 976972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual ulong Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.SingleBitGenerator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000AB RID: 171 RVA: 0x00005E70 File Offset: 0x00004070
			// Note: this type is marked as 'beforefieldinit'.
			static SingleBitGenerator64()
			{
				Il2CppClassPointerStore<RandomBits.SingleBitGenerator64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "SingleBitGenerator64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.SingleBitGenerator64>.NativeClassPtr);
				RandomBits.SingleBitGenerator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.SingleBitGenerator64>.NativeClassPtr, 100663420);
				RandomBits.SingleBitGenerator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.SingleBitGenerator64>.NativeClassPtr, 100663421);
			}

			// Token: 0x060000AC RID: 172 RVA: 0x00005DB3 File Offset: 0x00003FB3
			public SingleBitGenerator64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
		}

		// Token: 0x0200000B RID: 11
		public class MultiBitPow2Generator32 : BufferedPow2RangeGeneratorBase
		{
			// Token: 0x060000AD RID: 173 RVA: 0x00005EC4 File Offset: 0x000040C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976972, XrefRangeEnd = 976973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MultiBitPow2Generator32(IRandom random, int bitCount, ulong bitMask)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator32>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPow2Generator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000AE RID: 174 RVA: 0x00005F4C File Offset: 0x0000414C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976973, XrefRangeEnd = 976974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual uint Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPow2Generator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000AF RID: 175 RVA: 0x00005F9C File Offset: 0x0000419C
			// Note: this type is marked as 'beforefieldinit'.
			static MultiBitPow2Generator32()
			{
				Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "MultiBitPow2Generator32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator32>.NativeClassPtr);
				RandomBits.MultiBitPow2Generator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator32>.NativeClassPtr, 100663422);
				RandomBits.MultiBitPow2Generator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator32>.NativeClassPtr, 100663423);
			}

			// Token: 0x060000B0 RID: 176 RVA: 0x00005FEF File Offset: 0x000041EF
			public MultiBitPow2Generator32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
		}

		// Token: 0x0200000C RID: 12
		public class MultiBitPowPow2Generator32 : BufferedPowPow2RangeGeneratorBase
		{
			// Token: 0x060000B1 RID: 177 RVA: 0x00005FF8 File Offset: 0x000041F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976974, XrefRangeEnd = 976975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MultiBitPowPow2Generator32(IRandom random, int bitCount, ulong bitMask)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator32>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPowPow2Generator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000B2 RID: 178 RVA: 0x00006080 File Offset: 0x00004280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976975, XrefRangeEnd = 976976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual uint Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPowPow2Generator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000B3 RID: 179 RVA: 0x000060D0 File Offset: 0x000042D0
			// Note: this type is marked as 'beforefieldinit'.
			static MultiBitPowPow2Generator32()
			{
				Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "MultiBitPowPow2Generator32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator32>.NativeClassPtr);
				RandomBits.MultiBitPowPow2Generator32.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator32>.NativeClassPtr, 100663424);
				RandomBits.MultiBitPowPow2Generator32.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator32>.NativeClassPtr, 100663425);
			}

			// Token: 0x060000B4 RID: 180 RVA: 0x00006123 File Offset: 0x00004323
			public MultiBitPowPow2Generator32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt32_0;
		}

		// Token: 0x0200000D RID: 13
		public class MultiBitPow2Generator64 : BufferedPow2RangeGeneratorBase
		{
			// Token: 0x060000B5 RID: 181 RVA: 0x0000612C File Offset: 0x0000432C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MultiBitPow2Generator64(IRandom random, int bitCount, ulong bitMask)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator64>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPow2Generator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x000061B4 File Offset: 0x000043B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976976, XrefRangeEnd = 976977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual ulong Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPow2Generator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000B7 RID: 183 RVA: 0x00006204 File Offset: 0x00004404
			// Note: this type is marked as 'beforefieldinit'.
			static MultiBitPow2Generator64()
			{
				Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "MultiBitPow2Generator64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator64>.NativeClassPtr);
				RandomBits.MultiBitPow2Generator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator64>.NativeClassPtr, 100663426);
				RandomBits.MultiBitPow2Generator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPow2Generator64>.NativeClassPtr, 100663427);
			}

			// Token: 0x060000B8 RID: 184 RVA: 0x00005FEF File Offset: 0x000041EF
			public MultiBitPow2Generator64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
		}

		// Token: 0x0200000E RID: 14
		public class MultiBitPowPow2Generator64 : BufferedPowPow2RangeGeneratorBase
		{
			// Token: 0x060000B9 RID: 185 RVA: 0x00006258 File Offset: 0x00004458
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MultiBitPowPow2Generator64(IRandom random, int bitCount, ulong bitMask)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator64>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitMask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPowPow2Generator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000BA RID: 186 RVA: 0x000062E0 File Offset: 0x000044E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976977, XrefRangeEnd = 976978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual ulong Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitPowPow2Generator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000BB RID: 187 RVA: 0x00006330 File Offset: 0x00004530
			// Note: this type is marked as 'beforefieldinit'.
			static MultiBitPowPow2Generator64()
			{
				Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "MultiBitPowPow2Generator64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator64>.NativeClassPtr);
				RandomBits.MultiBitPowPow2Generator64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator64>.NativeClassPtr, 100663428);
				RandomBits.MultiBitPowPow2Generator64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitPowPow2Generator64>.NativeClassPtr, 100663429);
			}

			// Token: 0x060000BC RID: 188 RVA: 0x00006123 File Offset: 0x00004323
			public MultiBitPowPow2Generator64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Int32_UInt64_0;

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
		}

		// Token: 0x0200000F RID: 15
		public class MultiBitGeneratorUInt64 : Object
		{
			// Token: 0x060000BD RID: 189 RVA: 0x00006384 File Offset: 0x00004584
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MultiBitGeneratorUInt64(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitGeneratorUInt64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000BE RID: 190 RVA: 0x000063E8 File Offset: 0x000045E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976978, XrefRangeEnd = 976982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual ulong Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomBits.MultiBitGeneratorUInt64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00006438 File Offset: 0x00004638
			// Note: this type is marked as 'beforefieldinit'.
			static MultiBitGeneratorUInt64()
			{
				Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomBits>.NativeClassPtr, "MultiBitGeneratorUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr);
				RandomBits.MultiBitGeneratorUInt64.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr, "_random");
				RandomBits.MultiBitGeneratorUInt64.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr, 100663430);
				RandomBits.MultiBitGeneratorUInt64.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomBits.MultiBitGeneratorUInt64>.NativeClassPtr, 100663431);
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00002F24 File Offset: 0x00001124
			public MultiBitGeneratorUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x000064A0 File Offset: 0x000046A0
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x000064D4 File Offset: 0x000046D4
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomBits.MultiBitGeneratorUInt64.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomBits.MultiBitGeneratorUInt64.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000093 RID: 147
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_UInt64_0;
		}
	}
}
