using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredQuaternion
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0000E53C File Offset: 0x0000C73C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095898, RefRangeEnd = 1095899, XrefRangeStart = 1095885, XrefRangeEnd = 1095898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredQuaternion(Quaternion value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr__ctor_Private_Void_Quaternion_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000E584 File Offset: 0x0000C784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095899, XrefRangeEnd = 1095915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredQuaternion(float x, float y, float z, float w)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000E604 File Offset: 0x0000C804
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1095922, RefRangeEnd = 1095924, XrefRangeStart = 1095915, XrefRangeEnd = 1095922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(Quaternion value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000E66C File Offset: 0x0000C86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095924, XrefRangeEnd = 1095928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(float x, float y, float z, float w, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Single_Single_Single_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000E70C File Offset: 0x0000C90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095928, XrefRangeEnd = 1095932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion Decrypt(ObscuredQuaternion.RawEncryptedQuaternion value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000E774 File Offset: 0x0000C974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095932, XrefRangeEnd = 1095940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredQuaternion FromEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredQuaternion_RawEncryptedQuaternion_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000E820 File Offset: 0x0000CA20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095940, XrefRangeEnd = 1095953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareQuaternionsWithTolerance(Quaternion q1, Quaternion q2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref q2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_CompareQuaternionsWithTolerance_Private_Static_Boolean_Quaternion_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000E888 File Offset: 0x0000CA88
		[CallerCount(0)]
		public unsafe ObscuredQuaternion.RawEncryptedQuaternion GetEncrypted(out int key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_byref_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000E8DC File Offset: 0x0000CADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095953, XrefRangeEnd = 1095958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000E934 File Offset: 0x0000CB34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095958, XrefRangeEnd = 1095962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Quaternion GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_GetDecrypted_Public_Quaternion_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000E978 File Offset: 0x0000CB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095962, XrefRangeEnd = 1095971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000E9AC File Offset: 0x0000CBAC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1095997, RefRangeEnd = 1096005, XrefRangeStart = 1095971, XrefRangeEnd = 1095997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Quaternion InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_InternalDecrypt_Private_Quaternion_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096005, XrefRangeEnd = 1096006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredQuaternion(Quaternion value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredQuaternion_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000EA44 File Offset: 0x0000CC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096006, XrefRangeEnd = 1096010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Quaternion(ObscuredQuaternion value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_op_Implicit_Public_Static_Quaternion_ObscuredQuaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000EA98 File Offset: 0x0000CC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096010, XrefRangeEnd = 1096018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000EADC File Offset: 0x0000CCDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096018, XrefRangeEnd = 1096023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000EB18 File Offset: 0x0000CD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096023, XrefRangeEnd = 1096028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000EB6C File Offset: 0x0000CD6C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(int newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000EBE8 File Offset: 0x0000CDE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096028, XrefRangeEnd = 1096034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(Quaternion value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096034, XrefRangeEnd = 1096040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion Decrypt(ObscuredQuaternion.RawEncryptedQuaternion value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000EC90 File Offset: 0x0000CE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1096040, XrefRangeEnd = 1096046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredQuaternion.RawEncryptedQuaternion GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000ECD4 File Offset: 0x0000CED4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredQuaternion.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000ED1C File Offset: 0x0000CF1C
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredQuaternion()
		{
			Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredQuaternion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr);
			ObscuredQuaternion.NativeFieldInfoPtr_Identity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "Identity");
			ObscuredQuaternion.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "currentCryptoKey");
			ObscuredQuaternion.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "hiddenValue");
			ObscuredQuaternion.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "inited");
			ObscuredQuaternion.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "fakeValue");
			ObscuredQuaternion.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "fakeValueActive");
			ObscuredQuaternion.NativeMethodInfoPtr__ctor_Private_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663720);
			ObscuredQuaternion.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663721);
			ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663722);
			ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Single_Single_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663723);
			ObscuredQuaternion.NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663724);
			ObscuredQuaternion.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredQuaternion_RawEncryptedQuaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663725);
			ObscuredQuaternion.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663726);
			ObscuredQuaternion.NativeMethodInfoPtr_CompareQuaternionsWithTolerance_Private_Static_Boolean_Quaternion_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663727);
			ObscuredQuaternion.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663728);
			ObscuredQuaternion.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663729);
			ObscuredQuaternion.NativeMethodInfoPtr_GetDecrypted_Public_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663730);
			ObscuredQuaternion.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663731);
			ObscuredQuaternion.NativeMethodInfoPtr_InternalDecrypt_Private_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663732);
			ObscuredQuaternion.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredQuaternion_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663733);
			ObscuredQuaternion.NativeMethodInfoPtr_op_Implicit_Public_Static_Quaternion_ObscuredQuaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663734);
			ObscuredQuaternion.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663735);
			ObscuredQuaternion.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663736);
			ObscuredQuaternion.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663737);
			ObscuredQuaternion.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663738);
			ObscuredQuaternion.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663739);
			ObscuredQuaternion.NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663740);
			ObscuredQuaternion.NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663741);
			ObscuredQuaternion.NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663742);
			ObscuredQuaternion.NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, 100663743);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000EFA4 File Offset: 0x0000D1A4
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, ref this));
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000EFB8 File Offset: 0x0000D1B8
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000EFD6 File Offset: 0x0000D1D6
		public unsafe static Quaternion Identity
		{
			get
			{
				Quaternion quaternion;
				IL2CPP.il2cpp_field_static_get_value(ObscuredQuaternion.NativeFieldInfoPtr_Identity, (void*)(&quaternion));
				return quaternion;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredQuaternion.NativeFieldInfoPtr_Identity, (void*)(&value));
			}
		}

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeFieldInfoPtr_Identity;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Quaternion_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_Int32_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Single_Single_Single_Single_Int32_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_Int32_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredQuaternion_RawEncryptedQuaternion_Int32_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_CompareQuaternionsWithTolerance_Private_Static_Boolean_Quaternion_Quaternion_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_byref_Int32_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_Int32_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Quaternion_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Quaternion_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredQuaternion_Quaternion_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Quaternion_ObscuredQuaternion_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_RawEncryptedQuaternion_Quaternion_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Quaternion_RawEncryptedQuaternion_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_RawEncryptedQuaternion_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_RawEncryptedQuaternion_0;

		// Token: 0x04000272 RID: 626
		[FieldOffset(0)]
		public int currentCryptoKey;

		// Token: 0x04000273 RID: 627
		[FieldOffset(4)]
		public ObscuredQuaternion.RawEncryptedQuaternion hiddenValue;

		// Token: 0x04000274 RID: 628
		[FieldOffset(20)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x04000275 RID: 629
		[FieldOffset(24)]
		public Quaternion fakeValue;

		// Token: 0x04000276 RID: 630
		[FieldOffset(40)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x0200001B RID: 27
		[Serializable]
		[StructLayout(2)]
		public struct RawEncryptedQuaternion
		{
			// Token: 0x0600024B RID: 587 RVA: 0x0000EFE8 File Offset: 0x0000D1E8
			// Note: this type is marked as 'beforefieldinit'.
			static RawEncryptedQuaternion()
			{
				Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredQuaternion>.NativeClassPtr, "RawEncryptedQuaternion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr);
				ObscuredQuaternion.RawEncryptedQuaternion.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr, "x");
				ObscuredQuaternion.RawEncryptedQuaternion.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr, "y");
				ObscuredQuaternion.RawEncryptedQuaternion.NativeFieldInfoPtr_z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr, "z");
				ObscuredQuaternion.RawEncryptedQuaternion.NativeFieldInfoPtr_w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr, "w");
			}

			// Token: 0x0600024C RID: 588 RVA: 0x0000F063 File Offset: 0x0000D263
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredQuaternion.RawEncryptedQuaternion>.NativeClassPtr, ref this));
			}

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeFieldInfoPtr_x;

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeFieldInfoPtr_y;

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeFieldInfoPtr_z;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeFieldInfoPtr_w;

			// Token: 0x0400027B RID: 635
			[FieldOffset(0)]
			public int x;

			// Token: 0x0400027C RID: 636
			[FieldOffset(4)]
			public int y;

			// Token: 0x0400027D RID: 637
			[FieldOffset(8)]
			public int z;

			// Token: 0x0400027E RID: 638
			[FieldOffset(12)]
			public int w;
		}
	}
}
