using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMono.Security.X509.Extensions
{
	// Token: 0x0200002E RID: 46
	public class BasicConstraintsExtension : X509Extension
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1105508, RefRangeEnd = 1105509, XrefRangeStart = 1105508, XrefRangeEnd = 1105509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicConstraintsExtension(X509Extension extension)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extension);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_X509Extension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105568, XrefRangeEnd = 1105577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Decode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicConstraintsExtension.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105577, XrefRangeEnd = 1105602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Encode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicConstraintsExtension.NativeMethodInfoPtr_Encode_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000CDEC File Offset: 0x0000AFEC
		public unsafe bool CertificateAuthority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicConstraintsExtension.NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000CE3C File Offset: 0x0000B03C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1105602, XrefRangeEnd = 1105631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BasicConstraintsExtension.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000CE94 File Offset: 0x0000B094
		// Note: this type is marked as 'beforefieldinit'.
		static BasicConstraintsExtension()
		{
			Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.X509.Extensions", "BasicConstraintsExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr);
			BasicConstraintsExtension.NativeFieldInfoPtr_cA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, "cA");
			BasicConstraintsExtension.NativeFieldInfoPtr_pathLenConstraint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, "pathLenConstraint");
			BasicConstraintsExtension.NativeMethodInfoPtr__ctor_Public_Void_X509Extension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, 100663555);
			BasicConstraintsExtension.NativeMethodInfoPtr_Decode_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, 100663556);
			BasicConstraintsExtension.NativeMethodInfoPtr_Encode_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, 100663557);
			BasicConstraintsExtension.NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, 100663558);
			BasicConstraintsExtension.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicConstraintsExtension>.NativeClassPtr, 100663559);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000CC80 File Offset: 0x0000AE80
		public BasicConstraintsExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CF50 File Offset: 0x0000B150
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000CF78 File Offset: 0x0000B178
		public unsafe bool cA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicConstraintsExtension.NativeFieldInfoPtr_cA);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicConstraintsExtension.NativeFieldInfoPtr_cA)) = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000CF9C File Offset: 0x0000B19C
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		public unsafe int pathLenConstraint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicConstraintsExtension.NativeFieldInfoPtr_pathLenConstraint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BasicConstraintsExtension.NativeFieldInfoPtr_pathLenConstraint)) = value;
			}
		}

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_cA;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_pathLenConstraint;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_X509Extension_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_Decode_Protected_Virtual_Void_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_Encode_Protected_Virtual_Void_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateAuthority_Public_get_Boolean_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
