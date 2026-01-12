using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace MidiPlayerTK
{
	// Token: 0x02000302 RID: 770
	public class SFSave : Object
	{
		// Token: 0x06008CBD RID: 36029 RVA: 0x002E61E8 File Offset: 0x002E43E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324807, RefRangeEnd = 324808, XrefRangeStart = 324785, XrefRangeEnd = 324807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SFSave(string fileName, SFData sf, SFFile.SfSource psource)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SFSave>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref psource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr__ctor_Public_Void_String_SFData_SfSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CBE RID: 36030 RVA: 0x002E6278 File Offset: 0x002E4478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324808, XrefRangeEnd = 324812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ChnkIdStr(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_ChnkIdStr_Private_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06008CBF RID: 36031 RVA: 0x002E62D8 File Offset: 0x002E44D8
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 324822, RefRangeEnd = 324839, XrefRangeStart = 324812, XrefRangeEnd = 324822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteChunk(File_Chunk_ID id, uint size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_WriteChunk_Private_Void_File_Chunk_ID_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CC0 RID: 36032 RVA: 0x002E6340 File Offset: 0x002E4540
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 324847, RefRangeEnd = 324851, XrefRangeStart = 324839, XrefRangeEnd = 324847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteId(File_Chunk_ID id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_WriteId_Private_Void_File_Chunk_ID_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008CC1 RID: 36033 RVA: 0x002E6394 File Offset: 0x002E4594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324851, XrefRangeEnd = 324855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStr(string var)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(var);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_WriteStr_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008CC2 RID: 36034 RVA: 0x002E63F0 File Offset: 0x002E45F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 324860, RefRangeEnd = 324866, XrefRangeStart = 324855, XrefRangeEnd = 324860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteStrSize(string var, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(var);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_WriteStrSize_Private_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CC3 RID: 36035 RVA: 0x002E645C File Offset: 0x002E465C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324866, RefRangeEnd = 324867, XrefRangeStart = 324866, XrefRangeEnd = 324866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteZero(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_WriteZero_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008CC4 RID: 36036 RVA: 0x002E64B0 File Offset: 0x002E46B0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 324868, RefRangeEnd = 324883, XrefRangeStart = 324867, XrefRangeEnd = 324868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChunkSize(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_ChunkSize_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008CC5 RID: 36037 RVA: 0x002E6504 File Offset: 0x002E4704
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 324995, RefRangeEnd = 324996, XrefRangeStart = 324883, XrefRangeEnd = 324995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveBody()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveBody_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008CC6 RID: 36038 RVA: 0x002E6548 File Offset: 0x002E4748
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325054, RefRangeEnd = 325055, XrefRangeStart = 324996, XrefRangeEnd = 325054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveInfo(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveInfo_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CC7 RID: 36039 RVA: 0x002E65AC File Offset: 0x002E47AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325055, XrefRangeEnd = 325057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveSDta(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveSDta_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CC8 RID: 36040 RVA: 0x002E6610 File Offset: 0x002E4810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325286, RefRangeEnd = 325287, XrefRangeStart = 325057, XrefRangeEnd = 325286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ProcessPDta(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_ProcessPDta_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CC9 RID: 36041 RVA: 0x002E6674 File Offset: 0x002E4874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325287, XrefRangeEnd = 325289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void zero_namestr(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_zero_namestr_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06008CCA RID: 36042 RVA: 0x002E66D0 File Offset: 0x002E48D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325294, RefRangeEnd = 325295, XrefRangeStart = 325289, XrefRangeEnd = 325294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SavePHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SavePHdr_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CCB RID: 36043 RVA: 0x002E6734 File Offset: 0x002E4934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325297, RefRangeEnd = 325298, XrefRangeStart = 325295, XrefRangeEnd = 325297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SavePBAG(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SavePBAG_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CCC RID: 36044 RVA: 0x002E6798 File Offset: 0x002E4998
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325301, RefRangeEnd = 325302, XrefRangeStart = 325298, XrefRangeEnd = 325301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SavePMod(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SavePMod_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CCD RID: 36045 RVA: 0x002E67FC File Offset: 0x002E49FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325309, RefRangeEnd = 325310, XrefRangeStart = 325302, XrefRangeEnd = 325309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SavePGen(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SavePGen_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CCE RID: 36046 RVA: 0x002E6860 File Offset: 0x002E4A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325317, RefRangeEnd = 325318, XrefRangeStart = 325310, XrefRangeEnd = 325317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveIHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveIHdr_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CCF RID: 36047 RVA: 0x002E68C4 File Offset: 0x002E4AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325320, RefRangeEnd = 325321, XrefRangeStart = 325318, XrefRangeEnd = 325320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveIBag(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveIBag_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CD0 RID: 36048 RVA: 0x002E6928 File Offset: 0x002E4B28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325324, RefRangeEnd = 325325, XrefRangeStart = 325321, XrefRangeEnd = 325324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveIMod(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveIMod_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CD1 RID: 36049 RVA: 0x002E698C File Offset: 0x002E4B8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325333, RefRangeEnd = 325334, XrefRangeStart = 325325, XrefRangeEnd = 325333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveIGen(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveIGen_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CD2 RID: 36050 RVA: 0x002E69F0 File Offset: 0x002E4BF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325342, RefRangeEnd = 325343, XrefRangeStart = 325334, XrefRangeEnd = 325342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SaveSHdr(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SFSave.NativeMethodInfoPtr_SaveSHdr_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06008CD3 RID: 36051 RVA: 0x002E6A54 File Offset: 0x002E4C54
		// Note: this type is marked as 'beforefieldinit'.
		static SFSave()
		{
			Il2CppClassPointerStore<SFSave>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "SFSave");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SFSave>.NativeClassPtr);
			SFSave.NativeFieldInfoPtr_SfData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFSave>.NativeClassPtr, "SfData");
			SFSave.NativeFieldInfoPtr_fd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SFSave>.NativeClassPtr, "fd");
			SFSave.NativeMethodInfoPtr__ctor_Public_Void_String_SFData_SfSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685304);
			SFSave.NativeMethodInfoPtr_ChnkIdStr_Private_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685305);
			SFSave.NativeMethodInfoPtr_WriteChunk_Private_Void_File_Chunk_ID_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685306);
			SFSave.NativeMethodInfoPtr_WriteId_Private_Void_File_Chunk_ID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685307);
			SFSave.NativeMethodInfoPtr_WriteStr_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685308);
			SFSave.NativeMethodInfoPtr_WriteStrSize_Private_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685309);
			SFSave.NativeMethodInfoPtr_WriteZero_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685310);
			SFSave.NativeMethodInfoPtr_ChunkSize_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685311);
			SFSave.NativeMethodInfoPtr_SaveBody_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685312);
			SFSave.NativeMethodInfoPtr_SaveInfo_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685313);
			SFSave.NativeMethodInfoPtr_SaveSDta_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685314);
			SFSave.NativeMethodInfoPtr_ProcessPDta_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685315);
			SFSave.NativeMethodInfoPtr_zero_namestr_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685316);
			SFSave.NativeMethodInfoPtr_SavePHdr_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685317);
			SFSave.NativeMethodInfoPtr_SavePBAG_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685318);
			SFSave.NativeMethodInfoPtr_SavePMod_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685319);
			SFSave.NativeMethodInfoPtr_SavePGen_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685320);
			SFSave.NativeMethodInfoPtr_SaveIHdr_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685321);
			SFSave.NativeMethodInfoPtr_SaveIBag_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685322);
			SFSave.NativeMethodInfoPtr_SaveIMod_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685323);
			SFSave.NativeMethodInfoPtr_SaveIGen_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685324);
			SFSave.NativeMethodInfoPtr_SaveSHdr_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SFSave>.NativeClassPtr, 100685325);
		}

		// Token: 0x06008CD4 RID: 36052 RVA: 0x00003C40 File Offset: 0x00001E40
		public SFSave(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001BF6 RID: 7158
		// (get) Token: 0x06008CD5 RID: 36053 RVA: 0x002E6C64 File Offset: 0x002E4E64
		// (set) Token: 0x06008CD6 RID: 36054 RVA: 0x002E6C98 File Offset: 0x002E4E98
		public unsafe SFData SfData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFSave.NativeFieldInfoPtr_SfData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SFData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFSave.NativeFieldInfoPtr_SfData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001BF7 RID: 7159
		// (get) Token: 0x06008CD7 RID: 36055 RVA: 0x002E6CC0 File Offset: 0x002E4EC0
		// (set) Token: 0x06008CD8 RID: 36056 RVA: 0x002E6CF4 File Offset: 0x002E4EF4
		public unsafe BinaryWriter fd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFSave.NativeFieldInfoPtr_fd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SFSave.NativeFieldInfoPtr_fd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007195 RID: 29077
		private static readonly IntPtr NativeFieldInfoPtr_SfData;

		// Token: 0x04007196 RID: 29078
		private static readonly IntPtr NativeFieldInfoPtr_fd;

		// Token: 0x04007197 RID: 29079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_SFData_SfSource_0;

		// Token: 0x04007198 RID: 29080
		private static readonly IntPtr NativeMethodInfoPtr_ChnkIdStr_Private_String_Int32_0;

		// Token: 0x04007199 RID: 29081
		private static readonly IntPtr NativeMethodInfoPtr_WriteChunk_Private_Void_File_Chunk_ID_UInt32_0;

		// Token: 0x0400719A RID: 29082
		private static readonly IntPtr NativeMethodInfoPtr_WriteId_Private_Void_File_Chunk_ID_0;

		// Token: 0x0400719B RID: 29083
		private static readonly IntPtr NativeMethodInfoPtr_WriteStr_Private_Void_String_0;

		// Token: 0x0400719C RID: 29084
		private static readonly IntPtr NativeMethodInfoPtr_WriteStrSize_Private_Void_String_Int32_0;

		// Token: 0x0400719D RID: 29085
		private static readonly IntPtr NativeMethodInfoPtr_WriteZero_Private_Void_Int32_0;

		// Token: 0x0400719E RID: 29086
		private static readonly IntPtr NativeMethodInfoPtr_ChunkSize_Private_Void_Int32_0;

		// Token: 0x0400719F RID: 29087
		private static readonly IntPtr NativeMethodInfoPtr_SaveBody_Private_Void_0;

		// Token: 0x040071A0 RID: 29088
		private static readonly IntPtr NativeMethodInfoPtr_SaveInfo_Private_Int32_Int32_0;

		// Token: 0x040071A1 RID: 29089
		private static readonly IntPtr NativeMethodInfoPtr_SaveSDta_Private_Int32_Int32_0;

		// Token: 0x040071A2 RID: 29090
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPDta_Private_Int32_Int32_0;

		// Token: 0x040071A3 RID: 29091
		private static readonly IntPtr NativeMethodInfoPtr_zero_namestr_Private_Void_String_0;

		// Token: 0x040071A4 RID: 29092
		private static readonly IntPtr NativeMethodInfoPtr_SavePHdr_Private_Int32_Int32_0;

		// Token: 0x040071A5 RID: 29093
		private static readonly IntPtr NativeMethodInfoPtr_SavePBAG_Private_Int32_Int32_0;

		// Token: 0x040071A6 RID: 29094
		private static readonly IntPtr NativeMethodInfoPtr_SavePMod_Private_Int32_Int32_0;

		// Token: 0x040071A7 RID: 29095
		private static readonly IntPtr NativeMethodInfoPtr_SavePGen_Private_Int32_Int32_0;

		// Token: 0x040071A8 RID: 29096
		private static readonly IntPtr NativeMethodInfoPtr_SaveIHdr_Private_Int32_Int32_0;

		// Token: 0x040071A9 RID: 29097
		private static readonly IntPtr NativeMethodInfoPtr_SaveIBag_Private_Int32_Int32_0;

		// Token: 0x040071AA RID: 29098
		private static readonly IntPtr NativeMethodInfoPtr_SaveIMod_Private_Int32_Int32_0;

		// Token: 0x040071AB RID: 29099
		private static readonly IntPtr NativeMethodInfoPtr_SaveIGen_Private_Int32_Int32_0;

		// Token: 0x040071AC RID: 29100
		private static readonly IntPtr NativeMethodInfoPtr_SaveSHdr_Private_Int32_Int32_0;
	}
}
