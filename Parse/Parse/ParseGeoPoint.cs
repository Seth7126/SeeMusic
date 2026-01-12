using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse
{
	// Token: 0x02000037 RID: 55
	[StructLayout(2)]
	public struct ParseGeoPoint
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x0000B520 File Offset: 0x00009720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1009526, RefRangeEnd = 1009527, XrefRangeStart = 1009524, XrefRangeEnd = 1009526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseGeoPoint(double latitude, double longitude)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref latitude;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref longitude;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000B578 File Offset: 0x00009778
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000B5BC File Offset: 0x000097BC
		public unsafe double Latitude
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_get_Latitude_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1009527, RefRangeEnd = 1009528, XrefRangeStart = 1009527, XrefRangeEnd = 1009527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_set_Latitude_Public_set_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000B604 File Offset: 0x00009804
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000B648 File Offset: 0x00009848
		public unsafe double Longitude
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_get_Longitude_Public_get_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1009528, RefRangeEnd = 1009529, XrefRangeStart = 1009528, XrefRangeEnd = 1009528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_set_Longitude_Public_set_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000B690 File Offset: 0x00009890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009529, XrefRangeEnd = 1009540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseGeoDistance DistanceTo(ParseGeoPoint point)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_DistanceTo_Public_ParseGeoDistance_ParseGeoPoint_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000B6E4 File Offset: 0x000098E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1009540, XrefRangeEnd = 1009566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, Object> Parse_Common_Internal_IJsonConvertible_ToJSON()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseGeoPoint.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000B72C File Offset: 0x0000992C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseGeoPoint()
		{
			Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseGeoPoint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr);
			ParseGeoPoint.NativeFieldInfoPtr_latitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, "latitude");
			ParseGeoPoint.NativeFieldInfoPtr_longitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, "longitude");
			ParseGeoPoint.NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663518);
			ParseGeoPoint.NativeMethodInfoPtr_get_Latitude_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663519);
			ParseGeoPoint.NativeMethodInfoPtr_set_Latitude_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663520);
			ParseGeoPoint.NativeMethodInfoPtr_get_Longitude_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663521);
			ParseGeoPoint.NativeMethodInfoPtr_set_Longitude_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663522);
			ParseGeoPoint.NativeMethodInfoPtr_DistanceTo_Public_ParseGeoDistance_ParseGeoPoint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663523);
			ParseGeoPoint.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, 100663524);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000B810 File Offset: 0x00009A10
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ParseGeoPoint>.NativeClassPtr, ref this));
		}

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_latitude;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_longitude;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_Double_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_get_Latitude_Public_get_Double_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_set_Latitude_Public_set_Void_Double_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_get_Longitude_Public_get_Double_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_set_Longitude_Public_set_Void_Double_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_DistanceTo_Public_ParseGeoDistance_ParseGeoPoint_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0;

		// Token: 0x04000168 RID: 360
		[FieldOffset(0)]
		public double latitude;

		// Token: 0x04000169 RID: 361
		[FieldOffset(8)]
		public double longitude;
	}
}
