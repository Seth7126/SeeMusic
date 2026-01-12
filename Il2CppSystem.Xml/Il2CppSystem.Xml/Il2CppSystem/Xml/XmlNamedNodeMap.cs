using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000A2 RID: 162
	public class XmlNamedNodeMap : Object
	{
		// Token: 0x06000FB2 RID: 4018 RVA: 0x00058B50 File Offset: 0x00056D50
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNamedNodeMap(XmlNode parent)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x00058BB4 File Offset: 0x00056DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505572, XrefRangeEnd = 505577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode GetNamedItem(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_GetNamedItem_Public_Virtual_New_XmlNode_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00058C2C File Offset: 0x00056E2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505577, XrefRangeEnd = 505582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode SetNamedItem(XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_SetNamedItem_Public_Virtual_New_XmlNode_XmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00058CA4 File Offset: 0x00056EA4
		public unsafe virtual int Count
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505583, RefRangeEnd = 505584, XrefRangeStart = 505582, XrefRangeEnd = 505583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00058D00 File Offset: 0x00056F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505584, XrefRangeEnd = 505585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00058D64 File Offset: 0x00056F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505585, XrefRangeEnd = 505589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNodeOffset(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00058DCC File Offset: 0x00056FCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505594, RefRangeEnd = 505596, XrefRangeStart = 505589, XrefRangeEnd = 505594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindNodeOffset(string localName, string namespaceURI)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(namespaceURI);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00058E4C File Offset: 0x0005704C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505600, RefRangeEnd = 505602, XrefRangeStart = 505596, XrefRangeEnd = 505600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode AddNode(XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_AddNode_Internal_Virtual_New_XmlNode_XmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00058EC4 File Offset: 0x000570C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 505604, RefRangeEnd = 505605, XrefRangeStart = 505602, XrefRangeEnd = 505604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(doc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_AddNodeForLoad_Internal_Virtual_New_XmlNode_XmlNode_XmlDocument_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00058F54 File Offset: 0x00057154
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 505609, RefRangeEnd = 505612, XrefRangeStart = 505605, XrefRangeEnd = 505609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode RemoveNodeAt(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_RemoveNodeAt_Internal_Virtual_New_XmlNode_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00058FC8 File Offset: 0x000571C8
		[CallerCount(0)]
		public unsafe XmlNode ReplaceNodeAt(int i, XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.NativeMethodInfoPtr_ReplaceNodeAt_Internal_XmlNode_Int32_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x00059048 File Offset: 0x00057248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 505616, RefRangeEnd = 505617, XrefRangeStart = 505612, XrefRangeEnd = 505616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual XmlNode InsertNodeAt(int i, XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlNamedNodeMap.NativeMethodInfoPtr_InsertNodeAt_Internal_Virtual_New_XmlNode_Int32_XmlNode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000590D4 File Offset: 0x000572D4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlNamedNodeMap()
		{
			Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlNamedNodeMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr);
			XmlNamedNodeMap.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, "parent");
			XmlNamedNodeMap.NativeFieldInfoPtr_nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, "nodes");
			XmlNamedNodeMap.NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665550);
			XmlNamedNodeMap.NativeMethodInfoPtr_GetNamedItem_Public_Virtual_New_XmlNode_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665551);
			XmlNamedNodeMap.NativeMethodInfoPtr_SetNamedItem_Public_Virtual_New_XmlNode_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665552);
			XmlNamedNodeMap.NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665553);
			XmlNamedNodeMap.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665554);
			XmlNamedNodeMap.NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665555);
			XmlNamedNodeMap.NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665556);
			XmlNamedNodeMap.NativeMethodInfoPtr_AddNode_Internal_Virtual_New_XmlNode_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665557);
			XmlNamedNodeMap.NativeMethodInfoPtr_AddNodeForLoad_Internal_Virtual_New_XmlNode_XmlNode_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665558);
			XmlNamedNodeMap.NativeMethodInfoPtr_RemoveNodeAt_Internal_Virtual_New_XmlNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665559);
			XmlNamedNodeMap.NativeMethodInfoPtr_ReplaceNodeAt_Internal_XmlNode_Int32_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665560);
			XmlNamedNodeMap.NativeMethodInfoPtr_InsertNodeAt_Internal_Virtual_New_XmlNode_Int32_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, 100665561);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlNamedNodeMap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0005921C File Offset: 0x0005741C
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x00059250 File Offset: 0x00057450
		public unsafe XmlNode parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00059278 File Offset: 0x00057478
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x000592AA File Offset: 0x000574AA
		public XmlNamedNodeMap.SmallXmlNodeList nodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.NativeFieldInfoPtr_nodes);
				return new XmlNamedNodeMap.SmallXmlNodeList(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.NativeFieldInfoPtr_nodes), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeFieldInfoPtr_nodes;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlNode_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_GetNamedItem_Public_Virtual_New_XmlNode_String_0;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_SetNamedItem_Public_Virtual_New_XmlNode_XmlNode_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_New_IEnumerator_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeOffset_Internal_Int32_String_String_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_AddNode_Internal_Virtual_New_XmlNode_XmlNode_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_AddNodeForLoad_Internal_Virtual_New_XmlNode_XmlNode_XmlDocument_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_RemoveNodeAt_Internal_Virtual_New_XmlNode_Int32_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceNodeAt_Internal_XmlNode_Int32_XmlNode_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_InsertNodeAt_Internal_Virtual_New_XmlNode_Int32_XmlNode_0;

		// Token: 0x020000A3 RID: 163
		public sealed class SmallXmlNodeList : ValueType
		{
			// Token: 0x17000545 RID: 1349
			// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000592E0 File Offset: 0x000574E0
			public unsafe int Count
			{
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 505483, RefRangeEnd = 505492, XrefRangeStart = 505481, XrefRangeEnd = 505483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000546 RID: 1350
			public unsafe Object this[int index]
			{
				[CallerCount(13)]
				[CachedScanResults(RefRangeStart = 505494, RefRangeEnd = 505507, XrefRangeStart = 505492, XrefRangeEnd = 505494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x06000FC6 RID: 4038 RVA: 0x000593A8 File Offset: 0x000575A8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 505517, RefRangeEnd = 505520, XrefRangeStart = 505507, XrefRangeEnd = 505517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_Add_Public_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FC7 RID: 4039 RVA: 0x00059408 File Offset: 0x00057608
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505537, RefRangeEnd = 505538, XrefRangeStart = 505520, XrefRangeEnd = 505537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RemoveAt(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000FC8 RID: 4040 RVA: 0x00059464 File Offset: 0x00057664
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505562, RefRangeEnd = 505563, XrefRangeStart = 505538, XrefRangeEnd = 505562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Insert(int index, Object value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_Insert_Public_Void_Int32_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000FC9 RID: 4041 RVA: 0x000594D8 File Offset: 0x000576D8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 505571, RefRangeEnd = 505572, XrefRangeStart = 505563, XrefRangeEnd = 505571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000FCA RID: 4042 RVA: 0x00059534 File Offset: 0x00057734
			// Note: this type is marked as 'beforefieldinit'.
			static SmallXmlNodeList()
			{
				Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlNamedNodeMap>.NativeClassPtr, "SmallXmlNodeList");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr);
				XmlNamedNodeMap.SmallXmlNodeList.NativeFieldInfoPtr_field = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, "field");
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665562);
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665563);
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_Add_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665564);
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665565);
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_Insert_Public_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665566);
				XmlNamedNodeMap.SmallXmlNodeList.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, 100665567);
			}

			// Token: 0x06000FCB RID: 4043 RVA: 0x0000A113 File Offset: 0x00008313
			public SmallXmlNodeList(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000FCC RID: 4044 RVA: 0x000595EB File Offset: 0x000577EB
			public SmallXmlNodeList()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr))
			{
			}

			// Token: 0x17000544 RID: 1348
			// (get) Token: 0x06000FCD RID: 4045 RVA: 0x00059600 File Offset: 0x00057800
			// (set) Token: 0x06000FCE RID: 4046 RVA: 0x00059634 File Offset: 0x00057834
			public unsafe Object field
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.NativeFieldInfoPtr_field);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.NativeFieldInfoPtr_field), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000D5C RID: 3420
			private static readonly IntPtr NativeFieldInfoPtr_field;

			// Token: 0x04000D5D RID: 3421
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

			// Token: 0x04000D5E RID: 3422
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0;

			// Token: 0x04000D5F RID: 3423
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Object_0;

			// Token: 0x04000D60 RID: 3424
			private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0;

			// Token: 0x04000D61 RID: 3425
			private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_Object_0;

			// Token: 0x04000D62 RID: 3426
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0;

			// Token: 0x020000A4 RID: 164
			public class SingleObjectEnumerator : Object
			{
				// Token: 0x06000FCF RID: 4047 RVA: 0x0005965C File Offset: 0x0005785C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 505477, XrefRangeEnd = 505479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe SingleObjectEnumerator(Object value)
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr))
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x17000549 RID: 1353
				// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x000596C0 File Offset: 0x000578C0
				public unsafe virtual Object Current
				{
					[CallerCount(0)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}

				// Token: 0x06000FD1 RID: 4049 RVA: 0x00059718 File Offset: 0x00057918
				[CallerCount(0)]
				public unsafe virtual bool MoveNext()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000FD2 RID: 4050 RVA: 0x00059768 File Offset: 0x00057968
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 505479, RefRangeEnd = 505481, XrefRangeStart = 505479, XrefRangeEnd = 505479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe virtual void Reset()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000FD3 RID: 4051 RVA: 0x000597AC File Offset: 0x000579AC
				// Note: this type is marked as 'beforefieldinit'.
				static SingleObjectEnumerator()
				{
					Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList>.NativeClassPtr, "SingleObjectEnumerator");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr);
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_loneValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, "loneValue");
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, "position");
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, 100665568);
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, 100665569);
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, 100665570);
					XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator>.NativeClassPtr, 100665571);
				}

				// Token: 0x06000FD4 RID: 4052 RVA: 0x000021EC File Offset: 0x000003EC
				public SingleObjectEnumerator(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000547 RID: 1351
				// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x00059850 File Offset: 0x00057A50
				// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x00059884 File Offset: 0x00057A84
				public unsafe Object loneValue
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_loneValue);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_loneValue), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000548 RID: 1352
				// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x000598AC File Offset: 0x00057AAC
				// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x000598D4 File Offset: 0x00057AD4
				public unsafe int position
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_position);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator.NativeFieldInfoPtr_position)) = value;
					}
				}

				// Token: 0x04000D63 RID: 3427
				private static readonly IntPtr NativeFieldInfoPtr_loneValue;

				// Token: 0x04000D64 RID: 3428
				private static readonly IntPtr NativeFieldInfoPtr_position;

				// Token: 0x04000D65 RID: 3429
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

				// Token: 0x04000D66 RID: 3430
				private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_Object_0;

				// Token: 0x04000D67 RID: 3431
				private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

				// Token: 0x04000D68 RID: 3432
				private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;
			}
		}
	}
}
