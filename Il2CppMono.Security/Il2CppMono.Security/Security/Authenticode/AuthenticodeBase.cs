using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Security.Cryptography;

namespace Il2CppMono.Security.Authenticode
{
	// Token: 0x02000053 RID: 83
	public class AuthenticodeBase : Object
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x00015404 File Offset: 0x00013604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107468, XrefRangeEnd = 1107473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AuthenticodeBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00015450 File Offset: 0x00013650
		public unsafe int PEOffset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107473, XrefRangeEnd = 1107474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_get_PEOffset_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000154A0 File Offset: 0x000136A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107474, XrefRangeEnd = 1107480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Open(string filename)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_Open_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x000154FC File Offset: 0x000136FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107480, XrefRangeEnd = 1107486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Open(Il2CppStructArray<byte> rawdata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawdata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_Open_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00015558 File Offset: 0x00013758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107486, XrefRangeEnd = 1107487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_Close_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001559C File Offset: 0x0001379C
		[CallerCount(57)]
		[CachedScanResults(RefRangeStart = 1107488, RefRangeEnd = 1107545, XrefRangeStart = 1107487, XrefRangeEnd = 1107488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadFirstBlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_ReadFirstBlock_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000155E0 File Offset: 0x000137E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1107554, RefRangeEnd = 1107555, XrefRangeStart = 1107545, XrefRangeEnd = 1107554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ProcessFirstBlock()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_ProcessFirstBlock_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00015630 File Offset: 0x00013830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107555, XrefRangeEnd = 1107557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetSecurityEntry()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_GetSecurityEntry_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00015688 File Offset: 0x00013888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1107557, XrefRangeEnd = 1107574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetHash(HashAlgorithm hash)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hash);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AuthenticodeBase.NativeMethodInfoPtr_GetHash_Internal_Il2CppStructArray_1_Byte_HashAlgorithm_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000156F8 File Offset: 0x000138F8
		// Note: this type is marked as 'beforefieldinit'.
		static AuthenticodeBase()
		{
			Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Authenticode", "AuthenticodeBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr);
			AuthenticodeBase.NativeFieldInfoPtr_fileblock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "fileblock");
			AuthenticodeBase.NativeFieldInfoPtr_fs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "fs");
			AuthenticodeBase.NativeFieldInfoPtr_blockNo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "blockNo");
			AuthenticodeBase.NativeFieldInfoPtr_blockLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "blockLength");
			AuthenticodeBase.NativeFieldInfoPtr_peOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "peOffset");
			AuthenticodeBase.NativeFieldInfoPtr_dirSecurityOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "dirSecurityOffset");
			AuthenticodeBase.NativeFieldInfoPtr_dirSecuritySize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "dirSecuritySize");
			AuthenticodeBase.NativeFieldInfoPtr_coffSymbolTableOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "coffSymbolTableOffset");
			AuthenticodeBase.NativeFieldInfoPtr_pe64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, "pe64");
			AuthenticodeBase.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663758);
			AuthenticodeBase.NativeMethodInfoPtr_get_PEOffset_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663759);
			AuthenticodeBase.NativeMethodInfoPtr_Open_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663760);
			AuthenticodeBase.NativeMethodInfoPtr_Open_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663761);
			AuthenticodeBase.NativeMethodInfoPtr_Close_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663762);
			AuthenticodeBase.NativeMethodInfoPtr_ReadFirstBlock_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663763);
			AuthenticodeBase.NativeMethodInfoPtr_ProcessFirstBlock_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663764);
			AuthenticodeBase.NativeMethodInfoPtr_GetSecurityEntry_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663765);
			AuthenticodeBase.NativeMethodInfoPtr_GetHash_Internal_Il2CppStructArray_1_Byte_HashAlgorithm_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AuthenticodeBase>.NativeClassPtr, 100663766);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002190 File Offset: 0x00000390
		public AuthenticodeBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00015890 File Offset: 0x00013A90
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x000158C4 File Offset: 0x00013AC4
		public unsafe Il2CppStructArray<byte> fileblock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_fileblock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_fileblock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x000158EC File Offset: 0x00013AEC
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x00015920 File Offset: 0x00013B20
		public unsafe Stream fs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_fs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_fs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00015948 File Offset: 0x00013B48
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00015970 File Offset: 0x00013B70
		public unsafe int blockNo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_blockNo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_blockNo)) = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00015994 File Offset: 0x00013B94
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x000159BC File Offset: 0x00013BBC
		public unsafe int blockLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_blockLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_blockLength)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x000159E0 File Offset: 0x00013BE0
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00015A08 File Offset: 0x00013C08
		public unsafe int peOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_peOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_peOffset)) = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00015A2C File Offset: 0x00013C2C
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00015A54 File Offset: 0x00013C54
		public unsafe int dirSecurityOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_dirSecurityOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_dirSecurityOffset)) = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00015A78 File Offset: 0x00013C78
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00015AA0 File Offset: 0x00013CA0
		public unsafe int dirSecuritySize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_dirSecuritySize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_dirSecuritySize)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00015AC4 File Offset: 0x00013CC4
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00015AEC File Offset: 0x00013CEC
		public unsafe int coffSymbolTableOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_coffSymbolTableOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_coffSymbolTableOffset)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00015B10 File Offset: 0x00013D10
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00015B38 File Offset: 0x00013D38
		public unsafe bool pe64
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_pe64);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AuthenticodeBase.NativeFieldInfoPtr_pe64)) = value;
			}
		}

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeFieldInfoPtr_fileblock;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeFieldInfoPtr_fs;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeFieldInfoPtr_blockNo;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeFieldInfoPtr_blockLength;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeFieldInfoPtr_peOffset;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeFieldInfoPtr_dirSecurityOffset;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeFieldInfoPtr_dirSecuritySize;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeFieldInfoPtr_coffSymbolTableOffset;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeFieldInfoPtr_pe64;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_get_PEOffset_Internal_get_Int32_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_Open_Internal_Void_String_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_Open_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_Close_Internal_Void_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_ReadFirstBlock_Internal_Void_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_ProcessFirstBlock_Internal_Int32_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_GetSecurityEntry_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_GetHash_Internal_Il2CppStructArray_1_Byte_HashAlgorithm_0;
	}
}
