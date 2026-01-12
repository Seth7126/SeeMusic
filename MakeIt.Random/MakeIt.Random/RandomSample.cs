using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using MakeIt.Random.Detail;
using UnityEngine;

namespace MakeIt.Random
{
	// Token: 0x020001D1 RID: 465
	public static class RandomSample : global::Il2CppSystem.Object
	{
		// Token: 0x06000A74 RID: 2676 RVA: 0x00044C54 File Offset: 0x00042E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983454, XrefRangeEnd = 983455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float UniformSample(this IRandom random, float x0, float x1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_UniformSample_Public_Static_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00044CD4 File Offset: 0x00042ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983455, XrefRangeEnd = 983460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeUniformSampleGenerator(this IRandom random, float x0, float x1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00044D58 File Offset: 0x00042F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983460, XrefRangeEnd = 983461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double UniformSample(this IRandom random, double x0, double x1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_UniformSample_Public_Static_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00044DD8 File Offset: 0x00042FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983461, XrefRangeEnd = 983466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeUniformSampleGenerator(this IRandom random, double x0, double x1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00044E5C File Offset: 0x0004305C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983466, XrefRangeEnd = 983472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float TriangularSample(this IRandom random, float x0, float x1, float x2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_TriangularSample_Public_Static_Single_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00044EF0 File Offset: 0x000430F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983472, XrefRangeEnd = 983477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeTriangularSampleGenerator(this IRandom random, float x0, float x1, float x2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00044F88 File Offset: 0x00043188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983477, XrefRangeEnd = 983487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double TriangularSample(this IRandom random, double x0, double x1, double x2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_TriangularSample_Public_Static_Double_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0004501C File Offset: 0x0004321C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983487, XrefRangeEnd = 983492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeTriangularSampleGenerator(this IRandom random, double x0, double x1, double x2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x000450B4 File Offset: 0x000432B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983492, XrefRangeEnd = 983499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float TrapezoidalSample(this IRandom random, float x0, float x1, float x2, float x3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x00045158 File Offset: 0x00043358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983499, XrefRangeEnd = 983503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeTrapezoidalSampleGenerator(this IRandom random, float x0, float x1, float x2, float x3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00045204 File Offset: 0x00043404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983503, XrefRangeEnd = 983515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double TrapezoidalSample(this IRandom random, double x0, double x1, double x2, double x3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x000452A8 File Offset: 0x000434A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983515, XrefRangeEnd = 983519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeTrapezoidalSampleGenerator(this IRandom random, double x0, double x1, double x2, double x3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00045354 File Offset: 0x00043554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983519, XrefRangeEnd = 983521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float LinearSample(this IRandom random, float x0, float y0, float x1, float y1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000453F8 File Offset: 0x000435F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983521, XrefRangeEnd = 983523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float LinearSample(this IRandom random, Vector2 p0, Vector2 p1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00045478 File Offset: 0x00043678
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 983523, RefRangeEnd = 983527, XrefRangeStart = 983523, XrefRangeEnd = 983523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float LinearSample(this IRandom random, float x0, float y0, float x1, float y1, float n)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_LinearSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00045530 File Offset: 0x00043730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983527, XrefRangeEnd = 983528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeLinearSampleGenerator(this IRandom random, float x0, float y0, float x1, float y1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000455DC File Offset: 0x000437DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983528, XrefRangeEnd = 983529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeLinearSampleGenerator(this IRandom random, Vector2 p0, Vector2 p1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00045660 File Offset: 0x00043860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983529, XrefRangeEnd = 983531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double LinearSample(this IRandom random, double x0, double y0, double x1, double y1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00045704 File Offset: 0x00043904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 983538, RefRangeEnd = 983540, XrefRangeStart = 983531, XrefRangeEnd = 983538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double LinearSample(this IRandom random, double x0, double y0, double x1, double y1, double n)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_LinearSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000457BC File Offset: 0x000439BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983540, XrefRangeEnd = 983541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeLinearSampleGenerator(this IRandom random, double x0, double y0, double x1, double y1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00045868 File Offset: 0x00043A68
		[CallerCount(0)]
		public unsafe static void CalculateHermiteSplineCDFCoefficients(float x0, float y0, float m0, float x1, float y1, float m1, out float k4, out float k3, out float k2, out float k1, out float area)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k3;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k2;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k1;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &area;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Single_Single_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00045974 File Offset: 0x00043B74
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 983543, RefRangeEnd = 983550, XrefRangeStart = 983541, XrefRangeEnd = 983543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float FindRoot(float k4, float k3, float k2, float k1, float area, float t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref k4;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k3;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref area;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_FindRoot_Private_Static_Single_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00045A28 File Offset: 0x00043C28
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 983552, RefRangeEnd = 983555, XrefRangeStart = 983550, XrefRangeEnd = 983552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HermiteSplineSample(this IRandom random, float x0, float y0, float m0, float x1, float y1, float m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00045AF4 File Offset: 0x00043CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983555, XrefRangeEnd = 983556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HermiteSplineSample(this IRandom random, Vector2 p0, float m0, Vector2 p1, float m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Vector2_Single_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00045B98 File Offset: 0x00043D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983556, XrefRangeEnd = 983563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HermiteSplineSample(this IRandom random, Keyframe kf0, Keyframe kf1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kf0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kf1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Keyframe_Keyframe_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00045C18 File Offset: 0x00043E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983563, XrefRangeEnd = 983572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HermiteSplineSample(this IRandom random, AnimationCurve curve, int segmentIndex = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref segmentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_AnimationCurve_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00045C9C File Offset: 0x00043E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983572, XrefRangeEnd = 983573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float HermiteSplineSample(this IRandom random, float x0, float y0, float m0, float x1, float y1, float m1, float t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00045D7C File Offset: 0x00043F7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983573, XrefRangeEnd = 983574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeHermiteSplineSampleGenerator(this IRandom random, float x0, float y0, float m0, float x1, float y1, float m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00045E4C File Offset: 0x0004404C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983574, XrefRangeEnd = 983575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeHermiteSplineSampleGenerator(this IRandom random, Vector2 p0, float m0, Vector2 p1, float m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Single_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00045EF8 File Offset: 0x000440F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983575, XrefRangeEnd = 983582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeHermiteSplineSampleGenerator(this IRandom random, Keyframe kf0, Keyframe kf1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kf0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kf1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Keyframe_Keyframe_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00045F7C File Offset: 0x0004417C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983582, XrefRangeEnd = 983591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeHermiteSplineSampleGenerator(this IRandom random, AnimationCurve curve, int segmentIndex = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref segmentIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00046008 File Offset: 0x00044208
		[CallerCount(0)]
		public unsafe static void CalculateHermiteSplineCDFCoefficients(double x0, double y0, double m0, double x1, double y1, double m1, out double k4, out double k3, out double k2, out double k1, out double area)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k3;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k2;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &k1;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &area;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Double_Double_Double_Double_Double_Double_byref_Double_byref_Double_byref_Double_byref_Double_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00046114 File Offset: 0x00044314
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 983596, RefRangeEnd = 983600, XrefRangeStart = 983591, XrefRangeEnd = 983596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double FindRoot(double k4, double k3, double k2, double k1, double area, double t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref k4;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k3;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k1;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref area;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_FindRoot_Private_Static_Double_Double_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x000461C8 File Offset: 0x000443C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983600, XrefRangeEnd = 983602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double HermiteSplineSample(this IRandom random, double x0, double y0, double m0, double x1, double y1, double m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00046294 File Offset: 0x00044494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983602, XrefRangeEnd = 983603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double HermiteSplineSample(this IRandom random, double x0, double y0, double m0, double x1, double y1, double m1, double t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00046374 File Offset: 0x00044574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983603, XrefRangeEnd = 983604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeHermiteSplineSampleGenerator(this IRandom random, double x0, double y0, double m0, double x1, double y1, double m1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00046444 File Offset: 0x00044644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983604, XrefRangeEnd = 983609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float NormalSample(this IRandom random, float mean, float standardDeviation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x000464C4 File Offset: 0x000446C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983609, XrefRangeEnd = 983614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float NormalSample(this IRandom random, float mean, float standardDeviation, float min, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00046568 File Offset: 0x00044768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983614, XrefRangeEnd = 983622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000465EC File Offset: 0x000447EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983622, XrefRangeEnd = 983626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation, Distributions.TwoSidedSymmetricFloatZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00046688 File Offset: 0x00044888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983626, XrefRangeEnd = 983651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00046734 File Offset: 0x00044934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983651, XrefRangeEnd = 983659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation, float min, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x000467E0 File Offset: 0x000449E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983659, XrefRangeEnd = 983663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation, float min, float max, Distributions.TwoSidedSymmetricFloatZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000468A4 File Offset: 0x00044AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983663, XrefRangeEnd = 983688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeNormalSampleGenerator(this IRandom random, float mean, float standardDeviation, float min, float max, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00046974 File Offset: 0x00044B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983688, XrefRangeEnd = 983693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double NormalSample(this IRandom random, double mean, double standardDeviation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x000469F4 File Offset: 0x00044BF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983693, XrefRangeEnd = 983698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double NormalSample(this IRandom random, double mean, double standardDeviation, double min, double max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00046A98 File Offset: 0x00044C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983698, XrefRangeEnd = 983706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00046B1C File Offset: 0x00044D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983706, XrefRangeEnd = 983710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation, Distributions.TwoSidedSymmetricDoubleZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00046BB8 File Offset: 0x00044DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983710, XrefRangeEnd = 983735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00046C64 File Offset: 0x00044E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983735, XrefRangeEnd = 983743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation, double min, double max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00046D10 File Offset: 0x00044F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983743, XrefRangeEnd = 983747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation, double min, double max, Distributions.TwoSidedSymmetricDoubleZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00046DD4 File Offset: 0x00044FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983747, XrefRangeEnd = 983772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeNormalSampleGenerator(this IRandom random, double mean, double standardDeviation, double min, double max, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00046EA4 File Offset: 0x000450A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983772, XrefRangeEnd = 983777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ExponentialSample(this IRandom random, float eventRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00046F10 File Offset: 0x00045110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983777, XrefRangeEnd = 983782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ExponentialSample(this IRandom random, float eventRate, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00046F90 File Offset: 0x00045190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983782, XrefRangeEnd = 983790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00047004 File Offset: 0x00045204
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983790, XrefRangeEnd = 983794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate, Distributions.OneSidedFloatZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_OneSidedFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00047090 File Offset: 0x00045290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983794, XrefRangeEnd = 983819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00047128 File Offset: 0x00045328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983819, XrefRangeEnd = 983827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000471AC File Offset: 0x000453AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983827, XrefRangeEnd = 983831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate, float max, Distributions.OneSidedFloatZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_OneSidedFloatZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00047248 File Offset: 0x00045448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983831, XrefRangeEnd = 983856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakeExponentialSampleGenerator(this IRandom random, float eventRate, float max, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000472F4 File Offset: 0x000454F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983856, XrefRangeEnd = 983861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ExponentialSample(this IRandom random, double eventRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00047360 File Offset: 0x00045560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983861, XrefRangeEnd = 983866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ExponentialSample(this IRandom random, double eventRate, double max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000473E0 File Offset: 0x000455E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983866, XrefRangeEnd = 983874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00047454 File Offset: 0x00045654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983874, XrefRangeEnd = 983878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate, Distributions.OneSidedDoubleZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_OneSidedDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000474E0 File Offset: 0x000456E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983878, XrefRangeEnd = 983903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00047578 File Offset: 0x00045778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983903, XrefRangeEnd = 983911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate, double max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000475FC File Offset: 0x000457FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983911, XrefRangeEnd = 983915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate, double max, Distributions.OneSidedDoubleZigguratTable lookupTable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookupTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_OneSidedDoubleZigguratTable_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00047698 File Offset: 0x00045898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983915, XrefRangeEnd = 983940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakeExponentialSampleGenerator(this IRandom random, double eventRate, double max, int lookupTableSize, double epsilon = 1E-10)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lookupTableSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref epsilon;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00047744 File Offset: 0x00045944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983940, XrefRangeEnd = 983941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int BinarySearch(uint n, Il2CppStructArray<uint> cdf)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cdf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt32_Il2CppStructArray_1_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000477B0 File Offset: 0x000459B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983941, XrefRangeEnd = 983942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int BinarySearch(ulong n, Il2CppStructArray<ulong> cdf)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cdf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt64_Il2CppStructArray_1_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0004781C File Offset: 0x00045A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983942, XrefRangeEnd = 983946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseUniformSample(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000478A4 File Offset: 0x00045AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983946, XrefRangeEnd = 983950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseUniformSample(this IRandom random, Il2CppStructArray<Vector2> p, float xLast)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xLast;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00047928 File Offset: 0x00045B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983950, XrefRangeEnd = 983954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseWeightedUniformSample(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x000479B0 File Offset: 0x00045BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983954, XrefRangeEnd = 983955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseUniformSampleGenerator(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00047A40 File Offset: 0x00045C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983955, XrefRangeEnd = 983956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseUniformSampleGenerator(this IRandom random, Il2CppStructArray<Vector2> p, float xLast)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xLast;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00047ACC File Offset: 0x00045CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983956, XrefRangeEnd = 983957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseWeightedUniformSampleGenerator(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00047B5C File Offset: 0x00045D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983957, XrefRangeEnd = 983961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double PiecewiseUniformSample(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00047BE4 File Offset: 0x00045DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983961, XrefRangeEnd = 983965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double PiecewiseWeightedUniformSample(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00047C6C File Offset: 0x00045E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983965, XrefRangeEnd = 983966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakePiecewiseUniformSampleGenerator(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00047CFC File Offset: 0x00045EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983966, XrefRangeEnd = 983967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakePiecewiseWeightedUniformSampleGenerator(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> weights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00047D8C File Offset: 0x00045F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983967, XrefRangeEnd = 983972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseLinearSample(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00047E14 File Offset: 0x00046014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983972, XrefRangeEnd = 983977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseLinearSample(this IRandom random, Il2CppStructArray<Vector2> p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00047E84 File Offset: 0x00046084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983977, XrefRangeEnd = 983981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseLinearSampleGenerator(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00047F14 File Offset: 0x00046114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983981, XrefRangeEnd = 983985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseLinearSampleGenerator(this IRandom random, Il2CppStructArray<Vector2> p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00047F8C File Offset: 0x0004618C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983985, XrefRangeEnd = 983990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double PiecewiseLinearSample(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00048014 File Offset: 0x00046214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983990, XrefRangeEnd = 983994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakePiecewiseLinearSampleGenerator(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x000480A4 File Offset: 0x000462A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983994, XrefRangeEnd = 984013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseHermiteSample(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y, Il2CppStructArray<float> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00048144 File Offset: 0x00046344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984013, XrefRangeEnd = 984032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseHermiteSample(this IRandom random, Il2CppStructArray<Vector2> p, Il2CppStructArray<float> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x000481CC File Offset: 0x000463CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984032, XrefRangeEnd = 984071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseHermiteSample(this IRandom random, Il2CppStructArray<Keyframe> keyframes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyframes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Keyframe_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0004823C File Offset: 0x0004643C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984071, XrefRangeEnd = 984116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PiecewiseHermiteSample(this IRandom random, AnimationCurve curve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_AnimationCurve_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x000482AC File Offset: 0x000464AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984116, XrefRangeEnd = 984120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseHermiteSampleGenerator(this IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y, Il2CppStructArray<float> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00048354 File Offset: 0x00046554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984120, XrefRangeEnd = 984124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseHermiteSampleGenerator(this IRandom random, Il2CppStructArray<Vector2> p, Il2CppStructArray<float> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x000483E4 File Offset: 0x000465E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984124, XrefRangeEnd = 984128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseHermiteSampleGenerator(this IRandom random, Il2CppStructArray<Keyframe> keyframes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyframes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Keyframe_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0004845C File Offset: 0x0004665C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984128, XrefRangeEnd = 984132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<float> MakePiecewiseHermiteSampleGenerator(this IRandom random, AnimationCurve curve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x000484D4 File Offset: 0x000466D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984132, XrefRangeEnd = 984151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double PiecewiseHermiteSample(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y, Il2CppStructArray<double> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00048574 File Offset: 0x00046774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 984151, XrefRangeEnd = 984155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ISampleGenerator<double> MakePiecewiseHermiteSampleGenerator(this IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y, Il2CppStructArray<double> m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0004861C File Offset: 0x0004681C
		// Note: this type is marked as 'beforefieldinit'.
		static RandomSample()
		{
			Il2CppClassPointerStore<RandomSample>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomSample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample>.NativeClassPtr);
			RandomSample.NativeMethodInfoPtr_UniformSample_Public_Static_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664880);
			RandomSample.NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664881);
			RandomSample.NativeMethodInfoPtr_UniformSample_Public_Static_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664882);
			RandomSample.NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664883);
			RandomSample.NativeMethodInfoPtr_TriangularSample_Public_Static_Single_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664884);
			RandomSample.NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664885);
			RandomSample.NativeMethodInfoPtr_TriangularSample_Public_Static_Double_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664886);
			RandomSample.NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664887);
			RandomSample.NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664888);
			RandomSample.NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664889);
			RandomSample.NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664890);
			RandomSample.NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664891);
			RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664892);
			RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664893);
			RandomSample.NativeMethodInfoPtr_LinearSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664894);
			RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664895);
			RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664896);
			RandomSample.NativeMethodInfoPtr_LinearSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664897);
			RandomSample.NativeMethodInfoPtr_LinearSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664898);
			RandomSample.NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664899);
			RandomSample.NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Single_Single_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664900);
			RandomSample.NativeMethodInfoPtr_FindRoot_Private_Static_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664901);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664902);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Vector2_Single_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664903);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Keyframe_Keyframe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664904);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_AnimationCurve_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664905);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664906);
			RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664907);
			RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Single_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664908);
			RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Keyframe_Keyframe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664909);
			RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664910);
			RandomSample.NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Double_Double_Double_Double_Double_Double_byref_Double_byref_Double_byref_Double_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664911);
			RandomSample.NativeMethodInfoPtr_FindRoot_Private_Static_Double_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664912);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664913);
			RandomSample.NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664914);
			RandomSample.NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664915);
			RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664916);
			RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664917);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664918);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664919);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664920);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664921);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664922);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664923);
			RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664924);
			RandomSample.NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664925);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664926);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664927);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664928);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664929);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664930);
			RandomSample.NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664931);
			RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664932);
			RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664933);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664934);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_OneSidedFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664935);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664936);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664937);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_OneSidedFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664938);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664939);
			RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664940);
			RandomSample.NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664941);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664942);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_OneSidedDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664943);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664944);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664945);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_OneSidedDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664946);
			RandomSample.NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664947);
			RandomSample.NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt32_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664948);
			RandomSample.NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt64_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664949);
			RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664950);
			RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664951);
			RandomSample.NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664952);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664953);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664954);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664955);
			RandomSample.NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664956);
			RandomSample.NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664957);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664958);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664959);
			RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664960);
			RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664961);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664962);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664963);
			RandomSample.NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664964);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664965);
			RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664966);
			RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664967);
			RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Keyframe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664968);
			RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664969);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664970);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664971);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Keyframe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664972);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664973);
			RandomSample.NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664974);
			RandomSample.NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, 100664975);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomSample(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_UniformSample_Public_Static_Single_IRandom_Single_Single_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_UniformSample_Public_Static_Double_IRandom_Double_Double_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_MakeUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr_TriangularSample_Public_Static_Single_IRandom_Single_Single_Single_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_TriangularSample_Public_Static_Double_IRandom_Double_Double_Double_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_MakeTriangularSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr_TrapezoidalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_MakeTrapezoidalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_LinearSample_Public_Static_Single_IRandom_Vector2_Vector2_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_LinearSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Vector2_0;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_LinearSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr_LinearSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_MakeLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Single_Single_Single_Single_Single_Single_byref_Single_byref_Single_byref_Single_byref_Single_byref_Single_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_FindRoot_Private_Static_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Vector2_Single_Vector2_Single_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_Keyframe_Keyframe_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Single_IRandom_AnimationCurve_Int32_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Single_IRandom_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Vector2_Single_Vector2_Single_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Keyframe_Keyframe_0;

		// Token: 0x040007E3 RID: 2019
		private static readonly IntPtr NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_Int32_0;

		// Token: 0x040007E4 RID: 2020
		private static readonly IntPtr NativeMethodInfoPtr_CalculateHermiteSplineCDFCoefficients_Private_Static_Void_Double_Double_Double_Double_Double_Double_byref_Double_byref_Double_byref_Double_byref_Double_byref_Double_0;

		// Token: 0x040007E5 RID: 2021
		private static readonly IntPtr NativeMethodInfoPtr_FindRoot_Private_Static_Double_Double_Double_Double_Double_Double_Double_0;

		// Token: 0x040007E6 RID: 2022
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Public_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_0;

		// Token: 0x040007E7 RID: 2023
		private static readonly IntPtr NativeMethodInfoPtr_HermiteSplineSample_Private_Static_Double_IRandom_Double_Double_Double_Double_Double_Double_Double_0;

		// Token: 0x040007E8 RID: 2024
		private static readonly IntPtr NativeMethodInfoPtr_MakeHermiteSplineSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0;

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_0;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeMethodInfoPtr_NormalSample_Public_Static_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0;

		// Token: 0x040007F0 RID: 2032
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Int32_Double_0;

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_0;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeMethodInfoPtr_NormalSample_Public_Static_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr_MakeNormalSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Int32_Double_0;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_0;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeMethodInfoPtr_ExponentialSample_Public_Static_Single_IRandom_Single_Single_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_0;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_OneSidedFloatZigguratTable_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Int32_Double_0;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_0;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_OneSidedFloatZigguratTable_0;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Int32_Double_0;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_0;

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeMethodInfoPtr_ExponentialSample_Public_Static_Double_IRandom_Double_Double_0;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_0;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_OneSidedDoubleZigguratTable_0;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Int32_Double_0;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_0;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_OneSidedDoubleZigguratTable_0;

		// Token: 0x04000808 RID: 2056
		private static readonly IntPtr NativeMethodInfoPtr_MakeExponentialSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Int32_Double_0;

		// Token: 0x04000809 RID: 2057
		private static readonly IntPtr NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt32_Il2CppStructArray_1_UInt32_0;

		// Token: 0x0400080A RID: 2058
		private static readonly IntPtr NativeMethodInfoPtr_BinarySearch_Private_Static_Int32_UInt64_Il2CppStructArray_1_UInt64_0;

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Single_0;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseWeightedUniformSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseWeightedUniformSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_0;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseLinearSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseLinearSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_Il2CppStructArray_1_Keyframe_0;

		// Token: 0x0400081E RID: 2078
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Single_IRandom_AnimationCurve_0;

		// Token: 0x0400081F RID: 2079
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_Il2CppStructArray_1_Keyframe_0;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Single_IRandom_AnimationCurve_0;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr_PiecewiseHermiteSample_Public_Static_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeMethodInfoPtr_MakePiecewiseHermiteSampleGenerator_Public_Static_ISampleGenerator_1_Double_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

		// Token: 0x020001D2 RID: 466
		public class FloatUniformSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000AD6 RID: 2774 RVA: 0x00048DCC File Offset: 0x00046FCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982658, XrefRangeEnd = 982660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatUniformSampleGenerator(IRandom random, float x0, float x1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AD7 RID: 2775 RVA: 0x00048E54 File Offset: 0x00047054
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982660, XrefRangeEnd = 982661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AD8 RID: 2776 RVA: 0x00048EA4 File Offset: 0x000470A4
			// Note: this type is marked as 'beforefieldinit'.
			static FloatUniformSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatUniformSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr);
				RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr, "_range");
				RandomSample.FloatUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr, 100664976);
				RandomSample.FloatUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatUniformSampleGenerator>.NativeClassPtr, 100664977);
			}

			// Token: 0x06000AD9 RID: 2777 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatUniformSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00048F34 File Offset: 0x00047134
			// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00048F68 File Offset: 0x00047168
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00048F90 File Offset: 0x00047190
			// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00048FB8 File Offset: 0x000471B8
			public unsafe float _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00048FDC File Offset: 0x000471DC
			// (set) Token: 0x06000ADF RID: 2783 RVA: 0x00049004 File Offset: 0x00047204
			public unsafe float _range
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__range);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatUniformSampleGenerator.NativeFieldInfoPtr__range)) = value;
				}
			}

			// Token: 0x04000825 RID: 2085
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000826 RID: 2086
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x04000827 RID: 2087
			private static readonly IntPtr NativeFieldInfoPtr__range;

			// Token: 0x04000828 RID: 2088
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_0;

			// Token: 0x04000829 RID: 2089
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001D3 RID: 467
		public class DoubleUniformSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000AE0 RID: 2784 RVA: 0x00049028 File Offset: 0x00047228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982661, XrefRangeEnd = 982663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleUniformSampleGenerator(IRandom random, double x0, double x1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AE1 RID: 2785 RVA: 0x000490B0 File Offset: 0x000472B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982663, XrefRangeEnd = 982664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AE2 RID: 2786 RVA: 0x00049100 File Offset: 0x00047300
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleUniformSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleUniformSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr, "_range");
				RandomSample.DoubleUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr, 100664978);
				RandomSample.DoubleUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleUniformSampleGenerator>.NativeClassPtr, 100664979);
			}

			// Token: 0x06000AE3 RID: 2787 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleUniformSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00049190 File Offset: 0x00047390
			// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x000491C4 File Offset: 0x000473C4
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x000491EC File Offset: 0x000473EC
			// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00049214 File Offset: 0x00047414
			public unsafe double _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00049238 File Offset: 0x00047438
			// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00049260 File Offset: 0x00047460
			public unsafe double _range
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__range);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleUniformSampleGenerator.NativeFieldInfoPtr__range)) = value;
				}
			}

			// Token: 0x0400082A RID: 2090
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400082B RID: 2091
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x0400082C RID: 2092
			private static readonly IntPtr NativeFieldInfoPtr__range;

			// Token: 0x0400082D RID: 2093
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_0;

			// Token: 0x0400082E RID: 2094
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001D4 RID: 468
		public class FloatTriangularSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000AEA RID: 2794 RVA: 0x00049284 File Offset: 0x00047484
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982664, XrefRangeEnd = 982666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatTriangularSampleGenerator(IRandom random, float x0, float x1, float x2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatTriangularSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AEB RID: 2795 RVA: 0x00049320 File Offset: 0x00047520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982666, XrefRangeEnd = 982667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatTriangularSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AEC RID: 2796 RVA: 0x00049370 File Offset: 0x00047570
			// Note: this type is marked as 'beforefieldinit'.
			static FloatTriangularSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatTriangularSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr);
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_split");
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_x1");
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_rangeLowerRange");
				RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, "_rangeUpperRange");
				RandomSample.FloatTriangularSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, 100664980);
				RandomSample.FloatTriangularSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatTriangularSampleGenerator>.NativeClassPtr, 100664981);
			}

			// Token: 0x06000AED RID: 2797 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatTriangularSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000AEE RID: 2798 RVA: 0x0004943C File Offset: 0x0004763C
			// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00049470 File Offset: 0x00047670
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00049498 File Offset: 0x00047698
			// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x000494C0 File Offset: 0x000476C0
			public unsafe float _split
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__split);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__split)) = value;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x000494E4 File Offset: 0x000476E4
			// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x0004950C File Offset: 0x0004770C
			public unsafe float _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00049530 File Offset: 0x00047730
			// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00049558 File Offset: 0x00047758
			public unsafe float _x1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__x1)) = value;
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0004957C File Offset: 0x0004777C
			// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x000495A4 File Offset: 0x000477A4
			public unsafe float _rangeLowerRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange)) = value;
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x000495C8 File Offset: 0x000477C8
			// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x000495F0 File Offset: 0x000477F0
			public unsafe float _rangeUpperRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange)) = value;
				}
			}

			// Token: 0x0400082F RID: 2095
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000830 RID: 2096
			private static readonly IntPtr NativeFieldInfoPtr__split;

			// Token: 0x04000831 RID: 2097
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x04000832 RID: 2098
			private static readonly IntPtr NativeFieldInfoPtr__x1;

			// Token: 0x04000833 RID: 2099
			private static readonly IntPtr NativeFieldInfoPtr__rangeLowerRange;

			// Token: 0x04000834 RID: 2100
			private static readonly IntPtr NativeFieldInfoPtr__rangeUpperRange;

			// Token: 0x04000835 RID: 2101
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_0;

			// Token: 0x04000836 RID: 2102
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001D5 RID: 469
		public class DoubleTriangularSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000AFA RID: 2810 RVA: 0x00049614 File Offset: 0x00047814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982667, XrefRangeEnd = 982669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleTriangularSampleGenerator(IRandom random, double x0, double x1, double x2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleTriangularSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AFB RID: 2811 RVA: 0x000496B0 File Offset: 0x000478B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982669, XrefRangeEnd = 982679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleTriangularSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000AFC RID: 2812 RVA: 0x00049700 File Offset: 0x00047900
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleTriangularSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleTriangularSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__split = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_split");
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_x2");
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_rangeLowerRange");
				RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, "_rangeUpperRange");
				RandomSample.DoubleTriangularSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, 100664982);
				RandomSample.DoubleTriangularSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleTriangularSampleGenerator>.NativeClassPtr, 100664983);
			}

			// Token: 0x06000AFD RID: 2813 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleTriangularSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000AFE RID: 2814 RVA: 0x000497CC File Offset: 0x000479CC
			// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00049800 File Offset: 0x00047A00
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00049828 File Offset: 0x00047A28
			// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00049850 File Offset: 0x00047A50
			public unsafe double _split
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__split);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__split)) = value;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00049874 File Offset: 0x00047A74
			// (set) Token: 0x06000B03 RID: 2819 RVA: 0x0004989C File Offset: 0x00047A9C
			public unsafe double _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000B04 RID: 2820 RVA: 0x000498C0 File Offset: 0x00047AC0
			// (set) Token: 0x06000B05 RID: 2821 RVA: 0x000498E8 File Offset: 0x00047AE8
			public unsafe double _x2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__x2)) = value;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0004990C File Offset: 0x00047B0C
			// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00049934 File Offset: 0x00047B34
			public unsafe double _rangeLowerRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeLowerRange)) = value;
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00049958 File Offset: 0x00047B58
			// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00049980 File Offset: 0x00047B80
			public unsafe double _rangeUpperRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTriangularSampleGenerator.NativeFieldInfoPtr__rangeUpperRange)) = value;
				}
			}

			// Token: 0x04000837 RID: 2103
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000838 RID: 2104
			private static readonly IntPtr NativeFieldInfoPtr__split;

			// Token: 0x04000839 RID: 2105
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x0400083A RID: 2106
			private static readonly IntPtr NativeFieldInfoPtr__x2;

			// Token: 0x0400083B RID: 2107
			private static readonly IntPtr NativeFieldInfoPtr__rangeLowerRange;

			// Token: 0x0400083C RID: 2108
			private static readonly IntPtr NativeFieldInfoPtr__rangeUpperRange;

			// Token: 0x0400083D RID: 2109
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_0;

			// Token: 0x0400083E RID: 2110
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001D6 RID: 470
		public class FloatTrapezoidalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B0A RID: 2826 RVA: 0x000499A4 File Offset: 0x00047BA4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 982681, RefRangeEnd = 982682, XrefRangeStart = 982679, XrefRangeEnd = 982681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatTrapezoidalSampleGenerator(IRandom random, float x0, float x1, float x2, float x3)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatTrapezoidalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B0B RID: 2827 RVA: 0x00049A54 File Offset: 0x00047C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982682, XrefRangeEnd = 982683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatTrapezoidalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x00049AA4 File Offset: 0x00047CA4
			// Note: this type is marked as 'beforefieldinit'.
			static FloatTrapezoidalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatTrapezoidalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr);
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_lowerSplit");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_upperSplit");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_x1");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_x3");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_rangeLowerRange");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_rangeUpperRange");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, "_modeScale");
				RandomSample.FloatTrapezoidalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, 100664984);
				RandomSample.FloatTrapezoidalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatTrapezoidalSampleGenerator>.NativeClassPtr, 100664985);
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatTrapezoidalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00049BAC File Offset: 0x00047DAC
			// (set) Token: 0x06000B0F RID: 2831 RVA: 0x00049BE0 File Offset: 0x00047DE0
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00049C08 File Offset: 0x00047E08
			// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00049C30 File Offset: 0x00047E30
			public unsafe float _lowerSplit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit)) = value;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00049C54 File Offset: 0x00047E54
			// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00049C7C File Offset: 0x00047E7C
			public unsafe float _upperSplit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit)) = value;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00049CA0 File Offset: 0x00047EA0
			// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00049CC8 File Offset: 0x00047EC8
			public unsafe float _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00049CEC File Offset: 0x00047EEC
			// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00049D14 File Offset: 0x00047F14
			public unsafe float _x1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1)) = value;
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00049D38 File Offset: 0x00047F38
			// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00049D60 File Offset: 0x00047F60
			public unsafe float _x3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3)) = value;
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00049D84 File Offset: 0x00047F84
			// (set) Token: 0x06000B1B RID: 2843 RVA: 0x00049DAC File Offset: 0x00047FAC
			public unsafe float _rangeLowerRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange)) = value;
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00049DD0 File Offset: 0x00047FD0
			// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00049DF8 File Offset: 0x00047FF8
			public unsafe float _rangeUpperRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange)) = value;
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00049E1C File Offset: 0x0004801C
			// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00049E44 File Offset: 0x00048044
			public unsafe float _modeScale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale)) = value;
				}
			}

			// Token: 0x0400083F RID: 2111
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000840 RID: 2112
			private static readonly IntPtr NativeFieldInfoPtr__lowerSplit;

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeFieldInfoPtr__upperSplit;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeFieldInfoPtr__x1;

			// Token: 0x04000844 RID: 2116
			private static readonly IntPtr NativeFieldInfoPtr__x3;

			// Token: 0x04000845 RID: 2117
			private static readonly IntPtr NativeFieldInfoPtr__rangeLowerRange;

			// Token: 0x04000846 RID: 2118
			private static readonly IntPtr NativeFieldInfoPtr__rangeUpperRange;

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeFieldInfoPtr__modeScale;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_0;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001D7 RID: 471
		public class DoubleTrapezoidalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B20 RID: 2848 RVA: 0x00049E68 File Offset: 0x00048068
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 982685, RefRangeEnd = 982686, XrefRangeStart = 982683, XrefRangeEnd = 982685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleTrapezoidalSampleGenerator(IRandom random, double x0, double x1, double x2, double x3)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x2;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x3;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleTrapezoidalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B21 RID: 2849 RVA: 0x00049F18 File Offset: 0x00048118
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982686, XrefRangeEnd = 982698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleTrapezoidalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B22 RID: 2850 RVA: 0x00049F68 File Offset: 0x00048168
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleTrapezoidalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleTrapezoidalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_lowerSplit");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_upperSplit");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_x1");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_x3");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_rangeLowerRange");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_rangeUpperRange");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, "_modeScale");
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, 100664986);
				RandomSample.DoubleTrapezoidalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleTrapezoidalSampleGenerator>.NativeClassPtr, 100664987);
			}

			// Token: 0x06000B23 RID: 2851 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleTrapezoidalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000B24 RID: 2852 RVA: 0x0004A070 File Offset: 0x00048270
			// (set) Token: 0x06000B25 RID: 2853 RVA: 0x0004A0A4 File Offset: 0x000482A4
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000B26 RID: 2854 RVA: 0x0004A0CC File Offset: 0x000482CC
			// (set) Token: 0x06000B27 RID: 2855 RVA: 0x0004A0F4 File Offset: 0x000482F4
			public unsafe double _lowerSplit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__lowerSplit)) = value;
				}
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0004A118 File Offset: 0x00048318
			// (set) Token: 0x06000B29 RID: 2857 RVA: 0x0004A140 File Offset: 0x00048340
			public unsafe double _upperSplit
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__upperSplit)) = value;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0004A164 File Offset: 0x00048364
			// (set) Token: 0x06000B2B RID: 2859 RVA: 0x0004A18C File Offset: 0x0004838C
			public unsafe double _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000B2C RID: 2860 RVA: 0x0004A1B0 File Offset: 0x000483B0
			// (set) Token: 0x06000B2D RID: 2861 RVA: 0x0004A1D8 File Offset: 0x000483D8
			public unsafe double _x1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x1)) = value;
				}
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0004A1FC File Offset: 0x000483FC
			// (set) Token: 0x06000B2F RID: 2863 RVA: 0x0004A224 File Offset: 0x00048424
			public unsafe double _x3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__x3)) = value;
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0004A248 File Offset: 0x00048448
			// (set) Token: 0x06000B31 RID: 2865 RVA: 0x0004A270 File Offset: 0x00048470
			public unsafe double _rangeLowerRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeLowerRange)) = value;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x06000B32 RID: 2866 RVA: 0x0004A294 File Offset: 0x00048494
			// (set) Token: 0x06000B33 RID: 2867 RVA: 0x0004A2BC File Offset: 0x000484BC
			public unsafe double _rangeUpperRange
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__rangeUpperRange)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0004A2E0 File Offset: 0x000484E0
			// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0004A308 File Offset: 0x00048508
			public unsafe double _modeScale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleTrapezoidalSampleGenerator.NativeFieldInfoPtr__modeScale)) = value;
				}
			}

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeFieldInfoPtr__lowerSplit;

			// Token: 0x0400084C RID: 2124
			private static readonly IntPtr NativeFieldInfoPtr__upperSplit;

			// Token: 0x0400084D RID: 2125
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x0400084E RID: 2126
			private static readonly IntPtr NativeFieldInfoPtr__x1;

			// Token: 0x0400084F RID: 2127
			private static readonly IntPtr NativeFieldInfoPtr__x3;

			// Token: 0x04000850 RID: 2128
			private static readonly IntPtr NativeFieldInfoPtr__rangeLowerRange;

			// Token: 0x04000851 RID: 2129
			private static readonly IntPtr NativeFieldInfoPtr__rangeUpperRange;

			// Token: 0x04000852 RID: 2130
			private static readonly IntPtr NativeFieldInfoPtr__modeScale;

			// Token: 0x04000853 RID: 2131
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_0;

			// Token: 0x04000854 RID: 2132
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001D8 RID: 472
		public class FloatLinearSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B36 RID: 2870 RVA: 0x0004A32C File Offset: 0x0004852C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982705, RefRangeEnd = 982708, XrefRangeStart = 982698, XrefRangeEnd = 982705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ISampleGenerator<float> Create(IRandom random, float x0, float y0, float x1, float y1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x06000B37 RID: 2871 RVA: 0x0004A3D8 File Offset: 0x000485D8
			[CallerCount(0)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B38 RID: 2872 RVA: 0x0004A434 File Offset: 0x00048634
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B39 RID: 2873 RVA: 0x0004A480 File Offset: 0x00048680
			// Note: this type is marked as 'beforefieldinit'.
			static FloatLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr);
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_a");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_aTimesFour");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_b");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__bSquared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_bSquared");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__c0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_c0");
				RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__scaledArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, "_scaledArea");
				RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, 100664988);
				RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, 100664989);
				RandomSample.FloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatLinearSampleGenerator>.NativeClassPtr, 100664990);
			}

			// Token: 0x06000B3A RID: 2874 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0004A574 File Offset: 0x00048774
			// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0004A5A8 File Offset: 0x000487A8
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0004A5D0 File Offset: 0x000487D0
			// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0004A5F8 File Offset: 0x000487F8
			public unsafe float _a
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__a);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__a)) = value;
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0004A61C File Offset: 0x0004881C
			// (set) Token: 0x06000B40 RID: 2880 RVA: 0x0004A644 File Offset: 0x00048844
			public unsafe float _aTimesFour
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour)) = value;
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0004A668 File Offset: 0x00048868
			// (set) Token: 0x06000B42 RID: 2882 RVA: 0x0004A690 File Offset: 0x00048890
			public unsafe float _b
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__b);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__b)) = value;
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0004A6B4 File Offset: 0x000488B4
			// (set) Token: 0x06000B44 RID: 2884 RVA: 0x0004A6DC File Offset: 0x000488DC
			public unsafe float _bSquared
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__bSquared);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__bSquared)) = value;
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0004A700 File Offset: 0x00048900
			// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0004A728 File Offset: 0x00048928
			public unsafe float _c0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__c0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__c0)) = value;
				}
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0004A74C File Offset: 0x0004894C
			// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0004A774 File Offset: 0x00048974
			public unsafe float _scaledArea
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__scaledArea);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatLinearSampleGenerator.NativeFieldInfoPtr__scaledArea)) = value;
				}
			}

			// Token: 0x04000855 RID: 2133
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000856 RID: 2134
			private static readonly IntPtr NativeFieldInfoPtr__a;

			// Token: 0x04000857 RID: 2135
			private static readonly IntPtr NativeFieldInfoPtr__aTimesFour;

			// Token: 0x04000858 RID: 2136
			private static readonly IntPtr NativeFieldInfoPtr__b;

			// Token: 0x04000859 RID: 2137
			private static readonly IntPtr NativeFieldInfoPtr__bSquared;

			// Token: 0x0400085A RID: 2138
			private static readonly IntPtr NativeFieldInfoPtr__c0;

			// Token: 0x0400085B RID: 2139
			private static readonly IntPtr NativeFieldInfoPtr__scaledArea;

			// Token: 0x0400085C RID: 2140
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_0;

			// Token: 0x0400085D RID: 2141
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Single_0;

			// Token: 0x0400085E RID: 2142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020001D9 RID: 473
		public class PositiveYInterceptFloatLinearSampleGenerator : RandomSample.FloatLinearSampleGenerator
		{
			// Token: 0x06000B49 RID: 2889 RVA: 0x0004A798 File Offset: 0x00048998
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982708, XrefRangeEnd = 982711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.PositiveYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B4A RID: 2890 RVA: 0x0004A7F4 File Offset: 0x000489F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PositiveYInterceptFloatLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.PositiveYInterceptFloatLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.PositiveYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4B RID: 2891 RVA: 0x0004A840 File Offset: 0x00048A40
			// Note: this type is marked as 'beforefieldinit'.
			static PositiveYInterceptFloatLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.PositiveYInterceptFloatLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "PositiveYInterceptFloatLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.PositiveYInterceptFloatLinearSampleGenerator>.NativeClassPtr);
				RandomSample.PositiveYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.PositiveYInterceptFloatLinearSampleGenerator>.NativeClassPtr, 100664991);
				RandomSample.PositiveYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.PositiveYInterceptFloatLinearSampleGenerator>.NativeClassPtr, 100664992);
			}

			// Token: 0x06000B4C RID: 2892 RVA: 0x0004A893 File Offset: 0x00048A93
			public PositiveYInterceptFloatLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400085F RID: 2143
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Single_0;

			// Token: 0x04000860 RID: 2144
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DA RID: 474
		public class NegativeYInterceptFloatLinearSampleGenerator : RandomSample.FloatLinearSampleGenerator
		{
			// Token: 0x06000B4D RID: 2893 RVA: 0x0004A89C File Offset: 0x00048A9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982711, XrefRangeEnd = 982714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.NegativeYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B4E RID: 2894 RVA: 0x0004A8F8 File Offset: 0x00048AF8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegativeYInterceptFloatLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.NegativeYInterceptFloatLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NegativeYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B4F RID: 2895 RVA: 0x0004A944 File Offset: 0x00048B44
			// Note: this type is marked as 'beforefieldinit'.
			static NegativeYInterceptFloatLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.NegativeYInterceptFloatLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "NegativeYInterceptFloatLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.NegativeYInterceptFloatLinearSampleGenerator>.NativeClassPtr);
				RandomSample.NegativeYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.NegativeYInterceptFloatLinearSampleGenerator>.NativeClassPtr, 100664993);
				RandomSample.NegativeYInterceptFloatLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.NegativeYInterceptFloatLinearSampleGenerator>.NativeClassPtr, 100664994);
			}

			// Token: 0x06000B50 RID: 2896 RVA: 0x0004A893 File Offset: 0x00048A93
			public NegativeYInterceptFloatLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000861 RID: 2145
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Single_0;

			// Token: 0x04000862 RID: 2146
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DB RID: 475
		public class DoubleLinearSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B51 RID: 2897 RVA: 0x0004A998 File Offset: 0x00048B98
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 982721, RefRangeEnd = 982723, XrefRangeStart = 982714, XrefRangeEnd = 982721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ISampleGenerator<double> Create(IRandom random, double x0, double y0, double x1, double y1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000B52 RID: 2898 RVA: 0x0004AA44 File Offset: 0x00048C44
			[CallerCount(0)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B53 RID: 2899 RVA: 0x0004AAA0 File Offset: 0x00048CA0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B54 RID: 2900 RVA: 0x0004AAEC File Offset: 0x00048CEC
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_a");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_aTimesFour");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_b");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__bSquared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_bSquared");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__c0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_c0");
				RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__scaledArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, "_scaledArea");
				RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, 100664995);
				RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, 100664996);
				RandomSample.DoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleLinearSampleGenerator>.NativeClassPtr, 100664997);
			}

			// Token: 0x06000B55 RID: 2901 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0004ABE0 File Offset: 0x00048DE0
			// (set) Token: 0x06000B57 RID: 2903 RVA: 0x0004AC14 File Offset: 0x00048E14
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0004AC3C File Offset: 0x00048E3C
			// (set) Token: 0x06000B59 RID: 2905 RVA: 0x0004AC64 File Offset: 0x00048E64
			public unsafe double _a
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__a);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__a)) = value;
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0004AC88 File Offset: 0x00048E88
			// (set) Token: 0x06000B5B RID: 2907 RVA: 0x0004ACB0 File Offset: 0x00048EB0
			public unsafe double _aTimesFour
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__aTimesFour)) = value;
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0004ACD4 File Offset: 0x00048ED4
			// (set) Token: 0x06000B5D RID: 2909 RVA: 0x0004ACFC File Offset: 0x00048EFC
			public unsafe double _b
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__b);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__b)) = value;
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0004AD20 File Offset: 0x00048F20
			// (set) Token: 0x06000B5F RID: 2911 RVA: 0x0004AD48 File Offset: 0x00048F48
			public unsafe double _bSquared
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__bSquared);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__bSquared)) = value;
				}
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0004AD6C File Offset: 0x00048F6C
			// (set) Token: 0x06000B61 RID: 2913 RVA: 0x0004AD94 File Offset: 0x00048F94
			public unsafe double _c0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__c0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__c0)) = value;
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x06000B62 RID: 2914 RVA: 0x0004ADB8 File Offset: 0x00048FB8
			// (set) Token: 0x06000B63 RID: 2915 RVA: 0x0004ADE0 File Offset: 0x00048FE0
			public unsafe double _scaledArea
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__scaledArea);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleLinearSampleGenerator.NativeFieldInfoPtr__scaledArea)) = value;
				}
			}

			// Token: 0x04000863 RID: 2147
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000864 RID: 2148
			private static readonly IntPtr NativeFieldInfoPtr__a;

			// Token: 0x04000865 RID: 2149
			private static readonly IntPtr NativeFieldInfoPtr__aTimesFour;

			// Token: 0x04000866 RID: 2150
			private static readonly IntPtr NativeFieldInfoPtr__b;

			// Token: 0x04000867 RID: 2151
			private static readonly IntPtr NativeFieldInfoPtr__bSquared;

			// Token: 0x04000868 RID: 2152
			private static readonly IntPtr NativeFieldInfoPtr__c0;

			// Token: 0x04000869 RID: 2153
			private static readonly IntPtr NativeFieldInfoPtr__scaledArea;

			// Token: 0x0400086A RID: 2154
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_0;

			// Token: 0x0400086B RID: 2155
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Double_0;

			// Token: 0x0400086C RID: 2156
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x020001DC RID: 476
		public class PositiveYInterceptDoubleLinearSampleGenerator : RandomSample.DoubleLinearSampleGenerator
		{
			// Token: 0x06000B64 RID: 2916 RVA: 0x0004AE04 File Offset: 0x00049004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982723, XrefRangeEnd = 982729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.PositiveYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B65 RID: 2917 RVA: 0x0004AE60 File Offset: 0x00049060
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PositiveYInterceptDoubleLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.PositiveYInterceptDoubleLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.PositiveYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B66 RID: 2918 RVA: 0x0004AEAC File Offset: 0x000490AC
			// Note: this type is marked as 'beforefieldinit'.
			static PositiveYInterceptDoubleLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.PositiveYInterceptDoubleLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "PositiveYInterceptDoubleLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.PositiveYInterceptDoubleLinearSampleGenerator>.NativeClassPtr);
				RandomSample.PositiveYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.PositiveYInterceptDoubleLinearSampleGenerator>.NativeClassPtr, 100664998);
				RandomSample.PositiveYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.PositiveYInterceptDoubleLinearSampleGenerator>.NativeClassPtr, 100664999);
			}

			// Token: 0x06000B67 RID: 2919 RVA: 0x0004AEFF File Offset: 0x000490FF
			public PositiveYInterceptDoubleLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400086D RID: 2157
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Double_0;

			// Token: 0x0400086E RID: 2158
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DD RID: 477
		public class NegativeYInterceptDoubleLinearSampleGenerator : RandomSample.DoubleLinearSampleGenerator
		{
			// Token: 0x06000B68 RID: 2920 RVA: 0x0004AF08 File Offset: 0x00049108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982729, XrefRangeEnd = 982735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomSample.NegativeYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B69 RID: 2921 RVA: 0x0004AF64 File Offset: 0x00049164
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegativeYInterceptDoubleLinearSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.NegativeYInterceptDoubleLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.NegativeYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B6A RID: 2922 RVA: 0x0004AFB0 File Offset: 0x000491B0
			// Note: this type is marked as 'beforefieldinit'.
			static NegativeYInterceptDoubleLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.NegativeYInterceptDoubleLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "NegativeYInterceptDoubleLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.NegativeYInterceptDoubleLinearSampleGenerator>.NativeClassPtr);
				RandomSample.NegativeYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.NegativeYInterceptDoubleLinearSampleGenerator>.NativeClassPtr, 100665000);
				RandomSample.NegativeYInterceptDoubleLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.NegativeYInterceptDoubleLinearSampleGenerator>.NativeClassPtr, 100665001);
			}

			// Token: 0x06000B6B RID: 2923 RVA: 0x0004AEFF File Offset: 0x000490FF
			public NegativeYInterceptDoubleLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400086F RID: 2159
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Double_0;

			// Token: 0x04000870 RID: 2160
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DE RID: 478
		public class FloatHermiteSplineSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B6C RID: 2924 RVA: 0x0004B004 File Offset: 0x00049204
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 982737, RefRangeEnd = 982741, XrefRangeStart = 982735, XrefRangeEnd = 982737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ISampleGenerator<float> Create(IRandom random, float x0, float y0, float m0, float x1, float y1, float m1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<float>>(intPtr3) : null;
			}

			// Token: 0x06000B6D RID: 2925 RVA: 0x0004B0D4 File Offset: 0x000492D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982741, XrefRangeEnd = 982743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x0004B124 File Offset: 0x00049324
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatHermiteSplineSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x0004B170 File Offset: 0x00049370
			// Note: this type is marked as 'beforefieldinit'.
			static FloatHermiteSplineSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatHermiteSplineSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr);
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_xDelta");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_k4");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_k3");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_k2");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_k1");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, "_area");
				RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, 100665002);
				RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, 100665003);
				RandomSample.FloatHermiteSplineSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatHermiteSplineSampleGenerator>.NativeClassPtr, 100665004);
			}

			// Token: 0x06000B70 RID: 2928 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatHermiteSplineSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0004B278 File Offset: 0x00049478
			// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0004B2AC File Offset: 0x000494AC
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0004B2D4 File Offset: 0x000494D4
			// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0004B2FC File Offset: 0x000494FC
			public unsafe float _xDelta
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta)) = value;
				}
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0004B320 File Offset: 0x00049520
			// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0004B348 File Offset: 0x00049548
			public unsafe float _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0004B36C File Offset: 0x0004956C
			// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0004B394 File Offset: 0x00049594
			public unsafe float _k4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4)) = value;
				}
			}

			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0004B3B8 File Offset: 0x000495B8
			// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0004B3E0 File Offset: 0x000495E0
			public unsafe float _k3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3)) = value;
				}
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0004B404 File Offset: 0x00049604
			// (set) Token: 0x06000B7C RID: 2940 RVA: 0x0004B42C File Offset: 0x0004962C
			public unsafe float _k2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2)) = value;
				}
			}

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x06000B7D RID: 2941 RVA: 0x0004B450 File Offset: 0x00049650
			// (set) Token: 0x06000B7E RID: 2942 RVA: 0x0004B478 File Offset: 0x00049678
			public unsafe float _k1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1)) = value;
				}
			}

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0004B49C File Offset: 0x0004969C
			// (set) Token: 0x06000B80 RID: 2944 RVA: 0x0004B4C4 File Offset: 0x000496C4
			public unsafe float _area
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__area);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatHermiteSplineSampleGenerator.NativeFieldInfoPtr__area)) = value;
				}
			}

			// Token: 0x04000871 RID: 2161
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000872 RID: 2162
			private static readonly IntPtr NativeFieldInfoPtr__xDelta;

			// Token: 0x04000873 RID: 2163
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x04000874 RID: 2164
			private static readonly IntPtr NativeFieldInfoPtr__k4;

			// Token: 0x04000875 RID: 2165
			private static readonly IntPtr NativeFieldInfoPtr__k3;

			// Token: 0x04000876 RID: 2166
			private static readonly IntPtr NativeFieldInfoPtr__k2;

			// Token: 0x04000877 RID: 2167
			private static readonly IntPtr NativeFieldInfoPtr__k1;

			// Token: 0x04000878 RID: 2168
			private static readonly IntPtr NativeFieldInfoPtr__area;

			// Token: 0x04000879 RID: 2169
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Single_IRandom_Single_Single_Single_Single_Single_Single_0;

			// Token: 0x0400087A RID: 2170
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;

			// Token: 0x0400087B RID: 2171
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DF RID: 479
		public class DoubleHermiteSplineSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B81 RID: 2945 RVA: 0x0004B4E8 File Offset: 0x000496E8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 982745, RefRangeEnd = 982746, XrefRangeStart = 982743, XrefRangeEnd = 982745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ISampleGenerator<double> Create(IRandom random, double x0, double y0, double m0, double x1, double y1, double m1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x0;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISampleGenerator<double>>(intPtr3) : null;
			}

			// Token: 0x06000B82 RID: 2946 RVA: 0x0004B5B8 File Offset: 0x000497B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982746, XrefRangeEnd = 982748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B83 RID: 2947 RVA: 0x0004B608 File Offset: 0x00049808
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleHermiteSplineSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B84 RID: 2948 RVA: 0x0004B654 File Offset: 0x00049854
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleHermiteSplineSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleHermiteSplineSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_xDelta");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_x0");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_k4");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_k3");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_k2");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_k1");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, "_area");
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, 100665005);
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, 100665006);
				RandomSample.DoubleHermiteSplineSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleHermiteSplineSampleGenerator>.NativeClassPtr, 100665007);
			}

			// Token: 0x06000B85 RID: 2949 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleHermiteSplineSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0004B75C File Offset: 0x0004995C
			// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0004B790 File Offset: 0x00049990
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000108 RID: 264
			// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0004B7B8 File Offset: 0x000499B8
			// (set) Token: 0x06000B89 RID: 2953 RVA: 0x0004B7E0 File Offset: 0x000499E0
			public unsafe double _xDelta
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__xDelta)) = value;
				}
			}

			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0004B804 File Offset: 0x00049A04
			// (set) Token: 0x06000B8B RID: 2955 RVA: 0x0004B82C File Offset: 0x00049A2C
			public unsafe double _x0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__x0)) = value;
				}
			}

			// Token: 0x1700010A RID: 266
			// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0004B850 File Offset: 0x00049A50
			// (set) Token: 0x06000B8D RID: 2957 RVA: 0x0004B878 File Offset: 0x00049A78
			public unsafe double _k4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k4)) = value;
				}
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0004B89C File Offset: 0x00049A9C
			// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0004B8C4 File Offset: 0x00049AC4
			public unsafe double _k3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k3)) = value;
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0004B8E8 File Offset: 0x00049AE8
			// (set) Token: 0x06000B91 RID: 2961 RVA: 0x0004B910 File Offset: 0x00049B10
			public unsafe double _k2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k2)) = value;
				}
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0004B934 File Offset: 0x00049B34
			// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0004B95C File Offset: 0x00049B5C
			public unsafe double _k1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__k1)) = value;
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0004B980 File Offset: 0x00049B80
			// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0004B9A8 File Offset: 0x00049BA8
			public unsafe double _area
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__area);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleHermiteSplineSampleGenerator.NativeFieldInfoPtr__area)) = value;
				}
			}

			// Token: 0x0400087C RID: 2172
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400087D RID: 2173
			private static readonly IntPtr NativeFieldInfoPtr__xDelta;

			// Token: 0x0400087E RID: 2174
			private static readonly IntPtr NativeFieldInfoPtr__x0;

			// Token: 0x0400087F RID: 2175
			private static readonly IntPtr NativeFieldInfoPtr__k4;

			// Token: 0x04000880 RID: 2176
			private static readonly IntPtr NativeFieldInfoPtr__k3;

			// Token: 0x04000881 RID: 2177
			private static readonly IntPtr NativeFieldInfoPtr__k2;

			// Token: 0x04000882 RID: 2178
			private static readonly IntPtr NativeFieldInfoPtr__k1;

			// Token: 0x04000883 RID: 2179
			private static readonly IntPtr NativeFieldInfoPtr__area;

			// Token: 0x04000884 RID: 2180
			private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ISampleGenerator_1_Double_IRandom_Double_Double_Double_Double_Double_Double_0;

			// Token: 0x04000885 RID: 2181
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;

			// Token: 0x04000886 RID: 2182
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E0 RID: 480
		public class FloatNormalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000B96 RID: 2966 RVA: 0x0004B9CC File Offset: 0x00049BCC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982761, RefRangeEnd = 982764, XrefRangeStart = 982748, XrefRangeEnd = 982761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatNormalSampleGenerator(IRandom random, float mean, float standardDeviation, Distributions.TwoSidedSymmetricFloatZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B97 RID: 2967 RVA: 0x0004BA6C File Offset: 0x00049C6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982764, XrefRangeEnd = 982768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000B98 RID: 2968 RVA: 0x0004BABC File Offset: 0x00049CBC
			// Note: this type is marked as 'beforefieldinit'.
			static FloatNormalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatNormalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr);
				RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, "_mean");
				RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, "_standardDeviation");
				RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.FloatNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, 100665008);
				RandomSample.FloatNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatNormalSampleGenerator>.NativeClassPtr, 100665009);
			}

			// Token: 0x06000B99 RID: 2969 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatNormalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0004BB60 File Offset: 0x00049D60
			// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0004BB94 File Offset: 0x00049D94
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0004BBBC File Offset: 0x00049DBC
			// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0004BBE4 File Offset: 0x00049DE4
			public unsafe float _mean
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__mean);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__mean)) = value;
				}
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0004BC08 File Offset: 0x00049E08
			// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0004BC30 File Offset: 0x00049E30
			public unsafe float _standardDeviation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation)) = value;
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0004BC54 File Offset: 0x00049E54
			// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0004BC88 File Offset: 0x00049E88
			public unsafe Distributions.TwoSidedSymmetricFloatZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000887 RID: 2183
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000888 RID: 2184
			private static readonly IntPtr NativeFieldInfoPtr__mean;

			// Token: 0x04000889 RID: 2185
			private static readonly IntPtr NativeFieldInfoPtr__standardDeviation;

			// Token: 0x0400088A RID: 2186
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x0400088B RID: 2187
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_TwoSidedSymmetricFloatZigguratTable_0;

			// Token: 0x0400088C RID: 2188
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001E1 RID: 481
		public class TruncatedFloatNormalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BA2 RID: 2978 RVA: 0x0004BCB0 File Offset: 0x00049EB0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982809, RefRangeEnd = 982812, XrefRangeStart = 982768, XrefRangeEnd = 982809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TruncatedFloatNormalSampleGenerator(IRandom random, float mean, float standardDeviation, float min, float max, Distributions.TwoSidedSymmetricFloatZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedFloatNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BA3 RID: 2979 RVA: 0x0004BD78 File Offset: 0x00049F78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982812, XrefRangeEnd = 982816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedFloatNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BA4 RID: 2980 RVA: 0x0004BDC8 File Offset: 0x00049FC8
			// Note: this type is marked as 'beforefieldinit'.
			static TruncatedFloatNormalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "TruncatedFloatNormalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr);
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_mean");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_standardDeviation");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_min");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_max");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, 100665010);
				RandomSample.TruncatedFloatNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedFloatNormalSampleGenerator>.NativeClassPtr, 100665011);
			}

			// Token: 0x06000BA5 RID: 2981 RVA: 0x00002F24 File Offset: 0x00001124
			public TruncatedFloatNormalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x0004BE94 File Offset: 0x0004A094
			// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x0004BEC8 File Offset: 0x0004A0C8
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0004BEF0 File Offset: 0x0004A0F0
			// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x0004BF18 File Offset: 0x0004A118
			public unsafe float _mean
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__mean);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__mean)) = value;
				}
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0004BF3C File Offset: 0x0004A13C
			// (set) Token: 0x06000BAB RID: 2987 RVA: 0x0004BF64 File Offset: 0x0004A164
			public unsafe float _standardDeviation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation)) = value;
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0004BF88 File Offset: 0x0004A188
			// (set) Token: 0x06000BAD RID: 2989 RVA: 0x0004BFB0 File Offset: 0x0004A1B0
			public unsafe float _min
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__min);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__min)) = value;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x06000BAE RID: 2990 RVA: 0x0004BFD4 File Offset: 0x0004A1D4
			// (set) Token: 0x06000BAF RID: 2991 RVA: 0x0004BFFC File Offset: 0x0004A1FC
			public unsafe float _max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__max);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__max)) = value;
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x0004C020 File Offset: 0x0004A220
			// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x0004C054 File Offset: 0x0004A254
			public unsafe Distributions.TwoSidedSymmetricFloatZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400088D RID: 2189
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400088E RID: 2190
			private static readonly IntPtr NativeFieldInfoPtr__mean;

			// Token: 0x0400088F RID: 2191
			private static readonly IntPtr NativeFieldInfoPtr__standardDeviation;

			// Token: 0x04000890 RID: 2192
			private static readonly IntPtr NativeFieldInfoPtr__min;

			// Token: 0x04000891 RID: 2193
			private static readonly IntPtr NativeFieldInfoPtr__max;

			// Token: 0x04000892 RID: 2194
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x04000893 RID: 2195
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_Single_Single_TwoSidedSymmetricFloatZigguratTable_0;

			// Token: 0x04000894 RID: 2196
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001E2 RID: 482
		public class DoubleNormalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BB2 RID: 2994 RVA: 0x0004C07C File Offset: 0x0004A27C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982829, RefRangeEnd = 982832, XrefRangeStart = 982816, XrefRangeEnd = 982829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleNormalSampleGenerator(IRandom random, double mean, double standardDeviation, Distributions.TwoSidedSymmetricDoubleZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BB3 RID: 2995 RVA: 0x0004C11C File Offset: 0x0004A31C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982832, XrefRangeEnd = 982836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BB4 RID: 2996 RVA: 0x0004C16C File Offset: 0x0004A36C
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleNormalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleNormalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, "_mean");
				RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, "_standardDeviation");
				RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.DoubleNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, 100665012);
				RandomSample.DoubleNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleNormalSampleGenerator>.NativeClassPtr, 100665013);
			}

			// Token: 0x06000BB5 RID: 2997 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleNormalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0004C210 File Offset: 0x0004A410
			// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x0004C244 File Offset: 0x0004A444
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0004C26C File Offset: 0x0004A46C
			// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x0004C294 File Offset: 0x0004A494
			public unsafe double _mean
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__mean);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__mean)) = value;
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
			// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0004C2E0 File Offset: 0x0004A4E0
			public unsafe double _standardDeviation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation)) = value;
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x06000BBC RID: 3004 RVA: 0x0004C304 File Offset: 0x0004A504
			// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0004C338 File Offset: 0x0004A538
			public unsafe Distributions.TwoSidedSymmetricDoubleZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000895 RID: 2197
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x04000896 RID: 2198
			private static readonly IntPtr NativeFieldInfoPtr__mean;

			// Token: 0x04000897 RID: 2199
			private static readonly IntPtr NativeFieldInfoPtr__standardDeviation;

			// Token: 0x04000898 RID: 2200
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x04000899 RID: 2201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0;

			// Token: 0x0400089A RID: 2202
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001E3 RID: 483
		public class TruncatedDoubleNormalSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BBE RID: 3006 RVA: 0x0004C360 File Offset: 0x0004A560
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982877, RefRangeEnd = 982880, XrefRangeStart = 982836, XrefRangeEnd = 982877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TruncatedDoubleNormalSampleGenerator(IRandom random, double mean, double standardDeviation, double min, double max, Distributions.TwoSidedSymmetricDoubleZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mean;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref standardDeviation;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BBF RID: 3007 RVA: 0x0004C428 File Offset: 0x0004A628
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982880, XrefRangeEnd = 982884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BC0 RID: 3008 RVA: 0x0004C478 File Offset: 0x0004A678
			// Note: this type is marked as 'beforefieldinit'.
			static TruncatedDoubleNormalSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "TruncatedDoubleNormalSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr);
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_mean");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_standardDeviation");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_min");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_max");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, 100665014);
				RandomSample.TruncatedDoubleNormalSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedDoubleNormalSampleGenerator>.NativeClassPtr, 100665015);
			}

			// Token: 0x06000BC1 RID: 3009 RVA: 0x00002F24 File Offset: 0x00001124
			public TruncatedDoubleNormalSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x0004C544 File Offset: 0x0004A744
			// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x0004C578 File Offset: 0x0004A778
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x0004C5A0 File Offset: 0x0004A7A0
			// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x0004C5C8 File Offset: 0x0004A7C8
			public unsafe double _mean
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__mean);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__mean)) = value;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x0004C5EC File Offset: 0x0004A7EC
			// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x0004C614 File Offset: 0x0004A814
			public unsafe double _standardDeviation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__standardDeviation)) = value;
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0004C638 File Offset: 0x0004A838
			// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x0004C660 File Offset: 0x0004A860
			public unsafe double _min
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__min);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__min)) = value;
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0004C684 File Offset: 0x0004A884
			// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0004C6AC File Offset: 0x0004A8AC
			public unsafe double _max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__max);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__max)) = value;
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0004C6D0 File Offset: 0x0004A8D0
			// (set) Token: 0x06000BCD RID: 3021 RVA: 0x0004C704 File Offset: 0x0004A904
			public unsafe Distributions.TwoSidedSymmetricDoubleZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.TwoSidedSymmetricDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleNormalSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400089B RID: 2203
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400089C RID: 2204
			private static readonly IntPtr NativeFieldInfoPtr__mean;

			// Token: 0x0400089D RID: 2205
			private static readonly IntPtr NativeFieldInfoPtr__standardDeviation;

			// Token: 0x0400089E RID: 2206
			private static readonly IntPtr NativeFieldInfoPtr__min;

			// Token: 0x0400089F RID: 2207
			private static readonly IntPtr NativeFieldInfoPtr__max;

			// Token: 0x040008A0 RID: 2208
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x040008A1 RID: 2209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_Double_Double_TwoSidedSymmetricDoubleZigguratTable_0;

			// Token: 0x040008A2 RID: 2210
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001E4 RID: 484
		public class FloatExponentialSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BCE RID: 3022 RVA: 0x0004C72C File Offset: 0x0004A92C
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982897, RefRangeEnd = 982900, XrefRangeStart = 982884, XrefRangeEnd = 982897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatExponentialSampleGenerator(IRandom random, float eventRate, Distributions.OneSidedFloatZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_OneSidedFloatZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BCF RID: 3023 RVA: 0x0004C7BC File Offset: 0x0004A9BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982900, XrefRangeEnd = 982904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BD0 RID: 3024 RVA: 0x0004C80C File Offset: 0x0004AA0C
			// Note: this type is marked as 'beforefieldinit'.
			static FloatExponentialSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatExponentialSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr);
				RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr, "_eventRate");
				RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.FloatExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_OneSidedFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr, 100665016);
				RandomSample.FloatExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatExponentialSampleGenerator>.NativeClassPtr, 100665017);
			}

			// Token: 0x06000BD1 RID: 3025 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatExponentialSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0004C89C File Offset: 0x0004AA9C
			// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x0004C8D0 File Offset: 0x0004AAD0
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x0004C8F8 File Offset: 0x0004AAF8
			// (set) Token: 0x06000BD5 RID: 3029 RVA: 0x0004C920 File Offset: 0x0004AB20
			public unsafe float _eventRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate)) = value;
				}
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0004C944 File Offset: 0x0004AB44
			// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x0004C978 File Offset: 0x0004AB78
			public unsafe Distributions.OneSidedFloatZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A3 RID: 2211
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008A4 RID: 2212
			private static readonly IntPtr NativeFieldInfoPtr__eventRate;

			// Token: 0x040008A5 RID: 2213
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x040008A6 RID: 2214
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_OneSidedFloatZigguratTable_0;

			// Token: 0x040008A7 RID: 2215
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001E5 RID: 485
		public class TruncatedFloatExponentialSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BD8 RID: 3032 RVA: 0x0004C9A0 File Offset: 0x0004ABA0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982927, RefRangeEnd = 982930, XrefRangeStart = 982904, XrefRangeEnd = 982927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TruncatedFloatExponentialSampleGenerator(IRandom random, float eventRate, float max, Distributions.OneSidedFloatZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_OneSidedFloatZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BD9 RID: 3033 RVA: 0x0004CA40 File Offset: 0x0004AC40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982930, XrefRangeEnd = 982934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BDA RID: 3034 RVA: 0x0004CA90 File Offset: 0x0004AC90
			// Note: this type is marked as 'beforefieldinit'.
			static TruncatedFloatExponentialSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "TruncatedFloatExponentialSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr);
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, "_eventRate");
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, "_max");
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_OneSidedFloatZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, 100665018);
				RandomSample.TruncatedFloatExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedFloatExponentialSampleGenerator>.NativeClassPtr, 100665019);
			}

			// Token: 0x06000BDB RID: 3035 RVA: 0x00002F24 File Offset: 0x00001124
			public TruncatedFloatExponentialSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0004CB34 File Offset: 0x0004AD34
			// (set) Token: 0x06000BDD RID: 3037 RVA: 0x0004CB68 File Offset: 0x0004AD68
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0004CB90 File Offset: 0x0004AD90
			// (set) Token: 0x06000BDF RID: 3039 RVA: 0x0004CBB8 File Offset: 0x0004ADB8
			public unsafe float _eventRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__eventRate)) = value;
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0004CBDC File Offset: 0x0004ADDC
			// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x0004CC04 File Offset: 0x0004AE04
			public unsafe float _max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__max);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__max)) = value;
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x0004CC28 File Offset: 0x0004AE28
			// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x0004CC5C File Offset: 0x0004AE5C
			public unsafe Distributions.OneSidedFloatZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedFloatZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedFloatExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A8 RID: 2216
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008A9 RID: 2217
			private static readonly IntPtr NativeFieldInfoPtr__eventRate;

			// Token: 0x040008AA RID: 2218
			private static readonly IntPtr NativeFieldInfoPtr__max;

			// Token: 0x040008AB RID: 2219
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x040008AC RID: 2220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Single_Single_OneSidedFloatZigguratTable_0;

			// Token: 0x040008AD RID: 2221
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;
		}

		// Token: 0x020001E6 RID: 486
		public class DoubleExponentialSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BE4 RID: 3044 RVA: 0x0004CC84 File Offset: 0x0004AE84
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982947, RefRangeEnd = 982950, XrefRangeStart = 982934, XrefRangeEnd = 982947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoubleExponentialSampleGenerator(IRandom random, double eventRate, Distributions.OneSidedDoubleZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_OneSidedDoubleZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BE5 RID: 3045 RVA: 0x0004CD14 File Offset: 0x0004AF14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982950, XrefRangeEnd = 982954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoubleExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BE6 RID: 3046 RVA: 0x0004CD64 File Offset: 0x0004AF64
			// Note: this type is marked as 'beforefieldinit'.
			static DoubleExponentialSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoubleExponentialSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr);
				RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr, "_eventRate");
				RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.DoubleExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_OneSidedDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr, 100665020);
				RandomSample.DoubleExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoubleExponentialSampleGenerator>.NativeClassPtr, 100665021);
			}

			// Token: 0x06000BE7 RID: 3047 RVA: 0x00002F24 File Offset: 0x00001124
			public DoubleExponentialSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0004CDF4 File Offset: 0x0004AFF4
			// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0004CE28 File Offset: 0x0004B028
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0004CE50 File Offset: 0x0004B050
			// (set) Token: 0x06000BEB RID: 3051 RVA: 0x0004CE78 File Offset: 0x0004B078
			public unsafe double _eventRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate)) = value;
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0004CE9C File Offset: 0x0004B09C
			// (set) Token: 0x06000BED RID: 3053 RVA: 0x0004CED0 File Offset: 0x0004B0D0
			public unsafe Distributions.OneSidedDoubleZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008AE RID: 2222
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008AF RID: 2223
			private static readonly IntPtr NativeFieldInfoPtr__eventRate;

			// Token: 0x040008B0 RID: 2224
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x040008B1 RID: 2225
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_OneSidedDoubleZigguratTable_0;

			// Token: 0x040008B2 RID: 2226
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001E7 RID: 487
		public class TruncatedDoubleExponentialSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BEE RID: 3054 RVA: 0x0004CEF8 File Offset: 0x0004B0F8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 982977, RefRangeEnd = 982980, XrefRangeStart = 982954, XrefRangeEnd = 982977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TruncatedDoubleExponentialSampleGenerator(IRandom random, double eventRate, double max, Distributions.OneSidedDoubleZigguratTable zigguratTable)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventRate;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zigguratTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_OneSidedDoubleZigguratTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BEF RID: 3055 RVA: 0x0004CF98 File Offset: 0x0004B198
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 982980, XrefRangeEnd = 982984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BF0 RID: 3056 RVA: 0x0004CFE8 File Offset: 0x0004B1E8
			// Note: this type is marked as 'beforefieldinit'.
			static TruncatedDoubleExponentialSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "TruncatedDoubleExponentialSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr);
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, "_eventRate");
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, "_max");
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, "_zigguratTable");
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_OneSidedDoubleZigguratTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, 100665022);
				RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.TruncatedDoubleExponentialSampleGenerator>.NativeClassPtr, 100665023);
			}

			// Token: 0x06000BF1 RID: 3057 RVA: 0x00002F24 File Offset: 0x00001124
			public TruncatedDoubleExponentialSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0004D08C File Offset: 0x0004B28C
			// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x0004D0C0 File Offset: 0x0004B2C0
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700012E RID: 302
			// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0004D0E8 File Offset: 0x0004B2E8
			// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0004D110 File Offset: 0x0004B310
			public unsafe double _eventRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__eventRate)) = value;
				}
			}

			// Token: 0x1700012F RID: 303
			// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0004D134 File Offset: 0x0004B334
			// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0004D15C File Offset: 0x0004B35C
			public unsafe double _max
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__max);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__max)) = value;
				}
			}

			// Token: 0x17000130 RID: 304
			// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0004D180 File Offset: 0x0004B380
			// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x0004D1B4 File Offset: 0x0004B3B4
			public unsafe Distributions.OneSidedDoubleZigguratTable _zigguratTable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Distributions.OneSidedDoubleZigguratTable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.TruncatedDoubleExponentialSampleGenerator.NativeFieldInfoPtr__zigguratTable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008B3 RID: 2227
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008B4 RID: 2228
			private static readonly IntPtr NativeFieldInfoPtr__eventRate;

			// Token: 0x040008B5 RID: 2229
			private static readonly IntPtr NativeFieldInfoPtr__max;

			// Token: 0x040008B6 RID: 2230
			private static readonly IntPtr NativeFieldInfoPtr__zigguratTable;

			// Token: 0x040008B7 RID: 2231
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Double_Double_OneSidedDoubleZigguratTable_0;

			// Token: 0x040008B8 RID: 2232
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;
		}

		// Token: 0x020001E8 RID: 488
		public class FloatPiecewiseUniformSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000BFA RID: 3066 RVA: 0x0004D1DC File Offset: 0x0004B3DC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983005, RefRangeEnd = 983006, XrefRangeStart = 982984, XrefRangeEnd = 983005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomSample.FloatPiecewiseUniformSampleGenerator FromPositions(IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomSample.FloatPiecewiseUniformSampleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000BFB RID: 3067 RVA: 0x0004D26C File Offset: 0x0004B46C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983030, RefRangeEnd = 983031, XrefRangeStart = 983006, XrefRangeEnd = 983030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomSample.FloatPiecewiseUniformSampleGenerator FromPositions(IRandom random, Il2CppStructArray<Vector2> p, float xLast)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xLast;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomSample.FloatPiecewiseUniformSampleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000BFC RID: 3068 RVA: 0x0004D2F8 File Offset: 0x0004B4F8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983052, RefRangeEnd = 983053, XrefRangeStart = 983031, XrefRangeEnd = 983052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomSample.FloatPiecewiseUniformSampleGenerator FromWeights(IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> weights)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromWeights_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomSample.FloatPiecewiseUniformSampleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000BFD RID: 3069 RVA: 0x0004D388 File Offset: 0x0004B588
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983053, XrefRangeEnd = 983057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BFE RID: 3070 RVA: 0x0004D3D8 File Offset: 0x0004B5D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseUniformSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x0004D424 File Offset: 0x0004B624
			// Note: this type is marked as 'beforefieldinit'.
			static FloatPiecewiseUniformSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatPiecewiseUniformSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr);
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, "_x");
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, 100665024);
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, 100665025);
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromWeights_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, 100665026);
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, 100665027);
				RandomSample.FloatPiecewiseUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseUniformSampleGenerator>.NativeClassPtr, 100665028);
			}

			// Token: 0x06000C00 RID: 3072 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatPiecewiseUniformSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000C01 RID: 3073 RVA: 0x0004D4F0 File Offset: 0x0004B6F0
			// (set) Token: 0x06000C02 RID: 3074 RVA: 0x0004D524 File Offset: 0x0004B724
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x06000C03 RID: 3075 RVA: 0x0004D54C File Offset: 0x0004B74C
			// (set) Token: 0x06000C04 RID: 3076 RVA: 0x0004D580 File Offset: 0x0004B780
			public unsafe Il2CppStructArray<float> _x
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x06000C05 RID: 3077 RVA: 0x0004D5A8 File Offset: 0x0004B7A8
			// (set) Token: 0x06000C06 RID: 3078 RVA: 0x0004D5DC File Offset: 0x0004B7DC
			public unsafe Il2CppStructArray<uint> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008B9 RID: 2233
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008BA RID: 2234
			private static readonly IntPtr NativeFieldInfoPtr__x;

			// Token: 0x040008BB RID: 2235
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x040008BC RID: 2236
			private static readonly IntPtr NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

			// Token: 0x040008BD RID: 2237
			private static readonly IntPtr NativeMethodInfoPtr_FromPositions_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Vector2_Single_0;

			// Token: 0x040008BE RID: 2238
			private static readonly IntPtr NativeMethodInfoPtr_FromWeights_Public_Static_FloatPiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

			// Token: 0x040008BF RID: 2239
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;

			// Token: 0x040008C0 RID: 2240
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E9 RID: 489
		public class DoublePiecewiseUniformSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000C07 RID: 3079 RVA: 0x0004D604 File Offset: 0x0004B804
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983089, RefRangeEnd = 983090, XrefRangeStart = 983057, XrefRangeEnd = 983089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomSample.DoublePiecewiseUniformSampleGenerator FromPositions(IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomSample.DoublePiecewiseUniformSampleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000C08 RID: 3080 RVA: 0x0004D694 File Offset: 0x0004B894
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983122, RefRangeEnd = 983123, XrefRangeStart = 983090, XrefRangeEnd = 983122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RandomSample.DoublePiecewiseUniformSampleGenerator FromWeights(IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> weights)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weights);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromWeights_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RandomSample.DoublePiecewiseUniformSampleGenerator>(intPtr3) : null;
			}

			// Token: 0x06000C09 RID: 3081 RVA: 0x0004D724 File Offset: 0x0004B924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983123, XrefRangeEnd = 983127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C0A RID: 3082 RVA: 0x0004D774 File Offset: 0x0004B974
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoublePiecewiseUniformSampleGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C0B RID: 3083 RVA: 0x0004D7C0 File Offset: 0x0004B9C0
			// Note: this type is marked as 'beforefieldinit'.
			static DoublePiecewiseUniformSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoublePiecewiseUniformSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr);
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, "_x");
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromPositions_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, 100665029);
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_FromWeights_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, 100665030);
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, 100665031);
				RandomSample.DoublePiecewiseUniformSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseUniformSampleGenerator>.NativeClassPtr, 100665032);
			}

			// Token: 0x06000C0C RID: 3084 RVA: 0x00002F24 File Offset: 0x00001124
			public DoublePiecewiseUniformSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x06000C0D RID: 3085 RVA: 0x0004D878 File Offset: 0x0004BA78
			// (set) Token: 0x06000C0E RID: 3086 RVA: 0x0004D8AC File Offset: 0x0004BAAC
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x06000C0F RID: 3087 RVA: 0x0004D8D4 File Offset: 0x0004BAD4
			// (set) Token: 0x06000C10 RID: 3088 RVA: 0x0004D908 File Offset: 0x0004BB08
			public unsafe Il2CppStructArray<double> _x
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__x), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0004D930 File Offset: 0x0004BB30
			// (set) Token: 0x06000C12 RID: 3090 RVA: 0x0004D964 File Offset: 0x0004BB64
			public unsafe Il2CppStructArray<ulong> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseUniformSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008C1 RID: 2241
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008C2 RID: 2242
			private static readonly IntPtr NativeFieldInfoPtr__x;

			// Token: 0x040008C3 RID: 2243
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x040008C4 RID: 2244
			private static readonly IntPtr NativeMethodInfoPtr_FromPositions_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

			// Token: 0x040008C5 RID: 2245
			private static readonly IntPtr NativeMethodInfoPtr_FromWeights_Public_Static_DoublePiecewiseUniformSampleGenerator_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

			// Token: 0x040008C6 RID: 2246
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;

			// Token: 0x040008C7 RID: 2247
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001EA RID: 490
		public class FloatPiecewiseLinearSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000C13 RID: 3091 RVA: 0x0004D98C File Offset: 0x0004BB8C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983144, RefRangeEnd = 983145, XrefRangeStart = 983127, XrefRangeEnd = 983144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseLinearSampleGenerator(IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C14 RID: 3092 RVA: 0x0004DA20 File Offset: 0x0004BC20
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983162, RefRangeEnd = 983163, XrefRangeStart = 983145, XrefRangeEnd = 983162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseLinearSampleGenerator(IRandom random, Il2CppStructArray<Vector2> p)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C15 RID: 3093 RVA: 0x0004DA9C File Offset: 0x0004BC9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983163, XrefRangeEnd = 983173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C16 RID: 3094 RVA: 0x0004DAEC File Offset: 0x0004BCEC
			// Note: this type is marked as 'beforefieldinit'.
			static FloatPiecewiseLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatPiecewiseLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr);
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, "_segments");
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, 100665033);
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, 100665034);
				RandomSample.FloatPiecewiseLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, 100665035);
			}

			// Token: 0x06000C17 RID: 3095 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatPiecewiseLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0004DB90 File Offset: 0x0004BD90
			// (set) Token: 0x06000C19 RID: 3097 RVA: 0x0004DBC4 File Offset: 0x0004BDC4
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0004DBEC File Offset: 0x0004BDEC
			// (set) Token: 0x06000C1B RID: 3099 RVA: 0x0004DC20 File Offset: 0x0004BE20
			public unsafe Il2CppStructArray<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData> _segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0004DC48 File Offset: 0x0004BE48
			// (set) Token: 0x06000C1D RID: 3101 RVA: 0x0004DC7C File Offset: 0x0004BE7C
			public unsafe Il2CppStructArray<uint> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008C8 RID: 2248
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008C9 RID: 2249
			private static readonly IntPtr NativeFieldInfoPtr__segments;

			// Token: 0x040008CA RID: 2250
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x040008CB RID: 2251
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

			// Token: 0x040008CC RID: 2252
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_0;

			// Token: 0x040008CD RID: 2253
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;

			// Token: 0x020001EB RID: 491
			[StructLayout(2)]
			public struct SegmentData
			{
				// Token: 0x06000C1E RID: 3102 RVA: 0x0004DCA4 File Offset: 0x0004BEA4
				[CallerCount(0)]
				public unsafe SegmentData(float x0, float y0, float x1, float y1)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref x0;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C1F RID: 3103 RVA: 0x0004DD24 File Offset: 0x0004BF24
				// Note: this type is marked as 'beforefieldinit'.
				static SegmentData()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator>.NativeClassPtr, "SegmentData");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr);
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "a");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_aTimesFour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "aTimesFour");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "b");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_bSquared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "bSquared");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_c0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "c0");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_scaledArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "scaledArea");
					RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, 100665036);
				}

				// Token: 0x06000C20 RID: 3104 RVA: 0x0004DDDB File Offset: 0x0004BFDB
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RandomSample.FloatPiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, ref this));
				}

				// Token: 0x040008CE RID: 2254
				private static readonly IntPtr NativeFieldInfoPtr_a;

				// Token: 0x040008CF RID: 2255
				private static readonly IntPtr NativeFieldInfoPtr_aTimesFour;

				// Token: 0x040008D0 RID: 2256
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040008D1 RID: 2257
				private static readonly IntPtr NativeFieldInfoPtr_bSquared;

				// Token: 0x040008D2 RID: 2258
				private static readonly IntPtr NativeFieldInfoPtr_c0;

				// Token: 0x040008D3 RID: 2259
				private static readonly IntPtr NativeFieldInfoPtr_scaledArea;

				// Token: 0x040008D4 RID: 2260
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

				// Token: 0x040008D5 RID: 2261
				[FieldOffset(0)]
				public float a;

				// Token: 0x040008D6 RID: 2262
				[FieldOffset(4)]
				public float aTimesFour;

				// Token: 0x040008D7 RID: 2263
				[FieldOffset(8)]
				public float b;

				// Token: 0x040008D8 RID: 2264
				[FieldOffset(12)]
				public float bSquared;

				// Token: 0x040008D9 RID: 2265
				[FieldOffset(16)]
				public float c0;

				// Token: 0x040008DA RID: 2266
				[FieldOffset(20)]
				public float scaledArea;
			}
		}

		// Token: 0x020001EC RID: 492
		public class DoublePiecewiseLinearSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000C21 RID: 3105 RVA: 0x0004DDF0 File Offset: 0x0004BFF0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983196, RefRangeEnd = 983197, XrefRangeStart = 983173, XrefRangeEnd = 983196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoublePiecewiseLinearSampleGenerator(IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C22 RID: 3106 RVA: 0x0004DE84 File Offset: 0x0004C084
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983197, XrefRangeEnd = 983210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C23 RID: 3107 RVA: 0x0004DED4 File Offset: 0x0004C0D4
			// Note: this type is marked as 'beforefieldinit'.
			static DoublePiecewiseLinearSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoublePiecewiseLinearSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr);
				RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, "_segments");
				RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.DoublePiecewiseLinearSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, 100665037);
				RandomSample.DoublePiecewiseLinearSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, 100665038);
			}

			// Token: 0x06000C24 RID: 3108 RVA: 0x00002F24 File Offset: 0x00001124
			public DoublePiecewiseLinearSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0004DF64 File Offset: 0x0004C164
			// (set) Token: 0x06000C26 RID: 3110 RVA: 0x0004DF98 File Offset: 0x0004C198
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013B RID: 315
			// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0004DFC0 File Offset: 0x0004C1C0
			// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0004DFF4 File Offset: 0x0004C1F4
			public unsafe Il2CppStructArray<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData> _segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013C RID: 316
			// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0004E01C File Offset: 0x0004C21C
			// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0004E050 File Offset: 0x0004C250
			public unsafe Il2CppStructArray<ulong> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseLinearSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008DB RID: 2267
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008DC RID: 2268
			private static readonly IntPtr NativeFieldInfoPtr__segments;

			// Token: 0x040008DD RID: 2269
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x040008DE RID: 2270
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

			// Token: 0x040008DF RID: 2271
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;

			// Token: 0x020001ED RID: 493
			[StructLayout(2)]
			public struct SegmentData
			{
				// Token: 0x06000C2B RID: 3115 RVA: 0x0004E078 File Offset: 0x0004C278
				[CallerCount(0)]
				public unsafe SegmentData(double x0, double y0, double x1, double y1)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref x0;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C2C RID: 3116 RVA: 0x0004E0F8 File Offset: 0x0004C2F8
				// Note: this type is marked as 'beforefieldinit'.
				static SegmentData()
				{
					Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator>.NativeClassPtr, "SegmentData");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr);
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "a");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_aTimesFour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "aTimesFour");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "b");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_bSquared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "bSquared");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_c0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "c0");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeFieldInfoPtr_scaledArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, "scaledArea");
					RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, 100665039);
				}

				// Token: 0x06000C2D RID: 3117 RVA: 0x0004E1AF File Offset: 0x0004C3AF
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RandomSample.DoublePiecewiseLinearSampleGenerator.SegmentData>.NativeClassPtr, ref this));
				}

				// Token: 0x040008E0 RID: 2272
				private static readonly IntPtr NativeFieldInfoPtr_a;

				// Token: 0x040008E1 RID: 2273
				private static readonly IntPtr NativeFieldInfoPtr_aTimesFour;

				// Token: 0x040008E2 RID: 2274
				private static readonly IntPtr NativeFieldInfoPtr_b;

				// Token: 0x040008E3 RID: 2275
				private static readonly IntPtr NativeFieldInfoPtr_bSquared;

				// Token: 0x040008E4 RID: 2276
				private static readonly IntPtr NativeFieldInfoPtr_c0;

				// Token: 0x040008E5 RID: 2277
				private static readonly IntPtr NativeFieldInfoPtr_scaledArea;

				// Token: 0x040008E6 RID: 2278
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_0;

				// Token: 0x040008E7 RID: 2279
				[FieldOffset(0)]
				public double a;

				// Token: 0x040008E8 RID: 2280
				[FieldOffset(8)]
				public double aTimesFour;

				// Token: 0x040008E9 RID: 2281
				[FieldOffset(16)]
				public double b;

				// Token: 0x040008EA RID: 2282
				[FieldOffset(24)]
				public double bSquared;

				// Token: 0x040008EB RID: 2283
				[FieldOffset(32)]
				public double c0;

				// Token: 0x040008EC RID: 2284
				[FieldOffset(40)]
				public double scaledArea;
			}
		}

		// Token: 0x020001EE RID: 494
		public class FloatPiecewiseHermiteSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000C2E RID: 3118 RVA: 0x0004E1C4 File Offset: 0x0004C3C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983273, RefRangeEnd = 983274, XrefRangeStart = 983252, XrefRangeEnd = 983273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseHermiteSampleGenerator(IRandom random, Il2CppStructArray<float> x, Il2CppStructArray<float> y, Il2CppStructArray<float> m)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C2F RID: 3119 RVA: 0x0004E270 File Offset: 0x0004C470
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983294, RefRangeEnd = 983295, XrefRangeStart = 983274, XrefRangeEnd = 983294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseHermiteSampleGenerator(IRandom random, Il2CppStructArray<Vector2> p, Il2CppStructArray<float> m)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(p);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C30 RID: 3120 RVA: 0x0004E304 File Offset: 0x0004C504
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983314, RefRangeEnd = 983315, XrefRangeStart = 983295, XrefRangeEnd = 983314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseHermiteSampleGenerator(IRandom random, Il2CppStructArray<Keyframe> keyframes)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(keyframes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Keyframe_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C31 RID: 3121 RVA: 0x0004E380 File Offset: 0x0004C580
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983336, RefRangeEnd = 983337, XrefRangeStart = 983315, XrefRangeEnd = 983336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FloatPiecewiseHermiteSampleGenerator(IRandom random, AnimationCurve curve)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_AnimationCurve_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C32 RID: 3122 RVA: 0x0004E3FC File Offset: 0x0004C5FC
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 983367, RefRangeEnd = 983371, XrefRangeStart = 983337, XrefRangeEnd = 983367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Initialize(int frameCount, RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate getFront, RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate getBack)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref frameCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getFront);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getBack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C33 RID: 3123 RVA: 0x0004E480 File Offset: 0x0004C680
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983371, XrefRangeEnd = 983375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C34 RID: 3124 RVA: 0x0004E4D0 File Offset: 0x0004C6D0
			// Note: this type is marked as 'beforefieldinit'.
			static FloatPiecewiseHermiteSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "FloatPiecewiseHermiteSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "_segments");
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665040);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665041);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Keyframe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665042);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_AnimationCurve_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665043);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665044);
				RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665045);
			}

			// Token: 0x06000C35 RID: 3125 RVA: 0x00002F24 File Offset: 0x00001124
			public FloatPiecewiseHermiteSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x06000C36 RID: 3126 RVA: 0x0004E5B0 File Offset: 0x0004C7B0
			// (set) Token: 0x06000C37 RID: 3127 RVA: 0x0004E5E4 File Offset: 0x0004C7E4
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x06000C38 RID: 3128 RVA: 0x0004E60C File Offset: 0x0004C80C
			// (set) Token: 0x06000C39 RID: 3129 RVA: 0x0004E640 File Offset: 0x0004C840
			public unsafe Il2CppStructArray<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData> _segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x06000C3A RID: 3130 RVA: 0x0004E668 File Offset: 0x0004C868
			// (set) Token: 0x06000C3B RID: 3131 RVA: 0x0004E69C File Offset: 0x0004C89C
			public unsafe Il2CppStructArray<uint> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008ED RID: 2285
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x040008EE RID: 2286
			private static readonly IntPtr NativeFieldInfoPtr__segments;

			// Token: 0x040008EF RID: 2287
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x040008F0 RID: 2288
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

			// Token: 0x040008F1 RID: 2289
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Vector2_Il2CppStructArray_1_Single_0;

			// Token: 0x040008F2 RID: 2290
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Keyframe_0;

			// Token: 0x040008F3 RID: 2291
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_AnimationCurve_0;

			// Token: 0x040008F4 RID: 2292
			private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0;

			// Token: 0x040008F5 RID: 2293
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Single_0;

			// Token: 0x020001EF RID: 495
			[StructLayout(2)]
			public struct SegmentData
			{
				// Token: 0x06000C3C RID: 3132 RVA: 0x0004E6C4 File Offset: 0x0004C8C4
				[CallerCount(0)]
				public unsafe SegmentData(float x0, float y0, float m0, float x1, float y1, float m1)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref x0;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C3D RID: 3133 RVA: 0x0004E768 File Offset: 0x0004C968
				// Note: this type is marked as 'beforefieldinit'.
				static SegmentData()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "SegmentData");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_xDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "xDelta");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "x0");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k4");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k3");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k2");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k1");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "area");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, 100665046);
				}

				// Token: 0x06000C3E RID: 3134 RVA: 0x0004E833 File Offset: 0x0004CA33
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, ref this));
				}

				// Token: 0x040008F6 RID: 2294
				private static readonly IntPtr NativeFieldInfoPtr_xDelta;

				// Token: 0x040008F7 RID: 2295
				private static readonly IntPtr NativeFieldInfoPtr_x0;

				// Token: 0x040008F8 RID: 2296
				private static readonly IntPtr NativeFieldInfoPtr_k4;

				// Token: 0x040008F9 RID: 2297
				private static readonly IntPtr NativeFieldInfoPtr_k3;

				// Token: 0x040008FA RID: 2298
				private static readonly IntPtr NativeFieldInfoPtr_k2;

				// Token: 0x040008FB RID: 2299
				private static readonly IntPtr NativeFieldInfoPtr_k1;

				// Token: 0x040008FC RID: 2300
				private static readonly IntPtr NativeFieldInfoPtr_area;

				// Token: 0x040008FD RID: 2301
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_Single_Single_0;

				// Token: 0x040008FE RID: 2302
				[FieldOffset(0)]
				public float xDelta;

				// Token: 0x040008FF RID: 2303
				[FieldOffset(4)]
				public float x0;

				// Token: 0x04000900 RID: 2304
				[FieldOffset(8)]
				public float k4;

				// Token: 0x04000901 RID: 2305
				[FieldOffset(12)]
				public float k3;

				// Token: 0x04000902 RID: 2306
				[FieldOffset(16)]
				public float k2;

				// Token: 0x04000903 RID: 2307
				[FieldOffset(20)]
				public float k1;

				// Token: 0x04000904 RID: 2308
				[FieldOffset(24)]
				public float area;
			}

			// Token: 0x020001F0 RID: 496
			public sealed class GetFrameDelegate : MulticastDelegate
			{
				// Token: 0x06000C3F RID: 3135 RVA: 0x0004E848 File Offset: 0x0004CA48
				[CallerCount(10)]
				[CachedScanResults(RefRangeStart = 983216, RefRangeEnd = 983226, XrefRangeStart = 983210, XrefRangeEnd = 983216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe GetFrameDelegate(global::Il2CppSystem.Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C40 RID: 3136 RVA: 0x0004E8C0 File Offset: 0x0004CAC0
				[CallerCount(0)]
				public unsafe void Invoke(int index, out float x, out float y, out float m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C41 RID: 3137 RVA: 0x0004E950 File Offset: 0x0004CB50
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983226, XrefRangeEnd = 983237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IAsyncResult BeginInvoke(int index, out float x, out float y, out float m, AsyncCallback callback, global::Il2CppSystem.Object @object)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Single_byref_Single_byref_Single_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
				}

				// Token: 0x06000C42 RID: 3138 RVA: 0x0004EA24 File Offset: 0x0004CC24
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983237, XrefRangeEnd = 983238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void EndInvoke(out float x, out float y, out float m, IAsyncResult result)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = &x;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Single_byref_Single_byref_Single_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C43 RID: 3139 RVA: 0x0004EABC File Offset: 0x0004CCBC
				// Note: this type is marked as 'beforefieldinit'.
				static GetFrameDelegate()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "GetFrameDelegate");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665047);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665048);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Single_byref_Single_byref_Single_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665049);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Single_byref_Single_byref_Single_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665050);
				}

				// Token: 0x06000C44 RID: 3140 RVA: 0x0004EB2D File Offset: 0x0004CD2D
				public GetFrameDelegate(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000905 RID: 2309
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x04000906 RID: 2310
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Single_byref_Single_byref_Single_0;

				// Token: 0x04000907 RID: 2311
				private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Single_byref_Single_byref_Single_AsyncCallback_Object_0;

				// Token: 0x04000908 RID: 2312
				private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Single_byref_Single_byref_Single_IAsyncResult_0;
			}

			// Token: 0x020001F1 RID: 497
			[ObfuscatedName("MakeIt.Random.RandomSample/FloatPiecewiseHermiteSampleGenerator/<>c__DisplayClass4_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000C45 RID: 3141 RVA: 0x0004EB38 File Offset: 0x0004CD38
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C46 RID: 3142 RVA: 0x0004EB84 File Offset: 0x0004CD84
				[CallerCount(0)]
				public unsafe void __ctor_b__0(int index, out float x0, out float y0, out float m0)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y0;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m0;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C47 RID: 3143 RVA: 0x0004EC14 File Offset: 0x0004CE14
				[CallerCount(0)]
				public unsafe void __ctor_b__1(int index, out float x1, out float y1, out float m1)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y1;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C48 RID: 3144 RVA: 0x0004ECA4 File Offset: 0x0004CEA4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "<>c__DisplayClass4_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, "x");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, "y");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_m = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, "m");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, 100665051);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, 100665052);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique>.NativeClassPtr, 100665053);
				}

				// Token: 0x06000C49 RID: 3145 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000140 RID: 320
				// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0004ED48 File Offset: 0x0004CF48
				// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0004ED7C File Offset: 0x0004CF7C
				public unsafe Il2CppStructArray<float> x
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_x);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_x), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000141 RID: 321
				// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0004EDA4 File Offset: 0x0004CFA4
				// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0004EDD8 File Offset: 0x0004CFD8
				public unsafe Il2CppStructArray<float> y
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_y);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_y), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000142 RID: 322
				// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0004EE00 File Offset: 0x0004D000
				// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0004EE34 File Offset: 0x0004D034
				public unsafe Il2CppStructArray<float> m
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_m);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedSixySimSiUnique.NativeFieldInfoPtr_m), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000909 RID: 2313
				private static readonly IntPtr NativeFieldInfoPtr_x;

				// Token: 0x0400090A RID: 2314
				private static readonly IntPtr NativeFieldInfoPtr_y;

				// Token: 0x0400090B RID: 2315
				private static readonly IntPtr NativeFieldInfoPtr_m;

				// Token: 0x0400090C RID: 2316
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400090D RID: 2317
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;

				// Token: 0x0400090E RID: 2318
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;
			}

			// Token: 0x020001F2 RID: 498
			[ObfuscatedName("MakeIt.Random.RandomSample/FloatPiecewiseHermiteSampleGenerator/<>c__DisplayClass5_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedVepSimUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000C50 RID: 3152 RVA: 0x0004EE5C File Offset: 0x0004D05C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedVepSimUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C51 RID: 3153 RVA: 0x0004EEA8 File Offset: 0x0004D0A8
				[CallerCount(0)]
				public unsafe void __ctor_b__0(int index, out float x0, out float y0, out float m0)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y0;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m0;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C52 RID: 3154 RVA: 0x0004EF38 File Offset: 0x0004D138
				[CallerCount(0)]
				public unsafe void __ctor_b__1(int index, out float x1, out float y1, out float m1)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y1;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C53 RID: 3155 RVA: 0x0004EFC8 File Offset: 0x0004D1C8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedVepSimUnique()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "<>c__DisplayClass5_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_p = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr, "p");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_m = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr, "m");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr, 100665054);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr, 100665055);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique>.NativeClassPtr, 100665056);
				}

				// Token: 0x06000C54 RID: 3156 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedVepSimUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000143 RID: 323
				// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0004F058 File Offset: 0x0004D258
				// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0004F08C File Offset: 0x0004D28C
				public unsafe Il2CppStructArray<Vector2> p
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_p);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_p), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000144 RID: 324
				// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0004F0B4 File Offset: 0x0004D2B4
				// (set) Token: 0x06000C58 RID: 3160 RVA: 0x0004F0E8 File Offset: 0x0004D2E8
				public unsafe Il2CppStructArray<float> m
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_m);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedVepSimUnique.NativeFieldInfoPtr_m), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400090F RID: 2319
				private static readonly IntPtr NativeFieldInfoPtr_p;

				// Token: 0x04000910 RID: 2320
				private static readonly IntPtr NativeFieldInfoPtr_m;

				// Token: 0x04000911 RID: 2321
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000912 RID: 2322
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;

				// Token: 0x04000913 RID: 2323
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;
			}

			// Token: 0x020001F3 RID: 499
			[ObfuscatedName("MakeIt.Random.RandomSample/FloatPiecewiseHermiteSampleGenerator/<>c__DisplayClass6_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedKekeUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000C59 RID: 3161 RVA: 0x0004F110 File Offset: 0x0004D310
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedKekeUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C5A RID: 3162 RVA: 0x0004F15C File Offset: 0x0004D35C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983238, XrefRangeEnd = 983241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__0(int index, out float x, out float y, out float m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C5B RID: 3163 RVA: 0x0004F1EC File Offset: 0x0004D3EC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983241, XrefRangeEnd = 983244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__1(int index, out float x, out float y, out float m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C5C RID: 3164 RVA: 0x0004F27C File Offset: 0x0004D47C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedKekeUnique()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "<>c__DisplayClass6_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeFieldInfoPtr_keyframes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr, "keyframes");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr, 100665057);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr, 100665058);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique>.NativeClassPtr, 100665059);
				}

				// Token: 0x06000C5D RID: 3165 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedKekeUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000145 RID: 325
				// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0004F2F8 File Offset: 0x0004D4F8
				// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0004F32C File Offset: 0x0004D52C
				public unsafe Il2CppStructArray<Keyframe> keyframes
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeFieldInfoPtr_keyframes);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Keyframe>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedKekeUnique.NativeFieldInfoPtr_keyframes), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000914 RID: 2324
				private static readonly IntPtr NativeFieldInfoPtr_keyframes;

				// Token: 0x04000915 RID: 2325
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000916 RID: 2326
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;

				// Token: 0x04000917 RID: 2327
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;
			}

			// Token: 0x020001F4 RID: 500
			[ObfuscatedName("MakeIt.Random.RandomSample/FloatPiecewiseHermiteSampleGenerator/<>c__DisplayClass7_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedAncuUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000C60 RID: 3168 RVA: 0x0004F354 File Offset: 0x0004D554
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedAncuUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C61 RID: 3169 RVA: 0x0004F3A0 File Offset: 0x0004D5A0
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983244, XrefRangeEnd = 983248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__0(int index, out float x, out float y, out float m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C62 RID: 3170 RVA: 0x0004F430 File Offset: 0x0004D630
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983248, XrefRangeEnd = 983252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __ctor_b__1(int index, out float x, out float y, out float m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C63 RID: 3171 RVA: 0x0004F4C0 File Offset: 0x0004D6C0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedAncuUnique()
				{
					Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator>.NativeClassPtr, "<>c__DisplayClass7_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeFieldInfoPtr_curve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr, "curve");
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr, 100665060);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr, 100665061);
					RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique>.NativeClassPtr, 100665062);
				}

				// Token: 0x06000C64 RID: 3172 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedAncuUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000146 RID: 326
				// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0004F53C File Offset: 0x0004D73C
				// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0004F570 File Offset: 0x0004D770
				public unsafe AnimationCurve curve
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeFieldInfoPtr_curve);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.FloatPiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedAncuUnique.NativeFieldInfoPtr_curve), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000918 RID: 2328
				private static readonly IntPtr NativeFieldInfoPtr_curve;

				// Token: 0x04000919 RID: 2329
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400091A RID: 2330
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;

				// Token: 0x0400091B RID: 2331
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Single_byref_Single_byref_Single_0;
			}
		}

		// Token: 0x020001F5 RID: 501
		public class DoublePiecewiseHermiteSampleGenerator : global::Il2CppSystem.Object
		{
			// Token: 0x06000C67 RID: 3175 RVA: 0x0004F598 File Offset: 0x0004D798
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983407, RefRangeEnd = 983408, XrefRangeStart = 983386, XrefRangeEnd = 983407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DoublePiecewiseHermiteSampleGenerator(IRandom random, Il2CppStructArray<double> x, Il2CppStructArray<double> y, Il2CppStructArray<double> m)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C68 RID: 3176 RVA: 0x0004F644 File Offset: 0x0004D844
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 983449, RefRangeEnd = 983450, XrefRangeStart = 983408, XrefRangeEnd = 983449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Initialize(int frameCount, RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate getFront, RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate getBack)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref frameCount;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getFront);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(getBack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C69 RID: 3177 RVA: 0x0004F6C8 File Offset: 0x0004D8C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983450, XrefRangeEnd = 983454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual double Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C6A RID: 3178 RVA: 0x0004F718 File Offset: 0x0004D918
			// Note: this type is marked as 'beforefieldinit'.
			static DoublePiecewiseHermiteSampleGenerator()
			{
				Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample>.NativeClassPtr, "DoublePiecewiseHermiteSampleGenerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr);
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "_random");
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "_segments");
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "_cdf");
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665063);
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665064);
				RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, 100665065);
			}

			// Token: 0x06000C6B RID: 3179 RVA: 0x00002F24 File Offset: 0x00001124
			public DoublePiecewiseHermiteSampleGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0004F7BC File Offset: 0x0004D9BC
			// (set) Token: 0x06000C6D RID: 3181 RVA: 0x0004F7F0 File Offset: 0x0004D9F0
			public unsafe IRandom _random
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0004F818 File Offset: 0x0004DA18
			// (set) Token: 0x06000C6F RID: 3183 RVA: 0x0004F84C File Offset: 0x0004DA4C
			public unsafe Il2CppStructArray<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData> _segments
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__segments), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0004F874 File Offset: 0x0004DA74
			// (set) Token: 0x06000C71 RID: 3185 RVA: 0x0004F8A8 File Offset: 0x0004DAA8
			public unsafe Il2CppStructArray<ulong> _cdf
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.NativeFieldInfoPtr__cdf), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400091C RID: 2332
			private static readonly IntPtr NativeFieldInfoPtr__random;

			// Token: 0x0400091D RID: 2333
			private static readonly IntPtr NativeFieldInfoPtr__segments;

			// Token: 0x0400091E RID: 2334
			private static readonly IntPtr NativeFieldInfoPtr__cdf;

			// Token: 0x0400091F RID: 2335
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_Il2CppStructArray_1_Double_0;

			// Token: 0x04000920 RID: 2336
			private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_Int32_GetFrameDelegate_GetFrameDelegate_0;

			// Token: 0x04000921 RID: 2337
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Double_0;

			// Token: 0x020001F6 RID: 502
			[StructLayout(2)]
			public struct SegmentData
			{
				// Token: 0x06000C72 RID: 3186 RVA: 0x0004F8D0 File Offset: 0x0004DAD0
				[CallerCount(0)]
				public unsafe SegmentData(double x0, double y0, double m0, double x1, double y1, double m1)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref x0;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m0;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x1;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y1;
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C73 RID: 3187 RVA: 0x0004F974 File Offset: 0x0004DB74
				// Note: this type is marked as 'beforefieldinit'.
				static SegmentData()
				{
					Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "SegmentData");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_xDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "xDelta");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_x0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "x0");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k4");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k3");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k2");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_k1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "k1");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeFieldInfoPtr_area = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, "area");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, 100665066);
				}

				// Token: 0x06000C74 RID: 3188 RVA: 0x0004FA3F File Offset: 0x0004DC3F
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.SegmentData>.NativeClassPtr, ref this));
				}

				// Token: 0x04000922 RID: 2338
				private static readonly IntPtr NativeFieldInfoPtr_xDelta;

				// Token: 0x04000923 RID: 2339
				private static readonly IntPtr NativeFieldInfoPtr_x0;

				// Token: 0x04000924 RID: 2340
				private static readonly IntPtr NativeFieldInfoPtr_k4;

				// Token: 0x04000925 RID: 2341
				private static readonly IntPtr NativeFieldInfoPtr_k3;

				// Token: 0x04000926 RID: 2342
				private static readonly IntPtr NativeFieldInfoPtr_k2;

				// Token: 0x04000927 RID: 2343
				private static readonly IntPtr NativeFieldInfoPtr_k1;

				// Token: 0x04000928 RID: 2344
				private static readonly IntPtr NativeFieldInfoPtr_area;

				// Token: 0x04000929 RID: 2345
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_Double_Double_Double_Double_0;

				// Token: 0x0400092A RID: 2346
				[FieldOffset(0)]
				public double xDelta;

				// Token: 0x0400092B RID: 2347
				[FieldOffset(8)]
				public double x0;

				// Token: 0x0400092C RID: 2348
				[FieldOffset(16)]
				public double k4;

				// Token: 0x0400092D RID: 2349
				[FieldOffset(24)]
				public double k3;

				// Token: 0x0400092E RID: 2350
				[FieldOffset(32)]
				public double k2;

				// Token: 0x0400092F RID: 2351
				[FieldOffset(40)]
				public double k1;

				// Token: 0x04000930 RID: 2352
				[FieldOffset(48)]
				public double area;
			}

			// Token: 0x020001F7 RID: 503
			public sealed class GetFrameDelegate : MulticastDelegate
			{
				// Token: 0x06000C75 RID: 3189 RVA: 0x0004FA54 File Offset: 0x0004DC54
				[CallerCount(10)]
				[CachedScanResults(RefRangeStart = 983216, RefRangeEnd = 983226, XrefRangeStart = 983216, XrefRangeEnd = 983226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe GetFrameDelegate(global::Il2CppSystem.Object @object, IntPtr method)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr))
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C76 RID: 3190 RVA: 0x0004FACC File Offset: 0x0004DCCC
				[CallerCount(0)]
				public unsafe void Invoke(int index, out double x, out double y, out double m)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Double_byref_Double_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C77 RID: 3191 RVA: 0x0004FB5C File Offset: 0x0004DD5C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 983375, XrefRangeEnd = 983386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe IAsyncResult BeginInvoke(int index, out double x, out double y, out double m, AsyncCallback callback, global::Il2CppSystem.Object @object)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
					ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Double_byref_Double_byref_Double_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
				}

				// Token: 0x06000C78 RID: 3192 RVA: 0x0004FC30 File Offset: 0x0004DE30
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void EndInvoke(out double x, out double y, out double m, IAsyncResult result)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = &x;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Double_byref_Double_byref_Double_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C79 RID: 3193 RVA: 0x0004FCC8 File Offset: 0x0004DEC8
				// Note: this type is marked as 'beforefieldinit'.
				static GetFrameDelegate()
				{
					Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "GetFrameDelegate");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665067);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Double_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665068);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Double_byref_Double_byref_Double_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665069);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Double_byref_Double_byref_Double_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.GetFrameDelegate>.NativeClassPtr, 100665070);
				}

				// Token: 0x06000C7A RID: 3194 RVA: 0x0004EB2D File Offset: 0x0004CD2D
				public GetFrameDelegate(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x04000931 RID: 2353
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

				// Token: 0x04000932 RID: 2354
				private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_byref_Double_byref_Double_byref_Double_0;

				// Token: 0x04000933 RID: 2355
				private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_byref_Double_byref_Double_byref_Double_AsyncCallback_Object_0;

				// Token: 0x04000934 RID: 2356
				private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_byref_Double_byref_Double_byref_Double_IAsyncResult_0;
			}

			// Token: 0x020001F8 RID: 504
			[ObfuscatedName("MakeIt.Random.RandomSample/DoublePiecewiseHermiteSampleGenerator/<>c__DisplayClass4_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique : global::Il2CppSystem.Object
			{
				// Token: 0x06000C7B RID: 3195 RVA: 0x0004FD3C File Offset: 0x0004DF3C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C7C RID: 3196 RVA: 0x0004FD88 File Offset: 0x0004DF88
				[CallerCount(0)]
				public unsafe void __ctor_b__0(int index, out double x0, out double y0, out double m0)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x0;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y0;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m0;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C7D RID: 3197 RVA: 0x0004FE18 File Offset: 0x0004E018
				[CallerCount(0)]
				public unsafe void __ctor_b__1(int index, out double x1, out double y1, out double m1)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x1;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y1;
					ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &m1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000C7E RID: 3198 RVA: 0x0004FEA8 File Offset: 0x0004E0A8
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique()
				{
					Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator>.NativeClassPtr, "<>c__DisplayClass4_0");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, "x");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, "y");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_m = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, "m");
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, 100665071);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, 100665072);
					RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique>.NativeClassPtr, 100665073);
				}

				// Token: 0x06000C7F RID: 3199 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700014A RID: 330
				// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0004FF4C File Offset: 0x0004E14C
				// (set) Token: 0x06000C81 RID: 3201 RVA: 0x0004FF80 File Offset: 0x0004E180
				public unsafe Il2CppStructArray<double> x
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_x);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_x), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700014B RID: 331
				// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0004FFA8 File Offset: 0x0004E1A8
				// (set) Token: 0x06000C83 RID: 3203 RVA: 0x0004FFDC File Offset: 0x0004E1DC
				public unsafe Il2CppStructArray<double> y
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_y);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_y), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700014C RID: 332
				// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00050004 File Offset: 0x0004E204
				// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00050038 File Offset: 0x0004E238
				public unsafe Il2CppStructArray<double> m
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_m);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomSample.DoublePiecewiseHermiteSampleGenerator.ObjectCompilerGeneratedNPrivateSealedDoxyDomDoUnique.NativeFieldInfoPtr_m), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000935 RID: 2357
				private static readonly IntPtr NativeFieldInfoPtr_x;

				// Token: 0x04000936 RID: 2358
				private static readonly IntPtr NativeFieldInfoPtr_y;

				// Token: 0x04000937 RID: 2359
				private static readonly IntPtr NativeFieldInfoPtr_m;

				// Token: 0x04000938 RID: 2360
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000939 RID: 2361
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0;

				// Token: 0x0400093A RID: 2362
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__1_Internal_Void_Int32_byref_Double_byref_Double_byref_Double_0;
			}
		}
	}
}
