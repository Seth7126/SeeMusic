using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000381 RID: 897
[ObfuscatedName("FAMEAEDBIJA")]
public sealed class MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 : MulticastDelegate
{
	// Token: 0x06009DBB RID: 40379 RVA: 0x003426D4 File Offset: 0x003408D4
	[CallerCount(77)]
	[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009DBC RID: 40380 RVA: 0x0034274C File Offset: 0x0034094C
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06009DBD RID: 40381 RVA: 0x003427C0 File Offset: 0x003409C0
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x06009DBE RID: 40382 RVA: 0x00342878 File Offset: 0x00340A78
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06009DBF RID: 40383 RVA: 0x003428D4 File Offset: 0x00340AD4
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FAMEAEDBIJA");
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr, 100687895);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr, 100687896);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr, 100687897);
		MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>.NativeClassPtr, 100687898);
	}

	// Token: 0x06009DC0 RID: 40384 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x06009DC1 RID: 40385 RVA: 0x0034294A File Offset: 0x00340B4A
	public static implicit operator MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1(Action<EnhancedScroller, EnhancedScrollerCellView> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>(A_0);
	}

	// Token: 0x06009DC2 RID: 40386 RVA: 0x00342952 File Offset: 0x00340B52
	public static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 operator +(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 A_0, MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>();
	}

	// Token: 0x06009DC3 RID: 40387 RVA: 0x00342960 File Offset: 0x00340B60
	public static MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 operator -(MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 A_0, MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>();
		}
		return delegate2;
	}

	// Token: 0x04007F33 RID: 32563
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04007F34 RID: 32564
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_EnhancedScrollerCellView_0;

	// Token: 0x04007F35 RID: 32565
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_EnhancedScrollerCellView_AsyncCallback_Object_0;

	// Token: 0x04007F36 RID: 32566
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
