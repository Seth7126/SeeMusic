using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200024A RID: 586
	public class XmlSchemaSubstitutionGroup : XmlSchemaObject
	{
		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000EDC34 File Offset: 0x000EBE34
		public unsafe ArrayList Members
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_get_Members_Internal_get_ArrayList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr3) : null;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000EDC8C File Offset: 0x000EBE8C
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x000EDCE4 File Offset: 0x000EBEE4
		public unsafe XmlQualifiedName Examplar
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_get_Examplar_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_set_Examplar_Internal_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002C77 RID: 11383 RVA: 0x000EDD40 File Offset: 0x000EBF40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 547859, RefRangeEnd = 547860, XrefRangeStart = 547847, XrefRangeEnd = 547859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaSubstitutionGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaSubstitutionGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C78 RID: 11384 RVA: 0x000EDD8C File Offset: 0x000EBF8C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaSubstitutionGroup()
		{
			Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaSubstitutionGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr);
			XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_membersList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, "membersList");
			XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_examplar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, "examplar");
			XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_get_Members_Internal_get_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, 100669144);
			XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_get_Examplar_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, 100669145);
			XmlSchemaSubstitutionGroup.NativeMethodInfoPtr_set_Examplar_Internal_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, 100669146);
			XmlSchemaSubstitutionGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaSubstitutionGroup>.NativeClassPtr, 100669147);
		}

		// Token: 0x06002C79 RID: 11385 RVA: 0x000D5B3C File Offset: 0x000D3D3C
		public XmlSchemaSubstitutionGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x000EDE34 File Offset: 0x000EC034
		// (set) Token: 0x06002C7B RID: 11387 RVA: 0x000EDE68 File Offset: 0x000EC068
		public unsafe ArrayList membersList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_membersList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_membersList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000EDE90 File Offset: 0x000EC090
		// (set) Token: 0x06002C7D RID: 11389 RVA: 0x000EDEC4 File Offset: 0x000EC0C4
		public unsafe XmlQualifiedName examplar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_examplar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaSubstitutionGroup.NativeFieldInfoPtr_examplar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400229D RID: 8861
		private static readonly IntPtr NativeFieldInfoPtr_membersList;

		// Token: 0x0400229E RID: 8862
		private static readonly IntPtr NativeFieldInfoPtr_examplar;

		// Token: 0x0400229F RID: 8863
		private static readonly IntPtr NativeMethodInfoPtr_get_Members_Internal_get_ArrayList_0;

		// Token: 0x040022A0 RID: 8864
		private static readonly IntPtr NativeMethodInfoPtr_get_Examplar_Internal_get_XmlQualifiedName_0;

		// Token: 0x040022A1 RID: 8865
		private static readonly IntPtr NativeMethodInfoPtr_set_Examplar_Internal_set_Void_XmlQualifiedName_0;

		// Token: 0x040022A2 RID: 8866
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
