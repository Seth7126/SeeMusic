using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001DE RID: 478
	public sealed class SchemaEntity : Object
	{
		// Token: 0x0600236B RID: 9067 RVA: 0x000C2014 File Offset: 0x000C0214
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 536361, RefRangeEnd = 536364, XrefRangeStart = 536354, XrefRangeEnd = 536361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SchemaEntity(XmlQualifiedName qname, bool isParameter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isParameter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x000C208C File Offset: 0x000C028C
		public unsafe string System.Xml.IDtdEntityInfo.Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 531949, RefRangeEnd = 531952, XrefRangeStart = 531949, XrefRangeEnd = 531952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Name_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x000C20D8 File Offset: 0x000C02D8
		public unsafe bool System.Xml.IDtdEntityInfo.IsExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsExternal_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x0600236E RID: 9070 RVA: 0x000C2128 File Offset: 0x000C0328
		public unsafe bool System.Xml.IDtdEntityInfo.IsDeclaredInExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x000C2178 File Offset: 0x000C0378
		public unsafe bool System.Xml.IDtdEntityInfo.IsUnparsedEntity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536364, XrefRangeEnd = 536365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsUnparsedEntity_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x000C21C8 File Offset: 0x000C03C8
		public unsafe bool System.Xml.IDtdEntityInfo.IsParameterEntity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsParameterEntity_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x000C2218 File Offset: 0x000C0418
		public unsafe string System.Xml.IDtdEntityInfo.BaseUriString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536365, XrefRangeEnd = 536367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_BaseUriString_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x000C2264 File Offset: 0x000C0464
		public unsafe string System.Xml.IDtdEntityInfo.DeclaredUriString
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536367, XrefRangeEnd = 536369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_DeclaredUriString_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x000C22B0 File Offset: 0x000C04B0
		public unsafe string System.Xml.IDtdEntityInfo.SystemId
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_SystemId_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x000C22FC File Offset: 0x000C04FC
		public unsafe string System.Xml.IDtdEntityInfo.PublicId
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_PublicId_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x000C2348 File Offset: 0x000C0548
		public unsafe string System.Xml.IDtdEntityInfo.Text
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Text_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x000C2394 File Offset: 0x000C0594
		public unsafe int System.Xml.IDtdEntityInfo.LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x000C23E4 File Offset: 0x000C05E4
		public unsafe int System.Xml.IDtdEntityInfo.LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x000C2434 File Offset: 0x000C0634
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 536384, RefRangeEnd = 536385, XrefRangeStart = 536369, XrefRangeEnd = 536384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPredefinedEntity(string n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_IsPredefinedEntity_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x000C248C File Offset: 0x000C068C
		public unsafe XmlQualifiedName Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x000C24E4 File Offset: 0x000C06E4
		// (set) Token: 0x0600237B RID: 9083 RVA: 0x000C2530 File Offset: 0x000C0730
		public unsafe string Url
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Url_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 536386, RefRangeEnd = 536387, XrefRangeStart = 536385, XrefRangeEnd = 536386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_Url_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x000C258C File Offset: 0x000C078C
		// (set) Token: 0x0600237D RID: 9085 RVA: 0x000C25D8 File Offset: 0x000C07D8
		public unsafe string Pubid
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Pubid_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_Pubid_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x000C2634 File Offset: 0x000C0834
		// (set) Token: 0x0600237F RID: 9087 RVA: 0x000C2684 File Offset: 0x000C0884
		public unsafe bool IsExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_IsExternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_IsExternal_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x000C26D8 File Offset: 0x000C08D8
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x000C2728 File Offset: 0x000C0928
		public unsafe bool DeclaredInExternal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_DeclaredInExternal_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_DeclaredInExternal_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x000C277C File Offset: 0x000C097C
		// (set) Token: 0x06002383 RID: 9091 RVA: 0x000C27D4 File Offset: 0x000C09D4
		public unsafe XmlQualifiedName NData
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_NData_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_NData_Internal_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x000C2830 File Offset: 0x000C0A30
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x000C287C File Offset: 0x000C0A7C
		public unsafe string Text
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Text_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 536388, RefRangeEnd = 536391, XrefRangeStart = 536387, XrefRangeEnd = 536388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x000C28D8 File Offset: 0x000C0AD8
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x000C2928 File Offset: 0x000C0B28
		public unsafe int Line
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Line_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_Line_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x000C297C File Offset: 0x000C0B7C
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x000C29CC File Offset: 0x000C0BCC
		public unsafe int Pos
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_Pos_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_Pos_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x000C2A20 File Offset: 0x000C0C20
		// (set) Token: 0x0600238B RID: 9099 RVA: 0x000C2A6C File Offset: 0x000C0C6C
		public unsafe string BaseURI
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 536391, XrefRangeEnd = 536393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_BaseURI_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_BaseURI_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000C2AC8 File Offset: 0x000C0CC8
		// (set) Token: 0x0600238D RID: 9101 RVA: 0x000C2B18 File Offset: 0x000C0D18
		public unsafe bool ParsingInProgress
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_ParsingInProgress_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_ParsingInProgress_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x000C2B6C File Offset: 0x000C0D6C
		// (set) Token: 0x0600238F RID: 9103 RVA: 0x000C2BB8 File Offset: 0x000C0DB8
		public unsafe string DeclaredURI
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 536395, RefRangeEnd = 536397, XrefRangeStart = 536393, XrefRangeEnd = 536395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_get_DeclaredURI_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SchemaEntity.NativeMethodInfoPtr_set_DeclaredURI_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x000C2C14 File Offset: 0x000C0E14
		// Note: this type is marked as 'beforefieldinit'.
		static SchemaEntity()
		{
			Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "SchemaEntity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr);
			SchemaEntity.NativeFieldInfoPtr_qname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "qname");
			SchemaEntity.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "url");
			SchemaEntity.NativeFieldInfoPtr_pubid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "pubid");
			SchemaEntity.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "text");
			SchemaEntity.NativeFieldInfoPtr_ndata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "ndata");
			SchemaEntity.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "lineNumber");
			SchemaEntity.NativeFieldInfoPtr_linePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "linePosition");
			SchemaEntity.NativeFieldInfoPtr_isParameter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "isParameter");
			SchemaEntity.NativeFieldInfoPtr_isExternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "isExternal");
			SchemaEntity.NativeFieldInfoPtr_parsingInProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "parsingInProgress");
			SchemaEntity.NativeFieldInfoPtr_isDeclaredInExternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "isDeclaredInExternal");
			SchemaEntity.NativeFieldInfoPtr_baseURI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "baseURI");
			SchemaEntity.NativeFieldInfoPtr_declaredURI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, "declaredURI");
			SchemaEntity.NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668148);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Name_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668149);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsExternal_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668150);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668151);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsUnparsedEntity_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668152);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsParameterEntity_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668153);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_BaseUriString_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668154);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_DeclaredUriString_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668155);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_SystemId_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668156);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_PublicId_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668157);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Text_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668158);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668159);
			SchemaEntity.NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668160);
			SchemaEntity.NativeMethodInfoPtr_IsPredefinedEntity_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668161);
			SchemaEntity.NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668162);
			SchemaEntity.NativeMethodInfoPtr_get_Url_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668163);
			SchemaEntity.NativeMethodInfoPtr_set_Url_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668164);
			SchemaEntity.NativeMethodInfoPtr_get_Pubid_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668165);
			SchemaEntity.NativeMethodInfoPtr_set_Pubid_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668166);
			SchemaEntity.NativeMethodInfoPtr_get_IsExternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668167);
			SchemaEntity.NativeMethodInfoPtr_set_IsExternal_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668168);
			SchemaEntity.NativeMethodInfoPtr_get_DeclaredInExternal_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668169);
			SchemaEntity.NativeMethodInfoPtr_set_DeclaredInExternal_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668170);
			SchemaEntity.NativeMethodInfoPtr_get_NData_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668171);
			SchemaEntity.NativeMethodInfoPtr_set_NData_Internal_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668172);
			SchemaEntity.NativeMethodInfoPtr_get_Text_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668173);
			SchemaEntity.NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668174);
			SchemaEntity.NativeMethodInfoPtr_get_Line_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668175);
			SchemaEntity.NativeMethodInfoPtr_set_Line_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668176);
			SchemaEntity.NativeMethodInfoPtr_get_Pos_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668177);
			SchemaEntity.NativeMethodInfoPtr_set_Pos_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668178);
			SchemaEntity.NativeMethodInfoPtr_get_BaseURI_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668179);
			SchemaEntity.NativeMethodInfoPtr_set_BaseURI_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668180);
			SchemaEntity.NativeMethodInfoPtr_get_ParsingInProgress_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668181);
			SchemaEntity.NativeMethodInfoPtr_set_ParsingInProgress_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668182);
			SchemaEntity.NativeMethodInfoPtr_get_DeclaredURI_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668183);
			SchemaEntity.NativeMethodInfoPtr_set_DeclaredURI_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SchemaEntity>.NativeClassPtr, 100668184);
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x000021EC File Offset: 0x000003EC
		public SchemaEntity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x000C302C File Offset: 0x000C122C
		// (set) Token: 0x06002393 RID: 9107 RVA: 0x000C3060 File Offset: 0x000C1260
		public unsafe XmlQualifiedName qname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_qname);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_qname), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x000C3088 File Offset: 0x000C1288
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x000C30B1 File Offset: 0x000C12B1
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x000C30D8 File Offset: 0x000C12D8
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x000C3101 File Offset: 0x000C1301
		public unsafe string pubid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_pubid);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_pubid), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x000C3128 File Offset: 0x000C1328
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x000C3151 File Offset: 0x000C1351
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x000C3178 File Offset: 0x000C1378
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x000C31AC File Offset: 0x000C13AC
		public unsafe XmlQualifiedName ndata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_ndata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_ndata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x000C31D4 File Offset: 0x000C13D4
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x000C31FC File Offset: 0x000C13FC
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x000C3220 File Offset: 0x000C1420
		// (set) Token: 0x0600239F RID: 9119 RVA: 0x000C3248 File Offset: 0x000C1448
		public unsafe int linePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_linePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_linePosition)) = value;
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060023A0 RID: 9120 RVA: 0x000C326C File Offset: 0x000C146C
		// (set) Token: 0x060023A1 RID: 9121 RVA: 0x000C3294 File Offset: 0x000C1494
		public unsafe bool isParameter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isParameter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isParameter)) = value;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x000C32B8 File Offset: 0x000C14B8
		// (set) Token: 0x060023A3 RID: 9123 RVA: 0x000C32E0 File Offset: 0x000C14E0
		public unsafe bool isExternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isExternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isExternal)) = value;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x000C3304 File Offset: 0x000C1504
		// (set) Token: 0x060023A5 RID: 9125 RVA: 0x000C332C File Offset: 0x000C152C
		public unsafe bool parsingInProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_parsingInProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_parsingInProgress)) = value;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x000C3350 File Offset: 0x000C1550
		// (set) Token: 0x060023A7 RID: 9127 RVA: 0x000C3378 File Offset: 0x000C1578
		public unsafe bool isDeclaredInExternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isDeclaredInExternal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_isDeclaredInExternal)) = value;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060023A8 RID: 9128 RVA: 0x000C339C File Offset: 0x000C159C
		// (set) Token: 0x060023A9 RID: 9129 RVA: 0x000C33C5 File Offset: 0x000C15C5
		public unsafe string baseURI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_baseURI);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_baseURI), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x000C33EC File Offset: 0x000C15EC
		// (set) Token: 0x060023AB RID: 9131 RVA: 0x000C3415 File Offset: 0x000C1615
		public unsafe string declaredURI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_declaredURI);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SchemaEntity.NativeFieldInfoPtr_declaredURI), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001BC8 RID: 7112
		private static readonly IntPtr NativeFieldInfoPtr_qname;

		// Token: 0x04001BC9 RID: 7113
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x04001BCA RID: 7114
		private static readonly IntPtr NativeFieldInfoPtr_pubid;

		// Token: 0x04001BCB RID: 7115
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x04001BCC RID: 7116
		private static readonly IntPtr NativeFieldInfoPtr_ndata;

		// Token: 0x04001BCD RID: 7117
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x04001BCE RID: 7118
		private static readonly IntPtr NativeFieldInfoPtr_linePosition;

		// Token: 0x04001BCF RID: 7119
		private static readonly IntPtr NativeFieldInfoPtr_isParameter;

		// Token: 0x04001BD0 RID: 7120
		private static readonly IntPtr NativeFieldInfoPtr_isExternal;

		// Token: 0x04001BD1 RID: 7121
		private static readonly IntPtr NativeFieldInfoPtr_parsingInProgress;

		// Token: 0x04001BD2 RID: 7122
		private static readonly IntPtr NativeFieldInfoPtr_isDeclaredInExternal;

		// Token: 0x04001BD3 RID: 7123
		private static readonly IntPtr NativeFieldInfoPtr_baseURI;

		// Token: 0x04001BD4 RID: 7124
		private static readonly IntPtr NativeFieldInfoPtr_declaredURI;

		// Token: 0x04001BD5 RID: 7125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlQualifiedName_Boolean_0;

		// Token: 0x04001BD6 RID: 7126
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Name_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BD7 RID: 7127
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsExternal_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001BD8 RID: 7128
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsDeclaredInExternal_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001BD9 RID: 7129
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsUnparsedEntity_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001BDA RID: 7130
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_IsParameterEntity_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04001BDB RID: 7131
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_BaseUriString_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BDC RID: 7132
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_DeclaredUriString_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BDD RID: 7133
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_SystemId_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BDE RID: 7134
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_PublicId_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BDF RID: 7135
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_Text_Private_Virtual_Final_New_get_String_0;

		// Token: 0x04001BE0 RID: 7136
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001BE1 RID: 7137
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdEntityInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04001BE2 RID: 7138
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefinedEntity_Internal_Static_Boolean_String_0;

		// Token: 0x04001BE3 RID: 7139
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_XmlQualifiedName_0;

		// Token: 0x04001BE4 RID: 7140
		private static readonly IntPtr NativeMethodInfoPtr_get_Url_Internal_get_String_0;

		// Token: 0x04001BE5 RID: 7141
		private static readonly IntPtr NativeMethodInfoPtr_set_Url_Internal_set_Void_String_0;

		// Token: 0x04001BE6 RID: 7142
		private static readonly IntPtr NativeMethodInfoPtr_get_Pubid_Internal_get_String_0;

		// Token: 0x04001BE7 RID: 7143
		private static readonly IntPtr NativeMethodInfoPtr_set_Pubid_Internal_set_Void_String_0;

		// Token: 0x04001BE8 RID: 7144
		private static readonly IntPtr NativeMethodInfoPtr_get_IsExternal_Internal_get_Boolean_0;

		// Token: 0x04001BE9 RID: 7145
		private static readonly IntPtr NativeMethodInfoPtr_set_IsExternal_Internal_set_Void_Boolean_0;

		// Token: 0x04001BEA RID: 7146
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredInExternal_Internal_get_Boolean_0;

		// Token: 0x04001BEB RID: 7147
		private static readonly IntPtr NativeMethodInfoPtr_set_DeclaredInExternal_Internal_set_Void_Boolean_0;

		// Token: 0x04001BEC RID: 7148
		private static readonly IntPtr NativeMethodInfoPtr_get_NData_Internal_get_XmlQualifiedName_0;

		// Token: 0x04001BED RID: 7149
		private static readonly IntPtr NativeMethodInfoPtr_set_NData_Internal_set_Void_XmlQualifiedName_0;

		// Token: 0x04001BEE RID: 7150
		private static readonly IntPtr NativeMethodInfoPtr_get_Text_Internal_get_String_0;

		// Token: 0x04001BEF RID: 7151
		private static readonly IntPtr NativeMethodInfoPtr_set_Text_Internal_set_Void_String_0;

		// Token: 0x04001BF0 RID: 7152
		private static readonly IntPtr NativeMethodInfoPtr_get_Line_Internal_get_Int32_0;

		// Token: 0x04001BF1 RID: 7153
		private static readonly IntPtr NativeMethodInfoPtr_set_Line_Internal_set_Void_Int32_0;

		// Token: 0x04001BF2 RID: 7154
		private static readonly IntPtr NativeMethodInfoPtr_get_Pos_Internal_get_Int32_0;

		// Token: 0x04001BF3 RID: 7155
		private static readonly IntPtr NativeMethodInfoPtr_set_Pos_Internal_set_Void_Int32_0;

		// Token: 0x04001BF4 RID: 7156
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseURI_Internal_get_String_0;

		// Token: 0x04001BF5 RID: 7157
		private static readonly IntPtr NativeMethodInfoPtr_set_BaseURI_Internal_set_Void_String_0;

		// Token: 0x04001BF6 RID: 7158
		private static readonly IntPtr NativeMethodInfoPtr_get_ParsingInProgress_Internal_get_Boolean_0;

		// Token: 0x04001BF7 RID: 7159
		private static readonly IntPtr NativeMethodInfoPtr_set_ParsingInProgress_Internal_set_Void_Boolean_0;

		// Token: 0x04001BF8 RID: 7160
		private static readonly IntPtr NativeMethodInfoPtr_get_DeclaredURI_Internal_get_String_0;

		// Token: 0x04001BF9 RID: 7161
		private static readonly IntPtr NativeMethodInfoPtr_set_DeclaredURI_Internal_set_Void_String_0;
	}
}
