using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000249 RID: 585
	public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent
	{
		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x000ED7B8 File Offset: 0x000EB9B8
		public unsafe XmlSchemaObjectCollection BaseTypes
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_BaseTypes_Public_get_XmlSchemaObjectCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06002C66 RID: 11366 RVA: 0x000ED810 File Offset: 0x000EBA10
		// (set) Token: 0x06002C67 RID: 11367 RVA: 0x000ED868 File Offset: 0x000EBA68
		public unsafe Il2CppReferenceArray<XmlQualifiedName> MemberTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_MemberTypes_Public_get_Il2CppReferenceArray_1_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlQualifiedName>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_set_MemberTypes_Public_set_Void_Il2CppReferenceArray_1_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06002C68 RID: 11368 RVA: 0x000ED8C4 File Offset: 0x000EBAC4
		public unsafe Il2CppReferenceArray<XmlSchemaSimpleType> BaseMemberTypes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_BaseMemberTypes_Public_get_Il2CppReferenceArray_1_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaSimpleType>>(intPtr3) : null;
			}
		}

		// Token: 0x06002C69 RID: 11369 RVA: 0x000ED91C File Offset: 0x000EBB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBaseMemberTypes(Il2CppReferenceArray<XmlSchemaSimpleType> baseMemberTypes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseMemberTypes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_SetBaseMemberTypes_Internal_Void_Il2CppReferenceArray_1_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000ED978 File Offset: 0x000EBB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 547827, XrefRangeEnd = 547839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override XmlSchemaObject Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaObject>(intPtr3) : null;
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000ED9DC File Offset: 0x000EBBDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547846, RefRangeEnd = 547847, XrefRangeStart = 547839, XrefRangeEnd = 547846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSimpleTypeUnion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000EDA28 File Offset: 0x000EBC28
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSimpleTypeUnion()
		{
			Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSimpleTypeUnion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr);
			XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, "baseTypes");
			XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, "memberTypes");
			XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseMemberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, "baseMemberTypes");
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_BaseTypes_Public_get_XmlSchemaObjectCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669137);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_MemberTypes_Public_get_Il2CppReferenceArray_1_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669138);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_set_MemberTypes_Public_set_Void_Il2CppReferenceArray_1_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669139);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_get_BaseMemberTypes_Public_get_Il2CppReferenceArray_1_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669140);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_SetBaseMemberTypes_Internal_Void_Il2CppReferenceArray_1_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669141);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669142);
			XmlSchemaSimpleTypeUnion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSimpleTypeUnion>.NativeClassPtr, 100669143);
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000ED21C File Offset: 0x000EB41C
		public XmlSchemaSimpleTypeUnion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000EDB20 File Offset: 0x000EBD20
		// (set) Token: 0x06002C6F RID: 11375 RVA: 0x000EDB54 File Offset: 0x000EBD54
		public unsafe XmlSchemaObjectCollection baseTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaObjectCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06002C70 RID: 11376 RVA: 0x000EDB7C File Offset: 0x000EBD7C
		// (set) Token: 0x06002C71 RID: 11377 RVA: 0x000EDBB0 File Offset: 0x000EBDB0
		public unsafe Il2CppReferenceArray<XmlQualifiedName> memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlQualifiedName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000EDBD8 File Offset: 0x000EBDD8
		// (set) Token: 0x06002C73 RID: 11379 RVA: 0x000EDC0C File Offset: 0x000EBE0C
		public unsafe Il2CppReferenceArray<XmlSchemaSimpleType> baseMemberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseMemberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlSchemaSimpleType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSimpleTypeUnion.NativeFieldInfoPtr_baseMemberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002293 RID: 8851
		private static readonly IntPtr NativeFieldInfoPtr_baseTypes;

		// Token: 0x04002294 RID: 8852
		private static readonly IntPtr NativeFieldInfoPtr_memberTypes;

		// Token: 0x04002295 RID: 8853
		private static readonly IntPtr NativeFieldInfoPtr_baseMemberTypes;

		// Token: 0x04002296 RID: 8854
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseTypes_Public_get_XmlSchemaObjectCollection_0;

		// Token: 0x04002297 RID: 8855
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberTypes_Public_get_Il2CppReferenceArray_1_XmlQualifiedName_0;

		// Token: 0x04002298 RID: 8856
		private static readonly IntPtr NativeMethodInfoPtr_set_MemberTypes_Public_set_Void_Il2CppReferenceArray_1_XmlQualifiedName_0;

		// Token: 0x04002299 RID: 8857
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseMemberTypes_Public_get_Il2CppReferenceArray_1_XmlSchemaSimpleType_0;

		// Token: 0x0400229A RID: 8858
		private static readonly IntPtr NativeMethodInfoPtr_SetBaseMemberTypes_Internal_Void_Il2CppReferenceArray_1_XmlSchemaSimpleType_0;

		// Token: 0x0400229B RID: 8859
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_Virtual_XmlSchemaObject_0;

		// Token: 0x0400229C RID: 8860
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
