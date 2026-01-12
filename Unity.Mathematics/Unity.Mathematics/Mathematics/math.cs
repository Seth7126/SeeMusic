using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Mathematics
{
	// Token: 0x02000003 RID: 3
	public static class math : Object
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020E0 File Offset: 0x000002E0
		[CallerCount(0)]
		public unsafe static uint hash(double2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_double2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002134 File Offset: 0x00000334
		[CallerCount(0)]
		public unsafe static float2 float2(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float2_Public_Static_float2_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000219C File Offset: 0x0000039C
		[CallerCount(0)]
		public unsafe static uint hash(float2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021F0 File Offset: 0x000003F0
		[CallerCount(0)]
		public unsafe static float3 float3(float x, float y, float z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float3_Public_Static_float3_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000226C File Offset: 0x0000046C
		[CallerCount(0)]
		public unsafe static uint hash(float3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022C0 File Offset: 0x000004C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169363, RefRangeEnd = 1169364, XrefRangeStart = 1169363, XrefRangeEnd = 1169363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint hash(float3x3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float3x3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002314 File Offset: 0x00000514
		[CallerCount(0)]
		public unsafe static float4 float4(float x, float y, float z, float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float4_Public_Static_float4_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023A0 File Offset: 0x000005A0
		[CallerCount(0)]
		public unsafe static float4 float4(float3 xyz, float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref xyz;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float4_Public_Static_float4_float3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002408 File Offset: 0x00000608
		[CallerCount(0)]
		public unsafe static uint hash(float4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000245C File Offset: 0x0000065C
		[CallerCount(0)]
		public unsafe static float4x4 float4x4(float4 c0, float4 c1, float4 c2, float4 c3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float4x4_Public_Static_float4x4_float4_float4_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024E8 File Offset: 0x000006E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169364, RefRangeEnd = 1169365, XrefRangeStart = 1169364, XrefRangeEnd = 1169364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint hash(float4x4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float4x4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000253C File Offset: 0x0000073C
		[CallerCount(0)]
		public unsafe static int2 int2(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_int2_Public_Static_int2_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000025A4 File Offset: 0x000007A4
		[CallerCount(0)]
		public unsafe static uint hash(int2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025F8 File Offset: 0x000007F8
		[CallerCount(0)]
		public unsafe static uint hash(int3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000264C File Offset: 0x0000084C
		[CallerCount(0)]
		public unsafe static uint hash(int4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000026A0 File Offset: 0x000008A0
		[CallerCount(0)]
		public unsafe static int asint(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asint_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026F4 File Offset: 0x000008F4
		[CallerCount(0)]
		public unsafe static uint2 asuint(int2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint2_int2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002748 File Offset: 0x00000948
		[CallerCount(0)]
		public unsafe static uint3 asuint(int3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint3_int3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000279C File Offset: 0x0000099C
		[CallerCount(0)]
		public unsafe static uint4 asuint(int4 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint4_int4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027F0 File Offset: 0x000009F0
		[CallerCount(0)]
		public unsafe static uint asuint(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_UInt32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002844 File Offset: 0x00000A44
		[CallerCount(0)]
		public unsafe static uint2 asuint(float2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint2_float2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002898 File Offset: 0x00000A98
		[CallerCount(0)]
		public unsafe static uint3 asuint(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint3_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000028EC File Offset: 0x00000AEC
		[CallerCount(0)]
		public unsafe static uint4 asuint(float4 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asuint_Public_Static_uint4_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002940 File Offset: 0x00000B40
		[CallerCount(0)]
		public unsafe static long aslong(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_aslong_Public_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002994 File Offset: 0x00000B94
		[CallerCount(0)]
		public unsafe static ulong asulong(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asulong_Public_Static_UInt64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029E8 File Offset: 0x00000BE8
		[CallerCount(0)]
		public unsafe static float asfloat(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asfloat_Public_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A3C File Offset: 0x00000C3C
		[CallerCount(0)]
		public unsafe static float asfloat(uint x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asfloat_Public_Static_Single_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002A90 File Offset: 0x00000C90
		[CallerCount(0)]
		public unsafe static float2 asfloat(uint2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asfloat_Public_Static_float2_uint2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002AE4 File Offset: 0x00000CE4
		[CallerCount(0)]
		public unsafe static float3 asfloat(uint3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asfloat_Public_Static_float3_uint3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002B38 File Offset: 0x00000D38
		[CallerCount(0)]
		public unsafe static double asdouble(long x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asdouble_Public_Static_Double_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B8C File Offset: 0x00000D8C
		[CallerCount(0)]
		public unsafe static double asdouble(ulong x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_asdouble_Public_Static_Double_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[CallerCount(0)]
		public unsafe static bool isinf(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_isinf_Public_Static_Boolean_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C34 File Offset: 0x00000E34
		[CallerCount(0)]
		public unsafe static int min(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002C9C File Offset: 0x00000E9C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1169368, RefRangeEnd = 1169381, XrefRangeStart = 1169365, XrefRangeEnd = 1169368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float min(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D04 File Offset: 0x00000F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169381, XrefRangeEnd = 1169383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float2 min(float2 x, float2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002D6C File Offset: 0x00000F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169383, XrefRangeEnd = 1169386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3 min(float3 x, float3 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_float3_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1169389, RefRangeEnd = 1169393, XrefRangeStart = 1169386, XrefRangeEnd = 1169389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double min(double x, double y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_Double_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002E3C File Offset: 0x0000103C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169393, XrefRangeEnd = 1169395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double2 min(double2 x, double2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_min_Public_Static_double2_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002EA4 File Offset: 0x000010A4
		[CallerCount(0)]
		public unsafe static int max(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_max_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002F0C File Offset: 0x0000110C
		[CallerCount(0)]
		public unsafe static uint max(uint x, uint y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_max_Public_Static_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002F74 File Offset: 0x00001174
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1169398, RefRangeEnd = 1169415, XrefRangeStart = 1169395, XrefRangeEnd = 1169398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float max(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_max_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002FDC File Offset: 0x000011DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169415, XrefRangeEnd = 1169417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float2 max(float2 x, float2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_max_Public_Static_float2_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003044 File Offset: 0x00001244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169417, XrefRangeEnd = 1169420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3 max(float3 x, float3 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_max_Public_Static_float3_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000030AC File Offset: 0x000012AC
		[CallerCount(0)]
		public unsafe static float lerp(float x, float y, float s)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_lerp_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003128 File Offset: 0x00001328
		[CallerCount(0)]
		public unsafe static int clamp(int x, int a, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_clamp_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000031A4 File Offset: 0x000013A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169420, XrefRangeEnd = 1169422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float clamp(float x, float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_clamp_Public_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003220 File Offset: 0x00001420
		[CallerCount(0)]
		public unsafe static int abs(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_abs_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003274 File Offset: 0x00001474
		[CallerCount(0)]
		public unsafe static float abs(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_abs_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000032C8 File Offset: 0x000014C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169422, RefRangeEnd = 1169424, XrefRangeStart = 1169422, XrefRangeEnd = 1169422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float2 abs(float2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_abs_Public_Static_float2_float2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000331C File Offset: 0x0000151C
		[CallerCount(0)]
		public unsafe static double abs(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_abs_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003370 File Offset: 0x00001570
		[CallerCount(0)]
		public unsafe static float dot(float2 x, float2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_dot_Public_Static_Single_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000033D8 File Offset: 0x000015D8
		[CallerCount(0)]
		public unsafe static float dot(float3 x, float3 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_dot_Public_Static_Single_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003440 File Offset: 0x00001640
		[CallerCount(0)]
		public unsafe static float dot(float4 x, float4 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_dot_Public_Static_Single_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000034A8 File Offset: 0x000016A8
		[CallerCount(0)]
		public unsafe static double dot(double2 x, double2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_dot_Public_Static_Double_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003510 File Offset: 0x00001710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169424, XrefRangeEnd = 1169428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float tan(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_tan_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00003564 File Offset: 0x00001764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169428, XrefRangeEnd = 1169432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float cos(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_cos_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000035B8 File Offset: 0x000017B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1169444, RefRangeEnd = 1169447, XrefRangeStart = 1169432, XrefRangeEnd = 1169444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3 cos(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_cos_Public_Static_float3_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0000360C File Offset: 0x0000180C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169447, XrefRangeEnd = 1169451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float sin(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_sin_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003660 File Offset: 0x00001860
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1169463, RefRangeEnd = 1169466, XrefRangeStart = 1169451, XrefRangeEnd = 1169463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3 sin(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_sin_Public_Static_float3_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000036B4 File Offset: 0x000018B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169466, XrefRangeEnd = 1169470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float pow(float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_pow_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000371C File Offset: 0x0000191C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169470, XrefRangeEnd = 1169473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float sqrt(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_sqrt_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003770 File Offset: 0x00001970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169473, XrefRangeEnd = 1169476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double sqrt(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_sqrt_Public_Static_Double_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000037C4 File Offset: 0x000019C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169476, XrefRangeEnd = 1169477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float rsqrt(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_rsqrt_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003818 File Offset: 0x00001A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169477, XrefRangeEnd = 1169478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3 normalize(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_normalize_Public_Static_float3_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000386C File Offset: 0x00001A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169478, XrefRangeEnd = 1169479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float length(float2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_length_Public_Static_Single_float2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000038C0 File Offset: 0x00001AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169479, XrefRangeEnd = 1169480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float length(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_length_Public_Static_Single_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003914 File Offset: 0x00001B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169480, XrefRangeEnd = 1169481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float length(float4 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_length_Public_Static_Single_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003968 File Offset: 0x00001B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169481, XrefRangeEnd = 1169484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double length(double2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_length_Public_Static_Double_double2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000039BC File Offset: 0x00001BBC
		[CallerCount(0)]
		public unsafe static float lengthsq(float3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_lengthsq_Public_Static_Single_float3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003A10 File Offset: 0x00001C10
		[CallerCount(0)]
		public unsafe static float lengthsq(float4 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_lengthsq_Public_Static_Single_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003A64 File Offset: 0x00001C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169484, XrefRangeEnd = 1169485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float distance(float2 x, float2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_distance_Public_Static_Single_float2_float2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003ACC File Offset: 0x00001CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169485, XrefRangeEnd = 1169488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double distance(double2 x, double2 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_distance_Public_Static_Double_double2_double2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003B34 File Offset: 0x00001D34
		[CallerCount(0)]
		public unsafe static float distancesq(float3 x, float3 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_distancesq_Public_Static_Single_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003B9C File Offset: 0x00001D9C
		[CallerCount(0)]
		public unsafe static float distancesq(float4 x, float4 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_distancesq_Public_Static_Single_float4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003C04 File Offset: 0x00001E04
		[CallerCount(0)]
		public unsafe static float3 cross(float3 x, float3 y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_cross_Public_Static_float3_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003C6C File Offset: 0x00001E6C
		[CallerCount(0)]
		public unsafe static bool any(float2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_any_Public_Static_Boolean_float2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003CC0 File Offset: 0x00001EC0
		[CallerCount(0)]
		public unsafe static uint select(uint a, uint b, bool c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_select_Public_Static_UInt32_UInt32_UInt32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003D3C File Offset: 0x00001F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169488, XrefRangeEnd = 1169490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void sincos(float3 x, out float3 s, out float3 c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &s;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_sincos_Public_Static_Void_float3_byref_float3_byref_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003DAC File Offset: 0x00001FAC
		[CallerCount(0)]
		public unsafe static float radians(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_radians_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003E00 File Offset: 0x00002000
		[CallerCount(0)]
		public unsafe static uint csum(uint2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003E54 File Offset: 0x00002054
		[CallerCount(0)]
		public unsafe static uint csum(uint3 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003EA8 File Offset: 0x000020A8
		[CallerCount(0)]
		public unsafe static uint csum(uint4 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003EFC File Offset: 0x000020FC
		[CallerCount(0)]
		public unsafe static float f16tof32(uint x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_f16tof32_Public_Static_Single_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003F50 File Offset: 0x00002150
		[CallerCount(0)]
		public unsafe static uint fold_to_uint(double x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_fold_to_uint_Internal_Static_UInt32_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003FA4 File Offset: 0x000021A4
		[CallerCount(0)]
		public unsafe static uint2 fold_to_uint(double2 x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_fold_to_uint_Internal_Static_uint2_double2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003FF8 File Offset: 0x000021F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1169490, XrefRangeEnd = 1169491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float3x3 float3x3(quaternion rotation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rotation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_float3x3_Public_Static_float3x3_quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000404C File Offset: 0x0000224C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1169491, RefRangeEnd = 1169495, XrefRangeStart = 1169491, XrefRangeEnd = 1169491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 mul(float4x4 a, float4 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_mul_Public_Static_float4_float4x4_float4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000040B4 File Offset: 0x000022B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169495, RefRangeEnd = 1169497, XrefRangeStart = 1169495, XrefRangeEnd = 1169495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4x4 mul(float4x4 a, float4x4 b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_mul_Public_Static_float4x4_float4x4_float4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000411C File Offset: 0x0000231C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static quaternion quaternion(float4 value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_quaternion_Public_Static_quaternion_float4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004170 File Offset: 0x00002370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169497, RefRangeEnd = 1169498, XrefRangeStart = 1169497, XrefRangeEnd = 1169497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static quaternion mul(quaternion a, quaternion b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_mul_Public_Static_quaternion_quaternion_quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000041D8 File Offset: 0x000023D8
		[CallerCount(0)]
		public unsafe static uint hash(quaternion q)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000422C File Offset: 0x0000242C
		[CallerCount(0)]
		public unsafe static uint2 uint2(uint x, uint y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_uint2_Public_Static_uint2_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004294 File Offset: 0x00002494
		[CallerCount(0)]
		public unsafe static uint hash(uint2 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000042E8 File Offset: 0x000024E8
		[CallerCount(0)]
		public unsafe static uint3 uint3(uint x, uint y, uint z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_uint3_Public_Static_uint3_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004364 File Offset: 0x00002564
		[CallerCount(0)]
		public unsafe static uint hash(uint3 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000043B8 File Offset: 0x000025B8
		[CallerCount(0)]
		public unsafe static uint4 uint4(uint x, uint y, uint z, uint w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_uint4_Public_Static_uint4_UInt32_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004444 File Offset: 0x00002644
		[CallerCount(0)]
		public unsafe static uint hash(uint4 v)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004498 File Offset: 0x00002698
		// Note: this type is marked as 'beforefieldinit'.
		static math()
		{
			Il2CppClassPointerStore<math>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Mathematics.dll", "Unity.Mathematics", "math");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<math>.NativeClassPtr);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663298);
			math.NativeMethodInfoPtr_float2_Public_Static_float2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663299);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663300);
			math.NativeMethodInfoPtr_float3_Public_Static_float3_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663301);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663302);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float3x3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663303);
			math.NativeMethodInfoPtr_float4_Public_Static_float4_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663304);
			math.NativeMethodInfoPtr_float4_Public_Static_float4_float3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663305);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663306);
			math.NativeMethodInfoPtr_float4x4_Public_Static_float4x4_float4_float4_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663307);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_float4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663308);
			math.NativeMethodInfoPtr_int2_Public_Static_int2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663309);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663310);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663311);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_int4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663312);
			math.NativeMethodInfoPtr_asint_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663313);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint2_int2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663314);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint3_int3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663315);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint4_int4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663316);
			math.NativeMethodInfoPtr_asuint_Public_Static_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663317);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663318);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663319);
			math.NativeMethodInfoPtr_asuint_Public_Static_uint4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663320);
			math.NativeMethodInfoPtr_aslong_Public_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663321);
			math.NativeMethodInfoPtr_asulong_Public_Static_UInt64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663322);
			math.NativeMethodInfoPtr_asfloat_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663323);
			math.NativeMethodInfoPtr_asfloat_Public_Static_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663324);
			math.NativeMethodInfoPtr_asfloat_Public_Static_float2_uint2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663325);
			math.NativeMethodInfoPtr_asfloat_Public_Static_float3_uint3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663326);
			math.NativeMethodInfoPtr_asdouble_Public_Static_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663327);
			math.NativeMethodInfoPtr_asdouble_Public_Static_Double_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663328);
			math.NativeMethodInfoPtr_isinf_Public_Static_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663329);
			math.NativeMethodInfoPtr_min_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663330);
			math.NativeMethodInfoPtr_min_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663331);
			math.NativeMethodInfoPtr_min_Public_Static_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663332);
			math.NativeMethodInfoPtr_min_Public_Static_float3_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663333);
			math.NativeMethodInfoPtr_min_Public_Static_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663334);
			math.NativeMethodInfoPtr_min_Public_Static_double2_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663335);
			math.NativeMethodInfoPtr_max_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663336);
			math.NativeMethodInfoPtr_max_Public_Static_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663337);
			math.NativeMethodInfoPtr_max_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663338);
			math.NativeMethodInfoPtr_max_Public_Static_float2_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663339);
			math.NativeMethodInfoPtr_max_Public_Static_float3_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663340);
			math.NativeMethodInfoPtr_lerp_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663341);
			math.NativeMethodInfoPtr_clamp_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663342);
			math.NativeMethodInfoPtr_clamp_Public_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663343);
			math.NativeMethodInfoPtr_abs_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663344);
			math.NativeMethodInfoPtr_abs_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663345);
			math.NativeMethodInfoPtr_abs_Public_Static_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663346);
			math.NativeMethodInfoPtr_abs_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663347);
			math.NativeMethodInfoPtr_dot_Public_Static_Single_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663348);
			math.NativeMethodInfoPtr_dot_Public_Static_Single_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663349);
			math.NativeMethodInfoPtr_dot_Public_Static_Single_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663350);
			math.NativeMethodInfoPtr_dot_Public_Static_Double_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663351);
			math.NativeMethodInfoPtr_tan_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663352);
			math.NativeMethodInfoPtr_cos_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663353);
			math.NativeMethodInfoPtr_cos_Public_Static_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663354);
			math.NativeMethodInfoPtr_sin_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663355);
			math.NativeMethodInfoPtr_sin_Public_Static_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663356);
			math.NativeMethodInfoPtr_pow_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663357);
			math.NativeMethodInfoPtr_sqrt_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663358);
			math.NativeMethodInfoPtr_sqrt_Public_Static_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663359);
			math.NativeMethodInfoPtr_rsqrt_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663360);
			math.NativeMethodInfoPtr_normalize_Public_Static_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663361);
			math.NativeMethodInfoPtr_length_Public_Static_Single_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663362);
			math.NativeMethodInfoPtr_length_Public_Static_Single_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663363);
			math.NativeMethodInfoPtr_length_Public_Static_Single_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663364);
			math.NativeMethodInfoPtr_length_Public_Static_Double_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663365);
			math.NativeMethodInfoPtr_lengthsq_Public_Static_Single_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663366);
			math.NativeMethodInfoPtr_lengthsq_Public_Static_Single_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663367);
			math.NativeMethodInfoPtr_distance_Public_Static_Single_float2_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663368);
			math.NativeMethodInfoPtr_distance_Public_Static_Double_double2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663369);
			math.NativeMethodInfoPtr_distancesq_Public_Static_Single_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663370);
			math.NativeMethodInfoPtr_distancesq_Public_Static_Single_float4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663371);
			math.NativeMethodInfoPtr_cross_Public_Static_float3_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663372);
			math.NativeMethodInfoPtr_any_Public_Static_Boolean_float2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663373);
			math.NativeMethodInfoPtr_select_Public_Static_UInt32_UInt32_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663374);
			math.NativeMethodInfoPtr_sincos_Public_Static_Void_float3_byref_float3_byref_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663375);
			math.NativeMethodInfoPtr_radians_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663376);
			math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663377);
			math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663378);
			math.NativeMethodInfoPtr_csum_Public_Static_UInt32_uint4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663379);
			math.NativeMethodInfoPtr_f16tof32_Public_Static_Single_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663380);
			math.NativeMethodInfoPtr_fold_to_uint_Internal_Static_UInt32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663381);
			math.NativeMethodInfoPtr_fold_to_uint_Internal_Static_uint2_double2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663382);
			math.NativeMethodInfoPtr_float3x3_Public_Static_float3x3_quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663383);
			math.NativeMethodInfoPtr_mul_Public_Static_float4_float4x4_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663384);
			math.NativeMethodInfoPtr_mul_Public_Static_float4x4_float4x4_float4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663385);
			math.NativeMethodInfoPtr_quaternion_Public_Static_quaternion_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663386);
			math.NativeMethodInfoPtr_mul_Public_Static_quaternion_quaternion_quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663387);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663388);
			math.NativeMethodInfoPtr_uint2_Public_Static_uint2_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663389);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663390);
			math.NativeMethodInfoPtr_uint3_Public_Static_uint3_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663391);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663392);
			math.NativeMethodInfoPtr_uint4_Public_Static_uint4_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663393);
			math.NativeMethodInfoPtr_hash_Public_Static_UInt32_uint4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<math>.NativeClassPtr, 100663394);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004C5C File Offset: 0x00002E5C
		public math(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_double2_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_float2_Public_Static_float2_Single_Single_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_float2_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_float3_Public_Static_float3_Single_Single_Single_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_float3_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_float3x3_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_float4_Public_Static_float4_Single_Single_Single_Single_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_float4_Public_Static_float4_float3_Single_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_float4_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_float4x4_Public_Static_float4x4_float4_float4_float4_float4_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_float4x4_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_int2_Public_Static_int2_Int32_Int32_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_int2_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_int3_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_int4_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_asint_Public_Static_Int32_Single_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint2_int2_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint3_int3_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint4_int4_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_UInt32_Single_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint2_float2_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint3_float3_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_asuint_Public_Static_uint4_float4_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_aslong_Public_Static_Int64_Double_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_asulong_Public_Static_UInt64_Double_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_asfloat_Public_Static_Single_Int32_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_asfloat_Public_Static_Single_UInt32_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_asfloat_Public_Static_float2_uint2_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_asfloat_Public_Static_float3_uint3_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_asdouble_Public_Static_Double_Int64_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_asdouble_Public_Static_Double_UInt64_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_isinf_Public_Static_Boolean_Double_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_Single_Single_Single_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_float2_float2_float2_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_float3_float3_float3_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_Double_Double_Double_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_min_Public_Static_double2_double2_double2_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_max_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_max_Public_Static_UInt32_UInt32_UInt32_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_max_Public_Static_Single_Single_Single_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_max_Public_Static_float2_float2_float2_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_max_Public_Static_float3_float3_float3_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_lerp_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_clamp_Public_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_clamp_Public_Static_Single_Single_Single_Single_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_abs_Public_Static_Int32_Int32_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_abs_Public_Static_Single_Single_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_abs_Public_Static_float2_float2_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_abs_Public_Static_Double_Double_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_dot_Public_Static_Single_float2_float2_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_dot_Public_Static_Single_float3_float3_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_dot_Public_Static_Single_float4_float4_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_dot_Public_Static_Double_double2_double2_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_tan_Public_Static_Single_Single_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_cos_Public_Static_Single_Single_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_cos_Public_Static_float3_float3_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_sin_Public_Static_Single_Single_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_sin_Public_Static_float3_float3_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_pow_Public_Static_Single_Single_Single_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_sqrt_Public_Static_Single_Single_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_sqrt_Public_Static_Double_Double_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_rsqrt_Public_Static_Single_Single_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_normalize_Public_Static_float3_float3_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_length_Public_Static_Single_float2_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_length_Public_Static_Single_float3_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_length_Public_Static_Single_float4_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_length_Public_Static_Double_double2_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_lengthsq_Public_Static_Single_float3_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_lengthsq_Public_Static_Single_float4_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_distance_Public_Static_Single_float2_float2_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_distance_Public_Static_Double_double2_double2_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_distancesq_Public_Static_Single_float3_float3_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_distancesq_Public_Static_Single_float4_float4_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_cross_Public_Static_float3_float3_float3_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_any_Public_Static_Boolean_float2_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_select_Public_Static_UInt32_UInt32_UInt32_Boolean_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_sincos_Public_Static_Void_float3_byref_float3_byref_float3_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_radians_Public_Static_Single_Single_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_csum_Public_Static_UInt32_uint2_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_csum_Public_Static_UInt32_uint3_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_csum_Public_Static_UInt32_uint4_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_f16tof32_Public_Static_Single_UInt32_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_fold_to_uint_Internal_Static_UInt32_Double_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_fold_to_uint_Internal_Static_uint2_double2_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_float3x3_Public_Static_float3x3_quaternion_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_mul_Public_Static_float4_float4x4_float4_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_mul_Public_Static_float4x4_float4x4_float4x4_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_quaternion_Public_Static_quaternion_float4_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_mul_Public_Static_quaternion_quaternion_quaternion_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_quaternion_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_uint2_Public_Static_uint2_UInt32_UInt32_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_uint2_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_uint3_Public_Static_uint3_UInt32_UInt32_UInt32_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_uint3_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_uint4_Public_Static_uint4_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_hash_Public_Static_UInt32_uint4_0;

		// Token: 0x02000004 RID: 4
		[StructLayout(2)]
		public struct IntFloatUnion
		{
			// Token: 0x06000067 RID: 103 RVA: 0x00004C68 File Offset: 0x00002E68
			// Note: this type is marked as 'beforefieldinit'.
			static IntFloatUnion()
			{
				Il2CppClassPointerStore<math.IntFloatUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<math>.NativeClassPtr, "IntFloatUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<math.IntFloatUnion>.NativeClassPtr);
				math.IntFloatUnion.NativeFieldInfoPtr_intValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<math.IntFloatUnion>.NativeClassPtr, "intValue");
				math.IntFloatUnion.NativeFieldInfoPtr_floatValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<math.IntFloatUnion>.NativeClassPtr, "floatValue");
			}

			// Token: 0x06000068 RID: 104 RVA: 0x00004CBB File Offset: 0x00002EBB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<math.IntFloatUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeFieldInfoPtr_intValue;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeFieldInfoPtr_floatValue;

			// Token: 0x04000065 RID: 101
			[FieldOffset(0)]
			public int intValue;

			// Token: 0x04000066 RID: 102
			[FieldOffset(0)]
			public float floatValue;
		}

		// Token: 0x02000005 RID: 5
		[StructLayout(2)]
		public struct LongDoubleUnion
		{
			// Token: 0x06000069 RID: 105 RVA: 0x00004CD0 File Offset: 0x00002ED0
			// Note: this type is marked as 'beforefieldinit'.
			static LongDoubleUnion()
			{
				Il2CppClassPointerStore<math.LongDoubleUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<math>.NativeClassPtr, "LongDoubleUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<math.LongDoubleUnion>.NativeClassPtr);
				math.LongDoubleUnion.NativeFieldInfoPtr_longValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<math.LongDoubleUnion>.NativeClassPtr, "longValue");
				math.LongDoubleUnion.NativeFieldInfoPtr_doubleValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<math.LongDoubleUnion>.NativeClassPtr, "doubleValue");
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00004D23 File Offset: 0x00002F23
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<math.LongDoubleUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeFieldInfoPtr_longValue;

			// Token: 0x04000068 RID: 104
			private static readonly IntPtr NativeFieldInfoPtr_doubleValue;

			// Token: 0x04000069 RID: 105
			[FieldOffset(0)]
			public long longValue;

			// Token: 0x0400006A RID: 106
			[FieldOffset(0)]
			public double doubleValue;
		}
	}
}
