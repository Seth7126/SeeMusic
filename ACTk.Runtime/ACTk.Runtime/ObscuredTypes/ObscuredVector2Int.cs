using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredVector2Int
	{
		// Token: 0x06000360 RID: 864 RVA: 0x00015BDC File Offset: 0x00013DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097087, RefRangeEnd = 1097088, XrefRangeStart = 1097073, XrefRangeEnd = 1097087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector2Int(Vector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr__ctor_Private_Void_Vector2Int_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00015C24 File Offset: 0x00013E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097088, XrefRangeEnd = 1097100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector2Int(int x, int y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00015C7C File Offset: 0x00013E7C
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00015CC0 File Offset: 0x00013EC0
		public unsafe int x
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1097107, RefRangeEnd = 1097108, XrefRangeStart = 1097100, XrefRangeEnd = 1097107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097108, XrefRangeEnd = 1097109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00015D08 File Offset: 0x00013F08
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00015D4C File Offset: 0x00013F4C
		public unsafe int y
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1097116, RefRangeEnd = 1097117, XrefRangeStart = 1097109, XrefRangeEnd = 1097116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097117, XrefRangeEnd = 1097118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		public unsafe int this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097118, XrefRangeEnd = 1097132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097132, XrefRangeEnd = 1097136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00015E40 File Offset: 0x00014040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097136, XrefRangeEnd = 1097139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(Vector2Int value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00015EA8 File Offset: 0x000140A8
		[CallerCount(0)]
		public unsafe static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(int x, int y, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00015F24 File Offset: 0x00014124
		[CallerCount(0)]
		public unsafe static Vector2Int Decrypt(ObscuredVector2Int.RawEncryptedVector2Int value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00015F8C File Offset: 0x0001418C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097139, XrefRangeEnd = 1097143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector2Int FromEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector2Int_RawEncryptedVector2Int_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00015FF4 File Offset: 0x000141F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00016038 File Offset: 0x00014238
		[CallerCount(0)]
		public unsafe ObscuredVector2Int.RawEncryptedVector2Int GetEncrypted(out int key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_byref_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0001608C File Offset: 0x0001428C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097167, RefRangeEnd = 1097168, XrefRangeStart = 1097143, XrefRangeEnd = 1097167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000160E4 File Offset: 0x000142E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097168, XrefRangeEnd = 1097172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_GetDecrypted_Public_Vector2Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00016128 File Offset: 0x00014328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097172, XrefRangeEnd = 1097183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0001615C File Offset: 0x0001435C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1097190, RefRangeEnd = 1097196, XrefRangeStart = 1097183, XrefRangeEnd = 1097190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_InternalDecrypt_Private_Vector2Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000161A0 File Offset: 0x000143A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097197, RefRangeEnd = 1097198, XrefRangeStart = 1097196, XrefRangeEnd = 1097197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredVector2Int(Vector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector2Int_Vector2Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000161F4 File Offset: 0x000143F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097198, XrefRangeEnd = 1097202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Vector2Int(ObscuredVector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2Int_ObscuredVector2Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00016248 File Offset: 0x00014448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097202, XrefRangeEnd = 1097206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Vector2(ObscuredVector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2_ObscuredVector2Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001629C File Offset: 0x0001449C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097206, XrefRangeEnd = 1097212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000162E0 File Offset: 0x000144E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1097217, RefRangeEnd = 1097218, XrefRangeStart = 1097212, XrefRangeEnd = 1097217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001631C File Offset: 0x0001451C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(int newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00016364 File Offset: 0x00014564
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00016398 File Offset: 0x00014598
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097218, XrefRangeEnd = 1097224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(Vector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000163EC File Offset: 0x000145EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097224, XrefRangeEnd = 1097230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2Int Decrypt(ObscuredVector2Int.RawEncryptedVector2Int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00016440 File Offset: 0x00014640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1097230, XrefRangeEnd = 1097236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredVector2Int.RawEncryptedVector2Int GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00016484 File Offset: 0x00014684
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredVector2Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000164CC File Offset: 0x000146CC
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredVector2Int()
		{
			Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredVector2Int");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr);
			ObscuredVector2Int.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "Zero");
			ObscuredVector2Int.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "currentCryptoKey");
			ObscuredVector2Int.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "hiddenValue");
			ObscuredVector2Int.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "inited");
			ObscuredVector2Int.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "fakeValue");
			ObscuredVector2Int.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "fakeValueActive");
			ObscuredVector2Int.NativeMethodInfoPtr__ctor_Private_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663989);
			ObscuredVector2Int.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663990);
			ObscuredVector2Int.NativeMethodInfoPtr_get_x_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663991);
			ObscuredVector2Int.NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663992);
			ObscuredVector2Int.NativeMethodInfoPtr_get_y_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663993);
			ObscuredVector2Int.NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663994);
			ObscuredVector2Int.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663995);
			ObscuredVector2Int.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663996);
			ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663997);
			ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663998);
			ObscuredVector2Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100663999);
			ObscuredVector2Int.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector2Int_RawEncryptedVector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664000);
			ObscuredVector2Int.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664001);
			ObscuredVector2Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664002);
			ObscuredVector2Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664003);
			ObscuredVector2Int.NativeMethodInfoPtr_GetDecrypted_Public_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664004);
			ObscuredVector2Int.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664005);
			ObscuredVector2Int.NativeMethodInfoPtr_InternalDecrypt_Private_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664006);
			ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664007);
			ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2Int_ObscuredVector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664008);
			ObscuredVector2Int.NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2_ObscuredVector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664009);
			ObscuredVector2Int.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664010);
			ObscuredVector2Int.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664011);
			ObscuredVector2Int.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664012);
			ObscuredVector2Int.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664013);
			ObscuredVector2Int.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664014);
			ObscuredVector2Int.NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664015);
			ObscuredVector2Int.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664016);
			ObscuredVector2Int.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, 100664017);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000167B8 File Offset: 0x000149B8
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, ref this));
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600037F RID: 895 RVA: 0x000167CC File Offset: 0x000149CC
		// (set) Token: 0x06000380 RID: 896 RVA: 0x000167EA File Offset: 0x000149EA
		public unsafe static Vector2Int Zero
		{
			get
			{
				Vector2Int vector2Int;
				IL2CPP.il2cpp_field_static_get_value(ObscuredVector2Int.NativeFieldInfoPtr_Zero, (void*)(&vector2Int));
				return vector2Int;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredVector2Int.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Vector2Int_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_get_x_Public_get_Int32_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_set_x_Public_set_Void_Int32_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_get_y_Public_get_Int32_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_set_y_Public_set_Void_Int32_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Int32_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_Int32_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Int32_Int32_Int32_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_Int32_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredVector2Int_RawEncryptedVector2Int_Int32_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_byref_Int32_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_Int32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Vector2Int_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Vector2Int_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredVector2Int_Vector2Int_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2Int_ObscuredVector2Int_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Vector2_ObscuredVector2Int_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedVector2Int_Vector2Int_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Vector2Int_RawEncryptedVector2Int_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedVector2Int_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedVector2Int_0;

		// Token: 0x040003DD RID: 989
		[FieldOffset(0)]
		public int currentCryptoKey;

		// Token: 0x040003DE RID: 990
		[FieldOffset(4)]
		public ObscuredVector2Int.RawEncryptedVector2Int hiddenValue;

		// Token: 0x040003DF RID: 991
		[FieldOffset(12)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x040003E0 RID: 992
		[FieldOffset(16)]
		public Vector2Int fakeValue;

		// Token: 0x040003E1 RID: 993
		[FieldOffset(24)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x02000025 RID: 37
		[Serializable]
		[StructLayout(2)]
		public struct RawEncryptedVector2Int
		{
			// Token: 0x06000381 RID: 897 RVA: 0x000167FC File Offset: 0x000149FC
			// Note: this type is marked as 'beforefieldinit'.
			static RawEncryptedVector2Int()
			{
				Il2CppClassPointerStore<ObscuredVector2Int.RawEncryptedVector2Int>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredVector2Int>.NativeClassPtr, "RawEncryptedVector2Int");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredVector2Int.RawEncryptedVector2Int>.NativeClassPtr);
				ObscuredVector2Int.RawEncryptedVector2Int.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int.RawEncryptedVector2Int>.NativeClassPtr, "x");
				ObscuredVector2Int.RawEncryptedVector2Int.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredVector2Int.RawEncryptedVector2Int>.NativeClassPtr, "y");
			}

			// Token: 0x06000382 RID: 898 RVA: 0x0001684F File Offset: 0x00014A4F
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredVector2Int.RawEncryptedVector2Int>.NativeClassPtr, ref this));
			}

			// Token: 0x040003E2 RID: 994
			private static readonly IntPtr NativeFieldInfoPtr_x;

			// Token: 0x040003E3 RID: 995
			private static readonly IntPtr NativeFieldInfoPtr_y;

			// Token: 0x040003E4 RID: 996
			[FieldOffset(0)]
			public int x;

			// Token: 0x040003E5 RID: 997
			[FieldOffset(4)]
			public int y;
		}
	}
}
