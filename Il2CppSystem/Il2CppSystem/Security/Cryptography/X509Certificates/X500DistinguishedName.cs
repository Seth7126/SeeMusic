using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Security.Cryptography.X509Certificates
{
	// Token: 0x0200014D RID: 333
	public sealed class X500DistinguishedName : AsnEncodedData
	{
		// Token: 0x060012D6 RID: 4822 RVA: 0x0006163C File Offset: 0x0005F83C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 585097, RefRangeEnd = 585099, XrefRangeStart = 585078, XrefRangeEnd = 585097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X500DistinguishedName(Il2CppStructArray<byte> encodedDistinguishedName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(encodedDistinguishedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000616A0 File Offset: 0x0005F8A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585100, RefRangeEnd = 585101, XrefRangeStart = 585099, XrefRangeEnd = 585100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X500DistinguishedName(string distinguishedName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(distinguishedName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00061704 File Offset: 0x0005F904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585123, RefRangeEnd = 585124, XrefRangeStart = 585101, XrefRangeEnd = 585123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X500DistinguishedName(string distinguishedName, X500DistinguishedNameFlags flag)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(distinguishedName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_String_X500DistinguishedNameFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0006177C File Offset: 0x0005F97C
		public unsafe string Name
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x000617C8 File Offset: 0x0005F9C8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 585140, RefRangeEnd = 585146, XrefRangeStart = 585124, XrefRangeEnd = 585140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Decode(X500DistinguishedNameFlags flag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_Decode_Public_String_X500DistinguishedNameFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00061828 File Offset: 0x0005FA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585146, XrefRangeEnd = 585150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string Format(bool multiLine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiLine;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_Format_Public_Virtual_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00061888 File Offset: 0x0005FA88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 585150, XrefRangeEnd = 585154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSeparator(X500DistinguishedNameFlags flag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_GetSeparator_Private_Static_String_X500DistinguishedNameFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x000618D8 File Offset: 0x0005FAD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585169, RefRangeEnd = 585170, XrefRangeStart = 585154, XrefRangeEnd = 585169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DecodeRawData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_DecodeRawData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0006191C File Offset: 0x0005FB1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 585195, RefRangeEnd = 585197, XrefRangeStart = 585170, XrefRangeEnd = 585195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Canonize(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_Canonize_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00061970 File Offset: 0x0005FB70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 585212, RefRangeEnd = 585213, XrefRangeStart = 585197, XrefRangeEnd = 585212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreEqual(X500DistinguishedName name1, X500DistinguishedName name2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X500DistinguishedName.NativeMethodInfoPtr_AreEqual_Internal_Static_Boolean_X500DistinguishedName_X500DistinguishedName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x000619E0 File Offset: 0x0005FBE0
		// Note: this type is marked as 'beforefieldinit'.
		static X500DistinguishedName()
		{
			Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Security.Cryptography.X509Certificates", "X500DistinguishedName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr);
			X500DistinguishedName.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, "name");
			X500DistinguishedName.NativeFieldInfoPtr_canonEncoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, "canonEncoding");
			X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665715);
			X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665716);
			X500DistinguishedName.NativeMethodInfoPtr__ctor_Public_Void_String_X500DistinguishedNameFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665717);
			X500DistinguishedName.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665718);
			X500DistinguishedName.NativeMethodInfoPtr_Decode_Public_String_X500DistinguishedNameFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665719);
			X500DistinguishedName.NativeMethodInfoPtr_Format_Public_Virtual_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665720);
			X500DistinguishedName.NativeMethodInfoPtr_GetSeparator_Private_Static_String_X500DistinguishedNameFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665721);
			X500DistinguishedName.NativeMethodInfoPtr_DecodeRawData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665722);
			X500DistinguishedName.NativeMethodInfoPtr_Canonize_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665723);
			X500DistinguishedName.NativeMethodInfoPtr_AreEqual_Internal_Static_Boolean_X500DistinguishedName_X500DistinguishedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X500DistinguishedName>.NativeClassPtr, 100665724);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00061B00 File Offset: 0x0005FD00
		public X500DistinguishedName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x00061B0C File Offset: 0x0005FD0C
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x00061B35 File Offset: 0x0005FD35
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X500DistinguishedName.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X500DistinguishedName.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00061B5C File Offset: 0x0005FD5C
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x00061B90 File Offset: 0x0005FD90
		public unsafe Il2CppStructArray<byte> canonEncoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X500DistinguishedName.NativeFieldInfoPtr_canonEncoding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X500DistinguishedName.NativeFieldInfoPtr_canonEncoding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F78 RID: 3960
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000F79 RID: 3961
		private static readonly IntPtr NativeFieldInfoPtr_canonEncoding;

		// Token: 0x04000F7A RID: 3962
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000F7B RID: 3963
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000F7C RID: 3964
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_X500DistinguishedNameFlags_0;

		// Token: 0x04000F7D RID: 3965
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000F7E RID: 3966
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Public_String_X500DistinguishedNameFlags_0;

		// Token: 0x04000F7F RID: 3967
		private static readonly IntPtr NativeMethodInfoPtr_Format_Public_Virtual_String_Boolean_0;

		// Token: 0x04000F80 RID: 3968
		private static readonly IntPtr NativeMethodInfoPtr_GetSeparator_Private_Static_String_X500DistinguishedNameFlags_0;

		// Token: 0x04000F81 RID: 3969
		private static readonly IntPtr NativeMethodInfoPtr_DecodeRawData_Private_Void_0;

		// Token: 0x04000F82 RID: 3970
		private static readonly IntPtr NativeMethodInfoPtr_Canonize_Private_Static_String_String_0;

		// Token: 0x04000F83 RID: 3971
		private static readonly IntPtr NativeMethodInfoPtr_AreEqual_Internal_Static_Boolean_X500DistinguishedName_X500DistinguishedName_0;
	}
}
