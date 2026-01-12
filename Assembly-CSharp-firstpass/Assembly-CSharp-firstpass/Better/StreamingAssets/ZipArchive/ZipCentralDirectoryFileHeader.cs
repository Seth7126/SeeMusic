using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AD RID: 173
	public sealed class ZipCentralDirectoryFileHeader : ValueType
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x00035EF0 File Offset: 0x000340F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040974, XrefRangeEnd = 1041008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryReadBlock(BinaryReader reader, out ZipCentralDirectoryFileHeader header)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ZipCentralDirectoryFileHeader.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipCentralDirectoryFileHeader_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			header = ((intPtr4 == 0) ? null : new ZipCentralDirectoryFileHeader(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00035F78 File Offset: 0x00034178
		// Note: this type is marked as 'beforefieldinit'.
		static ZipCentralDirectoryFileHeader()
		{
			Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipCentralDirectoryFileHeader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr);
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_SignatureConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "SignatureConstant");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeByCompatibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "VersionMadeByCompatibility");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeBySpecification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "VersionMadeBySpecification");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionNeededToExtract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "VersionNeededToExtract");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_GeneralPurposeBitFlag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "GeneralPurposeBitFlag");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressionMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "CompressionMethod");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_LastModified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "LastModified");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Crc32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "Crc32");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "CompressedSize");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_UncompressedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "UncompressedSize");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FilenameLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "FilenameLength");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFieldLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "ExtraFieldLength");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileCommentLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "FileCommentLength");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_DiskNumberStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "DiskNumberStart");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_InternalFileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "InternalFileAttributes");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExternalFileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "ExternalFileAttributes");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_RelativeOffsetOfLocalHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "RelativeOffsetOfLocalHeader");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Filename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "Filename");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileComment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "FileComment");
			ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, "ExtraFields");
			ZipCentralDirectoryFileHeader.NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipCentralDirectoryFileHeader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr, 100664492);
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00002827 File Offset: 0x00000A27
		public ZipCentralDirectoryFileHeader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0003614C File Offset: 0x0003434C
		public ZipCentralDirectoryFileHeader()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZipCentralDirectoryFileHeader>.NativeClassPtr))
		{
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00036160 File Offset: 0x00034360
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x0003617E File Offset: 0x0003437E
		public unsafe static uint SignatureConstant
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_SignatureConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_SignatureConstant, (void*)(&value));
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00036190 File Offset: 0x00034390
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x000361B8 File Offset: 0x000343B8
		public unsafe byte VersionMadeByCompatibility
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeByCompatibility);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeByCompatibility)) = value;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x000361DC File Offset: 0x000343DC
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00036204 File Offset: 0x00034404
		public unsafe byte VersionMadeBySpecification
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeBySpecification);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionMadeBySpecification)) = value;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00036228 File Offset: 0x00034428
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00036250 File Offset: 0x00034450
		public unsafe ushort VersionNeededToExtract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionNeededToExtract);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_VersionNeededToExtract)) = value;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00036274 File Offset: 0x00034474
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x0003629C File Offset: 0x0003449C
		public unsafe ushort GeneralPurposeBitFlag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_GeneralPurposeBitFlag);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_GeneralPurposeBitFlag)) = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x000362C0 File Offset: 0x000344C0
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x000362E8 File Offset: 0x000344E8
		public unsafe ushort CompressionMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressionMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressionMethod)) = value;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0003630C File Offset: 0x0003450C
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00036334 File Offset: 0x00034534
		public unsafe uint LastModified
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_LastModified);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_LastModified)) = value;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00036358 File Offset: 0x00034558
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00036380 File Offset: 0x00034580
		public unsafe uint Crc32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Crc32);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Crc32)) = value;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000363A4 File Offset: 0x000345A4
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x000363CC File Offset: 0x000345CC
		public unsafe long CompressedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressedSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_CompressedSize)) = value;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x000363F0 File Offset: 0x000345F0
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x00036418 File Offset: 0x00034618
		public unsafe long UncompressedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_UncompressedSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_UncompressedSize)) = value;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0003643C File Offset: 0x0003463C
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00036464 File Offset: 0x00034664
		public unsafe ushort FilenameLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FilenameLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FilenameLength)) = value;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00036488 File Offset: 0x00034688
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x000364B0 File Offset: 0x000346B0
		public unsafe ushort ExtraFieldLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFieldLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFieldLength)) = value;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x000364D4 File Offset: 0x000346D4
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x000364FC File Offset: 0x000346FC
		public unsafe ushort FileCommentLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileCommentLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileCommentLength)) = value;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00036520 File Offset: 0x00034720
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00036548 File Offset: 0x00034748
		public unsafe int DiskNumberStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_DiskNumberStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_DiskNumberStart)) = value;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003656C File Offset: 0x0003476C
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00036594 File Offset: 0x00034794
		public unsafe ushort InternalFileAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_InternalFileAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_InternalFileAttributes)) = value;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000365B8 File Offset: 0x000347B8
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x000365E0 File Offset: 0x000347E0
		public unsafe uint ExternalFileAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExternalFileAttributes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExternalFileAttributes)) = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00036604 File Offset: 0x00034804
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x0003662C File Offset: 0x0003482C
		public unsafe long RelativeOffsetOfLocalHeader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_RelativeOffsetOfLocalHeader);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_RelativeOffsetOfLocalHeader)) = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x00036650 File Offset: 0x00034850
		// (set) Token: 0x06000BB2 RID: 2994 RVA: 0x00036684 File Offset: 0x00034884
		public unsafe Il2CppStructArray<byte> Filename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Filename);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_Filename), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x000366AC File Offset: 0x000348AC
		// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x000366E0 File Offset: 0x000348E0
		public unsafe Il2CppStructArray<byte> FileComment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileComment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_FileComment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00036708 File Offset: 0x00034908
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x0003673C File Offset: 0x0003493C
		public unsafe List<ZipGenericExtraField> ExtraFields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFields);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ZipGenericExtraField>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZipCentralDirectoryFileHeader.NativeFieldInfoPtr_ExtraFields), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000826 RID: 2086
		private static readonly IntPtr NativeFieldInfoPtr_SignatureConstant;

		// Token: 0x04000827 RID: 2087
		private static readonly IntPtr NativeFieldInfoPtr_VersionMadeByCompatibility;

		// Token: 0x04000828 RID: 2088
		private static readonly IntPtr NativeFieldInfoPtr_VersionMadeBySpecification;

		// Token: 0x04000829 RID: 2089
		private static readonly IntPtr NativeFieldInfoPtr_VersionNeededToExtract;

		// Token: 0x0400082A RID: 2090
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeBitFlag;

		// Token: 0x0400082B RID: 2091
		private static readonly IntPtr NativeFieldInfoPtr_CompressionMethod;

		// Token: 0x0400082C RID: 2092
		private static readonly IntPtr NativeFieldInfoPtr_LastModified;

		// Token: 0x0400082D RID: 2093
		private static readonly IntPtr NativeFieldInfoPtr_Crc32;

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeFieldInfoPtr_CompressedSize;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeFieldInfoPtr_UncompressedSize;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeFieldInfoPtr_FilenameLength;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeFieldInfoPtr_ExtraFieldLength;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeFieldInfoPtr_FileCommentLength;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeFieldInfoPtr_DiskNumberStart;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeFieldInfoPtr_InternalFileAttributes;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeFieldInfoPtr_ExternalFileAttributes;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeFieldInfoPtr_RelativeOffsetOfLocalHeader;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeFieldInfoPtr_Filename;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeFieldInfoPtr_FileComment;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeFieldInfoPtr_ExtraFields;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_TryReadBlock_Public_Static_Boolean_BinaryReader_byref_ZipCentralDirectoryFileHeader_0;
	}
}
