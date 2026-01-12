using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200007F RID: 127
	public class IAppleExtensions : Il2CppObjectBase
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x00017CC0 File Offset: 0x00015EC0
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00017D24 File Offset: 0x00015F24
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00017D88 File Offset: 0x00015F88
		[CallerCount(0)]
		public unsafe virtual Dictionary<string, string> GetIntroductoryPriceDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IAppleExtensions.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Abstract_Virtual_New_Dictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00017DEC File Offset: 0x00015FEC
		// Note: this type is marked as 'beforefieldinit'.
		static IAppleExtensions()
		{
			Il2CppClassPointerStore<IAppleExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "IAppleExtensions");
			IAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAppleExtensions>.NativeClassPtr, 100663752);
			IAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAppleExtensions>.NativeClassPtr, 100663753);
			IAppleExtensions.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Abstract_Virtual_New_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IAppleExtensions>.NativeClassPtr, 100663754);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000026D3 File Offset: 0x000008D3
		public IAppleExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_1_Boolean_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Abstract_Virtual_New_Void_Action_2_Boolean_String_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Abstract_Virtual_New_Dictionary_2_String_String_0;
	}
}
