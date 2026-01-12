using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AC RID: 172
	[StructLayout(2)]
	public struct ZipLocalFileHeader
	{
		// Token: 0x06000B7E RID: 2942 RVA: 0x00035CEC File Offset: 0x00033EEC
		[CallerCount(0)]
		public unsafe static bool TrySkipBlock(BinaryReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipLocalFileHeader.NativeMethodInfoPtr_TrySkipBlock_Public_Static_Boolean_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00035D44 File Offset: 0x00033F44
		// Note: this type is marked as 'beforefieldinit'.
		static ZipLocalFileHeader()
		{
			Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipLocalFileHeader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr);
			ZipLocalFileHeader.NativeFieldInfoPtr_DataDescriptorSignature = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, "DataDescriptorSignature");
			ZipLocalFileHeader.NativeFieldInfoPtr_SignatureConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, "SignatureConstant");
			ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToCrcFromHeaderStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, "OffsetToCrcFromHeaderStart");
			ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToBitFlagFromHeaderStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, "OffsetToBitFlagFromHeaderStart");
			ZipLocalFileHeader.NativeFieldInfoPtr_SizeOfLocalHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, "SizeOfLocalHeader");
			ZipLocalFileHeader.NativeMethodInfoPtr_TrySkipBlock_Public_Static_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, 100664491);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00035DEC File Offset: 0x00033FEC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ZipLocalFileHeader>.NativeClassPtr, ref this));
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00035E00 File Offset: 0x00034000
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00035E1E File Offset: 0x0003401E
		public unsafe static uint DataDescriptorSignature
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ZipLocalFileHeader.NativeFieldInfoPtr_DataDescriptorSignature, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipLocalFileHeader.NativeFieldInfoPtr_DataDescriptorSignature, (void*)(&value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00035E30 File Offset: 0x00034030
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00035E4E File Offset: 0x0003404E
		public unsafe static uint SignatureConstant
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ZipLocalFileHeader.NativeFieldInfoPtr_SignatureConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipLocalFileHeader.NativeFieldInfoPtr_SignatureConstant, (void*)(&value));
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00035E60 File Offset: 0x00034060
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00035E7E File Offset: 0x0003407E
		public unsafe static int OffsetToCrcFromHeaderStart
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToCrcFromHeaderStart, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToCrcFromHeaderStart, (void*)(&value));
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00035E90 File Offset: 0x00034090
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00035EAE File Offset: 0x000340AE
		public unsafe static int OffsetToBitFlagFromHeaderStart
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToBitFlagFromHeaderStart, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipLocalFileHeader.NativeFieldInfoPtr_OffsetToBitFlagFromHeaderStart, (void*)(&value));
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00035EC0 File Offset: 0x000340C0
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00035EDE File Offset: 0x000340DE
		public unsafe static int SizeOfLocalHeader
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipLocalFileHeader.NativeFieldInfoPtr_SizeOfLocalHeader, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipLocalFileHeader.NativeFieldInfoPtr_SizeOfLocalHeader, (void*)(&value));
			}
		}

		// Token: 0x04000820 RID: 2080
		private static readonly IntPtr NativeFieldInfoPtr_DataDescriptorSignature;

		// Token: 0x04000821 RID: 2081
		private static readonly IntPtr NativeFieldInfoPtr_SignatureConstant;

		// Token: 0x04000822 RID: 2082
		private static readonly IntPtr NativeFieldInfoPtr_OffsetToCrcFromHeaderStart;

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeFieldInfoPtr_OffsetToBitFlagFromHeaderStart;

		// Token: 0x04000824 RID: 2084
		private static readonly IntPtr NativeFieldInfoPtr_SizeOfLocalHeader;

		// Token: 0x04000825 RID: 2085
		private static readonly IntPtr NativeMethodInfoPtr_TrySkipBlock_Public_Static_Boolean_BinaryReader_0;
	}
}
