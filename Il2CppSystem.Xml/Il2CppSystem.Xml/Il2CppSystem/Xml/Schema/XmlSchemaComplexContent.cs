using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000209 RID: 521
	public class XmlSchemaComplexContent : XmlSchemaContentModel
	{
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060028D2 RID: 10450 RVA: 0x000DB6E4 File Offset: 0x000D98E4
		// (set) Token: 0x060028D3 RID: 10451 RVA: 0x000DB734 File Offset: 0x000D9934
		public unsafe bool IsMixed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexContent.NativeMethodInfoPtr_get_IsMixed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 544022, RefRangeEnd = 544025, XrefRangeStart = 544022, XrefRangeEnd = 544022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexContent.NativeMethodInfoPtr_set_IsMixed_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060028D4 RID: 10452 RVA: 0x000DB788 File Offset: 0x000D9988
		// (set) Token: 0x060028D5 RID: 10453 RVA: 0x000DB7EC File Offset: 0x000D99EC
		public unsafe override XmlSchemaContent Content
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaComplexContent.NativeMethodInfoPtr_get_Content_Public_Virtual_get_XmlSchemaContent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaContent>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlSchemaComplexContent.NativeMethodInfoPtr_set_Content_Public_Virtual_set_Void_XmlSchemaContent_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x000DB850 File Offset: 0x000D9A50
		public unsafe bool HasMixedAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexContent.NativeMethodInfoPtr_get_HasMixedAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000DB8A0 File Offset: 0x000D9AA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaComplexContent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaComplexContent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x000DB8EC File Offset: 0x000D9AEC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaComplexContent()
		{
			Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaComplexContent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr);
			XmlSchemaComplexContent.NativeFieldInfoPtr_content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, "content");
			XmlSchemaComplexContent.NativeFieldInfoPtr_isMixed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, "isMixed");
			XmlSchemaComplexContent.NativeFieldInfoPtr_hasMixedAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, "hasMixedAttribute");
			XmlSchemaComplexContent.NativeMethodInfoPtr_get_IsMixed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668658);
			XmlSchemaComplexContent.NativeMethodInfoPtr_set_IsMixed_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668659);
			XmlSchemaComplexContent.NativeMethodInfoPtr_get_Content_Public_Virtual_get_XmlSchemaContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668660);
			XmlSchemaComplexContent.NativeMethodInfoPtr_set_Content_Public_Virtual_set_Void_XmlSchemaContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668661);
			XmlSchemaComplexContent.NativeMethodInfoPtr_get_HasMixedAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668662);
			XmlSchemaComplexContent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaComplexContent>.NativeClassPtr, 100668663);
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x000DB9D0 File Offset: 0x000D9BD0
		public XmlSchemaComplexContent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x000DB9DC File Offset: 0x000D9BDC
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x000DBA10 File Offset: 0x000D9C10
		public unsafe XmlSchemaContent content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x000DBA38 File Offset: 0x000D9C38
		// (set) Token: 0x060028DD RID: 10461 RVA: 0x000DBA60 File Offset: 0x000D9C60
		public unsafe bool isMixed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_isMixed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_isMixed)) = value;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x000DBA84 File Offset: 0x000D9C84
		// (set) Token: 0x060028DF RID: 10463 RVA: 0x000DBAAC File Offset: 0x000D9CAC
		public unsafe bool hasMixedAttribute
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_hasMixedAttribute);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaComplexContent.NativeFieldInfoPtr_hasMixedAttribute)) = value;
			}
		}

		// Token: 0x04001FE8 RID: 8168
		private static readonly IntPtr NativeFieldInfoPtr_content;

		// Token: 0x04001FE9 RID: 8169
		private static readonly IntPtr NativeFieldInfoPtr_isMixed;

		// Token: 0x04001FEA RID: 8170
		private static readonly IntPtr NativeFieldInfoPtr_hasMixedAttribute;

		// Token: 0x04001FEB RID: 8171
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMixed_Public_get_Boolean_0;

		// Token: 0x04001FEC RID: 8172
		private static readonly IntPtr NativeMethodInfoPtr_set_IsMixed_Public_set_Void_Boolean_0;

		// Token: 0x04001FED RID: 8173
		private static readonly IntPtr NativeMethodInfoPtr_get_Content_Public_Virtual_get_XmlSchemaContent_0;

		// Token: 0x04001FEE RID: 8174
		private static readonly IntPtr NativeMethodInfoPtr_set_Content_Public_Virtual_set_Void_XmlSchemaContent_0;

		// Token: 0x04001FEF RID: 8175
		private static readonly IntPtr NativeMethodInfoPtr_get_HasMixedAttribute_Internal_get_Boolean_0;

		// Token: 0x04001FF0 RID: 8176
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
