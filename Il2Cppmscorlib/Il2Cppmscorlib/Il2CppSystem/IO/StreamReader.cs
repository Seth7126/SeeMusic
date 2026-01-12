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
	// Token: 0x02000769 RID: 1897
	[Serializable]
	public class StreamReader : TextReader
	{
		// Token: 0x06005CBE RID: 23742 RVA: 0x001F9B00 File Offset: 0x001F7D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367624, XrefRangeEnd = 1367626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAsyncTaskInProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CBF RID: 23743 RVA: 0x001F9B44 File Offset: 0x001F7D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367661, RefRangeEnd = 1367662, XrefRangeStart = 1367626, XrefRangeEnd = 1367661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAsyncIOInProgress()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC0 RID: 23744 RVA: 0x001F9B78 File Offset: 0x001F7D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367662, XrefRangeEnd = 1367674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC1 RID: 23745 RVA: 0x001F9BC4 File Offset: 0x001F7DC4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1367676, RefRangeEnd = 1367686, XrefRangeStart = 1367674, XrefRangeEnd = 1367676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(Stream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CC2 RID: 23746 RVA: 0x001F9C28 File Offset: 0x001F7E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367686, XrefRangeEnd = 1367688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(Stream stream, bool detectEncodingFromByteOrderMarks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC3 RID: 23747 RVA: 0x001F9CA0 File Offset: 0x001F7EA0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1367689, RefRangeEnd = 1367698, XrefRangeStart = 1367688, XrefRangeEnd = 1367689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(Stream stream, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC4 RID: 23748 RVA: 0x001F9D1C File Offset: 0x001F7F1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367699, RefRangeEnd = 1367701, XrefRangeStart = 1367698, XrefRangeEnd = 1367699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC5 RID: 23749 RVA: 0x001F9DAC File Offset: 0x001F7FAC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1367736, RefRangeEnd = 1367740, XrefRangeStart = 1367701, XrefRangeEnd = 1367736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC6 RID: 23750 RVA: 0x001F9E60 File Offset: 0x001F8060
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367742, RefRangeEnd = 1367744, XrefRangeStart = 1367740, XrefRangeEnd = 1367742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CC7 RID: 23751 RVA: 0x001F9EC4 File Offset: 0x001F80C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367744, XrefRangeEnd = 1367746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(string path, bool detectEncodingFromByteOrderMarks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC8 RID: 23752 RVA: 0x001F9F3C File Offset: 0x001F813C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367747, RefRangeEnd = 1367748, XrefRangeStart = 1367746, XrefRangeEnd = 1367747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(string path, Encoding encoding)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CC9 RID: 23753 RVA: 0x001F9FB8 File Offset: 0x001F81B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367748, XrefRangeEnd = 1367749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CCA RID: 23754 RVA: 0x001FA048 File Offset: 0x001F8248
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1367766, RefRangeEnd = 1367773, XrefRangeStart = 1367749, XrefRangeEnd = 1367766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CCB RID: 23755 RVA: 0x001FA0E8 File Offset: 0x001F82E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367785, RefRangeEnd = 1367787, XrefRangeStart = 1367773, XrefRangeEnd = 1367785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref detectEncodingFromByteOrderMarks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leaveOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CCC RID: 23756 RVA: 0x001FA194 File Offset: 0x001F8394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367787, XrefRangeEnd = 1367788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_Init_Internal_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CCD RID: 23757 RVA: 0x001FA1F0 File Offset: 0x001F83F0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1315849, RefRangeEnd = 1315854, XrefRangeStart = 1315849, XrefRangeEnd = 1315854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CCE RID: 23758 RVA: 0x001FA240 File Offset: 0x001F8440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367788, XrefRangeEnd = 1367791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06005CCF RID: 23759 RVA: 0x001FA2A0 File Offset: 0x001F84A0
		public unsafe virtual Encoding CurrentEncoding
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x06005CD0 RID: 23760 RVA: 0x001FA304 File Offset: 0x001F8504
		public unsafe virtual Stream BaseStream
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06005CD1 RID: 23761 RVA: 0x001FA368 File Offset: 0x001F8568
		public unsafe bool LeaveOpen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06005CD2 RID: 23762 RVA: 0x001FA3B8 File Offset: 0x001F85B8
		public unsafe bool EndOfStream
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1367793, RefRangeEnd = 1367801, XrefRangeStart = 1367791, XrefRangeEnd = 1367793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_get_EndOfStream_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x001FA408 File Offset: 0x001F8608
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367803, RefRangeEnd = 1367805, XrefRangeStart = 1367801, XrefRangeEnd = 1367803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x001FA464 File Offset: 0x001F8664
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367807, RefRangeEnd = 1367809, XrefRangeStart = 1367805, XrefRangeEnd = 1367807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x001FA4C0 File Offset: 0x001F86C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367809, XrefRangeEnd = 1367813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Il2CppStructArray<char> buffer, int index, int count)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x001FA558 File Offset: 0x001F8758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367813, XrefRangeEnd = 1367824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Span<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x001FA5D0 File Offset: 0x001F87D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367841, RefRangeEnd = 1367843, XrefRangeStart = 1367824, XrefRangeEnd = 1367841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadSpan(Span<char> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ReadSpan_Private_Int32_Span_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x001FA63C File Offset: 0x001F883C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367861, RefRangeEnd = 1367862, XrefRangeStart = 1367843, XrefRangeEnd = 1367861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ReadToEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005CD9 RID: 23769 RVA: 0x001FA694 File Offset: 0x001F8894
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1367863, RefRangeEnd = 1367870, XrefRangeStart = 1367862, XrefRangeEnd = 1367863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompressBuffer(int n)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_CompressBuffer_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CDA RID: 23770 RVA: 0x001FA6E8 File Offset: 0x001F88E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367870, XrefRangeEnd = 1367894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetectEncoding()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_DetectEncoding_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CDB RID: 23771 RVA: 0x001FA72C File Offset: 0x001F892C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1367896, RefRangeEnd = 1367899, XrefRangeStart = 1367894, XrefRangeEnd = 1367896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPreamble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_IsPreamble_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x001FA77C File Offset: 0x001F897C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367899, XrefRangeEnd = 1367927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int ReadBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CDD RID: 23773 RVA: 0x001FA7D8 File Offset: 0x001F89D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367930, RefRangeEnd = 1367931, XrefRangeStart = 1367927, XrefRangeEnd = 1367930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadBuffer(Span<char> userBuffer, out bool readToUserBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(userBuffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &readToUserBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ReadBuffer_Private_Int32_Span_1_Char_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CDE RID: 23774 RVA: 0x001FA858 File Offset: 0x001F8A58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367934, RefRangeEnd = 1367935, XrefRangeStart = 1367931, XrefRangeEnd = 1367934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ReadLine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005CDF RID: 23775 RVA: 0x001FA8B0 File Offset: 0x001F8AB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367935, XrefRangeEnd = 1367960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<string> ReadLineAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005CE0 RID: 23776 RVA: 0x001FA914 File Offset: 0x001F8B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367960, XrefRangeEnd = 1367974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> ReadLineAsyncInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ReadLineAsyncInternal_Private_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005CE1 RID: 23777 RVA: 0x001FA96C File Offset: 0x001F8B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367974, XrefRangeEnd = 1368014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<string> ReadToEndAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005CE2 RID: 23778 RVA: 0x001FA9D0 File Offset: 0x001F8BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368014, XrefRangeEnd = 1368028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> ReadToEndAsyncInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ReadToEndAsyncInternal_Private_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06005CE3 RID: 23779 RVA: 0x001FAA28 File Offset: 0x001F8C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1368028, XrefRangeEnd = 1368044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ValueTask<int> ReadAsyncInternal(Memory<char> buffer, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTask<int>(intPtr);
		}

		// Token: 0x06005CE4 RID: 23780 RVA: 0x001FAAB8 File Offset: 0x001F8CB8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1368058, RefRangeEnd = 1368063, XrefRangeStart = 1368044, XrefRangeEnd = 1368058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<int> ReadBufferAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_ReadBufferAsync_Private_Task_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06005CE5 RID: 23781 RVA: 0x001FAB10 File Offset: 0x001F8D10
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1368063, RefRangeEnd = 1368066, XrefRangeStart = 1368063, XrefRangeEnd = 1368063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DataAvailable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NativeMethodInfoPtr_DataAvailable_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CE6 RID: 23782 RVA: 0x001FAB60 File Offset: 0x001F8D60
		// Note: this type is marked as 'beforefieldinit'.
		static StreamReader()
		{
			Il2CppClassPointerStore<StreamReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "StreamReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader>.NativeClassPtr);
			StreamReader.NativeFieldInfoPtr_Null = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "Null");
			StreamReader.NativeFieldInfoPtr__stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_stream");
			StreamReader.NativeFieldInfoPtr__encoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_encoding");
			StreamReader.NativeFieldInfoPtr__decoder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_decoder");
			StreamReader.NativeFieldInfoPtr__byteBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_byteBuffer");
			StreamReader.NativeFieldInfoPtr__charBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_charBuffer");
			StreamReader.NativeFieldInfoPtr__charPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_charPos");
			StreamReader.NativeFieldInfoPtr__charLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_charLen");
			StreamReader.NativeFieldInfoPtr__byteLen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_byteLen");
			StreamReader.NativeFieldInfoPtr__bytePos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_bytePos");
			StreamReader.NativeFieldInfoPtr__maxCharsPerBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_maxCharsPerBuffer");
			StreamReader.NativeFieldInfoPtr__detectEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_detectEncoding");
			StreamReader.NativeFieldInfoPtr__checkPreamble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_checkPreamble");
			StreamReader.NativeFieldInfoPtr__isBlocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_isBlocked");
			StreamReader.NativeFieldInfoPtr__closable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_closable");
			StreamReader.NativeFieldInfoPtr__asyncReadTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "_asyncReadTask");
			StreamReader.NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675778);
			StreamReader.NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675779);
			StreamReader.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675780);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675781);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675782);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675783);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675784);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675785);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675786);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675787);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675788);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675789);
			StreamReader.NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675790);
			StreamReader.NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675791);
			StreamReader.NativeMethodInfoPtr_Init_Internal_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675792);
			StreamReader.NativeMethodInfoPtr_Close_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675793);
			StreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675794);
			StreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675795);
			StreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675796);
			StreamReader.NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675797);
			StreamReader.NativeMethodInfoPtr_get_EndOfStream_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675798);
			StreamReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675799);
			StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675800);
			StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675801);
			StreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675802);
			StreamReader.NativeMethodInfoPtr_ReadSpan_Private_Int32_Span_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675803);
			StreamReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675804);
			StreamReader.NativeMethodInfoPtr_CompressBuffer_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675805);
			StreamReader.NativeMethodInfoPtr_DetectEncoding_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675806);
			StreamReader.NativeMethodInfoPtr_IsPreamble_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675807);
			StreamReader.NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675808);
			StreamReader.NativeMethodInfoPtr_ReadBuffer_Private_Int32_Span_1_Char_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675809);
			StreamReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675810);
			StreamReader.NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675811);
			StreamReader.NativeMethodInfoPtr_ReadLineAsyncInternal_Private_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675812);
			StreamReader.NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675813);
			StreamReader.NativeMethodInfoPtr_ReadToEndAsyncInternal_Private_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675814);
			StreamReader.NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675815);
			StreamReader.NativeMethodInfoPtr_ReadBufferAsync_Private_Task_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675816);
			StreamReader.NativeMethodInfoPtr_DataAvailable_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, 100675817);
		}

		// Token: 0x06005CE7 RID: 23783 RVA: 0x001FAFF0 File Offset: 0x001F91F0
		public StreamReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001775 RID: 6005
		// (get) Token: 0x06005CE8 RID: 23784 RVA: 0x001FAFFC File Offset: 0x001F91FC
		// (set) Token: 0x06005CE9 RID: 23785 RVA: 0x001FB027 File Offset: 0x001F9227
		public new unsafe static StreamReader Null
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StreamReader.NativeFieldInfoPtr_Null, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StreamReader.NativeFieldInfoPtr_Null, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001776 RID: 6006
		// (get) Token: 0x06005CEA RID: 23786 RVA: 0x001FB03C File Offset: 0x001F923C
		// (set) Token: 0x06005CEB RID: 23787 RVA: 0x001FB070 File Offset: 0x001F9270
		public unsafe Stream _stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001777 RID: 6007
		// (get) Token: 0x06005CEC RID: 23788 RVA: 0x001FB098 File Offset: 0x001F9298
		// (set) Token: 0x06005CED RID: 23789 RVA: 0x001FB0CC File Offset: 0x001F92CC
		public unsafe Encoding _encoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__encoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__encoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001778 RID: 6008
		// (get) Token: 0x06005CEE RID: 23790 RVA: 0x001FB0F4 File Offset: 0x001F92F4
		// (set) Token: 0x06005CEF RID: 23791 RVA: 0x001FB128 File Offset: 0x001F9328
		public unsafe Decoder _decoder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__decoder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Decoder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__decoder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001779 RID: 6009
		// (get) Token: 0x06005CF0 RID: 23792 RVA: 0x001FB150 File Offset: 0x001F9350
		// (set) Token: 0x06005CF1 RID: 23793 RVA: 0x001FB184 File Offset: 0x001F9384
		public unsafe Il2CppStructArray<byte> _byteBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__byteBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__byteBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700177A RID: 6010
		// (get) Token: 0x06005CF2 RID: 23794 RVA: 0x001FB1AC File Offset: 0x001F93AC
		// (set) Token: 0x06005CF3 RID: 23795 RVA: 0x001FB1E0 File Offset: 0x001F93E0
		public unsafe Il2CppStructArray<char> _charBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700177B RID: 6011
		// (get) Token: 0x06005CF4 RID: 23796 RVA: 0x001FB208 File Offset: 0x001F9408
		// (set) Token: 0x06005CF5 RID: 23797 RVA: 0x001FB230 File Offset: 0x001F9430
		public unsafe int _charPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charPos)) = value;
			}
		}

		// Token: 0x1700177C RID: 6012
		// (get) Token: 0x06005CF6 RID: 23798 RVA: 0x001FB254 File Offset: 0x001F9454
		// (set) Token: 0x06005CF7 RID: 23799 RVA: 0x001FB27C File Offset: 0x001F947C
		public unsafe int _charLen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charLen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__charLen)) = value;
			}
		}

		// Token: 0x1700177D RID: 6013
		// (get) Token: 0x06005CF8 RID: 23800 RVA: 0x001FB2A0 File Offset: 0x001F94A0
		// (set) Token: 0x06005CF9 RID: 23801 RVA: 0x001FB2C8 File Offset: 0x001F94C8
		public unsafe int _byteLen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__byteLen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__byteLen)) = value;
			}
		}

		// Token: 0x1700177E RID: 6014
		// (get) Token: 0x06005CFA RID: 23802 RVA: 0x001FB2EC File Offset: 0x001F94EC
		// (set) Token: 0x06005CFB RID: 23803 RVA: 0x001FB314 File Offset: 0x001F9514
		public unsafe int _bytePos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__bytePos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__bytePos)) = value;
			}
		}

		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x06005CFC RID: 23804 RVA: 0x001FB338 File Offset: 0x001F9538
		// (set) Token: 0x06005CFD RID: 23805 RVA: 0x001FB360 File Offset: 0x001F9560
		public unsafe int _maxCharsPerBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__maxCharsPerBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__maxCharsPerBuffer)) = value;
			}
		}

		// Token: 0x17001780 RID: 6016
		// (get) Token: 0x06005CFE RID: 23806 RVA: 0x001FB384 File Offset: 0x001F9584
		// (set) Token: 0x06005CFF RID: 23807 RVA: 0x001FB3AC File Offset: 0x001F95AC
		public unsafe bool _detectEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__detectEncoding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__detectEncoding)) = value;
			}
		}

		// Token: 0x17001781 RID: 6017
		// (get) Token: 0x06005D00 RID: 23808 RVA: 0x001FB3D0 File Offset: 0x001F95D0
		// (set) Token: 0x06005D01 RID: 23809 RVA: 0x001FB3F8 File Offset: 0x001F95F8
		public unsafe bool _checkPreamble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__checkPreamble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__checkPreamble)) = value;
			}
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x06005D02 RID: 23810 RVA: 0x001FB41C File Offset: 0x001F961C
		// (set) Token: 0x06005D03 RID: 23811 RVA: 0x001FB444 File Offset: 0x001F9644
		public unsafe bool _isBlocked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__isBlocked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__isBlocked)) = value;
			}
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x06005D04 RID: 23812 RVA: 0x001FB468 File Offset: 0x001F9668
		// (set) Token: 0x06005D05 RID: 23813 RVA: 0x001FB490 File Offset: 0x001F9690
		public unsafe bool _closable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__closable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__closable)) = value;
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x06005D06 RID: 23814 RVA: 0x001FB4B4 File Offset: 0x001F96B4
		// (set) Token: 0x06005D07 RID: 23815 RVA: 0x001FB4E8 File Offset: 0x001F96E8
		public unsafe Task _asyncReadTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__asyncReadTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader.NativeFieldInfoPtr__asyncReadTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004D8F RID: 19855
		private static readonly IntPtr NativeFieldInfoPtr_Null;

		// Token: 0x04004D90 RID: 19856
		private static readonly IntPtr NativeFieldInfoPtr__stream;

		// Token: 0x04004D91 RID: 19857
		private static readonly IntPtr NativeFieldInfoPtr__encoding;

		// Token: 0x04004D92 RID: 19858
		private static readonly IntPtr NativeFieldInfoPtr__decoder;

		// Token: 0x04004D93 RID: 19859
		private static readonly IntPtr NativeFieldInfoPtr__byteBuffer;

		// Token: 0x04004D94 RID: 19860
		private static readonly IntPtr NativeFieldInfoPtr__charBuffer;

		// Token: 0x04004D95 RID: 19861
		private static readonly IntPtr NativeFieldInfoPtr__charPos;

		// Token: 0x04004D96 RID: 19862
		private static readonly IntPtr NativeFieldInfoPtr__charLen;

		// Token: 0x04004D97 RID: 19863
		private static readonly IntPtr NativeFieldInfoPtr__byteLen;

		// Token: 0x04004D98 RID: 19864
		private static readonly IntPtr NativeFieldInfoPtr__bytePos;

		// Token: 0x04004D99 RID: 19865
		private static readonly IntPtr NativeFieldInfoPtr__maxCharsPerBuffer;

		// Token: 0x04004D9A RID: 19866
		private static readonly IntPtr NativeFieldInfoPtr__detectEncoding;

		// Token: 0x04004D9B RID: 19867
		private static readonly IntPtr NativeFieldInfoPtr__checkPreamble;

		// Token: 0x04004D9C RID: 19868
		private static readonly IntPtr NativeFieldInfoPtr__isBlocked;

		// Token: 0x04004D9D RID: 19869
		private static readonly IntPtr NativeFieldInfoPtr__closable;

		// Token: 0x04004D9E RID: 19870
		private static readonly IntPtr NativeFieldInfoPtr__asyncReadTask;

		// Token: 0x04004D9F RID: 19871
		private static readonly IntPtr NativeMethodInfoPtr_CheckAsyncTaskInProgress_Private_Void_0;

		// Token: 0x04004DA0 RID: 19872
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAsyncIOInProgress_Private_Static_Void_0;

		// Token: 0x04004DA1 RID: 19873
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04004DA2 RID: 19874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_0;

		// Token: 0x04004DA3 RID: 19875
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Boolean_0;

		// Token: 0x04004DA4 RID: 19876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_0;

		// Token: 0x04004DA5 RID: 19877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_0;

		// Token: 0x04004DA6 RID: 19878
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Stream_Encoding_Boolean_Int32_Boolean_0;

		// Token: 0x04004DA7 RID: 19879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004DA8 RID: 19880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04004DA9 RID: 19881
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_0;

		// Token: 0x04004DAA RID: 19882
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_0;

		// Token: 0x04004DAB RID: 19883
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Encoding_Boolean_Int32_0;

		// Token: 0x04004DAC RID: 19884
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Stream_Encoding_Boolean_Int32_Boolean_0;

		// Token: 0x04004DAD RID: 19885
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_Stream_0;

		// Token: 0x04004DAE RID: 19886
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_Void_0;

		// Token: 0x04004DAF RID: 19887
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04004DB0 RID: 19888
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_New_get_Encoding_0;

		// Token: 0x04004DB1 RID: 19889
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseStream_Public_Virtual_New_get_Stream_0;

		// Token: 0x04004DB2 RID: 19890
		private static readonly IntPtr NativeMethodInfoPtr_get_LeaveOpen_Internal_get_Boolean_0;

		// Token: 0x04004DB3 RID: 19891
		private static readonly IntPtr NativeMethodInfoPtr_get_EndOfStream_Public_get_Boolean_0;

		// Token: 0x04004DB4 RID: 19892
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0;

		// Token: 0x04004DB5 RID: 19893
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_0;

		// Token: 0x04004DB6 RID: 19894
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

		// Token: 0x04004DB7 RID: 19895
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Char_0;

		// Token: 0x04004DB8 RID: 19896
		private static readonly IntPtr NativeMethodInfoPtr_ReadSpan_Private_Int32_Span_1_Char_0;

		// Token: 0x04004DB9 RID: 19897
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0;

		// Token: 0x04004DBA RID: 19898
		private static readonly IntPtr NativeMethodInfoPtr_CompressBuffer_Private_Void_Int32_0;

		// Token: 0x04004DBB RID: 19899
		private static readonly IntPtr NativeMethodInfoPtr_DetectEncoding_Private_Void_0;

		// Token: 0x04004DBC RID: 19900
		private static readonly IntPtr NativeMethodInfoPtr_IsPreamble_Private_Boolean_0;

		// Token: 0x04004DBD RID: 19901
		private static readonly IntPtr NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_New_Int32_0;

		// Token: 0x04004DBE RID: 19902
		private static readonly IntPtr NativeMethodInfoPtr_ReadBuffer_Private_Int32_Span_1_Char_byref_Boolean_0;

		// Token: 0x04004DBF RID: 19903
		private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0;

		// Token: 0x04004DC0 RID: 19904
		private static readonly IntPtr NativeMethodInfoPtr_ReadLineAsync_Public_Virtual_Task_1_String_0;

		// Token: 0x04004DC1 RID: 19905
		private static readonly IntPtr NativeMethodInfoPtr_ReadLineAsyncInternal_Private_Task_1_String_0;

		// Token: 0x04004DC2 RID: 19906
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEndAsync_Public_Virtual_Task_1_String_0;

		// Token: 0x04004DC3 RID: 19907
		private static readonly IntPtr NativeMethodInfoPtr_ReadToEndAsyncInternal_Private_Task_1_String_0;

		// Token: 0x04004DC4 RID: 19908
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsyncInternal_Internal_Virtual_ValueTask_1_Int32_Memory_1_Char_CancellationToken_0;

		// Token: 0x04004DC5 RID: 19909
		private static readonly IntPtr NativeMethodInfoPtr_ReadBufferAsync_Private_Task_1_Int32_0;

		// Token: 0x04004DC6 RID: 19910
		private static readonly IntPtr NativeMethodInfoPtr_DataAvailable_Internal_Boolean_0;

		// Token: 0x0200076A RID: 1898
		public class NullStreamReader : StreamReader
		{
			// Token: 0x06005D08 RID: 23816 RVA: 0x001FB510 File Offset: 0x001F9710
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367237, XrefRangeEnd = 1367257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NullStreamReader()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader.NullStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17001789 RID: 6025
			// (get) Token: 0x06005D09 RID: 23817 RVA: 0x001FB55C File Offset: 0x001F975C
			public unsafe override Stream BaseStream
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367257, XrefRangeEnd = 1367261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_get_Stream_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
				}
			}

			// Token: 0x1700178A RID: 6026
			// (get) Token: 0x06005D0A RID: 23818 RVA: 0x001FB5C0 File Offset: 0x001F97C0
			public unsafe override Encoding CurrentEncoding
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367261, XrefRangeEnd = 1367262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_get_Encoding_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Encoding>(intPtr3) : null;
				}
			}

			// Token: 0x06005D0B RID: 23819 RVA: 0x001FB624 File Offset: 0x001F9824
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005D0C RID: 23820 RVA: 0x001FB684 File Offset: 0x001F9884
			[CallerCount(0)]
			public unsafe override int Peek()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005D0D RID: 23821 RVA: 0x001FB6E0 File Offset: 0x001F98E0
			[CallerCount(0)]
			public unsafe override int Read()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005D0E RID: 23822 RVA: 0x001FB73C File Offset: 0x001F993C
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Read(Il2CppStructArray<char> buffer, int index, int count)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005D0F RID: 23823 RVA: 0x001FB7D4 File Offset: 0x001F99D4
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ReadLine()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06005D10 RID: 23824 RVA: 0x001FB82C File Offset: 0x001F9A2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367262, XrefRangeEnd = 1367264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ReadToEnd()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06005D11 RID: 23825 RVA: 0x001FB884 File Offset: 0x001F9A84
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int ReadBuffer()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06005D12 RID: 23826 RVA: 0x001FB8E0 File Offset: 0x001F9AE0
			// Note: this type is marked as 'beforefieldinit'.
			static NullStreamReader()
			{
				Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "NullStreamReader");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr);
				StreamReader.NullStreamReader.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675819);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_get_BaseStream_Public_Virtual_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675820);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_get_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675821);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675822);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675823);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675824);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675825);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675826);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675827);
				StreamReader.NullStreamReader.NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader.NullStreamReader>.NativeClassPtr, 100675828);
			}

			// Token: 0x06005D13 RID: 23827 RVA: 0x001FB9D3 File Offset: 0x001F9BD3
			public NullStreamReader(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04004DC7 RID: 19911
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04004DC8 RID: 19912
			private static readonly IntPtr NativeMethodInfoPtr_get_BaseStream_Public_Virtual_get_Stream_0;

			// Token: 0x04004DC9 RID: 19913
			private static readonly IntPtr NativeMethodInfoPtr_get_CurrentEncoding_Public_Virtual_get_Encoding_0;

			// Token: 0x04004DCA RID: 19914
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

			// Token: 0x04004DCB RID: 19915
			private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_Virtual_Int32_0;

			// Token: 0x04004DCC RID: 19916
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_0;

			// Token: 0x04004DCD RID: 19917
			private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Il2CppStructArray_1_Char_Int32_Int32_0;

			// Token: 0x04004DCE RID: 19918
			private static readonly IntPtr NativeMethodInfoPtr_ReadLine_Public_Virtual_String_0;

			// Token: 0x04004DCF RID: 19919
			private static readonly IntPtr NativeMethodInfoPtr_ReadToEnd_Public_Virtual_String_0;

			// Token: 0x04004DD0 RID: 19920
			private static readonly IntPtr NativeMethodInfoPtr_ReadBuffer_Internal_Virtual_Int32_0;
		}

		// Token: 0x0200076B RID: 1899
		[ObfuscatedName("System.IO.StreamReader/<ReadLineAsyncInternal>d__61")]
		public sealed class _ReadLineAsyncInternal_d__61 : ValueType
		{
			// Token: 0x06005D14 RID: 23828 RVA: 0x001FB9DC File Offset: 0x001F9BDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367264, XrefRangeEnd = 1367332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadLineAsyncInternal_d__61.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005D15 RID: 23829 RVA: 0x001FBA24 File Offset: 0x001F9C24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367332, XrefRangeEnd = 1367338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadLineAsyncInternal_d__61.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005D16 RID: 23830 RVA: 0x001FBA84 File Offset: 0x001F9C84
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadLineAsyncInternal_d__61()
			{
				Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "<ReadLineAsyncInternal>d__61");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr);
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<>1__state");
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<>t__builder");
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_StreamReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<>4__this");
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__sb_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<sb>5__2");
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<>u__1");
				StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__s_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, "<s>5__3");
				StreamReader._ReadLineAsyncInternal_d__61.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, 100675829);
				StreamReader._ReadLineAsyncInternal_d__61.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr, 100675830);
			}

			// Token: 0x06005D17 RID: 23831 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadLineAsyncInternal_d__61(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005D18 RID: 23832 RVA: 0x001FBB4F File Offset: 0x001F9D4F
			public _ReadLineAsyncInternal_d__61()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader._ReadLineAsyncInternal_d__61>.NativeClassPtr))
			{
			}

			// Token: 0x1700178B RID: 6027
			// (get) Token: 0x06005D19 RID: 23833 RVA: 0x001FBB64 File Offset: 0x001F9D64
			// (set) Token: 0x06005D1A RID: 23834 RVA: 0x001FBB8C File Offset: 0x001F9D8C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700178C RID: 6028
			// (get) Token: 0x06005D1B RID: 23835 RVA: 0x001FBBB0 File Offset: 0x001F9DB0
			// (set) Token: 0x06005D1C RID: 23836 RVA: 0x001FBBE2 File Offset: 0x001F9DE2
			public AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700178D RID: 6029
			// (get) Token: 0x06005D1D RID: 23837 RVA: 0x001FBC18 File Offset: 0x001F9E18
			// (set) Token: 0x06005D1E RID: 23838 RVA: 0x001FBC4C File Offset: 0x001F9E4C
			public unsafe StreamReader field_Public_StreamReader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_StreamReader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr_field_Public_StreamReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700178E RID: 6030
			// (get) Token: 0x06005D1F RID: 23839 RVA: 0x001FBC74 File Offset: 0x001F9E74
			// (set) Token: 0x06005D20 RID: 23840 RVA: 0x001FBCA8 File Offset: 0x001F9EA8
			public unsafe StringBuilder _sb_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__sb_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__sb_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700178F RID: 6031
			// (get) Token: 0x06005D21 RID: 23841 RVA: 0x001FBCD0 File Offset: 0x001F9ED0
			// (set) Token: 0x06005D22 RID: 23842 RVA: 0x001FBD02 File Offset: 0x001F9F02
			public ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001790 RID: 6032
			// (get) Token: 0x06005D23 RID: 23843 RVA: 0x001FBD38 File Offset: 0x001F9F38
			// (set) Token: 0x06005D24 RID: 23844 RVA: 0x001FBD61 File Offset: 0x001F9F61
			public unsafe string _s_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__s_5__3);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadLineAsyncInternal_d__61.NativeFieldInfoPtr__s_5__3), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04004DD1 RID: 19921
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004DD2 RID: 19922
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004DD3 RID: 19923
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StreamReader_0;

			// Token: 0x04004DD4 RID: 19924
			private static readonly IntPtr NativeFieldInfoPtr__sb_5__2;

			// Token: 0x04004DD5 RID: 19925
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004DD6 RID: 19926
			private static readonly IntPtr NativeFieldInfoPtr__s_5__3;

			// Token: 0x04004DD7 RID: 19927
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004DD8 RID: 19928
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200076C RID: 1900
		[ObfuscatedName("System.IO.StreamReader/<ReadToEndAsyncInternal>d__63")]
		public sealed class _ReadToEndAsyncInternal_d__63 : ValueType
		{
			// Token: 0x06005D25 RID: 23845 RVA: 0x001FBD88 File Offset: 0x001F9F88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367338, XrefRangeEnd = 1367364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadToEndAsyncInternal_d__63.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005D26 RID: 23846 RVA: 0x001FBDD0 File Offset: 0x001F9FD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367364, XrefRangeEnd = 1367370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadToEndAsyncInternal_d__63.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005D27 RID: 23847 RVA: 0x001FBE30 File Offset: 0x001FA030
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadToEndAsyncInternal_d__63()
			{
				Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "<ReadToEndAsyncInternal>d__63");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr);
				StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, "<>1__state");
				StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, "<>t__builder");
				StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_StreamReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, "<>4__this");
				StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr__sb_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, "<sb>5__2");
				StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, "<>u__1");
				StreamReader._ReadToEndAsyncInternal_d__63.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, 100675831);
				StreamReader._ReadToEndAsyncInternal_d__63.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr, 100675832);
			}

			// Token: 0x06005D28 RID: 23848 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadToEndAsyncInternal_d__63(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005D29 RID: 23849 RVA: 0x001FBEE7 File Offset: 0x001FA0E7
			public _ReadToEndAsyncInternal_d__63()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader._ReadToEndAsyncInternal_d__63>.NativeClassPtr))
			{
			}

			// Token: 0x17001791 RID: 6033
			// (get) Token: 0x06005D2A RID: 23850 RVA: 0x001FBEFC File Offset: 0x001FA0FC
			// (set) Token: 0x06005D2B RID: 23851 RVA: 0x001FBF24 File Offset: 0x001FA124
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001792 RID: 6034
			// (get) Token: 0x06005D2C RID: 23852 RVA: 0x001FBF48 File Offset: 0x001FA148
			// (set) Token: 0x06005D2D RID: 23853 RVA: 0x001FBF7A File Offset: 0x001FA17A
			public AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<string>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001793 RID: 6035
			// (get) Token: 0x06005D2E RID: 23854 RVA: 0x001FBFB0 File Offset: 0x001FA1B0
			// (set) Token: 0x06005D2F RID: 23855 RVA: 0x001FBFE4 File Offset: 0x001FA1E4
			public unsafe StreamReader field_Public_StreamReader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_StreamReader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr_field_Public_StreamReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001794 RID: 6036
			// (get) Token: 0x06005D30 RID: 23856 RVA: 0x001FC00C File Offset: 0x001FA20C
			// (set) Token: 0x06005D31 RID: 23857 RVA: 0x001FC040 File Offset: 0x001FA240
			public unsafe StringBuilder _sb_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr__sb_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr__sb_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001795 RID: 6037
			// (get) Token: 0x06005D32 RID: 23858 RVA: 0x001FC068 File Offset: 0x001FA268
			// (set) Token: 0x06005D33 RID: 23859 RVA: 0x001FC09A File Offset: 0x001FA29A
			public ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadToEndAsyncInternal_d__63.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004DD9 RID: 19929
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004DDA RID: 19930
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004DDB RID: 19931
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StreamReader_0;

			// Token: 0x04004DDC RID: 19932
			private static readonly IntPtr NativeFieldInfoPtr__sb_5__2;

			// Token: 0x04004DDD RID: 19933
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004DDE RID: 19934
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004DDF RID: 19935
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200076D RID: 1901
		[ObfuscatedName("System.IO.StreamReader/<ReadAsyncInternal>d__66")]
		public sealed class _ReadAsyncInternal_d__66 : ValueType
		{
			// Token: 0x06005D34 RID: 23860 RVA: 0x001FC0D0 File Offset: 0x001FA2D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367370, XrefRangeEnd = 1367509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadAsyncInternal_d__66.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005D35 RID: 23861 RVA: 0x001FC118 File Offset: 0x001FA318
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367509, XrefRangeEnd = 1367512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadAsyncInternal_d__66.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005D36 RID: 23862 RVA: 0x001FC178 File Offset: 0x001FA378
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadAsyncInternal_d__66()
			{
				Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "<ReadAsyncInternal>d__66");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr);
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<>1__state");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<>t__builder");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_StreamReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<>4__this");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "buffer");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "cancellationToken");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__charsRead_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<charsRead>5__2");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__readToUserBuffer_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<readToUserBuffer>5__3");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpByteBuffer_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<tmpByteBuffer>5__4");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpStream_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<tmpStream>5__5");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__count_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<count>5__6");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<>u__1");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__n_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<n>5__7");
				StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, "<>u__2");
				StreamReader._ReadAsyncInternal_d__66.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, 100675833);
				StreamReader._ReadAsyncInternal_d__66.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr, 100675834);
			}

			// Token: 0x06005D37 RID: 23863 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadAsyncInternal_d__66(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005D38 RID: 23864 RVA: 0x001FC2CF File Offset: 0x001FA4CF
			public _ReadAsyncInternal_d__66()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader._ReadAsyncInternal_d__66>.NativeClassPtr))
			{
			}

			// Token: 0x17001796 RID: 6038
			// (get) Token: 0x06005D39 RID: 23865 RVA: 0x001FC2E4 File Offset: 0x001FA4E4
			// (set) Token: 0x06005D3A RID: 23866 RVA: 0x001FC30C File Offset: 0x001FA50C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17001797 RID: 6039
			// (get) Token: 0x06005D3B RID: 23867 RVA: 0x001FC330 File Offset: 0x001FA530
			// (set) Token: 0x06005D3C RID: 23868 RVA: 0x001FC362 File Offset: 0x001FA562
			public AsyncValueTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___t__builder);
					return new AsyncValueTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17001798 RID: 6040
			// (get) Token: 0x06005D3D RID: 23869 RVA: 0x001FC398 File Offset: 0x001FA598
			// (set) Token: 0x06005D3E RID: 23870 RVA: 0x001FC3CC File Offset: 0x001FA5CC
			public unsafe StreamReader field_Public_StreamReader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_StreamReader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_field_Public_StreamReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001799 RID: 6041
			// (get) Token: 0x06005D3F RID: 23871 RVA: 0x001FC3F4 File Offset: 0x001FA5F4
			// (set) Token: 0x06005D40 RID: 23872 RVA: 0x001FC426 File Offset: 0x001FA626
			public Memory<char> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_buffer);
					return new Memory<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Memory<char>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_buffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Memory<char>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700179A RID: 6042
			// (get) Token: 0x06005D41 RID: 23873 RVA: 0x001FC45C File Offset: 0x001FA65C
			// (set) Token: 0x06005D42 RID: 23874 RVA: 0x001FC48E File Offset: 0x001FA68E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700179B RID: 6043
			// (get) Token: 0x06005D43 RID: 23875 RVA: 0x001FC4C4 File Offset: 0x001FA6C4
			// (set) Token: 0x06005D44 RID: 23876 RVA: 0x001FC4EC File Offset: 0x001FA6EC
			public unsafe int _charsRead_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__charsRead_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__charsRead_5__2)) = value;
				}
			}

			// Token: 0x1700179C RID: 6044
			// (get) Token: 0x06005D45 RID: 23877 RVA: 0x001FC510 File Offset: 0x001FA710
			// (set) Token: 0x06005D46 RID: 23878 RVA: 0x001FC538 File Offset: 0x001FA738
			public unsafe bool _readToUserBuffer_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__readToUserBuffer_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__readToUserBuffer_5__3)) = value;
				}
			}

			// Token: 0x1700179D RID: 6045
			// (get) Token: 0x06005D47 RID: 23879 RVA: 0x001FC55C File Offset: 0x001FA75C
			// (set) Token: 0x06005D48 RID: 23880 RVA: 0x001FC590 File Offset: 0x001FA790
			public unsafe Il2CppStructArray<byte> _tmpByteBuffer_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpByteBuffer_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpByteBuffer_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700179E RID: 6046
			// (get) Token: 0x06005D49 RID: 23881 RVA: 0x001FC5B8 File Offset: 0x001FA7B8
			// (set) Token: 0x06005D4A RID: 23882 RVA: 0x001FC5EC File Offset: 0x001FA7EC
			public unsafe Stream _tmpStream_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpStream_5__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__tmpStream_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700179F RID: 6047
			// (get) Token: 0x06005D4B RID: 23883 RVA: 0x001FC614 File Offset: 0x001FA814
			// (set) Token: 0x06005D4C RID: 23884 RVA: 0x001FC63C File Offset: 0x001FA83C
			public unsafe int _count_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__count_5__6);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__count_5__6)) = value;
				}
			}

			// Token: 0x170017A0 RID: 6048
			// (get) Token: 0x06005D4D RID: 23885 RVA: 0x001FC660 File Offset: 0x001FA860
			// (set) Token: 0x06005D4E RID: 23886 RVA: 0x001FC692 File Offset: 0x001FA892
			public ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017A1 RID: 6049
			// (get) Token: 0x06005D4F RID: 23887 RVA: 0x001FC6C8 File Offset: 0x001FA8C8
			// (set) Token: 0x06005D50 RID: 23888 RVA: 0x001FC6F0 File Offset: 0x001FA8F0
			public unsafe int _n_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__n_5__7);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr__n_5__7)) = value;
				}
			}

			// Token: 0x170017A2 RID: 6050
			// (get) Token: 0x06005D51 RID: 23889 RVA: 0x001FC714 File Offset: 0x001FA914
			// (set) Token: 0x06005D52 RID: 23890 RVA: 0x001FC746 File Offset: 0x001FA946
			public ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__2);
					return new ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadAsyncInternal_d__66.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004DE0 RID: 19936
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004DE1 RID: 19937
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004DE2 RID: 19938
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StreamReader_0;

			// Token: 0x04004DE3 RID: 19939
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04004DE4 RID: 19940
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04004DE5 RID: 19941
			private static readonly IntPtr NativeFieldInfoPtr__charsRead_5__2;

			// Token: 0x04004DE6 RID: 19942
			private static readonly IntPtr NativeFieldInfoPtr__readToUserBuffer_5__3;

			// Token: 0x04004DE7 RID: 19943
			private static readonly IntPtr NativeFieldInfoPtr__tmpByteBuffer_5__4;

			// Token: 0x04004DE8 RID: 19944
			private static readonly IntPtr NativeFieldInfoPtr__tmpStream_5__5;

			// Token: 0x04004DE9 RID: 19945
			private static readonly IntPtr NativeFieldInfoPtr__count_5__6;

			// Token: 0x04004DEA RID: 19946
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004DEB RID: 19947
			private static readonly IntPtr NativeFieldInfoPtr__n_5__7;

			// Token: 0x04004DEC RID: 19948
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04004DED RID: 19949
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004DEE RID: 19950
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200076E RID: 1902
		[ObfuscatedName("System.IO.StreamReader/<ReadBufferAsync>d__69")]
		public sealed class _ReadBufferAsync_d__69 : ValueType
		{
			// Token: 0x06005D53 RID: 23891 RVA: 0x001FC77C File Offset: 0x001FA97C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367512, XrefRangeEnd = 1367618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadBufferAsync_d__69.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005D54 RID: 23892 RVA: 0x001FC7C4 File Offset: 0x001FA9C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367618, XrefRangeEnd = 1367624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamReader._ReadBufferAsync_d__69.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005D55 RID: 23893 RVA: 0x001FC824 File Offset: 0x001FAA24
			// Note: this type is marked as 'beforefieldinit'.
			static _ReadBufferAsync_d__69()
			{
				Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StreamReader>.NativeClassPtr, "<ReadBufferAsync>d__69");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr);
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<>1__state");
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<>t__builder");
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_StreamReader_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<>4__this");
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpByteBuffer_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<tmpByteBuffer>5__2");
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpStream_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<tmpStream>5__3");
				StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, "<>u__1");
				StreamReader._ReadBufferAsync_d__69.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, 100675835);
				StreamReader._ReadBufferAsync_d__69.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr, 100675836);
			}

			// Token: 0x06005D56 RID: 23894 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _ReadBufferAsync_d__69(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005D57 RID: 23895 RVA: 0x001FC8EF File Offset: 0x001FAAEF
			public _ReadBufferAsync_d__69()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StreamReader._ReadBufferAsync_d__69>.NativeClassPtr))
			{
			}

			// Token: 0x170017A3 RID: 6051
			// (get) Token: 0x06005D58 RID: 23896 RVA: 0x001FC904 File Offset: 0x001FAB04
			// (set) Token: 0x06005D59 RID: 23897 RVA: 0x001FC92C File Offset: 0x001FAB2C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170017A4 RID: 6052
			// (get) Token: 0x06005D5A RID: 23898 RVA: 0x001FC950 File Offset: 0x001FAB50
			// (set) Token: 0x06005D5B RID: 23899 RVA: 0x001FC982 File Offset: 0x001FAB82
			public AsyncTaskMethodBuilder<int> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<int>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170017A5 RID: 6053
			// (get) Token: 0x06005D5C RID: 23900 RVA: 0x001FC9B8 File Offset: 0x001FABB8
			// (set) Token: 0x06005D5D RID: 23901 RVA: 0x001FC9EC File Offset: 0x001FABEC
			public unsafe StreamReader field_Public_StreamReader_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_StreamReader_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr_field_Public_StreamReader_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017A6 RID: 6054
			// (get) Token: 0x06005D5E RID: 23902 RVA: 0x001FCA14 File Offset: 0x001FAC14
			// (set) Token: 0x06005D5F RID: 23903 RVA: 0x001FCA48 File Offset: 0x001FAC48
			public unsafe Il2CppStructArray<byte> _tmpByteBuffer_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpByteBuffer_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpByteBuffer_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017A7 RID: 6055
			// (get) Token: 0x06005D60 RID: 23904 RVA: 0x001FCA70 File Offset: 0x001FAC70
			// (set) Token: 0x06005D61 RID: 23905 RVA: 0x001FCAA4 File Offset: 0x001FACA4
			public unsafe Stream _tmpStream_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpStream_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr__tmpStream_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170017A8 RID: 6056
			// (get) Token: 0x06005D62 RID: 23906 RVA: 0x001FCACC File Offset: 0x001FACCC
			// (set) Token: 0x06005D63 RID: 23907 RVA: 0x001FCAFE File Offset: 0x001FACFE
			public ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___u__1);
					return new ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StreamReader._ReadBufferAsync_d__69.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04004DEF RID: 19951
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04004DF0 RID: 19952
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04004DF1 RID: 19953
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_StreamReader_0;

			// Token: 0x04004DF2 RID: 19954
			private static readonly IntPtr NativeFieldInfoPtr__tmpByteBuffer_5__2;

			// Token: 0x04004DF3 RID: 19955
			private static readonly IntPtr NativeFieldInfoPtr__tmpStream_5__3;

			// Token: 0x04004DF4 RID: 19956
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04004DF5 RID: 19957
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04004DF6 RID: 19958
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
