using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000261 RID: 609
	public class XmlAnyListConverter : XmlListConverter
	{
		// Token: 0x06002F23 RID: 12067 RVA: 0x000FED44 File Offset: 0x000FCF44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 555581, RefRangeEnd = 555582, XrefRangeStart = 555576, XrefRangeEnd = 555581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlAnyListConverter(XmlBaseConverter atomicConverter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(atomicConverter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlAnyListConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000FEDA8 File Offset: 0x000FCFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 555582, XrefRangeEnd = 555660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlAnyListConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000FEE50 File Offset: 0x000FD050
		// Note: this type is marked as 'beforefieldinit'.
		static XmlAnyListConverter()
		{
			Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlAnyListConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr);
			XmlAnyListConverter.NativeFieldInfoPtr_ItemList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr, "ItemList");
			XmlAnyListConverter.NativeFieldInfoPtr_AnyAtomicList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr, "AnyAtomicList");
			XmlAnyListConverter.NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr, 100669598);
			XmlAnyListConverter.NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlAnyListConverter>.NativeClassPtr, 100669599);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000FDFBC File Offset: 0x000FC1BC
		public XmlAnyListConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x000FEED0 File Offset: 0x000FD0D0
		// (set) Token: 0x06002F28 RID: 12072 RVA: 0x000FEEFB File Offset: 0x000FD0FB
		public unsafe static XmlValueConverter ItemList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlAnyListConverter.NativeFieldInfoPtr_ItemList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlAnyListConverter.NativeFieldInfoPtr_ItemList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06002F29 RID: 12073 RVA: 0x000FEF10 File Offset: 0x000FD110
		// (set) Token: 0x06002F2A RID: 12074 RVA: 0x000FEF3B File Offset: 0x000FD13B
		public unsafe static XmlValueConverter AnyAtomicList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlAnyListConverter.NativeFieldInfoPtr_AnyAtomicList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlValueConverter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlAnyListConverter.NativeFieldInfoPtr_AnyAtomicList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400251B RID: 9499
		private static readonly IntPtr NativeFieldInfoPtr_ItemList;

		// Token: 0x0400251C RID: 9500
		private static readonly IntPtr NativeFieldInfoPtr_AnyAtomicList;

		// Token: 0x0400251D RID: 9501
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_XmlBaseConverter_0;

		// Token: 0x0400251E RID: 9502
		private static readonly IntPtr NativeMethodInfoPtr_ChangeType_Public_Virtual_Object_Object_Type_IXmlNamespaceResolver_0;
	}
}
