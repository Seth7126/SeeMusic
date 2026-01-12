using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000050 RID: 80
	public class MP4FileProcessing : Object
	{
		// Token: 0x06000641 RID: 1601 RVA: 0x0001E450 File Offset: 0x0001C650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054002, XrefRangeEnd = 1054027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ManualResetEvent ProcessFileAsync(string filePath, bool keepBackup, MP4FileProcessing.Options options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepBackup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(options));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ProcessFileAsync_Public_Static_ManualResetEvent_String_Boolean_Options_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr3) : null;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001E4E0 File Offset: 0x0001C6E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1054065, RefRangeEnd = 1054067, XrefRangeStart = 1054027, XrefRangeEnd = 1054065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessFile(string filePath, bool keepBackup, MP4FileProcessing.Options options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keepBackup;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(options));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_Boolean_Options_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001E568 File Offset: 0x0001C768
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054112, RefRangeEnd = 1054113, XrefRangeStart = 1054067, XrefRangeEnd = 1054112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ProcessFile(string srcPath, string dstPath, MP4FileProcessing.Options options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(srcPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dstPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(options));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_String_Options_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001E5F8 File Offset: 0x0001C7F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054113, XrefRangeEnd = 1054128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MP4FileProcessing(MP4FileProcessing.Options options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(options));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr__ctor_Public_Void_Options_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001E660 File Offset: 0x0001C860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054222, RefRangeEnd = 1054223, XrefRangeStart = 1054128, XrefRangeEnd = 1054222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Process(Stream srcStream, Stream dstStream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srcStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstStream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_Process_Public_Boolean_Stream_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1054237, RefRangeEnd = 1054240, XrefRangeStart = 1054223, XrefRangeEnd = 1054237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001E724 File Offset: 0x0001C924
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1054256, RefRangeEnd = 1054260, XrefRangeStart = 1054240, XrefRangeEnd = 1054256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MP4FileProcessing.Chunk GetFirstChunkOfType(uint id, List<MP4FileProcessing.Chunk> chunks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chunks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_GetFirstChunkOfType_Private_Static_Chunk_UInt32_List_1_Chunk_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MP4FileProcessing.Chunk>(intPtr3) : null;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001E798 File Offset: 0x0001C998
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054262, RefRangeEnd = 1054263, XrefRangeStart = 1054260, XrefRangeEnd = 1054262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MP4FileProcessing.Chunk> ReadChildChunks(MP4FileProcessing.Chunk parentChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentChunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MP4FileProcessing.Chunk>>(intPtr3) : null;
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001E808 File Offset: 0x0001CA08
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1054274, RefRangeEnd = 1054279, XrefRangeStart = 1054263, XrefRangeEnd = 1054274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MP4FileProcessing.Chunk> ReadChildChunks(long chunkEndPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chunkEndPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MP4FileProcessing.Chunk>>(intPtr3) : null;
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001E870 File Offset: 0x0001CA70
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1054285, RefRangeEnd = 1054292, XrefRangeStart = 1054279, XrefRangeEnd = 1054285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MP4FileProcessing.Chunk ReadChunkHeader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadChunkHeader_Private_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MP4FileProcessing.Chunk>(intPtr3) : null;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001E8C8 File Offset: 0x0001CAC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054292, XrefRangeEnd = 1054295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ChunkContainsChildChunkWithId(MP4FileProcessing.Chunk chunk, uint id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ChunkContainsChildChunkWithId_Private_Boolean_Chunk_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001E944 File Offset: 0x0001CB44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054295, XrefRangeEnd = 1054356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ChunkDesc(MP4FileProcessing.Chunk chunk)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ChunkDesc_Private_Static_String_Chunk_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001E998 File Offset: 0x0001CB98
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1054358, RefRangeEnd = 1054363, XrefRangeStart = 1054356, XrefRangeEnd = 1054358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunk(MP4FileProcessing.Chunk chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_Private_Void_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001E9F4 File Offset: 0x0001CBF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054365, RefRangeEnd = 1054366, XrefRangeStart = 1054363, XrefRangeEnd = 1054365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyChunkHeader(MP4FileProcessing.Chunk chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_CopyChunkHeader_Private_Void_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001EA50 File Offset: 0x0001CC50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054366, XrefRangeEnd = 1054370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InjectChunkHeader(MP4FileProcessing.Chunk chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunkHeader_Private_Void_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001EAAC File Offset: 0x0001CCAC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1054375, RefRangeEnd = 1054388, XrefRangeStart = 1054370, XrefRangeEnd = 1054375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyBytes(long numBytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numBytes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_CopyBytes_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001EB00 File Offset: 0x0001CD00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1054392, RefRangeEnd = 1054395, XrefRangeStart = 1054388, XrefRangeEnd = 1054392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteZeros(long numBytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numBytes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteZeros_Private_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001EB54 File Offset: 0x0001CD54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1054457, RefRangeEnd = 1054459, XrefRangeStart = 1054395, XrefRangeEnd = 1054457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint WriteChunkRecursive_moov(MP4FileProcessing.Chunk parentChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentChunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunkRecursive_moov_Private_UInt32_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001EBBC File Offset: 0x0001CDBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054471, RefRangeEnd = 1054472, XrefRangeStart = 1054459, XrefRangeEnd = 1054471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsVideoTrack(MP4FileProcessing.Chunk trackChunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(trackChunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_IsVideoTrack_Private_Boolean_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x0001EC24 File Offset: 0x0001CE24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054490, RefRangeEnd = 1054491, XrefRangeStart = 1054472, XrefRangeEnd = 1054490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunk_stco(MP4FileProcessing.Chunk chunk, uint mdatByteOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mdatByteOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_stco_Private_Void_Chunk_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001EC90 File Offset: 0x0001CE90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054506, RefRangeEnd = 1054507, XrefRangeStart = 1054491, XrefRangeEnd = 1054506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunk_co64_from_stco(MP4FileProcessing.Chunk chunk, uint mdatByteOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mdatByteOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_co64_from_stco_Private_Void_Chunk_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001ECFC File Offset: 0x0001CEFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054519, RefRangeEnd = 1054520, XrefRangeStart = 1054507, XrefRangeEnd = 1054519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunk_co64(MP4FileProcessing.Chunk chunk, uint mdatByteOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mdatByteOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_co64_Private_Void_Chunk_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001ED68 File Offset: 0x0001CF68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054530, RefRangeEnd = 1054531, XrefRangeStart = 1054520, XrefRangeEnd = 1054530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunkStub_co64_from_stco(MP4FileProcessing.Chunk chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunkStub_co64_from_stco_Private_UInt32_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001EDD0 File Offset: 0x0001CFD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054589, RefRangeEnd = 1054590, XrefRangeStart = 1054531, XrefRangeEnd = 1054589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint WriteChunk_stsd(MP4FileProcessing.Chunk chunk)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_stsd_Private_UInt32_Chunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001EE38 File Offset: 0x0001D038
		[CallerCount(0)]
		public unsafe static MP4FileProcessing.StereoMode_st3d Convert(StereoPacking mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_Convert_Private_Static_StereoMode_st3d_StereoPacking_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001EE8C File Offset: 0x0001D08C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054597, RefRangeEnd = 1054598, XrefRangeStart = 1054590, XrefRangeEnd = 1054597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_st3d(MP4FileProcessing.StereoMode_st3d stereoMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stereoMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_st3d_Private_UInt32_StereoMode_st3d_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054614, RefRangeEnd = 1054615, XrefRangeStart = 1054598, XrefRangeEnd = 1054614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_sv3d(SphericalVideoLayout layout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_sv3d_Private_UInt32_SphericalVideoLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001EF54 File Offset: 0x0001D154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054645, RefRangeEnd = 1054646, XrefRangeStart = 1054615, XrefRangeEnd = 1054645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_uuid_GoogleSphericalVideoV1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_uuid_GoogleSphericalVideoV1_Private_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001EFA4 File Offset: 0x0001D1A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054667, RefRangeEnd = 1054668, XrefRangeStart = 1054646, XrefRangeEnd = 1054667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_svhd(string toolname)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(toolname);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_svhd_Private_UInt32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001F00C File Offset: 0x0001D20C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054713, RefRangeEnd = 1054714, XrefRangeStart = 1054668, XrefRangeEnd = 1054713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_proj(SphericalVideoLayout layout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_proj_Private_UInt32_SphericalVideoLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001F070 File Offset: 0x0001D270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054714, XrefRangeEnd = 1054730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_prhd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_prhd_Private_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001F0C0 File Offset: 0x0001D2C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054730, XrefRangeEnd = 1054747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint InjectChunk_equi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_equi_Private_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001F110 File Offset: 0x0001D310
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1054749, RefRangeEnd = 1054759, XrefRangeStart = 1054747, XrefRangeEnd = 1054749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OverwriteChunkSize(MP4FileProcessing.Chunk chunk, long writePosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref writePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_OverwriteChunkSize_Private_Void_Chunk_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001F17C File Offset: 0x0001D37C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054767, RefRangeEnd = 1054768, XrefRangeStart = 1054759, XrefRangeEnd = 1054767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort ReadUInt16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadUInt16_Private_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001F1CC File Offset: 0x0001D3CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1054776, RefRangeEnd = 1054783, XrefRangeStart = 1054768, XrefRangeEnd = 1054776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint ReadUInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadUInt32_Private_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001F21C File Offset: 0x0001D41C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054791, RefRangeEnd = 1054792, XrefRangeStart = 1054783, XrefRangeEnd = 1054791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong ReadUInt64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ReadUInt64_Private_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001F26C File Offset: 0x0001D46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054792, XrefRangeEnd = 1054799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteUInt16(ushort value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteUInt16_Private_Void_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1054804, RefRangeEnd = 1054815, XrefRangeStart = 1054799, XrefRangeEnd = 1054804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunkId(uint id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteChunkId_Private_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001F314 File Offset: 0x0001D514
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 1054822, RefRangeEnd = 1054863, XrefRangeStart = 1054815, XrefRangeEnd = 1054822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteUInt32(uint value, bool isBigEndian = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBigEndian;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteUInt32_Private_Void_UInt32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001F37C File Offset: 0x0001D57C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1054870, RefRangeEnd = 1054882, XrefRangeStart = 1054863, XrefRangeEnd = 1054870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteUInt64(ulong value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_WriteUInt64_Private_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001F3D0 File Offset: 0x0001D5D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054905, RefRangeEnd = 1054906, XrefRangeStart = 1054882, XrefRangeEnd = 1054905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ChunkIdToString(uint id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ChunkIdToString_Private_Static_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0001F420 File Offset: 0x0001D620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054906, XrefRangeEnd = 1054910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ChunkId(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_ChunkId_Private_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001F478 File Offset: 0x0001D678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054910, XrefRangeEnd = 1054914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLog(string message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.NativeMethodInfoPtr_DebugLog_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
		// Note: this type is marked as 'beforefieldinit'.
		static MP4FileProcessing()
		{
			Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "MP4FileProcessing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr);
			MP4FileProcessing.NativeFieldInfoPtr_ChunkHeaderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "ChunkHeaderSize");
			MP4FileProcessing.NativeFieldInfoPtr_ExtendedChunkHeaderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "ExtendedChunkHeaderSize");
			MP4FileProcessing.NativeFieldInfoPtr_CopyBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "CopyBufferSize");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_moov = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_moov");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_mdat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_mdat");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_cmov = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_cmov");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_trak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_trak");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_mdia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_mdia");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_hdlr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_hdlr");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_minf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_minf");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_stbl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_stbl");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_stco = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_stco");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_co64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_co64");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_stsd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_stsd");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_avc1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_avc1");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_hev1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_hev1");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_hvc1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_hvc1");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_st3d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_st3d");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_uuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_uuid");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_sv3d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_sv3d");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_svhd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_svhd");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_proj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_proj");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_prhd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_prhd");
			MP4FileProcessing.NativeFieldInfoPtr_Atom_equi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Atom_equi");
			MP4FileProcessing.NativeFieldInfoPtr__reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_reader");
			MP4FileProcessing.NativeFieldInfoPtr__writeFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_writeFile");
			MP4FileProcessing.NativeFieldInfoPtr__options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_options");
			MP4FileProcessing.NativeFieldInfoPtr__requires64BitOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_requires64BitOffsets");
			MP4FileProcessing.NativeFieldInfoPtr__offsetChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_offsetChunks");
			MP4FileProcessing.NativeFieldInfoPtr__offsetUpgradeChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "_offsetUpgradeChunks");
			MP4FileProcessing.NativeMethodInfoPtr_ProcessFileAsync_Public_Static_ManualResetEvent_String_Boolean_Options_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663992);
			MP4FileProcessing.NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_Boolean_Options_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663993);
			MP4FileProcessing.NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_String_Options_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663994);
			MP4FileProcessing.NativeMethodInfoPtr__ctor_Public_Void_Options_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663995);
			MP4FileProcessing.NativeMethodInfoPtr_Process_Public_Boolean_Stream_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663996);
			MP4FileProcessing.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663997);
			MP4FileProcessing.NativeMethodInfoPtr_GetFirstChunkOfType_Private_Static_Chunk_UInt32_List_1_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663998);
			MP4FileProcessing.NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100663999);
			MP4FileProcessing.NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664000);
			MP4FileProcessing.NativeMethodInfoPtr_ReadChunkHeader_Private_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664001);
			MP4FileProcessing.NativeMethodInfoPtr_ChunkContainsChildChunkWithId_Private_Boolean_Chunk_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664002);
			MP4FileProcessing.NativeMethodInfoPtr_ChunkDesc_Private_Static_String_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664003);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_Private_Void_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664004);
			MP4FileProcessing.NativeMethodInfoPtr_CopyChunkHeader_Private_Void_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664005);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunkHeader_Private_Void_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664006);
			MP4FileProcessing.NativeMethodInfoPtr_CopyBytes_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664007);
			MP4FileProcessing.NativeMethodInfoPtr_WriteZeros_Private_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664008);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunkRecursive_moov_Private_UInt32_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664009);
			MP4FileProcessing.NativeMethodInfoPtr_IsVideoTrack_Private_Boolean_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664010);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_stco_Private_Void_Chunk_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664011);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_co64_from_stco_Private_Void_Chunk_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664012);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_co64_Private_Void_Chunk_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664013);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunkStub_co64_from_stco_Private_UInt32_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664014);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunk_stsd_Private_UInt32_Chunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664015);
			MP4FileProcessing.NativeMethodInfoPtr_Convert_Private_Static_StereoMode_st3d_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664016);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_st3d_Private_UInt32_StereoMode_st3d_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664017);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_sv3d_Private_UInt32_SphericalVideoLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664018);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_uuid_GoogleSphericalVideoV1_Private_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664019);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_svhd_Private_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664020);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_proj_Private_UInt32_SphericalVideoLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664021);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_prhd_Private_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664022);
			MP4FileProcessing.NativeMethodInfoPtr_InjectChunk_equi_Private_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664023);
			MP4FileProcessing.NativeMethodInfoPtr_OverwriteChunkSize_Private_Void_Chunk_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664024);
			MP4FileProcessing.NativeMethodInfoPtr_ReadUInt16_Private_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664025);
			MP4FileProcessing.NativeMethodInfoPtr_ReadUInt32_Private_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664026);
			MP4FileProcessing.NativeMethodInfoPtr_ReadUInt64_Private_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664027);
			MP4FileProcessing.NativeMethodInfoPtr_WriteUInt16_Private_Void_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664028);
			MP4FileProcessing.NativeMethodInfoPtr_WriteChunkId_Private_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664029);
			MP4FileProcessing.NativeMethodInfoPtr_WriteUInt32_Private_Void_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664030);
			MP4FileProcessing.NativeMethodInfoPtr_WriteUInt64_Private_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664031);
			MP4FileProcessing.NativeMethodInfoPtr_ChunkIdToString_Private_Static_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664032);
			MP4FileProcessing.NativeMethodInfoPtr_ChunkId_Private_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664033);
			MP4FileProcessing.NativeMethodInfoPtr_DebugLog_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, 100664034);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0000714F File Offset: 0x0000534F
		public MP4FileProcessing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001FAA8 File Offset: 0x0001DCA8
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0001FAC6 File Offset: 0x0001DCC6
		public unsafe static int ChunkHeaderSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_ChunkHeaderSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_ChunkHeaderSize, (void*)(&value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001FAD8 File Offset: 0x0001DCD8
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0001FAF6 File Offset: 0x0001DCF6
		public unsafe static int ExtendedChunkHeaderSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_ExtendedChunkHeaderSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_ExtendedChunkHeaderSize, (void*)(&value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001FB08 File Offset: 0x0001DD08
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0001FB26 File Offset: 0x0001DD26
		public unsafe static int CopyBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_CopyBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_CopyBufferSize, (void*)(&value));
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001FB38 File Offset: 0x0001DD38
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001FB56 File Offset: 0x0001DD56
		public unsafe static uint Atom_moov
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_moov, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_moov, (void*)(&value));
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001FB68 File Offset: 0x0001DD68
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0001FB86 File Offset: 0x0001DD86
		public unsafe static uint Atom_mdat
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_mdat, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_mdat, (void*)(&value));
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001FB98 File Offset: 0x0001DD98
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0001FBB6 File Offset: 0x0001DDB6
		public unsafe static uint Atom_cmov
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_cmov, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_cmov, (void*)(&value));
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0001FBE6 File Offset: 0x0001DDE6
		public unsafe static uint Atom_trak
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_trak, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_trak, (void*)(&value));
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0001FBF8 File Offset: 0x0001DDF8
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0001FC16 File Offset: 0x0001DE16
		public unsafe static uint Atom_mdia
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_mdia, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_mdia, (void*)(&value));
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001FC28 File Offset: 0x0001DE28
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0001FC46 File Offset: 0x0001DE46
		public unsafe static uint Atom_hdlr
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hdlr, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hdlr, (void*)(&value));
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001FC58 File Offset: 0x0001DE58
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0001FC76 File Offset: 0x0001DE76
		public unsafe static uint Atom_minf
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_minf, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_minf, (void*)(&value));
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001FC88 File Offset: 0x0001DE88
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001FCA6 File Offset: 0x0001DEA6
		public unsafe static uint Atom_stbl
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stbl, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stbl, (void*)(&value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001FCB8 File Offset: 0x0001DEB8
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x0001FCD6 File Offset: 0x0001DED6
		public unsafe static uint Atom_stco
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stco, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stco, (void*)(&value));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0001FCE8 File Offset: 0x0001DEE8
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0001FD06 File Offset: 0x0001DF06
		public unsafe static uint Atom_co64
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_co64, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_co64, (void*)(&value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001FD18 File Offset: 0x0001DF18
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0001FD36 File Offset: 0x0001DF36
		public unsafe static uint Atom_stsd
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stsd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_stsd, (void*)(&value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0001FD48 File Offset: 0x0001DF48
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0001FD66 File Offset: 0x0001DF66
		public unsafe static uint Atom_avc1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_avc1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_avc1, (void*)(&value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0001FD78 File Offset: 0x0001DF78
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0001FD96 File Offset: 0x0001DF96
		public unsafe static uint Atom_hev1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hev1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hev1, (void*)(&value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0001FDC6 File Offset: 0x0001DFC6
		public unsafe static uint Atom_hvc1
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hvc1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_hvc1, (void*)(&value));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0001FDD8 File Offset: 0x0001DFD8
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0001FDF6 File Offset: 0x0001DFF6
		public unsafe static uint Atom_st3d
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_st3d, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_st3d, (void*)(&value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001FE08 File Offset: 0x0001E008
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0001FE26 File Offset: 0x0001E026
		public unsafe static uint Atom_uuid
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_uuid, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_uuid, (void*)(&value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0001FE38 File Offset: 0x0001E038
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001FE56 File Offset: 0x0001E056
		public unsafe static uint Atom_sv3d
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_sv3d, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_sv3d, (void*)(&value));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0001FE68 File Offset: 0x0001E068
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001FE86 File Offset: 0x0001E086
		public unsafe static uint Atom_svhd
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_svhd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_svhd, (void*)(&value));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0001FE98 File Offset: 0x0001E098
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0001FEB6 File Offset: 0x0001E0B6
		public unsafe static uint Atom_proj
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_proj, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_proj, (void*)(&value));
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001FEC8 File Offset: 0x0001E0C8
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0001FEE6 File Offset: 0x0001E0E6
		public unsafe static uint Atom_prhd
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_prhd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_prhd, (void*)(&value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0001FEF8 File Offset: 0x0001E0F8
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0001FF16 File Offset: 0x0001E116
		public unsafe static uint Atom_equi
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_equi, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MP4FileProcessing.NativeFieldInfoPtr_Atom_equi, (void*)(&value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0001FF28 File Offset: 0x0001E128
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0001FF5C File Offset: 0x0001E15C
		public unsafe BinaryReader _reader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__reader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__reader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001FF84 File Offset: 0x0001E184
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0001FFB8 File Offset: 0x0001E1B8
		public unsafe Stream _writeFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__writeFile);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__writeFile), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001FFE0 File Offset: 0x0001E1E0
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x00020012 File Offset: 0x0001E212
		public MP4FileProcessing.Options _options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__options);
				return new MP4FileProcessing.Options(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__options), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x00020048 File Offset: 0x0001E248
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00020070 File Offset: 0x0001E270
		public unsafe bool _requires64BitOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__requires64BitOffsets);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__requires64BitOffsets)) = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00020094 File Offset: 0x0001E294
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x000200C8 File Offset: 0x0001E2C8
		public unsafe List<MP4FileProcessing.Chunk> _offsetChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__offsetChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MP4FileProcessing.Chunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__offsetChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x000200F0 File Offset: 0x0001E2F0
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00020124 File Offset: 0x0001E324
		public unsafe List<MP4FileProcessing.Chunk> _offsetUpgradeChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__offsetUpgradeChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MP4FileProcessing.Chunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.NativeFieldInfoPtr__offsetUpgradeChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeFieldInfoPtr_ChunkHeaderSize;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeFieldInfoPtr_ExtendedChunkHeaderSize;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeFieldInfoPtr_CopyBufferSize;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_Atom_moov;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_Atom_mdat;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_Atom_cmov;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_Atom_trak;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_Atom_mdia;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeFieldInfoPtr_Atom_hdlr;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeFieldInfoPtr_Atom_minf;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeFieldInfoPtr_Atom_stbl;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeFieldInfoPtr_Atom_stco;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeFieldInfoPtr_Atom_co64;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeFieldInfoPtr_Atom_stsd;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeFieldInfoPtr_Atom_avc1;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeFieldInfoPtr_Atom_hev1;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeFieldInfoPtr_Atom_hvc1;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeFieldInfoPtr_Atom_st3d;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_Atom_uuid;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_Atom_sv3d;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_Atom_svhd;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_Atom_proj;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_Atom_prhd;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_Atom_equi;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr__reader;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr__writeFile;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr__options;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr__requires64BitOffsets;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr__offsetChunks;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr__offsetUpgradeChunks;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_ProcessFileAsync_Public_Static_ManualResetEvent_String_Boolean_Options_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_Boolean_Options_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_ProcessFile_Public_Static_Boolean_String_String_Options_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Options_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Boolean_Stream_Stream_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstChunkOfType_Private_Static_Chunk_UInt32_List_1_Chunk_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Chunk_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_ReadChildChunks_Private_List_1_Chunk_Int64_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_ReadChunkHeader_Private_Chunk_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_ChunkContainsChildChunkWithId_Private_Boolean_Chunk_UInt32_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_ChunkDesc_Private_Static_String_Chunk_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_Private_Void_Chunk_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_CopyChunkHeader_Private_Void_Chunk_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunkHeader_Private_Void_Chunk_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_CopyBytes_Private_Void_Int64_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_WriteZeros_Private_Void_Int64_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunkRecursive_moov_Private_UInt32_Chunk_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_IsVideoTrack_Private_Boolean_Chunk_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_stco_Private_Void_Chunk_UInt32_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_co64_from_stco_Private_Void_Chunk_UInt32_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_co64_Private_Void_Chunk_UInt32_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunkStub_co64_from_stco_Private_UInt32_Chunk_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_stsd_Private_UInt32_Chunk_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Private_Static_StereoMode_st3d_StereoPacking_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_st3d_Private_UInt32_StereoMode_st3d_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_sv3d_Private_UInt32_SphericalVideoLayout_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_uuid_GoogleSphericalVideoV1_Private_UInt32_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_svhd_Private_UInt32_String_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_proj_Private_UInt32_SphericalVideoLayout_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_prhd_Private_UInt32_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_InjectChunk_equi_Private_UInt32_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_OverwriteChunkSize_Private_Void_Chunk_Int64_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt16_Private_UInt16_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt32_Private_UInt32_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_ReadUInt64_Private_UInt64_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_WriteUInt16_Private_Void_UInt16_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunkId_Private_Void_UInt32_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_WriteUInt32_Private_Void_UInt32_Boolean_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_WriteUInt64_Private_Void_UInt64_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_ChunkIdToString_Private_Static_String_UInt32_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_ChunkId_Private_Static_UInt32_String_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_DebugLog_Private_Static_Void_String_0;

		// Token: 0x02000051 RID: 81
		public sealed class Options : ValueType
		{
			// Token: 0x060006AA RID: 1706 RVA: 0x0002014C File Offset: 0x0001E34C
			[CallerCount(0)]
			public unsafe bool HasOptions()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.Options.NativeMethodInfoPtr_HasOptions_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x000201A4 File Offset: 0x0001E3A4
			[CallerCount(0)]
			public unsafe bool RequiresProcessing()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.Options.NativeMethodInfoPtr_RequiresProcessing_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006AC RID: 1708 RVA: 0x000201FC File Offset: 0x0001E3FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053983, XrefRangeEnd = 1053984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ResetOptions()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.Options.NativeMethodInfoPtr_ResetOptions_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006AD RID: 1709 RVA: 0x00020244 File Offset: 0x0001E444
			// Note: this type is marked as 'beforefieldinit'.
			static Options()
			{
				Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Options");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr);
				MP4FileProcessing.Options.NativeFieldInfoPtr_applyFastStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "applyFastStart");
				MP4FileProcessing.Options.NativeFieldInfoPtr_applyStereoMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "applyStereoMode");
				MP4FileProcessing.Options.NativeFieldInfoPtr_stereoMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "stereoMode");
				MP4FileProcessing.Options.NativeFieldInfoPtr_applySphericalVideoLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "applySphericalVideoLayout");
				MP4FileProcessing.Options.NativeFieldInfoPtr_sphericalVideoLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "sphericalVideoLayout");
				MP4FileProcessing.Options.NativeFieldInfoPtr_applyMoveCaptureFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "applyMoveCaptureFile");
				MP4FileProcessing.Options.NativeFieldInfoPtr_finalCaptureFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, "finalCaptureFilePath");
				MP4FileProcessing.Options.NativeMethodInfoPtr_HasOptions_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, 100664036);
				MP4FileProcessing.Options.NativeMethodInfoPtr_RequiresProcessing_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, 100664037);
				MP4FileProcessing.Options.NativeMethodInfoPtr_ResetOptions_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, 100664038);
			}

			// Token: 0x060006AE RID: 1710 RVA: 0x00020337 File Offset: 0x0001E537
			public Options(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060006AF RID: 1711 RVA: 0x00020340 File Offset: 0x0001E540
			public Options()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr))
			{
			}

			// Token: 0x17000252 RID: 594
			// (get) Token: 0x060006B0 RID: 1712 RVA: 0x00020354 File Offset: 0x0001E554
			// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0002037C File Offset: 0x0001E57C
			public unsafe bool applyFastStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyFastStart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyFastStart)) = value;
				}
			}

			// Token: 0x17000253 RID: 595
			// (get) Token: 0x060006B2 RID: 1714 RVA: 0x000203A0 File Offset: 0x0001E5A0
			// (set) Token: 0x060006B3 RID: 1715 RVA: 0x000203C8 File Offset: 0x0001E5C8
			public unsafe bool applyStereoMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyStereoMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyStereoMode)) = value;
				}
			}

			// Token: 0x17000254 RID: 596
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x000203EC File Offset: 0x0001E5EC
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00020414 File Offset: 0x0001E614
			public unsafe StereoPacking stereoMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_stereoMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_stereoMode)) = value;
				}
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00020438 File Offset: 0x0001E638
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00020460 File Offset: 0x0001E660
			public unsafe bool applySphericalVideoLayout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applySphericalVideoLayout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applySphericalVideoLayout)) = value;
				}
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00020484 File Offset: 0x0001E684
			// (set) Token: 0x060006B9 RID: 1721 RVA: 0x000204AC File Offset: 0x0001E6AC
			public unsafe SphericalVideoLayout sphericalVideoLayout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_sphericalVideoLayout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_sphericalVideoLayout)) = value;
				}
			}

			// Token: 0x17000257 RID: 599
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x000204D0 File Offset: 0x0001E6D0
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x000204F8 File Offset: 0x0001E6F8
			public unsafe bool applyMoveCaptureFile
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyMoveCaptureFile);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_applyMoveCaptureFile)) = value;
				}
			}

			// Token: 0x17000258 RID: 600
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x0002051C File Offset: 0x0001E71C
			// (set) Token: 0x060006BD RID: 1725 RVA: 0x00020545 File Offset: 0x0001E745
			public unsafe string finalCaptureFilePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_finalCaptureFilePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Options.NativeFieldInfoPtr_finalCaptureFilePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400053B RID: 1339
			private static readonly IntPtr NativeFieldInfoPtr_applyFastStart;

			// Token: 0x0400053C RID: 1340
			private static readonly IntPtr NativeFieldInfoPtr_applyStereoMode;

			// Token: 0x0400053D RID: 1341
			private static readonly IntPtr NativeFieldInfoPtr_stereoMode;

			// Token: 0x0400053E RID: 1342
			private static readonly IntPtr NativeFieldInfoPtr_applySphericalVideoLayout;

			// Token: 0x0400053F RID: 1343
			private static readonly IntPtr NativeFieldInfoPtr_sphericalVideoLayout;

			// Token: 0x04000540 RID: 1344
			private static readonly IntPtr NativeFieldInfoPtr_applyMoveCaptureFile;

			// Token: 0x04000541 RID: 1345
			private static readonly IntPtr NativeFieldInfoPtr_finalCaptureFilePath;

			// Token: 0x04000542 RID: 1346
			private static readonly IntPtr NativeMethodInfoPtr_HasOptions_Public_Boolean_0;

			// Token: 0x04000543 RID: 1347
			private static readonly IntPtr NativeMethodInfoPtr_RequiresProcessing_Public_Boolean_0;

			// Token: 0x04000544 RID: 1348
			private static readonly IntPtr NativeMethodInfoPtr_ResetOptions_Public_Void_0;
		}

		// Token: 0x02000052 RID: 82
		public class Chunk : Object
		{
			// Token: 0x060006BE RID: 1726 RVA: 0x0002056C File Offset: 0x0001E76C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Chunk()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.Chunk.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006BF RID: 1727 RVA: 0x000205B8 File Offset: 0x0001E7B8
			// Note: this type is marked as 'beforefieldinit'.
			static Chunk()
			{
				Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "Chunk");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr);
				MP4FileProcessing.Chunk.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, "id");
				MP4FileProcessing.Chunk.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, "size");
				MP4FileProcessing.Chunk.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, "offset");
				MP4FileProcessing.Chunk.NativeFieldInfoPtr_headerSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, "headerSize");
				MP4FileProcessing.Chunk.NativeFieldInfoPtr_writeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, "writeOffset");
				MP4FileProcessing.Chunk.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.Chunk>.NativeClassPtr, 100664039);
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x0000714F File Offset: 0x0000534F
			public Chunk(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000259 RID: 601
			// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0002065C File Offset: 0x0001E85C
			// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00020684 File Offset: 0x0001E884
			public unsafe uint id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x1700025A RID: 602
			// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000206A8 File Offset: 0x0001E8A8
			// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000206D0 File Offset: 0x0001E8D0
			public unsafe long size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x1700025B RID: 603
			// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000206F4 File Offset: 0x0001E8F4
			// (set) Token: 0x060006C6 RID: 1734 RVA: 0x0002071C File Offset: 0x0001E91C
			public unsafe long offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_offset)) = value;
				}
			}

			// Token: 0x1700025C RID: 604
			// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00020740 File Offset: 0x0001E940
			// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00020768 File Offset: 0x0001E968
			public unsafe long headerSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_headerSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_headerSize)) = value;
				}
			}

			// Token: 0x1700025D RID: 605
			// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0002078C File Offset: 0x0001E98C
			// (set) Token: 0x060006CA RID: 1738 RVA: 0x000207B4 File Offset: 0x0001E9B4
			public unsafe long writeOffset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_writeOffset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.Chunk.NativeFieldInfoPtr_writeOffset)) = value;
				}
			}

			// Token: 0x04000545 RID: 1349
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000546 RID: 1350
			private static readonly IntPtr NativeFieldInfoPtr_size;

			// Token: 0x04000547 RID: 1351
			private static readonly IntPtr NativeFieldInfoPtr_offset;

			// Token: 0x04000548 RID: 1352
			private static readonly IntPtr NativeFieldInfoPtr_headerSize;

			// Token: 0x04000549 RID: 1353
			private static readonly IntPtr NativeFieldInfoPtr_writeOffset;

			// Token: 0x0400054A RID: 1354
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000053 RID: 83
		public enum StereoMode_st3d
		{
			// Token: 0x0400054C RID: 1356
			Monoscopic,
			// Token: 0x0400054D RID: 1357
			Stereoscopic_TopBottom,
			// Token: 0x0400054E RID: 1358
			Stereoscopic_LeftRight,
			// Token: 0x0400054F RID: 1359
			Stereoscopic_Custom,
			// Token: 0x04000550 RID: 1360
			Stereoscopic_RightLeft
		}

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.MP4FileProcessing/<>c__DisplayClass32_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique : Object
		{
			// Token: 0x060006CB RID: 1739 RVA: 0x000207D8 File Offset: 0x0001E9D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006CC RID: 1740 RVA: 0x00020824 File Offset: 0x0001EA24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053984, XrefRangeEnd = 1054002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ProcessFileAsync_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeMethodInfoPtr__ProcessFileAsync_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006CD RID: 1741 RVA: 0x00020868 File Offset: 0x0001EA68
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique()
			{
				Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MP4FileProcessing>.NativeClassPtr, "<>c__DisplayClass32_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr);
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_filePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, "filePath");
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_keepBackup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, "keepBackup");
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, "options");
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_syncEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, "syncEvent");
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, 100664040);
				MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeMethodInfoPtr__ProcessFileAsync_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique>.NativeClassPtr, 100664041);
			}

			// Token: 0x060006CE RID: 1742 RVA: 0x0000714F File Offset: 0x0000534F
			public ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700025E RID: 606
			// (get) Token: 0x060006CF RID: 1743 RVA: 0x0002090C File Offset: 0x0001EB0C
			// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00020935 File Offset: 0x0001EB35
			public unsafe string filePath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_filePath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_filePath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700025F RID: 607
			// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0002095C File Offset: 0x0001EB5C
			// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00020984 File Offset: 0x0001EB84
			public unsafe bool keepBackup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_keepBackup);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_keepBackup)) = value;
				}
			}

			// Token: 0x17000260 RID: 608
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x000209A8 File Offset: 0x0001EBA8
			// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000209DA File Offset: 0x0001EBDA
			public MP4FileProcessing.Options options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_options);
					return new MP4FileProcessing.Options(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_options), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MP4FileProcessing.Options>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000261 RID: 609
			// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00020A10 File Offset: 0x0001EC10
			// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00020A44 File Offset: 0x0001EC44
			public unsafe ManualResetEvent syncEvent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_syncEvent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MP4FileProcessing.ObjectCompilerGeneratedNPrivateSealedStfiBokeOpopMasyUnique.NativeFieldInfoPtr_syncEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000551 RID: 1361
			private static readonly IntPtr NativeFieldInfoPtr_filePath;

			// Token: 0x04000552 RID: 1362
			private static readonly IntPtr NativeFieldInfoPtr_keepBackup;

			// Token: 0x04000553 RID: 1363
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04000554 RID: 1364
			private static readonly IntPtr NativeFieldInfoPtr_syncEvent;

			// Token: 0x04000555 RID: 1365
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000556 RID: 1366
			private static readonly IntPtr NativeMethodInfoPtr__ProcessFileAsync_b__0_Internal_Void_0;
		}
	}
}
