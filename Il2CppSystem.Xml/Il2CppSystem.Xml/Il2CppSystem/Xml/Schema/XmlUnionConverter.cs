using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000264 RID: 612
	public class XmlUnionConverter : XmlBaseConverter
	{
		// Token: 0x06002F3C RID: 12092 RVA: 0x000FF708 File Offset: 0x000FD908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 556149, RefRangeEnd = 556150, XrefRangeStart = 556131, XrefRangeEnd = 556149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlUnionConverter(XmlSchemaType schemaType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUnionConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000FF76C File Offset: 0x000FD96C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 556154, RefRangeEnd = 556155, XrefRangeStart = 556150, XrefRangeEnd = 556154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlUnionConverter.NativeMethodInfoPtr_Create_Public_Static_XmlValueConverter_XmlSchemaType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr3) : null;
			}
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000FF7CC File Offset: 0x000FD9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 556155, XrefRangeEnd = 556173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ChangeType(Object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlUnionConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000FF874 File Offset: 0x000FDA74
		// Note: this type is marked as 'beforefieldinit'.
		static XmlUnionConverter()
		{
			Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlUnionConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr);
			XmlUnionConverter.NativeFieldInfoPtr_converters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, "converters");
			XmlUnionConverter.NativeFieldInfoPtr_hasAtomicMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, "hasAtomicMember");
			XmlUnionConverter.NativeFieldInfoPtr_hasListMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, "hasListMember");
			XmlUnionConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, 100669613);
			XmlUnionConverter.NativeMethodInfoPtr_Create_Public_Static_XmlValueConverter_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, 100669614);
			XmlUnionConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlUnionConverter>.NativeClassPtr, 100669615);
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000FAD04 File Offset: 0x000F8F04
		public XmlUnionConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06002F41 RID: 12097 RVA: 0x000FF91C File Offset: 0x000FDB1C
		// (set) Token: 0x06002F42 RID: 12098 RVA: 0x000FF950 File Offset: 0x000FDB50
		public unsafe Il2CppReferenceArray<XmlValueConverter> converters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_converters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlValueConverter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_converters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x000FF978 File Offset: 0x000FDB78
		// (set) Token: 0x06002F44 RID: 12100 RVA: 0x000FF9A0 File Offset: 0x000FDBA0
		public unsafe bool hasAtomicMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_hasAtomicMember);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_hasAtomicMember)) = value;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x000FF9C4 File Offset: 0x000FDBC4
		// (set) Token: 0x06002F46 RID: 12102 RVA: 0x000FF9EC File Offset: 0x000FDBEC
		public unsafe bool hasListMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_hasListMember);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlUnionConverter.NativeFieldInfoPtr_hasListMember)) = value;
			}
		}

		// Token: 0x0400252D RID: 9517
		private static readonly IntPtr NativeFieldInfoPtr_converters;

		// Token: 0x0400252E RID: 9518
		private static readonly IntPtr NativeFieldInfoPtr_hasAtomicMember;

		// Token: 0x0400252F RID: 9519
		private static readonly IntPtr NativeFieldInfoPtr_hasListMember;

		// Token: 0x04002530 RID: 9520
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlSchemaType_0;

		// Token: 0x04002531 RID: 9521
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XmlValueConverter_XmlSchemaType_0;

		// Token: 0x04002532 RID: 9522
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0;
	}
}
