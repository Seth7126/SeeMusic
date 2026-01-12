using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.X509
{
	// Token: 0x0200001A RID: 26
	public class X509Stores : Object
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0000BA58 File Offset: 0x00009C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Stores(string path, bool newFormat)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<X509Stores>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newFormat;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Stores.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001FB RID: 507 RVA: 0x0000BAD0 File Offset: 0x00009CD0
		public unsafe X509Store TrustedRoot
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1105378, RefRangeEnd = 1105380, XrefRangeStart = 1105366, XrefRangeEnd = 1105378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Stores.NativeMethodInfoPtr_get_TrustedRoot_Public_get_X509Store_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000BB28 File Offset: 0x00009D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1105386, RefRangeEnd = 1105387, XrefRangeStart = 1105380, XrefRangeEnd = 1105386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe X509Store Open(string storeName, bool create)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(storeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref create;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(X509Stores.NativeMethodInfoPtr_Open_Public_X509Store_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr3) : null;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		// Note: this type is marked as 'beforefieldinit'.
		static X509Stores()
		{
			Il2CppClassPointerStore<X509Stores>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509", "X509Stores");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<X509Stores>.NativeClassPtr);
			X509Stores.NativeFieldInfoPtr__storePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, "_storePath");
			X509Stores.NativeFieldInfoPtr__newFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, "_newFormat");
			X509Stores.NativeFieldInfoPtr__trusted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, "_trusted");
			X509Stores.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, 100663525);
			X509Stores.NativeMethodInfoPtr_get_TrustedRoot_Public_get_X509Store_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, 100663526);
			X509Stores.NativeMethodInfoPtr_Open_Public_X509Store_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<X509Stores>.NativeClassPtr, 100663527);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002190 File Offset: 0x00000390
		public X509Stores(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000BC50 File Offset: 0x00009E50
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000BC79 File Offset: 0x00009E79
		public unsafe string _storePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__storePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__storePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000BCC8 File Offset: 0x00009EC8
		public unsafe bool _newFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__newFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__newFormat)) = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000BCEC File Offset: 0x00009EEC
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000BD20 File Offset: 0x00009F20
		public unsafe X509Store _trusted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__trusted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509Store>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(X509Stores.NativeFieldInfoPtr__trusted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr__storePath;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr__newFormat;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr__trusted;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_get_TrustedRoot_Public_get_X509Store_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_X509Store_String_Boolean_0;
	}
}
