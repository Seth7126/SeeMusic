using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000086 RID: 134
	public sealed class XmlWriterSettings : Object
	{
		// Token: 0x06000BF4 RID: 3060 RVA: 0x00043954 File Offset: 0x00041B54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 502837, RefRangeEnd = 502841, XrefRangeStart = 502816, XrefRangeEnd = 502837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000439A0 File Offset: 0x00041BA0
		public unsafe bool Async
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_Async_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x000439F0 File Offset: 0x00041BF0
		public unsafe Encoding Encoding
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_Encoding_Public_get_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00043A48 File Offset: 0x00041C48
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00043A98 File Offset: 0x00041C98
		public unsafe bool OmitXmlDeclaration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_OmitXmlDeclaration_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 502844, RefRangeEnd = 502845, XrefRangeStart = 502841, XrefRangeEnd = 502844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_OmitXmlDeclaration_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00043AEC File Offset: 0x00041CEC
		public unsafe NewLineHandling NewLineHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_NewLineHandling_Public_get_NewLineHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00043B3C File Offset: 0x00041D3C
		public unsafe string NewLineChars
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_NewLineChars_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00043B88 File Offset: 0x00041D88
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00043BD8 File Offset: 0x00041DD8
		public unsafe bool Indent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_Indent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 502848, RefRangeEnd = 502850, XrefRangeStart = 502845, XrefRangeEnd = 502848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_Indent_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00043C2C File Offset: 0x00041E2C
		public unsafe string IndentChars
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_IndentChars_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00043C78 File Offset: 0x00041E78
		public unsafe bool NewLineOnAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_NewLineOnAttributes_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00043CC8 File Offset: 0x00041EC8
		public unsafe bool CloseOutput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_CloseOutput_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00043D18 File Offset: 0x00041F18
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00043D68 File Offset: 0x00041F68
		public unsafe ConformanceLevel ConformanceLevel
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_ConformanceLevel_Public_get_ConformanceLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 502853, RefRangeEnd = 502855, XrefRangeStart = 502850, XrefRangeEnd = 502853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_ConformanceLevel_Public_set_Void_ConformanceLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00043DBC File Offset: 0x00041FBC
		public unsafe bool CheckCharacters
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_CheckCharacters_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00043E0C File Offset: 0x0004200C
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00043E5C File Offset: 0x0004205C
		public unsafe NamespaceHandling NamespaceHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_NamespaceHandling_Public_get_NamespaceHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 502858, RefRangeEnd = 502859, XrefRangeStart = 502855, XrefRangeEnd = 502858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_NamespaceHandling_Public_set_Void_NamespaceHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00043EB0 File Offset: 0x000420B0
		public unsafe bool WriteEndDocumentOnClose
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_WriteEndDocumentOnClose_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00043F00 File Offset: 0x00042100
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x00043F50 File Offset: 0x00042150
		public unsafe XmlOutputMethod OutputMethod
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_OutputMethod_Public_get_XmlOutputMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_OutputMethod_Internal_set_Void_XmlOutputMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00043FA4 File Offset: 0x000421A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502869, RefRangeEnd = 502870, XrefRangeStart = 502859, XrefRangeEnd = 502869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriterSettings Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_Clone_Public_XmlWriterSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlWriterSettings>(intPtr3) : null;
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00043FFC File Offset: 0x000421FC
		public unsafe List<XmlQualifiedName> CDataSectionElements
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_CDataSectionElements_Internal_get_List_1_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<XmlQualifiedName>>(intPtr3) : null;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x00044054 File Offset: 0x00042254
		public unsafe bool DoNotEscapeUriAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_DoNotEscapeUriAttributes_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x000440A4 File Offset: 0x000422A4
		public unsafe bool MergeCDataSections
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_MergeCDataSections_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x000440F4 File Offset: 0x000422F4
		public unsafe string MediaType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_MediaType_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00044140 File Offset: 0x00042340
		public unsafe string DocTypeSystem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_DocTypeSystem_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0004418C File Offset: 0x0004238C
		public unsafe string DocTypePublic
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_DocTypePublic_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x000441D8 File Offset: 0x000423D8
		public unsafe XmlStandalone Standalone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_Standalone_Internal_get_XmlStandalone_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x00044228 File Offset: 0x00042428
		public unsafe bool AutoXmlDeclaration
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_AutoXmlDeclaration_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00044278 File Offset: 0x00042478
		public unsafe TriState IndentInternal
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_IndentInternal_Internal_get_TriState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x000442C8 File Offset: 0x000424C8
		public unsafe bool IsQuerySpecific
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502870, XrefRangeEnd = 502871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_get_IsQuerySpecific_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00044318 File Offset: 0x00042518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502913, RefRangeEnd = 502914, XrefRangeStart = 502871, XrefRangeEnd = 502913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriter CreateWriter(Stream output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr3) : null;
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00044388 File Offset: 0x00042588
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 502924, RefRangeEnd = 502925, XrefRangeStart = 502914, XrefRangeEnd = 502924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlWriter CreateWriter(TextWriter output)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(output);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_TextWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlWriter>(intPtr3) : null;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x000443F8 File Offset: 0x000425F8
		public unsafe bool ReadOnly
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_set_ReadOnly_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0004444C File Offset: 0x0004264C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 502925, RefRangeEnd = 502929, XrefRangeStart = 502925, XrefRangeEnd = 502925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckReadOnly(string propertyName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(propertyName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_CheckReadOnly_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x000444A8 File Offset: 0x000426A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 502929, XrefRangeEnd = 502942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlWriterSettings.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000444EC File Offset: 0x000426EC
		// Note: this type is marked as 'beforefieldinit'.
		static XmlWriterSettings()
		{
			Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlWriterSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr);
			XmlWriterSettings.NativeFieldInfoPtr_useAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "useAsync");
			XmlWriterSettings.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "encoding");
			XmlWriterSettings.NativeFieldInfoPtr_omitXmlDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "omitXmlDecl");
			XmlWriterSettings.NativeFieldInfoPtr_newLineHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "newLineHandling");
			XmlWriterSettings.NativeFieldInfoPtr_newLineChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "newLineChars");
			XmlWriterSettings.NativeFieldInfoPtr_indent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "indent");
			XmlWriterSettings.NativeFieldInfoPtr_indentChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "indentChars");
			XmlWriterSettings.NativeFieldInfoPtr_newLineOnAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "newLineOnAttributes");
			XmlWriterSettings.NativeFieldInfoPtr_closeOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "closeOutput");
			XmlWriterSettings.NativeFieldInfoPtr_namespaceHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "namespaceHandling");
			XmlWriterSettings.NativeFieldInfoPtr_conformanceLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "conformanceLevel");
			XmlWriterSettings.NativeFieldInfoPtr_checkCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "checkCharacters");
			XmlWriterSettings.NativeFieldInfoPtr_writeEndDocumentOnClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "writeEndDocumentOnClose");
			XmlWriterSettings.NativeFieldInfoPtr_outputMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "outputMethod");
			XmlWriterSettings.NativeFieldInfoPtr_cdataSections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "cdataSections");
			XmlWriterSettings.NativeFieldInfoPtr_doNotEscapeUriAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "doNotEscapeUriAttributes");
			XmlWriterSettings.NativeFieldInfoPtr_mergeCDataSections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "mergeCDataSections");
			XmlWriterSettings.NativeFieldInfoPtr_mediaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "mediaType");
			XmlWriterSettings.NativeFieldInfoPtr_docTypeSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "docTypeSystem");
			XmlWriterSettings.NativeFieldInfoPtr_docTypePublic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "docTypePublic");
			XmlWriterSettings.NativeFieldInfoPtr_standalone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "standalone");
			XmlWriterSettings.NativeFieldInfoPtr_autoXmlDecl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "autoXmlDecl");
			XmlWriterSettings.NativeFieldInfoPtr_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, "isReadOnly");
			XmlWriterSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665000);
			XmlWriterSettings.NativeMethodInfoPtr_get_Async_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665001);
			XmlWriterSettings.NativeMethodInfoPtr_get_Encoding_Public_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665002);
			XmlWriterSettings.NativeMethodInfoPtr_get_OmitXmlDeclaration_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665003);
			XmlWriterSettings.NativeMethodInfoPtr_set_OmitXmlDeclaration_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665004);
			XmlWriterSettings.NativeMethodInfoPtr_get_NewLineHandling_Public_get_NewLineHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665005);
			XmlWriterSettings.NativeMethodInfoPtr_get_NewLineChars_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665006);
			XmlWriterSettings.NativeMethodInfoPtr_get_Indent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665007);
			XmlWriterSettings.NativeMethodInfoPtr_set_Indent_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665008);
			XmlWriterSettings.NativeMethodInfoPtr_get_IndentChars_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665009);
			XmlWriterSettings.NativeMethodInfoPtr_get_NewLineOnAttributes_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665010);
			XmlWriterSettings.NativeMethodInfoPtr_get_CloseOutput_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665011);
			XmlWriterSettings.NativeMethodInfoPtr_get_ConformanceLevel_Public_get_ConformanceLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665012);
			XmlWriterSettings.NativeMethodInfoPtr_set_ConformanceLevel_Public_set_Void_ConformanceLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665013);
			XmlWriterSettings.NativeMethodInfoPtr_get_CheckCharacters_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665014);
			XmlWriterSettings.NativeMethodInfoPtr_get_NamespaceHandling_Public_get_NamespaceHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665015);
			XmlWriterSettings.NativeMethodInfoPtr_set_NamespaceHandling_Public_set_Void_NamespaceHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665016);
			XmlWriterSettings.NativeMethodInfoPtr_get_WriteEndDocumentOnClose_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665017);
			XmlWriterSettings.NativeMethodInfoPtr_get_OutputMethod_Public_get_XmlOutputMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665018);
			XmlWriterSettings.NativeMethodInfoPtr_set_OutputMethod_Internal_set_Void_XmlOutputMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665019);
			XmlWriterSettings.NativeMethodInfoPtr_Clone_Public_XmlWriterSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665020);
			XmlWriterSettings.NativeMethodInfoPtr_get_CDataSectionElements_Internal_get_List_1_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665021);
			XmlWriterSettings.NativeMethodInfoPtr_get_DoNotEscapeUriAttributes_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665022);
			XmlWriterSettings.NativeMethodInfoPtr_get_MergeCDataSections_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665023);
			XmlWriterSettings.NativeMethodInfoPtr_get_MediaType_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665024);
			XmlWriterSettings.NativeMethodInfoPtr_get_DocTypeSystem_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665025);
			XmlWriterSettings.NativeMethodInfoPtr_get_DocTypePublic_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665026);
			XmlWriterSettings.NativeMethodInfoPtr_get_Standalone_Internal_get_XmlStandalone_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665027);
			XmlWriterSettings.NativeMethodInfoPtr_get_AutoXmlDeclaration_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665028);
			XmlWriterSettings.NativeMethodInfoPtr_get_IndentInternal_Internal_get_TriState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665029);
			XmlWriterSettings.NativeMethodInfoPtr_get_IsQuerySpecific_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665030);
			XmlWriterSettings.NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665031);
			XmlWriterSettings.NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_TextWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665032);
			XmlWriterSettings.NativeMethodInfoPtr_set_ReadOnly_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665033);
			XmlWriterSettings.NativeMethodInfoPtr_CheckReadOnly_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665034);
			XmlWriterSettings.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlWriterSettings>.NativeClassPtr, 100665035);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlWriterSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x000449B8 File Offset: 0x00042BB8
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x000449E0 File Offset: 0x00042BE0
		public unsafe bool useAsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_useAsync);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_useAsync)) = value;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x00044A04 File Offset: 0x00042C04
		// (set) Token: 0x06000C1D RID: 3101 RVA: 0x00044A38 File Offset: 0x00042C38
		public unsafe Encoding encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00044A60 File Offset: 0x00042C60
		// (set) Token: 0x06000C1F RID: 3103 RVA: 0x00044A88 File Offset: 0x00042C88
		public unsafe bool omitXmlDecl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_omitXmlDecl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_omitXmlDecl)) = value;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00044AAC File Offset: 0x00042CAC
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x00044AD4 File Offset: 0x00042CD4
		public unsafe NewLineHandling newLineHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineHandling)) = value;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00044AF8 File Offset: 0x00042CF8
		// (set) Token: 0x06000C23 RID: 3107 RVA: 0x00044B21 File Offset: 0x00042D21
		public unsafe string newLineChars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineChars);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineChars), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x00044B48 File Offset: 0x00042D48
		// (set) Token: 0x06000C25 RID: 3109 RVA: 0x00044B70 File Offset: 0x00042D70
		public unsafe TriState indent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_indent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_indent)) = value;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00044B94 File Offset: 0x00042D94
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x00044BBD File Offset: 0x00042DBD
		public unsafe string indentChars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_indentChars);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_indentChars), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00044BE4 File Offset: 0x00042DE4
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x00044C0C File Offset: 0x00042E0C
		public unsafe bool newLineOnAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineOnAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_newLineOnAttributes)) = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00044C30 File Offset: 0x00042E30
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x00044C58 File Offset: 0x00042E58
		public unsafe bool closeOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_closeOutput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_closeOutput)) = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x00044C7C File Offset: 0x00042E7C
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x00044CA4 File Offset: 0x00042EA4
		public unsafe NamespaceHandling namespaceHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_namespaceHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_namespaceHandling)) = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00044CC8 File Offset: 0x00042EC8
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x00044CF0 File Offset: 0x00042EF0
		public unsafe ConformanceLevel conformanceLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_conformanceLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_conformanceLevel)) = value;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x00044D14 File Offset: 0x00042F14
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x00044D3C File Offset: 0x00042F3C
		public unsafe bool checkCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_checkCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_checkCharacters)) = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00044D60 File Offset: 0x00042F60
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x00044D88 File Offset: 0x00042F88
		public unsafe bool writeEndDocumentOnClose
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_writeEndDocumentOnClose);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_writeEndDocumentOnClose)) = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00044DAC File Offset: 0x00042FAC
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00044DD4 File Offset: 0x00042FD4
		public unsafe XmlOutputMethod outputMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_outputMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_outputMethod)) = value;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00044DF8 File Offset: 0x00042FF8
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x00044E2C File Offset: 0x0004302C
		public unsafe List<XmlQualifiedName> cdataSections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_cdataSections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<XmlQualifiedName>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_cdataSections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00044E54 File Offset: 0x00043054
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x00044E7C File Offset: 0x0004307C
		public unsafe bool doNotEscapeUriAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_doNotEscapeUriAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_doNotEscapeUriAttributes)) = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00044EA0 File Offset: 0x000430A0
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x00044EC8 File Offset: 0x000430C8
		public unsafe bool mergeCDataSections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_mergeCDataSections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_mergeCDataSections)) = value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00044EEC File Offset: 0x000430EC
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x00044F15 File Offset: 0x00043115
		public unsafe string mediaType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_mediaType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_mediaType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00044F3C File Offset: 0x0004313C
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x00044F65 File Offset: 0x00043165
		public unsafe string docTypeSystem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_docTypeSystem);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_docTypeSystem), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00044F8C File Offset: 0x0004318C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00044FB5 File Offset: 0x000431B5
		public unsafe string docTypePublic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_docTypePublic);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_docTypePublic), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00044FDC File Offset: 0x000431DC
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00045004 File Offset: 0x00043204
		public unsafe XmlStandalone standalone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_standalone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_standalone)) = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00045028 File Offset: 0x00043228
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x00045050 File Offset: 0x00043250
		public unsafe bool autoXmlDecl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_autoXmlDecl);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_autoXmlDecl)) = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00045074 File Offset: 0x00043274
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0004509C File Offset: 0x0004329C
		public unsafe bool isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlWriterSettings.NativeFieldInfoPtr_isReadOnly)) = value;
			}
		}

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeFieldInfoPtr_useAsync;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeFieldInfoPtr_encoding;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeFieldInfoPtr_omitXmlDecl;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeFieldInfoPtr_newLineHandling;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeFieldInfoPtr_newLineChars;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeFieldInfoPtr_indent;

		// Token: 0x04000A64 RID: 2660
		private static readonly IntPtr NativeFieldInfoPtr_indentChars;

		// Token: 0x04000A65 RID: 2661
		private static readonly IntPtr NativeFieldInfoPtr_newLineOnAttributes;

		// Token: 0x04000A66 RID: 2662
		private static readonly IntPtr NativeFieldInfoPtr_closeOutput;

		// Token: 0x04000A67 RID: 2663
		private static readonly IntPtr NativeFieldInfoPtr_namespaceHandling;

		// Token: 0x04000A68 RID: 2664
		private static readonly IntPtr NativeFieldInfoPtr_conformanceLevel;

		// Token: 0x04000A69 RID: 2665
		private static readonly IntPtr NativeFieldInfoPtr_checkCharacters;

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeFieldInfoPtr_writeEndDocumentOnClose;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeFieldInfoPtr_outputMethod;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeFieldInfoPtr_cdataSections;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeFieldInfoPtr_doNotEscapeUriAttributes;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeFieldInfoPtr_mergeCDataSections;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeFieldInfoPtr_mediaType;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeFieldInfoPtr_docTypeSystem;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeFieldInfoPtr_docTypePublic;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeFieldInfoPtr_standalone;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeFieldInfoPtr_autoXmlDecl;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr_isReadOnly;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr_get_Async_Public_get_Boolean_0;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_get_Encoding_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_get_OmitXmlDeclaration_Public_get_Boolean_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_set_OmitXmlDeclaration_Public_set_Void_Boolean_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLineHandling_Public_get_NewLineHandling_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLineChars_Public_get_String_0;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr_get_Indent_Public_get_Boolean_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_set_Indent_Public_set_Void_Boolean_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_get_IndentChars_Public_get_String_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_get_NewLineOnAttributes_Public_get_Boolean_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_get_CloseOutput_Public_get_Boolean_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_get_ConformanceLevel_Public_get_ConformanceLevel_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_set_ConformanceLevel_Public_set_Void_ConformanceLevel_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_get_CheckCharacters_Public_get_Boolean_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceHandling_Public_get_NamespaceHandling_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_set_NamespaceHandling_Public_set_Void_NamespaceHandling_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteEndDocumentOnClose_Public_get_Boolean_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputMethod_Public_get_XmlOutputMethod_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_set_OutputMethod_Internal_set_Void_XmlOutputMethod_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_XmlWriterSettings_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_get_CDataSectionElements_Internal_get_List_1_XmlQualifiedName_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_get_DoNotEscapeUriAttributes_Public_get_Boolean_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_get_MergeCDataSections_Internal_get_Boolean_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_get_MediaType_Internal_get_String_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_get_DocTypeSystem_Internal_get_String_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_get_DocTypePublic_Internal_get_String_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_get_Standalone_Internal_get_XmlStandalone_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoXmlDeclaration_Internal_get_Boolean_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_get_IndentInternal_Internal_get_TriState_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_get_IsQuerySpecific_Internal_get_Boolean_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_Stream_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_CreateWriter_Internal_XmlWriter_TextWriter_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_set_ReadOnly_Internal_set_Void_Boolean_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_CheckReadOnly_Private_Void_String_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;
	}
}
