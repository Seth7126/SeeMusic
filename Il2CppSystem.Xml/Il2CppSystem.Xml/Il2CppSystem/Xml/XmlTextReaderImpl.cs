using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Text;
using Il2CppSystem.Threading.Tasks;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Xml
{
	// Token: 0x02000057 RID: 87
	public class XmlTextReaderImpl : XmlReader
	{
		// Token: 0x060006D6 RID: 1750 RVA: 0x00027ECC File Offset: 0x000260CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 497830, RefRangeEnd = 497835, XrefRangeStart = 497769, XrefRangeEnd = 497830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(XmlNameTable nt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00027F30 File Offset: 0x00026130
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 497906, RefRangeEnd = 497910, XrefRangeStart = 497835, XrefRangeEnd = 497906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(XmlResolver resolver, XmlReaderSettings settings, XmlParserContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(resolver);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Private_Void_XmlResolver_XmlReaderSettings_XmlParserContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00027FC4 File Offset: 0x000261C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497928, RefRangeEnd = 497929, XrefRangeStart = 497910, XrefRangeEnd = 497928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(Stream input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00028028 File Offset: 0x00026228
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497941, RefRangeEnd = 497942, XrefRangeStart = 497929, XrefRangeEnd = 497941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string url, Stream input, XmlNameTable nt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_Stream_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000280BC File Offset: 0x000262BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497949, RefRangeEnd = 497950, XrefRangeStart = 497942, XrefRangeEnd = 497949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(TextReader input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00028120 File Offset: 0x00026320
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497953, RefRangeEnd = 497954, XrefRangeStart = 497950, XrefRangeEnd = 497953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(TextReader input, XmlNameTable nt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002819C File Offset: 0x0002639C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497966, RefRangeEnd = 497968, XrefRangeStart = 497954, XrefRangeEnd = 497966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string url, TextReader input, XmlNameTable nt)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_TextReader_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00028230 File Offset: 0x00026430
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 497982, RefRangeEnd = 497984, XrefRangeStart = 497968, XrefRangeEnd = 497982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlFragment);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fragType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlNodeType_XmlParserContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x000282C0 File Offset: 0x000264C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 497995, RefRangeEnd = 497996, XrefRangeStart = 497984, XrefRangeEnd = 497995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string xmlFragment, XmlParserContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlFragment);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002833C File Offset: 0x0002653C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498009, RefRangeEnd = 498011, XrefRangeStart = 497996, XrefRangeEnd = 498009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string uriStr, XmlReaderSettings settings, XmlParserContext context, XmlResolver uriResolver)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uriStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(uriResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlReaderSettings_XmlParserContext_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000283E8 File Offset: 0x000265E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498052, RefRangeEnd = 498053, XrefRangeStart = 498011, XrefRangeEnd = 498052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishInitUriString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitUriString_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002842C File Offset: 0x0002662C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 498067, RefRangeEnd = 498070, XrefRangeStart = 498053, XrefRangeEnd = 498067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(Stream stream, Il2CppStructArray<byte> bytes, int byteCount, XmlReaderSettings settings, Uri baseUri, string baseUriStr, XmlParserContext context, bool closeInput)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref closeInput;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Il2CppStructArray_1_Byte_Int32_XmlReaderSettings_Uri_String_XmlParserContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002852C File Offset: 0x0002672C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498077, RefRangeEnd = 498078, XrefRangeStart = 498070, XrefRangeEnd = 498077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishInitStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitStream_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00028570 File Offset: 0x00026770
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498087, RefRangeEnd = 498089, XrefRangeStart = 498078, XrefRangeEnd = 498087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(TextReader input, XmlReaderSettings settings, string baseUriStr, XmlParserContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlReaderSettings_String_XmlParserContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002861C File Offset: 0x0002681C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498095, RefRangeEnd = 498097, XrefRangeStart = 498089, XrefRangeEnd = 498095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishInitTextReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitTextReader_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00028660 File Offset: 0x00026860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498104, RefRangeEnd = 498105, XrefRangeStart = 498097, XrefRangeEnd = 498104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl(string xmlFragment, XmlParserContext context, XmlReaderSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlFragment);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_XmlReaderSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x000286F4 File Offset: 0x000268F4
		public unsafe override XmlReaderSettings Settings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498105, XrefRangeEnd = 498124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlReaderSettings>(intPtr3) : null;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00028758 File Offset: 0x00026958
		public unsafe override XmlNodeType NodeType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000287B4 File Offset: 0x000269B4
		public unsafe override string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498124, XrefRangeEnd = 498126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0002880C File Offset: 0x00026A0C
		public unsafe override string LocalName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x00028864 File Offset: 0x00026A64
		public unsafe override string NamespaceURI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x000288BC File Offset: 0x00026ABC
		public unsafe override string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x00028914 File Offset: 0x00026B14
		public unsafe override string Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498126, XrefRangeEnd = 498141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0002896C File Offset: 0x00026B6C
		public unsafe override int Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x000289C8 File Offset: 0x00026BC8
		public unsafe override string BaseURI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x00028A20 File Offset: 0x00026C20
		public unsafe override bool IsEmptyElement
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498141, XrefRangeEnd = 498143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x00028A7C File Offset: 0x00026C7C
		public unsafe override bool IsDefault
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498143, XrefRangeEnd = 498145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_IsDefault_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00028AD8 File Offset: 0x00026CD8
		public unsafe override char QuoteChar
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_QuoteChar_Public_Virtual_get_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00028B34 File Offset: 0x00026D34
		public unsafe override XmlSpace XmlSpace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00028B90 File Offset: 0x00026D90
		public unsafe override string XmlLang
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00028BE8 File Offset: 0x00026DE8
		public unsafe override ReadState ReadState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00028C44 File Offset: 0x00026E44
		public unsafe override bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00028CA0 File Offset: 0x00026EA0
		public unsafe override XmlNameTable NameTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x00028D04 File Offset: 0x00026F04
		public unsafe override bool CanResolveEntity
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_CanResolveEntity_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x00028D60 File Offset: 0x00026F60
		public unsafe override int AttributeCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00028DBC File Offset: 0x00026FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498145, XrefRangeEnd = 498150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00028E2C File Offset: 0x0002702C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498150, XrefRangeEnd = 498155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(string localName, string namespaceURI)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00028EB4 File Offset: 0x000270B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498155, XrefRangeEnd = 498165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetAttribute(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00028F1C File Offset: 0x0002711C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498165, XrefRangeEnd = 498169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToAttribute(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00028F90 File Offset: 0x00027190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498169, XrefRangeEnd = 498180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MoveToAttribute(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00028FF0 File Offset: 0x000271F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498180, XrefRangeEnd = 498182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToFirstAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002904C File Offset: 0x0002724C
		[CallerCount(0)]
		public unsafe override bool MoveToNextAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000290A8 File Offset: 0x000272A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498182, XrefRangeEnd = 498184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool MoveToElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00029104 File Offset: 0x00027304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498184, XrefRangeEnd = 498185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00029148 File Offset: 0x00027348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498185, XrefRangeEnd = 498250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000291A4 File Offset: 0x000273A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498250, XrefRangeEnd = 498259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000291F4 File Offset: 0x000273F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498259, XrefRangeEnd = 498271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Skip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_Skip_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00029244 File Offset: 0x00027444
		[CallerCount(0)]
		public unsafe override string LookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x000292B4 File Offset: 0x000274B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498271, XrefRangeEnd = 498276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ReadAttributeValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00029310 File Offset: 0x00027510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498276, XrefRangeEnd = 498286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResolveEntity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000266 RID: 614
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00029360 File Offset: 0x00027560
		public unsafe XmlReader OuterReader
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498286, XrefRangeEnd = 498287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_OuterReader_Internal_set_Void_XmlReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000293BC File Offset: 0x000275BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498287, RefRangeEnd = 498288, XrefRangeStart = 498287, XrefRangeEnd = 498287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveOffEntityReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_MoveOffEntityReference_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00029400 File Offset: 0x00027600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498288, XrefRangeEnd = 498298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ReadString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_ReadString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00029458 File Offset: 0x00027658
		public unsafe override bool CanReadValueChunk
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_CanReadValueChunk_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000294B4 File Offset: 0x000276B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498298, XrefRangeEnd = 498313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int ReadValueChunk(Il2CppStructArray<char> buffer, int index, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_ReadValueChunk_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0002954C File Offset: 0x0002774C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0002959C File Offset: 0x0002779C
		public unsafe virtual int LineNumber
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498315, RefRangeEnd = 498316, XrefRangeStart = 498313, XrefRangeEnd = 498315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x000295EC File Offset: 0x000277EC
		public unsafe virtual int LinePosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498318, RefRangeEnd = 498319, XrefRangeStart = 498316, XrefRangeEnd = 498318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002963C File Offset: 0x0002783C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498320, RefRangeEnd = 498321, XrefRangeStart = 498319, XrefRangeEnd = 498320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, string> System_Xml_IXmlNamespaceResolver_GetNamespacesInScope(XmlNamespaceScope scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000296A4 File Offset: 0x000278A4
		[CallerCount(0)]
		public unsafe virtual string System_Xml_IXmlNamespaceResolver_LookupNamespace(string prefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00029708 File Offset: 0x00027908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498322, RefRangeEnd = 498323, XrefRangeStart = 498321, XrefRangeEnd = 498322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string System_Xml_IXmlNamespaceResolver_LookupPrefix(string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0002976C File Offset: 0x0002796C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498320, RefRangeEnd = 498321, XrefRangeStart = 498320, XrefRangeEnd = 498321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scope;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000297D4 File Offset: 0x000279D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498322, RefRangeEnd = 498323, XrefRangeStart = 498322, XrefRangeEnd = 498323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupPrefix(string namespaceName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(namespaceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00029838 File Offset: 0x00027A38
		// (set) Token: 0x06000716 RID: 1814 RVA: 0x00029888 File Offset: 0x00027A88
		public unsafe bool Namespaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_Namespaces_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 498349, RefRangeEnd = 498351, XrefRangeStart = 498323, XrefRangeEnd = 498349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_Namespaces_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000298DC File Offset: 0x00027ADC
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x0002992C File Offset: 0x00027B2C
		public unsafe bool Normalization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_Normalization_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498354, RefRangeEnd = 498355, XrefRangeStart = 498351, XrefRangeEnd = 498354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_Normalization_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00029980 File Offset: 0x00027B80
		public unsafe WhitespaceHandling WhitespaceHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498355, RefRangeEnd = 498356, XrefRangeStart = 498355, XrefRangeEnd = 498355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_WhitespaceHandling_Internal_set_Void_WhitespaceHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x000299D4 File Offset: 0x00027BD4
		public unsafe EntityHandling EntityHandling
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498356, RefRangeEnd = 498357, XrefRangeStart = 498356, XrefRangeEnd = 498356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_EntityHandling_Internal_set_Void_EntityHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00029A28 File Offset: 0x00027C28
		public unsafe bool IsResolverSet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_IsResolverSet_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700026F RID: 623
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00029A78 File Offset: 0x00027C78
		public unsafe XmlResolver XmlResolver
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 498360, RefRangeEnd = 498363, XrefRangeStart = 498357, XrefRangeEnd = 498360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00029AD4 File Offset: 0x00027CD4
		public unsafe XmlNameTable DtdParserProxy_NameTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_NameTable_Internal_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00029B2C File Offset: 0x00027D2C
		public unsafe IXmlNamespaceResolver DtdParserProxy_NamespaceResolver
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_NamespaceResolver_Internal_get_IXmlNamespaceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNamespaceResolver>(intPtr3) : null;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00029B84 File Offset: 0x00027D84
		public unsafe bool DtdParserProxy_DtdValidation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498363, RefRangeEnd = 498364, XrefRangeStart = 498363, XrefRangeEnd = 498363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_DtdValidation_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00029BD4 File Offset: 0x00027DD4
		public unsafe bool DtdParserProxy_Normalization
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_Normalization_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00029C24 File Offset: 0x00027E24
		public unsafe bool DtdParserProxy_Namespaces
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_Namespaces_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00029C74 File Offset: 0x00027E74
		public unsafe bool DtdParserProxy_V1CompatibilityMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_V1CompatibilityMode_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00029CC4 File Offset: 0x00027EC4
		public unsafe Uri DtdParserProxy_BaseUri
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498369, RefRangeEnd = 498370, XrefRangeStart = 498364, XrefRangeEnd = 498369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_BaseUri_Internal_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00029D1C File Offset: 0x00027F1C
		public unsafe bool DtdParserProxy_IsEof
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 365639, RefRangeEnd = 365640, XrefRangeStart = 365639, XrefRangeEnd = 365640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_IsEof_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x00029D6C File Offset: 0x00027F6C
		public unsafe Il2CppStructArray<char> DtdParserProxy_ParsingBuffer
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ParsingBuffer_Internal_get_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00029DC4 File Offset: 0x00027FC4
		public unsafe int DtdParserProxy_ParsingBufferLength
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ParsingBufferLength_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x00029E14 File Offset: 0x00028014
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x00029E64 File Offset: 0x00028064
		public unsafe int DtdParserProxy_CurrentPosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_CurrentPosition_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_DtdParserProxy_CurrentPosition_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00029EB8 File Offset: 0x000280B8
		public unsafe int DtdParserProxy_EntityStackLength
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498371, RefRangeEnd = 498372, XrefRangeStart = 498371, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_EntityStackLength_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00029F08 File Offset: 0x00028108
		public unsafe bool DtdParserProxy_IsEntityEolNormalized
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498372, RefRangeEnd = 498373, XrefRangeStart = 498372, XrefRangeEnd = 498372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_IsEntityEolNormalized_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x00029F58 File Offset: 0x00028158
		public unsafe IValidationEventHandling DtdParserProxy_ValidationEventHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ValidationEventHandling_Internal_get_IValidationEventHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IValidationEventHandling>(intPtr3) : null;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00029FB0 File Offset: 0x000281B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498373, RefRangeEnd = 498374, XrefRangeStart = 498373, XrefRangeEnd = 498373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_OnNewLine(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnNewLine_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0002A004 File Offset: 0x00028204
		public unsafe int DtdParserProxy_LineNo
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_LineNo_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0002A054 File Offset: 0x00028254
		public unsafe int DtdParserProxy_LineStartPosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_LineStartPosition_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0002A0A4 File Offset: 0x000282A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498377, RefRangeEnd = 498378, XrefRangeStart = 498376, XrefRangeEnd = 498377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DtdParserProxy_ReadData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ReadData_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002A0F4 File Offset: 0x000282F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498382, RefRangeEnd = 498383, XrefRangeStart = 498378, XrefRangeEnd = 498382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DtdParserProxy_ParseNumericCharRef(StringBuilder internalSubsetBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseNumericCharRef_Internal_Int32_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002A15C File Offset: 0x0002835C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498384, RefRangeEnd = 498385, XrefRangeStart = 498383, XrefRangeEnd = 498384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int DtdParserProxy_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseNamedCharRef_Internal_Int32_Boolean_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0002A1D8 File Offset: 0x000283D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498387, RefRangeEnd = 498388, XrefRangeStart = 498385, XrefRangeEnd = 498387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_ParsePI(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParsePI_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0002A234 File Offset: 0x00028434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498412, RefRangeEnd = 498413, XrefRangeStart = 498388, XrefRangeEnd = 498412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_ParseComment(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseComment_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002A290 File Offset: 0x00028490
		public unsafe bool IsResolverNull
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_IsResolverNull_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0002A2E0 File Offset: 0x000284E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498413, XrefRangeEnd = 498417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlResolver GetTempResolver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetTempResolver_Private_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr3) : null;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0002A338 File Offset: 0x00028538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498424, RefRangeEnd = 498425, XrefRangeStart = 498417, XrefRangeEnd = 498424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DtdParserProxy_PushEntity(IDtdEntityInfo entity, out int entityId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entity);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entityId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushEntity_Internal_Boolean_IDtdEntityInfo_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0002A3B4 File Offset: 0x000285B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498427, RefRangeEnd = 498428, XrefRangeStart = 498425, XrefRangeEnd = 498427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DtdParserProxy_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &newEntityId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PopEntity_Internal_Boolean_byref_IDtdEntityInfo_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			oldEntity = ((intPtr4 == 0) ? null : new IDtdEntityInfo(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0002A448 File Offset: 0x00028648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498439, RefRangeEnd = 498440, XrefRangeStart = 498428, XrefRangeEnd = 498439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DtdParserProxy_PushExternalSubset(string systemId, string publicId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(systemId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(publicId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushExternalSubset_Internal_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0002A4C8 File Offset: 0x000286C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498445, RefRangeEnd = 498446, XrefRangeStart = 498440, XrefRangeEnd = 498445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_PushInternalDtd(string baseUri, string internalDtd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(internalDtd);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushInternalDtd_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0002A53C File Offset: 0x0002873C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498447, RefRangeEnd = 498448, XrefRangeStart = 498446, XrefRangeEnd = 498447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_Throw(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_Throw_Internal_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0002A598 File Offset: 0x00028798
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498453, RefRangeEnd = 498454, XrefRangeStart = 498448, XrefRangeEnd = 498453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(systemId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keywordLineInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref systemLiteralLineInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnSystemId_Internal_Void_String_LineInfo_LineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0002A618 File Offset: 0x00028818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498459, RefRangeEnd = 498460, XrefRangeStart = 498454, XrefRangeEnd = 498459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DtdParserProxy_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(publicId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keywordLineInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref publicLiteralLineInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnPublicId_Internal_Void_String_LineInfo_LineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0002A698 File Offset: 0x00028898
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498461, RefRangeEnd = 498463, XrefRangeStart = 498460, XrefRangeEnd = 498461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int pos, string res, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0002A71C File Offset: 0x0002891C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498464, RefRangeEnd = 498465, XrefRangeStart = 498463, XrefRangeEnd = 498464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int pos, string res, Il2CppStringArray args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0002A7A0 File Offset: 0x000289A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498469, RefRangeEnd = 498471, XrefRangeStart = 498465, XrefRangeEnd = 498469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(int pos, string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(res);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002A80C File Offset: 0x00028A0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498475, RefRangeEnd = 498477, XrefRangeStart = 498471, XrefRangeEnd = 498475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002A868 File Offset: 0x00028A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498477, XrefRangeEnd = 498486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0002A8E8 File Offset: 0x00028AE8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 498494, RefRangeEnd = 498498, XrefRangeStart = 498486, XrefRangeEnd = 498494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0002A95C File Offset: 0x00028B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498498, XrefRangeEnd = 498504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, string arg, int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0002A9F4 File Offset: 0x00028BF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 498512, RefRangeEnd = 498516, XrefRangeStart = 498504, XrefRangeEnd = 498512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, Il2CppStringArray args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0002AA68 File Offset: 0x00028C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498516, XrefRangeEnd = 498523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, string arg, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0002AAF4 File Offset: 0x00028CF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498531, RefRangeEnd = 498532, XrefRangeStart = 498523, XrefRangeEnd = 498531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(string res, Il2CppStringArray args, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002AB80 File Offset: 0x00028D80
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 498543, RefRangeEnd = 498553, XrefRangeStart = 498532, XrefRangeEnd = 498543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Throw(Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0002ABDC File Offset: 0x00028DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498553, XrefRangeEnd = 498561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReThrow(Exception e, int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ReThrow_Private_Void_Exception_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0002AC5C File Offset: 0x00028E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498561, XrefRangeEnd = 498570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowWithoutLineInfo(string res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0002ACB8 File Offset: 0x00028EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498576, RefRangeEnd = 498577, XrefRangeStart = 498570, XrefRangeEnd = 498576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowWithoutLineInfo(string res, string arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0002AD2C File Offset: 0x00028F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498577, XrefRangeEnd = 498583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowWithoutLineInfo(string res, Il2CppStringArray args, Exception innerException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_Il2CppStringArray_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0002ADB8 File Offset: 0x00028FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498583, XrefRangeEnd = 498587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowInvalidChar(Il2CppStructArray<char> data, int length, int invCharPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invCharPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0002AE38 File Offset: 0x00029038
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498587, RefRangeEnd = 498589, XrefRangeStart = 498587, XrefRangeEnd = 498587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetErrorState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetErrorState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0002AE7C File Offset: 0x0002907C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 498596, RefRangeEnd = 498599, XrefRangeStart = 498589, XrefRangeEnd = 498596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSeverityType severity, string code, string arg, int lineNo, int linePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref severity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(code);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0002AF28 File Offset: 0x00029128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498599, XrefRangeEnd = 498602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendValidationEvent(XmlSeverityType severity, XmlSchemaException exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref severity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0002AF94 File Offset: 0x00029194
		public unsafe bool InAttributeValueIterator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_InAttributeValueIterator_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002AFE4 File Offset: 0x000291E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 498620, RefRangeEnd = 498625, XrefRangeStart = 498602, XrefRangeEnd = 498620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishAttributeValueIterator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishAttributeValueIterator_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0002B028 File Offset: 0x00029228
		public unsafe bool DtdValidation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498363, RefRangeEnd = 498364, XrefRangeStart = 498363, XrefRangeEnd = 498364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdValidation_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0002B078 File Offset: 0x00029278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498625, XrefRangeEnd = 498628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStreamInput(Stream stream, Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0002B0EC File Offset: 0x000292EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498628, XrefRangeEnd = 498629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStreamInput(string baseUriStr, Stream stream, Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_String_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0002B178 File Offset: 0x00029378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498629, XrefRangeEnd = 498630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStreamInput(Uri baseUri, Stream stream, Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0002B204 File Offset: 0x00029404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498630, XrefRangeEnd = 498631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0002B2A8 File Offset: 0x000294A8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 498655, RefRangeEnd = 498665, XrefRangeStart = 498631, XrefRangeEnd = 498655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStreamInput(Uri baseUri, string baseUriStr, Stream stream, Il2CppStructArray<byte> bytes, int byteCount, Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byteCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Il2CppStructArray_1_Byte_Int32_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0002B374 File Offset: 0x00029574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498665, XrefRangeEnd = 498666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTextReaderInput(string baseUriStr, TextReader input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0002B3E8 File Offset: 0x000295E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 498676, RefRangeEnd = 498680, XrefRangeStart = 498666, XrefRangeEnd = 498676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTextReaderInput(string baseUriStr, Uri baseUri, TextReader input)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_Uri_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0002B474 File Offset: 0x00029674
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 498688, RefRangeEnd = 498693, XrefRangeStart = 498680, XrefRangeEnd = 498688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitStringInput(string baseUriStr, Encoding originalEncoding, string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUriStr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(originalEncoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitStringInput_Private_Void_String_Encoding_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002B500 File Offset: 0x00029700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498719, RefRangeEnd = 498721, XrefRangeStart = 498693, XrefRangeEnd = 498719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitFragmentReader(XmlNodeType fragmentType, XmlParserContext parserContext, bool allowXmlDeclFragment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fragmentType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parserContext);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowXmlDeclFragment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InitFragmentReader_Private_Void_XmlNodeType_XmlParserContext_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0002B580 File Offset: 0x00029780
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 498723, RefRangeEnd = 498726, XrefRangeStart = 498721, XrefRangeEnd = 498723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessDtdFromParserContext(XmlParserContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ProcessDtdFromParserContext_Private_Void_XmlParserContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002B5DC File Offset: 0x000297DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498746, RefRangeEnd = 498747, XrefRangeStart = 498726, XrefRangeEnd = 498746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenUrl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OpenUrl_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002B620 File Offset: 0x00029820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498765, RefRangeEnd = 498766, XrefRangeStart = 498747, XrefRangeEnd = 498765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenUrlDelegate(Object xmlResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlResolver);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OpenUrlDelegate_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0002B67C File Offset: 0x0002987C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498778, RefRangeEnd = 498779, XrefRangeStart = 498766, XrefRangeEnd = 498778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Encoding DetectEncoding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_DetectEncoding_Private_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0002B6D4 File Offset: 0x000298D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498803, RefRangeEnd = 498805, XrefRangeStart = 498779, XrefRangeEnd = 498803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupEncoding(Encoding encoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encoding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetupEncoding_Private_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0002B730 File Offset: 0x00029930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498810, RefRangeEnd = 498811, XrefRangeStart = 498805, XrefRangeEnd = 498810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchEncoding(Encoding newEncoding)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newEncoding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SwitchEncoding_Private_Void_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0002B78C File Offset: 0x0002998C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498836, RefRangeEnd = 498837, XrefRangeStart = 498811, XrefRangeEnd = 498836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Encoding CheckEncoding(string newEncodingName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newEncodingName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_CheckEncoding_Private_Encoding_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0002B7FC File Offset: 0x000299FC
		[CallerCount(0)]
		public unsafe void UnDecodeChars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_UnDecodeChars_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0002B840 File Offset: 0x00029A40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 498843, RefRangeEnd = 498845, XrefRangeStart = 498837, XrefRangeEnd = 498843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchEncodingToUTF8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SwitchEncodingToUTF8_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0002B884 File Offset: 0x00029A84
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 498871, RefRangeEnd = 498905, XrefRangeStart = 498845, XrefRangeEnd = 498871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ReadData_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0002B8D4 File Offset: 0x00029AD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498907, RefRangeEnd = 498908, XrefRangeStart = 498905, XrefRangeEnd = 498907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetChars(int maxCharsCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxCharsCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetChars_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0002B938 File Offset: 0x00029B38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498911, RefRangeEnd = 498912, XrefRangeStart = 498908, XrefRangeEnd = 498911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvalidCharRecovery(ref int bytesCount, out int charsCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &bytesCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_InvalidCharRecovery_Private_Void_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x0002B9A4 File Offset: 0x00029BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498912, XrefRangeEnd = 498921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close(bool closeInput)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref closeInput;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_Close_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0002B9F8 File Offset: 0x00029BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 498921, XrefRangeEnd = 498922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShiftBuffer(int sourcePos, int destPos, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sourcePos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ShiftBuffer_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0002BA74 File Offset: 0x00029C74
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499068, RefRangeEnd = 499072, XrefRangeStart = 498922, XrefRangeEnd = 499068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseXmlDeclaration(bool isTextDecl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isTextDecl;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseXmlDeclaration_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002BAD8 File Offset: 0x00029CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499086, RefRangeEnd = 499087, XrefRangeStart = 499072, XrefRangeEnd = 499086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseDocumentContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseDocumentContent_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0002BB28 File Offset: 0x00029D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499106, RefRangeEnd = 499107, XrefRangeStart = 499087, XrefRangeEnd = 499106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseElementContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseElementContent_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0002BB78 File Offset: 0x00029D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499107, XrefRangeEnd = 499133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnclosedElements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnclosedElements_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x0002BBBC File Offset: 0x00029DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499133, XrefRangeEnd = 499156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseElement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0002BC00 File Offset: 0x00029E00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499230, RefRangeEnd = 499232, XrefRangeStart = 499156, XrefRangeEnd = 499230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDefaultAttributesAndNormalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributesAndNormalize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0002BC44 File Offset: 0x00029E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499232, XrefRangeEnd = 499254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseEndElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseEndElement_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0002BC88 File Offset: 0x00029E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499254, XrefRangeEnd = 499290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowTagMismatch(XmlTextReaderImpl.NodeData startTag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(startTag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowTagMismatch_Private_Void_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0002BCE4 File Offset: 0x00029EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499290, XrefRangeEnd = 499330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0002BD28 File Offset: 0x00029F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499334, RefRangeEnd = 499335, XrefRangeStart = 499330, XrefRangeEnd = 499334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ElementNamespaceLookup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ElementNamespaceLookup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0002BD6C File Offset: 0x00029F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499337, RefRangeEnd = 499339, XrefRangeStart = 499335, XrefRangeEnd = 499337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttributeNamespaceLookup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AttributeNamespaceLookup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0002BDB0 File Offset: 0x00029FB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499350, RefRangeEnd = 499351, XrefRangeStart = 499339, XrefRangeEnd = 499350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttributeDuplCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AttributeDuplCheck_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002BDF4 File Offset: 0x00029FF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499360, RefRangeEnd = 499361, XrefRangeStart = 499351, XrefRangeEnd = 499360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDefaultNamespaceDecl(XmlTextReaderImpl.NodeData attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OnDefaultNamespaceDecl_Private_Void_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0002BE50 File Offset: 0x0002A050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499364, RefRangeEnd = 499365, XrefRangeStart = 499361, XrefRangeEnd = 499364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnNamespaceDecl(XmlTextReaderImpl.NodeData attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OnNamespaceDecl_Private_Void_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0002BEAC File Offset: 0x0002A0AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499380, RefRangeEnd = 499383, XrefRangeStart = 499365, XrefRangeEnd = 499380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnXmlReservedAttribute(XmlTextReaderImpl.NodeData attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OnXmlReservedAttribute_Private_Void_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0002BF08 File Offset: 0x0002A108
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499483, RefRangeEnd = 499486, XrefRangeStart = 499383, XrefRangeEnd = 499483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseAttributeValueSlow(int curPos, char quoteChar, XmlTextReaderImpl.NodeData attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref curPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quoteChar;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributeValueSlow_Private_Void_Int32_Char_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0002BF88 File Offset: 0x0002A188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499486, XrefRangeEnd = 499491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAttributeChunkToList(XmlTextReaderImpl.NodeData attr, XmlTextReaderImpl.NodeData chunk, ref XmlTextReaderImpl.NodeData lastChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(lastChunk);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddAttributeChunkToList_Private_Void_NodeData_NodeData_byref_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			lastChunk = ((intPtr4 == 0) ? null : new XmlTextReaderImpl.NodeData(intPtr4));
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0002C034 File Offset: 0x0002A234
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499521, RefRangeEnd = 499523, XrefRangeStart = 499491, XrefRangeEnd = 499521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseText_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002C084 File Offset: 0x0002A284
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 499548, RefRangeEnd = 499557, XrefRangeStart = 499523, XrefRangeEnd = 499548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseText(out int startPos, out int endPos, ref int outOrChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &startPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &endPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outOrChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseText_Private_Boolean_byref_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0002C110 File Offset: 0x0002A310
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499565, RefRangeEnd = 499569, XrefRangeStart = 499557, XrefRangeEnd = 499565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishPartialValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishPartialValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0002C154 File Offset: 0x0002A354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499569, XrefRangeEnd = 499573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishOtherValueIterator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishOtherValueIterator_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0002C198 File Offset: 0x0002A398
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499574, RefRangeEnd = 499578, XrefRangeStart = 499573, XrefRangeEnd = 499574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipPartialTextValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SkipPartialTextValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0002C1DC File Offset: 0x0002A3DC
		[CallerCount(0)]
		public unsafe void FinishReadValueChunk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadValueChunk_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002C220 File Offset: 0x0002A420
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499581, RefRangeEnd = 499585, XrefRangeStart = 499578, XrefRangeEnd = 499581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishReadContentAsBinary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadContentAsBinary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0002C264 File Offset: 0x0002A464
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499595, RefRangeEnd = 499597, XrefRangeStart = 499585, XrefRangeEnd = 499595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishReadElementContentAsBinary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadElementContentAsBinary_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0002C2A8 File Offset: 0x0002A4A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499606, RefRangeEnd = 499607, XrefRangeStart = 499597, XrefRangeEnd = 499606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseRootLevelWhitespace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseRootLevelWhitespace_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0002C2F8 File Offset: 0x0002A4F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499612, RefRangeEnd = 499613, XrefRangeStart = 499607, XrefRangeEnd = 499612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseEntityReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseEntityReference_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0002C33C File Offset: 0x0002A53C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499624, RefRangeEnd = 499627, XrefRangeStart = 499613, XrefRangeEnd = 499624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.EntityType HandleEntityReference(bool isInAttributeValue, XmlTextReaderImpl.EntityExpandType expandType, out int charRefEndPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isInAttributeValue;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expandType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charRefEndPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_HandleEntityReference_Private_EntityType_Boolean_EntityExpandType_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0002C3C8 File Offset: 0x0002A5C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499665, RefRangeEnd = 499668, XrefRangeStart = 499627, XrefRangeEnd = 499665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.EntityType HandleGeneralEntityReference(string name, bool isInAttributeValue, bool pushFakeEntityIfNullResolver, int entityStartLinePos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInAttributeValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pushFakeEntityIfNullResolver;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref entityStartLinePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_HandleGeneralEntityReference_Private_EntityType_String_Boolean_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0002C468 File Offset: 0x0002A668
		public unsafe bool InEntity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_InEntity_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x0002C4B8 File Offset: 0x0002A6B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499673, RefRangeEnd = 499676, XrefRangeStart = 499668, XrefRangeEnd = 499673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleEntityEnd(bool checkEntityNesting)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref checkEntityNesting;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0002C51C File Offset: 0x0002A71C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499685, RefRangeEnd = 499687, XrefRangeStart = 499676, XrefRangeEnd = 499685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupEndEntityNodeInContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetupEndEntityNodeInContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0002C560 File Offset: 0x0002A760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499687, XrefRangeEnd = 499688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupEndEntityNodeInAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetupEndEntityNodeInAttribute_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0002C5A4 File Offset: 0x0002A7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499688, XrefRangeEnd = 499689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParsePI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParsePI_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0002C5F4 File Offset: 0x0002A7F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499712, RefRangeEnd = 499715, XrefRangeStart = 499689, XrefRangeEnd = 499712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParsePI(StringBuilder piInDtdStringBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(piInDtdStringBuilder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParsePI_Private_Boolean_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0002C65C File Offset: 0x0002A85C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499730, RefRangeEnd = 499733, XrefRangeStart = 499715, XrefRangeEnd = 499730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParsePIValue(out int outStartPos, out int outEndPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &outStartPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outEndPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParsePIValue_Private_Boolean_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0002C6D4 File Offset: 0x0002A8D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499745, RefRangeEnd = 499746, XrefRangeStart = 499733, XrefRangeEnd = 499745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseComment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseComment_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0002C724 File Offset: 0x0002A924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499746, XrefRangeEnd = 499747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseCData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseCData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x0002C768 File Offset: 0x0002A968
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499748, RefRangeEnd = 499749, XrefRangeStart = 499747, XrefRangeEnd = 499748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseCDataOrComment(XmlNodeType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseCDataOrComment_Private_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0002C7BC File Offset: 0x0002A9BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 499765, RefRangeEnd = 499773, XrefRangeStart = 499749, XrefRangeEnd = 499765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseCDataOrComment(XmlNodeType type, out int outStartPos, out int outEndPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outStartPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outEndPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseCDataOrComment_Private_Boolean_XmlNodeType_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0002C848 File Offset: 0x0002AA48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499773, XrefRangeEnd = 499790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseDoctypeDecl()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseDoctypeDecl_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0002C898 File Offset: 0x0002AA98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499790, XrefRangeEnd = 499815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseDtd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseDtd_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0002C8DC File Offset: 0x0002AADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499850, RefRangeEnd = 499851, XrefRangeStart = 499815, XrefRangeEnd = 499850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipDtd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SkipDtd_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0002C920 File Offset: 0x0002AB20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499859, RefRangeEnd = 499861, XrefRangeStart = 499851, XrefRangeEnd = 499859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipPublicOrSystemIdLiteral()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SkipPublicOrSystemIdLiteral_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0002C964 File Offset: 0x0002AB64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499878, RefRangeEnd = 499880, XrefRangeStart = 499861, XrefRangeEnd = 499878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipUntil(char stopChar, bool recognizeLiterals)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stopChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recognizeLiterals;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SkipUntil_Private_Void_Char_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0002C9CC File Offset: 0x0002ABCC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 499890, RefRangeEnd = 499906, XrefRangeStart = 499880, XrefRangeEnd = 499890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int EatWhitespaces(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_EatWhitespaces_Private_Int32_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002CA34 File Offset: 0x0002AC34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499906, XrefRangeEnd = 499908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseCharRefInline(int startPos, out int charCount, out XmlTextReaderImpl.EntityType entityType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entityType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseCharRefInline_Private_Int32_Int32_byref_Int32_byref_EntityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0002CAC0 File Offset: 0x0002ACC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499908, XrefRangeEnd = 499912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseNumericCharRef(bool expand, StringBuilder internalSubsetBuilder, out XmlTextReaderImpl.EntityType entityType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entityType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseNumericCharRef_Private_Int32_Boolean_StringBuilder_byref_EntityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0002CB50 File Offset: 0x0002AD50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499928, RefRangeEnd = 499932, XrefRangeStart = 499912, XrefRangeEnd = 499928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseNumericCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder, out int charCount, out XmlTextReaderImpl.EntityType entityType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expand;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entityType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseNumericCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_byref_Int32_byref_EntityType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0002CC08 File Offset: 0x0002AE08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 499934, RefRangeEnd = 499936, XrefRangeStart = 499932, XrefRangeEnd = 499934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseNamedCharRef_Private_Int32_Boolean_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0002CC84 File Offset: 0x0002AE84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 499938, RefRangeEnd = 499941, XrefRangeStart = 499936, XrefRangeEnd = 499938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseNamedCharRefInline(int startPos, bool expand, StringBuilder internalSubsetBuilder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expand;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseNamedCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0002CD14 File Offset: 0x0002AF14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499941, XrefRangeEnd = 499942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseName_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0002CD64 File Offset: 0x0002AF64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 499943, RefRangeEnd = 499944, XrefRangeStart = 499942, XrefRangeEnd = 499943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseQName(out int colonPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &colonPos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseQName_Private_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0002CDC8 File Offset: 0x0002AFC8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 499955, RefRangeEnd = 499964, XrefRangeStart = 499944, XrefRangeEnd = 499955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ParseQName(bool isQName, int startOffset, out int colonPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isQName;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &colonPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseQName_Private_Int32_Boolean_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002CE54 File Offset: 0x0002B054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499964, XrefRangeEnd = 499965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadDataInName(ref int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ReadDataInName_Private_Boolean_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002CEB8 File Offset: 0x0002B0B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 499967, RefRangeEnd = 499971, XrefRangeStart = 499965, XrefRangeEnd = 499967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseEntityName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseEntityName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002CF04 File Offset: 0x0002B104
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 499982, RefRangeEnd = 499991, XrefRangeStart = 499971, XrefRangeEnd = 499982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AddNode(int nodeIndex, int nodeDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddNode_Private_NodeData_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002CF80 File Offset: 0x0002B180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 499991, XrefRangeEnd = 500002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AllocNode(int nodeIndex, int nodeDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodeDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AllocNode_Private_NodeData_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002CFFC File Offset: 0x0002B1FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500004, RefRangeEnd = 500007, XrefRangeStart = 500002, XrefRangeEnd = 500004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AddAttributeNoChecks(string name, int attrDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attrDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddAttributeNoChecks_Private_NodeData_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x0002D07C File Offset: 0x0002B27C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500014, RefRangeEnd = 500015, XrefRangeStart = 500007, XrefRangeEnd = 500014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AddAttribute(int endNamePos, int colonPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref endNamePos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colonPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddAttribute_Private_NodeData_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x0002D0F8 File Offset: 0x0002B2F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500021, RefRangeEnd = 500024, XrefRangeStart = 500015, XrefRangeEnd = 500021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AddAttribute(string localName, string prefix, string nameWPrefix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nameWPrefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddAttribute_Private_NodeData_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002D198 File Offset: 0x0002B398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500024, XrefRangeEnd = 500025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopElementContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PopElementContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002D1DC File Offset: 0x0002B3DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498373, RefRangeEnd = 498374, XrefRangeStart = 498373, XrefRangeEnd = 498374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnNewLine(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002D230 File Offset: 0x0002B430
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500032, RefRangeEnd = 500034, XrefRangeStart = 500025, XrefRangeEnd = 500032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEof()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OnEof_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002D274 File Offset: 0x0002B474
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500035, RefRangeEnd = 500038, XrefRangeStart = 500034, XrefRangeEnd = 500035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string LookupNamespace(XmlTextReaderImpl.NodeData node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_LookupNamespace_Private_String_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002D2D8 File Offset: 0x0002B4D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500051, RefRangeEnd = 500053, XrefRangeStart = 500038, XrefRangeEnd = 500051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNamespace(string prefix, string uri, XmlTextReaderImpl.NodeData attr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002D364 File Offset: 0x0002B564
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500054, RefRangeEnd = 500057, XrefRangeStart = 500053, XrefRangeEnd = 500054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ResetAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x0002D3A8 File Offset: 0x0002B5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500057, XrefRangeEnd = 500058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FullAttributeCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FullAttributeCleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0002D3EC File Offset: 0x0002B5EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500063, RefRangeEnd = 500065, XrefRangeStart = 500058, XrefRangeEnd = 500063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushXmlContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PushXmlContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0002D430 File Offset: 0x0002B630
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500065, XrefRangeEnd = 500066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopXmlContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PopXmlContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0002D474 File Offset: 0x0002B674
		[CallerCount(0)]
		public unsafe XmlNodeType GetWhitespaceType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetWhitespaceType_Private_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0002D4C4 File Offset: 0x0002B6C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500066, RefRangeEnd = 500069, XrefRangeStart = 500066, XrefRangeEnd = 500066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNodeType GetTextNodeType(int orChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref orChars;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetTextNodeType_Private_XmlNodeType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0002D528 File Offset: 0x0002B728
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500082, RefRangeEnd = 500084, XrefRangeStart = 500069, XrefRangeEnd = 500082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushExternalEntityOrSubset(string publicId, string systemId, Uri baseUri, string entityName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(publicId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(systemId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseUri);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(entityName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PushExternalEntityOrSubset_Private_Void_String_String_Uri_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0002D5CC File Offset: 0x0002B7CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500107, RefRangeEnd = 500109, XrefRangeStart = 500084, XrefRangeEnd = 500107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool OpenAndPush(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_OpenAndPush_Private_Boolean_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0002D634 File Offset: 0x0002B834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500127, RefRangeEnd = 500128, XrefRangeStart = 500109, XrefRangeEnd = 500127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PushExternalEntity(IDtdEntityInfo entity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PushExternalEntity_Private_Boolean_IDtdEntityInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0002D69C File Offset: 0x0002B89C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500150, RefRangeEnd = 500152, XrefRangeStart = 500128, XrefRangeEnd = 500150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushInternalEntity(IDtdEntityInfo entity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PushInternalEntity_Private_Void_IDtdEntityInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0002D6F8 File Offset: 0x0002B8F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500156, RefRangeEnd = 500158, XrefRangeStart = 500152, XrefRangeEnd = 500156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopEntity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PopEntity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0002D73C File Offset: 0x0002B93C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500175, RefRangeEnd = 500177, XrefRangeStart = 500158, XrefRangeEnd = 500175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterEntity(IDtdEntityInfo entity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_RegisterEntity_Private_Void_IDtdEntityInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0002D798 File Offset: 0x0002B998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500177, XrefRangeEnd = 500180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterEntity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_UnregisterEntity_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x0002D7DC File Offset: 0x0002B9DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 500192, RefRangeEnd = 500196, XrefRangeStart = 500180, XrefRangeEnd = 500192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushParsingState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PushParsingState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0002D820 File Offset: 0x0002BA20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 500200, RefRangeEnd = 500206, XrefRangeStart = 500196, XrefRangeEnd = 500200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopParsingState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_PopParsingState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0002D864 File Offset: 0x0002BA64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500209, RefRangeEnd = 500210, XrefRangeStart = 500206, XrefRangeEnd = 500209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IncrementalRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_IncrementalRead_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002D8B4 File Offset: 0x0002BAB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500218, RefRangeEnd = 500220, XrefRangeStart = 500210, XrefRangeEnd = 500218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishIncrementalRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_FinishIncrementalRead_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500220, XrefRangeEnd = 500223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseFragmentAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseFragmentAttribute_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0002D948 File Offset: 0x0002BB48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500253, RefRangeEnd = 500254, XrefRangeStart = 500223, XrefRangeEnd = 500253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseAttributeValueChunk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributeValueChunk_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0002D998 File Offset: 0x0002BB98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500255, RefRangeEnd = 500256, XrefRangeStart = 500254, XrefRangeEnd = 500255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseXmlDeclarationFragment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseXmlDeclarationFragment_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0002D9DC File Offset: 0x0002BBDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500256, XrefRangeEnd = 500257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(int pos, string expectedToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0002DA48 File Offset: 0x0002BC48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500257, XrefRangeEnd = 500258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(string expectedToken1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expectedToken1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0002DAA4 File Offset: 0x0002BCA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500259, RefRangeEnd = 500260, XrefRangeStart = 500258, XrefRangeEnd = 500259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002DB28 File Offset: 0x0002BD28
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500289, RefRangeEnd = 500292, XrefRangeStart = 500260, XrefRangeEnd = 500289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedToken(string expectedToken1, string expectedToken2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expectedToken1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expectedToken2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0002DB9C File Offset: 0x0002BD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500292, XrefRangeEnd = 500293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseUnexpectedToken(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x0002DBFC File Offset: 0x0002BDFC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500295, RefRangeEnd = 500298, XrefRangeStart = 500293, XrefRangeEnd = 500295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ParseUnexpectedToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x0002DC48 File Offset: 0x0002BE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500298, XrefRangeEnd = 500305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowExpectingWhitespace(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ThrowExpectingWhitespace_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500306, RefRangeEnd = 500308, XrefRangeStart = 500305, XrefRangeEnd = 500306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndexOfAttributeWithoutPrefix(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetIndexOfAttributeWithoutPrefix_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0002DD04 File Offset: 0x0002BF04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500310, RefRangeEnd = 500312, XrefRangeStart = 500308, XrefRangeEnd = 500310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndexOfAttributeWithPrefix(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetIndexOfAttributeWithPrefix_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0002DD6C File Offset: 0x0002BF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500312, XrefRangeEnd = 500313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ZeroEndingStream(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ZeroEndingStream_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x0002DDD0 File Offset: 0x0002BFD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500327, RefRangeEnd = 500329, XrefRangeStart = 500313, XrefRangeEnd = 500327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseDtdFromParserContext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ParseDtdFromParserContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0002DE14 File Offset: 0x0002C014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500329, XrefRangeEnd = 500330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToNextContentNode(bool moveIfOnContentNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moveIfOnContentNode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x0002DE78 File Offset: 0x0002C078
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500364, RefRangeEnd = 500365, XrefRangeStart = 500330, XrefRangeEnd = 500364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupFromParserContext(XmlParserContext context, XmlReaderSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetupFromParserContext_Private_Void_XmlParserContext_XmlReaderSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0002DEEC File Offset: 0x0002C0EC
		public unsafe override IDtdInfo DtdInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdInfo_Internal_Virtual_get_IDtdInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDtdInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x0002DF50 File Offset: 0x0002C150
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500371, RefRangeEnd = 500373, XrefRangeStart = 500365, XrefRangeEnd = 500371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDtdInfo(IDtdInfo newDtdInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newDtdInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_SetDtdInfo_Internal_Void_IDtdInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000285 RID: 645
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x0002DFAC File Offset: 0x0002C1AC
		public unsafe IValidationEventHandling ValidationEventHandling
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500373, XrefRangeEnd = 500374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_ValidationEventHandling_Internal_set_Void_IValidationEventHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000286 RID: 646
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x0002E008 File Offset: 0x0002C208
		public unsafe XmlTextReaderImpl.OnDefaultAttributeUseDelegate OnDefaultAttributeUse
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500374, XrefRangeEnd = 500375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_OnDefaultAttributeUse_Internal_set_Void_OnDefaultAttributeUseDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000287 RID: 647
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0002E064 File Offset: 0x0002C264
		public unsafe bool XmlValidatingReaderCompatibilityMode
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 500381, RefRangeEnd = 500384, XrefRangeStart = 500375, XrefRangeEnd = 500381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_XmlValidatingReaderCompatibilityMode_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0002E0B8 File Offset: 0x0002C2B8
		public unsafe XmlNodeType FragmentType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_FragmentType_Internal_get_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0002E108 File Offset: 0x0002C308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500384, RefRangeEnd = 500385, XrefRangeStart = 500384, XrefRangeEnd = 500384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeCurrentNodeType(XmlNodeType newNodeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newNodeType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_ChangeCurrentNodeType_Internal_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0002E15C File Offset: 0x0002C35C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500386, RefRangeEnd = 500387, XrefRangeStart = 500385, XrefRangeEnd = 500386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlResolver GetResolver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr3) : null;
		}

		// Token: 0x17000289 RID: 649
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0002E1B4 File Offset: 0x0002C3B4
		public unsafe Object InternalSchemaType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 500389, RefRangeEnd = 500391, XrefRangeStart = 500387, XrefRangeEnd = 500389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_InternalSchemaType_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0002E210 File Offset: 0x0002C410
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0002E268 File Offset: 0x0002C468
		public unsafe Object InternalTypedValue
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 500391, RefRangeEnd = 500392, XrefRangeStart = 500391, XrefRangeEnd = 500391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_InternalTypedValue_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 500394, RefRangeEnd = 500396, XrefRangeStart = 500392, XrefRangeEnd = 500394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_InternalTypedValue_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0002E2C4 File Offset: 0x0002C4C4
		public unsafe bool StandAlone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_StandAlone_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0002E314 File Offset: 0x0002C514
		public unsafe override XmlNamespaceManager NamespaceManager
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NativeMethodInfoPtr_get_NamespaceManager_Internal_Virtual_get_XmlNamespaceManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr3) : null;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0002E378 File Offset: 0x0002C578
		public unsafe bool V1Compat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_get_V1Compat_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500440, RefRangeEnd = 500441, XrefRangeStart = 500396, XrefRangeEnd = 500440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddDefaultAttributeDtd(IDtdDefaultAttributeInfo defAttrInfo, bool definedInDtd, Il2CppReferenceArray<XmlTextReaderImpl.NodeData> nameSortedNodeData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(defAttrInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref definedInDtd;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameSortedNodeData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeDtd_Private_Boolean_IDtdDefaultAttributeInfo_Boolean_Il2CppReferenceArray_1_NodeData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002E45C File Offset: 0x0002C65C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500448, RefRangeEnd = 500449, XrefRangeStart = 500441, XrefRangeEnd = 500448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddDefaultAttributeNonDtd(SchemaAttDef attrDef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attrDef);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeNonDtd_Internal_Boolean_SchemaAttDef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0002E4C4 File Offset: 0x0002C6C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500456, RefRangeEnd = 500457, XrefRangeStart = 500449, XrefRangeEnd = 500456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlTextReaderImpl.NodeData AddDefaultAttributeInternal(string localName, string ns, string prefix, string value, int lineNo, int linePos, int valueLineNo, int valueLinePos, bool isXmlAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(localName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ns);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueLineNo;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueLinePos;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isXmlAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeInternal_Private_NodeData_String_String_String_String_Int32_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
		}

		// Token: 0x1700028E RID: 654
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x0002E5DC File Offset: 0x0002C7DC
		public unsafe bool DisableUndeclaredEntityCheck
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_set_DisableUndeclaredEntityCheck_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0002E630 File Offset: 0x0002C830
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 500463, RefRangeEnd = 500465, XrefRangeStart = 500457, XrefRangeEnd = 500463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UriEqual(Uri uri1, string uri1Str, string uri2Str, XmlResolver resolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri1Str);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri2Str);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_UriEqual_Private_Boolean_Uri_String_String_XmlResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0002E6E0 File Offset: 0x0002C8E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 500468, RefRangeEnd = 500471, XrefRangeStart = 500465, XrefRangeEnd = 500468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterConsumedCharacters(long characters, bool inEntityReference)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref characters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inEntityReference;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_RegisterConsumedCharacters_Private_Void_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002E748 File Offset: 0x0002C948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500486, RefRangeEnd = 500487, XrefRangeStart = 500471, XrefRangeEnd = 500486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StripSpaces(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002E79C File Offset: 0x0002C99C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 500487, RefRangeEnd = 500488, XrefRangeStart = 500487, XrefRangeEnd = 500487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StripSpaces(Il2CppStructArray<char> value, int index, ref int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_StripSpaces_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002E810 File Offset: 0x0002CA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500488, XrefRangeEnd = 500489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlockCopyChars(Il2CppStructArray<char> src, int srcOffset, Il2CppStructArray<char> dst, int dstOffset, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_BlockCopyChars_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002E8AC File Offset: 0x0002CAAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 500489, XrefRangeEnd = 500490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BlockCopy(Il2CppStructArray<byte> src, int srcOffset, Il2CppStructArray<byte> dst, int dstOffset, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NativeMethodInfoPtr_BlockCopy_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002E948 File Offset: 0x0002CB48
		// Note: this type is marked as 'beforefieldinit'.
		static XmlTextReaderImpl()
		{
			Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlTextReaderImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr);
			XmlTextReaderImpl.NativeFieldInfoPtr_useAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "useAsync");
			XmlTextReaderImpl.NativeFieldInfoPtr_laterInitParam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "laterInitParam");
			XmlTextReaderImpl.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "xmlCharType");
			XmlTextReaderImpl.NativeFieldInfoPtr_ps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "ps");
			XmlTextReaderImpl.NativeFieldInfoPtr_parsingFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "parsingFunction");
			XmlTextReaderImpl.NativeFieldInfoPtr_nextParsingFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nextParsingFunction");
			XmlTextReaderImpl.NativeFieldInfoPtr_nextNextParsingFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nextNextParsingFunction");
			XmlTextReaderImpl.NativeFieldInfoPtr_nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nodes");
			XmlTextReaderImpl.NativeFieldInfoPtr_curNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "curNode");
			XmlTextReaderImpl.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "index");
			XmlTextReaderImpl.NativeFieldInfoPtr_curAttrIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "curAttrIndex");
			XmlTextReaderImpl.NativeFieldInfoPtr_attrCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attrCount");
			XmlTextReaderImpl.NativeFieldInfoPtr_attrHashtable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attrHashtable");
			XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplWalkCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attrDuplWalkCount");
			XmlTextReaderImpl.NativeFieldInfoPtr_attrNeedNamespaceLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attrNeedNamespaceLookup");
			XmlTextReaderImpl.NativeFieldInfoPtr_fullAttrCleanup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "fullAttrCleanup");
			XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplSortingArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attrDuplSortingArray");
			XmlTextReaderImpl.NativeFieldInfoPtr_nameTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nameTable");
			XmlTextReaderImpl.NativeFieldInfoPtr_nameTableFromSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nameTableFromSettings");
			XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "xmlResolver");
			XmlTextReaderImpl.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "url");
			XmlTextReaderImpl.NativeFieldInfoPtr_normalize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "normalize");
			XmlTextReaderImpl.NativeFieldInfoPtr_supportNamespaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "supportNamespaces");
			XmlTextReaderImpl.NativeFieldInfoPtr_whitespaceHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "whitespaceHandling");
			XmlTextReaderImpl.NativeFieldInfoPtr_dtdProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "dtdProcessing");
			XmlTextReaderImpl.NativeFieldInfoPtr_entityHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "entityHandling");
			XmlTextReaderImpl.NativeFieldInfoPtr_ignorePIs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "ignorePIs");
			XmlTextReaderImpl.NativeFieldInfoPtr_ignoreComments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "ignoreComments");
			XmlTextReaderImpl.NativeFieldInfoPtr_checkCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "checkCharacters");
			XmlTextReaderImpl.NativeFieldInfoPtr_lineNumberOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "lineNumberOffset");
			XmlTextReaderImpl.NativeFieldInfoPtr_linePositionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "linePositionOffset");
			XmlTextReaderImpl.NativeFieldInfoPtr_closeInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "closeInput");
			XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersInDocument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "maxCharactersInDocument");
			XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersFromEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "maxCharactersFromEntities");
			XmlTextReaderImpl.NativeFieldInfoPtr_v1Compat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "v1Compat");
			XmlTextReaderImpl.NativeFieldInfoPtr_namespaceManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "namespaceManager");
			XmlTextReaderImpl.NativeFieldInfoPtr_lastPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "lastPrefix");
			XmlTextReaderImpl.NativeFieldInfoPtr_xmlContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "xmlContext");
			XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "parsingStatesStack");
			XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStackTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "parsingStatesStackTop");
			XmlTextReaderImpl.NativeFieldInfoPtr_reportedBaseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "reportedBaseUri");
			XmlTextReaderImpl.NativeFieldInfoPtr_reportedEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "reportedEncoding");
			XmlTextReaderImpl.NativeFieldInfoPtr_dtdInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "dtdInfo");
			XmlTextReaderImpl.NativeFieldInfoPtr_fragmentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "fragmentType");
			XmlTextReaderImpl.NativeFieldInfoPtr_fragmentParserContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "fragmentParserContext");
			XmlTextReaderImpl.NativeFieldInfoPtr_fragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "fragment");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadDecoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadDecoder");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadState");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadLineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadLineInfo");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadDepth");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadLeftStartPos");
			XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftEndPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "incReadLeftEndPos");
			XmlTextReaderImpl.NativeFieldInfoPtr_attributeValueBaseEntityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "attributeValueBaseEntityId");
			XmlTextReaderImpl.NativeFieldInfoPtr_emptyEntityInAttributeResolved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "emptyEntityInAttributeResolved");
			XmlTextReaderImpl.NativeFieldInfoPtr_validationEventHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "validationEventHandling");
			XmlTextReaderImpl.NativeFieldInfoPtr_onDefaultAttributeUse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "onDefaultAttributeUse");
			XmlTextReaderImpl.NativeFieldInfoPtr_validatingReaderCompatFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "validatingReaderCompatFlag");
			XmlTextReaderImpl.NativeFieldInfoPtr_addDefaultAttributesAndNormalize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "addDefaultAttributesAndNormalize");
			XmlTextReaderImpl.NativeFieldInfoPtr_stringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "stringBuilder");
			XmlTextReaderImpl.NativeFieldInfoPtr_rootElementParsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "rootElementParsed");
			XmlTextReaderImpl.NativeFieldInfoPtr_standalone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "standalone");
			XmlTextReaderImpl.NativeFieldInfoPtr_nextEntityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "nextEntityId");
			XmlTextReaderImpl.NativeFieldInfoPtr_parsingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "parsingMode");
			XmlTextReaderImpl.NativeFieldInfoPtr_readState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "readState");
			XmlTextReaderImpl.NativeFieldInfoPtr_lastEntity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "lastEntity");
			XmlTextReaderImpl.NativeFieldInfoPtr_afterResetState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "afterResetState");
			XmlTextReaderImpl.NativeFieldInfoPtr_documentStartBytePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "documentStartBytePos");
			XmlTextReaderImpl.NativeFieldInfoPtr_readValueOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "readValueOffset");
			XmlTextReaderImpl.NativeFieldInfoPtr_charactersInDocument = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "charactersInDocument");
			XmlTextReaderImpl.NativeFieldInfoPtr_charactersFromEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "charactersFromEntities");
			XmlTextReaderImpl.NativeFieldInfoPtr_currentEntities = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "currentEntities");
			XmlTextReaderImpl.NativeFieldInfoPtr_disableUndeclaredEntityCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "disableUndeclaredEntityCheck");
			XmlTextReaderImpl.NativeFieldInfoPtr_outerReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "outerReader");
			XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolverIsSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "xmlResolverIsSet");
			XmlTextReaderImpl.NativeFieldInfoPtr_Xml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "Xml");
			XmlTextReaderImpl.NativeFieldInfoPtr_XmlNs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "XmlNs");
			XmlTextReaderImpl.NativeFieldInfoPtr_parseText_dummyTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "parseText_dummyTask");
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664300);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Private_Void_XmlResolver_XmlReaderSettings_XmlParserContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664301);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664302);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_Stream_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664303);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664304);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664305);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_TextReader_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664306);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlNodeType_XmlParserContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664307);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664308);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlReaderSettings_XmlParserContext_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664309);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitUriString_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664310);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_Stream_Il2CppStructArray_1_Byte_Int32_XmlReaderSettings_Uri_String_XmlParserContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664311);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitStream_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664312);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlReaderSettings_String_XmlParserContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664313);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishInitTextReader_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664314);
			XmlTextReaderImpl.NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664315);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664316);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664317);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664318);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664319);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664320);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664321);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664322);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664323);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664324);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664325);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_IsDefault_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664326);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_QuoteChar_Public_Virtual_get_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664327);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664328);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664329);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664330);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664331);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664332);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_CanResolveEntity_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664333);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664334);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664335);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664336);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664337);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664338);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664339);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664340);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664341);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664342);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664343);
			XmlTextReaderImpl.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664344);
			XmlTextReaderImpl.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664345);
			XmlTextReaderImpl.NativeMethodInfoPtr_Skip_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664346);
			XmlTextReaderImpl.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664347);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664348);
			XmlTextReaderImpl.NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664349);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_OuterReader_Internal_set_Void_XmlReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664350);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveOffEntityReference_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664351);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReadString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664352);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_CanReadValueChunk_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664353);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReadValueChunk_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664354);
			XmlTextReaderImpl.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664355);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664356);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664357);
			XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664358);
			XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664359);
			XmlTextReaderImpl.NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664360);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664361);
			XmlTextReaderImpl.NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664362);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Namespaces_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664363);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_Namespaces_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664364);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_Normalization_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664365);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_Normalization_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664366);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_WhitespaceHandling_Internal_set_Void_WhitespaceHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664367);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_EntityHandling_Internal_set_Void_EntityHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664368);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_IsResolverSet_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664369);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664370);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_NameTable_Internal_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664371);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_NamespaceResolver_Internal_get_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664372);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_DtdValidation_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664373);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_Normalization_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664374);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_Namespaces_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664375);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_V1CompatibilityMode_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664376);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_BaseUri_Internal_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664377);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_IsEof_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664378);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ParsingBuffer_Internal_get_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664379);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ParsingBufferLength_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664380);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_CurrentPosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664381);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_DtdParserProxy_CurrentPosition_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664382);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_EntityStackLength_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664383);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_IsEntityEolNormalized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664384);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_ValidationEventHandling_Internal_get_IValidationEventHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664385);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnNewLine_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664386);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_LineNo_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664387);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdParserProxy_LineStartPosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664388);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ReadData_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664389);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseNumericCharRef_Internal_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664390);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseNamedCharRef_Internal_Int32_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664391);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParsePI_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664392);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_ParseComment_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664393);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_IsResolverNull_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664394);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetTempResolver_Private_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664395);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushEntity_Internal_Boolean_IDtdEntityInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664396);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PopEntity_Internal_Boolean_byref_IDtdEntityInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664397);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushExternalSubset_Internal_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664398);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_PushInternalDtd_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664399);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_Throw_Internal_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664400);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnSystemId_Internal_Void_String_LineInfo_LineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664401);
			XmlTextReaderImpl.NativeMethodInfoPtr_DtdParserProxy_OnPublicId_Internal_Void_String_LineInfo_LineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664402);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664403);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664404);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664405);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664406);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664407);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664408);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664409);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664410);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664411);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664412);
			XmlTextReaderImpl.NativeMethodInfoPtr_Throw_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664413);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReThrow_Private_Void_Exception_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664414);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664415);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664416);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_Il2CppStringArray_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664417);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664418);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetErrorState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664419);
			XmlTextReaderImpl.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664420);
			XmlTextReaderImpl.NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664421);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_InAttributeValueIterator_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664422);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishAttributeValueIterator_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664423);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdValidation_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664424);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664425);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_String_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664426);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664427);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664428);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Il2CppStructArray_1_Byte_Int32_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664429);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664430);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_Uri_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664431);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitStringInput_Private_Void_String_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664432);
			XmlTextReaderImpl.NativeMethodInfoPtr_InitFragmentReader_Private_Void_XmlNodeType_XmlParserContext_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664433);
			XmlTextReaderImpl.NativeMethodInfoPtr_ProcessDtdFromParserContext_Private_Void_XmlParserContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664434);
			XmlTextReaderImpl.NativeMethodInfoPtr_OpenUrl_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664435);
			XmlTextReaderImpl.NativeMethodInfoPtr_OpenUrlDelegate_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664436);
			XmlTextReaderImpl.NativeMethodInfoPtr_DetectEncoding_Private_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664437);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetupEncoding_Private_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664438);
			XmlTextReaderImpl.NativeMethodInfoPtr_SwitchEncoding_Private_Void_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664439);
			XmlTextReaderImpl.NativeMethodInfoPtr_CheckEncoding_Private_Encoding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664440);
			XmlTextReaderImpl.NativeMethodInfoPtr_UnDecodeChars_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664441);
			XmlTextReaderImpl.NativeMethodInfoPtr_SwitchEncodingToUTF8_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664442);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReadData_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664443);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetChars_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664444);
			XmlTextReaderImpl.NativeMethodInfoPtr_InvalidCharRecovery_Private_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664445);
			XmlTextReaderImpl.NativeMethodInfoPtr_Close_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664446);
			XmlTextReaderImpl.NativeMethodInfoPtr_ShiftBuffer_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664447);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseXmlDeclaration_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664448);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseDocumentContent_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664449);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseElementContent_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664450);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnclosedElements_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664451);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664452);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributesAndNormalize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664453);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseEndElement_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664454);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowTagMismatch_Private_Void_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664455);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664456);
			XmlTextReaderImpl.NativeMethodInfoPtr_ElementNamespaceLookup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664457);
			XmlTextReaderImpl.NativeMethodInfoPtr_AttributeNamespaceLookup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664458);
			XmlTextReaderImpl.NativeMethodInfoPtr_AttributeDuplCheck_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664459);
			XmlTextReaderImpl.NativeMethodInfoPtr_OnDefaultNamespaceDecl_Private_Void_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664460);
			XmlTextReaderImpl.NativeMethodInfoPtr_OnNamespaceDecl_Private_Void_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664461);
			XmlTextReaderImpl.NativeMethodInfoPtr_OnXmlReservedAttribute_Private_Void_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664462);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributeValueSlow_Private_Void_Int32_Char_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664463);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddAttributeChunkToList_Private_Void_NodeData_NodeData_byref_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664464);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseText_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664465);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseText_Private_Boolean_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664466);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishPartialValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664467);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishOtherValueIterator_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664468);
			XmlTextReaderImpl.NativeMethodInfoPtr_SkipPartialTextValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664469);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadValueChunk_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664470);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadContentAsBinary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664471);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishReadElementContentAsBinary_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664472);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseRootLevelWhitespace_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664473);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseEntityReference_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664474);
			XmlTextReaderImpl.NativeMethodInfoPtr_HandleEntityReference_Private_EntityType_Boolean_EntityExpandType_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664475);
			XmlTextReaderImpl.NativeMethodInfoPtr_HandleGeneralEntityReference_Private_EntityType_String_Boolean_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664476);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_InEntity_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664477);
			XmlTextReaderImpl.NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664478);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetupEndEntityNodeInContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664479);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetupEndEntityNodeInAttribute_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664480);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParsePI_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664481);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParsePI_Private_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664482);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParsePIValue_Private_Boolean_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664483);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseComment_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664484);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseCData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664485);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseCDataOrComment_Private_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664486);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseCDataOrComment_Private_Boolean_XmlNodeType_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664487);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseDoctypeDecl_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664488);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseDtd_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664489);
			XmlTextReaderImpl.NativeMethodInfoPtr_SkipDtd_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664490);
			XmlTextReaderImpl.NativeMethodInfoPtr_SkipPublicOrSystemIdLiteral_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664491);
			XmlTextReaderImpl.NativeMethodInfoPtr_SkipUntil_Private_Void_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664492);
			XmlTextReaderImpl.NativeMethodInfoPtr_EatWhitespaces_Private_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664493);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseCharRefInline_Private_Int32_Int32_byref_Int32_byref_EntityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664494);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseNumericCharRef_Private_Int32_Boolean_StringBuilder_byref_EntityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664495);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseNumericCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_byref_Int32_byref_EntityType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664496);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseNamedCharRef_Private_Int32_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664497);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseNamedCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664498);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseName_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664499);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseQName_Private_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664500);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseQName_Private_Int32_Boolean_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664501);
			XmlTextReaderImpl.NativeMethodInfoPtr_ReadDataInName_Private_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664502);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseEntityName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664503);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddNode_Private_NodeData_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664504);
			XmlTextReaderImpl.NativeMethodInfoPtr_AllocNode_Private_NodeData_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664505);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddAttributeNoChecks_Private_NodeData_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664506);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddAttribute_Private_NodeData_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664507);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddAttribute_Private_NodeData_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664508);
			XmlTextReaderImpl.NativeMethodInfoPtr_PopElementContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664509);
			XmlTextReaderImpl.NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664510);
			XmlTextReaderImpl.NativeMethodInfoPtr_OnEof_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664511);
			XmlTextReaderImpl.NativeMethodInfoPtr_LookupNamespace_Private_String_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664512);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664513);
			XmlTextReaderImpl.NativeMethodInfoPtr_ResetAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664514);
			XmlTextReaderImpl.NativeMethodInfoPtr_FullAttributeCleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664515);
			XmlTextReaderImpl.NativeMethodInfoPtr_PushXmlContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664516);
			XmlTextReaderImpl.NativeMethodInfoPtr_PopXmlContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664517);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetWhitespaceType_Private_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664518);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetTextNodeType_Private_XmlNodeType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664519);
			XmlTextReaderImpl.NativeMethodInfoPtr_PushExternalEntityOrSubset_Private_Void_String_String_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664520);
			XmlTextReaderImpl.NativeMethodInfoPtr_OpenAndPush_Private_Boolean_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664521);
			XmlTextReaderImpl.NativeMethodInfoPtr_PushExternalEntity_Private_Boolean_IDtdEntityInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664522);
			XmlTextReaderImpl.NativeMethodInfoPtr_PushInternalEntity_Private_Void_IDtdEntityInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664523);
			XmlTextReaderImpl.NativeMethodInfoPtr_PopEntity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664524);
			XmlTextReaderImpl.NativeMethodInfoPtr_RegisterEntity_Private_Void_IDtdEntityInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664525);
			XmlTextReaderImpl.NativeMethodInfoPtr_UnregisterEntity_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664526);
			XmlTextReaderImpl.NativeMethodInfoPtr_PushParsingState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664527);
			XmlTextReaderImpl.NativeMethodInfoPtr_PopParsingState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664528);
			XmlTextReaderImpl.NativeMethodInfoPtr_IncrementalRead_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664529);
			XmlTextReaderImpl.NativeMethodInfoPtr_FinishIncrementalRead_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664530);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseFragmentAttribute_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664531);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseAttributeValueChunk_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664532);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseXmlDeclarationFragment_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664533);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664534);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664535);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664536);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664537);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664538);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664539);
			XmlTextReaderImpl.NativeMethodInfoPtr_ThrowExpectingWhitespace_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664540);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetIndexOfAttributeWithoutPrefix_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664541);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetIndexOfAttributeWithPrefix_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664542);
			XmlTextReaderImpl.NativeMethodInfoPtr_ZeroEndingStream_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664543);
			XmlTextReaderImpl.NativeMethodInfoPtr_ParseDtdFromParserContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664544);
			XmlTextReaderImpl.NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664545);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetupFromParserContext_Private_Void_XmlParserContext_XmlReaderSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664546);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_DtdInfo_Internal_Virtual_get_IDtdInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664547);
			XmlTextReaderImpl.NativeMethodInfoPtr_SetDtdInfo_Internal_Void_IDtdInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664548);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_ValidationEventHandling_Internal_set_Void_IValidationEventHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664549);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_OnDefaultAttributeUse_Internal_set_Void_OnDefaultAttributeUseDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664550);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_XmlValidatingReaderCompatibilityMode_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664551);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_FragmentType_Internal_get_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664552);
			XmlTextReaderImpl.NativeMethodInfoPtr_ChangeCurrentNodeType_Internal_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664553);
			XmlTextReaderImpl.NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664554);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_InternalSchemaType_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664555);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_InternalTypedValue_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664556);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_InternalTypedValue_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664557);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_StandAlone_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664558);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_NamespaceManager_Internal_Virtual_get_XmlNamespaceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664559);
			XmlTextReaderImpl.NativeMethodInfoPtr_get_V1Compat_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664560);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeDtd_Private_Boolean_IDtdDefaultAttributeInfo_Boolean_Il2CppReferenceArray_1_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664561);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeNonDtd_Internal_Boolean_SchemaAttDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664562);
			XmlTextReaderImpl.NativeMethodInfoPtr_AddDefaultAttributeInternal_Private_NodeData_String_String_String_String_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664563);
			XmlTextReaderImpl.NativeMethodInfoPtr_set_DisableUndeclaredEntityCheck_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664564);
			XmlTextReaderImpl.NativeMethodInfoPtr_UriEqual_Private_Boolean_Uri_String_String_XmlResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664565);
			XmlTextReaderImpl.NativeMethodInfoPtr_RegisterConsumedCharacters_Private_Void_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664566);
			XmlTextReaderImpl.NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664567);
			XmlTextReaderImpl.NativeMethodInfoPtr_StripSpaces_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664568);
			XmlTextReaderImpl.NativeMethodInfoPtr_BlockCopyChars_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664569);
			XmlTextReaderImpl.NativeMethodInfoPtr_BlockCopy_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, 100664570);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x000089C8 File Offset: 0x00006BC8
		public XmlTextReaderImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000304A8 File Offset: 0x0002E6A8
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000304D0 File Offset: 0x0002E6D0
		public unsafe bool useAsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_useAsync);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_useAsync)) = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000304F4 File Offset: 0x0002E6F4
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x00030528 File Offset: 0x0002E728
		public unsafe XmlTextReaderImpl.LaterInitParam laterInitParam
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_laterInitParam);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.LaterInitParam>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_laterInitParam), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00030550 File Offset: 0x0002E750
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x00030582 File Offset: 0x0002E782
		public XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlCharType);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlCharType), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x000305B8 File Offset: 0x0002E7B8
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x000305EA File Offset: 0x0002E7EA
		public XmlTextReaderImpl.ParsingState ps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ps);
				return new XmlTextReaderImpl.ParsingState(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ps), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00030620 File Offset: 0x0002E820
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00030648 File Offset: 0x0002E848
		public unsafe XmlTextReaderImpl.ParsingFunction parsingFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingFunction)) = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0003066C File Offset: 0x0002E86C
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00030694 File Offset: 0x0002E894
		public unsafe XmlTextReaderImpl.ParsingFunction nextParsingFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextParsingFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextParsingFunction)) = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x000306B8 File Offset: 0x0002E8B8
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x000306E0 File Offset: 0x0002E8E0
		public unsafe XmlTextReaderImpl.ParsingFunction nextNextParsingFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextNextParsingFunction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextNextParsingFunction)) = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x00030704 File Offset: 0x0002E904
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x00030738 File Offset: 0x0002E938
		public unsafe Il2CppReferenceArray<XmlTextReaderImpl.NodeData> nodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlTextReaderImpl.NodeData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00030760 File Offset: 0x0002E960
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00030794 File Offset: 0x0002E994
		public unsafe XmlTextReaderImpl.NodeData curNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_curNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_curNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x000307BC File Offset: 0x0002E9BC
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x000307E4 File Offset: 0x0002E9E4
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00030808 File Offset: 0x0002EA08
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x00030830 File Offset: 0x0002EA30
		public unsafe int curAttrIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_curAttrIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_curAttrIndex)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00030854 File Offset: 0x0002EA54
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x0003087C File Offset: 0x0002EA7C
		public unsafe int attrCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrCount)) = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000308A0 File Offset: 0x0002EAA0
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x000308C8 File Offset: 0x0002EAC8
		public unsafe int attrHashtable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrHashtable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrHashtable)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000308EC File Offset: 0x0002EAEC
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00030914 File Offset: 0x0002EB14
		public unsafe int attrDuplWalkCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplWalkCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplWalkCount)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00030938 File Offset: 0x0002EB38
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x00030960 File Offset: 0x0002EB60
		public unsafe bool attrNeedNamespaceLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrNeedNamespaceLookup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrNeedNamespaceLookup)) = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00030984 File Offset: 0x0002EB84
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x000309AC File Offset: 0x0002EBAC
		public unsafe bool fullAttrCleanup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fullAttrCleanup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fullAttrCleanup)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x000309D0 File Offset: 0x0002EBD0
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x00030A04 File Offset: 0x0002EC04
		public unsafe Il2CppReferenceArray<XmlTextReaderImpl.NodeData> attrDuplSortingArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplSortingArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlTextReaderImpl.NodeData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attrDuplSortingArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00030A2C File Offset: 0x0002EC2C
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x00030A60 File Offset: 0x0002EC60
		public unsafe XmlNameTable nameTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nameTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nameTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00030A88 File Offset: 0x0002EC88
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00030AB0 File Offset: 0x0002ECB0
		public unsafe bool nameTableFromSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nameTableFromSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nameTableFromSettings)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00030AD4 File Offset: 0x0002ECD4
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x00030B08 File Offset: 0x0002ED08
		public unsafe XmlResolver xmlResolver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolver);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00030B30 File Offset: 0x0002ED30
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x00030B59 File Offset: 0x0002ED59
		public unsafe string url
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_url);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00030B80 File Offset: 0x0002ED80
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x00030BA8 File Offset: 0x0002EDA8
		public unsafe bool normalize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_normalize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_normalize)) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00030BCC File Offset: 0x0002EDCC
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x00030BF4 File Offset: 0x0002EDF4
		public unsafe bool supportNamespaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_supportNamespaces);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_supportNamespaces)) = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00030C18 File Offset: 0x0002EE18
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00030C40 File Offset: 0x0002EE40
		public unsafe WhitespaceHandling whitespaceHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_whitespaceHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_whitespaceHandling)) = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00030C64 File Offset: 0x0002EE64
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x00030C8C File Offset: 0x0002EE8C
		public unsafe DtdProcessing dtdProcessing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_dtdProcessing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_dtdProcessing)) = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00030CB0 File Offset: 0x0002EEB0
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x00030CD8 File Offset: 0x0002EED8
		public unsafe EntityHandling entityHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_entityHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_entityHandling)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00030CFC File Offset: 0x0002EEFC
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00030D24 File Offset: 0x0002EF24
		public unsafe bool ignorePIs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ignorePIs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ignorePIs)) = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00030D48 File Offset: 0x0002EF48
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00030D70 File Offset: 0x0002EF70
		public unsafe bool ignoreComments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ignoreComments);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_ignoreComments)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00030D94 File Offset: 0x0002EF94
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x00030DBC File Offset: 0x0002EFBC
		public unsafe bool checkCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_checkCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_checkCharacters)) = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00030DE0 File Offset: 0x0002EFE0
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x00030E08 File Offset: 0x0002F008
		public unsafe int lineNumberOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lineNumberOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lineNumberOffset)) = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00030E2C File Offset: 0x0002F02C
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x00030E54 File Offset: 0x0002F054
		public unsafe int linePositionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_linePositionOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_linePositionOffset)) = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x00030E78 File Offset: 0x0002F078
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x00030EA0 File Offset: 0x0002F0A0
		public unsafe bool closeInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_closeInput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_closeInput)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00030EC4 File Offset: 0x0002F0C4
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x00030EEC File Offset: 0x0002F0EC
		public unsafe long maxCharactersInDocument
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersInDocument);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersInDocument)) = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00030F10 File Offset: 0x0002F110
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x00030F38 File Offset: 0x0002F138
		public unsafe long maxCharactersFromEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersFromEntities);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_maxCharactersFromEntities)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00030F5C File Offset: 0x0002F15C
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00030F84 File Offset: 0x0002F184
		public unsafe bool v1Compat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_v1Compat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_v1Compat)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00030FA8 File Offset: 0x0002F1A8
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x00030FDC File Offset: 0x0002F1DC
		public unsafe XmlNamespaceManager namespaceManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_namespaceManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlNamespaceManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_namespaceManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00031004 File Offset: 0x0002F204
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0003102D File Offset: 0x0002F22D
		public unsafe string lastPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lastPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lastPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00031054 File Offset: 0x0002F254
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00031088 File Offset: 0x0002F288
		public unsafe XmlTextReaderImpl.XmlContext xmlContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.XmlContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x000310B0 File Offset: 0x0002F2B0
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x000310E4 File Offset: 0x0002F2E4
		public unsafe Il2CppReferenceArray<XmlTextReaderImpl.ParsingState> parsingStatesStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<XmlTextReaderImpl.ParsingState>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0003110C File Offset: 0x0002F30C
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00031134 File Offset: 0x0002F334
		public unsafe int parsingStatesStackTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStackTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingStatesStackTop)) = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00031158 File Offset: 0x0002F358
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00031181 File Offset: 0x0002F381
		public unsafe string reportedBaseUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_reportedBaseUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_reportedBaseUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x000311A8 File Offset: 0x0002F3A8
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x000311DC File Offset: 0x0002F3DC
		public unsafe Encoding reportedEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_reportedEncoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_reportedEncoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00031204 File Offset: 0x0002F404
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00031238 File Offset: 0x0002F438
		public unsafe IDtdInfo dtdInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_dtdInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_dtdInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00031260 File Offset: 0x0002F460
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00031288 File Offset: 0x0002F488
		public unsafe XmlNodeType fragmentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragmentType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragmentType)) = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x000312AC File Offset: 0x0002F4AC
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x000312E0 File Offset: 0x0002F4E0
		public unsafe XmlParserContext fragmentParserContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragmentParserContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlParserContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragmentParserContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00031308 File Offset: 0x0002F508
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00031330 File Offset: 0x0002F530
		public unsafe bool fragment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_fragment)) = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00031354 File Offset: 0x0002F554
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00031388 File Offset: 0x0002F588
		public unsafe IncrementalReadDecoder incReadDecoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadDecoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IncrementalReadDecoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadDecoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x000313B0 File Offset: 0x0002F5B0
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x000313D8 File Offset: 0x0002F5D8
		public unsafe XmlTextReaderImpl.IncrementalReadState incReadState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadState)) = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x000313FC File Offset: 0x0002F5FC
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x00031424 File Offset: 0x0002F624
		public unsafe LineInfo incReadLineInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLineInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLineInfo)) = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00031448 File Offset: 0x0002F648
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00031470 File Offset: 0x0002F670
		public unsafe int incReadDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadDepth)) = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00031494 File Offset: 0x0002F694
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x000314BC File Offset: 0x0002F6BC
		public unsafe int incReadLeftStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftStartPos)) = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x000314E0 File Offset: 0x0002F6E0
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x00031508 File Offset: 0x0002F708
		public unsafe int incReadLeftEndPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftEndPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_incReadLeftEndPos)) = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0003152C File Offset: 0x0002F72C
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00031554 File Offset: 0x0002F754
		public unsafe int attributeValueBaseEntityId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attributeValueBaseEntityId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_attributeValueBaseEntityId)) = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00031578 File Offset: 0x0002F778
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x000315A0 File Offset: 0x0002F7A0
		public unsafe bool emptyEntityInAttributeResolved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_emptyEntityInAttributeResolved);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_emptyEntityInAttributeResolved)) = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x000315C4 File Offset: 0x0002F7C4
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x000315F8 File Offset: 0x0002F7F8
		public unsafe IValidationEventHandling validationEventHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_validationEventHandling);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IValidationEventHandling>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_validationEventHandling), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00031620 File Offset: 0x0002F820
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00031654 File Offset: 0x0002F854
		public unsafe XmlTextReaderImpl.OnDefaultAttributeUseDelegate onDefaultAttributeUse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_onDefaultAttributeUse);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_onDefaultAttributeUse), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x0003167C File Offset: 0x0002F87C
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x000316A4 File Offset: 0x0002F8A4
		public unsafe bool validatingReaderCompatFlag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_validatingReaderCompatFlag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_validatingReaderCompatFlag)) = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x000316C8 File Offset: 0x0002F8C8
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x000316F0 File Offset: 0x0002F8F0
		public unsafe bool addDefaultAttributesAndNormalize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_addDefaultAttributesAndNormalize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_addDefaultAttributesAndNormalize)) = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00031714 File Offset: 0x0002F914
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00031748 File Offset: 0x0002F948
		public unsafe StringBuilder stringBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_stringBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_stringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00031770 File Offset: 0x0002F970
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00031798 File Offset: 0x0002F998
		public unsafe bool rootElementParsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_rootElementParsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_rootElementParsed)) = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000317BC File Offset: 0x0002F9BC
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x000317E4 File Offset: 0x0002F9E4
		public unsafe bool standalone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_standalone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_standalone)) = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00031808 File Offset: 0x0002FA08
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00031830 File Offset: 0x0002FA30
		public unsafe int nextEntityId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextEntityId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_nextEntityId)) = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00031854 File Offset: 0x0002FA54
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0003187C File Offset: 0x0002FA7C
		public unsafe XmlTextReaderImpl.ParsingMode parsingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parsingMode)) = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x000318A0 File Offset: 0x0002FAA0
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000318C8 File Offset: 0x0002FAC8
		public unsafe ReadState readState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_readState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_readState)) = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x000318EC File Offset: 0x0002FAEC
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00031920 File Offset: 0x0002FB20
		public unsafe IDtdEntityInfo lastEntity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lastEntity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdEntityInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_lastEntity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00031948 File Offset: 0x0002FB48
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x00031970 File Offset: 0x0002FB70
		public unsafe bool afterResetState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_afterResetState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_afterResetState)) = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00031994 File Offset: 0x0002FB94
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x000319BC File Offset: 0x0002FBBC
		public unsafe int documentStartBytePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_documentStartBytePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_documentStartBytePos)) = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000319E0 File Offset: 0x0002FBE0
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00031A08 File Offset: 0x0002FC08
		public unsafe int readValueOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_readValueOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_readValueOffset)) = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00031A2C File Offset: 0x0002FC2C
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00031A54 File Offset: 0x0002FC54
		public unsafe long charactersInDocument
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_charactersInDocument);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_charactersInDocument)) = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00031A78 File Offset: 0x0002FC78
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00031AA0 File Offset: 0x0002FCA0
		public unsafe long charactersFromEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_charactersFromEntities);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_charactersFromEntities)) = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00031AC4 File Offset: 0x0002FCC4
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00031AF8 File Offset: 0x0002FCF8
		public unsafe Dictionary<IDtdEntityInfo, IDtdEntityInfo> currentEntities
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_currentEntities);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IDtdEntityInfo, IDtdEntityInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_currentEntities), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00031B20 File Offset: 0x0002FD20
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00031B48 File Offset: 0x0002FD48
		public unsafe bool disableUndeclaredEntityCheck
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_disableUndeclaredEntityCheck);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_disableUndeclaredEntityCheck)) = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00031B6C File Offset: 0x0002FD6C
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00031BA0 File Offset: 0x0002FDA0
		public unsafe XmlReader outerReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_outerReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_outerReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00031BC8 File Offset: 0x0002FDC8
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00031BF0 File Offset: 0x0002FDF0
		public unsafe bool xmlResolverIsSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolverIsSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_xmlResolverIsSet)) = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00031C14 File Offset: 0x0002FE14
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00031C3D File Offset: 0x0002FE3D
		public unsafe string Xml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_Xml);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_Xml), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00031C64 File Offset: 0x0002FE64
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00031C8D File Offset: 0x0002FE8D
		public unsafe string XmlNs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_XmlNs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_XmlNs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00031CB4 File Offset: 0x0002FEB4
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00031CE8 File Offset: 0x0002FEE8
		public unsafe Task<Tuple<int, int, int, bool>> parseText_dummyTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parseText_dummyTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<Tuple<int, int, int, bool>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NativeFieldInfoPtr_parseText_dummyTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005C4 RID: 1476
		private static readonly IntPtr NativeFieldInfoPtr_useAsync;

		// Token: 0x040005C5 RID: 1477
		private static readonly IntPtr NativeFieldInfoPtr_laterInitParam;

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeFieldInfoPtr_ps;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeFieldInfoPtr_parsingFunction;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeFieldInfoPtr_nextParsingFunction;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeFieldInfoPtr_nextNextParsingFunction;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeFieldInfoPtr_nodes;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeFieldInfoPtr_curNode;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeFieldInfoPtr_curAttrIndex;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeFieldInfoPtr_attrCount;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeFieldInfoPtr_attrHashtable;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeFieldInfoPtr_attrDuplWalkCount;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeFieldInfoPtr_attrNeedNamespaceLookup;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeFieldInfoPtr_fullAttrCleanup;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeFieldInfoPtr_attrDuplSortingArray;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeFieldInfoPtr_nameTable;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeFieldInfoPtr_nameTableFromSettings;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeFieldInfoPtr_xmlResolver;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeFieldInfoPtr_url;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr_normalize;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr_supportNamespaces;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_whitespaceHandling;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr_dtdProcessing;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeFieldInfoPtr_entityHandling;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeFieldInfoPtr_ignorePIs;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeFieldInfoPtr_ignoreComments;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeFieldInfoPtr_checkCharacters;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeFieldInfoPtr_lineNumberOffset;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeFieldInfoPtr_linePositionOffset;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeFieldInfoPtr_closeInput;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeFieldInfoPtr_maxCharactersInDocument;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeFieldInfoPtr_maxCharactersFromEntities;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeFieldInfoPtr_v1Compat;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeFieldInfoPtr_namespaceManager;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeFieldInfoPtr_lastPrefix;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeFieldInfoPtr_xmlContext;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeFieldInfoPtr_parsingStatesStack;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeFieldInfoPtr_parsingStatesStackTop;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeFieldInfoPtr_reportedBaseUri;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeFieldInfoPtr_reportedEncoding;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeFieldInfoPtr_dtdInfo;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeFieldInfoPtr_fragmentType;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeFieldInfoPtr_fragmentParserContext;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeFieldInfoPtr_fragment;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeFieldInfoPtr_incReadDecoder;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeFieldInfoPtr_incReadState;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeFieldInfoPtr_incReadLineInfo;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeFieldInfoPtr_incReadDepth;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr_incReadLeftStartPos;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeFieldInfoPtr_incReadLeftEndPos;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeFieldInfoPtr_attributeValueBaseEntityId;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeFieldInfoPtr_emptyEntityInAttributeResolved;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeFieldInfoPtr_validationEventHandling;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeFieldInfoPtr_onDefaultAttributeUse;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeFieldInfoPtr_validatingReaderCompatFlag;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeFieldInfoPtr_addDefaultAttributesAndNormalize;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeFieldInfoPtr_stringBuilder;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeFieldInfoPtr_rootElementParsed;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeFieldInfoPtr_standalone;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeFieldInfoPtr_nextEntityId;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeFieldInfoPtr_parsingMode;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeFieldInfoPtr_readState;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeFieldInfoPtr_lastEntity;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeFieldInfoPtr_afterResetState;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeFieldInfoPtr_documentStartBytePos;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr_readValueOffset;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr_charactersInDocument;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr_charactersFromEntities;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeFieldInfoPtr_currentEntities;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeFieldInfoPtr_disableUndeclaredEntityCheck;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeFieldInfoPtr_outerReader;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeFieldInfoPtr_xmlResolverIsSet;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeFieldInfoPtr_Xml;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeFieldInfoPtr_XmlNs;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeFieldInfoPtr_parseText_dummyTask;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlNameTable_0;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_XmlResolver_XmlReaderSettings_XmlParserContext_0;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_0;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Stream_XmlNameTable_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextReader_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlNameTable_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_TextReader_XmlNameTable_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_XmlNodeType_XmlParserContext_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_XmlReaderSettings_XmlParserContext_XmlResolver_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_FinishInitUriString_Private_Void_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Stream_Il2CppStructArray_1_Byte_Int32_XmlReaderSettings_Uri_String_XmlParserContext_Boolean_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_FinishInitStream_Private_Void_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TextReader_XmlReaderSettings_String_XmlParserContext_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_FinishInitTextReader_Private_Void_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_XmlParserContext_XmlReaderSettings_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_get_Settings_Public_Virtual_get_XmlReaderSettings_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_Virtual_get_XmlNodeType_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalName_Public_Virtual_get_String_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceURI_Public_Virtual_get_String_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_Virtual_get_String_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_get_String_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_Virtual_get_Int32_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseURI_Public_Virtual_get_String_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEmptyElement_Public_Virtual_get_Boolean_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDefault_Public_Virtual_get_Boolean_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_get_QuoteChar_Public_Virtual_get_Char_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlSpace_Public_Virtual_get_XmlSpace_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlLang_Public_Virtual_get_String_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadState_Public_Virtual_get_ReadState_0;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeMethodInfoPtr_get_EOF_Public_Virtual_get_Boolean_0;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeMethodInfoPtr_get_NameTable_Public_Virtual_get_XmlNameTable_0;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeMethodInfoPtr_get_CanResolveEntity_Public_Virtual_get_Boolean_0;

		// Token: 0x04000633 RID: 1587
		private static readonly IntPtr NativeMethodInfoPtr_get_AttributeCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000634 RID: 1588
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_0;

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_String_String_0;

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Virtual_String_Int32_0;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Boolean_String_0;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeMethodInfoPtr_MoveToAttribute_Public_Virtual_Void_Int32_0;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeMethodInfoPtr_MoveToFirstAttribute_Public_Virtual_Boolean_0;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextAttribute_Public_Virtual_Boolean_0;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeMethodInfoPtr_MoveToElement_Public_Virtual_Boolean_0;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeMethodInfoPtr_FinishInit_Private_Void_0;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeMethodInfoPtr_Skip_Public_Virtual_Void_0;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttributeValue_Public_Virtual_Boolean_0;

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeMethodInfoPtr_ResolveEntity_Public_Virtual_Void_0;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeMethodInfoPtr_set_OuterReader_Internal_set_Void_XmlReader_0;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeMethodInfoPtr_MoveOffEntityReference_Internal_Void_0;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeMethodInfoPtr_ReadString_Public_Virtual_String_0;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeMethodInfoPtr_get_CanReadValueChunk_Public_Virtual_get_Boolean_0;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeMethodInfoPtr_ReadValueChunk_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_GetNamespacesInScope_Private_Virtual_Final_New_IDictionary_2_String_String_XmlNamespaceScope_0;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupNamespace_Private_Virtual_Final_New_String_String_0;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IXmlNamespaceResolver_LookupPrefix_Private_Virtual_Final_New_String_String_0;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeMethodInfoPtr_GetNamespacesInScope_Internal_IDictionary_2_String_String_XmlNamespaceScope_0;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeMethodInfoPtr_LookupPrefix_Internal_String_String_0;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespaces_Internal_get_Boolean_0;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespaces_Internal_set_Void_Boolean_0;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeMethodInfoPtr_get_Normalization_Internal_get_Boolean_0;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeMethodInfoPtr_set_Normalization_Internal_set_Void_Boolean_0;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeMethodInfoPtr_set_WhitespaceHandling_Internal_set_Void_WhitespaceHandling_0;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeMethodInfoPtr_set_EntityHandling_Internal_set_Void_EntityHandling_0;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeMethodInfoPtr_get_IsResolverSet_Internal_get_Boolean_0;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlResolver_Internal_set_Void_XmlResolver_0;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_NameTable_Internal_get_XmlNameTable_0;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_NamespaceResolver_Internal_get_IXmlNamespaceResolver_0;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_DtdValidation_Internal_get_Boolean_0;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_Normalization_Internal_get_Boolean_0;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_Namespaces_Internal_get_Boolean_0;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_V1CompatibilityMode_Internal_get_Boolean_0;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_BaseUri_Internal_get_Uri_0;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_IsEof_Internal_get_Boolean_0;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_ParsingBuffer_Internal_get_Il2CppStructArray_1_Char_0;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_ParsingBufferLength_Internal_get_Int32_0;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_CurrentPosition_Internal_get_Int32_0;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeMethodInfoPtr_set_DtdParserProxy_CurrentPosition_Internal_set_Void_Int32_0;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_EntityStackLength_Internal_get_Int32_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_IsEntityEolNormalized_Internal_get_Boolean_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_ValidationEventHandling_Internal_get_IValidationEventHandling_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_OnNewLine_Internal_Void_Int32_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_LineNo_Internal_get_Int32_0;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdParserProxy_LineStartPosition_Internal_get_Int32_0;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_ReadData_Internal_Int32_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_ParseNumericCharRef_Internal_Int32_StringBuilder_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_ParseNamedCharRef_Internal_Int32_Boolean_StringBuilder_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_ParsePI_Internal_Void_StringBuilder_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_ParseComment_Internal_Void_StringBuilder_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_get_IsResolverNull_Private_get_Boolean_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_GetTempResolver_Private_XmlResolver_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_PushEntity_Internal_Boolean_IDtdEntityInfo_byref_Int32_0;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_PopEntity_Internal_Boolean_byref_IDtdEntityInfo_byref_Int32_0;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_PushExternalSubset_Internal_Boolean_String_String_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_PushInternalDtd_Internal_Void_String_String_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_Throw_Internal_Void_Exception_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_OnSystemId_Internal_Void_String_LineInfo_LineInfo_0;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr_DtdParserProxy_OnPublicId_Internal_Void_String_LineInfo_LineInfo_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_String_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_Il2CppStringArray_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Int32_String_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_Int32_Int32_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_String_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_String_Int32_Int32_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_String_Exception_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_String_Il2CppStringArray_Exception_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_Throw_Private_Void_Exception_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_ReThrow_Private_Void_Exception_Int32_Int32_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_String_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_ThrowWithoutLineInfo_Private_Void_String_Il2CppStringArray_Exception_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_ThrowInvalidChar_Private_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_SetErrorState_Private_Void_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_String_String_Int32_Int32_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_SendValidationEvent_Private_Void_XmlSeverityType_XmlSchemaException_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_get_InAttributeValueIterator_Private_get_Boolean_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr_FinishAttributeValueIterator_Private_Void_0;

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdValidation_Private_get_Boolean_0;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeMethodInfoPtr_InitStreamInput_Private_Void_Stream_Encoding_0;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeMethodInfoPtr_InitStreamInput_Private_Void_String_Stream_Encoding_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_Stream_Encoding_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Encoding_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeMethodInfoPtr_InitStreamInput_Private_Void_Uri_String_Stream_Il2CppStructArray_1_Byte_Int32_Encoding_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_TextReader_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_InitTextReaderInput_Private_Void_String_Uri_TextReader_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_InitStringInput_Private_Void_String_Encoding_String_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr_InitFragmentReader_Private_Void_XmlNodeType_XmlParserContext_Boolean_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDtdFromParserContext_Private_Void_XmlParserContext_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_OpenUrl_Private_Void_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_OpenUrlDelegate_Private_Void_Object_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_DetectEncoding_Private_Encoding_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_SetupEncoding_Private_Void_Encoding_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_SwitchEncoding_Private_Void_Encoding_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_CheckEncoding_Private_Encoding_String_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_UnDecodeChars_Private_Void_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr_SwitchEncodingToUTF8_Private_Void_0;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Private_Int32_0;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_GetChars_Private_Int32_Int32_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_InvalidCharRecovery_Private_Void_byref_Int32_byref_Int32_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_Close_Internal_Void_Boolean_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_ShiftBuffer_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_ParseXmlDeclaration_Private_Boolean_Boolean_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_ParseDocumentContent_Private_Boolean_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_ParseElementContent_Private_Boolean_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnclosedElements_Private_Void_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_ParseElement_Private_Void_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_AddDefaultAttributesAndNormalize_Private_Void_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_ParseEndElement_Private_Void_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_ThrowTagMismatch_Private_Void_NodeData_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttributes_Private_Void_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_ElementNamespaceLookup_Private_Void_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_AttributeNamespaceLookup_Private_Void_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_AttributeDuplCheck_Private_Void_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_OnDefaultNamespaceDecl_Private_Void_NodeData_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_OnNamespaceDecl_Private_Void_NodeData_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_OnXmlReservedAttribute_Private_Void_NodeData_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttributeValueSlow_Private_Void_Int32_Char_NodeData_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_AddAttributeChunkToList_Private_Void_NodeData_NodeData_byref_NodeData_0;

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeMethodInfoPtr_ParseText_Private_Boolean_0;

		// Token: 0x040006B7 RID: 1719
		private static readonly IntPtr NativeMethodInfoPtr_ParseText_Private_Boolean_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeMethodInfoPtr_FinishPartialValue_Private_Void_0;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeMethodInfoPtr_FinishOtherValueIterator_Private_Void_0;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeMethodInfoPtr_SkipPartialTextValue_Private_Void_0;

		// Token: 0x040006BB RID: 1723
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadValueChunk_Private_Void_0;

		// Token: 0x040006BC RID: 1724
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadContentAsBinary_Private_Void_0;

		// Token: 0x040006BD RID: 1725
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadElementContentAsBinary_Private_Void_0;

		// Token: 0x040006BE RID: 1726
		private static readonly IntPtr NativeMethodInfoPtr_ParseRootLevelWhitespace_Private_Boolean_0;

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeMethodInfoPtr_ParseEntityReference_Private_Void_0;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeMethodInfoPtr_HandleEntityReference_Private_EntityType_Boolean_EntityExpandType_byref_Int32_0;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeMethodInfoPtr_HandleGeneralEntityReference_Private_EntityType_String_Boolean_Boolean_Int32_0;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeMethodInfoPtr_get_InEntity_Private_get_Boolean_0;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeMethodInfoPtr_HandleEntityEnd_Private_Boolean_Boolean_0;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeMethodInfoPtr_SetupEndEntityNodeInContent_Private_Void_0;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr_SetupEndEntityNodeInAttribute_Private_Void_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr_ParsePI_Private_Boolean_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_ParsePI_Private_Boolean_StringBuilder_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_ParsePIValue_Private_Boolean_byref_Int32_byref_Int32_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_ParseComment_Private_Boolean_0;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr_ParseCData_Private_Void_0;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeMethodInfoPtr_ParseCDataOrComment_Private_Void_XmlNodeType_0;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeMethodInfoPtr_ParseCDataOrComment_Private_Boolean_XmlNodeType_byref_Int32_byref_Int32_0;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_ParseDoctypeDecl_Private_Boolean_0;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_ParseDtd_Private_Void_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_SkipDtd_Private_Void_0;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeMethodInfoPtr_SkipPublicOrSystemIdLiteral_Private_Void_0;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeMethodInfoPtr_SkipUntil_Private_Void_Char_Boolean_0;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeMethodInfoPtr_EatWhitespaces_Private_Int32_StringBuilder_0;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeMethodInfoPtr_ParseCharRefInline_Private_Int32_Int32_byref_Int32_byref_EntityType_0;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumericCharRef_Private_Int32_Boolean_StringBuilder_byref_EntityType_0;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumericCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_byref_Int32_byref_EntityType_0;

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeMethodInfoPtr_ParseNamedCharRef_Private_Int32_Boolean_StringBuilder_0;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeMethodInfoPtr_ParseNamedCharRefInline_Private_Int32_Int32_Boolean_StringBuilder_0;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeMethodInfoPtr_ParseName_Private_Int32_0;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeMethodInfoPtr_ParseQName_Private_Int32_byref_Int32_0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr_ParseQName_Private_Int32_Boolean_Int32_byref_Int32_0;

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeMethodInfoPtr_ReadDataInName_Private_Boolean_byref_Int32_0;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeMethodInfoPtr_ParseEntityName_Private_String_0;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeMethodInfoPtr_AddNode_Private_NodeData_Int32_Int32_0;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeMethodInfoPtr_AllocNode_Private_NodeData_Int32_Int32_0;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeMethodInfoPtr_AddAttributeNoChecks_Private_NodeData_String_Int32_0;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Private_NodeData_Int32_Int32_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_AddAttribute_Private_NodeData_String_String_String_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_PopElementContext_Private_Void_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_OnEof_Private_Void_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Private_String_NodeData_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_AddNamespace_Private_Void_String_String_NodeData_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_ResetAttributes_Private_Void_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_FullAttributeCleanup_Private_Void_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_PushXmlContext_Private_Void_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_PopXmlContext_Private_Void_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_GetWhitespaceType_Private_XmlNodeType_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_GetTextNodeType_Private_XmlNodeType_Int32_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_PushExternalEntityOrSubset_Private_Void_String_String_Uri_String_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_OpenAndPush_Private_Boolean_Uri_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_PushExternalEntity_Private_Boolean_IDtdEntityInfo_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_PushInternalEntity_Private_Void_IDtdEntityInfo_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_PopEntity_Private_Void_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_RegisterEntity_Private_Void_IDtdEntityInfo_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterEntity_Private_Void_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_PushParsingState_Private_Void_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_PopParsingState_Private_Void_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr_IncrementalRead_Private_Int32_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr_FinishIncrementalRead_Private_Void_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr_ParseFragmentAttribute_Private_Boolean_0;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr_ParseAttributeValueChunk_Private_Boolean_0;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeMethodInfoPtr_ParseXmlDeclarationFragment_Private_Void_0;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_0;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_Int32_String_String_0;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedToken_Private_Void_String_String_0;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_Int32_0;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnexpectedToken_Private_String_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeMethodInfoPtr_ThrowExpectingWhitespace_Private_Void_Int32_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexOfAttributeWithoutPrefix_Private_Int32_String_0;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexOfAttributeWithPrefix_Private_Int32_String_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_ZeroEndingStream_Private_Boolean_Int32_0;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr_ParseDtdFromParserContext_Private_Void_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_MoveToNextContentNode_Private_Boolean_Boolean_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_SetupFromParserContext_Private_Void_XmlParserContext_XmlReaderSettings_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_get_DtdInfo_Internal_Virtual_get_IDtdInfo_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_SetDtdInfo_Internal_Void_IDtdInfo_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_set_ValidationEventHandling_Internal_set_Void_IValidationEventHandling_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_set_OnDefaultAttributeUse_Internal_set_Void_OnDefaultAttributeUseDelegate_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlValidatingReaderCompatibilityMode_Internal_set_Void_Boolean_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_get_FragmentType_Internal_get_XmlNodeType_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_ChangeCurrentNodeType_Internal_Void_XmlNodeType_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_GetResolver_Internal_XmlResolver_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_set_InternalSchemaType_Internal_set_Void_Object_0;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalTypedValue_Internal_get_Object_0;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr_set_InternalTypedValue_Internal_set_Void_Object_0;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeMethodInfoPtr_get_StandAlone_Internal_get_Boolean_0;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr_get_NamespaceManager_Internal_Virtual_get_XmlNamespaceManager_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_get_V1Compat_Internal_get_Boolean_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr_AddDefaultAttributeDtd_Private_Boolean_IDtdDefaultAttributeInfo_Boolean_Il2CppReferenceArray_1_NodeData_0;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeMethodInfoPtr_AddDefaultAttributeNonDtd_Internal_Boolean_SchemaAttDef_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr_AddDefaultAttributeInternal_Private_NodeData_String_String_String_String_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeMethodInfoPtr_set_DisableUndeclaredEntityCheck_Internal_set_Void_Boolean_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr_UriEqual_Private_Boolean_Uri_String_String_XmlResolver_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_RegisterConsumedCharacters_Private_Void_Int64_Boolean_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr_StripSpaces_Internal_Static_String_String_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_StripSpaces_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_byref_Int32_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_BlockCopyChars_Internal_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr_BlockCopy_Internal_Static_Void_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x02000058 RID: 88
		public enum ParsingFunction
		{
			// Token: 0x04000721 RID: 1825
			ElementContent,
			// Token: 0x04000722 RID: 1826
			NoData,
			// Token: 0x04000723 RID: 1827
			OpenUrl,
			// Token: 0x04000724 RID: 1828
			SwitchToInteractive,
			// Token: 0x04000725 RID: 1829
			SwitchToInteractiveXmlDecl,
			// Token: 0x04000726 RID: 1830
			DocumentContent,
			// Token: 0x04000727 RID: 1831
			MoveToElementContent,
			// Token: 0x04000728 RID: 1832
			PopElementContext,
			// Token: 0x04000729 RID: 1833
			PopEmptyElementContext,
			// Token: 0x0400072A RID: 1834
			ResetAttributesRootLevel,
			// Token: 0x0400072B RID: 1835
			Error,
			// Token: 0x0400072C RID: 1836
			Eof,
			// Token: 0x0400072D RID: 1837
			ReaderClosed,
			// Token: 0x0400072E RID: 1838
			EntityReference,
			// Token: 0x0400072F RID: 1839
			InIncrementalRead,
			// Token: 0x04000730 RID: 1840
			FragmentAttribute,
			// Token: 0x04000731 RID: 1841
			ReportEndEntity,
			// Token: 0x04000732 RID: 1842
			AfterResolveEntityInContent,
			// Token: 0x04000733 RID: 1843
			AfterResolveEmptyEntityInContent,
			// Token: 0x04000734 RID: 1844
			XmlDeclarationFragment,
			// Token: 0x04000735 RID: 1845
			GoToEof,
			// Token: 0x04000736 RID: 1846
			PartialTextValue,
			// Token: 0x04000737 RID: 1847
			InReadAttributeValue,
			// Token: 0x04000738 RID: 1848
			InReadValueChunk,
			// Token: 0x04000739 RID: 1849
			InReadContentAsBinary,
			// Token: 0x0400073A RID: 1850
			InReadElementContentAsBinary
		}

		// Token: 0x02000059 RID: 89
		public enum ParsingMode
		{
			// Token: 0x0400073C RID: 1852
			Full,
			// Token: 0x0400073D RID: 1853
			SkipNode,
			// Token: 0x0400073E RID: 1854
			SkipContent
		}

		// Token: 0x0200005A RID: 90
		public enum EntityType
		{
			// Token: 0x04000740 RID: 1856
			CharacterDec,
			// Token: 0x04000741 RID: 1857
			CharacterHex,
			// Token: 0x04000742 RID: 1858
			CharacterNamed,
			// Token: 0x04000743 RID: 1859
			Expanded,
			// Token: 0x04000744 RID: 1860
			Skipped,
			// Token: 0x04000745 RID: 1861
			FakeExpanded,
			// Token: 0x04000746 RID: 1862
			Unexpanded,
			// Token: 0x04000747 RID: 1863
			ExpandedInAttribute
		}

		// Token: 0x0200005B RID: 91
		public enum EntityExpandType
		{
			// Token: 0x04000749 RID: 1865
			All,
			// Token: 0x0400074A RID: 1866
			OnlyGeneral,
			// Token: 0x0400074B RID: 1867
			OnlyCharacter
		}

		// Token: 0x0200005C RID: 92
		public enum IncrementalReadState
		{
			// Token: 0x0400074D RID: 1869
			Text,
			// Token: 0x0400074E RID: 1870
			StartTag,
			// Token: 0x0400074F RID: 1871
			PI,
			// Token: 0x04000750 RID: 1872
			EnumValue3,
			// Token: 0x04000751 RID: 1873
			Comment,
			// Token: 0x04000752 RID: 1874
			Attributes,
			// Token: 0x04000753 RID: 1875
			AttributeValue,
			// Token: 0x04000754 RID: 1876
			ReadData,
			// Token: 0x04000755 RID: 1877
			EndElement,
			// Token: 0x04000756 RID: 1878
			End,
			// Token: 0x04000757 RID: 1879
			ReadValueChunk_OnCachedValue,
			// Token: 0x04000758 RID: 1880
			ReadValueChunk_OnPartialValue,
			// Token: 0x04000759 RID: 1881
			ReadContentAsBinary_OnCachedValue,
			// Token: 0x0400075A RID: 1882
			ReadContentAsBinary_OnPartialValue,
			// Token: 0x0400075B RID: 1883
			ReadContentAsBinary_End
		}

		// Token: 0x0200005D RID: 93
		public class LaterInitParam : Object
		{
			// Token: 0x06000881 RID: 2177 RVA: 0x00031D10 File Offset: 0x0002FF10
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 497430, RefRangeEnd = 497433, XrefRangeStart = 497429, XrefRangeEnd = 497430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LaterInitParam()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.LaterInitParam.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000882 RID: 2178 RVA: 0x00031D5C File Offset: 0x0002FF5C
			// Note: this type is marked as 'beforefieldinit'.
			static LaterInitParam()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "LaterInitParam");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr);
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_useAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "useAsync");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputStream");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputBytes");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputByteCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputByteCount");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputbaseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputbaseUri");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputUriStr");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriResolver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputUriResolver");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputContext");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputTextReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "inputTextReader");
				XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_initType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, "initType");
				XmlTextReaderImpl.LaterInitParam.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.LaterInitParam>.NativeClassPtr, 100664571);
			}

			// Token: 0x06000883 RID: 2179 RVA: 0x000021EC File Offset: 0x000003EC
			public LaterInitParam(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700028F RID: 655
			// (get) Token: 0x06000884 RID: 2180 RVA: 0x00031E64 File Offset: 0x00030064
			// (set) Token: 0x06000885 RID: 2181 RVA: 0x00031E8C File Offset: 0x0003008C
			public unsafe bool useAsync
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_useAsync);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_useAsync)) = value;
				}
			}

			// Token: 0x17000290 RID: 656
			// (get) Token: 0x06000886 RID: 2182 RVA: 0x00031EB0 File Offset: 0x000300B0
			// (set) Token: 0x06000887 RID: 2183 RVA: 0x00031EE4 File Offset: 0x000300E4
			public unsafe Stream inputStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputStream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputStream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000291 RID: 657
			// (get) Token: 0x06000888 RID: 2184 RVA: 0x00031F0C File Offset: 0x0003010C
			// (set) Token: 0x06000889 RID: 2185 RVA: 0x00031F40 File Offset: 0x00030140
			public unsafe Il2CppStructArray<byte> inputBytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputBytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputBytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000292 RID: 658
			// (get) Token: 0x0600088A RID: 2186 RVA: 0x00031F68 File Offset: 0x00030168
			// (set) Token: 0x0600088B RID: 2187 RVA: 0x00031F90 File Offset: 0x00030190
			public unsafe int inputByteCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputByteCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputByteCount)) = value;
				}
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x0600088C RID: 2188 RVA: 0x00031FB4 File Offset: 0x000301B4
			// (set) Token: 0x0600088D RID: 2189 RVA: 0x00031FE8 File Offset: 0x000301E8
			public unsafe Uri inputbaseUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputbaseUri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputbaseUri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000294 RID: 660
			// (get) Token: 0x0600088E RID: 2190 RVA: 0x00032010 File Offset: 0x00030210
			// (set) Token: 0x0600088F RID: 2191 RVA: 0x00032039 File Offset: 0x00030239
			public unsafe string inputUriStr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriStr);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriStr), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x06000890 RID: 2192 RVA: 0x00032060 File Offset: 0x00030260
			// (set) Token: 0x06000891 RID: 2193 RVA: 0x00032094 File Offset: 0x00030294
			public unsafe XmlResolver inputUriResolver
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriResolver);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlResolver>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputUriResolver), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x06000892 RID: 2194 RVA: 0x000320BC File Offset: 0x000302BC
			// (set) Token: 0x06000893 RID: 2195 RVA: 0x000320F0 File Offset: 0x000302F0
			public unsafe XmlParserContext inputContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlParserContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000894 RID: 2196 RVA: 0x00032118 File Offset: 0x00030318
			// (set) Token: 0x06000895 RID: 2197 RVA: 0x0003214C File Offset: 0x0003034C
			public unsafe TextReader inputTextReader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputTextReader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_inputTextReader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000298 RID: 664
			// (get) Token: 0x06000896 RID: 2198 RVA: 0x00032174 File Offset: 0x00030374
			// (set) Token: 0x06000897 RID: 2199 RVA: 0x0003219C File Offset: 0x0003039C
			public unsafe XmlTextReaderImpl.InitInputType initType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_initType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.LaterInitParam.NativeFieldInfoPtr_initType)) = value;
				}
			}

			// Token: 0x0400075C RID: 1884
			private static readonly IntPtr NativeFieldInfoPtr_useAsync;

			// Token: 0x0400075D RID: 1885
			private static readonly IntPtr NativeFieldInfoPtr_inputStream;

			// Token: 0x0400075E RID: 1886
			private static readonly IntPtr NativeFieldInfoPtr_inputBytes;

			// Token: 0x0400075F RID: 1887
			private static readonly IntPtr NativeFieldInfoPtr_inputByteCount;

			// Token: 0x04000760 RID: 1888
			private static readonly IntPtr NativeFieldInfoPtr_inputbaseUri;

			// Token: 0x04000761 RID: 1889
			private static readonly IntPtr NativeFieldInfoPtr_inputUriStr;

			// Token: 0x04000762 RID: 1890
			private static readonly IntPtr NativeFieldInfoPtr_inputUriResolver;

			// Token: 0x04000763 RID: 1891
			private static readonly IntPtr NativeFieldInfoPtr_inputContext;

			// Token: 0x04000764 RID: 1892
			private static readonly IntPtr NativeFieldInfoPtr_inputTextReader;

			// Token: 0x04000765 RID: 1893
			private static readonly IntPtr NativeFieldInfoPtr_initType;

			// Token: 0x04000766 RID: 1894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200005E RID: 94
		public enum InitInputType
		{
			// Token: 0x04000768 RID: 1896
			UriString,
			// Token: 0x04000769 RID: 1897
			Stream,
			// Token: 0x0400076A RID: 1898
			TextReader,
			// Token: 0x0400076B RID: 1899
			Invalid
		}

		// Token: 0x0200005F RID: 95
		public sealed class ParsingState : ValueType
		{
			// Token: 0x06000898 RID: 2200 RVA: 0x000321C0 File Offset: 0x000303C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497443, RefRangeEnd = 497444, XrefRangeStart = 497433, XrefRangeEnd = 497443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000899 RID: 2201 RVA: 0x00032208 File Offset: 0x00030408
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 497444, RefRangeEnd = 497447, XrefRangeStart = 497444, XrefRangeEnd = 497444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Close(bool closeInput)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref closeInput;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_Close_Internal_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170002AE RID: 686
			// (get) Token: 0x0600089A RID: 2202 RVA: 0x00032264 File Offset: 0x00030464
			public unsafe int LineNo
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002AF RID: 687
			// (get) Token: 0x0600089B RID: 2203 RVA: 0x000322BC File Offset: 0x000304BC
			public unsafe int LinePos
			{
				[CallerCount(28)]
				[CachedScanResults(RefRangeStart = 497447, RefRangeEnd = 497475, XrefRangeStart = 497447, XrefRangeEnd = 497447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600089C RID: 2204 RVA: 0x00032314 File Offset: 0x00030514
			// Note: this type is marked as 'beforefieldinit'.
			static ParsingState()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "ParsingState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr);
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "chars");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "charPos");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charsUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "charsUsed");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "encoding");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_appendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "appendMode");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "stream");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "decoder");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "bytes");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "bytePos");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytesUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "bytesUsed");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_textReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "textReader");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "lineNo");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "lineStartPos");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUriStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "baseUriStr");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "baseUri");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isEof = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "isEof");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isStreamEof = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "isStreamEof");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "entity");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "entityId");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_eolNormalized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "eolNormalized");
				XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityResolvedManually = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, "entityResolvedManually");
				XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, 100664572);
				XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_Close_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, 100664573);
				XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, 100664574);
				XmlTextReaderImpl.ParsingState.NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr, 100664575);
			}

			// Token: 0x0600089D RID: 2205 RVA: 0x0000A113 File Offset: 0x00008313
			public ParsingState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600089E RID: 2206 RVA: 0x00032533 File Offset: 0x00030733
			public ParsingState()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.ParsingState>.NativeClassPtr))
			{
			}

			// Token: 0x17000299 RID: 665
			// (get) Token: 0x0600089F RID: 2207 RVA: 0x00032548 File Offset: 0x00030748
			// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0003257C File Offset: 0x0003077C
			public unsafe Il2CppStructArray<char> chars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_chars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_chars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x060008A1 RID: 2209 RVA: 0x000325A4 File Offset: 0x000307A4
			// (set) Token: 0x060008A2 RID: 2210 RVA: 0x000325CC File Offset: 0x000307CC
			public unsafe int charPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charPos)) = value;
				}
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x060008A3 RID: 2211 RVA: 0x000325F0 File Offset: 0x000307F0
			// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00032618 File Offset: 0x00030818
			public unsafe int charsUsed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charsUsed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_charsUsed)) = value;
				}
			}

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0003263C File Offset: 0x0003083C
			// (set) Token: 0x060008A6 RID: 2214 RVA: 0x00032670 File Offset: 0x00030870
			public unsafe Encoding encoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_encoding);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029D RID: 669
			// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00032698 File Offset: 0x00030898
			// (set) Token: 0x060008A8 RID: 2216 RVA: 0x000326C0 File Offset: 0x000308C0
			public unsafe bool appendMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_appendMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_appendMode)) = value;
				}
			}

			// Token: 0x1700029E RID: 670
			// (get) Token: 0x060008A9 RID: 2217 RVA: 0x000326E4 File Offset: 0x000308E4
			// (set) Token: 0x060008AA RID: 2218 RVA: 0x00032718 File Offset: 0x00030918
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700029F RID: 671
			// (get) Token: 0x060008AB RID: 2219 RVA: 0x00032740 File Offset: 0x00030940
			// (set) Token: 0x060008AC RID: 2220 RVA: 0x00032774 File Offset: 0x00030974
			public unsafe Decoder decoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_decoder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A0 RID: 672
			// (get) Token: 0x060008AD RID: 2221 RVA: 0x0003279C File Offset: 0x0003099C
			// (set) Token: 0x060008AE RID: 2222 RVA: 0x000327D0 File Offset: 0x000309D0
			public unsafe Il2CppStructArray<byte> bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x060008AF RID: 2223 RVA: 0x000327F8 File Offset: 0x000309F8
			// (set) Token: 0x060008B0 RID: 2224 RVA: 0x00032820 File Offset: 0x00030A20
			public unsafe int bytePos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytePos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytePos)) = value;
				}
			}

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00032844 File Offset: 0x00030A44
			// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0003286C File Offset: 0x00030A6C
			public unsafe int bytesUsed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytesUsed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_bytesUsed)) = value;
				}
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00032890 File Offset: 0x00030A90
			// (set) Token: 0x060008B4 RID: 2228 RVA: 0x000328C4 File Offset: 0x00030AC4
			public unsafe TextReader textReader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_textReader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_textReader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x060008B5 RID: 2229 RVA: 0x000328EC File Offset: 0x00030AEC
			// (set) Token: 0x060008B6 RID: 2230 RVA: 0x00032914 File Offset: 0x00030B14
			public unsafe int lineNo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineNo);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineNo)) = value;
				}
			}

			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00032938 File Offset: 0x00030B38
			// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00032960 File Offset: 0x00030B60
			public unsafe int lineStartPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineStartPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_lineStartPos)) = value;
				}
			}

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00032984 File Offset: 0x00030B84
			// (set) Token: 0x060008BA RID: 2234 RVA: 0x000329AD File Offset: 0x00030BAD
			public unsafe string baseUriStr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUriStr);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUriStr), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002A7 RID: 679
			// (get) Token: 0x060008BB RID: 2235 RVA: 0x000329D4 File Offset: 0x00030BD4
			// (set) Token: 0x060008BC RID: 2236 RVA: 0x00032A08 File Offset: 0x00030C08
			public unsafe Uri baseUri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_baseUri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002A8 RID: 680
			// (get) Token: 0x060008BD RID: 2237 RVA: 0x00032A30 File Offset: 0x00030C30
			// (set) Token: 0x060008BE RID: 2238 RVA: 0x00032A58 File Offset: 0x00030C58
			public unsafe bool isEof
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isEof);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isEof)) = value;
				}
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x060008BF RID: 2239 RVA: 0x00032A7C File Offset: 0x00030C7C
			// (set) Token: 0x060008C0 RID: 2240 RVA: 0x00032AA4 File Offset: 0x00030CA4
			public unsafe bool isStreamEof
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isStreamEof);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_isStreamEof)) = value;
				}
			}

			// Token: 0x170002AA RID: 682
			// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00032AC8 File Offset: 0x00030CC8
			// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00032AFC File Offset: 0x00030CFC
			public unsafe IDtdEntityInfo entity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entity);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDtdEntityInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entity), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00032B24 File Offset: 0x00030D24
			// (set) Token: 0x060008C4 RID: 2244 RVA: 0x00032B4C File Offset: 0x00030D4C
			public unsafe int entityId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityId)) = value;
				}
			}

			// Token: 0x170002AC RID: 684
			// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00032B70 File Offset: 0x00030D70
			// (set) Token: 0x060008C6 RID: 2246 RVA: 0x00032B98 File Offset: 0x00030D98
			public unsafe bool eolNormalized
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_eolNormalized);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_eolNormalized)) = value;
				}
			}

			// Token: 0x170002AD RID: 685
			// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00032BBC File Offset: 0x00030DBC
			// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00032BE4 File Offset: 0x00030DE4
			public unsafe bool entityResolvedManually
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityResolvedManually);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.ParsingState.NativeFieldInfoPtr_entityResolvedManually)) = value;
				}
			}

			// Token: 0x0400076C RID: 1900
			private static readonly IntPtr NativeFieldInfoPtr_chars;

			// Token: 0x0400076D RID: 1901
			private static readonly IntPtr NativeFieldInfoPtr_charPos;

			// Token: 0x0400076E RID: 1902
			private static readonly IntPtr NativeFieldInfoPtr_charsUsed;

			// Token: 0x0400076F RID: 1903
			private static readonly IntPtr NativeFieldInfoPtr_encoding;

			// Token: 0x04000770 RID: 1904
			private static readonly IntPtr NativeFieldInfoPtr_appendMode;

			// Token: 0x04000771 RID: 1905
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x04000772 RID: 1906
			private static readonly IntPtr NativeFieldInfoPtr_decoder;

			// Token: 0x04000773 RID: 1907
			private static readonly IntPtr NativeFieldInfoPtr_bytes;

			// Token: 0x04000774 RID: 1908
			private static readonly IntPtr NativeFieldInfoPtr_bytePos;

			// Token: 0x04000775 RID: 1909
			private static readonly IntPtr NativeFieldInfoPtr_bytesUsed;

			// Token: 0x04000776 RID: 1910
			private static readonly IntPtr NativeFieldInfoPtr_textReader;

			// Token: 0x04000777 RID: 1911
			private static readonly IntPtr NativeFieldInfoPtr_lineNo;

			// Token: 0x04000778 RID: 1912
			private static readonly IntPtr NativeFieldInfoPtr_lineStartPos;

			// Token: 0x04000779 RID: 1913
			private static readonly IntPtr NativeFieldInfoPtr_baseUriStr;

			// Token: 0x0400077A RID: 1914
			private static readonly IntPtr NativeFieldInfoPtr_baseUri;

			// Token: 0x0400077B RID: 1915
			private static readonly IntPtr NativeFieldInfoPtr_isEof;

			// Token: 0x0400077C RID: 1916
			private static readonly IntPtr NativeFieldInfoPtr_isStreamEof;

			// Token: 0x0400077D RID: 1917
			private static readonly IntPtr NativeFieldInfoPtr_entity;

			// Token: 0x0400077E RID: 1918
			private static readonly IntPtr NativeFieldInfoPtr_entityId;

			// Token: 0x0400077F RID: 1919
			private static readonly IntPtr NativeFieldInfoPtr_eolNormalized;

			// Token: 0x04000780 RID: 1920
			private static readonly IntPtr NativeFieldInfoPtr_entityResolvedManually;

			// Token: 0x04000781 RID: 1921
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

			// Token: 0x04000782 RID: 1922
			private static readonly IntPtr NativeMethodInfoPtr_Close_Internal_Void_Boolean_0;

			// Token: 0x04000783 RID: 1923
			private static readonly IntPtr NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0;

			// Token: 0x04000784 RID: 1924
			private static readonly IntPtr NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0;
		}

		// Token: 0x02000060 RID: 96
		public class XmlContext : Object
		{
			// Token: 0x060008C9 RID: 2249 RVA: 0x00032C08 File Offset: 0x00030E08
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 497482, RefRangeEnd = 497484, XrefRangeStart = 497475, XrefRangeEnd = 497482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlContext()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.XmlContext.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008CA RID: 2250 RVA: 0x00032C54 File Offset: 0x00030E54
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497489, RefRangeEnd = 497490, XrefRangeStart = 497484, XrefRangeEnd = 497489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe XmlContext(XmlTextReaderImpl.XmlContext previousContext)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(previousContext);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.XmlContext.NativeMethodInfoPtr__ctor_Internal_Void_XmlContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008CB RID: 2251 RVA: 0x00032CB8 File Offset: 0x00030EB8
			// Note: this type is marked as 'beforefieldinit'.
			static XmlContext()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "XmlContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr);
				XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, "xmlSpace");
				XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlLang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, "xmlLang");
				XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_defaultNamespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, "defaultNamespace");
				XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_previousContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, "previousContext");
				XmlTextReaderImpl.XmlContext.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, 100664576);
				XmlTextReaderImpl.XmlContext.NativeMethodInfoPtr__ctor_Internal_Void_XmlContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.XmlContext>.NativeClassPtr, 100664577);
			}

			// Token: 0x060008CC RID: 2252 RVA: 0x000021EC File Offset: 0x000003EC
			public XmlContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B0 RID: 688
			// (get) Token: 0x060008CD RID: 2253 RVA: 0x00032D5C File Offset: 0x00030F5C
			// (set) Token: 0x060008CE RID: 2254 RVA: 0x00032D84 File Offset: 0x00030F84
			public unsafe XmlSpace xmlSpace
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlSpace);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlSpace)) = value;
				}
			}

			// Token: 0x170002B1 RID: 689
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x00032DA8 File Offset: 0x00030FA8
			// (set) Token: 0x060008D0 RID: 2256 RVA: 0x00032DD1 File Offset: 0x00030FD1
			public unsafe string xmlLang
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlLang);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_xmlLang), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002B2 RID: 690
			// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00032DF8 File Offset: 0x00030FF8
			// (set) Token: 0x060008D2 RID: 2258 RVA: 0x00032E21 File Offset: 0x00031021
			public unsafe string defaultNamespace
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_defaultNamespace);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_defaultNamespace), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002B3 RID: 691
			// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00032E48 File Offset: 0x00031048
			// (set) Token: 0x060008D4 RID: 2260 RVA: 0x00032E7C File Offset: 0x0003107C
			public unsafe XmlTextReaderImpl.XmlContext previousContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_previousContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.XmlContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.XmlContext.NativeFieldInfoPtr_previousContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000785 RID: 1925
			private static readonly IntPtr NativeFieldInfoPtr_xmlSpace;

			// Token: 0x04000786 RID: 1926
			private static readonly IntPtr NativeFieldInfoPtr_xmlLang;

			// Token: 0x04000787 RID: 1927
			private static readonly IntPtr NativeFieldInfoPtr_defaultNamespace;

			// Token: 0x04000788 RID: 1928
			private static readonly IntPtr NativeFieldInfoPtr_previousContext;

			// Token: 0x04000789 RID: 1929
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x0400078A RID: 1930
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlContext_0;
		}

		// Token: 0x02000061 RID: 97
		public class NoNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x060008D5 RID: 2261 RVA: 0x00032EA4 File Offset: 0x000310A4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoNamespaceManager()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170002B4 RID: 692
			// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00032EF0 File Offset: 0x000310F0
			public unsafe override string DefaultNamespace
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497490, XrefRangeEnd = 497492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_get_DefaultNamespace_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x00032F48 File Offset: 0x00031148
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void PushScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_PushScope_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008D8 RID: 2264 RVA: 0x00032F98 File Offset: 0x00031198
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool PopScope()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_PopScope_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008D9 RID: 2265 RVA: 0x00032FF4 File Offset: 0x000311F4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void AddNamespace(string prefix, string uri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_AddNamespace_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DA RID: 2266 RVA: 0x00033070 File Offset: 0x00031270
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void RemoveNamespace(string prefix, string uri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_RemoveNamespace_Public_Virtual_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x000330EC File Offset: 0x000312EC
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060008DC RID: 2268 RVA: 0x00033150 File Offset: 0x00031350
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref scope;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_IDictionary_2_String_String_XmlNamespaceScope_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
				}
			}

			// Token: 0x060008DD RID: 2269 RVA: 0x000331C4 File Offset: 0x000313C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497492, XrefRangeEnd = 497494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string LookupNamespace(string prefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008DE RID: 2270 RVA: 0x00033234 File Offset: 0x00031434
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string LookupPrefix(string uri)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060008DF RID: 2271 RVA: 0x000332A4 File Offset: 0x000314A4
			// Note: this type is marked as 'beforefieldinit'.
			static NoNamespaceManager()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "NoNamespaceManager");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664578);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_get_DefaultNamespace_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664579);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_PushScope_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664580);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_PopScope_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664581);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_AddNamespace_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664582);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_RemoveNamespace_Public_Virtual_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664583);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664584);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_IDictionary_2_String_String_XmlNamespaceScope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664585);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664586);
				XmlTextReaderImpl.NoNamespaceManager.NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NoNamespaceManager>.NativeClassPtr, 100664587);
			}

			// Token: 0x060008E0 RID: 2272 RVA: 0x00033397 File Offset: 0x00031597
			public NoNamespaceManager(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400078B RID: 1931
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400078C RID: 1932
			private static readonly IntPtr NativeMethodInfoPtr_get_DefaultNamespace_Public_Virtual_get_String_0;

			// Token: 0x0400078D RID: 1933
			private static readonly IntPtr NativeMethodInfoPtr_PushScope_Public_Virtual_Void_0;

			// Token: 0x0400078E RID: 1934
			private static readonly IntPtr NativeMethodInfoPtr_PopScope_Public_Virtual_Boolean_0;

			// Token: 0x0400078F RID: 1935
			private static readonly IntPtr NativeMethodInfoPtr_AddNamespace_Public_Virtual_Void_String_String_0;

			// Token: 0x04000790 RID: 1936
			private static readonly IntPtr NativeMethodInfoPtr_RemoveNamespace_Public_Virtual_Void_String_String_0;

			// Token: 0x04000791 RID: 1937
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_IEnumerator_0;

			// Token: 0x04000792 RID: 1938
			private static readonly IntPtr NativeMethodInfoPtr_GetNamespacesInScope_Public_Virtual_IDictionary_2_String_String_XmlNamespaceScope_0;

			// Token: 0x04000793 RID: 1939
			private static readonly IntPtr NativeMethodInfoPtr_LookupNamespace_Public_Virtual_String_String_0;

			// Token: 0x04000794 RID: 1940
			private static readonly IntPtr NativeMethodInfoPtr_LookupPrefix_Public_Virtual_String_String_0;
		}

		// Token: 0x02000062 RID: 98
		public class DtdParserProxy : Object
		{
			// Token: 0x060008E1 RID: 2273 RVA: 0x000333A0 File Offset: 0x000315A0
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DtdParserProxy(XmlTextReaderImpl reader)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr__ctor_Internal_Void_XmlTextReaderImpl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170002B6 RID: 694
			// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00033404 File Offset: 0x00031604
			public unsafe virtual XmlNameTable System.Xml.IDtdParserAdapter.NameTable
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NameTable_Private_Virtual_Final_New_get_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNameTable>(intPtr3) : null;
				}
			}

			// Token: 0x170002B7 RID: 695
			// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0003345C File Offset: 0x0003165C
			public unsafe virtual IXmlNamespaceResolver System.Xml.IDtdParserAdapter.NamespaceResolver
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NamespaceResolver_Private_Virtual_Final_New_get_IXmlNamespaceResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IXmlNamespaceResolver>(intPtr3) : null;
				}
			}

			// Token: 0x170002B8 RID: 696
			// (get) Token: 0x060008E4 RID: 2276 RVA: 0x000334B4 File Offset: 0x000316B4
			public unsafe virtual Uri System.Xml.IDtdParserAdapter.BaseUri
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497494, XrefRangeEnd = 497496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_BaseUri_Private_Virtual_Final_New_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
				}
			}

			// Token: 0x170002B9 RID: 697
			// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0003350C File Offset: 0x0003170C
			public unsafe virtual bool System.Xml.IDtdParserAdapter.IsEof
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497496, XrefRangeEnd = 497498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEof_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002BA RID: 698
			// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0003355C File Offset: 0x0003175C
			public unsafe virtual Il2CppStructArray<char> System.Xml.IDtdParserAdapter.ParsingBuffer
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497498, XrefRangeEnd = 497500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBuffer_Private_Virtual_Final_New_get_Il2CppStructArray_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
				}
			}

			// Token: 0x170002BB RID: 699
			// (get) Token: 0x060008E7 RID: 2279 RVA: 0x000335B4 File Offset: 0x000317B4
			public unsafe virtual int System.Xml.IDtdParserAdapter.ParsingBufferLength
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497500, XrefRangeEnd = 497502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBufferLength_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002BC RID: 700
			// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00033604 File Offset: 0x00031804
			// (set) Token: 0x060008E9 RID: 2281 RVA: 0x00033654 File Offset: 0x00031854
			public unsafe virtual int System.Xml.IDtdParserAdapter.CurrentPosition
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497502, XrefRangeEnd = 497504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_CurrentPosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497504, XrefRangeEnd = 497506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_set_CurrentPosition_Private_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002BD RID: 701
			// (get) Token: 0x060008EA RID: 2282 RVA: 0x000336A8 File Offset: 0x000318A8
			public unsafe virtual int System.Xml.IDtdParserAdapter.EntityStackLength
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497506, XrefRangeEnd = 497508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_EntityStackLength_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002BE RID: 702
			// (get) Token: 0x060008EB RID: 2283 RVA: 0x000336F8 File Offset: 0x000318F8
			public unsafe virtual bool System.Xml.IDtdParserAdapter.IsEntityEolNormalized
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497508, XrefRangeEnd = 497510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEntityEolNormalized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008EC RID: 2284 RVA: 0x00033748 File Offset: 0x00031948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497510, XrefRangeEnd = 497512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_OnNewLine(int pos)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref pos;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnNewLine_Private_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170002BF RID: 703
			// (get) Token: 0x060008ED RID: 2285 RVA: 0x0003379C File Offset: 0x0003199C
			public unsafe virtual int System.Xml.IDtdParserAdapter.LineNo
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497512, XrefRangeEnd = 497514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineNo_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002C0 RID: 704
			// (get) Token: 0x060008EE RID: 2286 RVA: 0x000337EC File Offset: 0x000319EC
			public unsafe virtual int System.Xml.IDtdParserAdapter.LineStartPosition
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497514, XrefRangeEnd = 497516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineStartPosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008EF RID: 2287 RVA: 0x0003383C File Offset: 0x00031A3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497516, XrefRangeEnd = 497518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_Xml_IDtdParserAdapter_ReadData()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ReadData_Private_Virtual_Final_New_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F0 RID: 2288 RVA: 0x0003388C File Offset: 0x00031A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497518, XrefRangeEnd = 497520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_Xml_IDtdParserAdapter_ParseNumericCharRef(StringBuilder internalSubsetBuilder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNumericCharRef_Private_Virtual_Final_New_Int32_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060008F1 RID: 2289 RVA: 0x000338F4 File Offset: 0x00031AF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497520, XrefRangeEnd = 497522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_Xml_IDtdParserAdapter_ParseNamedCharRef(bool expand, StringBuilder internalSubsetBuilder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref expand;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(internalSubsetBuilder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNamedCharRef_Private_Virtual_Final_New_Int32_Boolean_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F2 RID: 2290 RVA: 0x00033970 File Offset: 0x00031B70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497522, XrefRangeEnd = 497524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_ParsePI(StringBuilder sb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParsePI_Private_Virtual_Final_New_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008F3 RID: 2291 RVA: 0x000339CC File Offset: 0x00031BCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497524, XrefRangeEnd = 497526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_ParseComment(StringBuilder sb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseComment_Private_Virtual_Final_New_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008F4 RID: 2292 RVA: 0x00033A28 File Offset: 0x00031C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497526, XrefRangeEnd = 497528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool System_Xml_IDtdParserAdapter_PushEntity(IDtdEntityInfo entity, out int entityId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(entity);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &entityId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushEntity_Private_Virtual_Final_New_Boolean_IDtdEntityInfo_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F5 RID: 2293 RVA: 0x00033AA4 File Offset: 0x00031CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497528, XrefRangeEnd = 497530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool System_Xml_IDtdParserAdapter_PopEntity(out IDtdEntityInfo oldEntity, out int newEntityId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				IntPtr intPtr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					intPtr = 0;
					ptr2 = &intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &newEntityId;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PopEntity_Private_Virtual_Final_New_Boolean_byref_IDtdEntityInfo_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				oldEntity = ((intPtr4 == 0) ? null : new IDtdEntityInfo(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x060008F6 RID: 2294 RVA: 0x00033B38 File Offset: 0x00031D38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497530, XrefRangeEnd = 497532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool System_Xml_IDtdParserAdapter_PushExternalSubset(string systemId, string publicId)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(systemId);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(publicId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushExternalSubset_Private_Virtual_Final_New_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060008F7 RID: 2295 RVA: 0x00033BB8 File Offset: 0x00031DB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497532, XrefRangeEnd = 497534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_PushInternalDtd(string baseUri, string internalDtd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(baseUri);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(internalDtd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushInternalDtd_Private_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008F8 RID: 2296 RVA: 0x00033C2C File Offset: 0x00031E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497534, XrefRangeEnd = 497536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_Throw(Exception e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_Throw_Private_Virtual_Final_New_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060008F9 RID: 2297 RVA: 0x00033C88 File Offset: 0x00031E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497536, XrefRangeEnd = 497538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_OnSystemId(string systemId, LineInfo keywordLineInfo, LineInfo systemLiteralLineInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(systemId);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keywordLineInfo;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref systemLiteralLineInfo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnSystemId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008FA RID: 2298 RVA: 0x00033D08 File Offset: 0x00031F08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497538, XrefRangeEnd = 497540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Xml_IDtdParserAdapter_OnPublicId(string publicId, LineInfo keywordLineInfo, LineInfo publicLiteralLineInfo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(publicId);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keywordLineInfo;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref publicLiteralLineInfo;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnPublicId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170002C1 RID: 705
			// (get) Token: 0x060008FB RID: 2299 RVA: 0x00033D88 File Offset: 0x00031F88
			public unsafe virtual bool System.Xml.IDtdParserAdapterWithValidation.DtdValidation
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497540, XrefRangeEnd = 497542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_DtdValidation_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002C2 RID: 706
			// (get) Token: 0x060008FC RID: 2300 RVA: 0x00033DD8 File Offset: 0x00031FD8
			public unsafe virtual IValidationEventHandling System.Xml.IDtdParserAdapterWithValidation.ValidationEventHandling
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_ValidationEventHandling_Private_Virtual_Final_New_get_IValidationEventHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IValidationEventHandling>(intPtr3) : null;
				}
			}

			// Token: 0x170002C3 RID: 707
			// (get) Token: 0x060008FD RID: 2301 RVA: 0x00033E30 File Offset: 0x00032030
			public unsafe virtual bool System.Xml.IDtdParserAdapterV1.Normalization
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 497395, RefRangeEnd = 497396, XrefRangeStart = 497395, XrefRangeEnd = 497396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Normalization_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002C4 RID: 708
			// (get) Token: 0x060008FE RID: 2302 RVA: 0x00033E80 File Offset: 0x00032080
			public unsafe virtual bool System.Xml.IDtdParserAdapterV1.Namespaces
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Namespaces_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002C5 RID: 709
			// (get) Token: 0x060008FF RID: 2303 RVA: 0x00033ED0 File Offset: 0x000320D0
			public unsafe virtual bool System.Xml.IDtdParserAdapterV1.V1CompatibilityMode
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_V1CompatibilityMode_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000900 RID: 2304 RVA: 0x00033F20 File Offset: 0x00032120
			// Note: this type is marked as 'beforefieldinit'.
			static DtdParserProxy()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "DtdParserProxy");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr);
				XmlTextReaderImpl.DtdParserProxy.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, "reader");
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr__ctor_Internal_Void_XmlTextReaderImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664588);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NameTable_Private_Virtual_Final_New_get_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664589);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NamespaceResolver_Private_Virtual_Final_New_get_IXmlNamespaceResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664590);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_BaseUri_Private_Virtual_Final_New_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664591);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEof_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664592);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBuffer_Private_Virtual_Final_New_get_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664593);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBufferLength_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664594);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_CurrentPosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664595);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_set_CurrentPosition_Private_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664596);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_EntityStackLength_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664597);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEntityEolNormalized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664598);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnNewLine_Private_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664599);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineNo_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664600);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineStartPosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664601);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ReadData_Private_Virtual_Final_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664602);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNumericCharRef_Private_Virtual_Final_New_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664603);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNamedCharRef_Private_Virtual_Final_New_Int32_Boolean_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664604);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParsePI_Private_Virtual_Final_New_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664605);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseComment_Private_Virtual_Final_New_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664606);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushEntity_Private_Virtual_Final_New_Boolean_IDtdEntityInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664607);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PopEntity_Private_Virtual_Final_New_Boolean_byref_IDtdEntityInfo_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664608);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushExternalSubset_Private_Virtual_Final_New_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664609);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushInternalDtd_Private_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664610);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_Throw_Private_Virtual_Final_New_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664611);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnSystemId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664612);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnPublicId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664613);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_DtdValidation_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664614);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_ValidationEventHandling_Private_Virtual_Final_New_get_IValidationEventHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664615);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Normalization_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664616);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Namespaces_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664617);
				XmlTextReaderImpl.DtdParserProxy.NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_V1CompatibilityMode_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdParserProxy>.NativeClassPtr, 100664618);
			}

			// Token: 0x06000901 RID: 2305 RVA: 0x000021EC File Offset: 0x000003EC
			public DtdParserProxy(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B5 RID: 693
			// (get) Token: 0x06000902 RID: 2306 RVA: 0x000341CC File Offset: 0x000323CC
			// (set) Token: 0x06000903 RID: 2307 RVA: 0x00034200 File Offset: 0x00032400
			public unsafe XmlTextReaderImpl reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.DtdParserProxy.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.DtdParserProxy.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000795 RID: 1941
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x04000796 RID: 1942
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlTextReaderImpl_0;

			// Token: 0x04000797 RID: 1943
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NameTable_Private_Virtual_Final_New_get_XmlNameTable_0;

			// Token: 0x04000798 RID: 1944
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_NamespaceResolver_Private_Virtual_Final_New_get_IXmlNamespaceResolver_0;

			// Token: 0x04000799 RID: 1945
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_BaseUri_Private_Virtual_Final_New_get_Uri_0;

			// Token: 0x0400079A RID: 1946
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEof_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x0400079B RID: 1947
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBuffer_Private_Virtual_Final_New_get_Il2CppStructArray_1_Char_0;

			// Token: 0x0400079C RID: 1948
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_ParsingBufferLength_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400079D RID: 1949
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_CurrentPosition_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400079E RID: 1950
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_set_CurrentPosition_Private_Virtual_Final_New_set_Void_Int32_0;

			// Token: 0x0400079F RID: 1951
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_EntityStackLength_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x040007A0 RID: 1952
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_IsEntityEolNormalized_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040007A1 RID: 1953
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnNewLine_Private_Virtual_Final_New_Void_Int32_0;

			// Token: 0x040007A2 RID: 1954
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineNo_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x040007A3 RID: 1955
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_get_LineStartPosition_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x040007A4 RID: 1956
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ReadData_Private_Virtual_Final_New_Int32_0;

			// Token: 0x040007A5 RID: 1957
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNumericCharRef_Private_Virtual_Final_New_Int32_StringBuilder_0;

			// Token: 0x040007A6 RID: 1958
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseNamedCharRef_Private_Virtual_Final_New_Int32_Boolean_StringBuilder_0;

			// Token: 0x040007A7 RID: 1959
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParsePI_Private_Virtual_Final_New_Void_StringBuilder_0;

			// Token: 0x040007A8 RID: 1960
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_ParseComment_Private_Virtual_Final_New_Void_StringBuilder_0;

			// Token: 0x040007A9 RID: 1961
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushEntity_Private_Virtual_Final_New_Boolean_IDtdEntityInfo_byref_Int32_0;

			// Token: 0x040007AA RID: 1962
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PopEntity_Private_Virtual_Final_New_Boolean_byref_IDtdEntityInfo_byref_Int32_0;

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushExternalSubset_Private_Virtual_Final_New_Boolean_String_String_0;

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_PushInternalDtd_Private_Virtual_Final_New_Void_String_String_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_Throw_Private_Virtual_Final_New_Void_Exception_0;

			// Token: 0x040007AE RID: 1966
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnSystemId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0;

			// Token: 0x040007AF RID: 1967
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapter_OnPublicId_Private_Virtual_Final_New_Void_String_LineInfo_LineInfo_0;

			// Token: 0x040007B0 RID: 1968
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_DtdValidation_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040007B1 RID: 1969
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapterWithValidation_get_ValidationEventHandling_Private_Virtual_Final_New_get_IValidationEventHandling_0;

			// Token: 0x040007B2 RID: 1970
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Normalization_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040007B3 RID: 1971
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_Namespaces_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040007B4 RID: 1972
			private static readonly IntPtr NativeMethodInfoPtr_System_Xml_IDtdParserAdapterV1_get_V1CompatibilityMode_Private_Virtual_Final_New_get_Boolean_0;
		}

		// Token: 0x02000063 RID: 99
		public class NodeData : Object
		{
			// Token: 0x170002DA RID: 730
			// (get) Token: 0x06000904 RID: 2308 RVA: 0x00034228 File Offset: 0x00032428
			public unsafe static XmlTextReaderImpl.NodeData None
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 497562, RefRangeEnd = 497564, XrefRangeStart = 497542, XrefRangeEnd = 497562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_None_Internal_Static_get_NodeData_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr3) : null;
				}
			}

			// Token: 0x06000905 RID: 2309 RVA: 0x00034270 File Offset: 0x00032470
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 497573, RefRangeEnd = 497582, XrefRangeStart = 497564, XrefRangeEnd = 497573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NodeData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170002DB RID: 731
			// (get) Token: 0x06000906 RID: 2310 RVA: 0x000342BC File Offset: 0x000324BC
			public unsafe int LineNo
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002DC RID: 732
			// (get) Token: 0x06000907 RID: 2311 RVA: 0x0003430C File Offset: 0x0003250C
			public unsafe int LinePos
			{
				[CallerCount(5)]
				[CachedScanResults(RefRangeStart = 72326, RefRangeEnd = 72331, XrefRangeStart = 72326, XrefRangeEnd = 72331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002DD RID: 733
			// (get) Token: 0x06000908 RID: 2312 RVA: 0x0003435C File Offset: 0x0003255C
			// (set) Token: 0x06000909 RID: 2313 RVA: 0x000343AC File Offset: 0x000325AC
			public unsafe bool IsEmptyElement
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 497582, RefRangeEnd = 497584, XrefRangeStart = 497582, XrefRangeEnd = 497582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_IsEmptyElement_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_set_IsEmptyElement_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DE RID: 734
			// (get) Token: 0x0600090A RID: 2314 RVA: 0x00034400 File Offset: 0x00032600
			// (set) Token: 0x0600090B RID: 2315 RVA: 0x00034450 File Offset: 0x00032650
			public unsafe bool IsDefaultAttribute
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 497584, RefRangeEnd = 497585, XrefRangeStart = 497584, XrefRangeEnd = 497584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_IsDefaultAttribute_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_set_IsDefaultAttribute_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x170002DF RID: 735
			// (get) Token: 0x0600090C RID: 2316 RVA: 0x000344A4 File Offset: 0x000326A4
			public unsafe bool ValueBuffered
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_ValueBuffered_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170002E0 RID: 736
			// (get) Token: 0x0600090D RID: 2317 RVA: 0x000344F4 File Offset: 0x000326F4
			public unsafe string StringValue
			{
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 497587, RefRangeEnd = 497596, XrefRangeStart = 497585, XrefRangeEnd = 497587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_StringValue_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600090E RID: 2318 RVA: 0x00034540 File Offset: 0x00032740
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 497599, RefRangeEnd = 497601, XrefRangeStart = 497596, XrefRangeEnd = 497599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void TrimSpacesInValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_TrimSpacesInValue_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600090F RID: 2319 RVA: 0x00034584 File Offset: 0x00032784
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497609, RefRangeEnd = 497610, XrefRangeStart = 497601, XrefRangeEnd = 497609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear(XmlNodeType type)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000910 RID: 2320 RVA: 0x000345D8 File Offset: 0x000327D8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 497619, RefRangeEnd = 497624, XrefRangeStart = 497610, XrefRangeEnd = 497619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ClearName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_ClearName_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000911 RID: 2321 RVA: 0x0003461C File Offset: 0x0003281C
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 497625, RefRangeEnd = 497640, XrefRangeStart = 497624, XrefRangeEnd = 497625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000912 RID: 2322 RVA: 0x00034684 File Offset: 0x00032884
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 497641, RefRangeEnd = 497643, XrefRangeStart = 497640, XrefRangeEnd = 497641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetLineInfo2(int lineNo, int linePos)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetLineInfo2_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000913 RID: 2323 RVA: 0x000346EC File Offset: 0x000328EC
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 497645, RefRangeEnd = 497654, XrefRangeStart = 497643, XrefRangeEnd = 497645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetValueNode(XmlNodeType type, string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000914 RID: 2324 RVA: 0x00034758 File Offset: 0x00032958
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 497657, RefRangeEnd = 497661, XrefRangeStart = 497654, XrefRangeEnd = 497657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetValueNode(XmlNodeType type, Il2CppStructArray<char> chars, int startPos, int len)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chars);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPos;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000915 RID: 2325 RVA: 0x000347EC File Offset: 0x000329EC
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 497671, RefRangeEnd = 497682, XrefRangeStart = 497661, XrefRangeEnd = 497671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetNamedNode(XmlNodeType type, string localName)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000916 RID: 2326 RVA: 0x00034858 File Offset: 0x00032A58
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 497690, RefRangeEnd = 497694, XrefRangeStart = 497682, XrefRangeEnd = 497690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetNamedNode(XmlNodeType type, string localName, string prefix, string nameWPrefix)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref type;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(localName);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nameWPrefix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000917 RID: 2327 RVA: 0x000348F4 File Offset: 0x00032AF4
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 497695, RefRangeEnd = 497710, XrefRangeStart = 497694, XrefRangeEnd = 497695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetValue(string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValue_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000918 RID: 2328 RVA: 0x00034950 File Offset: 0x00032B50
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 497712, RefRangeEnd = 497716, XrefRangeStart = 497710, XrefRangeEnd = 497712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetValue(Il2CppStructArray<char> chars, int startPos, int len)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPos;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValue_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000919 RID: 2329 RVA: 0x000349D0 File Offset: 0x00032BD0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 497718, RefRangeEnd = 497720, XrefRangeStart = 497716, XrefRangeEnd = 497718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void OnBufferInvalidated()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_OnBufferInvalidated_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600091A RID: 2330 RVA: 0x00034A14 File Offset: 0x00032C14
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 497721, RefRangeEnd = 497723, XrefRangeStart = 497720, XrefRangeEnd = 497721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CopyTo(int valueOffset, StringBuilder sb)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref valueOffset;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CopyTo_Internal_Void_Int32_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600091B RID: 2331 RVA: 0x00034A80 File Offset: 0x00032C80
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 497724, RefRangeEnd = 497725, XrefRangeStart = 497723, XrefRangeEnd = 497724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int CopyTo(int valueOffset, Il2CppStructArray<char> buffer, int offset, int length)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref valueOffset;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CopyTo_Internal_Int32_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600091C RID: 2332 RVA: 0x00034B20 File Offset: 0x00032D20
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 497729, RefRangeEnd = 497734, XrefRangeStart = 497725, XrefRangeEnd = 497729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string GetNameWPrefix(XmlNameTable nt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_GetNameWPrefix_Internal_String_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600091D RID: 2333 RVA: 0x00034B84 File Offset: 0x00032D84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497734, XrefRangeEnd = 497738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string CreateNameWPrefix(XmlNameTable nt)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nt);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CreateNameWPrefix_Internal_String_XmlNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600091E RID: 2334 RVA: 0x00034BE8 File Offset: 0x00032DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497738, XrefRangeEnd = 497744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int System_IComparable_CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_System_IComparable_CompareTo_Private_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600091F RID: 2335 RVA: 0x00034C50 File Offset: 0x00032E50
			// Note: this type is marked as 'beforefieldinit'.
			static NodeData()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "NodeData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr);
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_s_None = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "s_None");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "type");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_localName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "localName");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "prefix");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "ns");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nameWPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "nameWPrefix");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "value");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "chars");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "valueStartPos");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "valueLength");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "lineInfo");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "lineInfo2");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_quoteChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "quoteChar");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "depth");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_isEmptyOrDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "isEmptyOrDefault");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_entityId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "entityId");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_xmlContextPushed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "xmlContextPushed");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nextAttrValueChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "nextAttrValueChunk");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_schemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "schemaType");
				XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_typedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, "typedValue");
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_None_Internal_Static_get_NodeData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664619);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664620);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664621);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664622);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_IsEmptyElement_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664623);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_set_IsEmptyElement_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664624);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_IsDefaultAttribute_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664625);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_set_IsDefaultAttribute_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664626);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_ValueBuffered_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664627);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_get_StringValue_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664628);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_TrimSpacesInValue_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664629);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664630);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_ClearName_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664631);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664632);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetLineInfo2_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664633);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664634);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664635);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664636);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664637);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValue_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664638);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_SetValue_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664639);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_OnBufferInvalidated_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664640);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CopyTo_Internal_Void_Int32_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664641);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CopyTo_Internal_Int32_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664642);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_GetNameWPrefix_Internal_String_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664643);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_CreateNameWPrefix_Internal_String_XmlNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664644);
				XmlTextReaderImpl.NodeData.NativeMethodInfoPtr_System_IComparable_CompareTo_Private_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.NodeData>.NativeClassPtr, 100664645);
			}

			// Token: 0x06000920 RID: 2336 RVA: 0x000021EC File Offset: 0x000003EC
			public NodeData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002C6 RID: 710
			// (get) Token: 0x06000921 RID: 2337 RVA: 0x00035028 File Offset: 0x00033228
			// (set) Token: 0x06000922 RID: 2338 RVA: 0x00035053 File Offset: 0x00033253
			public unsafe static XmlTextReaderImpl.NodeData s_None
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_s_None, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_s_None, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002C7 RID: 711
			// (get) Token: 0x06000923 RID: 2339 RVA: 0x00035068 File Offset: 0x00033268
			// (set) Token: 0x06000924 RID: 2340 RVA: 0x00035090 File Offset: 0x00033290
			public unsafe XmlNodeType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x170002C8 RID: 712
			// (get) Token: 0x06000925 RID: 2341 RVA: 0x000350B4 File Offset: 0x000332B4
			// (set) Token: 0x06000926 RID: 2342 RVA: 0x000350DD File Offset: 0x000332DD
			public unsafe string localName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_localName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_localName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002C9 RID: 713
			// (get) Token: 0x06000927 RID: 2343 RVA: 0x00035104 File Offset: 0x00033304
			// (set) Token: 0x06000928 RID: 2344 RVA: 0x0003512D File Offset: 0x0003332D
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002CA RID: 714
			// (get) Token: 0x06000929 RID: 2345 RVA: 0x00035154 File Offset: 0x00033354
			// (set) Token: 0x0600092A RID: 2346 RVA: 0x0003517D File Offset: 0x0003337D
			public unsafe string ns
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_ns);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_ns), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002CB RID: 715
			// (get) Token: 0x0600092B RID: 2347 RVA: 0x000351A4 File Offset: 0x000333A4
			// (set) Token: 0x0600092C RID: 2348 RVA: 0x000351CD File Offset: 0x000333CD
			public unsafe string nameWPrefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nameWPrefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nameWPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002CC RID: 716
			// (get) Token: 0x0600092D RID: 2349 RVA: 0x000351F4 File Offset: 0x000333F4
			// (set) Token: 0x0600092E RID: 2350 RVA: 0x0003521D File Offset: 0x0003341D
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170002CD RID: 717
			// (get) Token: 0x0600092F RID: 2351 RVA: 0x00035244 File Offset: 0x00033444
			// (set) Token: 0x06000930 RID: 2352 RVA: 0x00035278 File Offset: 0x00033478
			public unsafe Il2CppStructArray<char> chars
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_chars);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_chars), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002CE RID: 718
			// (get) Token: 0x06000931 RID: 2353 RVA: 0x000352A0 File Offset: 0x000334A0
			// (set) Token: 0x06000932 RID: 2354 RVA: 0x000352C8 File Offset: 0x000334C8
			public unsafe int valueStartPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueStartPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueStartPos)) = value;
				}
			}

			// Token: 0x170002CF RID: 719
			// (get) Token: 0x06000933 RID: 2355 RVA: 0x000352EC File Offset: 0x000334EC
			// (set) Token: 0x06000934 RID: 2356 RVA: 0x00035314 File Offset: 0x00033514
			public unsafe int valueLength
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueLength);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_valueLength)) = value;
				}
			}

			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x06000935 RID: 2357 RVA: 0x00035338 File Offset: 0x00033538
			// (set) Token: 0x06000936 RID: 2358 RVA: 0x00035360 File Offset: 0x00033560
			public unsafe LineInfo lineInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo)) = value;
				}
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000937 RID: 2359 RVA: 0x00035384 File Offset: 0x00033584
			// (set) Token: 0x06000938 RID: 2360 RVA: 0x000353AC File Offset: 0x000335AC
			public unsafe LineInfo lineInfo2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_lineInfo2)) = value;
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06000939 RID: 2361 RVA: 0x000353D0 File Offset: 0x000335D0
			// (set) Token: 0x0600093A RID: 2362 RVA: 0x000353F8 File Offset: 0x000335F8
			public unsafe char quoteChar
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_quoteChar);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_quoteChar)) = value;
				}
			}

			// Token: 0x170002D3 RID: 723
			// (get) Token: 0x0600093B RID: 2363 RVA: 0x0003541C File Offset: 0x0003361C
			// (set) Token: 0x0600093C RID: 2364 RVA: 0x00035444 File Offset: 0x00033644
			public unsafe int depth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_depth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_depth)) = value;
				}
			}

			// Token: 0x170002D4 RID: 724
			// (get) Token: 0x0600093D RID: 2365 RVA: 0x00035468 File Offset: 0x00033668
			// (set) Token: 0x0600093E RID: 2366 RVA: 0x00035490 File Offset: 0x00033690
			public unsafe bool isEmptyOrDefault
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_isEmptyOrDefault);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_isEmptyOrDefault)) = value;
				}
			}

			// Token: 0x170002D5 RID: 725
			// (get) Token: 0x0600093F RID: 2367 RVA: 0x000354B4 File Offset: 0x000336B4
			// (set) Token: 0x06000940 RID: 2368 RVA: 0x000354DC File Offset: 0x000336DC
			public unsafe int entityId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_entityId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_entityId)) = value;
				}
			}

			// Token: 0x170002D6 RID: 726
			// (get) Token: 0x06000941 RID: 2369 RVA: 0x00035500 File Offset: 0x00033700
			// (set) Token: 0x06000942 RID: 2370 RVA: 0x00035528 File Offset: 0x00033728
			public unsafe bool xmlContextPushed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_xmlContextPushed);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_xmlContextPushed)) = value;
				}
			}

			// Token: 0x170002D7 RID: 727
			// (get) Token: 0x06000943 RID: 2371 RVA: 0x0003554C File Offset: 0x0003374C
			// (set) Token: 0x06000944 RID: 2372 RVA: 0x00035580 File Offset: 0x00033780
			public unsafe XmlTextReaderImpl.NodeData nextAttrValueChunk
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nextAttrValueChunk);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlTextReaderImpl.NodeData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_nextAttrValueChunk), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D8 RID: 728
			// (get) Token: 0x06000945 RID: 2373 RVA: 0x000355A8 File Offset: 0x000337A8
			// (set) Token: 0x06000946 RID: 2374 RVA: 0x000355DC File Offset: 0x000337DC
			public unsafe Object schemaType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_schemaType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_schemaType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D9 RID: 729
			// (get) Token: 0x06000947 RID: 2375 RVA: 0x00035604 File Offset: 0x00033804
			// (set) Token: 0x06000948 RID: 2376 RVA: 0x00035638 File Offset: 0x00033838
			public unsafe Object typedValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_typedValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlTextReaderImpl.NodeData.NativeFieldInfoPtr_typedValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007B5 RID: 1973
			private static readonly IntPtr NativeFieldInfoPtr_s_None;

			// Token: 0x040007B6 RID: 1974
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040007B7 RID: 1975
			private static readonly IntPtr NativeFieldInfoPtr_localName;

			// Token: 0x040007B8 RID: 1976
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x040007B9 RID: 1977
			private static readonly IntPtr NativeFieldInfoPtr_ns;

			// Token: 0x040007BA RID: 1978
			private static readonly IntPtr NativeFieldInfoPtr_nameWPrefix;

			// Token: 0x040007BB RID: 1979
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040007BC RID: 1980
			private static readonly IntPtr NativeFieldInfoPtr_chars;

			// Token: 0x040007BD RID: 1981
			private static readonly IntPtr NativeFieldInfoPtr_valueStartPos;

			// Token: 0x040007BE RID: 1982
			private static readonly IntPtr NativeFieldInfoPtr_valueLength;

			// Token: 0x040007BF RID: 1983
			private static readonly IntPtr NativeFieldInfoPtr_lineInfo;

			// Token: 0x040007C0 RID: 1984
			private static readonly IntPtr NativeFieldInfoPtr_lineInfo2;

			// Token: 0x040007C1 RID: 1985
			private static readonly IntPtr NativeFieldInfoPtr_quoteChar;

			// Token: 0x040007C2 RID: 1986
			private static readonly IntPtr NativeFieldInfoPtr_depth;

			// Token: 0x040007C3 RID: 1987
			private static readonly IntPtr NativeFieldInfoPtr_isEmptyOrDefault;

			// Token: 0x040007C4 RID: 1988
			private static readonly IntPtr NativeFieldInfoPtr_entityId;

			// Token: 0x040007C5 RID: 1989
			private static readonly IntPtr NativeFieldInfoPtr_xmlContextPushed;

			// Token: 0x040007C6 RID: 1990
			private static readonly IntPtr NativeFieldInfoPtr_nextAttrValueChunk;

			// Token: 0x040007C7 RID: 1991
			private static readonly IntPtr NativeFieldInfoPtr_schemaType;

			// Token: 0x040007C8 RID: 1992
			private static readonly IntPtr NativeFieldInfoPtr_typedValue;

			// Token: 0x040007C9 RID: 1993
			private static readonly IntPtr NativeMethodInfoPtr_get_None_Internal_Static_get_NodeData_0;

			// Token: 0x040007CA RID: 1994
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x040007CB RID: 1995
			private static readonly IntPtr NativeMethodInfoPtr_get_LineNo_Internal_get_Int32_0;

			// Token: 0x040007CC RID: 1996
			private static readonly IntPtr NativeMethodInfoPtr_get_LinePos_Internal_get_Int32_0;

			// Token: 0x040007CD RID: 1997
			private static readonly IntPtr NativeMethodInfoPtr_get_IsEmptyElement_Internal_get_Boolean_0;

			// Token: 0x040007CE RID: 1998
			private static readonly IntPtr NativeMethodInfoPtr_set_IsEmptyElement_Internal_set_Void_Boolean_0;

			// Token: 0x040007CF RID: 1999
			private static readonly IntPtr NativeMethodInfoPtr_get_IsDefaultAttribute_Internal_get_Boolean_0;

			// Token: 0x040007D0 RID: 2000
			private static readonly IntPtr NativeMethodInfoPtr_set_IsDefaultAttribute_Internal_set_Void_Boolean_0;

			// Token: 0x040007D1 RID: 2001
			private static readonly IntPtr NativeMethodInfoPtr_get_ValueBuffered_Internal_get_Boolean_0;

			// Token: 0x040007D2 RID: 2002
			private static readonly IntPtr NativeMethodInfoPtr_get_StringValue_Internal_get_String_0;

			// Token: 0x040007D3 RID: 2003
			private static readonly IntPtr NativeMethodInfoPtr_TrimSpacesInValue_Internal_Void_0;

			// Token: 0x040007D4 RID: 2004
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_XmlNodeType_0;

			// Token: 0x040007D5 RID: 2005
			private static readonly IntPtr NativeMethodInfoPtr_ClearName_Internal_Void_0;

			// Token: 0x040007D6 RID: 2006
			private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0;

			// Token: 0x040007D7 RID: 2007
			private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo2_Internal_Void_Int32_Int32_0;

			// Token: 0x040007D8 RID: 2008
			private static readonly IntPtr NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_String_0;

			// Token: 0x040007D9 RID: 2009
			private static readonly IntPtr NativeMethodInfoPtr_SetValueNode_Internal_Void_XmlNodeType_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x040007DA RID: 2010
			private static readonly IntPtr NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_0;

			// Token: 0x040007DB RID: 2011
			private static readonly IntPtr NativeMethodInfoPtr_SetNamedNode_Internal_Void_XmlNodeType_String_String_String_0;

			// Token: 0x040007DC RID: 2012
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_String_0;

			// Token: 0x040007DD RID: 2013
			private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x040007DE RID: 2014
			private static readonly IntPtr NativeMethodInfoPtr_OnBufferInvalidated_Internal_Void_0;

			// Token: 0x040007DF RID: 2015
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Internal_Void_Int32_StringBuilder_0;

			// Token: 0x040007E0 RID: 2016
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Internal_Int32_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x040007E1 RID: 2017
			private static readonly IntPtr NativeMethodInfoPtr_GetNameWPrefix_Internal_String_XmlNameTable_0;

			// Token: 0x040007E2 RID: 2018
			private static readonly IntPtr NativeMethodInfoPtr_CreateNameWPrefix_Internal_String_XmlNameTable_0;

			// Token: 0x040007E3 RID: 2019
			private static readonly IntPtr NativeMethodInfoPtr_System_IComparable_CompareTo_Private_Virtual_Final_New_Int32_Object_0;
		}

		// Token: 0x02000064 RID: 100
		public class DtdDefaultAttributeInfoToNodeDataComparer : Object
		{
			// Token: 0x170002E2 RID: 738
			// (get) Token: 0x06000949 RID: 2377 RVA: 0x00035660 File Offset: 0x00033860
			public unsafe static IComparer<Object> Instance
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497744, XrefRangeEnd = 497748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IComparer_1_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IComparer<Object>>(intPtr3) : null;
				}
			}

			// Token: 0x0600094A RID: 2378 RVA: 0x000356A8 File Offset: 0x000338A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 497748, XrefRangeEnd = 497769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Compare(Object x, Object y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600094B RID: 2379 RVA: 0x00035728 File Offset: 0x00033928
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DtdDefaultAttributeInfoToNodeDataComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600094C RID: 2380 RVA: 0x00035774 File Offset: 0x00033974
			// Note: this type is marked as 'beforefieldinit'.
			static DtdDefaultAttributeInfoToNodeDataComparer()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "DtdDefaultAttributeInfoToNodeDataComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr);
				XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeFieldInfoPtr_s_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr, "s_instance");
				XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IComparer_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr, 100664646);
				XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr, 100664647);
				XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer>.NativeClassPtr, 100664648);
			}

			// Token: 0x0600094D RID: 2381 RVA: 0x000021EC File Offset: 0x000003EC
			public DtdDefaultAttributeInfoToNodeDataComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002E1 RID: 737
			// (get) Token: 0x0600094E RID: 2382 RVA: 0x000357F0 File Offset: 0x000339F0
			// (set) Token: 0x0600094F RID: 2383 RVA: 0x0003581B File Offset: 0x00033A1B
			public unsafe static IComparer<Object> s_instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeFieldInfoPtr_s_instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IComparer<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(XmlTextReaderImpl.DtdDefaultAttributeInfoToNodeDataComparer.NativeFieldInfoPtr_s_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007E4 RID: 2020
			private static readonly IntPtr NativeFieldInfoPtr_s_instance;

			// Token: 0x040007E5 RID: 2021
			private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Internal_Static_get_IComparer_1_Object_0;

			// Token: 0x040007E6 RID: 2022
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Object_Object_0;

			// Token: 0x040007E7 RID: 2023
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000065 RID: 101
		public sealed class OnDefaultAttributeUseDelegate : MulticastDelegate
		{
			// Token: 0x06000950 RID: 2384 RVA: 0x00035830 File Offset: 0x00033A30
			[CallerCount(77)]
			[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDefaultAttributeUseDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.OnDefaultAttributeUseDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000951 RID: 2385 RVA: 0x000358A8 File Offset: 0x00033AA8
			[CallerCount(0)]
			public unsafe void Invoke(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(defaultAttribute);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(coreReader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlTextReaderImpl.OnDefaultAttributeUseDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IDtdDefaultAttributeInfo_XmlTextReaderImpl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000952 RID: 2386 RVA: 0x00035919 File Offset: 0x00033B19
			// Note: this type is marked as 'beforefieldinit'.
			static OnDefaultAttributeUseDelegate()
			{
				Il2CppClassPointerStore<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<XmlTextReaderImpl>.NativeClassPtr, "OnDefaultAttributeUseDelegate");
				XmlTextReaderImpl.OnDefaultAttributeUseDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>.NativeClassPtr, 100664650);
				XmlTextReaderImpl.OnDefaultAttributeUseDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IDtdDefaultAttributeInfo_XmlTextReaderImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>.NativeClassPtr, 100664651);
			}

			// Token: 0x06000953 RID: 2387 RVA: 0x000116F2 File Offset: 0x0000F8F2
			public OnDefaultAttributeUseDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000954 RID: 2388 RVA: 0x00035957 File Offset: 0x00033B57
			public static implicit operator XmlTextReaderImpl.OnDefaultAttributeUseDelegate(Action<IDtdDefaultAttributeInfo, XmlTextReaderImpl> A_0)
			{
				return DelegateSupport.ConvertDelegate<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>(A_0);
			}

			// Token: 0x06000955 RID: 2389 RVA: 0x0003595F File Offset: 0x00033B5F
			public static XmlTextReaderImpl.OnDefaultAttributeUseDelegate operator +(XmlTextReaderImpl.OnDefaultAttributeUseDelegate A_0, XmlTextReaderImpl.OnDefaultAttributeUseDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>();
			}

			// Token: 0x06000956 RID: 2390 RVA: 0x0003596D File Offset: 0x00033B6D
			public static XmlTextReaderImpl.OnDefaultAttributeUseDelegate operator -(XmlTextReaderImpl.OnDefaultAttributeUseDelegate A_0, XmlTextReaderImpl.OnDefaultAttributeUseDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<XmlTextReaderImpl.OnDefaultAttributeUseDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040007E8 RID: 2024
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040007E9 RID: 2025
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IDtdDefaultAttributeInfo_XmlTextReaderImpl_0;
		}
	}
}
