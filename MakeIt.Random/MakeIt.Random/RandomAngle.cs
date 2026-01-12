using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000005 RID: 5
	public static class RandomAngle : Object
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00003030 File Offset: 0x00001230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976683, XrefRangeEnd = 976686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleDegOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleDegOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003088 File Offset: 0x00001288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976686, XrefRangeEnd = 976689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleDegOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleDegOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000030E0 File Offset: 0x000012E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976689, XrefRangeEnd = 976692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleDegOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleDegOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003138 File Offset: 0x00001338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976692, XrefRangeEnd = 976695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleDegOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003190 File Offset: 0x00001390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976695, XrefRangeEnd = 976699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleDegOOGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleDegOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003214 File Offset: 0x00001414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976699, XrefRangeEnd = 976702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleRadOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleRadOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000326C File Offset: 0x0000146C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976702, XrefRangeEnd = 976705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleRadOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleRadOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000032C4 File Offset: 0x000014C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976705, XrefRangeEnd = 976708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleRadOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleRadOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000331C File Offset: 0x0000151C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976708, XrefRangeEnd = 976711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleRadOO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadOO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003374 File Offset: 0x00001574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976711, XrefRangeEnd = 976715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleRadOOGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleRadOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000033F8 File Offset: 0x000015F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976715, XrefRangeEnd = 976718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleDegCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleDegCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003450 File Offset: 0x00001650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976718, XrefRangeEnd = 976721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleDegCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleDegCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000034A8 File Offset: 0x000016A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976721, XrefRangeEnd = 976724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleDegCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleDegCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003500 File Offset: 0x00001700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976724, XrefRangeEnd = 976727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleDegCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003558 File Offset: 0x00001758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976727, XrefRangeEnd = 976731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleDegCOGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleDegCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000035DC File Offset: 0x000017DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976731, XrefRangeEnd = 976734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleRadCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleRadCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003634 File Offset: 0x00001834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976734, XrefRangeEnd = 976737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleRadCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleRadCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000368C File Offset: 0x0000188C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976737, XrefRangeEnd = 976740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleRadCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleRadCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000036E4 File Offset: 0x000018E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976740, XrefRangeEnd = 976743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleRadCO(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadCO_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000373C File Offset: 0x0000193C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976743, XrefRangeEnd = 976747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleRadCOGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleRadCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000037C0 File Offset: 0x000019C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976747, XrefRangeEnd = 976750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleDegOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleDegOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003818 File Offset: 0x00001A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976750, XrefRangeEnd = 976753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleDegOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleDegOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003870 File Offset: 0x00001A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976753, XrefRangeEnd = 976756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleDegOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleDegOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000038C8 File Offset: 0x00001AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976756, XrefRangeEnd = 976759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleDegOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003920 File Offset: 0x00001B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976759, XrefRangeEnd = 976763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleDegOCGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleDegOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000039A4 File Offset: 0x00001BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976763, XrefRangeEnd = 976766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleRadOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleRadOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000039FC File Offset: 0x00001BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976766, XrefRangeEnd = 976769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleRadOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleRadOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003A54 File Offset: 0x00001C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976769, XrefRangeEnd = 976772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleRadOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleRadOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003AAC File Offset: 0x00001CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976772, XrefRangeEnd = 976775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleRadOC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadOC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003B04 File Offset: 0x00001D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976775, XrefRangeEnd = 976779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleRadOCGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleRadOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003B88 File Offset: 0x00001D88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976779, XrefRangeEnd = 976783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleDegCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleDegCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003BE0 File Offset: 0x00001DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976783, XrefRangeEnd = 976787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleDegCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleDegCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003C38 File Offset: 0x00001E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976787, XrefRangeEnd = 976791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleDegCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleDegCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003C90 File Offset: 0x00001E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976791, XrefRangeEnd = 976795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleDegCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003CE8 File Offset: 0x00001EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976795, XrefRangeEnd = 976799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleDegCCGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleDegCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003D6C File Offset: 0x00001F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976799, XrefRangeEnd = 976803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float AngleRadCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_AngleRadCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003DC4 File Offset: 0x00001FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976803, XrefRangeEnd = 976807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedAngleRadCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedAngleRadCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003E1C File Offset: 0x0000201C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976807, XrefRangeEnd = 976811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HalfAngleRadCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_HalfAngleRadCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003E74 File Offset: 0x00002074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976811, XrefRangeEnd = 976815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float SignedHalfAngleRadCC(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadCC_Public_Static_Single_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003ECC File Offset: 0x000020CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976815, XrefRangeEnd = 976819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRangeGenerator<float> MakeAngleRadCCGenerator(this IRandom random, bool signed = false, bool half = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref half;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.NativeMethodInfoPtr_MakeAngleRadCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003F50 File Offset: 0x00002150
		// Note: this type is marked as 'beforefieldinit'.
		static RandomAngle()
		{
			Il2CppClassPointerStore<RandomAngle>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomAngle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr);
			RandomAngle.NativeFieldInfoPtr__floatDegreesPerTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatDegreesPerTurn");
			RandomAngle.NativeFieldInfoPtr__floatDegreesPerHalfTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatDegreesPerHalfTurn");
			RandomAngle.NativeFieldInfoPtr__floatDegreesPerQuarterTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatDegreesPerQuarterTurn");
			RandomAngle.NativeFieldInfoPtr__floatRadiansPerTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatRadiansPerTurn");
			RandomAngle.NativeFieldInfoPtr__floatRadiansPerHalfTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatRadiansPerHalfTurn");
			RandomAngle.NativeFieldInfoPtr__floatRadiansPerQuarterTurn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "_floatRadiansPerQuarterTurn");
			RandomAngle.NativeMethodInfoPtr_AngleDegOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663329);
			RandomAngle.NativeMethodInfoPtr_SignedAngleDegOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663330);
			RandomAngle.NativeMethodInfoPtr_HalfAngleDegOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663331);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663332);
			RandomAngle.NativeMethodInfoPtr_MakeAngleDegOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663333);
			RandomAngle.NativeMethodInfoPtr_AngleRadOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663334);
			RandomAngle.NativeMethodInfoPtr_SignedAngleRadOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663335);
			RandomAngle.NativeMethodInfoPtr_HalfAngleRadOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663336);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadOO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663337);
			RandomAngle.NativeMethodInfoPtr_MakeAngleRadOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663338);
			RandomAngle.NativeMethodInfoPtr_AngleDegCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663339);
			RandomAngle.NativeMethodInfoPtr_SignedAngleDegCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663340);
			RandomAngle.NativeMethodInfoPtr_HalfAngleDegCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663341);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663342);
			RandomAngle.NativeMethodInfoPtr_MakeAngleDegCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663343);
			RandomAngle.NativeMethodInfoPtr_AngleRadCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663344);
			RandomAngle.NativeMethodInfoPtr_SignedAngleRadCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663345);
			RandomAngle.NativeMethodInfoPtr_HalfAngleRadCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663346);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadCO_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663347);
			RandomAngle.NativeMethodInfoPtr_MakeAngleRadCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663348);
			RandomAngle.NativeMethodInfoPtr_AngleDegOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663349);
			RandomAngle.NativeMethodInfoPtr_SignedAngleDegOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663350);
			RandomAngle.NativeMethodInfoPtr_HalfAngleDegOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663351);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663352);
			RandomAngle.NativeMethodInfoPtr_MakeAngleDegOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663353);
			RandomAngle.NativeMethodInfoPtr_AngleRadOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663354);
			RandomAngle.NativeMethodInfoPtr_SignedAngleRadOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663355);
			RandomAngle.NativeMethodInfoPtr_HalfAngleRadOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663356);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadOC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663357);
			RandomAngle.NativeMethodInfoPtr_MakeAngleRadOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663358);
			RandomAngle.NativeMethodInfoPtr_AngleDegCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663359);
			RandomAngle.NativeMethodInfoPtr_SignedAngleDegCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663360);
			RandomAngle.NativeMethodInfoPtr_HalfAngleDegCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663361);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleDegCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663362);
			RandomAngle.NativeMethodInfoPtr_MakeAngleDegCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663363);
			RandomAngle.NativeMethodInfoPtr_AngleRadCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663364);
			RandomAngle.NativeMethodInfoPtr_SignedAngleRadCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663365);
			RandomAngle.NativeMethodInfoPtr_HalfAngleRadCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663366);
			RandomAngle.NativeMethodInfoPtr_SignedHalfAngleRadCC_Public_Static_Single_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663367);
			RandomAngle.NativeMethodInfoPtr_MakeAngleRadCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, 100663368);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomAngle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00004318 File Offset: 0x00002518
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00004336 File Offset: 0x00002536
		public unsafe static float _floatDegreesPerTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerTurn, (void*)(&value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00004348 File Offset: 0x00002548
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00004366 File Offset: 0x00002566
		public unsafe static float _floatDegreesPerHalfTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerHalfTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerHalfTurn, (void*)(&value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004378 File Offset: 0x00002578
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00004396 File Offset: 0x00002596
		public unsafe static float _floatDegreesPerQuarterTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerQuarterTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatDegreesPerQuarterTurn, (void*)(&value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000043A8 File Offset: 0x000025A8
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000043C6 File Offset: 0x000025C6
		public unsafe static float _floatRadiansPerTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerTurn, (void*)(&value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000043D8 File Offset: 0x000025D8
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000043F6 File Offset: 0x000025F6
		public unsafe static float _floatRadiansPerHalfTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerHalfTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerHalfTurn, (void*)(&value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004408 File Offset: 0x00002608
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00004426 File Offset: 0x00002626
		public unsafe static float _floatRadiansPerQuarterTurn
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerQuarterTurn, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomAngle.NativeFieldInfoPtr__floatRadiansPerQuarterTurn, (void*)(&value));
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeFieldInfoPtr__floatDegreesPerTurn;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeFieldInfoPtr__floatDegreesPerHalfTurn;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeFieldInfoPtr__floatDegreesPerQuarterTurn;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeFieldInfoPtr__floatRadiansPerTurn;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeFieldInfoPtr__floatRadiansPerHalfTurn;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeFieldInfoPtr__floatRadiansPerQuarterTurn;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_AngleDegOO_Public_Static_Single_IRandom_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleDegOO_Public_Static_Single_IRandom_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleDegOO_Public_Static_Single_IRandom_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleDegOO_Public_Static_Single_IRandom_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleDegOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_AngleRadOO_Public_Static_Single_IRandom_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleRadOO_Public_Static_Single_IRandom_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleRadOO_Public_Static_Single_IRandom_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleRadOO_Public_Static_Single_IRandom_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleRadOOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_AngleDegCO_Public_Static_Single_IRandom_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleDegCO_Public_Static_Single_IRandom_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleDegCO_Public_Static_Single_IRandom_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleDegCO_Public_Static_Single_IRandom_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleDegCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_AngleRadCO_Public_Static_Single_IRandom_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleRadCO_Public_Static_Single_IRandom_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleRadCO_Public_Static_Single_IRandom_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleRadCO_Public_Static_Single_IRandom_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleRadCOGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_AngleDegOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleDegOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleDegOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleDegOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleDegOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_AngleRadOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleRadOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleRadOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleRadOC_Public_Static_Single_IRandom_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleRadOCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_AngleDegCC_Public_Static_Single_IRandom_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleDegCC_Public_Static_Single_IRandom_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleDegCC_Public_Static_Single_IRandom_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleDegCC_Public_Static_Single_IRandom_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleDegCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_AngleRadCC_Public_Static_Single_IRandom_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_SignedAngleRadCC_Public_Static_Single_IRandom_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_HalfAngleRadCC_Public_Static_Single_IRandom_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_SignedHalfAngleRadCC_Public_Static_Single_IRandom_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_MakeAngleRadCCGenerator_Public_Static_IRangeGenerator_1_Single_IRandom_Boolean_Boolean_0;

		// Token: 0x02000006 RID: 6
		public class AngleGenerator : Object
		{
			// Token: 0x06000068 RID: 104 RVA: 0x00004438 File Offset: 0x00002638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976566, XrefRangeEnd = 976568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AngleGenerator(IRangeGenerator<float> rangeGenerator, float scale)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rangeGenerator);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr__ctor_Private_Void_IRangeGenerator_1_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x000044B0 File Offset: 0x000026B0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976578, RefRangeEnd = 976582, XrefRangeStart = 976568, XrefRangeEnd = 976578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateOO(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00004524 File Offset: 0x00002724
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976592, RefRangeEnd = 976596, XrefRangeStart = 976582, XrefRangeEnd = 976592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateSignedOO(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00004598 File Offset: 0x00002798
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976606, RefRangeEnd = 976610, XrefRangeStart = 976596, XrefRangeEnd = 976606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateCO(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006C RID: 108 RVA: 0x0000460C File Offset: 0x0000280C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976620, RefRangeEnd = 976624, XrefRangeStart = 976610, XrefRangeEnd = 976620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateSignedCO(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006D RID: 109 RVA: 0x00004680 File Offset: 0x00002880
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976634, RefRangeEnd = 976638, XrefRangeStart = 976624, XrefRangeEnd = 976634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateOC(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006E RID: 110 RVA: 0x000046F4 File Offset: 0x000028F4
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976648, RefRangeEnd = 976652, XrefRangeStart = 976638, XrefRangeEnd = 976648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateSignedOC(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x0600006F RID: 111 RVA: 0x00004768 File Offset: 0x00002968
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976662, RefRangeEnd = 976666, XrefRangeStart = 976652, XrefRangeEnd = 976662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateCC(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000070 RID: 112 RVA: 0x000047DC File Offset: 0x000029DC
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 976676, RefRangeEnd = 976680, XrefRangeStart = 976666, XrefRangeEnd = 976676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomAngle.AngleGenerator CreateSignedCC(IRandom random, float scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_AngleGenerator_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomAngle.AngleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00004850 File Offset: 0x00002A50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976680, XrefRangeEnd = 976683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomAngle.AngleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x000048A0 File Offset: 0x00002AA0
			// Note: this type is marked as 'beforefieldinit'.
			static AngleGenerator()
			{
				Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomAngle>.NativeClassPtr, "AngleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr);
				RandomAngle.AngleGenerator.NativeFieldInfoPtr__rangeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, "_rangeGenerator");
				RandomAngle.AngleGenerator.NativeFieldInfoPtr__scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, "_scale");
				RandomAngle.AngleGenerator.NativeMethodInfoPtr__ctor_Private_Void_IRangeGenerator_1_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663369);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateOO_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663370);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedOO_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663371);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateCO_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663372);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedCO_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663373);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateOC_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663374);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedOC_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663375);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateCC_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663376);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_CreateSignedCC_Public_Static_AngleGenerator_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663377);
				RandomAngle.AngleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomAngle.AngleGenerator>.NativeClassPtr, 100663378);
			}

			// Token: 0x06000073 RID: 115 RVA: 0x00002F24 File Offset: 0x00001124
			public AngleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000074 RID: 116 RVA: 0x000049BC File Offset: 0x00002BBC
			// (set) Token: 0x06000075 RID: 117 RVA: 0x000049F0 File Offset: 0x00002BF0
			public unsafe IRangeGenerator<float> _rangeGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomAngle.AngleGenerator.NativeFieldInfoPtr__rangeGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomAngle.AngleGenerator.NativeFieldInfoPtr__rangeGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000076 RID: 118 RVA: 0x00004A18 File Offset: 0x00002C18
			// (set) Token: 0x06000077 RID: 119 RVA: 0x00004A40 File Offset: 0x00002C40
			public unsafe float _scale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomAngle.AngleGenerator.NativeFieldInfoPtr__scale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomAngle.AngleGenerator.NativeFieldInfoPtr__scale)) = value;
				}
			}

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr__rangeGenerator;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr__scale;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IRangeGenerator_1_Single_Single_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeMethodInfoPtr_CreateOO_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOO_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeMethodInfoPtr_CreateCO_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCO_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeMethodInfoPtr_CreateOC_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedOC_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeMethodInfoPtr_CreateCC_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeMethodInfoPtr_CreateSignedCC_Public_Static_AngleGenerator_IRandom_Single_0;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}
	}
}
