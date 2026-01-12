using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000145 RID: 325
	public class XContainerWrapper : XObjectWrapper
	{
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0005DB10 File Offset: 0x0005BD10
		public unsafe XContainer Container
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 900108, RefRangeEnd = 900110, XrefRangeStart = 900106, XrefRangeEnd = 900108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainerWrapper.NativeMethodInfoPtr_get_Container_Private_get_XContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XContainer>(intPtr3) : null;
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x0005DB68 File Offset: 0x0005BD68
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XContainerWrapper(XContainer container)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainerWrapper.NativeMethodInfoPtr__ctor_Public_Void_XContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0005DBCC File Offset: 0x0005BDCC
		public unsafe override List<IXmlNode> ChildNodes
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 900146, RefRangeEnd = 900147, XrefRangeStart = 900110, XrefRangeEnd = 900146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainerWrapper.NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_get_List_1_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr3) : null;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0005DC30 File Offset: 0x0005BE30
		public unsafe virtual bool HasChildNodes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900147, XrefRangeEnd = 900150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainerWrapper.NativeMethodInfoPtr_get_HasChildNodes_Protected_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0005DC8C File Offset: 0x0005BE8C
		public unsafe override IXmlNode ParentNode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 900150, XrefRangeEnd = 900156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainerWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0005DCF0 File Offset: 0x0005BEF0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 900178, RefRangeEnd = 900183, XrefRangeStart = 900156, XrefRangeEnd = 900178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IXmlNode WrapNode(XObject node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XContainerWrapper.NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x0005DD50 File Offset: 0x0005BF50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 900190, RefRangeEnd = 900191, XrefRangeStart = 900183, XrefRangeEnd = 900190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IXmlNode AppendChild(IXmlNode newChild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newChild);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XContainerWrapper.NativeMethodInfoPtr_AppendChild_Public_Virtual_IXmlNode_IXmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0005DDC8 File Offset: 0x0005BFC8
		// Note: this type is marked as 'beforefieldinit'.
		static XContainerWrapper()
		{
			Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XContainerWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr);
			XContainerWrapper.NativeFieldInfoPtr__childNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, "_childNodes");
			XContainerWrapper.NativeMethodInfoPtr_get_Container_Private_get_XContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665587);
			XContainerWrapper.NativeMethodInfoPtr__ctor_Public_Void_XContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665588);
			XContainerWrapper.NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_get_List_1_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665589);
			XContainerWrapper.NativeMethodInfoPtr_get_HasChildNodes_Protected_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665590);
			XContainerWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665591);
			XContainerWrapper.NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665592);
			XContainerWrapper.NativeMethodInfoPtr_AppendChild_Public_Virtual_IXmlNode_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XContainerWrapper>.NativeClassPtr, 100665593);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
		public XContainerWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0005DE98 File Offset: 0x0005C098
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0005DECC File Offset: 0x0005C0CC
		public unsafe List<IXmlNode> _childNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainerWrapper.NativeFieldInfoPtr__childNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XContainerWrapper.NativeFieldInfoPtr__childNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeFieldInfoPtr__childNodes;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr_get_Container_Private_get_XContainer_0;

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XContainer_0;

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_get_List_1_IXmlNode_0;

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeMethodInfoPtr_get_HasChildNodes_Protected_Virtual_New_get_Boolean_0;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentNode_Public_Virtual_get_IXmlNode_0;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XObject_0;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeMethodInfoPtr_AppendChild_Public_Virtual_IXmlNode_IXmlNode_0;
	}
}
