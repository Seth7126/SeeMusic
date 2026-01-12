using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AE RID: 174
	public sealed class ZipEndOfCentralDirectoryBlock : ValueType
	{
		// Token: 0x06000BB7 RID: 2999 RVA: 0x00036764 File Offset: 0x00034964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1041008, XrefRangeEnd = 1041009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryReadBlock(BinaryReader reader, out ZipEndOfCentralDirectoryBlock eocdBlock)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ZipEndOfCentralDirectoryBlock.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipEndOfCentralDirectoryBlock_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			eocdBlock = ((intPtr4 == 0) ? null : new ZipEndOfCentralDirectoryBlock(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000367EC File Offset: 0x000349EC
		// Note: this type is marked as 'beforefieldinit'.
		static ZipEndOfCentralDirectoryBlock()
		{
			Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipEndOfCentralDirectoryBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr);
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SignatureConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "SignatureConstant");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfBlockWithoutSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "SizeOfBlockWithoutSignature");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_Signature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "Signature");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfThisDisk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "NumberOfThisDisk");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfTheDiskWithTheStartOfTheCentralDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "NumberOfTheDiskWithTheStartOfTheCentralDirectory");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectoryOnThisDisk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "NumberOfEntriesInTheCentralDirectoryOnThisDisk");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "NumberOfEntriesInTheCentralDirectory");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfCentralDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "SizeOfCentralDirectory");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber");
			ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_ArchiveComment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, "ArchiveComment");
			ZipEndOfCentralDirectoryBlock.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipEndOfCentralDirectoryBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr, 100664493);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00002827 File Offset: 0x00000A27
		public ZipEndOfCentralDirectoryBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000368F8 File Offset: 0x00034AF8
		public ZipEndOfCentralDirectoryBlock()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZipEndOfCentralDirectoryBlock>.NativeClassPtr))
		{
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0003690C File Offset: 0x00034B0C
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x0003692A File Offset: 0x00034B2A
		public unsafe static uint SignatureConstant
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SignatureConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SignatureConstant, (void*)(&value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0003693C File Offset: 0x00034B3C
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x0003695A File Offset: 0x00034B5A
		public unsafe static int SizeOfBlockWithoutSignature
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfBlockWithoutSignature, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfBlockWithoutSignature, (void*)(&value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0003696C File Offset: 0x00034B6C
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00036994 File Offset: 0x00034B94
		public unsafe uint Signature
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_Signature);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_Signature)) = value;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x000369B8 File Offset: 0x00034BB8
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x000369E0 File Offset: 0x00034BE0
		public unsafe ushort NumberOfThisDisk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfThisDisk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfThisDisk)) = value;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00036A04 File Offset: 0x00034C04
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00036A2C File Offset: 0x00034C2C
		public unsafe ushort NumberOfTheDiskWithTheStartOfTheCentralDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfTheDiskWithTheStartOfTheCentralDirectory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfTheDiskWithTheStartOfTheCentralDirectory)) = value;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00036A50 File Offset: 0x00034C50
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00036A78 File Offset: 0x00034C78
		public unsafe ushort NumberOfEntriesInTheCentralDirectoryOnThisDisk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectoryOnThisDisk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectoryOnThisDisk)) = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00036A9C File Offset: 0x00034C9C
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00036AC4 File Offset: 0x00034CC4
		public unsafe ushort NumberOfEntriesInTheCentralDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectory)) = value;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00036AE8 File Offset: 0x00034CE8
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x00036B10 File Offset: 0x00034D10
		public unsafe uint SizeOfCentralDirectory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfCentralDirectory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_SizeOfCentralDirectory)) = value;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00036B34 File Offset: 0x00034D34
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x00036B5C File Offset: 0x00034D5C
		public unsafe uint OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber)) = value;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00036B80 File Offset: 0x00034D80
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00036BB4 File Offset: 0x00034DB4
		public unsafe Il2CppStructArray<byte> ArchiveComment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_ArchiveComment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipEndOfCentralDirectoryBlock.NativeFieldInfoPtr_ArchiveComment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeFieldInfoPtr_SignatureConstant;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfBlockWithoutSignature;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeFieldInfoPtr_Signature;

		// Token: 0x0400083E RID: 2110
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfThisDisk;

		// Token: 0x0400083F RID: 2111
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfTheDiskWithTheStartOfTheCentralDirectory;

		// Token: 0x04000840 RID: 2112
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectoryOnThisDisk;

		// Token: 0x04000841 RID: 2113
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfEntriesInTheCentralDirectory;

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfCentralDirectory;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeFieldInfoPtr_OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeFieldInfoPtr_ArchiveComment;

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipEndOfCentralDirectoryBlock_0;
	}
}
