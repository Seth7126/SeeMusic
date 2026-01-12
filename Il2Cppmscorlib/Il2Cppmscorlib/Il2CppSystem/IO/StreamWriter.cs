using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Text;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.IO
{
	// Token: 0x0200076F RID: 1903
	[Serializable]
	public class StreamWriter : TextWriter
	{
		// Token: 0x06005D64 RID: 23908 RVA: 0x001FCB34 File Offset: 0x001FAD34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368149, XrefRangeEnd = 1368151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAsyncTaskInProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D65 RID: 23909 RVA: 0x001FCB78 File Offset: 0x001FAD78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368158, RefRangeEnd = 1368159, XrefRangeStart = 1368151, XrefRangeEnd = 1368158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAsyncIOInProgress()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06005D66 RID: 23910 RVA: 0x001FCBAC File Offset: 0x001FADAC
		public unsafe static Encoding UTF8NoBOM
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368159, XrefRangeEnd = 1368163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_get_UTF8NoBOM_Private_Static_get_Encoding_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06005D67 RID: 23911 RVA: 0x001FCBF4 File Offset: 0x001FADF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368163, XrefRangeEnd = 1368175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D68 RID: 23912 RVA: 0x001FCC40 File Offset: 0x001FAE40
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1368183, RefRangeEnd = 1368192, XrefRangeStart = 1368175, XrefRangeEnd = 1368183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D69 RID: 23913 RVA: 0x001FCCA4 File Offset: 0x001FAEA4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1368193, RefRangeEnd = 1368198, XrefRangeStart = 1368192, XrefRangeEnd = 1368193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(Stream stream, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6A RID: 23914 RVA: 0x001FCD20 File Offset: 0x001FAF20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1368233, RefRangeEnd = 1368237, XrefRangeStart = 1368198, XrefRangeEnd = 1368233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x001FCDC0 File Offset: 0x001FAFC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368245, RefRangeEnd = 1368246, XrefRangeStart = 1368237, XrefRangeEnd = 1368245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x001FCE24 File Offset: 0x001FB024
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1368254, RefRangeEnd = 1368257, XrefRangeStart = 1368246, XrefRangeEnd = 1368254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(string path, bool append)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x001FCE9C File Offset: 0x001FB09C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368258, RefRangeEnd = 1368259, XrefRangeStart = 1368257, XrefRangeEnd = 1368258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(string path, bool append, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x001FCF2C File Offset: 0x001FB12C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1368314, RefRangeEnd = 1368322, XrefRangeStart = 1368259, XrefRangeEnd = 1368314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter(string path, bool append, Encoding encoding, int bufferSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x001FCFCC File Offset: 0x001FB1CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1368333, RefRangeEnd = 1368335, XrefRangeStart = 1368322, XrefRangeEnd = 1368333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(streamArg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encodingArg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldLeaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x001FD064 File Offset: 0x001FB264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368335, XrefRangeEnd = 1368339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x001FD0B4 File Offset: 0x001FB2B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368339, XrefRangeEnd = 1368345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x001FD114 File Offset: 0x001FB314
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368352, RefRangeEnd = 1368353, XrefRangeStart = 1368345, XrefRangeEnd = 1368352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D73 RID: 23923 RVA: 0x001FD164 File Offset: 0x001FB364
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1368354, RefRangeEnd = 1368362, XrefRangeStart = 1368353, XrefRangeEnd = 1368354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Flush(bool flushStream, bool flushEncoder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flushStream;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flushEncoder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_Flush_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170017B6 RID: 6070
		// (set) Token: 0x06005D74 RID: 23924 RVA: 0x001FD1CC File Offset: 0x001FB3CC
		public unsafe virtual bool AutoFlush
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368362, XrefRangeEnd = 1368365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_set_AutoFlush_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06005D75 RID: 23925 RVA: 0x001FD22C File Offset: 0x001FB42C
		public unsafe virtual Stream BaseStream
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x06005D76 RID: 23926 RVA: 0x001FD290 File Offset: 0x001FB490
		public unsafe bool LeaveOpen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x06005D77 RID: 23927 RVA: 0x001FD2E0 File Offset: 0x001FB4E0
		public unsafe override Encoding Encoding
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x001FD344 File Offset: 0x001FB544
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1368369, RefRangeEnd = 1368371, XrefRangeStart = 1368365, XrefRangeEnd = 1368369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(char value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x001FD3A4 File Offset: 0x001FB5A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1368375, RefRangeEnd = 1368376, XrefRangeStart = 1368371, XrefRangeEnd = 1368375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(Il2CppStructArray<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x001FD408 File Offset: 0x001FB608
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1368383, RefRangeEnd = 1368388, XrefRangeStart = 1368376, XrefRangeEnd = 1368383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(Il2CppStructArray<char> buffer, int index, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x001FD494 File Offset: 0x001FB694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368388, XrefRangeEnd = 1368404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSpan(ReadOnlySpan<char> buffer, bool appendNewLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendNewLine;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_WriteSpan_Private_Void_ReadOnlySpan_1_Char_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x001FD508 File Offset: 0x001FB708
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1368408, RefRangeEnd = 1368411, XrefRangeStart = 1368404, XrefRangeEnd = 1368408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x001FD56C File Offset: 0x001FB76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368411, XrefRangeEnd = 1368417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteLine(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005D7E RID: 23934 RVA: 0x001FD5D0 File Offset: 0x001FB7D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368417, XrefRangeEnd = 1368433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task WriteAsync(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x001FD648 File Offset: 0x001FB848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368433, XrefRangeEnd = 1368446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task WriteAsyncInternal(StreamWriter _this, string value, Il2CppStructArray<char> charBuffer, int charPos, int charLen, Il2CppStructArray<char> coreNewLine, bool autoFlush, bool appendNewLine)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_this);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charPos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charLen;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(coreNewLine);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoFlush;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref appendNewLine;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_WriteAsyncInternal_Private_Static_Task_StreamWriter_String_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x170017BA RID: 6074
		// (set) Token: 0x06005D80 RID: 23936 RVA: 0x001FD73C File Offset: 0x001FB93C
		public unsafe int CharPos_Prop
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_set_CharPos_Prop_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170017BB RID: 6075
		// (set) Token: 0x06005D81 RID: 23937 RVA: 0x001FD790 File Offset: 0x001FB990
		public unsafe bool HaveWrittenPreamble_Prop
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_set_HaveWrittenPreamble_Prop_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005D82 RID: 23938 RVA: 0x001FD7E4 File Offset: 0x001FB9E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1368455, RefRangeEnd = 1368458, XrefRangeStart = 1368446, XrefRangeEnd = 1368455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task FlushAsyncInternal(bool flushStream, bool flushEncoder, Il2CppStructArray<char> sCharBuffer, int sCharPos, CancellationToken cancellationToken = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flushStream;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flushEncoder;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sCharBuffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sCharPos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005D83 RID: 23939 RVA: 0x001FD8A8 File Offset: 0x001FBAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368458, XrefRangeEnd = 1368474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task FlushAsyncInternal(StreamWriter _this, bool flushStream, bool flushEncoder, Il2CppStructArray<char> charBuffer, int charPos, bool haveWrittenPreamble, Encoding encoding, Encoder encoder, Il2CppStructArray<byte> byteBuffer, Stream stream, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_this);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flushStream;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flushEncoder;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(charBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref charPos;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref haveWrittenPreamble;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoder);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byteBuffer);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter.NativeMethodInfoPtr_FlushAsyncInternal_Private_Static_Task_StreamWriter_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_Boolean_Encoding_Encoder_Il2CppStructArray_1_Byte_Stream_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06005D84 RID: 23940 RVA: 0x001FD9EC File Offset: 0x001FBBEC
		// Note: this type is marked as 'beforefieldinit'.
		static StreamWriter()
		{
			Il2CppClassPointerStore<StreamWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "StreamWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr);
			StreamWriter.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "Null");
			StreamWriter.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_stream");
			StreamWriter.NativeFieldInfoPtr__encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_encoding");
			StreamWriter.NativeFieldInfoPtr__encoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_encoder");
			StreamWriter.NativeFieldInfoPtr__byteBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_byteBuffer");
			StreamWriter.NativeFieldInfoPtr__charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_charBuffer");
			StreamWriter.NativeFieldInfoPtr__charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_charPos");
			StreamWriter.NativeFieldInfoPtr__charLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_charLen");
			StreamWriter.NativeFieldInfoPtr__autoFlush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_autoFlush");
			StreamWriter.NativeFieldInfoPtr__haveWrittenPreamble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_haveWrittenPreamble");
			StreamWriter.NativeFieldInfoPtr__closable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_closable");
			StreamWriter.NativeFieldInfoPtr__asyncWriteTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "_asyncWriteTask");
			StreamWriter.NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675837);
			StreamWriter.NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675838);
			StreamWriter.NativeMethodInfoPtr_get_UTF8NoBOM_Private_Static_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675839);
			StreamWriter.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675840);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675841);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675842);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675843);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675844);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675845);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675846);
			StreamWriter.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675847);
			StreamWriter.NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675848);
			StreamWriter.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675849);
			StreamWriter.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675850);
			StreamWriter.NativeMethodInfoPtr_Flush_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675851);
			StreamWriter.NativeMethodInfoPtr_Flush_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675852);
			StreamWriter.NativeMethodInfoPtr_set_AutoFlush_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675853);
			StreamWriter.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675854);
			StreamWriter.NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675855);
			StreamWriter.NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675856);
			StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675857);
			StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675858);
			StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675859);
			StreamWriter.NativeMethodInfoPtr_WriteSpan_Private_Void_ReadOnlySpan_1_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675860);
			StreamWriter.NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675861);
			StreamWriter.NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675862);
			StreamWriter.NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675863);
			StreamWriter.NativeMethodInfoPtr_WriteAsyncInternal_Private_Static_Task_StreamWriter_String_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675864);
			StreamWriter.NativeMethodInfoPtr_set_CharPos_Prop_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675865);
			StreamWriter.NativeMethodInfoPtr_set_HaveWrittenPreamble_Prop_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675866);
			StreamWriter.NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675867);
			StreamWriter.NativeMethodInfoPtr_FlushAsyncInternal_Private_Static_Task_StreamWriter_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_Boolean_Encoding_Encoder_Il2CppStructArray_1_Byte_Stream_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, 100675868);
		}

		// Token: 0x06005D85 RID: 23941 RVA: 0x001FDD8C File Offset: 0x001FBF8C
		public StreamWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06005D86 RID: 23942 RVA: 0x001FDD98 File Offset: 0x001FBF98
		// (set) Token: 0x06005D87 RID: 23943 RVA: 0x001FDDC3 File Offset: 0x001FBFC3
		public new unsafe static StreamWriter Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StreamWriter.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StreamWriter.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06005D88 RID: 23944 RVA: 0x001FDDD8 File Offset: 0x001FBFD8
		// (set) Token: 0x06005D89 RID: 23945 RVA: 0x001FDE0C File Offset: 0x001FC00C
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06005D8A RID: 23946 RVA: 0x001FDE34 File Offset: 0x001FC034
		// (set) Token: 0x06005D8B RID: 23947 RVA: 0x001FDE68 File Offset: 0x001FC068
		public unsafe Encoding _encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x06005D8C RID: 23948 RVA: 0x001FDE90 File Offset: 0x001FC090
		// (set) Token: 0x06005D8D RID: 23949 RVA: 0x001FDEC4 File Offset: 0x001FC0C4
		public unsafe Encoder _encoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__encoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__encoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x06005D8E RID: 23950 RVA: 0x001FDEEC File Offset: 0x001FC0EC
		// (set) Token: 0x06005D8F RID: 23951 RVA: 0x001FDF20 File Offset: 0x001FC120
		public unsafe Il2CppStructArray<byte> _byteBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__byteBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__byteBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06005D90 RID: 23952 RVA: 0x001FDF48 File Offset: 0x001FC148
		// (set) Token: 0x06005D91 RID: 23953 RVA: 0x001FDF7C File Offset: 0x001FC17C
		public unsafe Il2CppStructArray<char> _charBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06005D92 RID: 23954 RVA: 0x001FDFA4 File Offset: 0x001FC1A4
		// (set) Token: 0x06005D93 RID: 23955 RVA: 0x001FDFCC File Offset: 0x001FC1CC
		public unsafe int _charPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charPos)) = value;
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x06005D94 RID: 23956 RVA: 0x001FDFF0 File Offset: 0x001FC1F0
		// (set) Token: 0x06005D95 RID: 23957 RVA: 0x001FE018 File Offset: 0x001FC218
		public unsafe int _charLen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charLen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__charLen)) = value;
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06005D96 RID: 23958 RVA: 0x001FE03C File Offset: 0x001FC23C
		// (set) Token: 0x06005D97 RID: 23959 RVA: 0x001FE064 File Offset: 0x001FC264
		public unsafe bool _autoFlush
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__autoFlush);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__autoFlush)) = value;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06005D98 RID: 23960 RVA: 0x001FE088 File Offset: 0x001FC288
		// (set) Token: 0x06005D99 RID: 23961 RVA: 0x001FE0B0 File Offset: 0x001FC2B0
		public unsafe bool _haveWrittenPreamble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__haveWrittenPreamble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__haveWrittenPreamble)) = value;
			}
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x06005D9A RID: 23962 RVA: 0x001FE0D4 File Offset: 0x001FC2D4
		// (set) Token: 0x06005D9B RID: 23963 RVA: 0x001FE0FC File Offset: 0x001FC2FC
		public unsafe bool _closable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__closable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__closable)) = value;
			}
		}

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x06005D9C RID: 23964 RVA: 0x001FE120 File Offset: 0x001FC320
		// (set) Token: 0x06005D9D RID: 23965 RVA: 0x001FE154 File Offset: 0x001FC354
		public unsafe Task _asyncWriteTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__asyncWriteTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter.NativeFieldInfoPtr__asyncWriteTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004DF7 RID: 19959
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04004DF8 RID: 19960
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x04004DF9 RID: 19961
		private static readonly IntPtr NativeFieldInfoPtr__encoding;

		// Token: 0x04004DFA RID: 19962
		private static readonly IntPtr NativeFieldInfoPtr__encoder;

		// Token: 0x04004DFB RID: 19963
		private static readonly IntPtr NativeFieldInfoPtr__byteBuffer;

		// Token: 0x04004DFC RID: 19964
		private static readonly IntPtr NativeFieldInfoPtr__charBuffer;

		// Token: 0x04004DFD RID: 19965
		private static readonly IntPtr NativeFieldInfoPtr__charPos;

		// Token: 0x04004DFE RID: 19966
		private static readonly IntPtr NativeFieldInfoPtr__charLen;

		// Token: 0x04004DFF RID: 19967
		private static readonly IntPtr NativeFieldInfoPtr__autoFlush;

		// Token: 0x04004E00 RID: 19968
		private static readonly IntPtr NativeFieldInfoPtr__haveWrittenPreamble;

		// Token: 0x04004E01 RID: 19969
		private static readonly IntPtr NativeFieldInfoPtr__closable;

		// Token: 0x04004E02 RID: 19970
		private static readonly IntPtr NativeFieldInfoPtr__asyncWriteTask;

		// Token: 0x04004E03 RID: 19971
		private static readonly IntPtr NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0;

		// Token: 0x04004E04 RID: 19972
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0;

		// Token: 0x04004E05 RID: 19973
		private static readonly IntPtr NativeMethodInfoPtr_get_UTF8NoBOM_Private_Static_get_Encoding_0;

		// Token: 0x04004E06 RID: 19974
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04004E07 RID: 19975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04004E08 RID: 19976
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0;

		// Token: 0x04004E09 RID: 19977
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Int32_Boolean_0;

		// Token: 0x04004E0A RID: 19978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004E0B RID: 19979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04004E0C RID: 19980
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_0;

		// Token: 0x04004E0D RID: 19981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_Encoding_Int32_0;

		// Token: 0x04004E0E RID: 19982
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Int32_Boolean_0;

		// Token: 0x04004E0F RID: 19983
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x04004E10 RID: 19984
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04004E11 RID: 19985
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Virtual_Void_0;

		// Token: 0x04004E12 RID: 19986
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Private_Void_Boolean_Boolean_0;

		// Token: 0x04004E13 RID: 19987
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoFlush_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04004E14 RID: 19988
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0;

		// Token: 0x04004E15 RID: 19989
		private static readonly IntPtr NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0;

		// Token: 0x04004E16 RID: 19990
		private static readonly IntPtr NativeMethodInfoPtr_get_Encoding_Public_Virtual_get_Encoding_0;

		// Token: 0x04004E17 RID: 19991
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Char_0;

		// Token: 0x04004E18 RID: 19992
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x04004E19 RID: 19993
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04004E1A RID: 19994
		private static readonly IntPtr NativeMethodInfoPtr_WriteSpan_Private_Void_ReadOnlySpan_1_Char_Boolean_0;

		// Token: 0x04004E1B RID: 19995
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_String_0;

		// Token: 0x04004E1C RID: 19996
		private static readonly IntPtr NativeMethodInfoPtr_WriteLine_Public_Virtual_Void_String_0;

		// Token: 0x04004E1D RID: 19997
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsync_Public_Virtual_Task_String_0;

		// Token: 0x04004E1E RID: 19998
		private static readonly IntPtr NativeMethodInfoPtr_WriteAsyncInternal_Private_Static_Task_StreamWriter_String_Il2CppStructArray_1_Char_Int32_Int32_Il2CppStructArray_1_Char_Boolean_Boolean_0;

		// Token: 0x04004E1F RID: 19999
		private static readonly IntPtr NativeMethodInfoPtr_set_CharPos_Prop_Private_set_Void_Int32_0;

		// Token: 0x04004E20 RID: 20000
		private static readonly IntPtr NativeMethodInfoPtr_set_HaveWrittenPreamble_Prop_Private_set_Void_Boolean_0;

		// Token: 0x04004E21 RID: 20001
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsyncInternal_Private_Task_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_CancellationToken_0;

		// Token: 0x04004E22 RID: 20002
		private static readonly IntPtr NativeMethodInfoPtr_FlushAsyncInternal_Private_Static_Task_StreamWriter_Boolean_Boolean_Il2CppStructArray_1_Char_Int32_Boolean_Encoding_Encoder_Il2CppStructArray_1_Byte_Stream_CancellationToken_0;

		// Token: 0x02000770 RID: 1904
		[ObfuscatedName("System.IO.StreamWriter/<WriteAsyncInternal>d__59")]
		public sealed class _WriteAsyncInternal_d__59 : ValueType
		{
			// Token: 0x06005D9E RID: 23966 RVA: 0x001FE17C File Offset: 0x001FC37C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368066, XrefRangeEnd = 1368101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter._WriteAsyncInternal_d__59.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005D9F RID: 23967 RVA: 0x001FE1C4 File Offset: 0x001FC3C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368101, XrefRangeEnd = 1368105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter._WriteAsyncInternal_d__59.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005DA0 RID: 23968 RVA: 0x001FE224 File Offset: 0x001FC424
			// Note: this type is marked as 'beforefieldinit'.
			static _WriteAsyncInternal_d__59()
			{
				Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "<WriteAsyncInternal>d__59");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr);
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<>1__state");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<>t__builder");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "value");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "charPos");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "charLen");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "_this");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "charBuffer");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_appendNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "appendNewLine");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_coreNewLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "coreNewLine");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_autoFlush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "autoFlush");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__count_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<count>5__2");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__index_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<index>5__3");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<>u__1");
				StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__i_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, "<i>5__4");
				StreamWriter._WriteAsyncInternal_d__59.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, 100675870);
				StreamWriter._WriteAsyncInternal_d__59.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr, 100675871);
			}

			// Token: 0x06005DA1 RID: 23969 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _WriteAsyncInternal_d__59(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005DA2 RID: 23970 RVA: 0x001FE38F File Offset: 0x001FC58F
			public _WriteAsyncInternal_d__59()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter._WriteAsyncInternal_d__59>.NativeClassPtr))
			{
			}

			// Token: 0x170017BC RID: 6076
			// (get) Token: 0x06005DA3 RID: 23971 RVA: 0x001FE3A4 File Offset: 0x001FC5A4
			// (set) Token: 0x06005DA4 RID: 23972 RVA: 0x001FE3CC File Offset: 0x001FC5CC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170017BD RID: 6077
			// (get) Token: 0x06005DA5 RID: 23973 RVA: 0x001FE3F0 File Offset: 0x001FC5F0
			// (set) Token: 0x06005DA6 RID: 23974 RVA: 0x001FE422 File Offset: 0x001FC622
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017BE RID: 6078
			// (get) Token: 0x06005DA7 RID: 23975 RVA: 0x001FE458 File Offset: 0x001FC658
			// (set) Token: 0x06005DA8 RID: 23976 RVA: 0x001FE481 File Offset: 0x001FC681
			public unsafe string value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_value);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_value), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170017BF RID: 6079
			// (get) Token: 0x06005DA9 RID: 23977 RVA: 0x001FE4A8 File Offset: 0x001FC6A8
			// (set) Token: 0x06005DAA RID: 23978 RVA: 0x001FE4D0 File Offset: 0x001FC6D0
			public unsafe int charPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charPos)) = value;
				}
			}

			// Token: 0x170017C0 RID: 6080
			// (get) Token: 0x06005DAB RID: 23979 RVA: 0x001FE4F4 File Offset: 0x001FC6F4
			// (set) Token: 0x06005DAC RID: 23980 RVA: 0x001FE51C File Offset: 0x001FC71C
			public unsafe int charLen
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charLen);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charLen)) = value;
				}
			}

			// Token: 0x170017C1 RID: 6081
			// (get) Token: 0x06005DAD RID: 23981 RVA: 0x001FE540 File Offset: 0x001FC740
			// (set) Token: 0x06005DAE RID: 23982 RVA: 0x001FE574 File Offset: 0x001FC774
			public unsafe StreamWriter _this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017C2 RID: 6082
			// (get) Token: 0x06005DAF RID: 23983 RVA: 0x001FE59C File Offset: 0x001FC79C
			// (set) Token: 0x06005DB0 RID: 23984 RVA: 0x001FE5D0 File Offset: 0x001FC7D0
			public unsafe Il2CppStructArray<char> charBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017C3 RID: 6083
			// (get) Token: 0x06005DB1 RID: 23985 RVA: 0x001FE5F8 File Offset: 0x001FC7F8
			// (set) Token: 0x06005DB2 RID: 23986 RVA: 0x001FE620 File Offset: 0x001FC820
			public unsafe bool appendNewLine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_appendNewLine);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_appendNewLine)) = value;
				}
			}

			// Token: 0x170017C4 RID: 6084
			// (get) Token: 0x06005DB3 RID: 23987 RVA: 0x001FE644 File Offset: 0x001FC844
			// (set) Token: 0x06005DB4 RID: 23988 RVA: 0x001FE678 File Offset: 0x001FC878
			public unsafe Il2CppStructArray<char> coreNewLine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_coreNewLine);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_coreNewLine), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017C5 RID: 6085
			// (get) Token: 0x06005DB5 RID: 23989 RVA: 0x001FE6A0 File Offset: 0x001FC8A0
			// (set) Token: 0x06005DB6 RID: 23990 RVA: 0x001FE6C8 File Offset: 0x001FC8C8
			public unsafe bool autoFlush
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_autoFlush);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr_autoFlush)) = value;
				}
			}

			// Token: 0x170017C6 RID: 6086
			// (get) Token: 0x06005DB7 RID: 23991 RVA: 0x001FE6EC File Offset: 0x001FC8EC
			// (set) Token: 0x06005DB8 RID: 23992 RVA: 0x001FE714 File Offset: 0x001FC914
			public unsafe int _count_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__count_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__count_5__2)) = value;
				}
			}

			// Token: 0x170017C7 RID: 6087
			// (get) Token: 0x06005DB9 RID: 23993 RVA: 0x001FE738 File Offset: 0x001FC938
			// (set) Token: 0x06005DBA RID: 23994 RVA: 0x001FE760 File Offset: 0x001FC960
			public unsafe int _index_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__index_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__index_5__3)) = value;
				}
			}

			// Token: 0x170017C8 RID: 6088
			// (get) Token: 0x06005DBB RID: 23995 RVA: 0x001FE784 File Offset: 0x001FC984
			// (set) Token: 0x06005DBC RID: 23996 RVA: 0x001FE7B6 File Offset: 0x001FC9B6
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017C9 RID: 6089
			// (get) Token: 0x06005DBD RID: 23997 RVA: 0x001FE7EC File Offset: 0x001FC9EC
			// (set) Token: 0x06005DBE RID: 23998 RVA: 0x001FE814 File Offset: 0x001FCA14
			public unsafe int _i_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__i_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._WriteAsyncInternal_d__59.NativeFieldInfoPtr__i_5__4)) = value;
				}
			}

			// Token: 0x04004E23 RID: 20003
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004E24 RID: 20004
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004E25 RID: 20005
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x04004E26 RID: 20006
			private static readonly IntPtr NativeFieldInfoPtr_charPos;

			// Token: 0x04004E27 RID: 20007
			private static readonly IntPtr NativeFieldInfoPtr_charLen;

			// Token: 0x04004E28 RID: 20008
			private static readonly IntPtr NativeFieldInfoPtr__this;

			// Token: 0x04004E29 RID: 20009
			private static readonly IntPtr NativeFieldInfoPtr_charBuffer;

			// Token: 0x04004E2A RID: 20010
			private static readonly IntPtr NativeFieldInfoPtr_appendNewLine;

			// Token: 0x04004E2B RID: 20011
			private static readonly IntPtr NativeFieldInfoPtr_coreNewLine;

			// Token: 0x04004E2C RID: 20012
			private static readonly IntPtr NativeFieldInfoPtr_autoFlush;

			// Token: 0x04004E2D RID: 20013
			private static readonly IntPtr NativeFieldInfoPtr__count_5__2;

			// Token: 0x04004E2E RID: 20014
			private static readonly IntPtr NativeFieldInfoPtr__index_5__3;

			// Token: 0x04004E2F RID: 20015
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004E30 RID: 20016
			private static readonly IntPtr NativeFieldInfoPtr__i_5__4;

			// Token: 0x04004E31 RID: 20017
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004E32 RID: 20018
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000771 RID: 1905
		[ObfuscatedName("System.IO.StreamWriter/<FlushAsyncInternal>d__74")]
		public sealed class _FlushAsyncInternal_d__74 : ValueType
		{
			// Token: 0x06005DBF RID: 23999 RVA: 0x001FE838 File Offset: 0x001FCA38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368105, XrefRangeEnd = 1368145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter._FlushAsyncInternal_d__74.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005DC0 RID: 24000 RVA: 0x001FE880 File Offset: 0x001FCA80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368145, XrefRangeEnd = 1368149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamWriter._FlushAsyncInternal_d__74.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005DC1 RID: 24001 RVA: 0x001FE8E0 File Offset: 0x001FCAE0
			// Note: this type is marked as 'beforefieldinit'.
			static _FlushAsyncInternal_d__74()
			{
				Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamWriter>.NativeClassPtr, "<FlushAsyncInternal>d__74");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr);
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "<>1__state");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "<>t__builder");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_haveWrittenPreamble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "haveWrittenPreamble");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "_this");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "encoding");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "stream");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "cancellationToken");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "encoder");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "charBuffer");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "charPos");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_byteBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "byteBuffer");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushEncoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "flushEncoder");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "flushStream");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "<>u__1");
				StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, "<>u__2");
				StreamWriter._FlushAsyncInternal_d__74.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, 100675872);
				StreamWriter._FlushAsyncInternal_d__74.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr, 100675873);
			}

			// Token: 0x06005DC2 RID: 24002 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _FlushAsyncInternal_d__74(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005DC3 RID: 24003 RVA: 0x001FEA5F File Offset: 0x001FCC5F
			public _FlushAsyncInternal_d__74()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamWriter._FlushAsyncInternal_d__74>.NativeClassPtr))
			{
			}

			// Token: 0x170017CA RID: 6090
			// (get) Token: 0x06005DC4 RID: 24004 RVA: 0x001FEA74 File Offset: 0x001FCC74
			// (set) Token: 0x06005DC5 RID: 24005 RVA: 0x001FEA9C File Offset: 0x001FCC9C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170017CB RID: 6091
			// (get) Token: 0x06005DC6 RID: 24006 RVA: 0x001FEAC0 File Offset: 0x001FCCC0
			// (set) Token: 0x06005DC7 RID: 24007 RVA: 0x001FEAF2 File Offset: 0x001FCCF2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017CC RID: 6092
			// (get) Token: 0x06005DC8 RID: 24008 RVA: 0x001FEB28 File Offset: 0x001FCD28
			// (set) Token: 0x06005DC9 RID: 24009 RVA: 0x001FEB50 File Offset: 0x001FCD50
			public unsafe bool haveWrittenPreamble
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_haveWrittenPreamble);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_haveWrittenPreamble)) = value;
				}
			}

			// Token: 0x170017CD RID: 6093
			// (get) Token: 0x06005DCA RID: 24010 RVA: 0x001FEB74 File Offset: 0x001FCD74
			// (set) Token: 0x06005DCB RID: 24011 RVA: 0x001FEBA8 File Offset: 0x001FCDA8
			public unsafe StreamWriter _this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017CE RID: 6094
			// (get) Token: 0x06005DCC RID: 24012 RVA: 0x001FEBD0 File Offset: 0x001FCDD0
			// (set) Token: 0x06005DCD RID: 24013 RVA: 0x001FEC04 File Offset: 0x001FCE04
			public unsafe Encoding encoding
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoding);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017CF RID: 6095
			// (get) Token: 0x06005DCE RID: 24014 RVA: 0x001FEC2C File Offset: 0x001FCE2C
			// (set) Token: 0x06005DCF RID: 24015 RVA: 0x001FEC60 File Offset: 0x001FCE60
			public unsafe Stream stream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_stream);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017D0 RID: 6096
			// (get) Token: 0x06005DD0 RID: 24016 RVA: 0x001FEC88 File Offset: 0x001FCE88
			// (set) Token: 0x06005DD1 RID: 24017 RVA: 0x001FECBA File Offset: 0x001FCEBA
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017D1 RID: 6097
			// (get) Token: 0x06005DD2 RID: 24018 RVA: 0x001FECF0 File Offset: 0x001FCEF0
			// (set) Token: 0x06005DD3 RID: 24019 RVA: 0x001FED24 File Offset: 0x001FCF24
			public unsafe Encoder encoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_encoder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017D2 RID: 6098
			// (get) Token: 0x06005DD4 RID: 24020 RVA: 0x001FED4C File Offset: 0x001FCF4C
			// (set) Token: 0x06005DD5 RID: 24021 RVA: 0x001FED80 File Offset: 0x001FCF80
			public unsafe Il2CppStructArray<char> charBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017D3 RID: 6099
			// (get) Token: 0x06005DD6 RID: 24022 RVA: 0x001FEDA8 File Offset: 0x001FCFA8
			// (set) Token: 0x06005DD7 RID: 24023 RVA: 0x001FEDD0 File Offset: 0x001FCFD0
			public unsafe int charPos
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charPos);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_charPos)) = value;
				}
			}

			// Token: 0x170017D4 RID: 6100
			// (get) Token: 0x06005DD8 RID: 24024 RVA: 0x001FEDF4 File Offset: 0x001FCFF4
			// (set) Token: 0x06005DD9 RID: 24025 RVA: 0x001FEE28 File Offset: 0x001FD028
			public unsafe Il2CppStructArray<byte> byteBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_byteBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_byteBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017D5 RID: 6101
			// (get) Token: 0x06005DDA RID: 24026 RVA: 0x001FEE50 File Offset: 0x001FD050
			// (set) Token: 0x06005DDB RID: 24027 RVA: 0x001FEE78 File Offset: 0x001FD078
			public unsafe bool flushEncoder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushEncoder);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushEncoder)) = value;
				}
			}

			// Token: 0x170017D6 RID: 6102
			// (get) Token: 0x06005DDC RID: 24028 RVA: 0x001FEE9C File Offset: 0x001FD09C
			// (set) Token: 0x06005DDD RID: 24029 RVA: 0x001FEEC4 File Offset: 0x001FD0C4
			public unsafe bool flushStream
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushStream);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr_flushStream)) = value;
				}
			}

			// Token: 0x170017D7 RID: 6103
			// (get) Token: 0x06005DDE RID: 24030 RVA: 0x001FEEE8 File Offset: 0x001FD0E8
			// (set) Token: 0x06005DDF RID: 24031 RVA: 0x001FEF1A File Offset: 0x001FD11A
			public ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__1);
					return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017D8 RID: 6104
			// (get) Token: 0x06005DE0 RID: 24032 RVA: 0x001FEF50 File Offset: 0x001FD150
			// (set) Token: 0x06005DE1 RID: 24033 RVA: 0x001FEF82 File Offset: 0x001FD182
			public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamWriter._FlushAsyncInternal_d__74.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004E33 RID: 20019
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004E34 RID: 20020
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004E35 RID: 20021
			private static readonly IntPtr NativeFieldInfoPtr_haveWrittenPreamble;

			// Token: 0x04004E36 RID: 20022
			private static readonly IntPtr NativeFieldInfoPtr__this;

			// Token: 0x04004E37 RID: 20023
			private static readonly IntPtr NativeFieldInfoPtr_encoding;

			// Token: 0x04004E38 RID: 20024
			private static readonly IntPtr NativeFieldInfoPtr_stream;

			// Token: 0x04004E39 RID: 20025
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004E3A RID: 20026
			private static readonly IntPtr NativeFieldInfoPtr_encoder;

			// Token: 0x04004E3B RID: 20027
			private static readonly IntPtr NativeFieldInfoPtr_charBuffer;

			// Token: 0x04004E3C RID: 20028
			private static readonly IntPtr NativeFieldInfoPtr_charPos;

			// Token: 0x04004E3D RID: 20029
			private static readonly IntPtr NativeFieldInfoPtr_byteBuffer;

			// Token: 0x04004E3E RID: 20030
			private static readonly IntPtr NativeFieldInfoPtr_flushEncoder;

			// Token: 0x04004E3F RID: 20031
			private static readonly IntPtr NativeFieldInfoPtr_flushStream;

			// Token: 0x04004E40 RID: 20032
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004E41 RID: 20033
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004E42 RID: 20034
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004E43 RID: 20035
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
