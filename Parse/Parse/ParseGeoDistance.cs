using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse
{
	// Token: 0x02000036 RID: 54
	[StructLayout(2)]
	public struct ParseGeoDistance
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x0000B148 File Offset: 0x00009348
		[CallerCount(0)]
		public unsafe ParseGeoDistance(double radians)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref radians;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr__ctor_Public_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0000B190 File Offset: 0x00009390
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x0000B1D4 File Offset: 0x000093D4
		public unsafe double Radians
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_get_Radians_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_set_Radians_Private_set_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001BA RID: 442 RVA: 0x0000B21C File Offset: 0x0000941C
		public unsafe double Miles
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_get_Miles_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B260 File Offset: 0x00009460
		public unsafe double Kilometers
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_get_Kilometers_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000B2A4 File Offset: 0x000094A4
		[CallerCount(0)]
		public unsafe static ParseGeoDistance FromMiles(double miles)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref miles;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_FromMiles_Public_Static_ParseGeoDistance_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000B2F8 File Offset: 0x000094F8
		[CallerCount(0)]
		public unsafe static ParseGeoDistance FromKilometers(double kilometers)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kilometers;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_FromKilometers_Public_Static_ParseGeoDistance_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B34C File Offset: 0x0000954C
		[CallerCount(0)]
		public unsafe static ParseGeoDistance FromRadians(double radians)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref radians;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoDistance.NativeMethodInfoPtr_FromRadians_Public_Static_ParseGeoDistance_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B3A0 File Offset: 0x000095A0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseGeoDistance()
		{
			Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseGeoDistance");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr);
			ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusKilometers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, "EarthMeanRadiusKilometers");
			ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusMiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, "EarthMeanRadiusMiles");
			ParseGeoDistance.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, "<Radians>k__BackingField");
			ParseGeoDistance.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663510);
			ParseGeoDistance.NativeMethodInfoPtr_get_Radians_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663511);
			ParseGeoDistance.NativeMethodInfoPtr_set_Radians_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663512);
			ParseGeoDistance.NativeMethodInfoPtr_get_Miles_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663513);
			ParseGeoDistance.NativeMethodInfoPtr_get_Kilometers_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663514);
			ParseGeoDistance.NativeMethodInfoPtr_FromMiles_Public_Static_ParseGeoDistance_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663515);
			ParseGeoDistance.NativeMethodInfoPtr_FromKilometers_Public_Static_ParseGeoDistance_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663516);
			ParseGeoDistance.NativeMethodInfoPtr_FromRadians_Public_Static_ParseGeoDistance_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, 100663517);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B4AC File Offset: 0x000096AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseGeoDistance>.NativeClassPtr, ref this));
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000B4C0 File Offset: 0x000096C0
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000B4DE File Offset: 0x000096DE
		public unsafe static double EarthMeanRadiusKilometers
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusKilometers, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusKilometers, (void*)(&value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000B4F0 File Offset: 0x000096F0
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000B50E File Offset: 0x0000970E
		public unsafe static double EarthMeanRadiusMiles
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusMiles, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseGeoDistance.NativeFieldInfoPtr_EarthMeanRadiusMiles, (void*)(&value));
			}
		}

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_EarthMeanRadiusKilometers;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_EarthMeanRadiusMiles;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_get_Radians_Public_get_Double_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_set_Radians_Private_set_Void_Double_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_get_Miles_Public_get_Double_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_get_Kilometers_Public_get_Double_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_FromMiles_Public_Static_ParseGeoDistance_Double_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr_FromKilometers_Public_Static_ParseGeoDistance_Double_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr_FromRadians_Public_Static_ParseGeoDistance_Double_0;

		// Token: 0x0400015E RID: 350
		[FieldOffset(0)]
		public double field_Private_Double_0;
	}
}
