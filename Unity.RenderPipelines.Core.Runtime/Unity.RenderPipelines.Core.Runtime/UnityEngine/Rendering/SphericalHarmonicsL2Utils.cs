using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000101 RID: 257
	public class SphericalHarmonicsL2Utils : Object
	{
		// Token: 0x06000BF7 RID: 3063 RVA: 0x00038F10 File Offset: 0x00037110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931295, XrefRangeEnd = 931304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetL1(SphericalHarmonicsL2 sh, out Vector3 L1_R, out Vector3 L1_G, out Vector3 L1_B)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L1_R;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L1_G;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L1_B;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetL1_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00038F94 File Offset: 0x00037194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931304, XrefRangeEnd = 931319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetL2(SphericalHarmonicsL2 sh, out Vector3 L2_0, out Vector3 L2_1, out Vector3 L2_2, out Vector3 L2_3, out Vector3 L2_4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L2_0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L2_1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L2_2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L2_3;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &L2_4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetL2_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00039040 File Offset: 0x00037240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931319, XrefRangeEnd = 931322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetL0(ref SphericalHarmonicsL2 sh, Vector3 L0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL0_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0003909C File Offset: 0x0003729C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931322, XrefRangeEnd = 931325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetL1R(ref SphericalHarmonicsL2 sh, Vector3 L1_R)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_R;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1R_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000390F8 File Offset: 0x000372F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931325, XrefRangeEnd = 931328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetL1G(ref SphericalHarmonicsL2 sh, Vector3 L1_G)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_G;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1G_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00039154 File Offset: 0x00037354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931328, XrefRangeEnd = 931331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetL1B(ref SphericalHarmonicsL2 sh, Vector3 L1_B)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_B;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1B_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000391B0 File Offset: 0x000373B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931331, XrefRangeEnd = 931340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetL1(ref SphericalHarmonicsL2 sh, Vector3 L1_R, Vector3 L1_G, Vector3 L1_B)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_R;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_G;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref L1_B;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x00039230 File Offset: 0x00037430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931340, XrefRangeEnd = 931343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCoefficient(ref SphericalHarmonicsL2 sh, int index, Vector3 coefficient)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref coefficient;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetCoefficient_Public_Static_Void_byref_SphericalHarmonicsL2_Int32_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0003929C File Offset: 0x0003749C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931343, XrefRangeEnd = 931346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetCoefficient(SphericalHarmonicsL2 sh, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sh;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetCoefficient_Public_Static_Vector3_SphericalHarmonicsL2_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x00039304 File Offset: 0x00037504
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SphericalHarmonicsL2Utils()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SphericalHarmonicsL2Utils.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x00039350 File Offset: 0x00037550
		// Note: this type is marked as 'beforefieldinit'.
		static SphericalHarmonicsL2Utils()
		{
			Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "SphericalHarmonicsL2Utils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetL1_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664525);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetL2_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664526);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL0_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664527);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1R_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664528);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1G_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664529);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1B_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664530);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetL1_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664531);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_SetCoefficient_Public_Static_Void_byref_SphericalHarmonicsL2_Int32_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664532);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr_GetCoefficient_Public_Static_Vector3_SphericalHarmonicsL2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664533);
			SphericalHarmonicsL2Utils.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SphericalHarmonicsL2Utils>.NativeClassPtr, 100664534);
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public SphericalHarmonicsL2Utils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_GetL1_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_GetL2_Public_Static_Void_SphericalHarmonicsL2_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_byref_Vector3_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_SetL0_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_SetL1R_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_SetL1G_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_SetL1B_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_SetL1_Public_Static_Void_byref_SphericalHarmonicsL2_Vector3_Vector3_Vector3_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_SetCoefficient_Public_Static_Void_byref_SphericalHarmonicsL2_Int32_Vector3_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_GetCoefficient_Public_Static_Vector3_SphericalHarmonicsL2_Int32_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
