using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AB RID: 171
	[StructLayout(2)]
	public struct Zip64EndOfCentralDirectoryRecord
	{
		// Token: 0x06000B77 RID: 2935 RVA: 0x00035AEC File Offset: 0x00033CEC
		[CallerCount(0)]
		public unsafe static bool TryReadBlock(BinaryReader reader, out Zip64EndOfCentralDirectoryRecord zip64EOCDRecord)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &zip64EOCDRecord;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64EndOfCentralDirectoryRecord.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryRecord_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00035B58 File Offset: 0x00033D58
		// Note: this type is marked as 'beforefieldinit'.
		static Zip64EndOfCentralDirectoryRecord()
		{
			Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "Zip64EndOfCentralDirectoryRecord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr);
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_SignatureConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "SignatureConstant");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NormalSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "NormalSize");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_SizeOfThisRecord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "SizeOfThisRecord");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_VersionMadeBy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "VersionMadeBy");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_VersionNeededToExtract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "VersionNeededToExtract");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NumberOfThisDisk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "NumberOfThisDisk");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NumberOfDiskWithStartOfCD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "NumberOfDiskWithStartOfCD");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NumberOfEntriesOnThisDisk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "NumberOfEntriesOnThisDisk");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NumberOfEntriesTotal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "NumberOfEntriesTotal");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_SizeOfCentralDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "SizeOfCentralDirectory");
			Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_OffsetOfCentralDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, "OffsetOfCentralDirectory");
			Zip64EndOfCentralDirectoryRecord.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, 100664490);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x00035C78 File Offset: 0x00033E78
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryRecord>.NativeClassPtr, ref this));
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00035C8C File Offset: 0x00033E8C
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x00035CAA File Offset: 0x00033EAA
		public unsafe static uint SignatureConstant
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_SignatureConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_SignatureConstant, (void*)(&value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00035CBC File Offset: 0x00033EBC
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00035CDA File Offset: 0x00033EDA
		public unsafe static ulong NormalSize
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NormalSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64EndOfCentralDirectoryRecord.NativeFieldInfoPtr_NormalSize, (void*)(&value));
			}
		}

		// Token: 0x0400080B RID: 2059
		private static readonly IntPtr NativeFieldInfoPtr_SignatureConstant;

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeFieldInfoPtr_NormalSize;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfThisRecord;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeFieldInfoPtr_VersionMadeBy;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeFieldInfoPtr_VersionNeededToExtract;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfThisDisk;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfDiskWithStartOfCD;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfEntriesOnThisDisk;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfEntriesTotal;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfCentralDirectory;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeFieldInfoPtr_OffsetOfCentralDirectory;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryRecord_0;

		// Token: 0x04000817 RID: 2071
		[FieldOffset(0)]
		public ulong SizeOfThisRecord;

		// Token: 0x04000818 RID: 2072
		[FieldOffset(8)]
		public ushort VersionMadeBy;

		// Token: 0x04000819 RID: 2073
		[FieldOffset(10)]
		public ushort VersionNeededToExtract;

		// Token: 0x0400081A RID: 2074
		[FieldOffset(12)]
		public uint NumberOfThisDisk;

		// Token: 0x0400081B RID: 2075
		[FieldOffset(16)]
		public uint NumberOfDiskWithStartOfCD;

		// Token: 0x0400081C RID: 2076
		[FieldOffset(24)]
		public ulong NumberOfEntriesOnThisDisk;

		// Token: 0x0400081D RID: 2077
		[FieldOffset(32)]
		public ulong NumberOfEntriesTotal;

		// Token: 0x0400081E RID: 2078
		[FieldOffset(40)]
		public ulong SizeOfCentralDirectory;

		// Token: 0x0400081F RID: 2079
		[FieldOffset(48)]
		public ulong OffsetOfCentralDirectory;
	}
}
