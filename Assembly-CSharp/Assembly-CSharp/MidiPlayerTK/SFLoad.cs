using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace MidiPlayerTK
{
	// Token: 0x020001B4 RID: 436
	public class SFLoad : Object
	{
		// Token: 0x06004E0D RID: 19981 RVA: 0x001A767C File Offset: 0x001A587C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183149, XrefRangeEnd = 183180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFLoad(string filename, SFFile.SfSource psource)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFLoad>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref psource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr__ctor_Public_Void_String_SfSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E0E RID: 19982 RVA: 0x001A76F4 File Offset: 0x001A58F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 183206, RefRangeEnd = 183208, XrefRangeStart = 183180, XrefRangeEnd = 183206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFLoad(Il2CppStructArray<byte> bytes, SFFile.SfSource psource)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFLoad>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref psource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_SfSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E0F RID: 19983 RVA: 0x001A776C File Offset: 0x001A596C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 183217, RefRangeEnd = 183232, XrefRangeStart = 183208, XrefRangeEnd = 183217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFChunk ReadChunk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ReadChunk_Private_SFChunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SFChunk>(intPtr3) : null;
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x001A77C4 File Offset: 0x001A59C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 183236, RefRangeEnd = 183238, XrefRangeStart = 183232, XrefRangeEnd = 183236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ReadId_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x001A7810 File Offset: 0x001A5A10
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 183242, RefRangeEnd = 183246, XrefRangeStart = 183238, XrefRangeEnd = 183242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ReadStr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ReadStr_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x001A785C File Offset: 0x001A5A5C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 183254, RefRangeEnd = 183273, XrefRangeStart = 183246, XrefRangeEnd = 183254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe File_Chunk_ID ChunkId(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ChunkId_Private_File_Chunk_ID_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004E13 RID: 19987 RVA: 0x001A78C4 File Offset: 0x001A5AC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 183334, RefRangeEnd = 183336, XrefRangeStart = 183273, XrefRangeEnd = 183334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFData LoadBody(long size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadBody_Private_SFData_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SFData>(intPtr3) : null;
			}
		}

		// Token: 0x06004E14 RID: 19988 RVA: 0x001A792C File Offset: 0x001A5B2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 183340, RefRangeEnd = 183343, XrefRangeStart = 183336, XrefRangeEnd = 183340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFChunk ReadListchunk()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ReadListchunk_Private_SFChunk_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SFChunk>(intPtr3) : null;
		}

		// Token: 0x06004E15 RID: 19989 RVA: 0x001A7984 File Offset: 0x001A5B84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183419, RefRangeEnd = 183420, XrefRangeStart = 183343, XrefRangeEnd = 183419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessInfo(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ProcessInfo_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E16 RID: 19990 RVA: 0x001A79D8 File Offset: 0x001A5BD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183447, RefRangeEnd = 183448, XrefRangeStart = 183420, XrefRangeEnd = 183447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSDta(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ProcessSDta_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E17 RID: 19991 RVA: 0x001A7A2C File Offset: 0x001A5C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 183448, XrefRangeEnd = 183455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int HelperPDta(File_Chunk_ID expid, uint reclen, out SFChunk chunk, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref expid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reclen;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_HelperPDta_Private_Int32_File_Chunk_ID_UInt32_byref_SFChunk_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			chunk = ((intPtr4 == 0) ? null : new SFChunk(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x001A7AE4 File Offset: 0x001A5CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183527, RefRangeEnd = 183528, XrefRangeStart = 183455, XrefRangeEnd = 183527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPDta(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ProcessPDta_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x001A7B38 File Offset: 0x001A5D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183564, RefRangeEnd = 183565, XrefRangeStart = 183528, XrefRangeEnd = 183564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadPHdr_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x001A7B8C File Offset: 0x001A5D8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183589, RefRangeEnd = 183590, XrefRangeStart = 183565, XrefRangeEnd = 183589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPBag(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadPBag_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x001A7BE0 File Offset: 0x001A5DE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183600, RefRangeEnd = 183601, XrefRangeStart = 183590, XrefRangeEnd = 183600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPMod(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadPMod_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x001A7C34 File Offset: 0x001A5E34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 183625, RefRangeEnd = 183628, XrefRangeStart = 183601, XrefRangeEnd = 183625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessModulator(HiMod m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_ProcessModulator_Private_Void_HiMod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x001A7C90 File Offset: 0x001A5E90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183643, RefRangeEnd = 183644, XrefRangeStart = 183628, XrefRangeEnd = 183643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPGen(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadPGen_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1E RID: 19998 RVA: 0x001A7CE4 File Offset: 0x001A5EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183680, RefRangeEnd = 183681, XrefRangeStart = 183644, XrefRangeEnd = 183680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadIHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadIHdr_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E1F RID: 19999 RVA: 0x001A7D38 File Offset: 0x001A5F38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183706, RefRangeEnd = 183707, XrefRangeStart = 183681, XrefRangeEnd = 183706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadIBag(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadIBag_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x001A7D8C File Offset: 0x001A5F8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183716, RefRangeEnd = 183717, XrefRangeStart = 183707, XrefRangeEnd = 183716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadIMod(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadIMod_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E21 RID: 20001 RVA: 0x001A7DE0 File Offset: 0x001A5FE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183731, RefRangeEnd = 183732, XrefRangeStart = 183717, XrefRangeEnd = 183731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadIGen(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadIGen_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E22 RID: 20002 RVA: 0x001A7E34 File Offset: 0x001A6034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183770, RefRangeEnd = 183771, XrefRangeStart = 183732, XrefRangeEnd = 183770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadSHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_LoadSHdr_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E23 RID: 20003 RVA: 0x001A7E88 File Offset: 0x001A6088
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183825, RefRangeEnd = 183826, XrefRangeStart = 183771, XrefRangeEnd = 183825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupPreset(SFData sf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_FixupPreset_Private_Void_SFData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E24 RID: 20004 RVA: 0x001A7EE4 File Offset: 0x001A60E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 183999, RefRangeEnd = 184000, XrefRangeStart = 183826, XrefRangeEnd = 183999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupInstrument(SFData sf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_FixupInstrument_Private_Void_SFData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E25 RID: 20005 RVA: 0x001A7F40 File Offset: 0x001A6140
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 184013, RefRangeEnd = 184014, XrefRangeStart = 184000, XrefRangeEnd = 184013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixupSample(SFData sf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sf);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFLoad.NativeMethodInfoPtr_FixupSample_Private_Void_SFData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x001A7F9C File Offset: 0x001A619C
		// Note: this type is marked as 'beforefieldinit'.
		static SFLoad()
		{
			Il2CppClassPointerStore<SFLoad>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFLoad");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFLoad>.NativeClassPtr);
			SFLoad.NativeFieldInfoPtr_SfData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, "SfData");
			SFLoad.NativeFieldInfoPtr_fd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, "fd");
			SFLoad.NativeMethodInfoPtr__ctor_Public_Void_String_SfSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675992);
			SFLoad.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_SfSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675993);
			SFLoad.NativeMethodInfoPtr_ReadChunk_Private_SFChunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675994);
			SFLoad.NativeMethodInfoPtr_ReadId_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675995);
			SFLoad.NativeMethodInfoPtr_ReadStr_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675996);
			SFLoad.NativeMethodInfoPtr_ChunkId_Private_File_Chunk_ID_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675997);
			SFLoad.NativeMethodInfoPtr_LoadBody_Private_SFData_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675998);
			SFLoad.NativeMethodInfoPtr_ReadListchunk_Private_SFChunk_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100675999);
			SFLoad.NativeMethodInfoPtr_ProcessInfo_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676000);
			SFLoad.NativeMethodInfoPtr_ProcessSDta_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676001);
			SFLoad.NativeMethodInfoPtr_HelperPDta_Private_Int32_File_Chunk_ID_UInt32_byref_SFChunk_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676002);
			SFLoad.NativeMethodInfoPtr_ProcessPDta_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676003);
			SFLoad.NativeMethodInfoPtr_LoadPHdr_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676004);
			SFLoad.NativeMethodInfoPtr_LoadPBag_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676005);
			SFLoad.NativeMethodInfoPtr_LoadPMod_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676006);
			SFLoad.NativeMethodInfoPtr_ProcessModulator_Private_Void_HiMod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676007);
			SFLoad.NativeMethodInfoPtr_LoadPGen_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676008);
			SFLoad.NativeMethodInfoPtr_LoadIHdr_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676009);
			SFLoad.NativeMethodInfoPtr_LoadIBag_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676010);
			SFLoad.NativeMethodInfoPtr_LoadIMod_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676011);
			SFLoad.NativeMethodInfoPtr_LoadIGen_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676012);
			SFLoad.NativeMethodInfoPtr_LoadSHdr_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676013);
			SFLoad.NativeMethodInfoPtr_FixupPreset_Private_Void_SFData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676014);
			SFLoad.NativeMethodInfoPtr_FixupInstrument_Private_Void_SFData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676015);
			SFLoad.NativeMethodInfoPtr_FixupSample_Private_Void_SFData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFLoad>.NativeClassPtr, 100676016);
		}

		// Token: 0x06004E27 RID: 20007 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFLoad(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06004E28 RID: 20008 RVA: 0x001A81E8 File Offset: 0x001A63E8
		// (set) Token: 0x06004E29 RID: 20009 RVA: 0x001A821C File Offset: 0x001A641C
		public unsafe SFData SfData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFLoad.NativeFieldInfoPtr_SfData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFLoad.NativeFieldInfoPtr_SfData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06004E2A RID: 20010 RVA: 0x001A8244 File Offset: 0x001A6444
		// (set) Token: 0x06004E2B RID: 20011 RVA: 0x001A8278 File Offset: 0x001A6478
		public unsafe BinaryReader fd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFLoad.NativeFieldInfoPtr_fd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFLoad.NativeFieldInfoPtr_fd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FFC RID: 16380
		private static readonly IntPtr NativeFieldInfoPtr_SfData;

		// Token: 0x04003FFD RID: 16381
		private static readonly IntPtr NativeFieldInfoPtr_fd;

		// Token: 0x04003FFE RID: 16382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SfSource_0;

		// Token: 0x04003FFF RID: 16383
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_SfSource_0;

		// Token: 0x04004000 RID: 16384
		private static readonly IntPtr NativeMethodInfoPtr_ReadChunk_Private_SFChunk_0;

		// Token: 0x04004001 RID: 16385
		private static readonly IntPtr NativeMethodInfoPtr_ReadId_Private_String_0;

		// Token: 0x04004002 RID: 16386
		private static readonly IntPtr NativeMethodInfoPtr_ReadStr_Private_String_0;

		// Token: 0x04004003 RID: 16387
		private static readonly IntPtr NativeMethodInfoPtr_ChunkId_Private_File_Chunk_ID_String_0;

		// Token: 0x04004004 RID: 16388
		private static readonly IntPtr NativeMethodInfoPtr_LoadBody_Private_SFData_Int64_0;

		// Token: 0x04004005 RID: 16389
		private static readonly IntPtr NativeMethodInfoPtr_ReadListchunk_Private_SFChunk_0;

		// Token: 0x04004006 RID: 16390
		private static readonly IntPtr NativeMethodInfoPtr_ProcessInfo_Private_Void_Int32_0;

		// Token: 0x04004007 RID: 16391
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSDta_Private_Void_Int32_0;

		// Token: 0x04004008 RID: 16392
		private static readonly IntPtr NativeMethodInfoPtr_HelperPDta_Private_Int32_File_Chunk_ID_UInt32_byref_SFChunk_Int32_0;

		// Token: 0x04004009 RID: 16393
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPDta_Private_Void_Int32_0;

		// Token: 0x0400400A RID: 16394
		private static readonly IntPtr NativeMethodInfoPtr_LoadPHdr_Private_Void_Int32_0;

		// Token: 0x0400400B RID: 16395
		private static readonly IntPtr NativeMethodInfoPtr_LoadPBag_Private_Void_Int32_0;

		// Token: 0x0400400C RID: 16396
		private static readonly IntPtr NativeMethodInfoPtr_LoadPMod_Private_Void_Int32_0;

		// Token: 0x0400400D RID: 16397
		private static readonly IntPtr NativeMethodInfoPtr_ProcessModulator_Private_Void_HiMod_0;

		// Token: 0x0400400E RID: 16398
		private static readonly IntPtr NativeMethodInfoPtr_LoadPGen_Private_Void_Int32_0;

		// Token: 0x0400400F RID: 16399
		private static readonly IntPtr NativeMethodInfoPtr_LoadIHdr_Private_Void_Int32_0;

		// Token: 0x04004010 RID: 16400
		private static readonly IntPtr NativeMethodInfoPtr_LoadIBag_Private_Void_Int32_0;

		// Token: 0x04004011 RID: 16401
		private static readonly IntPtr NativeMethodInfoPtr_LoadIMod_Private_Void_Int32_0;

		// Token: 0x04004012 RID: 16402
		private static readonly IntPtr NativeMethodInfoPtr_LoadIGen_Private_Void_Int32_0;

		// Token: 0x04004013 RID: 16403
		private static readonly IntPtr NativeMethodInfoPtr_LoadSHdr_Private_Void_Int32_0;

		// Token: 0x04004014 RID: 16404
		private static readonly IntPtr NativeMethodInfoPtr_FixupPreset_Private_Void_SFData_0;

		// Token: 0x04004015 RID: 16405
		private static readonly IntPtr NativeMethodInfoPtr_FixupInstrument_Private_Void_SFData_0;

		// Token: 0x04004016 RID: 16406
		private static readonly IntPtr NativeMethodInfoPtr_FixupSample_Private_Void_SFData_0;
	}
}
