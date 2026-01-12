using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing.Interfaces
{
	// Token: 0x020000E0 RID: 224
	public class ISkuDetailsConverter : Il2CppObjectBase
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x000270D4 File Offset: 0x000252D4
		[CallerCount(0)]
		public unsafe virtual List<ProductDescription> ConvertOnQuerySkuDetailsResponse(IEnumerable<AndroidJavaObject> skus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISkuDetailsConverter.NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Abstract_Virtual_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr3) : null;
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x0002714C File Offset: 0x0002534C
		// Note: this type is marked as 'beforefieldinit'.
		static ISkuDetailsConverter()
		{
			Il2CppClassPointerStore<ISkuDetailsConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Interfaces", "ISkuDetailsConverter");
			ISkuDetailsConverter.NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Abstract_Virtual_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISkuDetailsConverter>.NativeClassPtr, 100664103);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000026D3 File Offset: 0x000008D3
		public ISkuDetailsConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_ConvertOnQuerySkuDetailsResponse_Public_Abstract_Virtual_New_List_1_ProductDescription_IEnumerable_1_AndroidJavaObject_0;
	}
}
