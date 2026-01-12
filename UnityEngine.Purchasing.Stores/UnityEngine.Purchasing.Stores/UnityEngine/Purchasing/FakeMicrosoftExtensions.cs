using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000C5 RID: 197
	public class FakeMicrosoftExtensions : Object
	{
		// Token: 0x0600078C RID: 1932 RVA: 0x00023490 File Offset: 0x00021690
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeMicrosoftExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000234D4 File Offset: 0x000216D4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FakeMicrosoftExtensions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FakeMicrosoftExtensions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FakeMicrosoftExtensions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00023520 File Offset: 0x00021720
		// Note: this type is marked as 'beforefieldinit'.
		static FakeMicrosoftExtensions()
		{
			Il2CppClassPointerStore<FakeMicrosoftExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "FakeMicrosoftExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FakeMicrosoftExtensions>.NativeClassPtr);
			FakeMicrosoftExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeMicrosoftExtensions>.NativeClassPtr, 100663995);
			FakeMicrosoftExtensions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FakeMicrosoftExtensions>.NativeClassPtr, 100663996);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00002510 File Offset: 0x00000710
		public FakeMicrosoftExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004E0 RID: 1248
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0;

		// Token: 0x040004E1 RID: 1249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
