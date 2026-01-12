using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200004C RID: 76
[ObfuscatedName("BGNBEHLJINB")]
public sealed class MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 : MulticastDelegate
{
	// Token: 0x06000EAB RID: 3755 RVA: 0x00057C9C File Offset: 0x00055E9C
	[CallerCount(77)]
	[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x00057D14 File Offset: 0x00055F14
	[CallerCount(0)]
	public unsafe void Invoke(EnhancedScroller param_1, EnhancedScrollerCellView param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x00057D88 File Offset: 0x00055F88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IAsyncResult BeginInvoke(EnhancedScroller param_1, EnhancedScrollerCellView param_2, AsyncCallback param_3, Object param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x00057E40 File Offset: 0x00056040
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00057E9C File Offset: 0x0005609C
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "BGNBEHLJINB");
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr, 100666018);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr, 100666019);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr, 100666020);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>.NativeClassPtr, 100666021);
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x00057F12 File Offset: 0x00056112
	public static implicit operator MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0(Action<EnhancedScroller, EnhancedScrollerCellView> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>(A_0);
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00057F1A File Offset: 0x0005611A
	public static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 operator +(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 A_0, MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>();
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00057F28 File Offset: 0x00056128
	public static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 operator -(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 A_0, MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>();
		}
		return delegate2;
	}

	// Token: 0x04000C81 RID: 3201
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04000C82 RID: 3202
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0;

	// Token: 0x04000C83 RID: 3203
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0;

	// Token: 0x04000C84 RID: 3204
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
