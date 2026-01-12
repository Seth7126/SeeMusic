using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200005E RID: 94
[ObfuscatedName("NJDEMHFGFEG")]
public sealed class MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 : MulticastDelegate
{
	// Token: 0x060010A7 RID: 4263 RVA: 0x00061A00 File Offset: 0x0005FC00
	[CallerCount(292)]
	[CachedScanResults(RefRangeStart = 52781, RefRangeEnd = 53073, XrefRangeStart = 52769, XrefRangeEnd = 52781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x00061A78 File Offset: 0x0005FC78
	[CallerCount(0)]
	public unsafe void Invoke(EnhancedScrollerCellView param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x00061AD4 File Offset: 0x0005FCD4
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00061B74 File Offset: 0x0005FD74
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00061BD0 File Offset: 0x0005FDD0
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "NJDEMHFGFEG");
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr, 100666300);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr, 100666301);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr, 100666302);
		MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>.NativeClassPtr, 100666303);
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00061C46 File Offset: 0x0005FE46
	public static implicit operator MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0(Action<EnhancedScrollerCellView> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>(A_0);
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00061C4E File Offset: 0x0005FE4E
	public static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 operator +(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 A_0, MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>();
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x00061C5C File Offset: 0x0005FE5C
	public static MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 operator -(MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 A_0, MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>();
		}
		return delegate2;
	}

	// Token: 0x04000DFD RID: 3581
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04000DFE RID: 3582
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScrollerCellView_0;

	// Token: 0x04000DFF RID: 3583
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScrollerCellView_AsyncCallback_Object_0;

	// Token: 0x04000E00 RID: 3584
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
