using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace MakeIt.Random
{
	// Token: 0x02000065 RID: 101
	public static class RandomGeometry : global::Il2CppSystem.Object
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00017A88 File Offset: 0x00015C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979333, XrefRangeEnd = 979337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 UnitVector2(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector2_Public_Static_Vector2_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00017AE0 File Offset: 0x00015CE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 979353, RefRangeEnd = 979356, XrefRangeStart = 979337, XrefRangeEnd = 979353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnitVector2(this IRandom random, out Vector2 vec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector2_Public_Static_Void_IRandom_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00017B40 File Offset: 0x00015D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979356, XrefRangeEnd = 979360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 UnitVector3(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector3_Public_Static_Vector3_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00017B98 File Offset: 0x00015D98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 979375, RefRangeEnd = 979378, XrefRangeStart = 979360, XrefRangeEnd = 979375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnitVector3(this IRandom random, out Vector3 vec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector3_Public_Static_Void_IRandom_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00017BF8 File Offset: 0x00015DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979378, XrefRangeEnd = 979382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 UnitVector4(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector4_Public_Static_Vector4_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00017C50 File Offset: 0x00015E50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 979411, RefRangeEnd = 979413, XrefRangeStart = 979382, XrefRangeEnd = 979411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnitVector4(this IRandom random, out Vector4 vec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_UnitVector4_Public_Static_Void_IRandom_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00017CB0 File Offset: 0x00015EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979413, XrefRangeEnd = 979420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ScaledVector2(this IRandom random, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_ScaledVector2_Public_Static_Vector2_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00017D1C File Offset: 0x00015F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979420, XrefRangeEnd = 979427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 ScaledVector3(this IRandom random, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_ScaledVector3_Public_Static_Vector3_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00017D88 File Offset: 0x00015F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979427, XrefRangeEnd = 979434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 ScaledVector4(this IRandom random, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_ScaledVector4_Public_Static_Vector4_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00017DF4 File Offset: 0x00015FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979434, XrefRangeEnd = 979438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinCircle(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00017E4C File Offset: 0x0001604C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 979442, RefRangeEnd = 979444, XrefRangeStart = 979438, XrefRangeEnd = 979442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PointWithinCircle(this IRandom random, out Vector2 vec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Void_IRandom_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00017EAC File Offset: 0x000160AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979444, XrefRangeEnd = 979451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinCircle(this IRandom random, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00017F18 File Offset: 0x00016118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979451, XrefRangeEnd = 979461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinCircularShell(this IRandom random, float innerRadius, float outerRadius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref innerRadius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outerRadius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCircularShell_Public_Static_Vector2_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00017F98 File Offset: 0x00016198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979461, XrefRangeEnd = 979465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinSphere(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00017FF0 File Offset: 0x000161F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 979472, RefRangeEnd = 979474, XrefRangeStart = 979465, XrefRangeEnd = 979472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PointWithinSphere(this IRandom random, out Vector3 vec)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &vec;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Void_IRandom_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00018050 File Offset: 0x00016250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979474, XrefRangeEnd = 979481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinSphere(this IRandom random, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000180BC File Offset: 0x000162BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979481, XrefRangeEnd = 979490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinSphericalShell(this IRandom random, float innerRadius, float outerRadius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref innerRadius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outerRadius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSphericalShell_Public_Static_Vector3_IRandom_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001813C File Offset: 0x0001633C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979490, XrefRangeEnd = 979499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinSquare(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00018194 File Offset: 0x00016394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979499, XrefRangeEnd = 979508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinSquare(this IRandom random, float sideLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sideLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00018200 File Offset: 0x00016400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979508, XrefRangeEnd = 979517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinRectangle(this IRandom random, Vector2 size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinRectangle_Public_Static_Vector2_IRandom_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0001826C File Offset: 0x0001646C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979517, XrefRangeEnd = 979526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinParallelogram(this IRandom random, Vector2 axis0, Vector2 axis1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000182EC File Offset: 0x000164EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979526, XrefRangeEnd = 979538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinParallelogram(this IRandom random, Vector2 root, Vector2 side0, Vector2 side1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref root;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref side0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref side1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00018380 File Offset: 0x00016580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979538, XrefRangeEnd = 979547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinParallelogram(this IRandom random, Vector3 axis0, Vector3 axis1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00018400 File Offset: 0x00016600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979547, XrefRangeEnd = 979559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinParallelogram(this IRandom random, Vector3 root, Vector3 side0, Vector3 side1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref root;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref side0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref side1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00018494 File Offset: 0x00016694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979559, XrefRangeEnd = 979571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinTriangle(this IRandom random, Vector2 axis0, Vector2 axis1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00018514 File Offset: 0x00016714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979571, XrefRangeEnd = 979586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 PointWithinTriangle(this IRandom random, Vector2 point0, Vector2 point1, Vector2 point2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000185A8 File Offset: 0x000167A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979586, XrefRangeEnd = 979598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinTriangle(this IRandom random, Vector3 axis0, Vector3 axis1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00018628 File Offset: 0x00016828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979598, XrefRangeEnd = 979613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinTriangle(this IRandom random, Vector3 point0, Vector3 point1, Vector3 point2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref point2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000186BC File Offset: 0x000168BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979613, XrefRangeEnd = 979627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinCube(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00018714 File Offset: 0x00016914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979627, XrefRangeEnd = 979641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinCube(this IRandom random, float sideLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sideLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00018780 File Offset: 0x00016980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 979655, RefRangeEnd = 979656, XrefRangeStart = 979641, XrefRangeEnd = 979655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinBox(this IRandom random, Vector3 size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000187EC File Offset: 0x000169EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979656, XrefRangeEnd = 979662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinBox(this IRandom random, Bounds box)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref box;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Bounds_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00018858 File Offset: 0x00016A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979662, XrefRangeEnd = 979676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 PointWithinRhomboid(this IRandom random, Vector3 axis0, Vector3 axis1, Vector3 axis2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_PointWithinRhomboid_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000188EC File Offset: 0x00016AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 979676, XrefRangeEnd = 979680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion Rotation(this IRandom random)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_Rotation_Public_Static_Quaternion_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00018944 File Offset: 0x00016B44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 979706, RefRangeEnd = 979707, XrefRangeStart = 979680, XrefRangeEnd = 979706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Rotation(this IRandom random, out Quaternion quat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &quat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomGeometry.NativeMethodInfoPtr_Rotation_Public_Static_Void_IRandom_byref_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000189A4 File Offset: 0x00016BA4
		// Note: this type is marked as 'beforefieldinit'.
		static RandomGeometry()
		{
			Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomGeometry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr);
			RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, "sinApprox9thOrderA");
			RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, "sinApprox9thOrderB");
			RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, "sinApprox9thOrderC");
			RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, "sinApprox9thOrderD");
			RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, "sinApprox9thOrderE");
			RandomGeometry.NativeMethodInfoPtr_UnitVector2_Public_Static_Vector2_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663821);
			RandomGeometry.NativeMethodInfoPtr_UnitVector2_Public_Static_Void_IRandom_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663822);
			RandomGeometry.NativeMethodInfoPtr_UnitVector3_Public_Static_Vector3_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663823);
			RandomGeometry.NativeMethodInfoPtr_UnitVector3_Public_Static_Void_IRandom_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663824);
			RandomGeometry.NativeMethodInfoPtr_UnitVector4_Public_Static_Vector4_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663825);
			RandomGeometry.NativeMethodInfoPtr_UnitVector4_Public_Static_Void_IRandom_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663826);
			RandomGeometry.NativeMethodInfoPtr_ScaledVector2_Public_Static_Vector2_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663827);
			RandomGeometry.NativeMethodInfoPtr_ScaledVector3_Public_Static_Vector3_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663828);
			RandomGeometry.NativeMethodInfoPtr_ScaledVector4_Public_Static_Vector4_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663829);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663830);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Void_IRandom_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663831);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663832);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCircularShell_Public_Static_Vector2_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663833);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663834);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Void_IRandom_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663835);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663836);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSphericalShell_Public_Static_Vector3_IRandom_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663837);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663838);
			RandomGeometry.NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663839);
			RandomGeometry.NativeMethodInfoPtr_PointWithinRectangle_Public_Static_Vector2_IRandom_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663840);
			RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663841);
			RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663842);
			RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663843);
			RandomGeometry.NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663844);
			RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663845);
			RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663846);
			RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663847);
			RandomGeometry.NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663848);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663849);
			RandomGeometry.NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663850);
			RandomGeometry.NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663851);
			RandomGeometry.NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663852);
			RandomGeometry.NativeMethodInfoPtr_PointWithinRhomboid_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663853);
			RandomGeometry.NativeMethodInfoPtr_Rotation_Public_Static_Quaternion_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663854);
			RandomGeometry.NativeMethodInfoPtr_Rotation_Public_Static_Void_IRandom_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomGeometry>.NativeClassPtr, 100663855);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomGeometry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00018CF4 File Offset: 0x00016EF4
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00018D12 File Offset: 0x00016F12
		public unsafe static ulong sinApprox9thOrderA
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderA, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderA, (void*)(&value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00018D24 File Offset: 0x00016F24
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00018D42 File Offset: 0x00016F42
		public unsafe static ulong sinApprox9thOrderB
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderB, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderB, (void*)(&value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00018D54 File Offset: 0x00016F54
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00018D72 File Offset: 0x00016F72
		public unsafe static ulong sinApprox9thOrderC
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderC, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderC, (void*)(&value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00018D84 File Offset: 0x00016F84
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00018DA2 File Offset: 0x00016FA2
		public unsafe static ulong sinApprox9thOrderD
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderD, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderD, (void*)(&value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00018DB4 File Offset: 0x00016FB4
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00018DD2 File Offset: 0x00016FD2
		public unsafe static ulong sinApprox9thOrderE
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderE, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomGeometry.NativeFieldInfoPtr_sinApprox9thOrderE, (void*)(&value));
			}
		}

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeFieldInfoPtr_sinApprox9thOrderA;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_sinApprox9thOrderB;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeFieldInfoPtr_sinApprox9thOrderC;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeFieldInfoPtr_sinApprox9thOrderD;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeFieldInfoPtr_sinApprox9thOrderE;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector2_Public_Static_Vector2_IRandom_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector2_Public_Static_Void_IRandom_byref_Vector2_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector3_Public_Static_Vector3_IRandom_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector3_Public_Static_Void_IRandom_byref_Vector3_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector4_Public_Static_Vector4_IRandom_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_UnitVector4_Public_Static_Void_IRandom_byref_Vector4_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_ScaledVector2_Public_Static_Vector2_IRandom_Single_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_ScaledVector3_Public_Static_Vector3_IRandom_Single_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_ScaledVector4_Public_Static_Vector4_IRandom_Single_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCircle_Public_Static_Void_IRandom_byref_Vector2_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCircle_Public_Static_Vector2_IRandom_Single_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCircularShell_Public_Static_Vector2_IRandom_Single_Single_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSphere_Public_Static_Void_IRandom_byref_Vector3_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSphere_Public_Static_Vector3_IRandom_Single_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSphericalShell_Public_Static_Vector3_IRandom_Single_Single_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinSquare_Public_Static_Vector2_IRandom_Single_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinRectangle_Public_Static_Vector2_IRandom_Vector2_0;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinParallelogram_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector2_IRandom_Vector2_Vector2_Vector2_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinTriangle_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinCube_Public_Static_Vector3_IRandom_Single_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Vector3_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinBox_Public_Static_Vector3_IRandom_Bounds_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_PointWithinRhomboid_Public_Static_Vector3_IRandom_Vector3_Vector3_Vector3_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_Rotation_Public_Static_Quaternion_IRandom_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_Rotation_Public_Static_Void_IRandom_byref_Quaternion_0;
	}
}
