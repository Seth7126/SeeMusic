using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Networking
{
	// Token: 0x02000017 RID: 23
	public class CertificateHandler : Object
	{
		// Token: 0x0600011F RID: 287 RVA: 0x0000648C File Offset: 0x0000468C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165077, XrefRangeEnd = 1165079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHandler.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000064D0 File Offset: 0x000046D0
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ValidateCertificate(Il2CppStructArray<byte> certificateData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificateData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CertificateHandler.NativeMethodInfoPtr_ValidateCertificate_Protected_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006544 File Offset: 0x00004744
		[CallerCount(0)]
		public unsafe bool ValidateCertificateNative(Il2CppStructArray<byte> certificateData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(certificateData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHandler.NativeMethodInfoPtr_ValidateCertificateNative_Internal_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000065AC File Offset: 0x000047AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1165079, XrefRangeEnd = 1165085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CertificateHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000065F0 File Offset: 0x000047F0
		// Note: this type is marked as 'beforefieldinit'.
		static CertificateHandler()
		{
			Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityWebRequestModule.dll", "UnityEngine.Networking", "CertificateHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr);
			CertificateHandler.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr, "m_Ptr");
			CertificateHandler.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr, 100663392);
			CertificateHandler.NativeMethodInfoPtr_ValidateCertificate_Protected_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr, 100663393);
			CertificateHandler.NativeMethodInfoPtr_ValidateCertificateNative_Internal_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr, 100663394);
			CertificateHandler.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CertificateHandler>.NativeClassPtr, 100663395);
			CertificateHandler.CreateDelegateField = IL2CPP.ResolveICall<CertificateHandler.CreateDelegate>("UnityEngine.Networking.CertificateHandler::Create");
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002290 File Offset: 0x00000490
		public CertificateHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006694 File Offset: 0x00004894
		// (set) Token: 0x06000126 RID: 294 RVA: 0x000066BC File Offset: 0x000048BC
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateHandler.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CertificateHandler.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000066DD File Offset: 0x000048DD
		public static IntPtr Create(CertificateHandler obj)
		{
			return CertificateHandler.CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj));
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000066F2 File Offset: 0x000048F2
		public override void Finalize()
		{
			this.Dispose();
		}

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCertificate_Protected_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCertificateNative_Internal_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040000C0 RID: 192
		private static readonly CertificateHandler.CreateDelegate CreateDelegateField;

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x0600012A RID: 298
		private delegate IntPtr CreateDelegate(IntPtr obj);
	}
}
