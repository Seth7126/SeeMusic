using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.IO;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000118 RID: 280
	public class AsyncStreamReader : Object
	{
		// Token: 0x06000F83 RID: 3971 RVA: 0x00050B48 File Offset: 0x0004ED48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581692, XrefRangeEnd = 581693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(process);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00050BF4 File Offset: 0x0004EDF4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 581724, RefRangeEnd = 581727, XrefRangeStart = 581693, XrefRangeEnd = 581724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(process);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00050CB4 File Offset: 0x0004EEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581727, XrefRangeEnd = 581746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(process);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_Init_Private_Void_Process_Stream_UserCallBack_Encoding_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00050D68 File Offset: 0x0004EF68
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 581746, RefRangeEnd = 581786, XrefRangeStart = 581746, XrefRangeEnd = 581746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncStreamReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00050DB8 File Offset: 0x0004EFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581786, XrefRangeEnd = 581790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00050DFC File Offset: 0x0004EFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581790, XrefRangeEnd = 581814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncStreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00050E5C File Offset: 0x0004F05C
		public unsafe virtual Encoding CurrentEncoding
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncStreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000F8A RID: 3978 RVA: 0x00050EC0 File Offset: 0x0004F0C0
		public unsafe virtual Stream BaseStream
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AsyncStreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00050F24 File Offset: 0x0004F124
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 581828, RefRangeEnd = 581830, XrefRangeStart = 581814, XrefRangeEnd = 581828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BeginReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_BeginReadLine_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00050F68 File Offset: 0x0004F168
		[CallerCount(0)]
		public unsafe void CancelOperation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_CancelOperation_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00050FAC File Offset: 0x0004F1AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 581830, XrefRangeEnd = 581868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadBuffer(IAsyncResult ar)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ar);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_ReadBuffer_Private_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00051008 File Offset: 0x0004F208
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 581885, RefRangeEnd = 581886, XrefRangeStart = 581868, XrefRangeEnd = 581885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetLinesFromStringBuilder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_GetLinesFromStringBuilder_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0005104C File Offset: 0x0004F24C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 581892, RefRangeEnd = 581895, XrefRangeStart = 581886, XrefRangeEnd = 581892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushMessageQueue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_FlushMessageQueue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00051090 File Offset: 0x0004F290
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 581896, RefRangeEnd = 581898, XrefRangeStart = 581895, XrefRangeEnd = 581896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitUtilEOF()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncStreamReader.NativeMethodInfoPtr_WaitUtilEOF_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000510D4 File Offset: 0x0004F2D4
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncStreamReader()
		{
			Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "AsyncStreamReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr);
			AsyncStreamReader.NativeFieldInfoPtr_DefaultBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "DefaultBufferSize");
			AsyncStreamReader.NativeFieldInfoPtr_MinBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "MinBufferSize");
			AsyncStreamReader.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "stream");
			AsyncStreamReader.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "encoding");
			AsyncStreamReader.NativeFieldInfoPtr_decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "decoder");
			AsyncStreamReader.NativeFieldInfoPtr_byteBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "byteBuffer");
			AsyncStreamReader.NativeFieldInfoPtr_charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "charBuffer");
			AsyncStreamReader.NativeFieldInfoPtr__maxCharsPerBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "_maxCharsPerBuffer");
			AsyncStreamReader.NativeFieldInfoPtr_process = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "process");
			AsyncStreamReader.NativeFieldInfoPtr_userCallBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "userCallBack");
			AsyncStreamReader.NativeFieldInfoPtr_cancelOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "cancelOperation");
			AsyncStreamReader.NativeFieldInfoPtr_eofEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "eofEvent");
			AsyncStreamReader.NativeFieldInfoPtr_messageQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "messageQueue");
			AsyncStreamReader.NativeFieldInfoPtr_sb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "sb");
			AsyncStreamReader.NativeFieldInfoPtr_bLastCarriageReturn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "bLastCarriageReturn");
			AsyncStreamReader.NativeFieldInfoPtr_currentLinePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "currentLinePos");
			AsyncStreamReader.NativeFieldInfoPtr_syncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "syncObject");
			AsyncStreamReader.NativeFieldInfoPtr_asyncReadResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, "asyncReadResult");
			AsyncStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665258);
			AsyncStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665259);
			AsyncStreamReader.NativeMethodInfoPtr_Init_Private_Void_Process_Stream_UserCallBack_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665260);
			AsyncStreamReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665261);
			AsyncStreamReader.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665262);
			AsyncStreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665263);
			AsyncStreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665264);
			AsyncStreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665265);
			AsyncStreamReader.NativeMethodInfoPtr_BeginReadLine_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665266);
			AsyncStreamReader.NativeMethodInfoPtr_CancelOperation_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665267);
			AsyncStreamReader.NativeMethodInfoPtr_ReadBuffer_Private_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665268);
			AsyncStreamReader.NativeMethodInfoPtr_GetLinesFromStringBuilder_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665269);
			AsyncStreamReader.NativeMethodInfoPtr_FlushMessageQueue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665270);
			AsyncStreamReader.NativeMethodInfoPtr_WaitUtilEOF_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncStreamReader>.NativeClassPtr, 100665271);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0000257C File Offset: 0x0000077C
		public AsyncStreamReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00051384 File Offset: 0x0004F584
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x000513A2 File Offset: 0x0004F5A2
		public unsafe static int DefaultBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AsyncStreamReader.NativeFieldInfoPtr_DefaultBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncStreamReader.NativeFieldInfoPtr_DefaultBufferSize, (void*)(&value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x000513B4 File Offset: 0x0004F5B4
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x000513D2 File Offset: 0x0004F5D2
		public unsafe static int MinBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AsyncStreamReader.NativeFieldInfoPtr_MinBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AsyncStreamReader.NativeFieldInfoPtr_MinBufferSize, (void*)(&value));
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x000513E4 File Offset: 0x0004F5E4
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x00051418 File Offset: 0x0004F618
		public unsafe Stream stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x00051440 File Offset: 0x0004F640
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x00051474 File Offset: 0x0004F674
		public unsafe Encoding encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0005149C File Offset: 0x0004F69C
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x000514D0 File Offset: 0x0004F6D0
		public unsafe Decoder decoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_decoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x000514F8 File Offset: 0x0004F6F8
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0005152C File Offset: 0x0004F72C
		public unsafe Il2CppStructArray<byte> byteBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_byteBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_byteBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00051554 File Offset: 0x0004F754
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x00051588 File Offset: 0x0004F788
		public unsafe Il2CppStructArray<char> charBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_charBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x000515B0 File Offset: 0x0004F7B0
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x000515D8 File Offset: 0x0004F7D8
		public unsafe int _maxCharsPerBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr__maxCharsPerBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr__maxCharsPerBuffer)) = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x000515FC File Offset: 0x0004F7FC
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x00051630 File Offset: 0x0004F830
		public unsafe Process process
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_process);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Process>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_process), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00051658 File Offset: 0x0004F858
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x0005168C File Offset: 0x0004F88C
		public unsafe UserCallBack userCallBack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_userCallBack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserCallBack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_userCallBack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x000516B4 File Offset: 0x0004F8B4
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x000516DC File Offset: 0x0004F8DC
		public unsafe bool cancelOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_cancelOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_cancelOperation)) = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x00051700 File Offset: 0x0004F900
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x00051734 File Offset: 0x0004F934
		public unsafe ManualResetEvent eofEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_eofEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_eofEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0005175C File Offset: 0x0004F95C
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x00051790 File Offset: 0x0004F990
		public unsafe Queue messageQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_messageQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_messageQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x000517B8 File Offset: 0x0004F9B8
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x000517EC File Offset: 0x0004F9EC
		public unsafe StringBuilder sb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_sb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_sb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x00051814 File Offset: 0x0004FA14
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0005183C File Offset: 0x0004FA3C
		public unsafe bool bLastCarriageReturn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_bLastCarriageReturn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_bLastCarriageReturn)) = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x00051860 File Offset: 0x0004FA60
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x00051888 File Offset: 0x0004FA88
		public unsafe int currentLinePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_currentLinePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_currentLinePos)) = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x000518AC File Offset: 0x0004FAAC
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x000518E0 File Offset: 0x0004FAE0
		public unsafe Object syncObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_syncObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_syncObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x00051908 File Offset: 0x0004FB08
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0005193C File Offset: 0x0004FB3C
		public unsafe IAsyncResult asyncReadResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_asyncReadResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncStreamReader.NativeFieldInfoPtr_asyncReadResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeFieldInfoPtr_DefaultBufferSize;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeFieldInfoPtr_MinBufferSize;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeFieldInfoPtr_stream;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeFieldInfoPtr_encoding;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeFieldInfoPtr_decoder;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeFieldInfoPtr_byteBuffer;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeFieldInfoPtr_charBuffer;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeFieldInfoPtr__maxCharsPerBuffer;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeFieldInfoPtr_process;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeFieldInfoPtr_userCallBack;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeFieldInfoPtr_cancelOperation;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeFieldInfoPtr_eofEvent;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeFieldInfoPtr_messageQueue;

		// Token: 0x04000C3F RID: 3135
		private static readonly IntPtr NativeFieldInfoPtr_sb;

		// Token: 0x04000C40 RID: 3136
		private static readonly IntPtr NativeFieldInfoPtr_bLastCarriageReturn;

		// Token: 0x04000C41 RID: 3137
		private static readonly IntPtr NativeFieldInfoPtr_currentLinePos;

		// Token: 0x04000C42 RID: 3138
		private static readonly IntPtr NativeFieldInfoPtr_syncObject;

		// Token: 0x04000C43 RID: 3139
		private static readonly IntPtr NativeFieldInfoPtr_asyncReadResult;

		// Token: 0x04000C44 RID: 3140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_0;

		// Token: 0x04000C45 RID: 3141
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Process_Stream_UserCallBack_Encoding_Int32_0;

		// Token: 0x04000C46 RID: 3142
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Process_Stream_UserCallBack_Encoding_Int32_0;

		// Token: 0x04000C47 RID: 3143
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeMethodInfoPtr_BeginReadLine_Internal_Void_0;

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeMethodInfoPtr_CancelOperation_Internal_Void_0;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeMethodInfoPtr_ReadBuffer_Private_Void_IAsyncResult_0;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeMethodInfoPtr_GetLinesFromStringBuilder_Private_Void_0;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeMethodInfoPtr_FlushMessageQueue_Private_Void_0;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeMethodInfoPtr_WaitUtilEOF_Internal_Void_0;
	}
}
