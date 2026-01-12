using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200007D RID: 125
	public class FakeAppleExtensions : Object
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x00017AC8 File Offset: 0x00015CC8
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00017B24 File Offset: 0x00015D24
		[CallerCount(0)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00017B80 File Offset: 0x00015D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066499, XrefRangeEnd = 1066505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, string> GetIntroductoryPriceDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAppleExtensions.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00017BD8 File Offset: 0x00015DD8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeAppleExtensions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeAppleExtensions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00017C24 File Offset: 0x00015E24
		// Note: this type is marked as 'beforefieldinit'.
		static FakeAppleExtensions()
		{
			Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeAppleExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr);
			FakeAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr, 100663748);
			FakeAppleExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr, 100663749);
			FakeAppleExtensions.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr, 100663750);
			FakeAppleExtensions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeAppleExtensions>.NativeClassPtr, 100663751);
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00002510 File Offset: 0x00000710
		public FakeAppleExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_1_Boolean_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_Action_2_Boolean_String_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
