using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Il2CppMono.Xml
{
	// Token: 0x0200004A RID: 74
	public class SmallXmlParser : Object
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00009788 File Offset: 0x00007988
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187332, RefRangeEnd = 1187334, XrefRangeStart = 1187295, XrefRangeEnd = 1187332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SmallXmlParser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000097D4 File Offset: 0x000079D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187346, RefRangeEnd = 1187348, XrefRangeStart = 1187334, XrefRangeEnd = 1187346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception Error(string msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Error_Private_Exception_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00009844 File Offset: 0x00007A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187348, XrefRangeEnd = 1187359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception UnexpectedEndError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_UnexpectedEndError_Private_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000989C File Offset: 0x00007A9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187360, RefRangeEnd = 1187362, XrefRangeStart = 1187359, XrefRangeEnd = 1187360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNameChar(char c, bool start)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_IsNameChar_Private_Boolean_Char_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009914 File Offset: 0x00007B14
		[CallerCount(0)]
		public unsafe bool IsWhitespace(int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_IsWhitespace_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00009978 File Offset: 0x00007B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187362, XrefRangeEnd = 1187363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipWhitespaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_SkipWhitespaces_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000099BC File Offset: 0x00007BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187363, XrefRangeEnd = 1187366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleWhitespaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_HandleWhitespaces_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009A00 File Offset: 0x00007C00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1187368, RefRangeEnd = 1187372, XrefRangeStart = 1187366, XrefRangeEnd = 1187368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipWhitespaces(bool expected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_SkipWhitespaces_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00009A54 File Offset: 0x00007C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187372, XrefRangeEnd = 1187373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Peek_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00009AA4 File Offset: 0x00007CA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187373, RefRangeEnd = 1187374, XrefRangeStart = 1187373, XrefRangeEnd = 1187373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Read_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009AF4 File Offset: 0x00007CF4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1187375, RefRangeEnd = 1187379, XrefRangeStart = 1187374, XrefRangeEnd = 1187375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Expect(int c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Expect_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00009B48 File Offset: 0x00007D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187379, XrefRangeEnd = 1187385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadUntil(char until, bool handleReferences)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref until;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleReferences;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadUntil_Private_String_Char_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009BB8 File Offset: 0x00007DB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1187394, RefRangeEnd = 1187397, XrefRangeStart = 1187385, XrefRangeEnd = 1187394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadName_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009C04 File Offset: 0x00007E04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187414, RefRangeEnd = 1187416, XrefRangeStart = 1187397, XrefRangeEnd = 1187414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Parse(TextReader input, SmallXmlParser.IContentHandler handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Parse_Public_Void_TextReader_IContentHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009C78 File Offset: 0x00007E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187416, XrefRangeEnd = 1187421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_Cleanup_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00009CBC File Offset: 0x00007EBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187443, RefRangeEnd = 1187444, XrefRangeStart = 1187421, XrefRangeEnd = 1187443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadContent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00009D00 File Offset: 0x00007F00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187450, RefRangeEnd = 1187451, XrefRangeStart = 1187444, XrefRangeEnd = 1187450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleBufferedContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_HandleBufferedContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00009D44 File Offset: 0x00007F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187451, XrefRangeEnd = 1187458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadCharacters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadCharacters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00009D88 File Offset: 0x00007F88
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1187487, RefRangeEnd = 1187494, XrefRangeStart = 1187458, XrefRangeEnd = 1187487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadReference_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00009DCC File Offset: 0x00007FCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187495, RefRangeEnd = 1187497, XrefRangeStart = 1187494, XrefRangeEnd = 1187495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadCharacterReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadCharacterReference_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00009E1C File Offset: 0x0000801C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187497, XrefRangeEnd = 1187523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadAttribute(SmallXmlParser.AttrListImpl a)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadAttribute_Private_Void_AttrListImpl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00009E78 File Offset: 0x00008078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187523, XrefRangeEnd = 1187529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadCDATASection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadCDATASection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00009EBC File Offset: 0x000080BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187534, RefRangeEnd = 1187535, XrefRangeStart = 1187529, XrefRangeEnd = 1187534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadComment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.NativeMethodInfoPtr_ReadComment_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00009F00 File Offset: 0x00008100
		// Note: this type is marked as 'beforefieldinit'.
		static SmallXmlParser()
		{
			Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Xml", "SmallXmlParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr);
			SmallXmlParser.NativeFieldInfoPtr_handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "handler");
			SmallXmlParser.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "reader");
			SmallXmlParser.NativeFieldInfoPtr_elementNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "elementNames");
			SmallXmlParser.NativeFieldInfoPtr_xmlSpaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "xmlSpaces");
			SmallXmlParser.NativeFieldInfoPtr_xmlSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "xmlSpace");
			SmallXmlParser.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "buffer");
			SmallXmlParser.NativeFieldInfoPtr_nameBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "nameBuffer");
			SmallXmlParser.NativeFieldInfoPtr_isWhitespace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "isWhitespace");
			SmallXmlParser.NativeFieldInfoPtr_attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "attributes");
			SmallXmlParser.NativeFieldInfoPtr_line = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "line");
			SmallXmlParser.NativeFieldInfoPtr_column = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "column");
			SmallXmlParser.NativeFieldInfoPtr_resetColumn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "resetColumn");
			SmallXmlParser.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663449);
			SmallXmlParser.NativeMethodInfoPtr_Error_Private_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663450);
			SmallXmlParser.NativeMethodInfoPtr_UnexpectedEndError_Private_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663451);
			SmallXmlParser.NativeMethodInfoPtr_IsNameChar_Private_Boolean_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663452);
			SmallXmlParser.NativeMethodInfoPtr_IsWhitespace_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663453);
			SmallXmlParser.NativeMethodInfoPtr_SkipWhitespaces_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663454);
			SmallXmlParser.NativeMethodInfoPtr_HandleWhitespaces_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663455);
			SmallXmlParser.NativeMethodInfoPtr_SkipWhitespaces_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663456);
			SmallXmlParser.NativeMethodInfoPtr_Peek_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663457);
			SmallXmlParser.NativeMethodInfoPtr_Read_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663458);
			SmallXmlParser.NativeMethodInfoPtr_Expect_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663459);
			SmallXmlParser.NativeMethodInfoPtr_ReadUntil_Private_String_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663460);
			SmallXmlParser.NativeMethodInfoPtr_ReadName_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663461);
			SmallXmlParser.NativeMethodInfoPtr_Parse_Public_Void_TextReader_IContentHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663462);
			SmallXmlParser.NativeMethodInfoPtr_Cleanup_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663463);
			SmallXmlParser.NativeMethodInfoPtr_ReadContent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663464);
			SmallXmlParser.NativeMethodInfoPtr_HandleBufferedContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663465);
			SmallXmlParser.NativeMethodInfoPtr_ReadCharacters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663466);
			SmallXmlParser.NativeMethodInfoPtr_ReadReference_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663467);
			SmallXmlParser.NativeMethodInfoPtr_ReadCharacterReference_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663468);
			SmallXmlParser.NativeMethodInfoPtr_ReadAttribute_Private_Void_AttrListImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663469);
			SmallXmlParser.NativeMethodInfoPtr_ReadCDATASection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663470);
			SmallXmlParser.NativeMethodInfoPtr_ReadComment_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, 100663471);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000215C File Offset: 0x0000035C
		public SmallXmlParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000A1EC File Offset: 0x000083EC
		// (set) Token: 0x0600015D RID: 349 RVA: 0x0000A220 File Offset: 0x00008420
		public unsafe SmallXmlParser.IContentHandler handler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_handler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SmallXmlParser.IContentHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_handler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000A248 File Offset: 0x00008448
		// (set) Token: 0x0600015F RID: 351 RVA: 0x0000A27C File Offset: 0x0000847C
		public unsafe TextReader reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000A2A4 File Offset: 0x000084A4
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000A2D8 File Offset: 0x000084D8
		public unsafe Stack elementNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_elementNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_elementNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000A300 File Offset: 0x00008500
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000A334 File Offset: 0x00008534
		public unsafe Stack xmlSpaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_xmlSpaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_xmlSpaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000A35C File Offset: 0x0000855C
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0000A385 File Offset: 0x00008585
		public unsafe string xmlSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_xmlSpace);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_xmlSpace), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000A3AC File Offset: 0x000085AC
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000A3E0 File Offset: 0x000085E0
		public unsafe StringBuilder buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000A408 File Offset: 0x00008608
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000A43C File Offset: 0x0000863C
		public unsafe Il2CppStructArray<char> nameBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_nameBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_nameBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600016A RID: 362 RVA: 0x0000A464 File Offset: 0x00008664
		// (set) Token: 0x0600016B RID: 363 RVA: 0x0000A48C File Offset: 0x0000868C
		public unsafe bool isWhitespace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_isWhitespace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_isWhitespace)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000A4B0 File Offset: 0x000086B0
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000A4E4 File Offset: 0x000086E4
		public unsafe SmallXmlParser.AttrListImpl attributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_attributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SmallXmlParser.AttrListImpl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_attributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000A50C File Offset: 0x0000870C
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000A534 File Offset: 0x00008734
		public unsafe int line
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_line);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_line)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000A558 File Offset: 0x00008758
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000A580 File Offset: 0x00008780
		public unsafe int column
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_column);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_column)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000A5A4 File Offset: 0x000087A4
		// (set) Token: 0x06000173 RID: 371 RVA: 0x0000A5CC File Offset: 0x000087CC
		public unsafe bool resetColumn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_resetColumn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.NativeFieldInfoPtr_resetColumn)) = value;
			}
		}

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_handler;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_reader;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_elementNames;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_xmlSpaces;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_xmlSpace;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_nameBuffer;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_isWhitespace;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeFieldInfoPtr_attributes;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_line;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_column;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_resetColumn;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_Error_Private_Exception_String_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_UnexpectedEndError_Private_Exception_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_IsNameChar_Private_Boolean_Char_Boolean_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_IsWhitespace_Private_Boolean_Int32_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhitespaces_Public_Void_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_HandleWhitespaces_Private_Void_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_SkipWhitespaces_Public_Void_Boolean_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Private_Int32_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_Read_Private_Int32_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_Expect_Public_Void_Int32_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_ReadUntil_Private_String_Char_Boolean_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_ReadName_Public_String_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Void_TextReader_IContentHandler_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Private_Void_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_ReadContent_Public_Void_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_HandleBufferedContent_Private_Void_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_ReadCharacters_Private_Void_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_ReadReference_Private_Void_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_ReadCharacterReference_Private_Int32_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_ReadAttribute_Private_Void_AttrListImpl_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_ReadCDATASection_Private_Void_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_ReadComment_Private_Void_0;

		// Token: 0x0200004B RID: 75
		public class IContentHandler : Il2CppObjectBase
		{
			// Token: 0x06000174 RID: 372 RVA: 0x0000A5F0 File Offset: 0x000087F0
			[CallerCount(0)]
			public unsafe virtual void OnStartParsing(SmallXmlParser parser)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parser);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnStartParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000175 RID: 373 RVA: 0x0000A654 File Offset: 0x00008854
			[CallerCount(0)]
			public unsafe virtual void OnEndParsing(SmallXmlParser parser)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parser);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnEndParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000176 RID: 374 RVA: 0x0000A6B8 File Offset: 0x000088B8
			[CallerCount(0)]
			public unsafe virtual void OnStartElement(string name, SmallXmlParser.IAttrList attrs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attrs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnStartElement_Public_Abstract_Virtual_New_Void_String_IAttrList_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000177 RID: 375 RVA: 0x0000A734 File Offset: 0x00008934
			[CallerCount(0)]
			public unsafe virtual void OnEndElement(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnEndElement_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000178 RID: 376 RVA: 0x0000A798 File Offset: 0x00008998
			[CallerCount(0)]
			public unsafe virtual void OnProcessingInstruction(string name, string text)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnProcessingInstruction_Public_Abstract_Virtual_New_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000179 RID: 377 RVA: 0x0000A814 File Offset: 0x00008A14
			[CallerCount(0)]
			public unsafe virtual void OnChars(string text)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnChars_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600017A RID: 378 RVA: 0x0000A878 File Offset: 0x00008A78
			[CallerCount(0)]
			public unsafe virtual void OnIgnorableWhitespace(string text)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600017B RID: 379 RVA: 0x0000A8DC File Offset: 0x00008ADC
			// Note: this type is marked as 'beforefieldinit'.
			static IContentHandler()
			{
				Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "IContentHandler");
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnStartParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663472);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnEndParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663473);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnStartElement_Public_Abstract_Virtual_New_Void_String_IAttrList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663474);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnEndElement_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663475);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnProcessingInstruction_Public_Abstract_Virtual_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663476);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnChars_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663477);
				SmallXmlParser.IContentHandler.NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IContentHandler>.NativeClassPtr, 100663478);
			}

			// Token: 0x0600017C RID: 380 RVA: 0x000068BA File Offset: 0x00004ABA
			public IContentHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeMethodInfoPtr_OnStartParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0;

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeMethodInfoPtr_OnEndParsing_Public_Abstract_Virtual_New_Void_SmallXmlParser_0;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeMethodInfoPtr_OnStartElement_Public_Abstract_Virtual_New_Void_String_IAttrList_0;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeMethodInfoPtr_OnEndElement_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeMethodInfoPtr_OnProcessingInstruction_Public_Abstract_Virtual_New_Void_String_String_0;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeMethodInfoPtr_OnChars_Public_Abstract_Virtual_New_Void_String_0;

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeMethodInfoPtr_OnIgnorableWhitespace_Public_Abstract_Virtual_New_Void_String_0;
		}

		// Token: 0x0200004C RID: 76
		public class IAttrList : Il2CppObjectBase
		{
			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600017D RID: 381 RVA: 0x0000A98C File Offset: 0x00008B8C
			public unsafe virtual int Length
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600017E RID: 382 RVA: 0x0000A9E8 File Offset: 0x00008BE8
			[CallerCount(0)]
			public unsafe virtual string GetName(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600017F RID: 383 RVA: 0x0000AA50 File Offset: 0x00008C50
			[CallerCount(0)]
			public unsafe virtual string GetValue(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000180 RID: 384 RVA: 0x0000AAB8 File Offset: 0x00008CB8
			[CallerCount(0)]
			public unsafe virtual string GetValue(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x06000181 RID: 385 RVA: 0x0000AB28 File Offset: 0x00008D28
			public unsafe virtual Il2CppStringArray Names
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Names_Public_Abstract_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x06000182 RID: 386 RVA: 0x0000AB8C File Offset: 0x00008D8C
			public unsafe virtual Il2CppStringArray Values
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Values_Public_Abstract_Virtual_New_get_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
				}
			}

			// Token: 0x06000183 RID: 387 RVA: 0x0000ABF0 File Offset: 0x00008DF0
			// Note: this type is marked as 'beforefieldinit'.
			static IAttrList()
			{
				Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "IAttrList");
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663479);
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663480);
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663481);
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663482);
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Names_Public_Abstract_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663483);
				SmallXmlParser.IAttrList.NativeMethodInfoPtr_get_Values_Public_Abstract_Virtual_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.IAttrList>.NativeClassPtr, 100663484);
			}

			// Token: 0x06000184 RID: 388 RVA: 0x000068BA File Offset: 0x00004ABA
			public IAttrList(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000275 RID: 629
			private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0;

			// Token: 0x04000276 RID: 630
			private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Abstract_Virtual_New_String_Int32_0;

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_Int32_0;

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_String_String_0;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeMethodInfoPtr_get_Names_Public_Abstract_Virtual_New_get_Il2CppStringArray_0;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Abstract_Virtual_New_get_Il2CppStringArray_0;
		}

		// Token: 0x0200004D RID: 77
		public class AttrListImpl : Object
		{
			// Token: 0x17000039 RID: 57
			// (get) Token: 0x06000185 RID: 389 RVA: 0x0000AC8C File Offset: 0x00008E8C
			public unsafe virtual int Length
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187246, XrefRangeEnd = 1187247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Length_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000186 RID: 390 RVA: 0x0000ACDC File Offset: 0x00008EDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187247, XrefRangeEnd = 1187251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string GetName(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000187 RID: 391 RVA: 0x0000AD3C File Offset: 0x00008F3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187251, XrefRangeEnd = 1187255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string GetValue(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000188 RID: 392 RVA: 0x0000AD9C File Offset: 0x00008F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187255, XrefRangeEnd = 1187263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual string GetValue(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000189 RID: 393 RVA: 0x0000AE00 File Offset: 0x00009000
			public unsafe virtual Il2CppStringArray Names
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187263, XrefRangeEnd = 1187267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Names_Public_Virtual_Final_New_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x0600018A RID: 394 RVA: 0x0000AE58 File Offset: 0x00009058
			public unsafe virtual Il2CppStringArray Values
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187267, XrefRangeEnd = 1187271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
				}
			}

			// Token: 0x0600018B RID: 395 RVA: 0x0000AEB0 File Offset: 0x000090B0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1187274, RefRangeEnd = 1187275, XrefRangeStart = 1187271, XrefRangeEnd = 1187274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600018C RID: 396 RVA: 0x0000AEF4 File Offset: 0x000090F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187275, XrefRangeEnd = 1187281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Add(string name, string value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_Add_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600018D RID: 397 RVA: 0x0000AF68 File Offset: 0x00009168
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187281, XrefRangeEnd = 1187295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttrListImpl()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SmallXmlParser.AttrListImpl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600018E RID: 398 RVA: 0x0000AFB4 File Offset: 0x000091B4
			// Note: this type is marked as 'beforefieldinit'.
			static AttrListImpl()
			{
				Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SmallXmlParser>.NativeClassPtr, "AttrListImpl");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr);
				SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, "attrNames");
				SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, "attrValues");
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Length_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663485);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663486);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663487);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663488);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Names_Public_Virtual_Final_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663489);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663490);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663491);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr_Add_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663492);
				SmallXmlParser.AttrListImpl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SmallXmlParser.AttrListImpl>.NativeClassPtr, 100663493);
			}

			// Token: 0x0600018F RID: 399 RVA: 0x0000215C File Offset: 0x0000035C
			public AttrListImpl(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000190 RID: 400 RVA: 0x0000B0BC File Offset: 0x000092BC
			// (set) Token: 0x06000191 RID: 401 RVA: 0x0000B0F0 File Offset: 0x000092F0
			public unsafe List<string> attrNames
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrNames);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrNames), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000192 RID: 402 RVA: 0x0000B118 File Offset: 0x00009318
			// (set) Token: 0x06000193 RID: 403 RVA: 0x0000B14C File Offset: 0x0000934C
			public unsafe List<string> attrValues
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrValues);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SmallXmlParser.AttrListImpl.NativeFieldInfoPtr_attrValues), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeFieldInfoPtr_attrNames;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeFieldInfoPtr_attrValues;

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_Final_New_String_Int32_0;

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_Int32_0;

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Virtual_Final_New_String_String_0;

			// Token: 0x04000281 RID: 641
			private static readonly IntPtr NativeMethodInfoPtr_get_Names_Public_Virtual_Final_New_get_Il2CppStringArray_0;

			// Token: 0x04000282 RID: 642
			private static readonly IntPtr NativeMethodInfoPtr_get_Values_Public_Virtual_Final_New_get_Il2CppStringArray_0;

			// Token: 0x04000283 RID: 643
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

			// Token: 0x04000284 RID: 644
			private static readonly IntPtr NativeMethodInfoPtr_Add_Internal_Void_String_String_0;

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
