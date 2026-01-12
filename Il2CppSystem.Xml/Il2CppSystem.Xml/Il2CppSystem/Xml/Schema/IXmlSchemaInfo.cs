using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001CA RID: 458
	public class IXmlSchemaInfo : Il2CppObjectBase
	{
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x000B4FB8 File Offset: 0x000B31B8
		public unsafe virtual XmlSchemaValidity Validity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_Validity_Public_Abstract_Virtual_New_get_XmlSchemaValidity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x000B5014 File Offset: 0x000B3214
		public unsafe virtual bool IsDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_IsDefault_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002116 RID: 8470 RVA: 0x000B5070 File Offset: 0x000B3270
		public unsafe virtual bool IsNil
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_IsNil_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002117 RID: 8471 RVA: 0x000B50CC File Offset: 0x000B32CC
		public unsafe virtual XmlSchemaSimpleType MemberType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_MemberType_Public_Abstract_Virtual_New_get_XmlSchemaSimpleType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaSimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x000B5130 File Offset: 0x000B3330
		public unsafe virtual XmlSchemaType SchemaType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaType_Public_Abstract_Virtual_New_get_XmlSchemaType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaType>(intPtr3) : null;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x000B5194 File Offset: 0x000B3394
		public unsafe virtual XmlSchemaElement SchemaElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaElement_Public_Abstract_Virtual_New_get_XmlSchemaElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaElement>(intPtr3) : null;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x000B51F8 File Offset: 0x000B33F8
		public unsafe virtual XmlSchemaAttribute SchemaAttribute
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaAttribute_Public_Abstract_Virtual_New_get_XmlSchemaAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000B525C File Offset: 0x000B345C
		// Note: this type is marked as 'beforefieldinit'.
		static IXmlSchemaInfo()
		{
			Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "IXmlSchemaInfo");
			IXmlSchemaInfo.NativeMethodInfoPtr_get_Validity_Public_Abstract_Virtual_New_get_XmlSchemaValidity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667822);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_IsDefault_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667823);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_IsNil_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667824);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_MemberType_Public_Abstract_Virtual_New_get_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667825);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaType_Public_Abstract_Virtual_New_get_XmlSchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667826);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaElement_Public_Abstract_Virtual_New_get_XmlSchemaElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667827);
			IXmlSchemaInfo.NativeMethodInfoPtr_get_SchemaAttribute_Public_Abstract_Virtual_New_get_XmlSchemaAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IXmlSchemaInfo>.NativeClassPtr, 100667828);
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0000F896 File Offset: 0x0000DA96
		public IXmlSchemaInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040019EF RID: 6639
		private static readonly IntPtr NativeMethodInfoPtr_get_Validity_Public_Abstract_Virtual_New_get_XmlSchemaValidity_0;

		// Token: 0x040019F0 RID: 6640
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefault_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040019F1 RID: 6641
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNil_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x040019F2 RID: 6642
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberType_Public_Abstract_Virtual_New_get_XmlSchemaSimpleType_0;

		// Token: 0x040019F3 RID: 6643
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaType_Public_Abstract_Virtual_New_get_XmlSchemaType_0;

		// Token: 0x040019F4 RID: 6644
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaElement_Public_Abstract_Virtual_New_get_XmlSchemaElement_0;

		// Token: 0x040019F5 RID: 6645
		private static readonly IntPtr NativeMethodInfoPtr_get_SchemaAttribute_Public_Abstract_Virtual_New_get_XmlSchemaAttribute_0;
	}
}
