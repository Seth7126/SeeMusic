using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x020001EB RID: 491
	public sealed class XdrBuilder : SchemaBuilder
	{
		// Token: 0x060025C1 RID: 9665 RVA: 0x000CC8B8 File Offset: 0x000CAAB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 541108, RefRangeEnd = 541109, XrefRangeStart = 541060, XrefRangeEnd = 541108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XdrBuilder(XmlReader reader, XmlNamespaceManager curmgr, SchemaInfo sinfo, string targetNamspace, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curmgr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sinfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetNamspace);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaNames);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventhandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_SchemaInfo_String_XmlNameTable_SchemaNames_ValidationEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x000CC9AC File Offset: 0x000CABAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541109, XrefRangeEnd = 541122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ProcessElement(string prefix, string name, string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x000CCA44 File Offset: 0x000CAC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541122, XrefRangeEnd = 541133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CC2 RID: 3266
		// (set) Token: 0x060025C4 RID: 9668 RVA: 0x000CCAE8 File Offset: 0x000CACE8
		public unsafe XmlResolver XmlResolver
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541133, XrefRangeEnd = 541134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000CCB44 File Offset: 0x000CAD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541134, XrefRangeEnd = 541168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool LoadSchema(string uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_LoadSchema_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000CCBAC File Offset: 0x000CADAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 541174, RefRangeEnd = 541175, XrefRangeStart = 541168, XrefRangeEnd = 541174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsXdrSchema(string uri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsXdrSchema_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025C7 RID: 9671 RVA: 0x000CCC04 File Offset: 0x000CAE04
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsContentParsed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000CCC54 File Offset: 0x000CAE54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541175, XrefRangeEnd = 541183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessMarkup(Il2CppReferenceArray<XmlNode> markup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(markup);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000CCCB0 File Offset: 0x000CAEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541183, XrefRangeEnd = 541188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ProcessCData(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x000CCD0C File Offset: 0x000CAF0C
		[CallerCount(0)]
		public unsafe override void StartChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000CCD50 File Offset: 0x000CAF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541188, XrefRangeEnd = 541197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndChildren()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x000CCD94 File Offset: 0x000CAF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541197, XrefRangeEnd = 541201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_Push_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x000CCDD8 File Offset: 0x000CAFD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541201, XrefRangeEnd = 541210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_Pop_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x000CCE1C File Offset: 0x000CB01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541210, XrefRangeEnd = 541217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushGroupInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_PushGroupInfo_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x000CCE60 File Offset: 0x000CB060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541217, XrefRangeEnd = 541226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopGroupInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_PopGroupInfo_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000CCEA4 File Offset: 0x000CB0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541226, XrefRangeEnd = 541934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitRoot(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitRoot_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000CCF08 File Offset: 0x000CB108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541934, XrefRangeEnd = 541943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildRoot_Name(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildRoot_Name_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000CCF84 File Offset: 0x000CB184
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildRoot_ID(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildRoot_ID_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000CD000 File Offset: 0x000CB200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541943, XrefRangeEnd = 541954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BeginRoot(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BeginRoot_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000CD04C File Offset: 0x000CB24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541954, XrefRangeEnd = 542002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndRoot(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndRoot_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000CD098 File Offset: 0x000CB298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542002, XrefRangeEnd = 542017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitElementType(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitElementType_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000CD0FC File Offset: 0x000CB2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542017, XrefRangeEnd = 542033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_Name(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Name_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000CD178 File Offset: 0x000CB378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542033, XrefRangeEnd = 542036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_Content(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Content_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x000CD1F4 File Offset: 0x000CB3F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542036, XrefRangeEnd = 542042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_Model(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Model_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000CD270 File Offset: 0x000CB470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542042, XrefRangeEnd = 542045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_Order(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Order_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x000CD2EC File Offset: 0x000CB4EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542045, XrefRangeEnd = 542063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_DtType(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtType_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000CD368 File Offset: 0x000CB568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542063, XrefRangeEnd = 542076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_DtValues(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000CD3E4 File Offset: 0x000CB5E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542076, XrefRangeEnd = 542081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_DtMaxLength(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000CD460 File Offset: 0x000CB660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542081, XrefRangeEnd = 542086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElementType_DtMinLength(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000CD4DC File Offset: 0x000CB6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542086, XrefRangeEnd = 542117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BeginElementType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BeginElementType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x000CD528 File Offset: 0x000CB728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542117, XrefRangeEnd = 542174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndElementType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndElementType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000CD574 File Offset: 0x000CB774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542174, XrefRangeEnd = 542185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitAttributeType(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitAttributeType_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000CD5D8 File Offset: 0x000CB7D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542185, XrefRangeEnd = 542201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_Name(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Name_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000CD654 File Offset: 0x000CB854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542201, XrefRangeEnd = 542205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_Required(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Required_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000CD6D0 File Offset: 0x000CB8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542205, XrefRangeEnd = 542207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_Default(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Default_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x000CD74C File Offset: 0x000CB94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542207, XrefRangeEnd = 542228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_DtType(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtType_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x000CD7C8 File Offset: 0x000CB9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542228, XrefRangeEnd = 542241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_DtValues(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x000CD844 File Offset: 0x000CBA44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542241, XrefRangeEnd = 542246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_DtMaxLength(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000CD8C0 File Offset: 0x000CBAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542246, XrefRangeEnd = 542251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttributeType_DtMinLength(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000CD93C File Offset: 0x000CBB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542251, XrefRangeEnd = 542257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BeginAttributeType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BeginAttributeType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x000CD988 File Offset: 0x000CBB88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542257, XrefRangeEnd = 542270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndAttributeType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndAttributeType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000CD9D4 File Offset: 0x000CBBD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542270, XrefRangeEnd = 542275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitElement(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitElement_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000CDA38 File Offset: 0x000CBC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542275, XrefRangeEnd = 542292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElement_Type(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_Type_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x000CDAB4 File Offset: 0x000CBCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542292, XrefRangeEnd = 542296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElement_MinOccurs(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x000CDB30 File Offset: 0x000CBD30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542296, XrefRangeEnd = 542300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildElement_MaxOccurs(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x000CDBAC File Offset: 0x000CBDAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542300, XrefRangeEnd = 542309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndElement(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndElement_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000CDBF8 File Offset: 0x000CBDF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542309, XrefRangeEnd = 542315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitAttribute(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitAttribute_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000CDC5C File Offset: 0x000CBE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542315, XrefRangeEnd = 542324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttribute_Type(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Type_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x000CDCD8 File Offset: 0x000CBED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542324, XrefRangeEnd = 542328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttribute_Required(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Required_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x000CDD54 File Offset: 0x000CBF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542328, XrefRangeEnd = 542330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildAttribute_Default(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Default_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000CDDD0 File Offset: 0x000CBFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542330, XrefRangeEnd = 542377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BeginAttribute(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BeginAttribute_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000CDE1C File Offset: 0x000CC01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542377, XrefRangeEnd = 542379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndAttribute(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndAttribute_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000CDE68 File Offset: 0x000CC068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542379, XrefRangeEnd = 542393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitGroup(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitGroup_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000CDECC File Offset: 0x000CC0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542393, XrefRangeEnd = 542401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildGroup_Order(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_Order_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000CDF48 File Offset: 0x000CC148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542401, XrefRangeEnd = 542405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildGroup_MinOccurs(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000CDFC4 File Offset: 0x000CC1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542405, XrefRangeEnd = 542409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_BuildGroup_MaxOccurs(XdrBuilder builder, Object obj, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000CE040 File Offset: 0x000CC240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542409, XrefRangeEnd = 542436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndGroup(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndGroup_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x000CE08C File Offset: 0x000CC28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542436, XrefRangeEnd = 542446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitElementDtType(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitElementDtType_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x000CE0F0 File Offset: 0x000CC2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542446, XrefRangeEnd = 542458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndElementDtType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndElementDtType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x000CE13C File Offset: 0x000CC33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542458, XrefRangeEnd = 542463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_InitAttributeDtType(XdrBuilder builder, Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_InitAttributeDtType_Private_Static_Void_XdrBuilder_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x000CE1A0 File Offset: 0x000CC3A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542463, XrefRangeEnd = 542474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void XDR_EndAttributeDtType(XdrBuilder builder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_EndAttributeDtType_Private_Static_Void_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x000CE1EC File Offset: 0x000CC3EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 542483, RefRangeEnd = 542484, XrefRangeStart = 542474, XrefRangeEnd = 542483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNextState(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x000CE254 File Offset: 0x000CC454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542484, XrefRangeEnd = 542485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSkipableElement(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x000CE2BC File Offset: 0x000CC4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542485, XrefRangeEnd = 542488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSkipableAttribute(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsSkipableAttribute_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x000CE324 File Offset: 0x000CC524
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542491, RefRangeEnd = 542493, XrefRangeStart = 542488, XrefRangeEnd = 542491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetOrder(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_GetOrder_Private_Int32_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x000CE38C File Offset: 0x000CC58C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542505, RefRangeEnd = 542507, XrefRangeStart = 542493, XrefRangeEnd = 542505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddOrder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_AddOrder_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x000CE3D0 File Offset: 0x000CC5D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542520, RefRangeEnd = 542522, XrefRangeStart = 542507, XrefRangeEnd = 542520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsYes(Object obj, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsYes_Private_Static_Boolean_Object_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x000CE440 File Offset: 0x000CC640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542534, RefRangeEnd = 542536, XrefRangeStart = 542522, XrefRangeEnd = 542534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ParseMinOccurs(Object obj, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ParseMinOccurs_Private_Static_UInt32_Object_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000CE4B0 File Offset: 0x000CC6B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542551, RefRangeEnd = 542553, XrefRangeStart = 542536, XrefRangeEnd = 542551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ParseMaxOccurs(Object obj, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ParseMaxOccurs_Private_Static_UInt32_Object_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x000CE520 File Offset: 0x000CC720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542553, XrefRangeEnd = 542556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void HandleMinMax(ParticleContentValidator pContent, uint cMin, uint cMax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pContent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMin;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_HandleMinMax_Private_Static_Void_ParticleContentValidator_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x000CE590 File Offset: 0x000CC790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542571, RefRangeEnd = 542573, XrefRangeStart = 542556, XrefRangeEnd = 542571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ParseDtMaxLength(ref uint cVal, Object obj, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cVal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ParseDtMaxLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000CE608 File Offset: 0x000CC808
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542588, RefRangeEnd = 542590, XrefRangeStart = 542573, XrefRangeEnd = 542588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ParseDtMinLength(ref uint cVal, Object obj, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cVal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ParseDtMinLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000CE680 File Offset: 0x000CC880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542590, XrefRangeEnd = 542593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompareMinMaxLength(uint cMin, uint cMax, XdrBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_CompareMinMaxLength_Private_Static_Void_UInt32_UInt32_XdrBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000CE6F0 File Offset: 0x000CC8F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542593, XrefRangeEnd = 542595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ParseInteger(string str, ref uint n)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_ParseInteger_Private_Static_Boolean_String_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x000CE75C File Offset: 0x000CC95C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 542601, RefRangeEnd = 542602, XrefRangeStart = 542595, XrefRangeEnd = 542601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void XDR_CheckAttributeDefault(XdrBuilder.DeclBaseInfo decl, SchemaAttDef pAttdef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pAttdef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_XDR_CheckAttributeDefault_Private_Void_DeclBaseInfo_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x000CE7D0 File Offset: 0x000CC9D0
		[CallerCount(0)]
		public unsafe void SetAttributePresence(SchemaAttDef pAttdef, bool fRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pAttdef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_SetAttributePresence_Private_Void_SchemaAttDef_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000CE83C File Offset: 0x000CCA3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 542605, RefRangeEnd = 542606, XrefRangeStart = 542602, XrefRangeEnd = 542605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetContent(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_GetContent_Private_Int32_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x000CE8A4 File Offset: 0x000CCAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542606, XrefRangeEnd = 542609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetModel(XmlQualifiedName qname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(qname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_GetModel_Private_Boolean_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x000CE90C File Offset: 0x000CCB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 542609, XrefRangeEnd = 542622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaDatatype CheckDatatype(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_CheckDatatype_Private_XmlSchemaDatatype_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr3) : null;
			}
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x000CE97C File Offset: 0x000CCB7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542625, RefRangeEnd = 542627, XrefRangeStart = 542622, XrefRangeEnd = 542625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckDefaultAttValue(SchemaAttDef attDef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attDef);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_CheckDefaultAttValue_Private_Void_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x000CE9D8 File Offset: 0x000CCBD8
		[CallerCount(0)]
		public unsafe bool IsGlobal(int flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_IsGlobal_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x000CEA3C File Offset: 0x000CCC3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 542633, RefRangeEnd = 542634, XrefRangeStart = 542627, XrefRangeEnd = 542633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, Il2CppStringArray args, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000CEAC0 File Offset: 0x000CCCC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542637, RefRangeEnd = 542639, XrefRangeStart = 542634, XrefRangeEnd = 542637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000CEB1C File Offset: 0x000CCD1C
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 542645, RefRangeEnd = 542684, XrefRangeStart = 542639, XrefRangeEnd = 542645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(string code, string msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(code);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(msg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000CEB90 File Offset: 0x000CCD90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 542693, RefRangeEnd = 542695, XrefRangeStart = 542684, XrefRangeEnd = 542693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref severity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000CEBFC File Offset: 0x000CCDFC
		// Note: this type is marked as 'beforefieldinit'.
		static XdrBuilder()
		{
			Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XdrBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr);
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Root_Element");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_SubElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Root_SubElements");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_SubElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_ElementType_SubElements");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_SubElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_AttributeType_SubElements");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_SubElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Group_SubElements");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Root_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_ElementType_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_AttributeType_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Element_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Element_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Attribute_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Attribute_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_Group_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementDataType_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_ElementDataType_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeDataType_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_XDR_AttributeDataType_Attributes");
			XdrBuilder.NativeFieldInfoPtr_S_SchemaEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "S_SchemaEntries");
			XdrBuilder.NativeFieldInfoPtr__SchemaInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_SchemaInfo");
			XdrBuilder.NativeFieldInfoPtr__TargetNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_TargetNamespace");
			XdrBuilder.NativeFieldInfoPtr__reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_reader");
			XdrBuilder.NativeFieldInfoPtr_positionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "positionInfo");
			XdrBuilder.NativeFieldInfoPtr__contentValidator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_contentValidator");
			XdrBuilder.NativeFieldInfoPtr__CurState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_CurState");
			XdrBuilder.NativeFieldInfoPtr__NextState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_NextState");
			XdrBuilder.NativeFieldInfoPtr__StateHistory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_StateHistory");
			XdrBuilder.NativeFieldInfoPtr__GroupStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_GroupStack");
			XdrBuilder.NativeFieldInfoPtr__XdrName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_XdrName");
			XdrBuilder.NativeFieldInfoPtr__XdrPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_XdrPrefix");
			XdrBuilder.NativeFieldInfoPtr__ElementDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_ElementDef");
			XdrBuilder.NativeFieldInfoPtr__GroupDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_GroupDef");
			XdrBuilder.NativeFieldInfoPtr__AttributeDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_AttributeDef");
			XdrBuilder.NativeFieldInfoPtr__UndefinedAttributeTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_UndefinedAttributeTypes");
			XdrBuilder.NativeFieldInfoPtr__BaseDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_BaseDecl");
			XdrBuilder.NativeFieldInfoPtr__NameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_NameTable");
			XdrBuilder.NativeFieldInfoPtr__SchemaNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_SchemaNames");
			XdrBuilder.NativeFieldInfoPtr__CurNsMgr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_CurNsMgr");
			XdrBuilder.NativeFieldInfoPtr__Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_Text");
			XdrBuilder.NativeFieldInfoPtr_validationEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "validationEventHandler");
			XdrBuilder.NativeFieldInfoPtr__UndeclaredElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "_UndeclaredElements");
			XdrBuilder.NativeFieldInfoPtr_xmlResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "xmlResolver");
			XdrBuilder.NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_SchemaInfo_String_XmlNameTable_SchemaNames_ValidationEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668313);
			XdrBuilder.NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668314);
			XdrBuilder.NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668315);
			XdrBuilder.NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668316);
			XdrBuilder.NativeMethodInfoPtr_LoadSchema_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668317);
			XdrBuilder.NativeMethodInfoPtr_IsXdrSchema_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668318);
			XdrBuilder.NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668319);
			XdrBuilder.NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668320);
			XdrBuilder.NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668321);
			XdrBuilder.NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668322);
			XdrBuilder.NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668323);
			XdrBuilder.NativeMethodInfoPtr_Push_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668324);
			XdrBuilder.NativeMethodInfoPtr_Pop_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668325);
			XdrBuilder.NativeMethodInfoPtr_PushGroupInfo_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668326);
			XdrBuilder.NativeMethodInfoPtr_PopGroupInfo_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668327);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitRoot_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668328);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildRoot_Name_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668329);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildRoot_ID_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668330);
			XdrBuilder.NativeMethodInfoPtr_XDR_BeginRoot_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668331);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndRoot_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668332);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitElementType_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668333);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Name_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668334);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Content_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668335);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Model_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668336);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_Order_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668337);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtType_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668338);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668339);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668340);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElementType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668341);
			XdrBuilder.NativeMethodInfoPtr_XDR_BeginElementType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668342);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndElementType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668343);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitAttributeType_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668344);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Name_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668345);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Required_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668346);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_Default_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668347);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtType_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668348);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668349);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668350);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttributeType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668351);
			XdrBuilder.NativeMethodInfoPtr_XDR_BeginAttributeType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668352);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndAttributeType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668353);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitElement_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668354);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_Type_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668355);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668356);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildElement_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668357);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndElement_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668358);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitAttribute_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668359);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Type_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668360);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Required_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668361);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildAttribute_Default_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668362);
			XdrBuilder.NativeMethodInfoPtr_XDR_BeginAttribute_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668363);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndAttribute_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668364);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitGroup_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668365);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_Order_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668366);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668367);
			XdrBuilder.NativeMethodInfoPtr_XDR_BuildGroup_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668368);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndGroup_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668369);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitElementDtType_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668370);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndElementDtType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668371);
			XdrBuilder.NativeMethodInfoPtr_XDR_InitAttributeDtType_Private_Static_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668372);
			XdrBuilder.NativeMethodInfoPtr_XDR_EndAttributeDtType_Private_Static_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668373);
			XdrBuilder.NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668374);
			XdrBuilder.NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668375);
			XdrBuilder.NativeMethodInfoPtr_IsSkipableAttribute_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668376);
			XdrBuilder.NativeMethodInfoPtr_GetOrder_Private_Int32_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668377);
			XdrBuilder.NativeMethodInfoPtr_AddOrder_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668378);
			XdrBuilder.NativeMethodInfoPtr_IsYes_Private_Static_Boolean_Object_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668379);
			XdrBuilder.NativeMethodInfoPtr_ParseMinOccurs_Private_Static_UInt32_Object_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668380);
			XdrBuilder.NativeMethodInfoPtr_ParseMaxOccurs_Private_Static_UInt32_Object_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668381);
			XdrBuilder.NativeMethodInfoPtr_HandleMinMax_Private_Static_Void_ParticleContentValidator_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668382);
			XdrBuilder.NativeMethodInfoPtr_ParseDtMaxLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668383);
			XdrBuilder.NativeMethodInfoPtr_ParseDtMinLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668384);
			XdrBuilder.NativeMethodInfoPtr_CompareMinMaxLength_Private_Static_Void_UInt32_UInt32_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668385);
			XdrBuilder.NativeMethodInfoPtr_ParseInteger_Private_Static_Boolean_String_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668386);
			XdrBuilder.NativeMethodInfoPtr_XDR_CheckAttributeDefault_Private_Void_DeclBaseInfo_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668387);
			XdrBuilder.NativeMethodInfoPtr_SetAttributePresence_Private_Void_SchemaAttDef_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668388);
			XdrBuilder.NativeMethodInfoPtr_GetContent_Private_Int32_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668389);
			XdrBuilder.NativeMethodInfoPtr_GetModel_Private_Boolean_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668390);
			XdrBuilder.NativeMethodInfoPtr_CheckDatatype_Private_XmlSchemaDatatype_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668391);
			XdrBuilder.NativeMethodInfoPtr_CheckDefaultAttValue_Private_Void_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668392);
			XdrBuilder.NativeMethodInfoPtr_IsGlobal_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668393);
			XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668394);
			XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668395);
			XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668396);
			XdrBuilder.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, 100668397);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000CF5B4 File Offset: 0x000CD7B4
		public XdrBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002618 RID: 9752 RVA: 0x000CF5C0 File Offset: 0x000CD7C0
		// (set) Token: 0x06002619 RID: 9753 RVA: 0x000CF5EB File Offset: 0x000CD7EB
		public unsafe static Il2CppStructArray<int> S_XDR_Root_Element
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Element, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Element, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x000CF600 File Offset: 0x000CD800
		// (set) Token: 0x0600261B RID: 9755 RVA: 0x000CF62B File Offset: 0x000CD82B
		public unsafe static Il2CppStructArray<int> S_XDR_Root_SubElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_SubElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_SubElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x000CF640 File Offset: 0x000CD840
		// (set) Token: 0x0600261D RID: 9757 RVA: 0x000CF66B File Offset: 0x000CD86B
		public unsafe static Il2CppStructArray<int> S_XDR_ElementType_SubElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_SubElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_SubElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x000CF680 File Offset: 0x000CD880
		// (set) Token: 0x0600261F RID: 9759 RVA: 0x000CF6AB File Offset: 0x000CD8AB
		public unsafe static Il2CppStructArray<int> S_XDR_AttributeType_SubElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_SubElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_SubElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x000CF6C0 File Offset: 0x000CD8C0
		// (set) Token: 0x06002621 RID: 9761 RVA: 0x000CF6EB File Offset: 0x000CD8EB
		public unsafe static Il2CppStructArray<int> S_XDR_Group_SubElements
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_SubElements, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_SubElements, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06002622 RID: 9762 RVA: 0x000CF700 File Offset: 0x000CD900
		// (set) Token: 0x06002623 RID: 9763 RVA: 0x000CF72B File Offset: 0x000CD92B
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_Root_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Root_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x000CF740 File Offset: 0x000CD940
		// (set) Token: 0x06002625 RID: 9765 RVA: 0x000CF76B File Offset: 0x000CD96B
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_ElementType_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementType_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x000CF780 File Offset: 0x000CD980
		// (set) Token: 0x06002627 RID: 9767 RVA: 0x000CF7AB File Offset: 0x000CD9AB
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_AttributeType_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeType_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x000CF7C0 File Offset: 0x000CD9C0
		// (set) Token: 0x06002629 RID: 9769 RVA: 0x000CF7EB File Offset: 0x000CD9EB
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_Element_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Element_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Element_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x000CF800 File Offset: 0x000CDA00
		// (set) Token: 0x0600262B RID: 9771 RVA: 0x000CF82B File Offset: 0x000CDA2B
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_Attribute_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Attribute_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Attribute_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x000CF840 File Offset: 0x000CDA40
		// (set) Token: 0x0600262D RID: 9773 RVA: 0x000CF86B File Offset: 0x000CDA6B
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_Group_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_Group_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x000CF880 File Offset: 0x000CDA80
		// (set) Token: 0x0600262F RID: 9775 RVA: 0x000CF8AB File Offset: 0x000CDAAB
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_ElementDataType_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementDataType_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_ElementDataType_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x000CF8C0 File Offset: 0x000CDAC0
		// (set) Token: 0x06002631 RID: 9777 RVA: 0x000CF8EB File Offset: 0x000CDAEB
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> S_XDR_AttributeDataType_Attributes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeDataType_Attributes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_XDR_AttributeDataType_Attributes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x000CF900 File Offset: 0x000CDB00
		// (set) Token: 0x06002633 RID: 9779 RVA: 0x000CF92B File Offset: 0x000CDB2B
		public unsafe static Il2CppReferenceArray<XdrBuilder.XdrEntry> S_SchemaEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XdrBuilder.NativeFieldInfoPtr_S_SchemaEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrEntry>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XdrBuilder.NativeFieldInfoPtr_S_SchemaEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06002634 RID: 9780 RVA: 0x000CF940 File Offset: 0x000CDB40
		// (set) Token: 0x06002635 RID: 9781 RVA: 0x000CF974 File Offset: 0x000CDB74
		public unsafe SchemaInfo _SchemaInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__SchemaInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__SchemaInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x000CF99C File Offset: 0x000CDB9C
		// (set) Token: 0x06002637 RID: 9783 RVA: 0x000CF9C5 File Offset: 0x000CDBC5
		public unsafe string _TargetNamespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__TargetNamespace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__TargetNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06002638 RID: 9784 RVA: 0x000CF9EC File Offset: 0x000CDBEC
		// (set) Token: 0x06002639 RID: 9785 RVA: 0x000CFA20 File Offset: 0x000CDC20
		public unsafe XmlReader _reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x0600263A RID: 9786 RVA: 0x000CFA48 File Offset: 0x000CDC48
		// (set) Token: 0x0600263B RID: 9787 RVA: 0x000CFA7C File Offset: 0x000CDC7C
		public unsafe PositionInfo positionInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_positionInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PositionInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_positionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x000CFAA4 File Offset: 0x000CDCA4
		// (set) Token: 0x0600263D RID: 9789 RVA: 0x000CFAD8 File Offset: 0x000CDCD8
		public unsafe ParticleContentValidator _contentValidator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__contentValidator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleContentValidator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__contentValidator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000CFB00 File Offset: 0x000CDD00
		// (set) Token: 0x0600263F RID: 9791 RVA: 0x000CFB34 File Offset: 0x000CDD34
		public unsafe XdrBuilder.XdrEntry _CurState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__CurState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__CurState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000CFB5C File Offset: 0x000CDD5C
		// (set) Token: 0x06002641 RID: 9793 RVA: 0x000CFB90 File Offset: 0x000CDD90
		public unsafe XdrBuilder.XdrEntry _NextState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__NextState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__NextState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x000CFBB8 File Offset: 0x000CDDB8
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x000CFBEC File Offset: 0x000CDDEC
		public unsafe HWStack _StateHistory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__StateHistory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HWStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__StateHistory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000CFC14 File Offset: 0x000CDE14
		// (set) Token: 0x06002645 RID: 9797 RVA: 0x000CFC48 File Offset: 0x000CDE48
		public unsafe HWStack _GroupStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__GroupStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HWStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__GroupStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x000CFC70 File Offset: 0x000CDE70
		// (set) Token: 0x06002647 RID: 9799 RVA: 0x000CFC99 File Offset: 0x000CDE99
		public unsafe string _XdrName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__XdrName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__XdrName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x000CFCC0 File Offset: 0x000CDEC0
		// (set) Token: 0x06002649 RID: 9801 RVA: 0x000CFCE9 File Offset: 0x000CDEE9
		public unsafe string _XdrPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__XdrPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__XdrPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000CFD10 File Offset: 0x000CDF10
		// (set) Token: 0x0600264B RID: 9803 RVA: 0x000CFD44 File Offset: 0x000CDF44
		public unsafe XdrBuilder.ElementContent _ElementDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__ElementDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.ElementContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__ElementDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x000CFD6C File Offset: 0x000CDF6C
		// (set) Token: 0x0600264D RID: 9805 RVA: 0x000CFDA0 File Offset: 0x000CDFA0
		public unsafe XdrBuilder.GroupContent _GroupDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__GroupDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.GroupContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__GroupDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x000CFDC8 File Offset: 0x000CDFC8
		// (set) Token: 0x0600264F RID: 9807 RVA: 0x000CFDFC File Offset: 0x000CDFFC
		public unsafe XdrBuilder.AttributeContent _AttributeDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__AttributeDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.AttributeContent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__AttributeDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x000CFE24 File Offset: 0x000CE024
		// (set) Token: 0x06002651 RID: 9809 RVA: 0x000CFE58 File Offset: 0x000CE058
		public unsafe XdrBuilder.DeclBaseInfo _UndefinedAttributeTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__UndefinedAttributeTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.DeclBaseInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__UndefinedAttributeTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000CFE80 File Offset: 0x000CE080
		// (set) Token: 0x06002653 RID: 9811 RVA: 0x000CFEB4 File Offset: 0x000CE0B4
		public unsafe XdrBuilder.DeclBaseInfo _BaseDecl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__BaseDecl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.DeclBaseInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__BaseDecl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x000CFEDC File Offset: 0x000CE0DC
		// (set) Token: 0x06002655 RID: 9813 RVA: 0x000CFF10 File Offset: 0x000CE110
		public unsafe XmlNameTable _NameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__NameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__NameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x000CFF38 File Offset: 0x000CE138
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x000CFF6C File Offset: 0x000CE16C
		public unsafe SchemaNames _SchemaNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__SchemaNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaNames>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__SchemaNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000CFF94 File Offset: 0x000CE194
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x000CFFC8 File Offset: 0x000CE1C8
		public unsafe XmlNamespaceManager _CurNsMgr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__CurNsMgr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__CurNsMgr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x000CFFF0 File Offset: 0x000CE1F0
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x000D0019 File Offset: 0x000CE219
		public unsafe string _Text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__Text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__Text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x000D0040 File Offset: 0x000CE240
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x000D0074 File Offset: 0x000CE274
		public unsafe ValidationEventHandler validationEventHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_validationEventHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValidationEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_validationEventHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x000D009C File Offset: 0x000CE29C
		// (set) Token: 0x0600265F RID: 9823 RVA: 0x000D00D0 File Offset: 0x000CE2D0
		public unsafe Hashtable _UndeclaredElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__UndeclaredElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr__UndeclaredElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x000D00F8 File Offset: 0x000CE2F8
		// (set) Token: 0x06002661 RID: 9825 RVA: 0x000D012C File Offset: 0x000CE32C
		public unsafe XmlResolver xmlResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_xmlResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.NativeFieldInfoPtr_xmlResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001DCE RID: 7630
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Root_Element;

		// Token: 0x04001DCF RID: 7631
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Root_SubElements;

		// Token: 0x04001DD0 RID: 7632
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_ElementType_SubElements;

		// Token: 0x04001DD1 RID: 7633
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_AttributeType_SubElements;

		// Token: 0x04001DD2 RID: 7634
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Group_SubElements;

		// Token: 0x04001DD3 RID: 7635
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Root_Attributes;

		// Token: 0x04001DD4 RID: 7636
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_ElementType_Attributes;

		// Token: 0x04001DD5 RID: 7637
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_AttributeType_Attributes;

		// Token: 0x04001DD6 RID: 7638
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Element_Attributes;

		// Token: 0x04001DD7 RID: 7639
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Attribute_Attributes;

		// Token: 0x04001DD8 RID: 7640
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_Group_Attributes;

		// Token: 0x04001DD9 RID: 7641
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_ElementDataType_Attributes;

		// Token: 0x04001DDA RID: 7642
		private static readonly IntPtr NativeFieldInfoPtr_S_XDR_AttributeDataType_Attributes;

		// Token: 0x04001DDB RID: 7643
		private static readonly IntPtr NativeFieldInfoPtr_S_SchemaEntries;

		// Token: 0x04001DDC RID: 7644
		private static readonly IntPtr NativeFieldInfoPtr__SchemaInfo;

		// Token: 0x04001DDD RID: 7645
		private static readonly IntPtr NativeFieldInfoPtr__TargetNamespace;

		// Token: 0x04001DDE RID: 7646
		private static readonly IntPtr NativeFieldInfoPtr__reader;

		// Token: 0x04001DDF RID: 7647
		private static readonly IntPtr NativeFieldInfoPtr_positionInfo;

		// Token: 0x04001DE0 RID: 7648
		private static readonly IntPtr NativeFieldInfoPtr__contentValidator;

		// Token: 0x04001DE1 RID: 7649
		private static readonly IntPtr NativeFieldInfoPtr__CurState;

		// Token: 0x04001DE2 RID: 7650
		private static readonly IntPtr NativeFieldInfoPtr__NextState;

		// Token: 0x04001DE3 RID: 7651
		private static readonly IntPtr NativeFieldInfoPtr__StateHistory;

		// Token: 0x04001DE4 RID: 7652
		private static readonly IntPtr NativeFieldInfoPtr__GroupStack;

		// Token: 0x04001DE5 RID: 7653
		private static readonly IntPtr NativeFieldInfoPtr__XdrName;

		// Token: 0x04001DE6 RID: 7654
		private static readonly IntPtr NativeFieldInfoPtr__XdrPrefix;

		// Token: 0x04001DE7 RID: 7655
		private static readonly IntPtr NativeFieldInfoPtr__ElementDef;

		// Token: 0x04001DE8 RID: 7656
		private static readonly IntPtr NativeFieldInfoPtr__GroupDef;

		// Token: 0x04001DE9 RID: 7657
		private static readonly IntPtr NativeFieldInfoPtr__AttributeDef;

		// Token: 0x04001DEA RID: 7658
		private static readonly IntPtr NativeFieldInfoPtr__UndefinedAttributeTypes;

		// Token: 0x04001DEB RID: 7659
		private static readonly IntPtr NativeFieldInfoPtr__BaseDecl;

		// Token: 0x04001DEC RID: 7660
		private static readonly IntPtr NativeFieldInfoPtr__NameTable;

		// Token: 0x04001DED RID: 7661
		private static readonly IntPtr NativeFieldInfoPtr__SchemaNames;

		// Token: 0x04001DEE RID: 7662
		private static readonly IntPtr NativeFieldInfoPtr__CurNsMgr;

		// Token: 0x04001DEF RID: 7663
		private static readonly IntPtr NativeFieldInfoPtr__Text;

		// Token: 0x04001DF0 RID: 7664
		private static readonly IntPtr NativeFieldInfoPtr_validationEventHandler;

		// Token: 0x04001DF1 RID: 7665
		private static readonly IntPtr NativeFieldInfoPtr__UndeclaredElements;

		// Token: 0x04001DF2 RID: 7666
		private static readonly IntPtr NativeFieldInfoPtr_xmlResolver;

		// Token: 0x04001DF3 RID: 7667
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlReader_XmlNamespaceManager_SchemaInfo_String_XmlNameTable_SchemaNames_ValidationEventHandler_0;

		// Token: 0x04001DF4 RID: 7668
		private static readonly IntPtr NativeMethodInfoPtr_ProcessElement_Internal_Virtual_Boolean_String_String_String_0;

		// Token: 0x04001DF5 RID: 7669
		private static readonly IntPtr NativeMethodInfoPtr_ProcessAttribute_Internal_Virtual_Void_String_String_String_String_0;

		// Token: 0x04001DF6 RID: 7670
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0;

		// Token: 0x04001DF7 RID: 7671
		private static readonly IntPtr NativeMethodInfoPtr_LoadSchema_Private_Boolean_String_0;

		// Token: 0x04001DF8 RID: 7672
		private static readonly IntPtr NativeMethodInfoPtr_IsXdrSchema_Internal_Static_Boolean_String_0;

		// Token: 0x04001DF9 RID: 7673
		private static readonly IntPtr NativeMethodInfoPtr_IsContentParsed_Internal_Virtual_Boolean_0;

		// Token: 0x04001DFA RID: 7674
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMarkup_Internal_Virtual_Void_Il2CppReferenceArray_1_XmlNode_0;

		// Token: 0x04001DFB RID: 7675
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCData_Internal_Virtual_Void_String_0;

		// Token: 0x04001DFC RID: 7676
		private static readonly IntPtr NativeMethodInfoPtr_StartChildren_Internal_Virtual_Void_0;

		// Token: 0x04001DFD RID: 7677
		private static readonly IntPtr NativeMethodInfoPtr_EndChildren_Internal_Virtual_Void_0;

		// Token: 0x04001DFE RID: 7678
		private static readonly IntPtr NativeMethodInfoPtr_Push_Private_Void_0;

		// Token: 0x04001DFF RID: 7679
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Private_Void_0;

		// Token: 0x04001E00 RID: 7680
		private static readonly IntPtr NativeMethodInfoPtr_PushGroupInfo_Private_Void_0;

		// Token: 0x04001E01 RID: 7681
		private static readonly IntPtr NativeMethodInfoPtr_PopGroupInfo_Private_Void_0;

		// Token: 0x04001E02 RID: 7682
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitRoot_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E03 RID: 7683
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildRoot_Name_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E04 RID: 7684
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildRoot_ID_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E05 RID: 7685
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BeginRoot_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E06 RID: 7686
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndRoot_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E07 RID: 7687
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitElementType_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E08 RID: 7688
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_Name_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E09 RID: 7689
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_Content_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0A RID: 7690
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_Model_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0B RID: 7691
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_Order_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0C RID: 7692
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_DtType_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0D RID: 7693
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0E RID: 7694
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E0F RID: 7695
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElementType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E10 RID: 7696
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BeginElementType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E11 RID: 7697
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndElementType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E12 RID: 7698
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitAttributeType_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E13 RID: 7699
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_Name_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E14 RID: 7700
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_Required_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E15 RID: 7701
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_Default_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E16 RID: 7702
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_DtType_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E17 RID: 7703
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_DtValues_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E18 RID: 7704
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_DtMaxLength_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E19 RID: 7705
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttributeType_DtMinLength_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E1A RID: 7706
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BeginAttributeType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E1B RID: 7707
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndAttributeType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E1C RID: 7708
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitElement_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E1D RID: 7709
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElement_Type_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E1E RID: 7710
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElement_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E1F RID: 7711
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildElement_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E20 RID: 7712
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndElement_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E21 RID: 7713
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitAttribute_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E22 RID: 7714
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttribute_Type_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E23 RID: 7715
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttribute_Required_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E24 RID: 7716
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildAttribute_Default_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E25 RID: 7717
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BeginAttribute_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E26 RID: 7718
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndAttribute_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E27 RID: 7719
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitGroup_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E28 RID: 7720
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildGroup_Order_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E29 RID: 7721
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildGroup_MinOccurs_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E2A RID: 7722
		private static readonly IntPtr NativeMethodInfoPtr_XDR_BuildGroup_MaxOccurs_Private_Static_Void_XdrBuilder_Object_String_0;

		// Token: 0x04001E2B RID: 7723
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndGroup_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E2C RID: 7724
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitElementDtType_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E2D RID: 7725
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndElementDtType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E2E RID: 7726
		private static readonly IntPtr NativeMethodInfoPtr_XDR_InitAttributeDtType_Private_Static_Void_XdrBuilder_Object_0;

		// Token: 0x04001E2F RID: 7727
		private static readonly IntPtr NativeMethodInfoPtr_XDR_EndAttributeDtType_Private_Static_Void_XdrBuilder_0;

		// Token: 0x04001E30 RID: 7728
		private static readonly IntPtr NativeMethodInfoPtr_GetNextState_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x04001E31 RID: 7729
		private static readonly IntPtr NativeMethodInfoPtr_IsSkipableElement_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x04001E32 RID: 7730
		private static readonly IntPtr NativeMethodInfoPtr_IsSkipableAttribute_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x04001E33 RID: 7731
		private static readonly IntPtr NativeMethodInfoPtr_GetOrder_Private_Int32_XmlQualifiedName_0;

		// Token: 0x04001E34 RID: 7732
		private static readonly IntPtr NativeMethodInfoPtr_AddOrder_Private_Void_0;

		// Token: 0x04001E35 RID: 7733
		private static readonly IntPtr NativeMethodInfoPtr_IsYes_Private_Static_Boolean_Object_XdrBuilder_0;

		// Token: 0x04001E36 RID: 7734
		private static readonly IntPtr NativeMethodInfoPtr_ParseMinOccurs_Private_Static_UInt32_Object_XdrBuilder_0;

		// Token: 0x04001E37 RID: 7735
		private static readonly IntPtr NativeMethodInfoPtr_ParseMaxOccurs_Private_Static_UInt32_Object_XdrBuilder_0;

		// Token: 0x04001E38 RID: 7736
		private static readonly IntPtr NativeMethodInfoPtr_HandleMinMax_Private_Static_Void_ParticleContentValidator_UInt32_UInt32_0;

		// Token: 0x04001E39 RID: 7737
		private static readonly IntPtr NativeMethodInfoPtr_ParseDtMaxLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0;

		// Token: 0x04001E3A RID: 7738
		private static readonly IntPtr NativeMethodInfoPtr_ParseDtMinLength_Private_Static_Void_byref_UInt32_Object_XdrBuilder_0;

		// Token: 0x04001E3B RID: 7739
		private static readonly IntPtr NativeMethodInfoPtr_CompareMinMaxLength_Private_Static_Void_UInt32_UInt32_XdrBuilder_0;

		// Token: 0x04001E3C RID: 7740
		private static readonly IntPtr NativeMethodInfoPtr_ParseInteger_Private_Static_Boolean_String_byref_UInt32_0;

		// Token: 0x04001E3D RID: 7741
		private static readonly IntPtr NativeMethodInfoPtr_XDR_CheckAttributeDefault_Private_Void_DeclBaseInfo_SchemaAttDef_0;

		// Token: 0x04001E3E RID: 7742
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributePresence_Private_Void_SchemaAttDef_Boolean_0;

		// Token: 0x04001E3F RID: 7743
		private static readonly IntPtr NativeMethodInfoPtr_GetContent_Private_Int32_XmlQualifiedName_0;

		// Token: 0x04001E40 RID: 7744
		private static readonly IntPtr NativeMethodInfoPtr_GetModel_Private_Boolean_XmlQualifiedName_0;

		// Token: 0x04001E41 RID: 7745
		private static readonly IntPtr NativeMethodInfoPtr_CheckDatatype_Private_XmlSchemaDatatype_String_0;

		// Token: 0x04001E42 RID: 7746
		private static readonly IntPtr NativeMethodInfoPtr_CheckDefaultAttValue_Private_Void_SchemaAttDef_0;

		// Token: 0x04001E43 RID: 7747
		private static readonly IntPtr NativeMethodInfoPtr_IsGlobal_Private_Boolean_Int32_0;

		// Token: 0x04001E44 RID: 7748
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_Il2CppStringArray_XmlSeverityType_0;

		// Token: 0x04001E45 RID: 7749
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_0;

		// Token: 0x04001E46 RID: 7750
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_String_String_0;

		// Token: 0x04001E47 RID: 7751
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSchemaException_XmlSeverityType_0;

		// Token: 0x020001EC RID: 492
		public sealed class DeclBaseInfo : Object
		{
			// Token: 0x06002662 RID: 9826 RVA: 0x000D0154 File Offset: 0x000CE354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 540884, XrefRangeEnd = 540886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DeclBaseInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.DeclBaseInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002663 RID: 9827 RVA: 0x000D01A0 File Offset: 0x000CE3A0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 540900, RefRangeEnd = 540904, XrefRangeStart = 540886, XrefRangeEnd = 540900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.DeclBaseInfo.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002664 RID: 9828 RVA: 0x000D01E4 File Offset: 0x000CE3E4
			// Note: this type is marked as 'beforefieldinit'.
			static DeclBaseInfo()
			{
				Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "DeclBaseInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr);
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Name");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Prefix");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_TypeName");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_TypePrefix");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Default");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Revises = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Revises");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MaxOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_MaxOccurs");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MinOccurs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_MinOccurs");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Checking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Checking");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__ElementDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_ElementDecl");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Attdef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Attdef");
				XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, "_Next");
				XdrBuilder.DeclBaseInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, 100668399);
				XdrBuilder.DeclBaseInfo.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.DeclBaseInfo>.NativeClassPtr, 100668400);
			}

			// Token: 0x06002665 RID: 9829 RVA: 0x000021EC File Offset: 0x000003EC
			public DeclBaseInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CC3 RID: 3267
			// (get) Token: 0x06002666 RID: 9830 RVA: 0x000D0328 File Offset: 0x000CE528
			// (set) Token: 0x06002667 RID: 9831 RVA: 0x000D035C File Offset: 0x000CE55C
			public unsafe XmlQualifiedName _Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CC4 RID: 3268
			// (get) Token: 0x06002668 RID: 9832 RVA: 0x000D0384 File Offset: 0x000CE584
			// (set) Token: 0x06002669 RID: 9833 RVA: 0x000D03AD File Offset: 0x000CE5AD
			public unsafe string _Prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000CC5 RID: 3269
			// (get) Token: 0x0600266A RID: 9834 RVA: 0x000D03D4 File Offset: 0x000CE5D4
			// (set) Token: 0x0600266B RID: 9835 RVA: 0x000D0408 File Offset: 0x000CE608
			public unsafe XmlQualifiedName _TypeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypeName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypeName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CC6 RID: 3270
			// (get) Token: 0x0600266C RID: 9836 RVA: 0x000D0430 File Offset: 0x000CE630
			// (set) Token: 0x0600266D RID: 9837 RVA: 0x000D0459 File Offset: 0x000CE659
			public unsafe string _TypePrefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypePrefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__TypePrefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000CC7 RID: 3271
			// (get) Token: 0x0600266E RID: 9838 RVA: 0x000D0480 File Offset: 0x000CE680
			// (set) Token: 0x0600266F RID: 9839 RVA: 0x000D04B4 File Offset: 0x000CE6B4
			public unsafe Object _Default
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Default);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Default), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CC8 RID: 3272
			// (get) Token: 0x06002670 RID: 9840 RVA: 0x000D04DC File Offset: 0x000CE6DC
			// (set) Token: 0x06002671 RID: 9841 RVA: 0x000D0510 File Offset: 0x000CE710
			public unsafe Object _Revises
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Revises);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Revises), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CC9 RID: 3273
			// (get) Token: 0x06002672 RID: 9842 RVA: 0x000D0538 File Offset: 0x000CE738
			// (set) Token: 0x06002673 RID: 9843 RVA: 0x000D0560 File Offset: 0x000CE760
			public unsafe uint _MaxOccurs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MaxOccurs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MaxOccurs)) = value;
				}
			}

			// Token: 0x17000CCA RID: 3274
			// (get) Token: 0x06002674 RID: 9844 RVA: 0x000D0584 File Offset: 0x000CE784
			// (set) Token: 0x06002675 RID: 9845 RVA: 0x000D05AC File Offset: 0x000CE7AC
			public unsafe uint _MinOccurs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MinOccurs);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__MinOccurs)) = value;
				}
			}

			// Token: 0x17000CCB RID: 3275
			// (get) Token: 0x06002676 RID: 9846 RVA: 0x000D05D0 File Offset: 0x000CE7D0
			// (set) Token: 0x06002677 RID: 9847 RVA: 0x000D05F8 File Offset: 0x000CE7F8
			public unsafe bool _Checking
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Checking);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Checking)) = value;
				}
			}

			// Token: 0x17000CCC RID: 3276
			// (get) Token: 0x06002678 RID: 9848 RVA: 0x000D061C File Offset: 0x000CE81C
			// (set) Token: 0x06002679 RID: 9849 RVA: 0x000D0650 File Offset: 0x000CE850
			public unsafe SchemaElementDecl _ElementDecl
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__ElementDecl);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__ElementDecl), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CCD RID: 3277
			// (get) Token: 0x0600267A RID: 9850 RVA: 0x000D0678 File Offset: 0x000CE878
			// (set) Token: 0x0600267B RID: 9851 RVA: 0x000D06AC File Offset: 0x000CE8AC
			public unsafe SchemaAttDef _Attdef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Attdef);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Attdef), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CCE RID: 3278
			// (get) Token: 0x0600267C RID: 9852 RVA: 0x000D06D4 File Offset: 0x000CE8D4
			// (set) Token: 0x0600267D RID: 9853 RVA: 0x000D0708 File Offset: 0x000CE908
			public unsafe XdrBuilder.DeclBaseInfo _Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.DeclBaseInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.DeclBaseInfo.NativeFieldInfoPtr__Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E48 RID: 7752
			private static readonly IntPtr NativeFieldInfoPtr__Name;

			// Token: 0x04001E49 RID: 7753
			private static readonly IntPtr NativeFieldInfoPtr__Prefix;

			// Token: 0x04001E4A RID: 7754
			private static readonly IntPtr NativeFieldInfoPtr__TypeName;

			// Token: 0x04001E4B RID: 7755
			private static readonly IntPtr NativeFieldInfoPtr__TypePrefix;

			// Token: 0x04001E4C RID: 7756
			private static readonly IntPtr NativeFieldInfoPtr__Default;

			// Token: 0x04001E4D RID: 7757
			private static readonly IntPtr NativeFieldInfoPtr__Revises;

			// Token: 0x04001E4E RID: 7758
			private static readonly IntPtr NativeFieldInfoPtr__MaxOccurs;

			// Token: 0x04001E4F RID: 7759
			private static readonly IntPtr NativeFieldInfoPtr__MinOccurs;

			// Token: 0x04001E50 RID: 7760
			private static readonly IntPtr NativeFieldInfoPtr__Checking;

			// Token: 0x04001E51 RID: 7761
			private static readonly IntPtr NativeFieldInfoPtr__ElementDecl;

			// Token: 0x04001E52 RID: 7762
			private static readonly IntPtr NativeFieldInfoPtr__Attdef;

			// Token: 0x04001E53 RID: 7763
			private static readonly IntPtr NativeFieldInfoPtr__Next;

			// Token: 0x04001E54 RID: 7764
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04001E55 RID: 7765
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;
		}

		// Token: 0x020001ED RID: 493
		public sealed class GroupContent : Object
		{
			// Token: 0x0600267E RID: 9854 RVA: 0x000D0730 File Offset: 0x000CE930
			[CallerCount(0)]
			public unsafe static void Copy(XdrBuilder.GroupContent from, XdrBuilder.GroupContent to)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(from);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(to);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.GroupContent.NativeMethodInfoPtr_Copy_Internal_Static_Void_GroupContent_GroupContent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600267F RID: 9855 RVA: 0x000D0794 File Offset: 0x000CE994
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 540904, XrefRangeEnd = 540908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static XdrBuilder.GroupContent Copy(XdrBuilder.GroupContent other)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.GroupContent.NativeMethodInfoPtr_Copy_Internal_Static_GroupContent_GroupContent_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XdrBuilder.GroupContent>(intPtr3) : null;
				}
			}

			// Token: 0x06002680 RID: 9856 RVA: 0x000D07F4 File Offset: 0x000CE9F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GroupContent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.GroupContent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002681 RID: 9857 RVA: 0x000D0840 File Offset: 0x000CEA40
			// Note: this type is marked as 'beforefieldinit'.
			static GroupContent()
			{
				Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "GroupContent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr);
				XdrBuilder.GroupContent.NativeFieldInfoPtr__MinVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, "_MinVal");
				XdrBuilder.GroupContent.NativeFieldInfoPtr__MaxVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, "_MaxVal");
				XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMaxAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, "_HasMaxAttr");
				XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMinAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, "_HasMinAttr");
				XdrBuilder.GroupContent.NativeFieldInfoPtr__Order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, "_Order");
				XdrBuilder.GroupContent.NativeMethodInfoPtr_Copy_Internal_Static_Void_GroupContent_GroupContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, 100668401);
				XdrBuilder.GroupContent.NativeMethodInfoPtr_Copy_Internal_Static_GroupContent_GroupContent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, 100668402);
				XdrBuilder.GroupContent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.GroupContent>.NativeClassPtr, 100668403);
			}

			// Token: 0x06002682 RID: 9858 RVA: 0x000021EC File Offset: 0x000003EC
			public GroupContent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CCF RID: 3279
			// (get) Token: 0x06002683 RID: 9859 RVA: 0x000D090C File Offset: 0x000CEB0C
			// (set) Token: 0x06002684 RID: 9860 RVA: 0x000D0934 File Offset: 0x000CEB34
			public unsafe uint _MinVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__MinVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__MinVal)) = value;
				}
			}

			// Token: 0x17000CD0 RID: 3280
			// (get) Token: 0x06002685 RID: 9861 RVA: 0x000D0958 File Offset: 0x000CEB58
			// (set) Token: 0x06002686 RID: 9862 RVA: 0x000D0980 File Offset: 0x000CEB80
			public unsafe uint _MaxVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__MaxVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__MaxVal)) = value;
				}
			}

			// Token: 0x17000CD1 RID: 3281
			// (get) Token: 0x06002687 RID: 9863 RVA: 0x000D09A4 File Offset: 0x000CEBA4
			// (set) Token: 0x06002688 RID: 9864 RVA: 0x000D09CC File Offset: 0x000CEBCC
			public unsafe bool _HasMaxAttr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMaxAttr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMaxAttr)) = value;
				}
			}

			// Token: 0x17000CD2 RID: 3282
			// (get) Token: 0x06002689 RID: 9865 RVA: 0x000D09F0 File Offset: 0x000CEBF0
			// (set) Token: 0x0600268A RID: 9866 RVA: 0x000D0A18 File Offset: 0x000CEC18
			public unsafe bool _HasMinAttr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMinAttr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__HasMinAttr)) = value;
				}
			}

			// Token: 0x17000CD3 RID: 3283
			// (get) Token: 0x0600268B RID: 9867 RVA: 0x000D0A3C File Offset: 0x000CEC3C
			// (set) Token: 0x0600268C RID: 9868 RVA: 0x000D0A64 File Offset: 0x000CEC64
			public unsafe int _Order
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__Order);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.GroupContent.NativeFieldInfoPtr__Order)) = value;
				}
			}

			// Token: 0x04001E56 RID: 7766
			private static readonly IntPtr NativeFieldInfoPtr__MinVal;

			// Token: 0x04001E57 RID: 7767
			private static readonly IntPtr NativeFieldInfoPtr__MaxVal;

			// Token: 0x04001E58 RID: 7768
			private static readonly IntPtr NativeFieldInfoPtr__HasMaxAttr;

			// Token: 0x04001E59 RID: 7769
			private static readonly IntPtr NativeFieldInfoPtr__HasMinAttr;

			// Token: 0x04001E5A RID: 7770
			private static readonly IntPtr NativeFieldInfoPtr__Order;

			// Token: 0x04001E5B RID: 7771
			private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Static_Void_GroupContent_GroupContent_0;

			// Token: 0x04001E5C RID: 7772
			private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Static_GroupContent_GroupContent_0;

			// Token: 0x04001E5D RID: 7773
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001EE RID: 494
		public sealed class ElementContent : Object
		{
			// Token: 0x0600268D RID: 9869 RVA: 0x000D0A88 File Offset: 0x000CEC88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ElementContent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.ElementContent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600268E RID: 9870 RVA: 0x000D0AD4 File Offset: 0x000CECD4
			// Note: this type is marked as 'beforefieldinit'.
			static ElementContent()
			{
				Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "ElementContent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr);
				XdrBuilder.ElementContent.NativeFieldInfoPtr__ElementDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_ElementDecl");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__ContentAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_ContentAttr");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__OrderAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_OrderAttr");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__MasterGroupRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_MasterGroupRequired");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__ExistTerminal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_ExistTerminal");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__AllowDataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_AllowDataType");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__HasDataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_HasDataType");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__HasType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_HasType");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__EnumerationRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_EnumerationRequired");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__MinVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_MinVal");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_MaxVal");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_MaxLength");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__MinLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_MinLength");
				XdrBuilder.ElementContent.NativeFieldInfoPtr__AttDefList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, "_AttDefList");
				XdrBuilder.ElementContent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.ElementContent>.NativeClassPtr, 100668404);
			}

			// Token: 0x0600268F RID: 9871 RVA: 0x000021EC File Offset: 0x000003EC
			public ElementContent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CD4 RID: 3284
			// (get) Token: 0x06002690 RID: 9872 RVA: 0x000D0C2C File Offset: 0x000CEE2C
			// (set) Token: 0x06002691 RID: 9873 RVA: 0x000D0C60 File Offset: 0x000CEE60
			public unsafe SchemaElementDecl _ElementDecl
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ElementDecl);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaElementDecl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ElementDecl), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD5 RID: 3285
			// (get) Token: 0x06002692 RID: 9874 RVA: 0x000D0C88 File Offset: 0x000CEE88
			// (set) Token: 0x06002693 RID: 9875 RVA: 0x000D0CB0 File Offset: 0x000CEEB0
			public unsafe int _ContentAttr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ContentAttr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ContentAttr)) = value;
				}
			}

			// Token: 0x17000CD6 RID: 3286
			// (get) Token: 0x06002694 RID: 9876 RVA: 0x000D0CD4 File Offset: 0x000CEED4
			// (set) Token: 0x06002695 RID: 9877 RVA: 0x000D0CFC File Offset: 0x000CEEFC
			public unsafe int _OrderAttr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__OrderAttr);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__OrderAttr)) = value;
				}
			}

			// Token: 0x17000CD7 RID: 3287
			// (get) Token: 0x06002696 RID: 9878 RVA: 0x000D0D20 File Offset: 0x000CEF20
			// (set) Token: 0x06002697 RID: 9879 RVA: 0x000D0D48 File Offset: 0x000CEF48
			public unsafe bool _MasterGroupRequired
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MasterGroupRequired);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MasterGroupRequired)) = value;
				}
			}

			// Token: 0x17000CD8 RID: 3288
			// (get) Token: 0x06002698 RID: 9880 RVA: 0x000D0D6C File Offset: 0x000CEF6C
			// (set) Token: 0x06002699 RID: 9881 RVA: 0x000D0D94 File Offset: 0x000CEF94
			public unsafe bool _ExistTerminal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ExistTerminal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__ExistTerminal)) = value;
				}
			}

			// Token: 0x17000CD9 RID: 3289
			// (get) Token: 0x0600269A RID: 9882 RVA: 0x000D0DB8 File Offset: 0x000CEFB8
			// (set) Token: 0x0600269B RID: 9883 RVA: 0x000D0DE0 File Offset: 0x000CEFE0
			public unsafe bool _AllowDataType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__AllowDataType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__AllowDataType)) = value;
				}
			}

			// Token: 0x17000CDA RID: 3290
			// (get) Token: 0x0600269C RID: 9884 RVA: 0x000D0E04 File Offset: 0x000CF004
			// (set) Token: 0x0600269D RID: 9885 RVA: 0x000D0E2C File Offset: 0x000CF02C
			public unsafe bool _HasDataType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__HasDataType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__HasDataType)) = value;
				}
			}

			// Token: 0x17000CDB RID: 3291
			// (get) Token: 0x0600269E RID: 9886 RVA: 0x000D0E50 File Offset: 0x000CF050
			// (set) Token: 0x0600269F RID: 9887 RVA: 0x000D0E78 File Offset: 0x000CF078
			public unsafe bool _HasType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__HasType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__HasType)) = value;
				}
			}

			// Token: 0x17000CDC RID: 3292
			// (get) Token: 0x060026A0 RID: 9888 RVA: 0x000D0E9C File Offset: 0x000CF09C
			// (set) Token: 0x060026A1 RID: 9889 RVA: 0x000D0EC4 File Offset: 0x000CF0C4
			public unsafe bool _EnumerationRequired
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__EnumerationRequired);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__EnumerationRequired)) = value;
				}
			}

			// Token: 0x17000CDD RID: 3293
			// (get) Token: 0x060026A2 RID: 9890 RVA: 0x000D0EE8 File Offset: 0x000CF0E8
			// (set) Token: 0x060026A3 RID: 9891 RVA: 0x000D0F10 File Offset: 0x000CF110
			public unsafe uint _MinVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MinVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MinVal)) = value;
				}
			}

			// Token: 0x17000CDE RID: 3294
			// (get) Token: 0x060026A4 RID: 9892 RVA: 0x000D0F34 File Offset: 0x000CF134
			// (set) Token: 0x060026A5 RID: 9893 RVA: 0x000D0F5C File Offset: 0x000CF15C
			public unsafe uint _MaxVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxVal)) = value;
				}
			}

			// Token: 0x17000CDF RID: 3295
			// (get) Token: 0x060026A6 RID: 9894 RVA: 0x000D0F80 File Offset: 0x000CF180
			// (set) Token: 0x060026A7 RID: 9895 RVA: 0x000D0FA8 File Offset: 0x000CF1A8
			public unsafe uint _MaxLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MaxLength)) = value;
				}
			}

			// Token: 0x17000CE0 RID: 3296
			// (get) Token: 0x060026A8 RID: 9896 RVA: 0x000D0FCC File Offset: 0x000CF1CC
			// (set) Token: 0x060026A9 RID: 9897 RVA: 0x000D0FF4 File Offset: 0x000CF1F4
			public unsafe uint _MinLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MinLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__MinLength)) = value;
				}
			}

			// Token: 0x17000CE1 RID: 3297
			// (get) Token: 0x060026AA RID: 9898 RVA: 0x000D1018 File Offset: 0x000CF218
			// (set) Token: 0x060026AB RID: 9899 RVA: 0x000D104C File Offset: 0x000CF24C
			public unsafe Hashtable _AttDefList
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__AttDefList);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.ElementContent.NativeFieldInfoPtr__AttDefList), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E5E RID: 7774
			private static readonly IntPtr NativeFieldInfoPtr__ElementDecl;

			// Token: 0x04001E5F RID: 7775
			private static readonly IntPtr NativeFieldInfoPtr__ContentAttr;

			// Token: 0x04001E60 RID: 7776
			private static readonly IntPtr NativeFieldInfoPtr__OrderAttr;

			// Token: 0x04001E61 RID: 7777
			private static readonly IntPtr NativeFieldInfoPtr__MasterGroupRequired;

			// Token: 0x04001E62 RID: 7778
			private static readonly IntPtr NativeFieldInfoPtr__ExistTerminal;

			// Token: 0x04001E63 RID: 7779
			private static readonly IntPtr NativeFieldInfoPtr__AllowDataType;

			// Token: 0x04001E64 RID: 7780
			private static readonly IntPtr NativeFieldInfoPtr__HasDataType;

			// Token: 0x04001E65 RID: 7781
			private static readonly IntPtr NativeFieldInfoPtr__HasType;

			// Token: 0x04001E66 RID: 7782
			private static readonly IntPtr NativeFieldInfoPtr__EnumerationRequired;

			// Token: 0x04001E67 RID: 7783
			private static readonly IntPtr NativeFieldInfoPtr__MinVal;

			// Token: 0x04001E68 RID: 7784
			private static readonly IntPtr NativeFieldInfoPtr__MaxVal;

			// Token: 0x04001E69 RID: 7785
			private static readonly IntPtr NativeFieldInfoPtr__MaxLength;

			// Token: 0x04001E6A RID: 7786
			private static readonly IntPtr NativeFieldInfoPtr__MinLength;

			// Token: 0x04001E6B RID: 7787
			private static readonly IntPtr NativeFieldInfoPtr__AttDefList;

			// Token: 0x04001E6C RID: 7788
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001EF RID: 495
		public sealed class AttributeContent : Object
		{
			// Token: 0x060026AC RID: 9900 RVA: 0x000D1074 File Offset: 0x000CF274
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeContent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.AttributeContent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026AD RID: 9901 RVA: 0x000D10C0 File Offset: 0x000CF2C0
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeContent()
			{
				Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "AttributeContent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr);
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__AttDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_AttDef");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_Name");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__Prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_Prefix");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__Required = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_Required");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_MinVal");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_MaxVal");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_MaxLength");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_MinLength");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__EnumerationRequired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_EnumerationRequired");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__HasDataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_HasDataType");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__Global = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_Global");
				XdrBuilder.AttributeContent.NativeFieldInfoPtr__Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, "_Default");
				XdrBuilder.AttributeContent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.AttributeContent>.NativeClassPtr, 100668405);
			}

			// Token: 0x060026AE RID: 9902 RVA: 0x000021EC File Offset: 0x000003EC
			public AttributeContent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CE2 RID: 3298
			// (get) Token: 0x060026AF RID: 9903 RVA: 0x000D11F0 File Offset: 0x000CF3F0
			// (set) Token: 0x060026B0 RID: 9904 RVA: 0x000D1224 File Offset: 0x000CF424
			public unsafe SchemaAttDef _AttDef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__AttDef);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SchemaAttDef>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__AttDef), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CE3 RID: 3299
			// (get) Token: 0x060026B1 RID: 9905 RVA: 0x000D124C File Offset: 0x000CF44C
			// (set) Token: 0x060026B2 RID: 9906 RVA: 0x000D1280 File Offset: 0x000CF480
			public unsafe XmlQualifiedName _Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Name);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Name), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CE4 RID: 3300
			// (get) Token: 0x060026B3 RID: 9907 RVA: 0x000D12A8 File Offset: 0x000CF4A8
			// (set) Token: 0x060026B4 RID: 9908 RVA: 0x000D12D1 File Offset: 0x000CF4D1
			public unsafe string _Prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000CE5 RID: 3301
			// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000D12F8 File Offset: 0x000CF4F8
			// (set) Token: 0x060026B6 RID: 9910 RVA: 0x000D1320 File Offset: 0x000CF520
			public unsafe bool _Required
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Required);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Required)) = value;
				}
			}

			// Token: 0x17000CE6 RID: 3302
			// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000D1344 File Offset: 0x000CF544
			// (set) Token: 0x060026B8 RID: 9912 RVA: 0x000D136C File Offset: 0x000CF56C
			public unsafe uint _MinVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinVal)) = value;
				}
			}

			// Token: 0x17000CE7 RID: 3303
			// (get) Token: 0x060026B9 RID: 9913 RVA: 0x000D1390 File Offset: 0x000CF590
			// (set) Token: 0x060026BA RID: 9914 RVA: 0x000D13B8 File Offset: 0x000CF5B8
			public unsafe uint _MaxVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxVal)) = value;
				}
			}

			// Token: 0x17000CE8 RID: 3304
			// (get) Token: 0x060026BB RID: 9915 RVA: 0x000D13DC File Offset: 0x000CF5DC
			// (set) Token: 0x060026BC RID: 9916 RVA: 0x000D1404 File Offset: 0x000CF604
			public unsafe uint _MaxLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MaxLength)) = value;
				}
			}

			// Token: 0x17000CE9 RID: 3305
			// (get) Token: 0x060026BD RID: 9917 RVA: 0x000D1428 File Offset: 0x000CF628
			// (set) Token: 0x060026BE RID: 9918 RVA: 0x000D1450 File Offset: 0x000CF650
			public unsafe uint _MinLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__MinLength)) = value;
				}
			}

			// Token: 0x17000CEA RID: 3306
			// (get) Token: 0x060026BF RID: 9919 RVA: 0x000D1474 File Offset: 0x000CF674
			// (set) Token: 0x060026C0 RID: 9920 RVA: 0x000D149C File Offset: 0x000CF69C
			public unsafe bool _EnumerationRequired
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__EnumerationRequired);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__EnumerationRequired)) = value;
				}
			}

			// Token: 0x17000CEB RID: 3307
			// (get) Token: 0x060026C1 RID: 9921 RVA: 0x000D14C0 File Offset: 0x000CF6C0
			// (set) Token: 0x060026C2 RID: 9922 RVA: 0x000D14E8 File Offset: 0x000CF6E8
			public unsafe bool _HasDataType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__HasDataType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__HasDataType)) = value;
				}
			}

			// Token: 0x17000CEC RID: 3308
			// (get) Token: 0x060026C3 RID: 9923 RVA: 0x000D150C File Offset: 0x000CF70C
			// (set) Token: 0x060026C4 RID: 9924 RVA: 0x000D1534 File Offset: 0x000CF734
			public unsafe bool _Global
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Global);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Global)) = value;
				}
			}

			// Token: 0x17000CED RID: 3309
			// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000D1558 File Offset: 0x000CF758
			// (set) Token: 0x060026C6 RID: 9926 RVA: 0x000D158C File Offset: 0x000CF78C
			public unsafe Object _Default
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Default);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.AttributeContent.NativeFieldInfoPtr__Default), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E6D RID: 7789
			private static readonly IntPtr NativeFieldInfoPtr__AttDef;

			// Token: 0x04001E6E RID: 7790
			private static readonly IntPtr NativeFieldInfoPtr__Name;

			// Token: 0x04001E6F RID: 7791
			private static readonly IntPtr NativeFieldInfoPtr__Prefix;

			// Token: 0x04001E70 RID: 7792
			private static readonly IntPtr NativeFieldInfoPtr__Required;

			// Token: 0x04001E71 RID: 7793
			private static readonly IntPtr NativeFieldInfoPtr__MinVal;

			// Token: 0x04001E72 RID: 7794
			private static readonly IntPtr NativeFieldInfoPtr__MaxVal;

			// Token: 0x04001E73 RID: 7795
			private static readonly IntPtr NativeFieldInfoPtr__MaxLength;

			// Token: 0x04001E74 RID: 7796
			private static readonly IntPtr NativeFieldInfoPtr__MinLength;

			// Token: 0x04001E75 RID: 7797
			private static readonly IntPtr NativeFieldInfoPtr__EnumerationRequired;

			// Token: 0x04001E76 RID: 7798
			private static readonly IntPtr NativeFieldInfoPtr__HasDataType;

			// Token: 0x04001E77 RID: 7799
			private static readonly IntPtr NativeFieldInfoPtr__Global;

			// Token: 0x04001E78 RID: 7800
			private static readonly IntPtr NativeFieldInfoPtr__Default;

			// Token: 0x04001E79 RID: 7801
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001F0 RID: 496
		public sealed class XdrBuildFunction : MulticastDelegate
		{
			// Token: 0x060026C7 RID: 9927 RVA: 0x000D15B4 File Offset: 0x000CF7B4
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540915, RefRangeEnd = 540949, XrefRangeStart = 540908, XrefRangeEnd = 540915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrBuildFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrBuildFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrBuildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026C8 RID: 9928 RVA: 0x000D162C File Offset: 0x000CF82C
			[CallerCount(0)]
			public unsafe void Invoke(XdrBuilder builder, Object obj, string prefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrBuildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026C9 RID: 9929 RVA: 0x000D16B5 File Offset: 0x000CF8B5
			// Note: this type is marked as 'beforefieldinit'.
			static XdrBuildFunction()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrBuildFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrBuildFunction");
				XdrBuilder.XdrBuildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrBuildFunction>.NativeClassPtr, 100668406);
				XdrBuilder.XdrBuildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrBuildFunction>.NativeClassPtr, 100668407);
			}

			// Token: 0x060026CA RID: 9930 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XdrBuildFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060026CB RID: 9931 RVA: 0x000D16F3 File Offset: 0x000CF8F3
			public static implicit operator XdrBuilder.XdrBuildFunction(Action<XdrBuilder, Object, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<XdrBuilder.XdrBuildFunction>(A_0);
			}

			// Token: 0x060026CC RID: 9932 RVA: 0x000D16FB File Offset: 0x000CF8FB
			public static XdrBuilder.XdrBuildFunction operator +(XdrBuilder.XdrBuildFunction A_0, XdrBuilder.XdrBuildFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XdrBuilder.XdrBuildFunction>();
			}

			// Token: 0x060026CD RID: 9933 RVA: 0x000D1709 File Offset: 0x000CF909
			public static XdrBuilder.XdrBuildFunction operator -(XdrBuilder.XdrBuildFunction A_0, XdrBuilder.XdrBuildFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XdrBuilder.XdrBuildFunction>();
				}
				return delegate2;
			}

			// Token: 0x04001E7A RID: 7802
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001E7B RID: 7803
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_String_0;
		}

		// Token: 0x020001F1 RID: 497
		public sealed class XdrInitFunction : MulticastDelegate
		{
			// Token: 0x060026CE RID: 9934 RVA: 0x000D171C File Offset: 0x000CF91C
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 540956, RefRangeEnd = 540965, XrefRangeStart = 540949, XrefRangeEnd = 540956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrInitFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrInitFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrInitFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026CF RID: 9935 RVA: 0x000D1794 File Offset: 0x000CF994
			[CallerCount(0)]
			public unsafe void Invoke(XdrBuilder builder, Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrInitFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026D0 RID: 9936 RVA: 0x000D1805 File Offset: 0x000CFA05
			// Note: this type is marked as 'beforefieldinit'.
			static XdrInitFunction()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrInitFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrInitFunction");
				XdrBuilder.XdrInitFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrInitFunction>.NativeClassPtr, 100668408);
				XdrBuilder.XdrInitFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrInitFunction>.NativeClassPtr, 100668409);
			}

			// Token: 0x060026D1 RID: 9937 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XdrInitFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060026D2 RID: 9938 RVA: 0x000D1843 File Offset: 0x000CFA43
			public static implicit operator XdrBuilder.XdrInitFunction(Action<XdrBuilder, Object> A_0)
			{
				return DelegateSupport.ConvertDelegate<XdrBuilder.XdrInitFunction>(A_0);
			}

			// Token: 0x060026D3 RID: 9939 RVA: 0x000D184B File Offset: 0x000CFA4B
			public static XdrBuilder.XdrInitFunction operator +(XdrBuilder.XdrInitFunction A_0, XdrBuilder.XdrInitFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XdrBuilder.XdrInitFunction>();
			}

			// Token: 0x060026D4 RID: 9940 RVA: 0x000D1859 File Offset: 0x000CFA59
			public static XdrBuilder.XdrInitFunction operator -(XdrBuilder.XdrInitFunction A_0, XdrBuilder.XdrInitFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XdrBuilder.XdrInitFunction>();
				}
				return delegate2;
			}

			// Token: 0x04001E7C RID: 7804
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001E7D RID: 7805
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_Object_0;
		}

		// Token: 0x020001F2 RID: 498
		public sealed class XdrBeginChildFunction : MulticastDelegate
		{
			// Token: 0x060026D5 RID: 9941 RVA: 0x000D186C File Offset: 0x000CFA6C
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540965, XrefRangeEnd = 540972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrBeginChildFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrBeginChildFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrBeginChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026D6 RID: 9942 RVA: 0x000D18E4 File Offset: 0x000CFAE4
			[CallerCount(0)]
			public unsafe void Invoke(XdrBuilder builder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrBeginChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060026D7 RID: 9943 RVA: 0x000D193D File Offset: 0x000CFB3D
			// Note: this type is marked as 'beforefieldinit'.
			static XdrBeginChildFunction()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrBeginChildFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrBeginChildFunction");
				XdrBuilder.XdrBeginChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrBeginChildFunction>.NativeClassPtr, 100668410);
				XdrBuilder.XdrBeginChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrBeginChildFunction>.NativeClassPtr, 100668411);
			}

			// Token: 0x060026D8 RID: 9944 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XdrBeginChildFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060026D9 RID: 9945 RVA: 0x000D197B File Offset: 0x000CFB7B
			public static implicit operator XdrBuilder.XdrBeginChildFunction(Action<XdrBuilder> A_0)
			{
				return DelegateSupport.ConvertDelegate<XdrBuilder.XdrBeginChildFunction>(A_0);
			}

			// Token: 0x060026DA RID: 9946 RVA: 0x000D1983 File Offset: 0x000CFB83
			public static XdrBuilder.XdrBeginChildFunction operator +(XdrBuilder.XdrBeginChildFunction A_0, XdrBuilder.XdrBeginChildFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XdrBuilder.XdrBeginChildFunction>();
			}

			// Token: 0x060026DB RID: 9947 RVA: 0x000D1991 File Offset: 0x000CFB91
			public static XdrBuilder.XdrBeginChildFunction operator -(XdrBuilder.XdrBeginChildFunction A_0, XdrBuilder.XdrBeginChildFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XdrBuilder.XdrBeginChildFunction>();
				}
				return delegate2;
			}

			// Token: 0x04001E7E RID: 7806
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001E7F RID: 7807
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0;
		}

		// Token: 0x020001F3 RID: 499
		public sealed class XdrEndChildFunction : MulticastDelegate
		{
			// Token: 0x060026DC RID: 9948 RVA: 0x000D19A4 File Offset: 0x000CFBA4
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrEndChildFunction(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrEndChildFunction>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrEndChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026DD RID: 9949 RVA: 0x000D1A1C File Offset: 0x000CFC1C
			[CallerCount(0)]
			public unsafe void Invoke(XdrBuilder builder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(builder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrEndChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060026DE RID: 9950 RVA: 0x000D1A75 File Offset: 0x000CFC75
			// Note: this type is marked as 'beforefieldinit'.
			static XdrEndChildFunction()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrEndChildFunction>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrEndChildFunction");
				XdrBuilder.XdrEndChildFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrEndChildFunction>.NativeClassPtr, 100668412);
				XdrBuilder.XdrEndChildFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrEndChildFunction>.NativeClassPtr, 100668413);
			}

			// Token: 0x060026DF RID: 9951 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public XdrEndChildFunction(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060026E0 RID: 9952 RVA: 0x000D1AB3 File Offset: 0x000CFCB3
			public static implicit operator XdrBuilder.XdrEndChildFunction(Action<XdrBuilder> A_0)
			{
				return DelegateSupport.ConvertDelegate<XdrBuilder.XdrEndChildFunction>(A_0);
			}

			// Token: 0x060026E1 RID: 9953 RVA: 0x000D1ABB File Offset: 0x000CFCBB
			public static XdrBuilder.XdrEndChildFunction operator +(XdrBuilder.XdrEndChildFunction A_0, XdrBuilder.XdrEndChildFunction A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XdrBuilder.XdrEndChildFunction>();
			}

			// Token: 0x060026E2 RID: 9954 RVA: 0x000D1AC9 File Offset: 0x000CFCC9
			public static XdrBuilder.XdrEndChildFunction operator -(XdrBuilder.XdrEndChildFunction A_0, XdrBuilder.XdrEndChildFunction A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XdrBuilder.XdrEndChildFunction>();
				}
				return delegate2;
			}

			// Token: 0x04001E80 RID: 7808
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001E81 RID: 7809
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_XdrBuilder_0;
		}

		// Token: 0x020001F4 RID: 500
		public sealed class XdrAttributeEntry : Object
		{
			// Token: 0x060026E3 RID: 9955 RVA: 0x000D1ADC File Offset: 0x000CFCDC
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 541013, RefRangeEnd = 541045, XrefRangeStart = 541006, XrefRangeEnd = 541013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, XdrBuilder.XdrBuildFunction build)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ttype;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(build);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrAttributeEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_XdrBuildFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026E4 RID: 9956 RVA: 0x000D1B64 File Offset: 0x000CFD64
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 541052, RefRangeEnd = 541054, XrefRangeStart = 541045, XrefRangeEnd = 541052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, int schemaFlags, XdrBuilder.XdrBuildFunction build)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ttype;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref schemaFlags;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(build);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrAttributeEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_Int32_XdrBuildFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026E5 RID: 9957 RVA: 0x000D1C00 File Offset: 0x000CFE00
			// Note: this type is marked as 'beforefieldinit'.
			static XdrAttributeEntry()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrAttributeEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr);
				XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Attribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, "_Attribute");
				XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__SchemaFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, "_SchemaFlags");
				XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Datatype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, "_Datatype");
				XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__BuildFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, "_BuildFunc");
				XdrBuilder.XdrAttributeEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_XdrBuildFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, 100668414);
				XdrBuilder.XdrAttributeEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_Int32_XdrBuildFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrAttributeEntry>.NativeClassPtr, 100668415);
			}

			// Token: 0x060026E6 RID: 9958 RVA: 0x000021EC File Offset: 0x000003EC
			public XdrAttributeEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CEE RID: 3310
			// (get) Token: 0x060026E7 RID: 9959 RVA: 0x000D1CA4 File Offset: 0x000CFEA4
			// (set) Token: 0x060026E8 RID: 9960 RVA: 0x000D1CCC File Offset: 0x000CFECC
			public unsafe SchemaNames.Token _Attribute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Attribute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Attribute)) = value;
				}
			}

			// Token: 0x17000CEF RID: 3311
			// (get) Token: 0x060026E9 RID: 9961 RVA: 0x000D1CF0 File Offset: 0x000CFEF0
			// (set) Token: 0x060026EA RID: 9962 RVA: 0x000D1D18 File Offset: 0x000CFF18
			public unsafe int _SchemaFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__SchemaFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__SchemaFlags)) = value;
				}
			}

			// Token: 0x17000CF0 RID: 3312
			// (get) Token: 0x060026EB RID: 9963 RVA: 0x000D1D3C File Offset: 0x000CFF3C
			// (set) Token: 0x060026EC RID: 9964 RVA: 0x000D1D70 File Offset: 0x000CFF70
			public unsafe XmlSchemaDatatype _Datatype
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Datatype);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlSchemaDatatype>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__Datatype), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF1 RID: 3313
			// (get) Token: 0x060026ED RID: 9965 RVA: 0x000D1D98 File Offset: 0x000CFF98
			// (set) Token: 0x060026EE RID: 9966 RVA: 0x000D1DCC File Offset: 0x000CFFCC
			public unsafe XdrBuilder.XdrBuildFunction _BuildFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__BuildFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrBuildFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrAttributeEntry.NativeFieldInfoPtr__BuildFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001E82 RID: 7810
			private static readonly IntPtr NativeFieldInfoPtr__Attribute;

			// Token: 0x04001E83 RID: 7811
			private static readonly IntPtr NativeFieldInfoPtr__SchemaFlags;

			// Token: 0x04001E84 RID: 7812
			private static readonly IntPtr NativeFieldInfoPtr__Datatype;

			// Token: 0x04001E85 RID: 7813
			private static readonly IntPtr NativeFieldInfoPtr__BuildFunc;

			// Token: 0x04001E86 RID: 7814
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_XdrBuildFunction_0;

			// Token: 0x04001E87 RID: 7815
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Token_XmlTokenizedType_Int32_XdrBuildFunction_0;
		}

		// Token: 0x020001F5 RID: 501
		public sealed class XdrEntry : Object
		{
			// Token: 0x060026EF RID: 9967 RVA: 0x000D1DF4 File Offset: 0x000CFFF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 541054, XrefRangeEnd = 541060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XdrEntry(SchemaNames.Token n, Il2CppStructArray<int> states, Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> attributes, XdrBuilder.XdrInitFunction init, XdrBuilder.XdrBeginChildFunction begin, XdrBuilder.XdrEndChildFunction end, bool fText)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref n;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(states);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(init);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(begin);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(end);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fText;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XdrBuilder.XdrEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_XdrAttributeEntry_XdrInitFunction_XdrBeginChildFunction_XdrEndChildFunction_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060026F0 RID: 9968 RVA: 0x000D1EDC File Offset: 0x000D00DC
			// Note: this type is marked as 'beforefieldinit'.
			static XdrEntry()
			{
				Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XdrBuilder>.NativeClassPtr, "XdrEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr);
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_Name");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__NextStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_NextStates");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_Attributes");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__InitFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_InitFunc");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__BeginChildFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_BeginChildFunc");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__EndChildFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_EndChildFunc");
				XdrBuilder.XdrEntry.NativeFieldInfoPtr__AllowText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, "_AllowText");
				XdrBuilder.XdrEntry.NativeMethodInfoPtr__ctor_Internal_Void_Token_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_XdrAttributeEntry_XdrInitFunction_XdrBeginChildFunction_XdrEndChildFunction_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XdrBuilder.XdrEntry>.NativeClassPtr, 100668416);
			}

			// Token: 0x060026F1 RID: 9969 RVA: 0x000021EC File Offset: 0x000003EC
			public XdrEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CF2 RID: 3314
			// (get) Token: 0x060026F2 RID: 9970 RVA: 0x000D1FA8 File Offset: 0x000D01A8
			// (set) Token: 0x060026F3 RID: 9971 RVA: 0x000D1FD0 File Offset: 0x000D01D0
			public unsafe SchemaNames.Token _Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__Name);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__Name)) = value;
				}
			}

			// Token: 0x17000CF3 RID: 3315
			// (get) Token: 0x060026F4 RID: 9972 RVA: 0x000D1FF4 File Offset: 0x000D01F4
			// (set) Token: 0x060026F5 RID: 9973 RVA: 0x000D2028 File Offset: 0x000D0228
			public unsafe Il2CppStructArray<int> _NextStates
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__NextStates);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__NextStates), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF4 RID: 3316
			// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000D2050 File Offset: 0x000D0250
			// (set) Token: 0x060026F7 RID: 9975 RVA: 0x000D2084 File Offset: 0x000D0284
			public unsafe Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry> _Attributes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__Attributes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XdrBuilder.XdrAttributeEntry>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__Attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF5 RID: 3317
			// (get) Token: 0x060026F8 RID: 9976 RVA: 0x000D20AC File Offset: 0x000D02AC
			// (set) Token: 0x060026F9 RID: 9977 RVA: 0x000D20E0 File Offset: 0x000D02E0
			public unsafe XdrBuilder.XdrInitFunction _InitFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__InitFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrInitFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__InitFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF6 RID: 3318
			// (get) Token: 0x060026FA RID: 9978 RVA: 0x000D2108 File Offset: 0x000D0308
			// (set) Token: 0x060026FB RID: 9979 RVA: 0x000D213C File Offset: 0x000D033C
			public unsafe XdrBuilder.XdrBeginChildFunction _BeginChildFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__BeginChildFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrBeginChildFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__BeginChildFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF7 RID: 3319
			// (get) Token: 0x060026FC RID: 9980 RVA: 0x000D2164 File Offset: 0x000D0364
			// (set) Token: 0x060026FD RID: 9981 RVA: 0x000D2198 File Offset: 0x000D0398
			public unsafe XdrBuilder.XdrEndChildFunction _EndChildFunc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__EndChildFunc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XdrBuilder.XdrEndChildFunction>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__EndChildFunc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CF8 RID: 3320
			// (get) Token: 0x060026FE RID: 9982 RVA: 0x000D21C0 File Offset: 0x000D03C0
			// (set) Token: 0x060026FF RID: 9983 RVA: 0x000D21E8 File Offset: 0x000D03E8
			public unsafe bool _AllowText
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__AllowText);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XdrBuilder.XdrEntry.NativeFieldInfoPtr__AllowText)) = value;
				}
			}

			// Token: 0x04001E88 RID: 7816
			private static readonly IntPtr NativeFieldInfoPtr__Name;

			// Token: 0x04001E89 RID: 7817
			private static readonly IntPtr NativeFieldInfoPtr__NextStates;

			// Token: 0x04001E8A RID: 7818
			private static readonly IntPtr NativeFieldInfoPtr__Attributes;

			// Token: 0x04001E8B RID: 7819
			private static readonly IntPtr NativeFieldInfoPtr__InitFunc;

			// Token: 0x04001E8C RID: 7820
			private static readonly IntPtr NativeFieldInfoPtr__BeginChildFunc;

			// Token: 0x04001E8D RID: 7821
			private static readonly IntPtr NativeFieldInfoPtr__EndChildFunc;

			// Token: 0x04001E8E RID: 7822
			private static readonly IntPtr NativeFieldInfoPtr__AllowText;

			// Token: 0x04001E8F RID: 7823
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Token_Il2CppStructArray_1_Int32_Il2CppReferenceArray_1_XdrAttributeEntry_XdrInitFunction_XdrBeginChildFunction_XdrEndChildFunction_Boolean_0;
		}
	}
}
