using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Text;

namespace Il2CppSystem.Net
{
	// Token: 0x02000201 RID: 513
	public class MonoChunkParser : Object
	{
		// Token: 0x06001DDB RID: 7643 RVA: 0x000979D0 File Offset: 0x00095BD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 598229, RefRangeEnd = 598231, XrefRangeStart = 598217, XrefRangeEnd = 598229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkParser(WebHeaderCollection headers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(headers);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr__ctor_Public_Void_WebHeaderCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x00097A34 File Offset: 0x00095C34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 598232, RefRangeEnd = 598235, XrefRangeStart = 598231, XrefRangeEnd = 598232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Read(Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00097AC4 File Offset: 0x00095CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598263, RefRangeEnd = 598264, XrefRangeStart = 598235, XrefRangeEnd = 598263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadFromChunks(Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_ReadFromChunks_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x00097B54 File Offset: 0x00095D54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 598265, RefRangeEnd = 598267, XrefRangeStart = 598264, XrefRangeEnd = 598265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(Il2CppStructArray<byte> buffer, int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x00097BD4 File Offset: 0x00095DD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598283, RefRangeEnd = 598284, XrefRangeStart = 598267, XrefRangeEnd = 598283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalWrite(Il2CppStructArray<byte> buffer, ref int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_InternalWrite_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x00097C54 File Offset: 0x00095E54
		public unsafe bool WantMore
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 598284, RefRangeEnd = 598286, XrefRangeStart = 598284, XrefRangeEnd = 598284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_get_WantMore_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x00097CA4 File Offset: 0x00095EA4
		public unsafe bool DataAvailable
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 598288, RefRangeEnd = 598290, XrefRangeStart = 598286, XrefRangeEnd = 598288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_get_DataAvailable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00097CF4 File Offset: 0x00095EF4
		public unsafe int ChunkLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 598290, RefRangeEnd = 598291, XrefRangeStart = 598290, XrefRangeEnd = 598290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_get_ChunkLeft_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00097D44 File Offset: 0x00095F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598291, XrefRangeEnd = 598300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkParser.State ReadBody(Il2CppStructArray<byte> buffer, ref int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_ReadBody_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00097DD4 File Offset: 0x00095FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598310, RefRangeEnd = 598311, XrefRangeStart = 598300, XrefRangeEnd = 598310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkParser.State GetChunkSize(Il2CppStructArray<byte> buffer, ref int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_GetChunkSize_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00097E64 File Offset: 0x00096064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598311, XrefRangeEnd = 598313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveChunkExtension(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_RemoveChunkExtension_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00097EB8 File Offset: 0x000960B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598313, XrefRangeEnd = 598316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkParser.State ReadCRLF(Il2CppStructArray<byte> buffer, ref int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_ReadCRLF_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00097F48 File Offset: 0x00096148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 598321, RefRangeEnd = 598322, XrefRangeStart = 598316, XrefRangeEnd = 598321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoChunkParser.State ReadTrailer(Il2CppStructArray<byte> buffer, ref int offset, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_ReadTrailer_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00097FD8 File Offset: 0x000961D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598322, XrefRangeEnd = 598328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowProtocolViolation(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.NativeMethodInfoPtr_ThrowProtocolViolation_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x00098024 File Offset: 0x00096224
		// Note: this type is marked as 'beforefieldinit'.
		static MonoChunkParser()
		{
			Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "MonoChunkParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr);
			MonoChunkParser.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "headers");
			MonoChunkParser.NativeFieldInfoPtr_chunkSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "chunkSize");
			MonoChunkParser.NativeFieldInfoPtr_chunkRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "chunkRead");
			MonoChunkParser.NativeFieldInfoPtr_totalWritten = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "totalWritten");
			MonoChunkParser.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "state");
			MonoChunkParser.NativeFieldInfoPtr_saved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "saved");
			MonoChunkParser.NativeFieldInfoPtr_sawCR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "sawCR");
			MonoChunkParser.NativeFieldInfoPtr_gotit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "gotit");
			MonoChunkParser.NativeFieldInfoPtr_trailerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "trailerState");
			MonoChunkParser.NativeFieldInfoPtr_chunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "chunks");
			MonoChunkParser.NativeMethodInfoPtr__ctor_Public_Void_WebHeaderCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667031);
			MonoChunkParser.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667032);
			MonoChunkParser.NativeMethodInfoPtr_ReadFromChunks_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667033);
			MonoChunkParser.NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667034);
			MonoChunkParser.NativeMethodInfoPtr_InternalWrite_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667035);
			MonoChunkParser.NativeMethodInfoPtr_get_WantMore_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667036);
			MonoChunkParser.NativeMethodInfoPtr_get_DataAvailable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667037);
			MonoChunkParser.NativeMethodInfoPtr_get_ChunkLeft_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667038);
			MonoChunkParser.NativeMethodInfoPtr_ReadBody_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667039);
			MonoChunkParser.NativeMethodInfoPtr_GetChunkSize_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667040);
			MonoChunkParser.NativeMethodInfoPtr_RemoveChunkExtension_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667041);
			MonoChunkParser.NativeMethodInfoPtr_ReadCRLF_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667042);
			MonoChunkParser.NativeMethodInfoPtr_ReadTrailer_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667043);
			MonoChunkParser.NativeMethodInfoPtr_ThrowProtocolViolation_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, 100667044);
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoChunkParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x00098234 File Offset: 0x00096434
		// (set) Token: 0x06001DEC RID: 7660 RVA: 0x00098268 File Offset: 0x00096468
		public unsafe WebHeaderCollection headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebHeaderCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x00098290 File Offset: 0x00096490
		// (set) Token: 0x06001DEE RID: 7662 RVA: 0x000982B8 File Offset: 0x000964B8
		public unsafe int chunkSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunkSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunkSize)) = value;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x000982DC File Offset: 0x000964DC
		// (set) Token: 0x06001DF0 RID: 7664 RVA: 0x00098304 File Offset: 0x00096504
		public unsafe int chunkRead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunkRead);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunkRead)) = value;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001DF1 RID: 7665 RVA: 0x00098328 File Offset: 0x00096528
		// (set) Token: 0x06001DF2 RID: 7666 RVA: 0x00098350 File Offset: 0x00096550
		public unsafe int totalWritten
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_totalWritten);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_totalWritten)) = value;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x00098374 File Offset: 0x00096574
		// (set) Token: 0x06001DF4 RID: 7668 RVA: 0x0009839C File Offset: 0x0009659C
		public unsafe MonoChunkParser.State state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_state)) = value;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001DF5 RID: 7669 RVA: 0x000983C0 File Offset: 0x000965C0
		// (set) Token: 0x06001DF6 RID: 7670 RVA: 0x000983F4 File Offset: 0x000965F4
		public unsafe StringBuilder saved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_saved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_saved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x0009841C File Offset: 0x0009661C
		// (set) Token: 0x06001DF8 RID: 7672 RVA: 0x00098444 File Offset: 0x00096644
		public unsafe bool sawCR
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_sawCR);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_sawCR)) = value;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001DF9 RID: 7673 RVA: 0x00098468 File Offset: 0x00096668
		// (set) Token: 0x06001DFA RID: 7674 RVA: 0x00098490 File Offset: 0x00096690
		public unsafe bool gotit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_gotit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_gotit)) = value;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x000984B4 File Offset: 0x000966B4
		// (set) Token: 0x06001DFC RID: 7676 RVA: 0x000984DC File Offset: 0x000966DC
		public unsafe int trailerState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_trailerState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_trailerState)) = value;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x00098500 File Offset: 0x00096700
		// (set) Token: 0x06001DFE RID: 7678 RVA: 0x00098534 File Offset: 0x00096734
		public unsafe ArrayList chunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.NativeFieldInfoPtr_chunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001814 RID: 6164
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x04001815 RID: 6165
		private static readonly IntPtr NativeFieldInfoPtr_chunkSize;

		// Token: 0x04001816 RID: 6166
		private static readonly IntPtr NativeFieldInfoPtr_chunkRead;

		// Token: 0x04001817 RID: 6167
		private static readonly IntPtr NativeFieldInfoPtr_totalWritten;

		// Token: 0x04001818 RID: 6168
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04001819 RID: 6169
		private static readonly IntPtr NativeFieldInfoPtr_saved;

		// Token: 0x0400181A RID: 6170
		private static readonly IntPtr NativeFieldInfoPtr_sawCR;

		// Token: 0x0400181B RID: 6171
		private static readonly IntPtr NativeFieldInfoPtr_gotit;

		// Token: 0x0400181C RID: 6172
		private static readonly IntPtr NativeFieldInfoPtr_trailerState;

		// Token: 0x0400181D RID: 6173
		private static readonly IntPtr NativeFieldInfoPtr_chunks;

		// Token: 0x0400181E RID: 6174
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WebHeaderCollection_0;

		// Token: 0x0400181F RID: 6175
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04001820 RID: 6176
		private static readonly IntPtr NativeMethodInfoPtr_ReadFromChunks_Private_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04001821 RID: 6177
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Void_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x04001822 RID: 6178
		private static readonly IntPtr NativeMethodInfoPtr_InternalWrite_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_Int32_0;

		// Token: 0x04001823 RID: 6179
		private static readonly IntPtr NativeMethodInfoPtr_get_WantMore_Public_get_Boolean_0;

		// Token: 0x04001824 RID: 6180
		private static readonly IntPtr NativeMethodInfoPtr_get_DataAvailable_Public_get_Boolean_0;

		// Token: 0x04001825 RID: 6181
		private static readonly IntPtr NativeMethodInfoPtr_get_ChunkLeft_Public_get_Int32_0;

		// Token: 0x04001826 RID: 6182
		private static readonly IntPtr NativeMethodInfoPtr_ReadBody_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0;

		// Token: 0x04001827 RID: 6183
		private static readonly IntPtr NativeMethodInfoPtr_GetChunkSize_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0;

		// Token: 0x04001828 RID: 6184
		private static readonly IntPtr NativeMethodInfoPtr_RemoveChunkExtension_Private_Static_String_String_0;

		// Token: 0x04001829 RID: 6185
		private static readonly IntPtr NativeMethodInfoPtr_ReadCRLF_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0;

		// Token: 0x0400182A RID: 6186
		private static readonly IntPtr NativeMethodInfoPtr_ReadTrailer_Private_State_Il2CppStructArray_1_Byte_byref_Int32_Int32_0;

		// Token: 0x0400182B RID: 6187
		private static readonly IntPtr NativeMethodInfoPtr_ThrowProtocolViolation_Private_Static_Void_String_0;

		// Token: 0x02000202 RID: 514
		public enum State
		{
			// Token: 0x0400182D RID: 6189
			None,
			// Token: 0x0400182E RID: 6190
			PartialSize,
			// Token: 0x0400182F RID: 6191
			Body,
			// Token: 0x04001830 RID: 6192
			BodyFinished,
			// Token: 0x04001831 RID: 6193
			Trailer
		}

		// Token: 0x02000203 RID: 515
		public class Chunk : Object
		{
			// Token: 0x06001DFF RID: 7679 RVA: 0x0009855C File Offset: 0x0009675C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Chunk(Il2CppStructArray<byte> chunk)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.Chunk.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001E00 RID: 7680 RVA: 0x000985C0 File Offset: 0x000967C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 598216, XrefRangeEnd = 598217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int Read(Il2CppStructArray<byte> buffer, int offset, int size)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoChunkParser.Chunk.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001E01 RID: 7681 RVA: 0x00098650 File Offset: 0x00096850
			// Note: this type is marked as 'beforefieldinit'.
			static Chunk()
			{
				Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoChunkParser>.NativeClassPtr, "Chunk");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr);
				MonoChunkParser.Chunk.NativeFieldInfoPtr_Bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr, "Bytes");
				MonoChunkParser.Chunk.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr, "Offset");
				MonoChunkParser.Chunk.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr, 100667045);
				MonoChunkParser.Chunk.NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoChunkParser.Chunk>.NativeClassPtr, 100667046);
			}

			// Token: 0x06001E02 RID: 7682 RVA: 0x0000257C File Offset: 0x0000077C
			public Chunk(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06001E03 RID: 7683 RVA: 0x000986CC File Offset: 0x000968CC
			// (set) Token: 0x06001E04 RID: 7684 RVA: 0x00098700 File Offset: 0x00096900
			public unsafe Il2CppStructArray<byte> Bytes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.Chunk.NativeFieldInfoPtr_Bytes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.Chunk.NativeFieldInfoPtr_Bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x06001E05 RID: 7685 RVA: 0x00098728 File Offset: 0x00096928
			// (set) Token: 0x06001E06 RID: 7686 RVA: 0x00098750 File Offset: 0x00096950
			public unsafe int Offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.Chunk.NativeFieldInfoPtr_Offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoChunkParser.Chunk.NativeFieldInfoPtr_Offset)) = value;
				}
			}

			// Token: 0x04001832 RID: 6194
			private static readonly IntPtr NativeFieldInfoPtr_Bytes;

			// Token: 0x04001833 RID: 6195
			private static readonly IntPtr NativeFieldInfoPtr_Offset;

			// Token: 0x04001834 RID: 6196
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

			// Token: 0x04001835 RID: 6197
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Int32_Il2CppStructArray_1_Byte_Int32_Int32_0;
		}
	}
}
