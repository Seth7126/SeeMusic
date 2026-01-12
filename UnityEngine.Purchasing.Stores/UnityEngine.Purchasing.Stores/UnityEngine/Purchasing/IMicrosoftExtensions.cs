using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000C7 RID: 199
	public class IMicrosoftExtensions : Il2CppObjectBase
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x00023594 File Offset: 0x00021794
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMicrosoftExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000235E1 File Offset: 0x000217E1
		// Note: this type is marked as 'beforefieldinit'.
		static IMicrosoftExtensions()
		{
			Il2CppClassPointerStore<IMicrosoftExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IMicrosoftExtensions");
			IMicrosoftExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMicrosoftExtensions>.NativeClassPtr, 100663997);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000026D3 File Offset: 0x000008D3
		public IMicrosoftExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004E2 RID: 1250
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_0;
	}
}
