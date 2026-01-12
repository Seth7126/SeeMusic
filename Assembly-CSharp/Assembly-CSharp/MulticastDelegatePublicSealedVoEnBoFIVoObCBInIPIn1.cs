using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200027E RID: 638
[ObfuscatedName("IGGOLNCDPPA")]
public sealed class MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 : MulticastDelegate
{
	// Token: 0x06007142 RID: 28994 RVA: 0x0025DD80 File Offset: 0x0025BF80
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 159272, RefRangeEnd = 159278, XrefRangeStart = 159272, XrefRangeEnd = 159278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007143 RID: 28995 RVA: 0x0025DDF8 File Offset: 0x0025BFF8
	[CallerCount(0)]
	public unsafe void Invoke(EnhancedScroller param_1, bool param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06007144 RID: 28996 RVA: 0x0025DE64 File Offset: 0x0025C064
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263426, XrefRangeEnd = 263430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IAsyncResult BeginInvoke(EnhancedScroller param_1, bool param_2, AsyncCallback param_3, Object param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x06007145 RID: 28997 RVA: 0x0025DF14 File Offset: 0x0025C114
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06007146 RID: 28998 RVA: 0x0025DF70 File Offset: 0x0025C170
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IGGOLNCDPPA");
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr, 100681586);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr, 100681587);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr, 100681588);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>.NativeClassPtr, 100681589);
	}

	// Token: 0x06007147 RID: 28999 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x06007148 RID: 29000 RVA: 0x0025DFE6 File Offset: 0x0025C1E6
	public static implicit operator MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1(Action<EnhancedScroller, bool> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>(A_0);
	}

	// Token: 0x06007149 RID: 29001 RVA: 0x0025DFEE File Offset: 0x0025C1EE
	public static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 operator +(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 A_0, MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>();
	}

	// Token: 0x0600714A RID: 29002 RVA: 0x0025DFFC File Offset: 0x0025C1FC
	public static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 operator -(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 A_0, MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>();
		}
		return delegate2;
	}

	// Token: 0x04005C73 RID: 23667
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04005C74 RID: 23668
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0;

	// Token: 0x04005C75 RID: 23669
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0;

	// Token: 0x04005C76 RID: 23670
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
