using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredVector3Int
	{
		// Token: 0x060003BA RID: 954 RVA: 0x00017E6C File Offset: 0x0001606C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1097633, RefRangeEnd = 1097641, XrefRangeStart = 1097618, XrefRangeEnd = 1097633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector3Int(Vector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr__ctor_Private_Void_Vector3Int_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00017EB4 File Offset: 0x000160B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097641, XrefRangeEnd = 1097653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector3Int(int x, int y, int z)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00017F20 File Offset: 0x00016120
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00017F64 File Offset: 0x00016164
		public unsafe int x
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1097660, RefRangeEnd = 1097661, XrefRangeStart = 1097653, XrefRangeEnd = 1097660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097661, XrefRangeEnd = 1097662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00017FAC File Offset: 0x000161AC
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00017FF0 File Offset: 0x000161F0
		public unsafe int y
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1097669, RefRangeEnd = 1097670, XrefRangeStart = 1097662, XrefRangeEnd = 1097669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097670, XrefRangeEnd = 1097671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00018038 File Offset: 0x00016238
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001807C File Offset: 0x0001627C
		public unsafe int z
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1097678, RefRangeEnd = 1097679, XrefRangeStart = 1097671, XrefRangeEnd = 1097678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_get_z_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097679, XrefRangeEnd = 1097680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000055 RID: 85
		public unsafe int this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097680, XrefRangeEnd = 1097697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097697, XrefRangeEnd = 1097701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00018170 File Offset: 0x00016370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097701, XrefRangeEnd = 1097704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(Vector3Int value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000181D8 File Offset: 0x000163D8
		[CallerCount(0)]
		public unsafe static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(int x, int y, int z, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00018264 File Offset: 0x00016464
		[CallerCount(0)]
		public unsafe static Vector3Int Decrypt(ObscuredVector3Int.RawEncryptedVector3Int value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000182CC File Offset: 0x000164CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097704, XrefRangeEnd = 1097708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int FromEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector3Int_RawEncryptedVector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00018334 File Offset: 0x00016534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00018378 File Offset: 0x00016578
		[CallerCount(0)]
		public unsafe ObscuredVector3Int.RawEncryptedVector3Int GetEncrypted(out int key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_byref_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000183CC File Offset: 0x000165CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097732, RefRangeEnd = 1097733, XrefRangeStart = 1097708, XrefRangeEnd = 1097732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00018424 File Offset: 0x00016624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097733, XrefRangeEnd = 1097737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3Int GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_GetDecrypted_Public_Vector3Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00018468 File Offset: 0x00016668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097737, XrefRangeEnd = 1097748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0001849C File Offset: 0x0001669C
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1097767, RefRangeEnd = 1097792, XrefRangeStart = 1097748, XrefRangeEnd = 1097767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3Int InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_InternalDecrypt_Private_Vector3Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000184E0 File Offset: 0x000166E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097793, RefRangeEnd = 1097794, XrefRangeStart = 1097792, XrefRangeEnd = 1097793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredVector3Int(Vector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00018534 File Offset: 0x00016734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097794, XrefRangeEnd = 1097798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Vector3Int(ObscuredVector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00018588 File Offset: 0x00016788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097798, XrefRangeEnd = 1097802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Vector3(ObscuredVector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000185DC File Offset: 0x000167DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097802, XrefRangeEnd = 1097808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator +(ObscuredVector3Int a, ObscuredVector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00018644 File Offset: 0x00016844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097808, XrefRangeEnd = 1097813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator +(Vector3Int a, ObscuredVector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000186AC File Offset: 0x000168AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097813, XrefRangeEnd = 1097818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator +(ObscuredVector3Int a, Vector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00018714 File Offset: 0x00016914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097818, XrefRangeEnd = 1097824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator -(ObscuredVector3Int a, ObscuredVector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001877C File Offset: 0x0001697C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097824, XrefRangeEnd = 1097829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator -(Vector3Int a, ObscuredVector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000187E4 File Offset: 0x000169E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097829, XrefRangeEnd = 1097834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator -(ObscuredVector3Int a, Vector3Int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001884C File Offset: 0x00016A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097834, XrefRangeEnd = 1097839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int operator *(ObscuredVector3Int a, int d)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Multiply_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000188B4 File Offset: 0x00016AB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097839, XrefRangeEnd = 1097844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(ObscuredVector3Int lhs, ObscuredVector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001891C File Offset: 0x00016B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097844, XrefRangeEnd = 1097848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Vector3Int lhs, ObscuredVector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00018984 File Offset: 0x00016B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097848, XrefRangeEnd = 1097852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(ObscuredVector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000189EC File Offset: 0x00016BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097852, XrefRangeEnd = 1097857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(ObscuredVector3Int lhs, ObscuredVector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00018A54 File Offset: 0x00016C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097857, XrefRangeEnd = 1097861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Vector3Int lhs, ObscuredVector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00018ABC File Offset: 0x00016CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097861, XrefRangeEnd = 1097865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(ObscuredVector3Int lhs, Vector3Int rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00018B24 File Offset: 0x00016D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097865, XrefRangeEnd = 1097872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(global::Il2CppSystem.Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00018B7C File Offset: 0x00016D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097872, XrefRangeEnd = 1097879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00018BC0 File Offset: 0x00016DC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097884, RefRangeEnd = 1097885, XrefRangeStart = 1097879, XrefRangeEnd = 1097884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00018BFC File Offset: 0x00016DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097885, XrefRangeEnd = 1097890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00018C50 File Offset: 0x00016E50
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(int newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00018C98 File Offset: 0x00016E98
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00018CCC File Offset: 0x00016ECC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097890, XrefRangeEnd = 1097896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(Vector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00018D20 File Offset: 0x00016F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097896, XrefRangeEnd = 1097902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3Int Decrypt(ObscuredVector3Int.RawEncryptedVector3Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00018D74 File Offset: 0x00016F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097902, XrefRangeEnd = 1097908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector3Int.RawEncryptedVector3Int GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00018DB8 File Offset: 0x00016FB8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector3Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00018E00 File Offset: 0x00017000
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredVector3Int()
		{
			Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredVector3Int");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr);
			ObscuredVector3Int.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "Zero");
			ObscuredVector3Int.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "currentCryptoKey");
			ObscuredVector3Int.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "hiddenValue");
			ObscuredVector3Int.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "inited");
			ObscuredVector3Int.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "fakeValue");
			ObscuredVector3Int.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "fakeValueActive");
			ObscuredVector3Int.NativeMethodInfoPtr__ctor_Private_Void_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664069);
			ObscuredVector3Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664070);
			ObscuredVector3Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664071);
			ObscuredVector3Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664072);
			ObscuredVector3Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664073);
			ObscuredVector3Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664074);
			ObscuredVector3Int.NativeMethodInfoPtr_get_z_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664075);
			ObscuredVector3Int.NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664076);
			ObscuredVector3Int.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664077);
			ObscuredVector3Int.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664078);
			ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664079);
			ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664080);
			ObscuredVector3Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664081);
			ObscuredVector3Int.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector3Int_RawEncryptedVector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664082);
			ObscuredVector3Int.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664083);
			ObscuredVector3Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664084);
			ObscuredVector3Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664085);
			ObscuredVector3Int.NativeMethodInfoPtr_GetDecrypted_Public_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664086);
			ObscuredVector3Int.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664087);
			ObscuredVector3Int.NativeMethodInfoPtr_InternalDecrypt_Private_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664088);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664089);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664090);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664091);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664092);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664093);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664094);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664095);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664096);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664097);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Multiply_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664098);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664099);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664100);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664101);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664102);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664103);
			ObscuredVector3Int.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664104);
			ObscuredVector3Int.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664105);
			ObscuredVector3Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664106);
			ObscuredVector3Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664107);
			ObscuredVector3Int.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664108);
			ObscuredVector3Int.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664109);
			ObscuredVector3Int.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664110);
			ObscuredVector3Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664111);
			ObscuredVector3Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664112);
			ObscuredVector3Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664113);
			ObscuredVector3Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, 100664114);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00019240 File Offset: 0x00017440
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, ref this));
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00019254 File Offset: 0x00017454
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00019272 File Offset: 0x00017472
		public unsafe static Vector3Int Zero
		{
			get
			{
				Vector3Int vector3Int;
				IL2CPP.il2cpp_field_static_get_value(ObscuredVector3Int.NativeFieldInfoPtr_Zero, (void*)(&vector3Int));
				return vector3Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredVector3Int.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Vector3Int_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_get_x_Public_get_Int32_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_get_y_Public_get_Int32_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_get_z_Public_get_Int32_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_set_z_Public_set_Void_Int32_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_Int32_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_Int32_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector3Int_RawEncryptedVector3Int_Int32_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_byref_Int32_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_Int32_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Vector3Int_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Vector3Int_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector3Int_Vector3Int_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3Int_ObscuredVector3Int_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector3_ObscuredVector3Int_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_ObscuredVector3Int_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_Vector3Int_ObscuredVector3Int_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Vector3Int_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_ObscuredVector3Int_ObscuredVector3Int_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_ObscuredVector3Int_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Vector3Int_ObscuredVector3Int_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_ObscuredVector3Int_Vector3Int_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector3Int_Vector3Int_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Vector3Int_RawEncryptedVector3Int_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector3Int_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector3Int_0;

		// Token: 0x0400045C RID: 1116
		[FieldOffset(0)]
		public int currentCryptoKey;

		// Token: 0x0400045D RID: 1117
		[FieldOffset(4)]
		public ObscuredVector3Int.RawEncryptedVector3Int hiddenValue;

		// Token: 0x0400045E RID: 1118
		[FieldOffset(16)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x0400045F RID: 1119
		[FieldOffset(20)]
		public Vector3Int fakeValue;

		// Token: 0x04000460 RID: 1120
		[FieldOffset(32)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x02000029 RID: 41
		[Serializable]
		[StructLayout(2)]
		public struct RawEncryptedVector3Int
		{
			// Token: 0x060003EC RID: 1004 RVA: 0x00019284 File Offset: 0x00017484
			// Note: this type is marked as 'beforefieldinit'.
			static RawEncryptedVector3Int()
			{
				Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredVector3Int>.NativeClassPtr, "RawEncryptedVector3Int");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr);
				ObscuredVector3Int.RawEncryptedVector3Int.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr, "x");
				ObscuredVector3Int.RawEncryptedVector3Int.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr, "y");
				ObscuredVector3Int.RawEncryptedVector3Int.NativeFieldInfoPtr_z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr, "z");
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x000192EB File Offset: 0x000174EB
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredVector3Int.RawEncryptedVector3Int>.NativeClassPtr, ref this));
			}

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_x;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeFieldInfoPtr_y;

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeFieldInfoPtr_z;

			// Token: 0x04000464 RID: 1124
			[FieldOffset(0)]
			public int x;

			// Token: 0x04000465 RID: 1125
			[FieldOffset(4)]
			public int y;

			// Token: 0x04000466 RID: 1126
			[FieldOffset(8)]
			public int z;
		}
	}
}
