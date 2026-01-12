using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.IO.Compression
{
	// Token: 0x0200035B RID: 859
	public class DeflateStreamNative : Object
	{
		// Token: 0x060031CE RID: 12750 RVA: 0x000FD3F0 File Offset: 0x000FB5F0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeflateStreamNative()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x000FD43C File Offset: 0x000FB63C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619260, RefRangeEnd = 619261, XrefRangeStart = 619234, XrefRangeEnd = 619260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DeflateStreamNative Create(Stream compressedStream, CompressionMode mode, bool gzip)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(compressedStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gzip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_Create_Public_Static_DeflateStreamNative_Stream_CompressionMode_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeflateStreamNative>(intPtr3) : null;
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x000FD4C0 File Offset: 0x000FB6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619261, XrefRangeEnd = 619265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DeflateStreamNative.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000FD510 File Offset: 0x000FB710
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 619279, RefRangeEnd = 619281, XrefRangeStart = 619265, XrefRangeEnd = 619279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000FD564 File Offset: 0x000FB764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619281, XrefRangeEnd = 619289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Flush()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_Flush_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x000FD5A8 File Offset: 0x000FB7A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619289, XrefRangeEnd = 619295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ReadZStream(IntPtr buffer, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_ReadZStream_Public_Int32_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x000FD620 File Offset: 0x000FB820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619295, XrefRangeEnd = 619303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteZStream(IntPtr buffer, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_WriteZStream_Public_Void_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x000FD688 File Offset: 0x000FB888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619303, XrefRangeEnd = 619308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int UnmanagedRead(IntPtr buffer, int length, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_UnmanagedRead_Private_Static_Int32_IntPtr_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x000FD704 File Offset: 0x000FB904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619320, RefRangeEnd = 619321, XrefRangeStart = 619308, XrefRangeEnd = 619320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int UnmanagedRead(IntPtr buffer, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_UnmanagedRead_Private_Int32_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x000FD77C File Offset: 0x000FB97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619321, XrefRangeEnd = 619326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int UnmanagedWrite(IntPtr buffer, int length, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_UnmanagedWrite_Private_Static_Int32_IntPtr_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x000FD7F8 File Offset: 0x000FB9F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 619342, RefRangeEnd = 619343, XrefRangeStart = 619326, XrefRangeEnd = 619342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int UnmanagedWrite(IntPtr buffer, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buffer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_UnmanagedWrite_Private_Int32_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x000FD870 File Offset: 0x000FBA70
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 619345, RefRangeEnd = 619353, XrefRangeStart = 619343, XrefRangeEnd = 619345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckResult(int result, string where)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(where);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_CheckResult_Private_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000FD8DC File Offset: 0x000FBADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619353, XrefRangeEnd = 619361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DeflateStreamNative.SafeDeflateStreamHandle CreateZStream(CompressionMode compress, bool gzip, DeflateStreamNative.UnmanagedReadOrWrite feeder, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref compress;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gzip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(feeder);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_CreateZStream_Private_Static_SafeDeflateStreamHandle_CompressionMode_Boolean_UnmanagedReadOrWrite_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DeflateStreamNative.SafeDeflateStreamHandle>(intPtr3) : null;
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000FD974 File Offset: 0x000FBB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619361, XrefRangeEnd = 619362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CloseZStream(IntPtr stream)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stream;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_CloseZStream_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x000FD9C8 File Offset: 0x000FBBC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619362, XrefRangeEnd = 619365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Flush(DeflateStreamNative.SafeDeflateStreamHandle stream)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_Flush_Private_Static_Int32_SafeDeflateStreamHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000FDA20 File Offset: 0x000FBC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619365, XrefRangeEnd = 619368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_ReadZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x000FDAA0 File Offset: 0x000FBCA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619368, XrefRangeEnd = 619371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WriteZStream(DeflateStreamNative.SafeDeflateStreamHandle stream, IntPtr buffer, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.NativeMethodInfoPtr_WriteZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000FDB20 File Offset: 0x000FBD20
		// Note: this type is marked as 'beforefieldinit'.
		static DeflateStreamNative()
		{
			Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.IO.Compression", "DeflateStreamNative");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr);
			DeflateStreamNative.NativeFieldInfoPtr_feeder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "feeder");
			DeflateStreamNative.NativeFieldInfoPtr_base_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "base_stream");
			DeflateStreamNative.NativeFieldInfoPtr_z_stream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "z_stream");
			DeflateStreamNative.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "data");
			DeflateStreamNative.NativeFieldInfoPtr_disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "disposed");
			DeflateStreamNative.NativeFieldInfoPtr_io_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "io_buffer");
			DeflateStreamNative.NativeFieldInfoPtr_last_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "last_error");
			DeflateStreamNative.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669404);
			DeflateStreamNative.NativeMethodInfoPtr_Create_Public_Static_DeflateStreamNative_Stream_CompressionMode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669405);
			DeflateStreamNative.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669406);
			DeflateStreamNative.NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669407);
			DeflateStreamNative.NativeMethodInfoPtr_Flush_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669408);
			DeflateStreamNative.NativeMethodInfoPtr_ReadZStream_Public_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669409);
			DeflateStreamNative.NativeMethodInfoPtr_WriteZStream_Public_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669410);
			DeflateStreamNative.NativeMethodInfoPtr_UnmanagedRead_Private_Static_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669411);
			DeflateStreamNative.NativeMethodInfoPtr_UnmanagedRead_Private_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669412);
			DeflateStreamNative.NativeMethodInfoPtr_UnmanagedWrite_Private_Static_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669413);
			DeflateStreamNative.NativeMethodInfoPtr_UnmanagedWrite_Private_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669414);
			DeflateStreamNative.NativeMethodInfoPtr_CheckResult_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669415);
			DeflateStreamNative.NativeMethodInfoPtr_CreateZStream_Private_Static_SafeDeflateStreamHandle_CompressionMode_Boolean_UnmanagedReadOrWrite_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669416);
			DeflateStreamNative.NativeMethodInfoPtr_CloseZStream_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669417);
			DeflateStreamNative.NativeMethodInfoPtr_Flush_Private_Static_Int32_SafeDeflateStreamHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669418);
			DeflateStreamNative.NativeMethodInfoPtr_ReadZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669419);
			DeflateStreamNative.NativeMethodInfoPtr_WriteZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, 100669420);
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x0000257C File Offset: 0x0000077C
		public DeflateStreamNative(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x000FDD30 File Offset: 0x000FBF30
		// (set) Token: 0x060031E2 RID: 12770 RVA: 0x000FDD64 File Offset: 0x000FBF64
		public unsafe DeflateStreamNative.UnmanagedReadOrWrite feeder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_feeder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeflateStreamNative.UnmanagedReadOrWrite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_feeder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x000FDD8C File Offset: 0x000FBF8C
		// (set) Token: 0x060031E4 RID: 12772 RVA: 0x000FDDC0 File Offset: 0x000FBFC0
		public unsafe Stream base_stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_base_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_base_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x000FDDE8 File Offset: 0x000FBFE8
		// (set) Token: 0x060031E6 RID: 12774 RVA: 0x000FDE1C File Offset: 0x000FC01C
		public unsafe DeflateStreamNative.SafeDeflateStreamHandle z_stream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_z_stream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeflateStreamNative.SafeDeflateStreamHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_z_stream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000FDE44 File Offset: 0x000FC044
		// (set) Token: 0x060031E8 RID: 12776 RVA: 0x000FDE6C File Offset: 0x000FC06C
		public unsafe GCHandle data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_data)) = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x000FDE90 File Offset: 0x000FC090
		// (set) Token: 0x060031EA RID: 12778 RVA: 0x000FDEB8 File Offset: 0x000FC0B8
		public unsafe bool disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_disposed)) = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x000FDEDC File Offset: 0x000FC0DC
		// (set) Token: 0x060031EC RID: 12780 RVA: 0x000FDF10 File Offset: 0x000FC110
		public unsafe Il2CppStructArray<byte> io_buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_io_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_io_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x000FDF38 File Offset: 0x000FC138
		// (set) Token: 0x060031EE RID: 12782 RVA: 0x000FDF6C File Offset: 0x000FC16C
		public unsafe Exception last_error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_last_error);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeflateStreamNative.NativeFieldInfoPtr_last_error), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002699 RID: 9881
		private static readonly IntPtr NativeFieldInfoPtr_feeder;

		// Token: 0x0400269A RID: 9882
		private static readonly IntPtr NativeFieldInfoPtr_base_stream;

		// Token: 0x0400269B RID: 9883
		private static readonly IntPtr NativeFieldInfoPtr_z_stream;

		// Token: 0x0400269C RID: 9884
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400269D RID: 9885
		private static readonly IntPtr NativeFieldInfoPtr_disposed;

		// Token: 0x0400269E RID: 9886
		private static readonly IntPtr NativeFieldInfoPtr_io_buffer;

		// Token: 0x0400269F RID: 9887
		private static readonly IntPtr NativeFieldInfoPtr_last_error;

		// Token: 0x040026A0 RID: 9888
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040026A1 RID: 9889
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_DeflateStreamNative_Stream_CompressionMode_Boolean_0;

		// Token: 0x040026A2 RID: 9890
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040026A3 RID: 9891
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_Boolean_0;

		// Token: 0x040026A4 RID: 9892
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Public_Void_0;

		// Token: 0x040026A5 RID: 9893
		private static readonly IntPtr NativeMethodInfoPtr_ReadZStream_Public_Int32_IntPtr_Int32_0;

		// Token: 0x040026A6 RID: 9894
		private static readonly IntPtr NativeMethodInfoPtr_WriteZStream_Public_Void_IntPtr_Int32_0;

		// Token: 0x040026A7 RID: 9895
		private static readonly IntPtr NativeMethodInfoPtr_UnmanagedRead_Private_Static_Int32_IntPtr_Int32_IntPtr_0;

		// Token: 0x040026A8 RID: 9896
		private static readonly IntPtr NativeMethodInfoPtr_UnmanagedRead_Private_Int32_IntPtr_Int32_0;

		// Token: 0x040026A9 RID: 9897
		private static readonly IntPtr NativeMethodInfoPtr_UnmanagedWrite_Private_Static_Int32_IntPtr_Int32_IntPtr_0;

		// Token: 0x040026AA RID: 9898
		private static readonly IntPtr NativeMethodInfoPtr_UnmanagedWrite_Private_Int32_IntPtr_Int32_0;

		// Token: 0x040026AB RID: 9899
		private static readonly IntPtr NativeMethodInfoPtr_CheckResult_Private_Void_Int32_String_0;

		// Token: 0x040026AC RID: 9900
		private static readonly IntPtr NativeMethodInfoPtr_CreateZStream_Private_Static_SafeDeflateStreamHandle_CompressionMode_Boolean_UnmanagedReadOrWrite_IntPtr_0;

		// Token: 0x040026AD RID: 9901
		private static readonly IntPtr NativeMethodInfoPtr_CloseZStream_Private_Static_Int32_IntPtr_0;

		// Token: 0x040026AE RID: 9902
		private static readonly IntPtr NativeMethodInfoPtr_Flush_Private_Static_Int32_SafeDeflateStreamHandle_0;

		// Token: 0x040026AF RID: 9903
		private static readonly IntPtr NativeMethodInfoPtr_ReadZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0;

		// Token: 0x040026B0 RID: 9904
		private static readonly IntPtr NativeMethodInfoPtr_WriteZStream_Private_Static_Int32_SafeDeflateStreamHandle_IntPtr_Int32_0;

		// Token: 0x0200035C RID: 860
		public sealed class UnmanagedReadOrWrite : MulticastDelegate
		{
			// Token: 0x060031EF RID: 12783 RVA: 0x000FDF94 File Offset: 0x000FC194
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 564475, RefRangeEnd = 564476, XrefRangeStart = 564475, XrefRangeEnd = 564476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UnmanagedReadOrWrite(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeflateStreamNative.UnmanagedReadOrWrite>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.UnmanagedReadOrWrite.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060031F0 RID: 12784 RVA: 0x000FE00C File Offset: 0x000FC20C
			[CallerCount(0)]
			public unsafe int Invoke(IntPtr buffer, int length, IntPtr data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref buffer;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.UnmanagedReadOrWrite.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060031F1 RID: 12785 RVA: 0x000FE094 File Offset: 0x000FC294
			// Note: this type is marked as 'beforefieldinit'.
			static UnmanagedReadOrWrite()
			{
				Il2CppClassPointerStore<DeflateStreamNative.UnmanagedReadOrWrite>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "UnmanagedReadOrWrite");
				DeflateStreamNative.UnmanagedReadOrWrite.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative.UnmanagedReadOrWrite>.NativeClassPtr, 100669421);
				DeflateStreamNative.UnmanagedReadOrWrite.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative.UnmanagedReadOrWrite>.NativeClassPtr, 100669422);
			}

			// Token: 0x060031F2 RID: 12786 RVA: 0x00003A93 File Offset: 0x00001C93
			public UnmanagedReadOrWrite(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060031F3 RID: 12787 RVA: 0x000FE0D2 File Offset: 0x000FC2D2
			public static implicit operator DeflateStreamNative.UnmanagedReadOrWrite(Func<IntPtr, int, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<DeflateStreamNative.UnmanagedReadOrWrite>(A_0);
			}

			// Token: 0x060031F4 RID: 12788 RVA: 0x000FE0DA File Offset: 0x000FC2DA
			public static DeflateStreamNative.UnmanagedReadOrWrite operator +(DeflateStreamNative.UnmanagedReadOrWrite A_0, DeflateStreamNative.UnmanagedReadOrWrite A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DeflateStreamNative.UnmanagedReadOrWrite>();
			}

			// Token: 0x060031F5 RID: 12789 RVA: 0x000FE0E8 File Offset: 0x000FC2E8
			public static DeflateStreamNative.UnmanagedReadOrWrite operator -(DeflateStreamNative.UnmanagedReadOrWrite A_0, DeflateStreamNative.UnmanagedReadOrWrite A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DeflateStreamNative.UnmanagedReadOrWrite>();
				}
				return delegate2;
			}

			// Token: 0x040026B1 RID: 9905
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040026B2 RID: 9906
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Int32_IntPtr_Int32_IntPtr_0;
		}

		// Token: 0x0200035D RID: 861
		public sealed class SafeDeflateStreamHandle : SafeHandle
		{
			// Token: 0x17000F5A RID: 3930
			// (get) Token: 0x060031F6 RID: 12790 RVA: 0x000FE0FC File Offset: 0x000FC2FC
			public unsafe override bool IsInvalid
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619226, XrefRangeEnd = 619229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060031F7 RID: 12791 RVA: 0x000FE14C File Offset: 0x000FC34C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619229, XrefRangeEnd = 619232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SafeDeflateStreamHandle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060031F8 RID: 12792 RVA: 0x000FE198 File Offset: 0x000FC398
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619232, XrefRangeEnd = 619234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ReleaseHandle()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060031F9 RID: 12793 RVA: 0x000FE1E8 File Offset: 0x000FC3E8
			// Note: this type is marked as 'beforefieldinit'.
			static SafeDeflateStreamHandle()
			{
				Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeflateStreamNative>.NativeClassPtr, "SafeDeflateStreamHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr);
				DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr, 100669423);
				DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr, 100669424);
				DeflateStreamNative.SafeDeflateStreamHandle.NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeflateStreamNative.SafeDeflateStreamHandle>.NativeClassPtr, 100669425);
			}

			// Token: 0x060031FA RID: 12794 RVA: 0x00017ECF File Offset: 0x000160CF
			public SafeDeflateStreamHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040026B3 RID: 9907
			private static readonly IntPtr NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0;

			// Token: 0x040026B4 RID: 9908
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

			// Token: 0x040026B5 RID: 9909
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseHandle_Protected_Virtual_Boolean_0;
		}
	}
}
