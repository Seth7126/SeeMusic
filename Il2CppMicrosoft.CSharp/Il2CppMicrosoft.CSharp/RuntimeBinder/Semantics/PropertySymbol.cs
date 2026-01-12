using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000087 RID: 135
	public class PropertySymbol : MethodOrPropertySymbol
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00028B48 File Offset: 0x00026D48
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00028BA0 File Offset: 0x00026DA0
		public unsafe MethodSymbol GetterMethod
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_get_GetterMethod_Public_get_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_set_GetterMethod_Public_set_Void_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00028BFC File Offset: 0x00026DFC
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00028C54 File Offset: 0x00026E54
		public unsafe MethodSymbol SetterMethod
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_get_SetterMethod_Public_get_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_set_SetterMethod_Public_set_Void_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00028CB0 File Offset: 0x00026EB0
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00028D08 File Offset: 0x00026F08
		public unsafe PropertyInfo AssociatedPropertyInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_get_AssociatedPropertyInfo_Public_get_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_set_AssociatedPropertyInfo_Public_set_Void_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00028D64 File Offset: 0x00026F64
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00028DB4 File Offset: 0x00026FB4
		public unsafe bool Bogus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_get_Bogus_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr_set_Bogus_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00028E08 File Offset: 0x00027008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertySymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertySymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00028E54 File Offset: 0x00027054
		// Note: this type is marked as 'beforefieldinit'.
		static PropertySymbol()
		{
			Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PropertySymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr);
			PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, "<GetterMethod>k__BackingField");
			PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, "<SetterMethod>k__BackingField");
			PropertySymbol.NativeFieldInfoPtr_field_Private_PropertyInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, "<AssociatedPropertyInfo>k__BackingField");
			PropertySymbol.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, "<Bogus>k__BackingField");
			PropertySymbol.NativeMethodInfoPtr_get_GetterMethod_Public_get_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664202);
			PropertySymbol.NativeMethodInfoPtr_set_GetterMethod_Public_set_Void_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664203);
			PropertySymbol.NativeMethodInfoPtr_get_SetterMethod_Public_get_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664204);
			PropertySymbol.NativeMethodInfoPtr_set_SetterMethod_Public_set_Void_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664205);
			PropertySymbol.NativeMethodInfoPtr_get_AssociatedPropertyInfo_Public_get_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664206);
			PropertySymbol.NativeMethodInfoPtr_set_AssociatedPropertyInfo_Public_set_Void_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664207);
			PropertySymbol.NativeMethodInfoPtr_get_Bogus_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664208);
			PropertySymbol.NativeMethodInfoPtr_set_Bogus_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664209);
			PropertySymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertySymbol>.NativeClassPtr, 100664210);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0002849C File Offset: 0x0002669C
		public PropertySymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00028F88 File Offset: 0x00027188
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00028FBC File Offset: 0x000271BC
		public unsafe MethodSymbol field_Private_MethodSymbol_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00028FE4 File Offset: 0x000271E4
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x00029018 File Offset: 0x00027218
		public unsafe MethodSymbol field_Private_MethodSymbol_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_MethodSymbol_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00029040 File Offset: 0x00027240
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00029074 File Offset: 0x00027274
		public unsafe PropertyInfo field_Private_PropertyInfo_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_PropertyInfo_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_PropertyInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0002909C File Offset: 0x0002729C
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x000290C4 File Offset: 0x000272C4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertySymbol.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodSymbol_0;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethodSymbol_1;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PropertyInfo_0;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeMethodInfoPtr_get_GetterMethod_Public_get_MethodSymbol_0;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeMethodInfoPtr_set_GetterMethod_Public_set_Void_MethodSymbol_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeMethodInfoPtr_get_SetterMethod_Public_get_MethodSymbol_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_set_SetterMethod_Public_set_Void_MethodSymbol_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedPropertyInfo_Public_get_PropertyInfo_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_set_AssociatedPropertyInfo_Public_set_Void_PropertyInfo_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_get_Bogus_Public_get_Boolean_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_set_Bogus_Public_set_Void_Boolean_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
