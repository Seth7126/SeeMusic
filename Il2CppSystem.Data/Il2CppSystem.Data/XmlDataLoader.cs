using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Xml;

namespace Il2CppSystem.Data
{
	// Token: 0x0200009A RID: 154
	public sealed class XmlDataLoader : Object
	{
		// Token: 0x06000C92 RID: 3218 RVA: 0x0004A0B4 File Offset: 0x000482B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701817, RefRangeEnd = 701818, XrefRangeStart = 701810, XrefRangeEnd = 701817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataLoader(DataSet dataset, bool IsXdr, bool ignoreSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsXdr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0004A13C File Offset: 0x0004833C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 701831, RefRangeEnd = 701835, XrefRangeStart = 701818, XrefRangeEnd = 701831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataLoader(DataSet dataset, bool IsXdr, XmlElement topNode, bool ignoreSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsXdr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(topNode);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_XmlElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0004A1DC File Offset: 0x000483DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701843, RefRangeEnd = 701844, XrefRangeStart = 701835, XrefRangeEnd = 701843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataLoader(DataTable datatable, bool IsXdr, bool ignoreSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(datatable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsXdr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0004A264 File Offset: 0x00048464
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701858, RefRangeEnd = 701860, XrefRangeStart = 701844, XrefRangeEnd = 701858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlDataLoader(DataTable datatable, bool IsXdr, XmlElement topNode, bool ignoreSchema)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(datatable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref IsXdr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(topNode);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreSchema;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_XmlElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0004A304 File Offset: 0x00048504
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x0004A354 File Offset: 0x00048554
		public unsafe bool FromInference
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0004A3A8 File Offset: 0x000485A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 701869, RefRangeEnd = 701872, XrefRangeStart = 701860, XrefRangeEnd = 701869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachRows(DataRow parentRow, XmlNode parentElement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentRow);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentElement);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_AttachRows_Private_Void_DataRow_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0004A41C File Offset: 0x0004861C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701880, RefRangeEnd = 701881, XrefRangeStart = 701872, XrefRangeEnd = 701880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CountNonNSAttributes(XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_CountNonNSAttributes_Private_Int32_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0004A484 File Offset: 0x00048684
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701890, RefRangeEnd = 701892, XrefRangeStart = 701881, XrefRangeEnd = 701890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetValueForTextOnlyColums(XmlNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_GetValueForTextOnlyColums_Private_String_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0004A4E8 File Offset: 0x000486E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701904, RefRangeEnd = 701906, XrefRangeStart = 701892, XrefRangeEnd = 701904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetInitialTextFromNodes(ref XmlNode n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(n);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_GetInitialTextFromNodes_Private_String_byref_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				n = ((intPtr4 == 0) ? null : new XmlNode(intPtr4));
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0004A56C File Offset: 0x0004876C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701906, XrefRangeEnd = 701907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn GetTextOnlyColumn(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_GetTextOnlyColumn_Private_DataColumn_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0004A5DC File Offset: 0x000487DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 701909, RefRangeEnd = 701911, XrefRangeStart = 701907, XrefRangeEnd = 701909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetRowFromElement(XmlElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_GetRowFromElement_Internal_DataRow_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0004A64C File Offset: 0x0004884C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701911, XrefRangeEnd = 701916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FColumnElement(XmlElement e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_FColumnElement_Internal_Boolean_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0004A6B4 File Offset: 0x000488B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 701916, XrefRangeEnd = 701919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FExcludedNamespace(string ns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(ns);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_FExcludedNamespace_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0004A71C File Offset: 0x0004891C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 701924, RefRangeEnd = 701929, XrefRangeStart = 701919, XrefRangeEnd = 701924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FIgnoreNamespace(XmlNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0004A784 File Offset: 0x00048984
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 701932, RefRangeEnd = 701938, XrefRangeStart = 701929, XrefRangeEnd = 701932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FIgnoreNamespace(XmlReader node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0004A7EC File Offset: 0x000489EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 701938, RefRangeEnd = 701939, XrefRangeStart = 701938, XrefRangeEnd = 701938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTextLikeNode(XmlNodeType n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_IsTextLikeNode_Internal_Boolean_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0004A850 File Offset: 0x00048A50
		[CallerCount(0)]
		public unsafe bool IsTextOnly(DataColumn c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_IsTextOnly_Internal_Boolean_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0004A8B8 File Offset: 0x00048AB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 701970, RefRangeEnd = 701973, XrefRangeStart = 701939, XrefRangeEnd = 701970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadData(XmlDocument xdoc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xdoc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadData_Internal_Void_XmlDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0004A914 File Offset: 0x00048B14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702129, RefRangeEnd = 702130, XrefRangeStart = 701973, XrefRangeEnd = 702129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadRowData(DataRow row, XmlElement rowElement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rowElement);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadRowData_Private_Void_DataRow_XmlElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0004A988 File Offset: 0x00048B88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702211, RefRangeEnd = 702212, XrefRangeStart = 702130, XrefRangeEnd = 702211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadRows(DataRow parentRow, XmlNode parentElement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentRow);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentElement);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadRows_Private_Void_DataRow_XmlNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0004A9FC File Offset: 0x00048BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 702212, XrefRangeEnd = 702215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRowValueFromXmlText(DataRow row, DataColumn col, string xmlText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(col);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(xmlText);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_SetRowValueFromXmlText_Private_Void_DataRow_DataColumn_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0004AA88 File Offset: 0x00048C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702252, RefRangeEnd = 702253, XrefRangeStart = 702215, XrefRangeEnd = 702252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitNameTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_InitNameTable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0004AACC File Offset: 0x00048CCC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 702286, RefRangeEnd = 702291, XrefRangeStart = 702253, XrefRangeEnd = 702286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadData(XmlReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadData_Internal_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0004AB28 File Offset: 0x00048D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 702377, RefRangeEnd = 702378, XrefRangeStart = 702291, XrefRangeEnd = 702377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadTopMostTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadTopMostTable_Private_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0004AB84 File Offset: 0x00048D84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 702506, RefRangeEnd = 702510, XrefRangeStart = 702378, XrefRangeEnd = 702506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadTable(DataTable table, bool isNested)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNested;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadTable_Private_Void_DataTable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0004ABF0 File Offset: 0x00048DF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 702611, RefRangeEnd = 702614, XrefRangeStart = 702510, XrefRangeEnd = 702611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadColumn(DataColumn column, Il2CppReferenceArray<Object> foundColumns)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(column);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(foundColumns);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_LoadColumn_Private_Void_DataColumn_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0004AC64 File Offset: 0x00048E64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 702627, RefRangeEnd = 702631, XrefRangeStart = 702614, XrefRangeEnd = 702627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ProcessXsdSchema()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlDataLoader.NativeMethodInfoPtr_ProcessXsdSchema_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0004ACB4 File Offset: 0x00048EB4
		// Note: this type is marked as 'beforefieldinit'.
		static XmlDataLoader()
		{
			Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "XmlDataLoader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr);
			XmlDataLoader.NativeFieldInfoPtr__dataSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_dataSet");
			XmlDataLoader.NativeFieldInfoPtr__nodeToSchemaMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_nodeToSchemaMap");
			XmlDataLoader.NativeFieldInfoPtr__nodeToRowMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_nodeToRowMap");
			XmlDataLoader.NativeFieldInfoPtr__childRowsStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_childRowsStack");
			XmlDataLoader.NativeFieldInfoPtr__htableExcludedNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_htableExcludedNS");
			XmlDataLoader.NativeFieldInfoPtr__fIsXdr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_fIsXdr");
			XmlDataLoader.NativeFieldInfoPtr__isDiffgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_isDiffgram");
			XmlDataLoader.NativeFieldInfoPtr__topMostNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_topMostNode");
			XmlDataLoader.NativeFieldInfoPtr__ignoreSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_ignoreSchema");
			XmlDataLoader.NativeFieldInfoPtr__dataTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_dataTable");
			XmlDataLoader.NativeFieldInfoPtr__isTableLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_isTableLevel");
			XmlDataLoader.NativeFieldInfoPtr__fromInference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_fromInference");
			XmlDataLoader.NativeFieldInfoPtr__dataReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_dataReader");
			XmlDataLoader.NativeFieldInfoPtr__XSD_XMLNS_NS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_XSD_XMLNS_NS");
			XmlDataLoader.NativeFieldInfoPtr__XDR_SCHEMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_XDR_SCHEMA");
			XmlDataLoader.NativeFieldInfoPtr__XDRNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_XDRNS");
			XmlDataLoader.NativeFieldInfoPtr__SQL_SYNC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_SQL_SYNC");
			XmlDataLoader.NativeFieldInfoPtr__UPDGNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_UPDGNS");
			XmlDataLoader.NativeFieldInfoPtr__XSD_SCHEMA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_XSD_SCHEMA");
			XmlDataLoader.NativeFieldInfoPtr__XSDNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_XSDNS");
			XmlDataLoader.NativeFieldInfoPtr__DFFNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_DFFNS");
			XmlDataLoader.NativeFieldInfoPtr__MSDNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_MSDNS");
			XmlDataLoader.NativeFieldInfoPtr__DIFFID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_DIFFID");
			XmlDataLoader.NativeFieldInfoPtr__HASCHANGES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_HASCHANGES");
			XmlDataLoader.NativeFieldInfoPtr__ROWORDER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, "_ROWORDER");
			XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665220);
			XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_XmlElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665221);
			XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665222);
			XmlDataLoader.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_XmlElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665223);
			XmlDataLoader.NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665224);
			XmlDataLoader.NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665225);
			XmlDataLoader.NativeMethodInfoPtr_AttachRows_Private_Void_DataRow_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665226);
			XmlDataLoader.NativeMethodInfoPtr_CountNonNSAttributes_Private_Int32_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665227);
			XmlDataLoader.NativeMethodInfoPtr_GetValueForTextOnlyColums_Private_String_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665228);
			XmlDataLoader.NativeMethodInfoPtr_GetInitialTextFromNodes_Private_String_byref_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665229);
			XmlDataLoader.NativeMethodInfoPtr_GetTextOnlyColumn_Private_DataColumn_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665230);
			XmlDataLoader.NativeMethodInfoPtr_GetRowFromElement_Internal_DataRow_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665231);
			XmlDataLoader.NativeMethodInfoPtr_FColumnElement_Internal_Boolean_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665232);
			XmlDataLoader.NativeMethodInfoPtr_FExcludedNamespace_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665233);
			XmlDataLoader.NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665234);
			XmlDataLoader.NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665235);
			XmlDataLoader.NativeMethodInfoPtr_IsTextLikeNode_Internal_Boolean_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665236);
			XmlDataLoader.NativeMethodInfoPtr_IsTextOnly_Internal_Boolean_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665237);
			XmlDataLoader.NativeMethodInfoPtr_LoadData_Internal_Void_XmlDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665238);
			XmlDataLoader.NativeMethodInfoPtr_LoadRowData_Private_Void_DataRow_XmlElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665239);
			XmlDataLoader.NativeMethodInfoPtr_LoadRows_Private_Void_DataRow_XmlNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665240);
			XmlDataLoader.NativeMethodInfoPtr_SetRowValueFromXmlText_Private_Void_DataRow_DataColumn_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665241);
			XmlDataLoader.NativeMethodInfoPtr_InitNameTable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665242);
			XmlDataLoader.NativeMethodInfoPtr_LoadData_Internal_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665243);
			XmlDataLoader.NativeMethodInfoPtr_LoadTopMostTable_Private_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665244);
			XmlDataLoader.NativeMethodInfoPtr_LoadTable_Private_Void_DataTable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665245);
			XmlDataLoader.NativeMethodInfoPtr_LoadColumn_Private_Void_DataColumn_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665246);
			XmlDataLoader.NativeMethodInfoPtr_ProcessXsdSchema_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlDataLoader>.NativeClassPtr, 100665247);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000022B0 File Offset: 0x000004B0
		public XmlDataLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0004B108 File Offset: 0x00049308
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x0004B13C File Offset: 0x0004933C
		public unsafe DataSet _dataSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0004B164 File Offset: 0x00049364
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x0004B198 File Offset: 0x00049398
		public unsafe XmlToDatasetMap _nodeToSchemaMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__nodeToSchemaMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlToDatasetMap>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__nodeToSchemaMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0004B1C0 File Offset: 0x000493C0
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x0004B1F4 File Offset: 0x000493F4
		public unsafe Hashtable _nodeToRowMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__nodeToRowMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__nodeToRowMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0004B21C File Offset: 0x0004941C
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0004B250 File Offset: 0x00049450
		public unsafe Stack _childRowsStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__childRowsStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__childRowsStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0004B278 File Offset: 0x00049478
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0004B2AC File Offset: 0x000494AC
		public unsafe Hashtable _htableExcludedNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__htableExcludedNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__htableExcludedNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0004B2D4 File Offset: 0x000494D4
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0004B2FC File Offset: 0x000494FC
		public unsafe bool _fIsXdr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__fIsXdr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__fIsXdr)) = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0004B320 File Offset: 0x00049520
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0004B348 File Offset: 0x00049548
		public unsafe bool _isDiffgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__isDiffgram);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__isDiffgram)) = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0004B36C File Offset: 0x0004956C
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x0004B3A0 File Offset: 0x000495A0
		public unsafe XmlElement _topMostNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__topMostNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__topMostNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0004B3C8 File Offset: 0x000495C8
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x0004B3F0 File Offset: 0x000495F0
		public unsafe bool _ignoreSchema
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__ignoreSchema);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__ignoreSchema)) = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0004B414 File Offset: 0x00049614
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x0004B448 File Offset: 0x00049648
		public unsafe DataTable _dataTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0004B470 File Offset: 0x00049670
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0004B498 File Offset: 0x00049698
		public unsafe bool _isTableLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__isTableLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__isTableLevel)) = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x0004B4BC File Offset: 0x000496BC
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x0004B4E4 File Offset: 0x000496E4
		public unsafe bool _fromInference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__fromInference);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__fromInference)) = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0004B508 File Offset: 0x00049708
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x0004B53C File Offset: 0x0004973C
		public unsafe XmlReader _dataReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__dataReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x0004B564 File Offset: 0x00049764
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x0004B598 File Offset: 0x00049798
		public unsafe Object _XSD_XMLNS_NS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSD_XMLNS_NS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSD_XMLNS_NS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0004B5C0 File Offset: 0x000497C0
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x0004B5F4 File Offset: 0x000497F4
		public unsafe Object _XDR_SCHEMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XDR_SCHEMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XDR_SCHEMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0004B61C File Offset: 0x0004981C
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0004B650 File Offset: 0x00049850
		public unsafe Object _XDRNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XDRNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XDRNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0004B678 File Offset: 0x00049878
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x0004B6AC File Offset: 0x000498AC
		public unsafe Object _SQL_SYNC
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__SQL_SYNC);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__SQL_SYNC), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0004B6D4 File Offset: 0x000498D4
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x0004B708 File Offset: 0x00049908
		public unsafe Object _UPDGNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__UPDGNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__UPDGNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0004B730 File Offset: 0x00049930
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x0004B764 File Offset: 0x00049964
		public unsafe Object _XSD_SCHEMA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSD_SCHEMA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSD_SCHEMA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0004B78C File Offset: 0x0004998C
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x0004B7C0 File Offset: 0x000499C0
		public unsafe Object _XSDNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSDNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__XSDNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0004B7E8 File Offset: 0x000499E8
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x0004B81C File Offset: 0x00049A1C
		public unsafe Object _DFFNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__DFFNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__DFFNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0004B844 File Offset: 0x00049A44
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x0004B878 File Offset: 0x00049A78
		public unsafe Object _MSDNS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__MSDNS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__MSDNS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0004B8A0 File Offset: 0x00049AA0
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0004B8D4 File Offset: 0x00049AD4
		public unsafe Object _DIFFID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__DIFFID);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__DIFFID), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0004B8FC File Offset: 0x00049AFC
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0004B930 File Offset: 0x00049B30
		public unsafe Object _HASCHANGES
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__HASCHANGES);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__HASCHANGES), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0004B958 File Offset: 0x00049B58
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x0004B98C File Offset: 0x00049B8C
		public unsafe Object _ROWORDER
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__ROWORDER);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlDataLoader.NativeFieldInfoPtr__ROWORDER), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeFieldInfoPtr__dataSet;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeFieldInfoPtr__nodeToSchemaMap;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeFieldInfoPtr__nodeToRowMap;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeFieldInfoPtr__childRowsStack;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeFieldInfoPtr__htableExcludedNS;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeFieldInfoPtr__fIsXdr;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeFieldInfoPtr__isDiffgram;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeFieldInfoPtr__topMostNode;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeFieldInfoPtr__ignoreSchema;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeFieldInfoPtr__dataTable;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeFieldInfoPtr__isTableLevel;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeFieldInfoPtr__fromInference;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeFieldInfoPtr__dataReader;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeFieldInfoPtr__XSD_XMLNS_NS;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeFieldInfoPtr__XDR_SCHEMA;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeFieldInfoPtr__XDRNS;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeFieldInfoPtr__SQL_SYNC;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr__UPDGNS;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeFieldInfoPtr__XSD_SCHEMA;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeFieldInfoPtr__XSDNS;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeFieldInfoPtr__DFFNS;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeFieldInfoPtr__MSDNS;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeFieldInfoPtr__DIFFID;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeFieldInfoPtr__HASCHANGES;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeFieldInfoPtr__ROWORDER;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_Boolean_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataSet_Boolean_XmlElement_Boolean_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_Boolean_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_Boolean_XmlElement_Boolean_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_get_FromInference_Internal_get_Boolean_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_set_FromInference_Internal_set_Void_Boolean_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_AttachRows_Private_Void_DataRow_XmlNode_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_CountNonNSAttributes_Private_Int32_XmlNode_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_GetValueForTextOnlyColums_Private_String_XmlNode_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_GetInitialTextFromNodes_Private_String_byref_XmlNode_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_GetTextOnlyColumn_Private_DataColumn_DataRow_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_GetRowFromElement_Internal_DataRow_XmlElement_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_FColumnElement_Internal_Boolean_XmlElement_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_FExcludedNamespace_Private_Boolean_String_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlNode_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_FIgnoreNamespace_Private_Boolean_XmlReader_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_IsTextLikeNode_Internal_Boolean_XmlNodeType_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_IsTextOnly_Internal_Boolean_DataColumn_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Internal_Void_XmlDocument_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_LoadRowData_Private_Void_DataRow_XmlElement_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_LoadRows_Private_Void_DataRow_XmlNode_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_SetRowValueFromXmlText_Private_Void_DataRow_DataColumn_String_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_InitNameTable_Private_Void_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Internal_Void_XmlReader_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_LoadTopMostTable_Private_Void_DataTable_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_LoadTable_Private_Void_DataTable_Boolean_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_LoadColumn_Private_Void_DataColumn_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_ProcessXsdSchema_Private_Boolean_0;
	}
}
