using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000213 RID: 531
	public class XmlSchemaDocumentation : XmlSchemaObject
	{
		// Token: 0x17000E02 RID: 3586
		// (set) Token: 0x06002973 RID: 10611 RVA: 0x000DEF40 File Offset: 0x000DD140
		public unsafe string Source
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaDocumentation.NativeMethodInfoPtr_set_Source_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x000DEF9C File Offset: 0x000DD19C
		public unsafe string Language
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 544715, RefRangeEnd = 544716, XrefRangeStart = 544703, XrefRangeEnd = 544715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaDocumentation.NativeMethodInfoPtr_set_Language_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (set) Token: 0x06002975 RID: 10613 RVA: 0x000DEFF8 File Offset: 0x000DD1F8
		public unsafe Il2CppReferenceArray<XmlNode> Markup
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaDocumentation.NativeMethodInfoPtr_set_Markup_Public_set_Void_Il2CppReferenceArray_1_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000DF054 File Offset: 0x000DD254
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaDocumentation()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaDocumentation.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000DF0A0 File Offset: 0x000DD2A0
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaDocumentation()
		{
			Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaDocumentation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr);
			XmlSchemaDocumentation.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, "source");
			XmlSchemaDocumentation.NativeFieldInfoPtr_language = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, "language");
			XmlSchemaDocumentation.NativeFieldInfoPtr_markup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, "markup");
			XmlSchemaDocumentation.NativeFieldInfoPtr_languageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, "languageType");
			XmlSchemaDocumentation.NativeMethodInfoPtr_set_Source_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, 100668756);
			XmlSchemaDocumentation.NativeMethodInfoPtr_set_Language_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, 100668757);
			XmlSchemaDocumentation.NativeMethodInfoPtr_set_Markup_Public_set_Void_Il2CppReferenceArray_1_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, 100668758);
			XmlSchemaDocumentation.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaDocumentation>.NativeClassPtr, 100668759);
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000D5B3C File Offset: 0x000D3D3C
		public XmlSchemaDocumentation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x000DF170 File Offset: 0x000DD370
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x000DF199 File Offset: 0x000DD399
		public unsafe string source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_source);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_source), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x000DF1E9 File Offset: 0x000DD3E9
		public unsafe string language
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_language);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_language), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000DF210 File Offset: 0x000DD410
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x000DF244 File Offset: 0x000DD444
		public unsafe Il2CppReferenceArray<XmlNode> markup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_markup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaDocumentation.NativeFieldInfoPtr_markup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x000DF26C File Offset: 0x000DD46C
		// (set) Token: 0x06002980 RID: 10624 RVA: 0x000DF297 File Offset: 0x000DD497
		public unsafe static XmlSchemaSimpleType languageType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlSchemaDocumentation.NativeFieldInfoPtr_languageType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlSchemaDocumentation.NativeFieldInfoPtr_languageType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002075 RID: 8309
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x04002076 RID: 8310
		private static readonly IntPtr NativeFieldInfoPtr_language;

		// Token: 0x04002077 RID: 8311
		private static readonly IntPtr NativeFieldInfoPtr_markup;

		// Token: 0x04002078 RID: 8312
		private static readonly IntPtr NativeFieldInfoPtr_languageType;

		// Token: 0x04002079 RID: 8313
		private static readonly IntPtr NativeMethodInfoPtr_set_Source_Public_set_Void_String_0;

		// Token: 0x0400207A RID: 8314
		private static readonly IntPtr NativeMethodInfoPtr_set_Language_Public_set_Void_String_0;

		// Token: 0x0400207B RID: 8315
		private static readonly IntPtr NativeMethodInfoPtr_set_Markup_Public_set_Void_Il2CppReferenceArray_1_XmlNode_0;

		// Token: 0x0400207C RID: 8316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
