using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000218 RID: 536
	public class XmlSchemaFacet : XmlSchemaAnnotated
	{
		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06002A21 RID: 10785 RVA: 0x000E2834 File Offset: 0x000E0A34
		// (set) Token: 0x06002A22 RID: 10786 RVA: 0x000E2880 File Offset: 0x000E0A80
		public unsafe string Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFacet.NativeMethodInfoPtr_get_Value_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFacet.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06002A23 RID: 10787 RVA: 0x000E28DC File Offset: 0x000E0ADC
		// (set) Token: 0x06002A24 RID: 10788 RVA: 0x000E2938 File Offset: 0x000E0B38
		public unsafe virtual bool IsFixed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaFacet.NativeMethodInfoPtr_get_IsFixed_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 545128, XrefRangeEnd = 545132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaFacet.NativeMethodInfoPtr_set_IsFixed_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x000E2998 File Offset: 0x000E0B98
		// (set) Token: 0x06002A26 RID: 10790 RVA: 0x000E29E8 File Offset: 0x000E0BE8
		public unsafe FacetType FacetType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFacet.NativeMethodInfoPtr_get_FacetType_Internal_get_FacetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFacet.NativeMethodInfoPtr_set_FacetType_Internal_set_Void_FacetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000E2A3C File Offset: 0x000E0C3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaFacet()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaFacet.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x000E2A88 File Offset: 0x000E0C88
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaFacet()
		{
			Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaFacet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr);
			XmlSchemaFacet.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, "value");
			XmlSchemaFacet.NativeFieldInfoPtr_isFixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, "isFixed");
			XmlSchemaFacet.NativeFieldInfoPtr_facetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, "facetType");
			XmlSchemaFacet.NativeMethodInfoPtr_get_Value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668847);
			XmlSchemaFacet.NativeMethodInfoPtr_set_Value_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668848);
			XmlSchemaFacet.NativeMethodInfoPtr_get_IsFixed_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668849);
			XmlSchemaFacet.NativeMethodInfoPtr_set_IsFixed_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668850);
			XmlSchemaFacet.NativeMethodInfoPtr_get_FacetType_Internal_get_FacetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668851);
			XmlSchemaFacet.NativeMethodInfoPtr_set_FacetType_Internal_set_Void_FacetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668852);
			XmlSchemaFacet.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaFacet>.NativeClassPtr, 100668853);
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000D7E10 File Offset: 0x000D6010
		public XmlSchemaFacet(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x000E2B80 File Offset: 0x000E0D80
		// (set) Token: 0x06002A2B RID: 10795 RVA: 0x000E2BA9 File Offset: 0x000E0DA9
		public unsafe string value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06002A2C RID: 10796 RVA: 0x000E2BD0 File Offset: 0x000E0DD0
		// (set) Token: 0x06002A2D RID: 10797 RVA: 0x000E2BF8 File Offset: 0x000E0DF8
		public unsafe bool isFixed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_isFixed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_isFixed)) = value;
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06002A2E RID: 10798 RVA: 0x000E2C1C File Offset: 0x000E0E1C
		// (set) Token: 0x06002A2F RID: 10799 RVA: 0x000E2C44 File Offset: 0x000E0E44
		public unsafe FacetType facetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_facetType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaFacet.NativeFieldInfoPtr_facetType)) = value;
			}
		}

		// Token: 0x04002103 RID: 8451
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x04002104 RID: 8452
		private static readonly IntPtr NativeFieldInfoPtr_isFixed;

		// Token: 0x04002105 RID: 8453
		private static readonly IntPtr NativeFieldInfoPtr_facetType;

		// Token: 0x04002106 RID: 8454
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_String_0;

		// Token: 0x04002107 RID: 8455
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_String_0;

		// Token: 0x04002108 RID: 8456
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFixed_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04002109 RID: 8457
		private static readonly IntPtr NativeMethodInfoPtr_set_IsFixed_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x0400210A RID: 8458
		private static readonly IntPtr NativeMethodInfoPtr_get_FacetType_Internal_get_FacetType_0;

		// Token: 0x0400210B RID: 8459
		private static readonly IntPtr NativeMethodInfoPtr_set_FacetType_Internal_set_Void_FacetType_0;

		// Token: 0x0400210C RID: 8460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
