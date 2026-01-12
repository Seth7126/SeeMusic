using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	[StructLayout(2)]
	public struct ObscuredFloat
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000B7CC File Offset: 0x000099CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095502, RefRangeEnd = 1095503, XrefRangeStart = 1095496, XrefRangeEnd = 1095502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredFloat(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr__ctor_Private_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000B814 File Offset: 0x00009A14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Encrypt(float value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B87C File Offset: 0x00009A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Decrypt(int value, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MigrateEncrypted(int encrypted, byte fromVersion = 0, byte toVersion = 2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromVersion;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toVersion;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int32_Int32_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B960 File Offset: 0x00009B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095503, XrefRangeEnd = 1095504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredFloat FromEncrypted(int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000B9C8 File Offset: 0x00009BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GenerateKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000BA0C File Offset: 0x00009C0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095504, RefRangeEnd = 1095505, XrefRangeStart = 1095504, XrefRangeEnd = 1095504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetEncrypted(out int key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_GetEncrypted_Public_Int32_byref_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000BA60 File Offset: 0x00009C60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095522, RefRangeEnd = 1095523, XrefRangeStart = 1095505, XrefRangeEnd = 1095522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(int encrypted, int key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000BAB8 File Offset: 0x00009CB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095523, XrefRangeEnd = 1095524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDecrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_GetDecrypted_Public_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000BAFC File Offset: 0x00009CFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095530, RefRangeEnd = 1095531, XrefRangeStart = 1095524, XrefRangeEnd = 1095530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000BB30 File Offset: 0x00009D30
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1095541, RefRangeEnd = 1095562, XrefRangeStart = 1095531, XrefRangeEnd = 1095541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float InternalDecrypt()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_InternalDecrypt_Private_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000BB74 File Offset: 0x00009D74
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1095563, RefRangeEnd = 1095568, XrefRangeStart = 1095562, XrefRangeEnd = 1095563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator ObscuredFloat(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredFloat_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000BBC8 File Offset: 0x00009DC8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1095569, RefRangeEnd = 1095573, XrefRangeStart = 1095568, XrefRangeEnd = 1095569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator float(ObscuredFloat value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_Single_ObscuredFloat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000BC1C File Offset: 0x00009E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095573, XrefRangeEnd = 1095577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredFloat operator ++(ObscuredFloat input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredFloat_ObscuredFloat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000BC70 File Offset: 0x00009E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095577, XrefRangeEnd = 1095581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredFloat operator --(ObscuredFloat input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredFloat_ObscuredFloat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000BCC4 File Offset: 0x00009EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095581, XrefRangeEnd = 1095585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredFloat Increment(ObscuredFloat input, int increment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref increment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Increment_Private_Static_ObscuredFloat_ObscuredFloat_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000BD2C File Offset: 0x00009F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095585, XrefRangeEnd = 1095587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000BD70 File Offset: 0x00009F70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1095589, RefRangeEnd = 1095590, XrefRangeStart = 1095587, XrefRangeEnd = 1095589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000BDAC File Offset: 0x00009FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095590, XrefRangeEnd = 1095592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000BE00 File Offset: 0x0000A000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095592, XrefRangeEnd = 1095594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000BE54 File Offset: 0x0000A054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095594, XrefRangeEnd = 1095596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095596, XrefRangeEnd = 1095602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000BF18 File Offset: 0x0000A118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095602, XrefRangeEnd = 1095605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ObscuredFloat obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredFloat_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000BF6C File Offset: 0x0000A16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095605, XrefRangeEnd = 1095608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(ObscuredFloat other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredFloat_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095608, XrefRangeEnd = 1095610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(float other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C014 File Offset: 0x0000A214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095610, XrefRangeEnd = 1095612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000C06C File Offset: 0x0000A26C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetNewCryptoKey(int newKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyNewCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095612, XrefRangeEnd = 1095618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Encrypt(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000C13C File Offset: 0x0000A33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095618, XrefRangeEnd = 1095624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Decrypt(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C190 File Offset: 0x0000A390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095624, XrefRangeEnd = 1095630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredFloat FromEncrypted(int encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095630, XrefRangeEnd = 1095636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetEncrypted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_GetEncrypted_Public_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000C228 File Offset: 0x0000A428
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncrypted(int encrypted)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encrypted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000C270 File Offset: 0x0000A470
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredFloat()
		{
			Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.ObscuredTypes", "ObscuredFloat");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr);
			ObscuredFloat.NativeFieldInfoPtr_currentCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "currentCryptoKey");
			ObscuredFloat.NativeFieldInfoPtr_hiddenValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "hiddenValue");
			ObscuredFloat.NativeFieldInfoPtr_hiddenValueOldByte4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "hiddenValueOldByte4");
			ObscuredFloat.NativeFieldInfoPtr_inited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "inited");
			ObscuredFloat.NativeFieldInfoPtr_fakeValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "fakeValue");
			ObscuredFloat.NativeFieldInfoPtr_fakeValueActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "fakeValueActive");
			ObscuredFloat.NativeMethodInfoPtr__ctor_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663613);
			ObscuredFloat.NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663614);
			ObscuredFloat.NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663615);
			ObscuredFloat.NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int32_Int32_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663616);
			ObscuredFloat.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663617);
			ObscuredFloat.NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663618);
			ObscuredFloat.NativeMethodInfoPtr_GetEncrypted_Public_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663619);
			ObscuredFloat.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663620);
			ObscuredFloat.NativeMethodInfoPtr_GetDecrypted_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663621);
			ObscuredFloat.NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663622);
			ObscuredFloat.NativeMethodInfoPtr_InternalDecrypt_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663623);
			ObscuredFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredFloat_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663624);
			ObscuredFloat.NativeMethodInfoPtr_op_Implicit_Public_Static_Single_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663625);
			ObscuredFloat.NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredFloat_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663626);
			ObscuredFloat.NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredFloat_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663627);
			ObscuredFloat.NativeMethodInfoPtr_Increment_Private_Static_ObscuredFloat_ObscuredFloat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663628);
			ObscuredFloat.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663629);
			ObscuredFloat.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663630);
			ObscuredFloat.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663631);
			ObscuredFloat.NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663632);
			ObscuredFloat.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663633);
			ObscuredFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663634);
			ObscuredFloat.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663635);
			ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663636);
			ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663637);
			ObscuredFloat.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663638);
			ObscuredFloat.NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663639);
			ObscuredFloat.NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663640);
			ObscuredFloat.NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663641);
			ObscuredFloat.NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663642);
			ObscuredFloat.NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663643);
			ObscuredFloat.NativeMethodInfoPtr_GetEncrypted_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663644);
			ObscuredFloat.NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, 100663645);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, ref this));
		}

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_currentCryptoKey;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValue;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_hiddenValueOldByte4;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_inited;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_fakeValue;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeFieldInfoPtr_fakeValueActive;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Single_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_Int32_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_MigrateEncrypted_Public_Static_Int32_Int32_Byte_Byte_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_Int32_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKey_Public_Static_Int32_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Int32_byref_Int32_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_Int32_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_GetDecrypted_Public_Single_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeCryptoKey_Public_Virtual_Final_New_Void_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_InternalDecrypt_Private_Single_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_ObscuredFloat_Single_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Single_ObscuredFloat_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_op_Increment_Public_Static_ObscuredFloat_ObscuredFloat_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_op_Decrement_Public_Static_ObscuredFloat_ObscuredFloat_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_Increment_Private_Static_ObscuredFloat_ObscuredFloat_Int32_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_IFormatProvider_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ObscuredFloat_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_ObscuredFloat_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Single_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_SetNewCryptoKey_Public_Static_Void_Int32_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_ApplyNewCryptoKey_Public_Void_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_Encrypt_Public_Static_Int32_Single_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_Decrypt_Public_Static_Single_Int32_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_FromEncrypted_Public_Static_ObscuredFloat_Int32_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_GetEncrypted_Public_Int32_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_SetEncrypted_Public_Void_Int32_0;

		// Token: 0x040001EA RID: 490
		[FieldOffset(0)]
		public int currentCryptoKey;

		// Token: 0x040001EB RID: 491
		[FieldOffset(4)]
		public int hiddenValue;

		// Token: 0x040001EC RID: 492
		[FieldOffset(8)]
		public ACTkByte4 hiddenValueOldByte4;

		// Token: 0x040001ED RID: 493
		[FieldOffset(12)]
		[MarshalAs(4)]
		public bool inited;

		// Token: 0x040001EE RID: 494
		[FieldOffset(16)]
		public float fakeValue;

		// Token: 0x040001EF RID: 495
		[FieldOffset(20)]
		[MarshalAs(4)]
		public bool fakeValueActive;

		// Token: 0x02000017 RID: 23
		[StructLayout(2)]
		public struct FloatIntBytesUnion
		{
			// Token: 0x060001DF RID: 479 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095491, XrefRangeEnd = 1095492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int Migrate(int value, byte fromVersion, byte toVersion)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromVersion;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toVersion;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_Migrate_Public_Static_Int32_Int32_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000C63C File Offset: 0x0000A83C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095492, XrefRangeEnd = 1095493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int XorFloatToInt(float value, int key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_XorFloatToInt_Internal_Static_Int32_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095493, XrefRangeEnd = 1095494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float XorIntToFloat(int value, int key)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_XorIntToFloat_Internal_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x0000C70C File Offset: 0x0000A90C
			[CallerCount(0)]
			public unsafe static ObscuredFloat.FloatIntBytesUnion FromFloat(float value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_FromFloat_Private_Static_FloatIntBytesUnion_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000C760 File Offset: 0x0000A960
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ObscuredFloat.FloatIntBytesUnion FromInt(int value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_FromInt_Private_Static_FloatIntBytesUnion_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095494, XrefRangeEnd = 1095495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObscuredFloat.FloatIntBytesUnion Shuffle(int key)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_Shuffle_Private_FloatIntBytesUnion_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x0000C808 File Offset: 0x0000AA08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1095495, XrefRangeEnd = 1095496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObscuredFloat.FloatIntBytesUnion UnShuffle(int key)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_UnShuffle_Private_FloatIntBytesUnion_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x0000C85C File Offset: 0x0000AA5C
			// Note: this type is marked as 'beforefieldinit'.
			static FloatIntBytesUnion()
			{
				Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObscuredFloat>.NativeClassPtr, "FloatIntBytesUnion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr);
				ObscuredFloat.FloatIntBytesUnion.NativeFieldInfoPtr_f = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, "f");
				ObscuredFloat.FloatIntBytesUnion.NativeFieldInfoPtr_i = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, "i");
				ObscuredFloat.FloatIntBytesUnion.NativeFieldInfoPtr_b4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, "b4");
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_Migrate_Public_Static_Int32_Int32_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663646);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_XorFloatToInt_Internal_Static_Int32_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663647);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_XorIntToFloat_Internal_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663648);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_FromFloat_Private_Static_FloatIntBytesUnion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663649);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_FromInt_Private_Static_FloatIntBytesUnion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663650);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_Shuffle_Private_FloatIntBytesUnion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663651);
				ObscuredFloat.FloatIntBytesUnion.NativeMethodInfoPtr_UnShuffle_Private_FloatIntBytesUnion_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, 100663652);
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x0000C94F File Offset: 0x0000AB4F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObscuredFloat.FloatIntBytesUnion>.NativeClassPtr, ref this));
			}

			// Token: 0x040001F0 RID: 496
			private static readonly IntPtr NativeFieldInfoPtr_f;

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr_i;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr_b4;

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeMethodInfoPtr_Migrate_Public_Static_Int32_Int32_Byte_Byte_0;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeMethodInfoPtr_XorFloatToInt_Internal_Static_Int32_Single_Int32_0;

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeMethodInfoPtr_XorIntToFloat_Internal_Static_Single_Int32_Int32_0;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeMethodInfoPtr_FromFloat_Private_Static_FloatIntBytesUnion_Single_0;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeMethodInfoPtr_FromInt_Private_Static_FloatIntBytesUnion_Int32_0;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeMethodInfoPtr_Shuffle_Private_FloatIntBytesUnion_Int32_0;

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeMethodInfoPtr_UnShuffle_Private_FloatIntBytesUnion_Int32_0;

			// Token: 0x040001FA RID: 506
			[FieldOffset(0)]
			public float f;

			// Token: 0x040001FB RID: 507
			[FieldOffset(0)]
			public int i;

			// Token: 0x040001FC RID: 508
			[FieldOffset(0)]
			public ACTkByte4 b4;
		}
	}
}
