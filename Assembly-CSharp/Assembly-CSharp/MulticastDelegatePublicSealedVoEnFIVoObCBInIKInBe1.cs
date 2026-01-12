using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x020003E2 RID: 994
[ObfuscatedName("NDMDHDLCJHE")]
public sealed class MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 : MulticastDelegate
{
	// Token: 0x0600B1C4 RID: 45508 RVA: 0x003AE4E8 File Offset: 0x003AC6E8
	[CallerCount(75)]
	[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600B1C5 RID: 45509 RVA: 0x003AE560 File Offset: 0x003AC760
	[CallerCount(0)]
	public unsafe void Invoke(EnhancedScrollerCellView param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B1C6 RID: 45510 RVA: 0x003AE5BC File Offset: 0x003AC7BC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IAsyncResult BeginInvoke(EnhancedScrollerCellView param_1, AsyncCallback param_2, Object param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x0600B1C7 RID: 45511 RVA: 0x003AE65C File Offset: 0x003AC85C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void EndInvoke(IAsyncResult param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600B1C8 RID: 45512 RVA: 0x003AE6B8 File Offset: 0x003AC8B8
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NDMDHDLCJHE");
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr, 100691573);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr, 100691574);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr, 100691575);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>.NativeClassPtr, 100691576);
	}

	// Token: 0x0600B1C9 RID: 45513 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0600B1CA RID: 45514 RVA: 0x003AE72E File Offset: 0x003AC92E
	public static implicit operator MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1(Action<EnhancedScrollerCellView> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>(A_0);
	}

	// Token: 0x0600B1CB RID: 45515 RVA: 0x003AE736 File Offset: 0x003AC936
	public static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 operator +(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 A_0, MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>();
	}

	// Token: 0x0600B1CC RID: 45516 RVA: 0x003AE744 File Offset: 0x003AC944
	public static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 operator -(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 A_0, MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>();
		}
		return delegate2;
	}

	// Token: 0x04009060 RID: 36960
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04009061 RID: 36961
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0;

	// Token: 0x04009062 RID: 36962
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0;

	// Token: 0x04009063 RID: 36963
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
