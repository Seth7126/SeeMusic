using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;
using Il2CppSystem.IO;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200002E RID: 46
	public class JsonTextReader : JsonReader
	{
		// Token: 0x06000252 RID: 594 RVA: 0x0000D3BC File Offset: 0x0000B5BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880040, RefRangeEnd = 880041, XrefRangeStart = 880027, XrefRangeEnd = 880040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonTextReader(TextReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr__ctor_Public_Void_TextReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000D420 File Offset: 0x0000B620
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000D478 File Offset: 0x0000B678
		public unsafe JsonNameTable PropertyNameTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_get_PropertyNameTable_Public_get_JsonNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonNameTable>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_set_PropertyNameTable_Public_set_Void_JsonNameTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880044, RefRangeEnd = 880045, XrefRangeStart = 880041, XrefRangeEnd = 880044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureBufferNotEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_EnsureBufferNotEmpty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000D518 File Offset: 0x0000B718
		[CallerCount(0)]
		public unsafe void SetNewLine(bool hasNextChar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasNextChar;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_SetNewLine_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000D56C File Offset: 0x0000B76C
		[CallerCount(0)]
		public unsafe void OnNewLine(int pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880045, XrefRangeEnd = 880048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseString(char quote, ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref quote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseString_Private_Void_Char_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000D628 File Offset: 0x0000B828
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 880091, RefRangeEnd = 880093, XrefRangeStart = 880048, XrefRangeEnd = 880091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseReadString(char quote, ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref quote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseReadString_Private_Void_Char_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000D690 File Offset: 0x0000B890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_BlockCopyChars_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000D72C File Offset: 0x0000B92C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 880094, RefRangeEnd = 880099, XrefRangeStart = 880093, XrefRangeEnd = 880094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShiftBufferIfNeeded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ShiftBufferIfNeeded_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000D770 File Offset: 0x0000B970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880099, XrefRangeEnd = 880100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadData(bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref append;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 880107, RefRangeEnd = 880109, XrefRangeStart = 880100, XrefRangeEnd = 880107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareBufferForReadData(bool append, int charsRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref append;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charsRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_PrepareBufferForReadData_Private_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000D83C File Offset: 0x0000BA3C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 880110, RefRangeEnd = 880122, XrefRangeStart = 880109, XrefRangeEnd = 880110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadData(bool append, int charsRequired)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref append;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charsRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000D8B4 File Offset: 0x0000BAB4
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 880122, RefRangeEnd = 880135, XrefRangeStart = 880122, XrefRangeEnd = 880122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EnsureChars(int relativePosition, bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref relativePosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_EnsureChars_Private_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000D92C File Offset: 0x0000BB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880135, XrefRangeEnd = 880138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadChars(int relativePosition, bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref relativePosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadChars_Private_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000D9A4 File Offset: 0x0000BBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880138, XrefRangeEnd = 880141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000DA00 File Offset: 0x0000BC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880141, XrefRangeEnd = 880145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<int> ReadAsInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<int>(intPtr);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000DA58 File Offset: 0x0000BC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880145, XrefRangeEnd = 880149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<DateTime> ReadAsDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<DateTime>(intPtr);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000DAB0 File Offset: 0x0000BCB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880149, XrefRangeEnd = 880152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ReadAsString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000DB08 File Offset: 0x0000BD08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880152, XrefRangeEnd = 880183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> ReadAsBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000DB6C File Offset: 0x0000BD6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 880195, RefRangeEnd = 880198, XrefRangeStart = 880183, XrefRangeEnd = 880195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadStringValue(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadStringValue_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000DBD4 File Offset: 0x0000BDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880198, XrefRangeEnd = 880207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object FinishReadQuotedStringValue(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_FinishReadQuotedStringValue_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000DC3C File Offset: 0x0000BE3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 880218, RefRangeEnd = 880220, XrefRangeStart = 880207, XrefRangeEnd = 880218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReaderException CreateUnexpectedCharacterException(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_CreateUnexpectedCharacterException_Private_JsonReaderException_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonReaderException>(intPtr3) : null;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000DCA4 File Offset: 0x0000BEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880220, XrefRangeEnd = 880251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<bool> ReadAsBoolean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_Nullable_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<bool>(intPtr);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000DCFC File Offset: 0x0000BEFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880251, XrefRangeEnd = 880257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessValueComma()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ProcessValueComma_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000DD40 File Offset: 0x0000BF40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 880271, RefRangeEnd = 880274, XrefRangeStart = 880257, XrefRangeEnd = 880271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadNumberValue(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadNumberValue_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000DDA8 File Offset: 0x0000BFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880274, XrefRangeEnd = 880281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object FinishReadQuotedNumber(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_FinishReadQuotedNumber_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000DE10 File Offset: 0x0000C010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880281, XrefRangeEnd = 880285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<DateTimeOffset> ReadAsDateTimeOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_Nullable_1_DateTimeOffset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<DateTimeOffset>(intPtr);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000DE68 File Offset: 0x0000C068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880285, XrefRangeEnd = 880289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<Decimal> ReadAsDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_Nullable_1_Decimal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<Decimal>(intPtr);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880289, XrefRangeEnd = 880293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Nullable<double> ReadAsDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_Nullable_1_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<double>(intPtr);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000DF18 File Offset: 0x0000C118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880293, XrefRangeEnd = 880307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_HandleNull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000DF5C File Offset: 0x0000C15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880307, XrefRangeEnd = 880312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
		[CallerCount(0)]
		public unsafe bool ReadNullChar()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadNullChar_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880312, XrefRangeEnd = 880314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_EnsureBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000E034 File Offset: 0x0000C234
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 880350, RefRangeEnd = 880353, XrefRangeStart = 880314, XrefRangeEnd = 880350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadStringIntoBuffer(char quote)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref quote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadStringIntoBuffer_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000E088 File Offset: 0x0000C288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880353, XrefRangeEnd = 880362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref charPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastWritePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_FinishReadStringIntoBuffer_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000E104 File Offset: 0x0000C304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880364, RefRangeEnd = 880365, XrefRangeStart = 880362, XrefRangeEnd = 880364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref writeChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastWritePosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writeToPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_WriteCharToBuffer_Private_Void_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000E180 File Offset: 0x0000C380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880365, XrefRangeEnd = 880373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ConvertUnicode(bool enoughChars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enoughChars;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ConvertUnicode_Private_Char_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000E1E4 File Offset: 0x0000C3E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 880382, RefRangeEnd = 880384, XrefRangeStart = 880373, XrefRangeEnd = 880382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char ParseUnicode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseUnicode_Private_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000E234 File Offset: 0x0000C434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880388, RefRangeEnd = 880389, XrefRangeStart = 880384, XrefRangeEnd = 880388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadNumberIntoBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadNumberIntoBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000E278 File Offset: 0x0000C478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880389, XrefRangeEnd = 880391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadNumberCharIntoBuffer(char currentChar, int charPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadNumberCharIntoBuffer_Private_Boolean_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
		[CallerCount(0)]
		public unsafe void ClearRecentString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ClearRecentString_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000E334 File Offset: 0x0000C534
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 880401, RefRangeEnd = 880406, XrefRangeStart = 880391, XrefRangeEnd = 880401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParsePostValue(bool ignoreComments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ignoreComments;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParsePostValue_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000E398 File Offset: 0x0000C598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880406, XrefRangeEnd = 880413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseObject_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880413, XrefRangeEnd = 880427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseProperty_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000E438 File Offset: 0x0000C638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880431, RefRangeEnd = 880432, XrefRangeStart = 880427, XrefRangeEnd = 880431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidIdentifierChar(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ValidIdentifierChar_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000E49C File Offset: 0x0000C69C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880445, RefRangeEnd = 880446, XrefRangeStart = 880432, XrefRangeEnd = 880445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseUnquotedProperty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseUnquotedProperty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880446, XrefRangeEnd = 880456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ReadUnquotedPropertyReportIfDone_Private_Boolean_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000E558 File Offset: 0x0000C758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880456, XrefRangeEnd = 880479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ParseValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseValue_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
		[CallerCount(0)]
		public unsafe void ProcessLineFeed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ProcessLineFeed_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000E5EC File Offset: 0x0000C7EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880479, XrefRangeEnd = 880480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessCarriageReturn(bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref append;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ProcessCarriageReturn_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000E640 File Offset: 0x0000C840
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 880483, RefRangeEnd = 880487, XrefRangeStart = 880480, XrefRangeEnd = 880483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EatWhitespace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_EatWhitespace_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000E684 File Offset: 0x0000C884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880487, XrefRangeEnd = 880513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseConstructor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseConstructor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880513, XrefRangeEnd = 880516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseNumber(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumber_Private_Void_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000E71C File Offset: 0x0000C91C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880675, RefRangeEnd = 880676, XrefRangeStart = 880516, XrefRangeEnd = 880675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseReadNumber(ReadType readType, char firstChar, int initialPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstChar;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseReadNumber_Private_Void_ReadType_Char_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000E798 File Offset: 0x0000C998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880676, XrefRangeEnd = 880679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReaderException ThrowReaderError(string message, Exception ex = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ThrowReaderError_Private_JsonReaderException_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonReaderException>(intPtr3) : null;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000E820 File Offset: 0x0000CA20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880685, RefRangeEnd = 880686, XrefRangeStart = 880679, XrefRangeEnd = 880685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object BigIntegerParse(string number, CultureInfo culture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(number);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_BigIntegerParse_Private_Static_Object_String_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000E898 File Offset: 0x0000CA98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 880698, RefRangeEnd = 880701, XrefRangeStart = 880686, XrefRangeEnd = 880698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseComment(bool setToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref setToken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseComment_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880704, RefRangeEnd = 880705, XrefRangeStart = 880701, XrefRangeEnd = 880704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndComment(bool setToken, int initialPosition, int endPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref setToken;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_EndComment_Private_Void_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000E968 File Offset: 0x0000CB68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880705, XrefRangeEnd = 880708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchValue(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_MatchValue_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000E9D0 File Offset: 0x0000CBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880708, XrefRangeEnd = 880710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchValue(bool enoughChars, string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enoughChars;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_MatchValue_Private_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 880713, RefRangeEnd = 880724, XrefRangeStart = 880710, XrefRangeEnd = 880713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchValueWithTrailingSeparator(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_MatchValueWithTrailingSeparator_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000EAB4 File Offset: 0x0000CCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880724, XrefRangeEnd = 880728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSeparator(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_IsSeparator_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000EB18 File Offset: 0x0000CD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880728, XrefRangeEnd = 880739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseTrue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseTrue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880746, RefRangeEnd = 880747, XrefRangeStart = 880739, XrefRangeEnd = 880746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000EBA0 File Offset: 0x0000CDA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880747, XrefRangeEnd = 880754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseUndefined()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseUndefined_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000EBE4 File Offset: 0x0000CDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880754, XrefRangeEnd = 880765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseFalse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseFalse_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000EC28 File Offset: 0x0000CE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880765, XrefRangeEnd = 880771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberNegativeInfinity(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000EC90 File Offset: 0x0000CE90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880780, RefRangeEnd = 880781, XrefRangeStart = 880771, XrefRangeEnd = 880780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberNegativeInfinity(ReadType readType, bool matched)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880781, XrefRangeEnd = 880787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberPositiveInfinity(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000ED74 File Offset: 0x0000CF74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880796, RefRangeEnd = 880797, XrefRangeStart = 880787, XrefRangeEnd = 880796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberPositiveInfinity(ReadType readType, bool matched)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000EDF0 File Offset: 0x0000CFF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 880803, RefRangeEnd = 880805, XrefRangeStart = 880797, XrefRangeEnd = 880803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberNaN(ReadType readType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000EE58 File Offset: 0x0000D058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 880814, RefRangeEnd = 880815, XrefRangeStart = 880805, XrefRangeEnd = 880814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ParseNumberNaN(ReadType readType, bool matched)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000EED4 File Offset: 0x0000D0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 880815, XrefRangeEnd = 880819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonTextReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000EF24 File Offset: 0x0000D124
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000EF74 File Offset: 0x0000D174
		public unsafe virtual int LineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
		public unsafe virtual int LinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTextReader.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000F014 File Offset: 0x0000D214
		// Note: this type is marked as 'beforefieldinit'.
		static JsonTextReader()
		{
			Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonTextReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr);
			JsonTextReader.NativeFieldInfoPtr__safeAsync = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_safeAsync");
			JsonTextReader.NativeFieldInfoPtr__reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_reader");
			JsonTextReader.NativeFieldInfoPtr__chars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_chars");
			JsonTextReader.NativeFieldInfoPtr__charsUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_charsUsed");
			JsonTextReader.NativeFieldInfoPtr__charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_charPos");
			JsonTextReader.NativeFieldInfoPtr__lineStartPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_lineStartPos");
			JsonTextReader.NativeFieldInfoPtr__lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_lineNumber");
			JsonTextReader.NativeFieldInfoPtr__isEndOfFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_isEndOfFile");
			JsonTextReader.NativeFieldInfoPtr__stringBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_stringBuffer");
			JsonTextReader.NativeFieldInfoPtr__stringReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_stringReference");
			JsonTextReader.NativeFieldInfoPtr__arrayPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "_arrayPool");
			JsonTextReader.NativeFieldInfoPtr_field_Private_JsonNameTable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, "<PropertyNameTable>k__BackingField");
			JsonTextReader.NativeMethodInfoPtr__ctor_Public_Void_TextReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663545);
			JsonTextReader.NativeMethodInfoPtr_get_PropertyNameTable_Public_get_JsonNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663546);
			JsonTextReader.NativeMethodInfoPtr_set_PropertyNameTable_Public_set_Void_JsonNameTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663547);
			JsonTextReader.NativeMethodInfoPtr_EnsureBufferNotEmpty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663548);
			JsonTextReader.NativeMethodInfoPtr_SetNewLine_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663549);
			JsonTextReader.NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663550);
			JsonTextReader.NativeMethodInfoPtr_ParseString_Private_Void_Char_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663551);
			JsonTextReader.NativeMethodInfoPtr_ParseReadString_Private_Void_Char_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663552);
			JsonTextReader.NativeMethodInfoPtr_BlockCopyChars_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663553);
			JsonTextReader.NativeMethodInfoPtr_ShiftBufferIfNeeded_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663554);
			JsonTextReader.NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663555);
			JsonTextReader.NativeMethodInfoPtr_PrepareBufferForReadData_Private_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663556);
			JsonTextReader.NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663557);
			JsonTextReader.NativeMethodInfoPtr_EnsureChars_Private_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663558);
			JsonTextReader.NativeMethodInfoPtr_ReadChars_Private_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663559);
			JsonTextReader.NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663560);
			JsonTextReader.NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663561);
			JsonTextReader.NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663562);
			JsonTextReader.NativeMethodInfoPtr_ReadAsString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663563);
			JsonTextReader.NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663564);
			JsonTextReader.NativeMethodInfoPtr_ReadStringValue_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663565);
			JsonTextReader.NativeMethodInfoPtr_FinishReadQuotedStringValue_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663566);
			JsonTextReader.NativeMethodInfoPtr_CreateUnexpectedCharacterException_Private_JsonReaderException_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663567);
			JsonTextReader.NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663568);
			JsonTextReader.NativeMethodInfoPtr_ProcessValueComma_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663569);
			JsonTextReader.NativeMethodInfoPtr_ReadNumberValue_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663570);
			JsonTextReader.NativeMethodInfoPtr_FinishReadQuotedNumber_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663571);
			JsonTextReader.NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663572);
			JsonTextReader.NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663573);
			JsonTextReader.NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663574);
			JsonTextReader.NativeMethodInfoPtr_HandleNull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663575);
			JsonTextReader.NativeMethodInfoPtr_ReadFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663576);
			JsonTextReader.NativeMethodInfoPtr_ReadNullChar_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663577);
			JsonTextReader.NativeMethodInfoPtr_EnsureBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663578);
			JsonTextReader.NativeMethodInfoPtr_ReadStringIntoBuffer_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663579);
			JsonTextReader.NativeMethodInfoPtr_FinishReadStringIntoBuffer_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663580);
			JsonTextReader.NativeMethodInfoPtr_WriteCharToBuffer_Private_Void_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663581);
			JsonTextReader.NativeMethodInfoPtr_ConvertUnicode_Private_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663582);
			JsonTextReader.NativeMethodInfoPtr_ParseUnicode_Private_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663583);
			JsonTextReader.NativeMethodInfoPtr_ReadNumberIntoBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663584);
			JsonTextReader.NativeMethodInfoPtr_ReadNumberCharIntoBuffer_Private_Boolean_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663585);
			JsonTextReader.NativeMethodInfoPtr_ClearRecentString_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663586);
			JsonTextReader.NativeMethodInfoPtr_ParsePostValue_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663587);
			JsonTextReader.NativeMethodInfoPtr_ParseObject_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663588);
			JsonTextReader.NativeMethodInfoPtr_ParseProperty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663589);
			JsonTextReader.NativeMethodInfoPtr_ValidIdentifierChar_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663590);
			JsonTextReader.NativeMethodInfoPtr_ParseUnquotedProperty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663591);
			JsonTextReader.NativeMethodInfoPtr_ReadUnquotedPropertyReportIfDone_Private_Boolean_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663592);
			JsonTextReader.NativeMethodInfoPtr_ParseValue_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663593);
			JsonTextReader.NativeMethodInfoPtr_ProcessLineFeed_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663594);
			JsonTextReader.NativeMethodInfoPtr_ProcessCarriageReturn_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663595);
			JsonTextReader.NativeMethodInfoPtr_EatWhitespace_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663596);
			JsonTextReader.NativeMethodInfoPtr_ParseConstructor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663597);
			JsonTextReader.NativeMethodInfoPtr_ParseNumber_Private_Void_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663598);
			JsonTextReader.NativeMethodInfoPtr_ParseReadNumber_Private_Void_ReadType_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663599);
			JsonTextReader.NativeMethodInfoPtr_ThrowReaderError_Private_JsonReaderException_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663600);
			JsonTextReader.NativeMethodInfoPtr_BigIntegerParse_Private_Static_Object_String_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663601);
			JsonTextReader.NativeMethodInfoPtr_ParseComment_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663602);
			JsonTextReader.NativeMethodInfoPtr_EndComment_Private_Void_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663603);
			JsonTextReader.NativeMethodInfoPtr_MatchValue_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663604);
			JsonTextReader.NativeMethodInfoPtr_MatchValue_Private_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663605);
			JsonTextReader.NativeMethodInfoPtr_MatchValueWithTrailingSeparator_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663606);
			JsonTextReader.NativeMethodInfoPtr_IsSeparator_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663607);
			JsonTextReader.NativeMethodInfoPtr_ParseTrue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663608);
			JsonTextReader.NativeMethodInfoPtr_ParseNull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663609);
			JsonTextReader.NativeMethodInfoPtr_ParseUndefined_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663610);
			JsonTextReader.NativeMethodInfoPtr_ParseFalse_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663611);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663612);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663613);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663614);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663615);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663616);
			JsonTextReader.NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663617);
			JsonTextReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663618);
			JsonTextReader.NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663619);
			JsonTextReader.NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663620);
			JsonTextReader.NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTextReader>.NativeClassPtr, 100663621);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000F738 File Offset: 0x0000D938
		public JsonTextReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000F744 File Offset: 0x0000D944
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000F76C File Offset: 0x0000D96C
		public unsafe bool _safeAsync
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__safeAsync);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__safeAsync)) = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x0000F790 File Offset: 0x0000D990
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000F7C4 File Offset: 0x0000D9C4
		public unsafe TextReader _reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000F7EC File Offset: 0x0000D9EC
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000F820 File Offset: 0x0000DA20
		public unsafe Il2CppStructArray<char> _chars
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__chars);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__chars), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000F848 File Offset: 0x0000DA48
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x0000F870 File Offset: 0x0000DA70
		public unsafe int _charsUsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__charsUsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__charsUsed)) = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000F894 File Offset: 0x0000DA94
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000F8BC File Offset: 0x0000DABC
		public unsafe int _charPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__charPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__charPos)) = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000F8E0 File Offset: 0x0000DAE0
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000F908 File Offset: 0x0000DB08
		public unsafe int _lineStartPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__lineStartPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__lineStartPos)) = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000F92C File Offset: 0x0000DB2C
		// (set) Token: 0x060002AE RID: 686 RVA: 0x0000F954 File Offset: 0x0000DB54
		public unsafe int _lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__lineNumber)) = value;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000F978 File Offset: 0x0000DB78
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
		public unsafe bool _isEndOfFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__isEndOfFile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__isEndOfFile)) = value;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000F9C4 File Offset: 0x0000DBC4
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0000F9F6 File Offset: 0x0000DBF6
		public StringBuffer _stringBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__stringBuffer);
				return new StringBuffer(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StringBuffer>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__stringBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StringBuffer>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000FA2C File Offset: 0x0000DC2C
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000FA5E File Offset: 0x0000DC5E
		public StringReference _stringReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__stringReference);
				return new StringReference(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StringReference>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__stringReference), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StringReference>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000FA94 File Offset: 0x0000DC94
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x0000FAC8 File Offset: 0x0000DCC8
		public unsafe IArrayPool<char> _arrayPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__arrayPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IArrayPool<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr__arrayPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000FB24 File Offset: 0x0000DD24
		public unsafe JsonNameTable field_Private_JsonNameTable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr_field_Private_JsonNameTable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonNameTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTextReader.NativeFieldInfoPtr_field_Private_JsonNameTable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeFieldInfoPtr__safeAsync;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeFieldInfoPtr__reader;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeFieldInfoPtr__chars;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeFieldInfoPtr__charsUsed;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeFieldInfoPtr__charPos;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeFieldInfoPtr__lineStartPos;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeFieldInfoPtr__lineNumber;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeFieldInfoPtr__isEndOfFile;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeFieldInfoPtr__stringBuffer;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeFieldInfoPtr__stringReference;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr__arrayPool;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonNameTable_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextReader_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyNameTable_Public_get_JsonNameTable_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyNameTable_Public_set_Void_JsonNameTable_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_EnsureBufferNotEmpty_Private_Void_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_SetNewLine_Private_Void_Boolean_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_OnNewLine_Private_Void_Int32_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_ParseString_Private_Void_Char_ReadType_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_ParseReadString_Private_Void_Char_ReadType_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_BlockCopyChars_Private_Static_Void_Il2CppStructArray_1_Char_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_ShiftBufferIfNeeded_Private_Void_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_PrepareBufferForReadData_Private_Void_Boolean_Int32_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_ReadData_Private_Int32_Boolean_Int32_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_EnsureChars_Private_Boolean_Int32_Boolean_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_ReadChars_Private_Boolean_Int32_Boolean_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Boolean_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_Nullable_1_Int32_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_Nullable_1_DateTime_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsString_Public_Virtual_String_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_ReadStringValue_Private_Object_ReadType_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadQuotedStringValue_Private_Object_ReadType_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnexpectedCharacterException_Private_JsonReaderException_Char_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_Nullable_1_Boolean_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_ProcessValueComma_Private_Void_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_ReadNumberValue_Private_Object_ReadType_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadQuotedNumber_Private_Object_ReadType_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_Nullable_1_DateTimeOffset_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_Nullable_1_Decimal_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_Nullable_1_Double_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_HandleNull_Private_Void_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_ReadFinished_Private_Void_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_ReadNullChar_Private_Boolean_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_EnsureBuffer_Private_Void_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_ReadStringIntoBuffer_Private_Void_Char_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_FinishReadStringIntoBuffer_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_WriteCharToBuffer_Private_Void_Char_Int32_Int32_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_ConvertUnicode_Private_Char_Boolean_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnicode_Private_Char_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_ReadNumberIntoBuffer_Private_Void_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_ReadNumberCharIntoBuffer_Private_Boolean_Char_Int32_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_ClearRecentString_Private_Void_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_ParsePostValue_Private_Boolean_Boolean_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr_ParseObject_Private_Boolean_0;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeMethodInfoPtr_ParseProperty_Private_Boolean_0;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeMethodInfoPtr_ValidIdentifierChar_Private_Boolean_Char_0;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_ParseUnquotedProperty_Private_Void_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr_ReadUnquotedPropertyReportIfDone_Private_Boolean_Char_Int32_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_ParseValue_Private_Boolean_0;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr_ProcessLineFeed_Private_Void_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCarriageReturn_Private_Void_Boolean_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_EatWhitespace_Private_Void_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_ParseConstructor_Private_Void_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumber_Private_Void_ReadType_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_ParseReadNumber_Private_Void_ReadType_Char_Int32_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_ThrowReaderError_Private_JsonReaderException_String_Exception_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_BigIntegerParse_Private_Static_Object_String_CultureInfo_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_ParseComment_Private_Void_Boolean_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_EndComment_Private_Void_Boolean_Int32_Int32_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_MatchValue_Private_Boolean_String_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_MatchValue_Private_Boolean_Boolean_String_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_MatchValueWithTrailingSeparator_Private_Boolean_String_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_IsSeparator_Private_Boolean_Char_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_ParseTrue_Private_Void_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_ParseNull_Private_Void_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_ParseUndefined_Private_Void_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_ParseFalse_Private_Void_0;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberNegativeInfinity_Private_Object_ReadType_Boolean_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberPositiveInfinity_Private_Object_ReadType_Boolean_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_ParseNumberNaN_Private_Object_ReadType_Boolean_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_HasLineInfo_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_get_LineNumber_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_get_LinePosition_Public_Virtual_Final_New_get_Int32_0;
	}
}
