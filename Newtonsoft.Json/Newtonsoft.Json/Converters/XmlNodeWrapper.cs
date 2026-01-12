using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000139 RID: 313
	public class XmlNodeWrapper : Object
	{
		// Token: 0x06001000 RID: 4096 RVA: 0x0005ACAC File Offset: 0x00058EAC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeWrapper(XmlNode node)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x0005AD10 File Offset: 0x00058F10
		public unsafe virtual Object WrappedNode
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_WrappedNode_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0005AD68 File Offset: 0x00058F68
		public unsafe virtual XmlNodeType NodeType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_New_get_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x0005ADB8 File Offset: 0x00058FB8
		public unsafe virtual string LocalName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNodeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0005AE10 File Offset: 0x00059010
		public unsafe virtual List<IXmlNode> ChildNodes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899752, XrefRangeEnd = 899809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_Final_New_get_List_1_IXmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr3) : null;
			}
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0005AE68 File Offset: 0x00059068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 899822, RefRangeEnd = 899823, XrefRangeStart = 899809, XrefRangeEnd = 899822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IXmlNode WrapNode(XmlNode node)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XmlNode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x0005AEC8 File Offset: 0x000590C8
		public unsafe virtual List<IXmlNode> Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899823, XrefRangeEnd = 899883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_Attributes_Public_Virtual_Final_New_get_List_1_IXmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr3) : null;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0005AF20 File Offset: 0x00059120
		public unsafe bool HasAttributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899883, XrefRangeEnd = 899885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_HasAttributes_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0005AF70 File Offset: 0x00059170
		public unsafe virtual IXmlNode ParentNode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899885, XrefRangeEnd = 899889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_Final_New_get_IXmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0005AFC8 File Offset: 0x000591C8
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x0005B014 File Offset: 0x00059214
		public unsafe virtual string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899889, XrefRangeEnd = 899903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_set_Value_Public_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0005B070 File Offset: 0x00059270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899903, XrefRangeEnd = 899907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IXmlNode AppendChild(IXmlNode newChild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newChild);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_AppendChild_Public_Virtual_Final_New_IXmlNode_IXmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0005B0E0 File Offset: 0x000592E0
		public unsafe virtual string NamespaceUri
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNodeWrapper.NativeMethodInfoPtr_get_NamespaceUri_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x0005B12C File Offset: 0x0005932C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNodeWrapper()
		{
			Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "XmlNodeWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr);
			XmlNodeWrapper.NativeFieldInfoPtr__node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, "_node");
			XmlNodeWrapper.NativeFieldInfoPtr__childNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, "_childNodes");
			XmlNodeWrapper.NativeFieldInfoPtr__attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, "_attributes");
			XmlNodeWrapper.NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665500);
			XmlNodeWrapper.NativeMethodInfoPtr_get_WrappedNode_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665501);
			XmlNodeWrapper.NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_New_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665502);
			XmlNodeWrapper.NativeMethodInfoPtr_get_LocalName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665503);
			XmlNodeWrapper.NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_Final_New_get_List_1_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665504);
			XmlNodeWrapper.NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665505);
			XmlNodeWrapper.NativeMethodInfoPtr_get_Attributes_Public_Virtual_Final_New_get_List_1_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665506);
			XmlNodeWrapper.NativeMethodInfoPtr_get_HasAttributes_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665507);
			XmlNodeWrapper.NativeMethodInfoPtr_get_ParentNode_Public_Virtual_Final_New_get_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665508);
			XmlNodeWrapper.NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665509);
			XmlNodeWrapper.NativeMethodInfoPtr_set_Value_Public_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665510);
			XmlNodeWrapper.NativeMethodInfoPtr_AppendChild_Public_Virtual_Final_New_IXmlNode_IXmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665511);
			XmlNodeWrapper.NativeMethodInfoPtr_get_NamespaceUri_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNodeWrapper>.NativeClassPtr, 100665512);
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00002B3B File Offset: 0x00000D3B
		public XmlNodeWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0005B29C File Offset: 0x0005949C
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0005B2D0 File Offset: 0x000594D0
		public unsafe XmlNode _node
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__node);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__node), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0005B2F8 File Offset: 0x000594F8
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0005B32C File Offset: 0x0005952C
		public unsafe List<IXmlNode> _childNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__childNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__childNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0005B354 File Offset: 0x00059554
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0005B388 File Offset: 0x00059588
		public unsafe List<IXmlNode> _attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IXmlNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNodeWrapper.NativeFieldInfoPtr__attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeFieldInfoPtr__node;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeFieldInfoPtr__childNodes;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeFieldInfoPtr__attributes;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNode_0;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeMethodInfoPtr_get_WrappedNode_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_Final_New_get_XmlNodeType_0;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_New_get_String_0;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeMethodInfoPtr_get_ChildNodes_Public_Virtual_Final_New_get_List_1_IXmlNode_0;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeMethodInfoPtr_WrapNode_Internal_Static_IXmlNode_XmlNode_0;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_Final_New_get_List_1_IXmlNode_0;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAttributes_Private_get_Boolean_0;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentNode_Public_Virtual_Final_New_get_IXmlNode_0;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_Virtual_Final_New_set_Void_String_0;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeMethodInfoPtr_AppendChild_Public_Virtual_Final_New_IXmlNode_IXmlNode_0;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceUri_Public_Virtual_Final_New_get_String_0;
	}
}
