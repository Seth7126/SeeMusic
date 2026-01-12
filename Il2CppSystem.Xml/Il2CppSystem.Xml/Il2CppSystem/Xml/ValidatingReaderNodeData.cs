using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000041 RID: 65
	public class ValidatingReaderNodeData : Object
	{
		// Token: 0x060003B6 RID: 950 RVA: 0x00015260 File Offset: 0x00013460
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 494995, RefRangeEnd = 494996, XrefRangeStart = 494993, XrefRangeEnd = 494995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidatingReaderNodeData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000152AC File Offset: 0x000134AC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 494998, RefRangeEnd = 495004, XrefRangeStart = 494996, XrefRangeEnd = 494998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidatingReaderNodeData(XmlNodeType nodeType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr__ctor_Public_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0001530C File Offset: 0x0001350C
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00015358 File Offset: 0x00013558
		public unsafe string LocalName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_LocalName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_LocalName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003BA RID: 954 RVA: 0x000153B4 File Offset: 0x000135B4
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00015400 File Offset: 0x00013600
		public unsafe string Namespace
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0001545C File Offset: 0x0001365C
		// (set) Token: 0x060003BD RID: 957 RVA: 0x000154A8 File Offset: 0x000136A8
		public unsafe string Prefix
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00015504 File Offset: 0x00013704
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 495008, RefRangeEnd = 495010, XrefRangeStart = 495004, XrefRangeEnd = 495008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameTable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_GetAtomizedNameWPrefix_Public_String_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00015568 File Offset: 0x00013768
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x000155B8 File Offset: 0x000137B8
		public unsafe int Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_Depth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001560C File Offset: 0x0001380C
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00015658 File Offset: 0x00013858
		public unsafe string RawValue
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_RawValue_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_RawValue_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000156B4 File Offset: 0x000138B4
		public unsafe string OriginalStringValue
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_OriginalStringValue_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00015700 File Offset: 0x00013900
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00015750 File Offset: 0x00013950
		public unsafe XmlNodeType NodeType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_NodeType_Public_set_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x000157A4 File Offset: 0x000139A4
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x000157FC File Offset: 0x000139FC
		public unsafe AttributePSVIInfo AttInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_AttInfo_Public_get_AttributePSVIInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributePSVIInfo>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_set_AttInfo_Public_set_Void_AttributePSVIInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00015858 File Offset: 0x00013A58
		public unsafe int LineNumber
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000158A8 File Offset: 0x00013AA8
		public unsafe int LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000158F8 File Offset: 0x00013AF8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 495021, RefRangeEnd = 495024, XrefRangeStart = 495010, XrefRangeEnd = 495021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear(XmlNodeType nodeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0001594C File Offset: 0x00013B4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 495024, RefRangeEnd = 495026, XrefRangeStart = 495024, XrefRangeEnd = 495024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLineInfo(int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lineNo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000159B4 File Offset: 0x00013BB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 495031, RefRangeEnd = 495034, XrefRangeStart = 495026, XrefRangeEnd = 495031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLineInfo(IXmlLineInfo lineInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lineInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_IXmlLineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00015A10 File Offset: 0x00013C10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 495040, RefRangeEnd = 495043, XrefRangeStart = 495034, XrefRangeEnd = 495040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetItemData(string localName, string prefix, string ns, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00015AAC File Offset: 0x00013CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 495043, XrefRangeEnd = 495045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetItemData(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00015B08 File Offset: 0x00013D08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 495047, RefRangeEnd = 495049, XrefRangeStart = 495045, XrefRangeEnd = 495047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetItemData(string value, string originalStringValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalStringValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00015B7C File Offset: 0x00013D7C
		// Note: this type is marked as 'beforefieldinit'.
		static ValidatingReaderNodeData()
		{
			Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "ValidatingReaderNodeData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr);
			ValidatingReaderNodeData.NativeFieldInfoPtr_localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "localName");
			ValidatingReaderNodeData.NativeFieldInfoPtr_namespaceUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "namespaceUri");
			ValidatingReaderNodeData.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "prefix");
			ValidatingReaderNodeData.NativeFieldInfoPtr_nameWPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "nameWPrefix");
			ValidatingReaderNodeData.NativeFieldInfoPtr_rawValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "rawValue");
			ValidatingReaderNodeData.NativeFieldInfoPtr_originalStringValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "originalStringValue");
			ValidatingReaderNodeData.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "depth");
			ValidatingReaderNodeData.NativeFieldInfoPtr_attributePSVIInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "attributePSVIInfo");
			ValidatingReaderNodeData.NativeFieldInfoPtr_nodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "nodeType");
			ValidatingReaderNodeData.NativeFieldInfoPtr_lineNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "lineNo");
			ValidatingReaderNodeData.NativeFieldInfoPtr_linePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, "linePos");
			ValidatingReaderNodeData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663770);
			ValidatingReaderNodeData.NativeMethodInfoPtr__ctor_Public_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663771);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_LocalName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663772);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_LocalName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663773);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663774);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663775);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663776);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663777);
			ValidatingReaderNodeData.NativeMethodInfoPtr_GetAtomizedNameWPrefix_Public_String_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663778);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_Depth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663779);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663780);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_RawValue_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663781);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_RawValue_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663782);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_OriginalStringValue_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663783);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663784);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_NodeType_Public_set_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663785);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_AttInfo_Public_get_AttributePSVIInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663786);
			ValidatingReaderNodeData.NativeMethodInfoPtr_set_AttInfo_Public_set_Void_AttributePSVIInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663787);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663788);
			ValidatingReaderNodeData.NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663789);
			ValidatingReaderNodeData.NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663790);
			ValidatingReaderNodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663791);
			ValidatingReaderNodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_IXmlLineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663792);
			ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663793);
			ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663794);
			ValidatingReaderNodeData.NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValidatingReaderNodeData>.NativeClassPtr, 100663795);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000021EC File Offset: 0x000003EC
		public ValidatingReaderNodeData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00015E90 File Offset: 0x00014090
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00015EB9 File Offset: 0x000140B9
		public unsafe string localName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_localName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_localName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00015EE0 File Offset: 0x000140E0
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00015F09 File Offset: 0x00014109
		public unsafe string namespaceUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_namespaceUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_namespaceUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00015F30 File Offset: 0x00014130
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00015F59 File Offset: 0x00014159
		public unsafe string prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00015F80 File Offset: 0x00014180
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00015FA9 File Offset: 0x000141A9
		public unsafe string nameWPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_nameWPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_nameWPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00015FD0 File Offset: 0x000141D0
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00015FF9 File Offset: 0x000141F9
		public unsafe string rawValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_rawValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_rawValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00016020 File Offset: 0x00014220
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00016049 File Offset: 0x00014249
		public unsafe string originalStringValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_originalStringValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_originalStringValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00016070 File Offset: 0x00014270
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00016098 File Offset: 0x00014298
		public unsafe int depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000160BC File Offset: 0x000142BC
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000160F0 File Offset: 0x000142F0
		public unsafe AttributePSVIInfo attributePSVIInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_attributePSVIInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributePSVIInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_attributePSVIInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00016118 File Offset: 0x00014318
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00016140 File Offset: 0x00014340
		public unsafe XmlNodeType nodeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_nodeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_nodeType)) = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00016164 File Offset: 0x00014364
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x0001618C File Offset: 0x0001438C
		public unsafe int lineNo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_lineNo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_lineNo)) = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000161B0 File Offset: 0x000143B0
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x000161D8 File Offset: 0x000143D8
		public unsafe int linePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_linePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValidatingReaderNodeData.NativeFieldInfoPtr_linePos)) = value;
			}
		}

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeFieldInfoPtr_localName;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr_namespaceUri;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr_prefix;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr_nameWPrefix;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr_rawValue;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr_originalStringValue;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeFieldInfoPtr_attributePSVIInfo;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr_nodeType;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_lineNo;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr_linePos;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlNodeType_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_get_String_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_set_LocalName_Public_set_Void_String_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_GetAtomizedNameWPrefix_Public_String_XmlNameTable_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_get_Int32_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_get_RawValue_Public_get_String_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_set_RawValue_Public_set_Void_String_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalStringValue_Public_get_String_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_get_XmlNodeType_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_set_NodeType_Public_set_Void_XmlNodeType_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_get_AttInfo_Public_get_AttributePSVIInfo_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_set_AttInfo_Public_set_Void_AttributePSVIInfo_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_get_Int32_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_get_Int32_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo_Internal_Void_IXmlLineInfo_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_String_Int32_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_SetItemData_Internal_Void_String_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_SetItemData_Internal_Void_String_String_0;
	}
}
