using System;
using EnhancedUI.EnhancedScroller;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x0200015B RID: 347
[ObfuscatedName("DGMLDJKIBNN")]
public sealed class MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 : MulticastDelegate
{
	// Token: 0x060041E4 RID: 16868 RVA: 0x0016374C File Offset: 0x0016194C
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 159272, RefRangeEnd = 159278, XrefRangeStart = 159260, XrefRangeEnd = 159272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0(Object param_1, IntPtr param_2)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060041E5 RID: 16869 RVA: 0x001637C4 File Offset: 0x001619C4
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060041E6 RID: 16870 RVA: 0x00163830 File Offset: 0x00161A30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 159278, XrefRangeEnd = 159282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
	}

	// Token: 0x060041E7 RID: 16871 RVA: 0x001638E0 File Offset: 0x00161AE0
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060041E8 RID: 16872 RVA: 0x0016393C File Offset: 0x00161B3C
	// Note: this type is marked as 'beforefieldinit'.
	static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0()
	{
		Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DGMLDJKIBNN");
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr, 100674051);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr, 100674052);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr, 100674053);
		MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>.NativeClassPtr, 100674054);
	}

	// Token: 0x060041E9 RID: 16873 RVA: 0x000158D1 File Offset: 0x00013AD1
	public MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x060041EA RID: 16874 RVA: 0x001639B2 File Offset: 0x00161BB2
	public static implicit operator MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0(Action<EnhancedScroller, bool> A_0)
	{
		return DelegateSupport.ConvertDelegate<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>(A_0);
	}

	// Token: 0x060041EB RID: 16875 RVA: 0x001639BA File Offset: 0x00161BBA
	public static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 operator +(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 A_0, MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 A_1)
	{
		return Delegate.Combine(A_0, A_1).Cast<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>();
	}

	// Token: 0x060041EC RID: 16876 RVA: 0x001639C8 File Offset: 0x00161BC8
	public static MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 operator -(MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 A_0, MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 A_1)
	{
		Delegate delegate2;
		Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
		if (@delegate != null)
		{
			delegate2 = @delegate.Cast<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>();
		}
		return delegate2;
	}

	// Token: 0x04003622 RID: 13858
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

	// Token: 0x04003623 RID: 13859
	private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_EnhancedScroller_Boolean_0;

	// Token: 0x04003624 RID: 13860
	private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_EnhancedScroller_Boolean_AsyncCallback_Object_0;

	// Token: 0x04003625 RID: 13861
	private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
}
