using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net
{
	// Token: 0x02000196 RID: 406
	public class ICertificatePolicy : Il2CppObjectBase
	{
		// Token: 0x060017A9 RID: 6057 RVA: 0x0007A3F8 File Offset: 0x000785F8
		[CallerCount(0)]
		public unsafe virtual bool CheckValidationResult(ServicePoint srvPoint, X509Certificate certificate, WebRequest request, int certificateProblem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srvPoint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certificate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(request);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref certificateProblem;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICertificatePolicy.NativeMethodInfoPtr_CheckValidationResult_Public_Abstract_Virtual_New_Boolean_ServicePoint_X509Certificate_WebRequest_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x0007A4AD File Offset: 0x000786AD
		// Note: this type is marked as 'beforefieldinit'.
		static ICertificatePolicy()
		{
			Il2CppClassPointerStore<ICertificatePolicy>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ICertificatePolicy");
			ICertificatePolicy.NativeMethodInfoPtr_CheckValidationResult_Public_Abstract_Virtual_New_Boolean_ServicePoint_X509Certificate_WebRequest_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICertificatePolicy>.NativeClassPtr, 100666358);
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ICertificatePolicy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013B1 RID: 5041
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidationResult_Public_Abstract_Virtual_New_Boolean_ServicePoint_X509Certificate_WebRequest_Int32_0;
	}
}
