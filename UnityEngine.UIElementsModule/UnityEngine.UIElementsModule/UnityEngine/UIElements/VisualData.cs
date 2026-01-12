using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000297 RID: 663
	public sealed class VisualData : ValueType
	{
		// Token: 0x060023FE RID: 9214 RVA: 0x000AABC0 File Offset: 0x000A8DC0
		[CallerCount(0)]
		public unsafe VisualData Copy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_VisualData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new VisualData(intPtr);
		}

		// Token: 0x060023FF RID: 9215 RVA: 0x000AAC10 File Offset: 0x000A8E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661626, XrefRangeEnd = 661627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ref VisualData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_VisualData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002400 RID: 9216 RVA: 0x000AAC70 File Offset: 0x000A8E70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661629, RefRangeEnd = 661630, XrefRangeStart = 661627, XrefRangeEnd = 661629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(VisualData lhs, VisualData rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_VisualData_VisualData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000AACEC File Offset: 0x000A8EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661631, RefRangeEnd = 661632, XrefRangeStart = 661630, XrefRangeEnd = 661631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(VisualData other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualData_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000AAD60 File Offset: 0x000A8F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661632, XrefRangeEnd = 661636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x000AADCC File Offset: 0x000A8FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661636, XrefRangeEnd = 661647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x000AAE24 File Offset: 0x000A9024
		// Note: this type is marked as 'beforefieldinit'.
		static VisualData()
		{
			Il2CppClassPointerStore<VisualData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualData>.NativeClassPtr);
			VisualData.NativeFieldInfoPtr_backgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "backgroundColor");
			VisualData.NativeFieldInfoPtr_backgroundImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "backgroundImage");
			VisualData.NativeFieldInfoPtr_borderBottomColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderBottomColor");
			VisualData.NativeFieldInfoPtr_borderBottomLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderBottomLeftRadius");
			VisualData.NativeFieldInfoPtr_borderBottomRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderBottomRightRadius");
			VisualData.NativeFieldInfoPtr_borderLeftColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderLeftColor");
			VisualData.NativeFieldInfoPtr_borderRightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderRightColor");
			VisualData.NativeFieldInfoPtr_borderTopColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderTopColor");
			VisualData.NativeFieldInfoPtr_borderTopLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderTopLeftRadius");
			VisualData.NativeFieldInfoPtr_borderTopRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "borderTopRightRadius");
			VisualData.NativeFieldInfoPtr_opacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "opacity");
			VisualData.NativeFieldInfoPtr_overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualData>.NativeClassPtr, "overflow");
			VisualData.NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_VisualData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667568);
			VisualData.NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_VisualData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667569);
			VisualData.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_VisualData_VisualData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667570);
			VisualData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667571);
			VisualData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667572);
			VisualData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualData>.NativeClassPtr, 100667573);
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0000679C File Offset: 0x0000499C
		public VisualData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x000AAFBC File Offset: 0x000A91BC
		public VisualData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualData>.NativeClassPtr))
		{
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x000AAFD0 File Offset: 0x000A91D0
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x000AAFF8 File Offset: 0x000A91F8
		public unsafe Color backgroundColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_backgroundColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_backgroundColor)) = value;
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x000AB01C File Offset: 0x000A921C
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x000AB04E File Offset: 0x000A924E
		public Background backgroundImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_backgroundImage);
				return new Background(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Background>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_backgroundImage), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Background>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x000AB084 File Offset: 0x000A9284
		// (set) Token: 0x0600240C RID: 9228 RVA: 0x000AB0AC File Offset: 0x000A92AC
		public unsafe Color borderBottomColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomColor)) = value;
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x000AB0D0 File Offset: 0x000A92D0
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x000AB0F8 File Offset: 0x000A92F8
		public unsafe Length borderBottomLeftRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomLeftRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomLeftRadius)) = value;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x000AB11C File Offset: 0x000A931C
		// (set) Token: 0x06002410 RID: 9232 RVA: 0x000AB144 File Offset: 0x000A9344
		public unsafe Length borderBottomRightRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomRightRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderBottomRightRadius)) = value;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x000AB168 File Offset: 0x000A9368
		// (set) Token: 0x06002412 RID: 9234 RVA: 0x000AB190 File Offset: 0x000A9390
		public unsafe Color borderLeftColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderLeftColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderLeftColor)) = value;
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x000AB1B4 File Offset: 0x000A93B4
		// (set) Token: 0x06002414 RID: 9236 RVA: 0x000AB1DC File Offset: 0x000A93DC
		public unsafe Color borderRightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderRightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderRightColor)) = value;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x000AB200 File Offset: 0x000A9400
		// (set) Token: 0x06002416 RID: 9238 RVA: 0x000AB228 File Offset: 0x000A9428
		public unsafe Color borderTopColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopColor)) = value;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000AB24C File Offset: 0x000A944C
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x000AB274 File Offset: 0x000A9474
		public unsafe Length borderTopLeftRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopLeftRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopLeftRadius)) = value;
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000AB298 File Offset: 0x000A9498
		// (set) Token: 0x0600241A RID: 9242 RVA: 0x000AB2C0 File Offset: 0x000A94C0
		public unsafe Length borderTopRightRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopRightRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_borderTopRightRadius)) = value;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x000AB2E4 File Offset: 0x000A94E4
		// (set) Token: 0x0600241C RID: 9244 RVA: 0x000AB30C File Offset: 0x000A950C
		public unsafe float opacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_opacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_opacity)) = value;
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x000AB330 File Offset: 0x000A9530
		// (set) Token: 0x0600241E RID: 9246 RVA: 0x000AB358 File Offset: 0x000A9558
		public unsafe OverflowInternal overflow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_overflow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualData.NativeFieldInfoPtr_overflow)) = value;
			}
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x000AB37C File Offset: 0x000A957C
		public static bool operator !=(VisualData lhs, VisualData rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04001955 RID: 6485
		private static readonly IntPtr NativeFieldInfoPtr_backgroundColor;

		// Token: 0x04001956 RID: 6486
		private static readonly IntPtr NativeFieldInfoPtr_backgroundImage;

		// Token: 0x04001957 RID: 6487
		private static readonly IntPtr NativeFieldInfoPtr_borderBottomColor;

		// Token: 0x04001958 RID: 6488
		private static readonly IntPtr NativeFieldInfoPtr_borderBottomLeftRadius;

		// Token: 0x04001959 RID: 6489
		private static readonly IntPtr NativeFieldInfoPtr_borderBottomRightRadius;

		// Token: 0x0400195A RID: 6490
		private static readonly IntPtr NativeFieldInfoPtr_borderLeftColor;

		// Token: 0x0400195B RID: 6491
		private static readonly IntPtr NativeFieldInfoPtr_borderRightColor;

		// Token: 0x0400195C RID: 6492
		private static readonly IntPtr NativeFieldInfoPtr_borderTopColor;

		// Token: 0x0400195D RID: 6493
		private static readonly IntPtr NativeFieldInfoPtr_borderTopLeftRadius;

		// Token: 0x0400195E RID: 6494
		private static readonly IntPtr NativeFieldInfoPtr_borderTopRightRadius;

		// Token: 0x0400195F RID: 6495
		private static readonly IntPtr NativeFieldInfoPtr_opacity;

		// Token: 0x04001960 RID: 6496
		private static readonly IntPtr NativeFieldInfoPtr_overflow;

		// Token: 0x04001961 RID: 6497
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Virtual_Final_New_VisualData_0;

		// Token: 0x04001962 RID: 6498
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Virtual_Final_New_Void_byref_VisualData_0;

		// Token: 0x04001963 RID: 6499
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_VisualData_VisualData_0;

		// Token: 0x04001964 RID: 6500
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisualData_0;

		// Token: 0x04001965 RID: 6501
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001966 RID: 6502
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
