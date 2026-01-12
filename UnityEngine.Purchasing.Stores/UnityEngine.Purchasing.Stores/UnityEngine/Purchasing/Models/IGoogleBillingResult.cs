using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing.Models
{
	// Token: 0x020000F0 RID: 240
	public class IGoogleBillingResult : Il2CppObjectBase
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00028690 File Offset: 0x00026890
		public unsafe virtual GoogleBillingResponseCode responseCode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingResult.NativeMethodInfoPtr_get_responseCode_Public_Abstract_Virtual_New_get_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x000286EC File Offset: 0x000268EC
		public unsafe virtual string debugMessage
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IGoogleBillingResult.NativeMethodInfoPtr_get_debugMessage_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00028744 File Offset: 0x00026944
		// Note: this type is marked as 'beforefieldinit'.
		static IGoogleBillingResult()
		{
			Il2CppClassPointerStore<IGoogleBillingResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Models", "IGoogleBillingResult");
			IGoogleBillingResult.NativeMethodInfoPtr_get_responseCode_Public_Abstract_Virtual_New_get_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingResult>.NativeClassPtr, 100664135);
			IGoogleBillingResult.NativeMethodInfoPtr_get_debugMessage_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IGoogleBillingResult>.NativeClassPtr, 100664136);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000026D3 File Offset: 0x000008D3
		public IGoogleBillingResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400058B RID: 1419
		private static readonly IntPtr NativeMethodInfoPtr_get_responseCode_Public_Abstract_Virtual_New_get_GoogleBillingResponseCode_0;

		// Token: 0x0400058C RID: 1420
		private static readonly IntPtr NativeMethodInfoPtr_get_debugMessage_Public_Abstract_Virtual_New_get_String_0;
	}
}
