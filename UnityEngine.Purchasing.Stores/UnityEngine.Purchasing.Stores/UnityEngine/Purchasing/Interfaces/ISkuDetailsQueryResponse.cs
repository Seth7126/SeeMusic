using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000E1 RID: 225
	public class ISkuDetailsQueryResponse : Il2CppObjectBase
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x0002717C File Offset: 0x0002537C
		[CallerCount(0)]
		public unsafe virtual void AddResponse(IGoogleBillingResult billingResult, IEnumerable<AndroidJavaObject> skuDetails)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISkuDetailsQueryResponse.NativeMethodInfoPtr_AddResponse_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000271F8 File Offset: 0x000253F8
		[CallerCount(0)]
		public unsafe virtual List<AndroidJavaObject> SkuDetails()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISkuDetailsQueryResponse.NativeMethodInfoPtr_SkuDetails_Public_Abstract_Virtual_New_List_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<AndroidJavaObject>>(intPtr3) : null;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0002725C File Offset: 0x0002545C
		[CallerCount(0)]
		public unsafe virtual bool IsRecoverable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x000272B8 File Offset: 0x000254B8
		// Note: this type is marked as 'beforefieldinit'.
		static ISkuDetailsQueryResponse()
		{
			Il2CppClassPointerStore<ISkuDetailsQueryResponse>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "ISkuDetailsQueryResponse");
			ISkuDetailsQueryResponse.NativeMethodInfoPtr_AddResponse_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISkuDetailsQueryResponse>.NativeClassPtr, 100664104);
			ISkuDetailsQueryResponse.NativeMethodInfoPtr_SkuDetails_Public_Abstract_Virtual_New_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISkuDetailsQueryResponse>.NativeClassPtr, 100664105);
			ISkuDetailsQueryResponse.NativeMethodInfoPtr_IsRecoverable_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISkuDetailsQueryResponse>.NativeClassPtr, 100664106);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x000026D3 File Offset: 0x000008D3
		public ISkuDetailsQueryResponse(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_AddResponse_Public_Abstract_Virtual_New_Void_IGoogleBillingResult_IEnumerable_1_AndroidJavaObject_0;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_SkuDetails_Public_Abstract_Virtual_New_List_1_AndroidJavaObject_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_IsRecoverable_Public_Abstract_Virtual_New_Boolean_0;
	}
}
