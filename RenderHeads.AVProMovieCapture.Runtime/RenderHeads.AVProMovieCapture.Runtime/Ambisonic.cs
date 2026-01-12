using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000030 RID: 48
	public static class Ambisonic : global::Il2CppSystem.Object
	{
		// Token: 0x0600037D RID: 893 RVA: 0x00012054 File Offset: 0x00010254
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1052027, RefRangeEnd = 1052028, XrefRangeStart = 1052023, XrefRangeEnd = 1052027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> GetNormalisationWeights(AmbisonicNormalisation normalisation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref normalisation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetNormalisationWeights_Public_Static_Il2CppStructArray_1_Single_AmbisonicNormalisation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000120B0 File Offset: 0x000102B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1052028, RefRangeEnd = 1052031, XrefRangeStart = 1052028, XrefRangeEnd = 1052028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetCoeffCount(AmbisonicOrder order)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetCoeffCount_Public_Static_Int32_AmbisonicOrder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00012104 File Offset: 0x00010304
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1052031, RefRangeEnd = 1052035, XrefRangeStart = 1052031, XrefRangeEnd = 1052031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AmbisonicChannelOrder GetChannelOrder(AmbisonicFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetChannelOrder_Public_Static_AmbisonicChannelOrder_AmbisonicFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00012158 File Offset: 0x00010358
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1052031, RefRangeEnd = 1052035, XrefRangeStart = 1052031, XrefRangeEnd = 1052035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AmbisonicNormalisation GetNormalisation(AmbisonicFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetNormalisation_Public_Static_AmbisonicNormalisation_AmbisonicFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000121AC File Offset: 0x000103AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052035, XrefRangeEnd = 1052048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> BuildWeightsFuMa()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_BuildWeightsFuMa_Private_Static_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000121F4 File Offset: 0x000103F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1052054, RefRangeEnd = 1052057, XrefRangeStart = 1052048, XrefRangeEnd = 1052054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetN(int acn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref acn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetN_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00012248 File Offset: 0x00010448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052057, XrefRangeEnd = 1052061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetM(int acn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref acn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetM_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0001229C File Offset: 0x0001049C
		[CallerCount(0)]
		public unsafe static int Factorial(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_Factorial_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000122F0 File Offset: 0x000104F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052061, XrefRangeEnd = 1052070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetNormalisationSN3D(int acn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref acn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00012344 File Offset: 0x00010544
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1052082, RefRangeEnd = 1052085, XrefRangeStart = 1052070, XrefRangeEnd = 1052082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetNormalisationSN3D(int n, int m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000123AC File Offset: 0x000105AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052085, XrefRangeEnd = 1052091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetNormalisationN3D(int n, int m)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_GetNormalisationN3D_Private_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00012414 File Offset: 0x00010614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052091, XrefRangeEnd = 1052115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> BuildWeightsSN3D()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.NativeMethodInfoPtr_BuildWeightsSN3D_Private_Static_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001245C File Offset: 0x0001065C
		// Note: this type is marked as 'beforefieldinit'.
		static Ambisonic()
		{
			Il2CppClassPointerStore<Ambisonic>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "Ambisonic");
			Ambisonic.NativeFieldInfoPtr_MaxCoeffs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, "MaxCoeffs");
			Ambisonic.NativeFieldInfoPtr__weightsFuMa = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, "_weightsFuMa");
			Ambisonic.NativeFieldInfoPtr__weightsSN3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, "_weightsSN3D");
			Ambisonic.NativeMethodInfoPtr_GetNormalisationWeights_Public_Static_Il2CppStructArray_1_Single_AmbisonicNormalisation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663702);
			Ambisonic.NativeMethodInfoPtr_GetCoeffCount_Public_Static_Int32_AmbisonicOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663703);
			Ambisonic.NativeMethodInfoPtr_GetChannelOrder_Public_Static_AmbisonicChannelOrder_AmbisonicFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663704);
			Ambisonic.NativeMethodInfoPtr_GetNormalisation_Public_Static_AmbisonicNormalisation_AmbisonicFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663705);
			Ambisonic.NativeMethodInfoPtr_BuildWeightsFuMa_Private_Static_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663707);
			Ambisonic.NativeMethodInfoPtr_GetN_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663708);
			Ambisonic.NativeMethodInfoPtr_GetM_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663709);
			Ambisonic.NativeMethodInfoPtr_Factorial_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663710);
			Ambisonic.NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663711);
			Ambisonic.NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663712);
			Ambisonic.NativeMethodInfoPtr_GetNormalisationN3D_Private_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663713);
			Ambisonic.NativeMethodInfoPtr_BuildWeightsSN3D_Private_Static_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, 100663714);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000714F File Offset: 0x0000534F
		public Ambisonic(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600038B RID: 907 RVA: 0x000125B0 File Offset: 0x000107B0
		// (set) Token: 0x0600038C RID: 908 RVA: 0x000125CE File Offset: 0x000107CE
		public unsafe static int MaxCoeffs
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Ambisonic.NativeFieldInfoPtr_MaxCoeffs, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Ambisonic.NativeFieldInfoPtr_MaxCoeffs, (void*)(&value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000125E0 File Offset: 0x000107E0
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0001260B File Offset: 0x0001080B
		public unsafe static Il2CppStructArray<float> _weightsFuMa
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Ambisonic.NativeFieldInfoPtr__weightsFuMa, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Ambisonic.NativeFieldInfoPtr__weightsFuMa, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00012620 File Offset: 0x00010820
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0001264B File Offset: 0x0001084B
		public unsafe static Il2CppStructArray<float> _weightsSN3D
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Ambisonic.NativeFieldInfoPtr__weightsSN3D, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Ambisonic.NativeFieldInfoPtr__weightsSN3D, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeFieldInfoPtr_MaxCoeffs;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr__weightsFuMa;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeFieldInfoPtr__weightsSN3D;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalisationWeights_Public_Static_Il2CppStructArray_1_Single_AmbisonicNormalisation_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_GetCoeffCount_Public_Static_Int32_AmbisonicOrder_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_GetChannelOrder_Public_Static_AmbisonicChannelOrder_AmbisonicFormat_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalisation_Public_Static_AmbisonicNormalisation_AmbisonicFormat_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_BuildWeightsFuMa_Private_Static_Il2CppStructArray_1_Single_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_GetN_Private_Static_Int32_Int32_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_GetM_Private_Static_Int32_Int32_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_Factorial_Private_Static_Int32_Int32_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalisationSN3D_Private_Static_Single_Int32_Int32_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalisationN3D_Private_Static_Single_Int32_Int32_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_BuildWeightsSN3D_Private_Static_Il2CppStructArray_1_Single_0;

		// Token: 0x02000031 RID: 49
		[StructLayout(2)]
		public struct PolarCoord
		{
			// Token: 0x06000391 RID: 913 RVA: 0x00012660 File Offset: 0x00010860
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1052022, RefRangeEnd = 1052023, XrefRangeStart = 1052018, XrefRangeEnd = 1052022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void FromCart(Vector3 position)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref position;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ambisonic.PolarCoord.NativeMethodInfoPtr_FromCart_Public_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000392 RID: 914 RVA: 0x000126A8 File Offset: 0x000108A8
			// Note: this type is marked as 'beforefieldinit'.
			static PolarCoord()
			{
				Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Ambisonic>.NativeClassPtr, "PolarCoord");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr);
				Ambisonic.PolarCoord.NativeFieldInfoPtr_azimuth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr, "azimuth");
				Ambisonic.PolarCoord.NativeFieldInfoPtr_elevation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr, "elevation");
				Ambisonic.PolarCoord.NativeMethodInfoPtr_FromCart_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr, 100663715);
			}

			// Token: 0x06000393 RID: 915 RVA: 0x0001270F File Offset: 0x0001090F
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Ambisonic.PolarCoord>.NativeClassPtr, ref this));
			}

			// Token: 0x040002B6 RID: 694
			private static readonly IntPtr NativeFieldInfoPtr_azimuth;

			// Token: 0x040002B7 RID: 695
			private static readonly IntPtr NativeFieldInfoPtr_elevation;

			// Token: 0x040002B8 RID: 696
			private static readonly IntPtr NativeMethodInfoPtr_FromCart_Public_Void_Vector3_0;

			// Token: 0x040002B9 RID: 697
			[FieldOffset(0)]
			public float azimuth;

			// Token: 0x040002BA RID: 698
			[FieldOffset(4)]
			public float elevation;
		}
	}
}
