using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AA RID: 170
	[StructLayout(2)]
	public struct Zip64EndOfCentralDirectoryLocator
	{
		// Token: 0x06000B70 RID: 2928 RVA: 0x00035964 File Offset: 0x00033B64
		[CallerCount(0)]
		public unsafe static bool TryReadBlock(BinaryReader reader, out Zip64EndOfCentralDirectoryLocator zip64EOCDLocator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &zip64EOCDLocator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64EndOfCentralDirectoryLocator.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryLocator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000359D0 File Offset: 0x00033BD0
		// Note: this type is marked as 'beforefieldinit'.
		static Zip64EndOfCentralDirectoryLocator()
		{
			Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "Zip64EndOfCentralDirectoryLocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr);
			Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SignatureConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, "SignatureConstant");
			Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SizeOfBlockWithoutSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, "SizeOfBlockWithoutSignature");
			Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_NumberOfDiskWithZip64EOCD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, "NumberOfDiskWithZip64EOCD");
			Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_OffsetOfZip64EOCD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, "OffsetOfZip64EOCD");
			Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_TotalNumberOfDisks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, "TotalNumberOfDisks");
			Zip64EndOfCentralDirectoryLocator.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryLocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, 100664489);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00035A78 File Offset: 0x00033C78
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Zip64EndOfCentralDirectoryLocator>.NativeClassPtr, ref this));
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00035A8C File Offset: 0x00033C8C
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x00035AAA File Offset: 0x00033CAA
		public unsafe static uint SignatureConstant
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SignatureConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SignatureConstant, (void*)(&value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00035ABC File Offset: 0x00033CBC
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00035ADA File Offset: 0x00033CDA
		public unsafe static int SizeOfBlockWithoutSignature
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SizeOfBlockWithoutSignature, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64EndOfCentralDirectoryLocator.NativeFieldInfoPtr_SizeOfBlockWithoutSignature, (void*)(&value));
			}
		}

		// Token: 0x04000802 RID: 2050
		private static readonly IntPtr NativeFieldInfoPtr_SignatureConstant;

		// Token: 0x04000803 RID: 2051
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfBlockWithoutSignature;

		// Token: 0x04000804 RID: 2052
		private static readonly IntPtr NativeFieldInfoPtr_NumberOfDiskWithZip64EOCD;

		// Token: 0x04000805 RID: 2053
		private static readonly IntPtr NativeFieldInfoPtr_OffsetOfZip64EOCD;

		// Token: 0x04000806 RID: 2054
		private static readonly IntPtr NativeFieldInfoPtr_TotalNumberOfDisks;

		// Token: 0x04000807 RID: 2055
		private static readonly IntPtr NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_Zip64EndOfCentralDirectoryLocator_0;

		// Token: 0x04000808 RID: 2056
		[FieldOffset(0)]
		public uint NumberOfDiskWithZip64EOCD;

		// Token: 0x04000809 RID: 2057
		[FieldOffset(8)]
		public ulong OffsetOfZip64EOCD;

		// Token: 0x0400080A RID: 2058
		[FieldOffset(16)]
		public uint TotalNumberOfDisks;
	}
}
